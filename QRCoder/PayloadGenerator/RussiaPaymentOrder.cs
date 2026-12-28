using System.Reflection;

namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for a Russian payment order.
    /// </summary>
    public class RussiaPaymentOrder : Payload
    {
        // Specification of RussianPaymentOrder
        //https://docs.cntd.ru/document/1200110981
        //https://roskazna.gov.ru/upload/iblock/5fa/gost_r_56042_2014.pdf
        //https://sbqr.ru/standard/files/standart.pdf

        // Specification of data types described in the above standard
        // https://gitea.sergeybochkov.com/bochkov/emuik/src/commit/d18f3b550f6415ea4a4a5e6097eaab4661355c72/template/ed

        // Tool for QR validation
        // https://www.sbqr.ru/validator/index.html

        //base
        private readonly CharacterSets _characterSet;
        private readonly MandatoryFields _mFields = new MandatoryFields();
        private readonly OptionalFields _oFields = new OptionalFields();
        private string _separator = "|";

        private RussiaPaymentOrder()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RussiaPaymentOrder"/> class.
        /// </summary>
        /// <param name="name">Name of the payee (Наименование получателя платежа)</param>
        /// <param name="personalAcc">Beneficiary account number (Номер счета получателя платежа)</param>
        /// <param name="bankName">Name of the beneficiary's bank (Наименование банка получателя платежа)</param>
        /// <param name="BIC">BIC (БИК)</param>
        /// <param name="correspAcc">Correspondent account of the payee's bank (Номер кор./сч. банка получателя платежа). Use <c>0</c> when the bank has no correspondent account.</param>
        /// <param name="optionalFields">An (optional) object of additional fields</param>
        /// <param name="characterSet">Type of encoding (default UTF-8)</param>
        public RussiaPaymentOrder(string name, string personalAcc, string bankName, string BIC, string correspAcc, OptionalFields? optionalFields = null, CharacterSets characterSet = CharacterSets.utf_8) : this()
        {
            const string accountNumberPattern = @"\A[1-9][0-9]{4}[0-9ABCEHKMPTX][0-9]{14}\z";
            _characterSet = characterSet;
            _mFields.Name = ValidateInput(name, "Name", @"\A.{1,160}\z");
            _mFields.PersonalAcc = ValidateInput(personalAcc, "PersonalAcc", accountNumberPattern);
            _mFields.BankName = ValidateInput(bankName, "BankName", @"\A.{1,45}\z");
            _mFields.BIC = ValidateInput(BIC, "BIC", @"\A[0-9]{9}\z");
            _mFields.CorrespAcc = correspAcc == "0" ? correspAcc : ValidateInput(correspAcc, "CorrespAcc", accountNumberPattern);

            if (optionalFields != null)
                _oFields = optionalFields;
        }

        /// <summary>
        /// Returns the payload as a string.
        /// </summary>
        /// <remarks>To create the QR code, pass this payload object or the result of <see cref="ToBytes"/> to the QR code generator.</remarks>
        /// <returns>The payload as a string.</returns>
        public override string ToString()
        {
            string cp = _characterSet.ToString().Replace("_", "-");
            byte[] bytes = ToBytes();

            return Encoding.GetEncoding(cp).GetString(bytes, 0, bytes.Length);
        }

        /// <summary>
        /// Returns the payload as a byte array.
        /// </summary>
        /// <remarks>Pass these bytes to the byte-array QR code generator overload to preserve the selected character set.</remarks>
        /// <returns>The payload as a byte array.</returns>

        public byte[] ToBytes()
        {
            //Setup byte encoder
            //Encode return string as byte[] with correct CharacterSet
            string cp = _characterSet.ToString().Replace("_", "-");

            //Calculate the seperator
            _separator = DetermineSeparator(Encoding.GetEncoding(cp));

            //Create the payload string
            var retBuilder = new StringBuilder($"ST0001{(int)_characterSet}");
            retBuilder.AppendInvariant($"{_separator}Name={_mFields.Name}");
            retBuilder.AppendInvariant($"{_separator}PersonalAcc={_mFields.PersonalAcc}");
            retBuilder.AppendInvariant($"{_separator}BankName={_mFields.BankName}");
            retBuilder.AppendInvariant($"{_separator}BIC={_mFields.BIC}");
            retBuilder.AppendInvariant($"{_separator}CorrespAcc={_mFields.CorrespAcc}");
            string ret = retBuilder.ToString();

            // GOST R 56042-2014 §5.2.3 limits mandatory data to 300 characters after the service block.
            const int serviceBlockLength = 8;
            bool isUtf8 = _characterSet == CharacterSets.utf_8;
            int mandatoryLength = (isUtf8 ? CountCharacters(ret) : Encoding.GetEncoding(cp).GetByteCount(ret)) - serviceBlockLength;
            if (mandatoryLength > 300)
            {
                string unit = isUtf8 ? "characters" : "bytes";
                throw new RussiaPaymentOrderException($"Data too long. Mandatory data must not exceed 300 {unit}, but actually is {mandatoryLength} {unit} long. Shorten the mandatory field values.");
            }


            //Add optional fields, if filled
            List<string> optionalFieldsList = _oFields.ApplyFieldOrder(GetOptionalFieldsAsList());
            if (optionalFieldsList.Count > 0)
                ret += $"{_separator}{string.Join(_separator, optionalFieldsList.ToArray())}";

            return Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding(cp), Encoding.UTF8.GetBytes(ret));
        }


        private static int CountCharacters(string value)
        {
            int count = value.Length;
            for (int i = 0; i < value.Length - 1; i++)
            {
                // A surrogate pair represents one Unicode character.
                if (char.IsSurrogatePair(value, i))
                    count--;
            }
            return count;
        }

        /// <summary>
        /// Determines a valid separator
        /// </summary>
        /// <returns></returns>
        private string DetermineSeparator(Encoding encoding)
        {
            // See chapter 5.2.1 of Standard (https://sbqr.ru/standard/files/standart.pdf)
            // A legacy encoding can replace a character with one of the separator candidates.
            byte[][] encodedFields = GetMandatoryFieldsAsList()
                .Concat(GetOptionalFieldsAsList())
                .Select(field => Encoding.Convert(Encoding.UTF8, encoding, Encoding.UTF8.GetBytes(field)))
                .ToArray();

            // Possible candidates for field separation
            string[] separatorCandidates = new string[] { "|", "#", ";", ":", "^", "_", "~", "{", "}", "!", "#", "$", "%", "&", "(", ")", "*", "+", ",", "/", "@" };
            foreach (string sepCandidate in separatorCandidates)
            {
                if (!encodedFields.Any(field => Array.IndexOf(field, (byte)sepCandidate[0]) >= 0))
                    return sepCandidate;
            }
            throw new RussiaPaymentOrderException("No valid separator found.");
        }

        /// <summary>
        /// Takes all optional fields that are not null and returns their string represantion
        /// </summary>
        /// <returns>A List of strings</returns>
        private List<string> GetOptionalFieldsAsList()
        {
            var fields = typeof(OptionalFields).GetProperties()
                    .Where(field => field.GetValue(_oFields, null) != null)
                    .Select(field =>
                    {
                        object? objValue = field.GetValue(_oFields, null);
                        string? value = FormatOptionalFieldValue(objValue!);
                        return $"{field.Name}={value}";
                    })
                    .ToList();
            _oFields.AppendCustomFieldsTo(fields);
            return fields;
        }


        private static string? FormatOptionalFieldValue(object value)
        {
            if (value is TechCode techCode)
            {
#pragma warning disable CA2263 // Generic Enum.IsDefined is unavailable on legacy targets.
                if (!Enum.IsDefined(typeof(TechCode), techCode))
                    throw new RussiaPaymentOrderException($"Unknown payment technical code: {(int)techCode}.");
#pragma warning restore CA2263

                return ((int)techCode).ToString("D2", CultureInfo.InvariantCulture);
            }

            return value is DateTime date ? date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : value.ToString();
        }


        /// <summary>
        /// Takes all mandatory fields that are not null and returns their string represantion
        /// </summary>
        /// <returns>A List of strings</returns>
        private List<string> GetMandatoryFieldsAsList()
        {
            return typeof(MandatoryFields).GetFields()
                    .Where(field => field.GetValue(_mFields) != null)
                    .Select(field =>
                    {
                        object? objValue = field.GetValue(_mFields);
                        string? value = field.FieldType.Equals(typeof(DateTime?)) ? ((DateTime)objValue!).ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : objValue!.ToString();
                        return $"{field.Name}={value}";
                    })
                    .ToList();
        }

        /// <summary>
        /// Validates a string against a given Regex pattern. Returns input if it matches the Regex expression (=valid) or throws Exception in case there's a mismatch
        /// </summary>
        /// <param name="input">String to be validated</param>
        /// <param name="fieldname">Name/descriptor of the string to be validated</param>
        /// <param name="pattern">A regex pattern to be used for validation</param>
        /// <param name="errorText">An optional error text. If null, a standard error text is generated</param>
        /// <returns>Input value (in case it is valid)</returns>
        private static string ValidateInput(string input, string fieldname, string pattern, string? errorText = null)
            => ValidateInput(input, fieldname, new string[] { pattern }, errorText);

        /// <summary>
        /// Validates a string against one or more given Regex patterns. Returns input if it matches all regex expressions (=valid) or throws Exception in case there's a mismatch
        /// </summary>
        /// <param name="input">String to be validated</param>
        /// <param name="fieldname">Name/descriptor of the string to be validated</param>
        /// <param name="patterns">An array of regex patterns to be used for validation</param>
        /// <param name="errorText">An optional error text. If null, a standard error text is generated</param>
        /// <returns>Input value (in case it is valid)</returns>
        private static string ValidateInput(string input, string fieldname, string[] patterns, string? errorText = null)
        {
            if (input == null)
                throw new RussiaPaymentOrderException($"The input for '{fieldname}' must not be null.");
            foreach (string pattern in patterns)
            {
                if (!Regex.IsMatch(input, pattern))
                    throw new RussiaPaymentOrderException(errorText ?? $"The input for '{fieldname}' ({input}) doesn't match the pattern {pattern}");
            }
            return input;
        }

        private sealed class MandatoryFields
        {
            public string Name = null!;
            public string PersonalAcc = null!;
            public string BankName = null!;
            public string BIC = null!;
            public string CorrespAcc = null!;
        }

        /// <summary>
        /// Represents optional fields for the RussiaPaymentOrder.
        /// </summary>
        public class OptionalFields
        {
            private Dictionary<string, int>? _fieldOrder;

            /// <summary>
            /// Sets the order in which the listed optional fields appear in the payment payload.
            /// </summary>
            /// <param name="aliases">The field aliases, from highest to lowest priority. Aliases are case-insensitive.</param>
            /// <remarks>
            /// Aliases with no value are skipped. Fields omitted from the list follow in their usual order.
            /// An empty list restores the default order.
            /// </remarks>
            /// <exception cref="ArgumentNullException"><paramref name="aliases"/> or one of its elements is null.</exception>
            /// <exception cref="ArgumentException">An alias appears more than once in <paramref name="aliases"/>, ignoring case.</exception>
            public void SetFieldOrder(params string[] aliases)
            {
                if (aliases == null)
                    throw new ArgumentNullException(nameof(aliases));

                var fieldOrder = new Dictionary<string, int>(aliases.Length, StringComparer.OrdinalIgnoreCase);
                for (int index = 0; index < aliases.Length; index++)
                    fieldOrder.Add(aliases[index], index);

                _fieldOrder = fieldOrder.Count == 0 ? null : fieldOrder;
            }

            internal List<string> ApplyFieldOrder(List<string> fields)
            {
                Dictionary<string, int>? fieldOrder = _fieldOrder;
                return fieldOrder == null
                    ? fields
                    : fields.OrderBy(field => fieldOrder.TryGetValue(field.Substring(0, field.IndexOf('=')), out int priority) ? priority : int.MaxValue).ToList();
            }

            private string? _sum;
            /// <summary>
            /// Payment amount, in kopecks (FTI’s Amount.)
            /// <para>Сумма платежа, в копейках</para>
            /// </summary>
            public string? Sum
            {
                get => _sum;
                set => _sum = value == null ? null : ValidateInput(value, "Sum", @"\A[0-9]{1,18}\z");
            }

            /// <summary>
            /// Sets <see cref="Sum"/> from a payment amount in rubles.
            /// </summary>
            /// <param name="amount">A nonnegative amount in rubles that represents whole kopecks, or null to clear the field.</param>
            /// <exception cref="ArgumentOutOfRangeException">The amount is negative, has a fractional kopeck, or does not fit in 18 digits of kopecks.</exception>
            public void SetAmountInRubles(decimal? amount)
            {
                if (amount > 9999999999999999.99m)
                    throw new ArgumentOutOfRangeException(nameof(amount), "The amount must fit in eighteen digits of kopecks.");

                Sum = FormatRubles(amount);
            }

            /// <summary>
            /// Sets <see cref="AddAmount"/> from an additional payment amount in rubles.
            /// </summary>
            /// <param name="amount">A nonnegative amount in rubles that represents whole kopecks, or null to clear the field.</param>
            /// <exception cref="ArgumentOutOfRangeException">The amount is negative or has a fractional kopeck.</exception>
            public void SetAdditionalAmountInRubles(decimal? amount)
                => AddAmount = FormatRubles(amount);

            private static string? FormatRubles(decimal? amount)
            {
                if (amount is not decimal value)
                    return null;
                if (value < 0 || decimal.Round(value, 2) != value)
                    throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be nonnegative and represent a whole number of kopecks.");

                // Format and remove the decimal point to avoid overflow from multiplying by 100.
                return value == 0 ? "0" : value.ToString("0.00", CultureInfo.InvariantCulture).Replace(".", "").TrimStart('0');
            }

            private string? _purpose;
            /// <summary>
            /// Payment name (purpose)
            /// <para>Наименование платежа (назначение)</para>
            /// </summary>
            public string? Purpose
            {
                get => _purpose;
                set => _purpose = value == null ? null : ValidateInput(value, "Purpose", @"\A.{1,210}\z");
            }

            private string? _payeeInn;
            /// <summary>
            /// Payee's INN (Resident Tax Identification Number; Text, up to 12 characters.)
            /// <para>ИНН получателя платежа</para>
            /// </summary>
            public string? PayeeINN
            {
                get => _payeeInn;
                set => _payeeInn = value == null ? null : ValidateInput(value, "PayeeINN", @"\A.{1,12}\z");
            }

            private string? _payerInn;
            /// <summary>
            /// Payer's INN (Resident Tax Identification Number; Text, up to 12 characters.)
            /// <para>ИНН плательщика</para>
            /// </summary>
            public string? PayerINN
            {
                get => _payerInn;
                set => _payerInn = value == null ? null : ValidateInput(value, "PayerINN", @"\A.{1,12}\z");
            }

            private string? _drawerStatus;
            /// <summary>
            /// Status compiler payment document
            /// <para>Статус составителя платежного документа</para>
            /// </summary>
            public string? DrawerStatus
            {
                get => _drawerStatus;
                set => _drawerStatus = value == null ? null : ValidateInput(value, "DrawerStatus", @"\A.{1,2}\z");
            }

            private string? _kpp;
            /// <summary>
            /// KPP of the payee (Tax Registration Code; Text, up to 9 characters.)
            /// <para>КПП получателя платежа</para>
            /// </summary>
            public string? KPP
            {
                get => _kpp;
                set => _kpp = value == null ? null : ValidateInput(value, "KPP", @"\A.{1,9}\z");
            }

            private string? _cbc;
            /// <summary>
            /// CBC
            /// <para>КБК</para>
            /// </summary>
            public string? CBC
            {
                get => _cbc;
                set => _cbc = value == null ? null : ValidateInput(value, "CBC", @"\A.{1,20}\z");
            }

            private string? _oktmo;
            /// <summary>
            /// All-Russian classifier territories of municipal formations
            /// <para>Общероссийский классификатор территорий муниципальных образований</para>
            /// </summary>
            public string? OKTMO
            {
                get => _oktmo;
                set => _oktmo = value == null ? null : ValidateInput(value, "OKTMO", @"\A.{1,11}\z");
            }

            private string? _paytReason;
            /// <summary>
            /// Basis of tax payment
            /// <para>Основание налогового платежа</para>
            /// </summary>
            public string? PaytReason
            {
                get => _paytReason;
                set => _paytReason = value == null ? null : ValidateInput(value, "PaytReason", @"\A.{1,2}\z");
            }

            private string? _taxPeriod;
            /// <summary>
            /// Taxable period
            /// <para>Налоговый период</para>
            /// </summary>
            public string? TaxPeriod
            {
                get => _taxPeriod;
                set => _taxPeriod = value == null ? null : ValidateInput(value, "ТaxPeriod", @"\A.{1,10}\z");
            }

            private string? _docNo;
            /// <summary>
            /// Document number
            /// <para>Номер документа</para>
            /// </summary>
            public string? DocNo
            {
                get => _docNo;
                set => _docNo = value == null ? null : ValidateInput(value, "DocNo", @"\A.{1,15}\z");
            }

            /// <summary>
            /// Document date
            /// <para>Дата документа</para>
            /// </summary>
            public DateTime? DocDate { get; set; }

            private string? _taxPaytKind;
            /// <summary>
            /// Payment type
            /// <para>Тип платежа</para>
            /// </summary>
            public string? TaxPaytKind
            {
                get => _taxPaytKind;
                set => _taxPaytKind = value == null ? null : ValidateInput(value, "TaxPaytKind", @"\A.{1,2}\z");
            }

            /**************************************************************************
             * The following fiels are no further specified in the standard
             * document (https://sbqr.ru/standard/files/standart.pdf) thus there
             * is no addition input validation implemented.
             * **************************************************************************/

            /// <summary>
            /// Payer's surname
            /// <para>Фамилия плательщика</para>
            /// </summary>
            public string? LastName { get; set; }

            /// <summary>
            /// Payer's name
            /// <para>Имя плательщика</para>
            /// </summary>
            public string? FirstName { get; set; }

            /// <summary>
            /// Payer's patronymic
            /// <para>Отчество плательщика</para>
            /// </summary>
            public string? MiddleName { get; set; }

            /// <summary>
            /// Payer's address
            /// <para>Адрес плательщика</para>
            /// </summary>
            public string? PayerAddress { get; set; }

            /// <summary>
            /// Personal account of a budget recipient
            /// <para>Лицевой счет бюджетного получателя</para>
            /// </summary>
            public string? PersonalAccount { get; set; }

            /// <summary>
            /// Payment document index
            /// <para>Индекс платежного документа</para>
            /// </summary>
            public string? DocIdx { get; set; }

            /// <summary>
            /// Personal account number in the personalized accounting system in the Pension Fund of the Russian Federation - SNILS
            /// <para>№ лицевого счета в системе персонифицированного учета в ПФР - СНИЛС</para>
            /// </summary>
            public string? PensAcc { get; set; }

            /// <summary>
            /// Number of contract
            /// <para>Номер договора</para>
            /// </summary>
            public string? Contract { get; set; }

            /// <summary>
            /// Personal account number of the payer in the organization (in the accounting system of the PU)
            /// <para>Номер лицевого счета плательщика в организации (в системе учета ПУ)</para>
            /// </summary>
            public string? PersAcc { get; set; }

            /// <summary>
            /// Apartment number
            /// <para>Номер квартиры</para>
            /// </summary>
            public string? Flat { get; set; }

            /// <summary>
            /// Phone number
            /// <para>Номер телефона</para>
            /// </summary>
            public string? Phone { get; set; }

            /// <summary>
            /// DUL payer type
            /// <para>Вид ДУЛ плательщика</para>
            /// </summary>
            public string? PayerIdType { get; set; }

            /// <summary>
            /// DUL number of the payer
            /// <para>Номер ДУЛ плательщика</para>
            /// </summary>
            public string? PayerIdNum { get; set; }

            /// <summary>
            /// FULL NAME. child / student
            /// <para>Ф.И.О. ребенка/учащегося</para>
            /// </summary>
            public string? ChildFio { get; set; }

            /// <summary>
            /// Date of birth
            /// <para>Дата рождения</para>
            /// </summary>
            public DateTime? BirthDate { get; set; }

            /// <summary>
            /// Due date / Invoice date
            /// <para>Срок платежа/дата выставления счета</para>
            /// </summary>
            public string? PaymTerm { get; set; }

            /// <summary>
            /// Payment period
            /// <para>Период оплаты</para>
            /// </summary>
            public string? PaymPeriod { get; set; }

            /// <summary>
            /// Payment type
            /// <para>Вид платежа</para>
            /// </summary>
            public string? Category { get; set; }

            /// <summary>
            /// Service code / meter name
            /// <para>Код услуги/название прибора учета</para>
            /// </summary>
            public string? ServiceName { get; set; }

            /// <summary>
            /// Metering device number
            /// <para>Номер прибора учета</para>
            /// </summary>
            public string? CounterId { get; set; }

            /// <summary>
            /// Meter reading
            /// <para>Показание прибора учета</para>
            /// </summary>
            public string? CounterVal { get; set; }

            /// <summary>
            /// Notification, accrual, account number
            /// <para>Номер извещения, начисления, счета</para>
            /// </summary>
            public string? QuittId { get; set; }

            /// <summary>
            /// Date of notification / accrual / invoice / resolution (for traffic police)
            /// <para>Дата извещения/начисления/счета/постановления (для ГИБДД)</para>
            /// </summary>
            public DateTime? QuittDate { get; set; }

            /// <summary>
            /// Institution number (educational, medical)
            /// <para>Номер учреждения (образовательного, медицинского)</para>
            /// </summary>
            public string? InstNum { get; set; }

            /// <summary>
            /// Kindergarten / school class number
            /// <para>Номер группы детсада/класса школы</para>
            /// </summary>
            public string? ClassNum { get; set; }

            /// <summary>
            /// Full name of the teacher, specialist providing the service
            /// <para>ФИО преподавателя, специалиста, оказывающего услугу</para>
            /// </summary>
            public string? SpecFio { get; set; }

            private string? _addAmount;

            /// <summary>
            /// Insurance / additional service amount / Penalty amount (in kopecks)
            /// <para>Сумма страховки/дополнительной услуги/Сумма пени (в копейках)</para>
            /// </summary>
            public string? AddAmount
            {
                get => _addAmount;
                set => _addAmount = value == null ? null : ValidateInput(value, nameof(AddAmount), @"\A[0-9]+\z");
            }

            /// <summary>
            /// Resolution number (for traffic police)
            /// <para>Номер постановления (для ГИБДД)</para>
            /// </summary>
            public string? RuleId { get; set; }

            /// <summary>
            /// Enforcement Proceedings Number
            /// <para>Номер исполнительного производства</para>
            /// </summary>
            public string? ExecId { get; set; }

            /// <summary>
            /// Type of payment code (for example, for payments to Rosreestr)
            /// <para>Код вида платежа (например, для платежей в адрес Росреестра)</para>
            /// </summary>
            public string? RegType { get; set; }

            /// <summary>
            /// Unique accrual identifier
            /// <para>Уникальный идентификатор начисления</para>
            /// </summary>
            public string? UIN { get; set; }

            /// <summary>
            /// The technical code recommended by the service provider. Maybe used by the receiving organization to call the appropriate processing IT system.
            /// <para>Технический код, рекомендуемый для заполнения поставщиком услуг. Может использоваться принимающей организацией для вызова соответствующей обрабатывающей ИТ-системы.</para>
            /// </summary>
            public TechCode? TechCode { get; set; }

            private List<string>? _customFields;

            /// <summary>
            /// Adds a provider-defined optional field to the payment payload.
            /// </summary>
            /// <param name="alias">A nonempty name made up of ASCII letters, digits, or underscores. Built-in field aliases are reserved.</param>
            /// <param name="value">The field value.</param>
            /// <remarks>
            /// Custom fields follow the built-in optional fields in the order they were added.
            /// A recipient uses the last occurrence when a custom alias is repeated, ignoring case.
            /// </remarks>
            /// <exception cref="ArgumentNullException"><paramref name="alias"/> or <paramref name="value"/> is null.</exception>
            /// <exception cref="ArgumentException"><paramref name="alias"/> is invalid or matches a built-in alias, ignoring case.</exception>
            public void AddCustomField(string alias, string value)
            {
                if (alias == null)
                    throw new ArgumentNullException(nameof(alias));
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (!Regex.IsMatch(alias, @"\A[A-Za-z0-9_]+\z"))
                    throw new ArgumentException("The alias must contain only ASCII letters, digits, or underscores.", nameof(alias));

                FieldInfo[] mandatoryFields = typeof(MandatoryFields).GetFields();
                PropertyInfo[] optionalFields = typeof(OptionalFields).GetProperties();
                if (mandatoryFields.Any(field => field.Name.Equals(alias, StringComparison.OrdinalIgnoreCase)) ||
                    optionalFields.Any(field => field.Name.Equals(alias, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("The alias matches a built-in payment field.", nameof(alias));

                (_customFields ??= new List<string>()).Add($"{alias}={value}");
            }

            internal void AppendCustomFieldsTo(List<string> fields)
            {
                if (_customFields != null)
                    fields.AddRange(_customFields);
            }
        }

#pragma warning disable CA1707 // Underscore in identifier
        /// <summary>
        /// (List of values of the technical code of the payment)
        /// <para>Перечень значений технического кода платежа</para>
        /// </summary>
        public enum TechCode
        {
            /// <summary>
            /// Mobile and landline telephone services
            /// <para>Мобильная связь и стационарный телефон</para>
            /// </summary>
            Мобильная_связь_стационарный_телефон = 01,

            /// <summary>
            /// Utility services (Housing and Communal Services)
            /// <para>Коммунальные услуги (ЖКХ)</para>
            /// </summary>
            Коммунальные_услуги_ЖКХAFN = 02,

            /// <summary>
            /// Traffic police, taxes, duties, and budget payments
            /// <para>ГИБДД, налоги, пошлины, бюджетные платежи</para>
            /// </summary>
            ГИБДД_налоги_пошлины_бюджетные_платежи = 03,

            /// <summary>
            /// Security services
            /// <para>Охранные услуги</para>
            /// </summary>
            Охранные_услуги = 04,

            /// <summary>
            /// Services provided by the Federal Migration Service
            /// <para>Услуги, оказываемые УФМС</para>
            /// </summary>
            Услуги_оказываемые_УФМС = 05,

            /// <summary>
            /// Pension Fund of the Russian Federation
            /// <para>Пенсионный фонд России (ПФР)</para>
            /// </summary>
            ПФР = 06,

            /// <summary>
            /// Loan repayment
            /// <para>Погашение кредитов</para>
            /// </summary>
            Погашение_кредитов = 07,

            /// <summary>
            /// Educational institutions
            /// <para>Образовательные учреждения</para>
            /// </summary>
            Образовательные_учреждения = 08,

            /// <summary>
            /// Internet and TV services
            /// <para>Интернет и телевидение</para>
            /// </summary>
            Интернет_и_ТВ = 09,

            /// <summary>
            /// Electronic money
            /// <para>Электронные деньги</para>
            /// </summary>
            Электронные_деньги = 10,

            /// <summary>
            /// Recreation and travel
            /// <para>Отдых и путешествия</para>
            /// </summary>
            Отдых_и_путешествия = 11,

            /// <summary>
            /// Investments and insurance
            /// <para>Инвестиции и страхование</para>
            /// </summary>
            Инвестиции_и_страхование = 12,

            /// <summary>
            /// Sports and health
            /// <para>Спорт и здоровье</para>
            /// </summary>
            Спорт_и_здоровье = 13,

            /// <summary>
            /// Charitable and public organizations
            /// <para>Благотворительные и общественные организации</para>
            /// </summary>
            Благотворительные_и_общественные_организации = 14,

            /// <summary>
            /// Other services
            /// <para>Прочие услуги</para>
            /// </summary>
            Прочие_услуги = 15
        }

        /// <summary>
        /// Specifies character sets for encoding the RussiaPaymentOrder payload.
        /// </summary>
        public enum CharacterSets
        {
            /// <summary>
            /// Windows-1251 encoding.
            /// </summary>
            windows_1251 = 1,

            /// <summary>
            /// UTF-8 encoding.
            /// </summary>
            utf_8 = 2,

            /// <summary>
            /// KOI8-R encoding.
            /// </summary>
            koi8_r = 3
        }
#pragma warning restore CA1707 // Underscore in identifier

        /// <summary>
        /// Represents errors that occur during the generation of a RussiaPaymentOrder payload.
        /// </summary>
        public class RussiaPaymentOrderException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="RussiaPaymentOrderException"/> class with a specified error message.
            /// </summary>
            /// <param name="message">The message that describes the error.</param>
            public RussiaPaymentOrderException(string message)
                : base(message)
            {
            }
        }

    }
}
