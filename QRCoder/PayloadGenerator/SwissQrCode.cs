namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates the payload for a SwissQrCode.
    /// </summary>
    public class SwissQrCode : Payload
    {
        //Keep in mind, that the ECC level has to be set to "M" when generating a SwissQrCode!
        //SwissQrCode specification:
        //    - (de) https://www.paymentstandards.ch/dam/downloads/ig-qr-bill-de.pdf
        //    - (en) https://www.paymentstandards.ch/dam/downloads/ig-qr-bill-en.pdf
        //Changes between version 1.0 and 2.0: https://www.paymentstandards.ch/dam/downloads/change-documentation-qrr-de.pdf

        // SIX Swiss QR-bill implementation guidelines, section 4.1.1.
        private const string CHARSET_PATTERN = @"\A[\u0020-\u007E\u00A0-\u00FF\u0100-\u017F\u0218-\u021B\u20AC]*\z";
        private static readonly char[] _lineBreakCharacters = { '\r', '\n' };
        private readonly string _br = "\r\n";
        private readonly string? _alternativeProcedure1, _alternativeProcedure2;
        private readonly Iban _iban;
        private readonly decimal? _amount;
        private readonly Contact _creditor;
        private readonly Contact? _ultimateCreditor, _debitor;
        private readonly Currency _currency;
        private readonly DateTime? _requestedDateOfPayment;
        private readonly Reference _reference;
        private readonly AdditionalInformation _additionalInformation;

        /// <inheritdoc/>
        public override QRCodeGenerator.ECCLevel EccLevel => QRCodeGenerator.ECCLevel.M;
        /// <inheritdoc/>
        public override QRCodeGenerator.EciMode EciMode => QRCodeGenerator.EciMode.Utf8;

        /// <summary>
        /// Generates the payload for a Swiss QR Code in accordance with the version 2.4 guidelines.
        /// </summary>
        /// <param name="iban">IBAN object</param>
        /// <param name="currency">Currency (either EUR or CHF)</param>
        /// <param name="creditor">Creditor (payee) information</param>
        /// <param name="reference">Reference information</param>
        /// <param name="additionalInformation">Additional information for the QR code</param>
        /// <param name="debitor">Debitor (payer) information</param>
        /// <param name="amount">Amount</param>
        /// <param name="requestedDateOfPayment">Requested date of debitor's payment</param>
        /// <param name="ultimateCreditor">Ultimate creditor information (use only in consultation with your bank - for future use only!)</param>
        /// <param name="alternativeProcedure1">Optional command for alternative processing mode - line 1</param>
        /// <param name="alternativeProcedure2">Optional command for alternative processing mode - line 2</param>
        public SwissQrCode(Iban iban, Currency currency, Contact creditor, Reference reference, AdditionalInformation? additionalInformation = null, Contact? debitor = null, decimal? amount = null, DateTime? requestedDateOfPayment = null, Contact? ultimateCreditor = null, string? alternativeProcedure1 = null, string? alternativeProcedure2 = null)
            : this(GuidelinesVersion.V24, iban, currency, creditor, reference, additionalInformation, debitor, amount, requestedDateOfPayment, ultimateCreditor, alternativeProcedure1, alternativeProcedure2)
        {
        }

        /// <summary>
        /// Generates a Swiss QR Code using the requested edition of the SIX QR-bill guidelines.
        /// </summary>
        /// <param name="guidelines">Edition of the implementation guidelines.</param>
        /// <param name="iban">IBAN object.</param>
        /// <param name="currency">Currency (EUR or CHF).</param>
        /// <param name="creditor">Creditor (payee) information.</param>
        /// <param name="reference">Reference information.</param>
        /// <param name="additionalInformation">Additional information for the QR code.</param>
        /// <param name="debitor">Debtor (payer) information.</param>
        /// <param name="amount">Amount.</param>
        /// <param name="requestedDateOfPayment">Requested date of the debtor's payment.</param>
        /// <param name="ultimateCreditor">Ultimate creditor information, reserved for future use.</param>
        /// <param name="alternativeProcedure1">Optional command for the first alternative procedure.</param>
        /// <param name="alternativeProcedure2">Optional command for the second alternative procedure.</param>
        public SwissQrCode(GuidelinesVersion guidelines, Iban iban, Currency currency, Contact creditor, Reference reference, AdditionalInformation? additionalInformation = null, Contact? debitor = null, decimal? amount = null, DateTime? requestedDateOfPayment = null, Contact? ultimateCreditor = null, string? alternativeProcedure1 = null, string? alternativeProcedure2 = null)
        {
            _iban = iban;

            _creditor = creditor;
            _ultimateCreditor = ultimateCreditor;

            _additionalInformation = additionalInformation ?? new AdditionalInformation();

            if (amount is < 0m or > 999999999.99m or > 0m and < 0.01m)
                throw new SwissQrCodeException("Amount must be zero for notifications or between 0.01 and 999999999.99.");
            _amount = amount;

            _currency = currency;
            _requestedDateOfPayment = requestedDateOfPayment;
            if (!creditor.IsStructuredAddress || debitor is { IsStructuredAddress: false })
                throw new SwissQrCodeException("Swiss QR bills require structured creditor and debtor addresses.");
            _debitor = debitor;

            if (iban.IsQrIban && reference.RefType != Reference.ReferenceType.QRR)
                throw new SwissQrCodeException("If QR-IBAN is used, you have to choose \"QRR\" as reference type!");
            if (!iban.IsQrIban && reference.RefType == Reference.ReferenceType.QRR)
                throw new SwissQrCodeException("If non QR-IBAN is used, you have to choose either \"SCOR\" or \"NON\" as reference type!");
            if (guidelines is not (GuidelinesVersion.V23 or GuidelinesVersion.V24))
                throw new ArgumentOutOfRangeException(nameof(guidelines));
            if (guidelines == GuidelinesVersion.V24 && currency == Currency.EUR && iban.IsQrIban)
                throw new SwissQrCodeException("Version 2.4 requires an ordinary IBAN for invoices in EUR.");
            _reference = reference;

            if (alternativeProcedure1 != null && alternativeProcedure1.Length > 100)
                throw new SwissQrCodeException("Alternative procedure information block 1 must be shorter than 101 chars.");
            if (ContainsLineBreak(alternativeProcedure1))
                throw new SwissQrCodeException("Alternative procedure information block 1 must not contain line breaks.");
            if (alternativeProcedure1 != null && !Regex.IsMatch(alternativeProcedure1, CHARSET_PATTERN))
                throw new SwissQrCodeException("Alternative procedure information block 1 contains characters outside the Swiss QR Code character set.");
            _alternativeProcedure1 = alternativeProcedure1;
            if (alternativeProcedure2 != null && alternativeProcedure2.Length > 100)
                throw new SwissQrCodeException("Alternative procedure information block 2 must be shorter than 101 chars.");
            if (ContainsLineBreak(alternativeProcedure2))
                throw new SwissQrCodeException("Alternative procedure information block 2 must not contain line breaks.");
            if (alternativeProcedure2 != null && !Regex.IsMatch(alternativeProcedure2, CHARSET_PATTERN))
                throw new SwissQrCodeException("Alternative procedure information block 2 contains characters outside the Swiss QR Code character set.");
            _alternativeProcedure2 = alternativeProcedure2;
        }

        /// <summary>
        /// Edition of the Swiss QR-bill implementation guidelines.
        /// </summary>
        public enum GuidelinesVersion
        {
            /// <summary>Edition 2.3, available during the SIX transition period.</summary>
            V23,
            /// <summary>Edition 2.4, the default for new QR bills.</summary>
            V24
        }

        private static bool ContainsLineBreak(string? value)
            => value != null && value.IndexOfAny(_lineBreakCharacters) >= 0;

        /// <summary>
        /// Represents additional information for the SwissQrCode.
        /// </summary>
        public class AdditionalInformation
        {
            private readonly string? _unstructuredMessage, _billInformation;

            /// <summary>
            /// Creates an additional information object. Both parameters are optional and must be shorter than 141 chars in combination.
            /// </summary>
            /// <param name="unstructuredMessage">Unstructured text message</param>
            /// <param name="billInformation">Bill information</param>
            public AdditionalInformation(string? unstructuredMessage = null, string? billInformation = null)
            {
                if (((unstructuredMessage != null ? unstructuredMessage.Length : 0) + (billInformation != null ? billInformation.Length : 0)) > 140)
                    throw new SwissQrCodeAdditionalInformationException("Unstructured message and bill information must be shorter than 141 chars in total/combined.");
                if (ContainsLineBreak(unstructuredMessage))
                    throw new SwissQrCodeAdditionalInformationException("Unstructured message must not contain line breaks.");
                if (ContainsLineBreak(billInformation))
                    throw new SwissQrCodeAdditionalInformationException("Bill information must not contain line breaks.");
                if (unstructuredMessage != null && !Regex.IsMatch(unstructuredMessage, CHARSET_PATTERN))
                    throw new SwissQrCodeAdditionalInformationException("Unstructured message contains characters outside the Swiss QR Code character set.");
                if (billInformation != null && !Regex.IsMatch(billInformation, CHARSET_PATTERN))
                    throw new SwissQrCodeAdditionalInformationException("Bill information contains characters outside the Swiss QR Code character set.");
                _unstructuredMessage = unstructuredMessage;
                _billInformation = billInformation;
                Trailer = "EPD";
            }

            /// <summary>
            /// Gets the unstructured message.
            /// </summary>
            public string? UnstructureMessage => string.IsNullOrEmpty(_unstructuredMessage) ? null : _unstructuredMessage;

            /// <summary>
            /// Gets the bill information.
            /// </summary>
            public string? BillInformation => string.IsNullOrEmpty(_billInformation) ? null : _billInformation;

            /// <summary>
            /// Gets the trailer.
            /// </summary>
            public string Trailer { get; }


            /// <summary>
            /// Represents exceptions specific to SwissQrCode additional information.
            /// </summary>
            public class SwissQrCodeAdditionalInformationException : Exception
            {
                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeAdditionalInformationException"/> class.
                /// </summary>
                public SwissQrCodeAdditionalInformationException()
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeAdditionalInformationException"/> class with a specified error message.
                /// </summary>
                /// <param name="message">The message that describes the error.</param>
                public SwissQrCodeAdditionalInformationException(string message)
                    : base(message)
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeAdditionalInformationException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
                /// </summary>
                /// <param name="message">The error message that explains the reason for the exception.</param>
                /// <param name="inner">The exception that is the cause of the current exception.</param>
                public SwissQrCodeAdditionalInformationException(string message, Exception inner)
                    : base(message, inner)
                {
                }
            }
        }

        /// <summary>
        /// Represents reference information for the SwissQrCode.
        /// </summary>
        public class Reference
        {
            private readonly string? _reference;
            private readonly ReferenceTextType? _referenceTextType;

            /// <summary>
            /// Creates a reference object which must be passed to the SwissQrCode instance
            /// </summary>
            /// <param name="referenceType">Type of the reference (QRR, SCOR or NON)</param>
            /// <param name="reference">Reference text</param>
            /// <param name="referenceTextType">Type of the reference text (QR-reference or Creditor Reference)</param>
            public Reference(ReferenceType referenceType, string? reference = null, ReferenceTextType? referenceTextType = null)
            {
                RefType = referenceType;
                _referenceTextType = referenceTextType;

                if (referenceType == ReferenceType.NON)
                {
                    if (reference != null)
                        throw new SwissQrCodeReferenceException("Reference is only allowed when referenceType not equals \"NON\"");
                    return;
                }

                if (string.IsNullOrEmpty(reference))
                    throw new SwissQrCodeReferenceException("A reference is required for QRR and SCOR.");
                if (referenceTextType == null)
                    throw new SwissQrCodeReferenceException("You have to set an ReferenceTextType when using the reference text.");

                if (referenceType == ReferenceType.QRR && referenceTextType == ReferenceTextType.QrReference)
                {
                    if (reference!.Length > 27)
                        throw new SwissQrCodeReferenceException("QR-references have to be shorter than 28 chars.");
                    if (!Regex.IsMatch(reference, @"\A[0-9]+\z"))
                        throw new SwissQrCodeReferenceException("QR-reference must exist out of digits only.");
                    if (reference.Length < 27)
                        throw new SwissQrCodeReferenceException("QR-references must be 27 digits long.");
                    if (reference == "000000000000000000000000000" || !ChecksumMod10(reference))
                        throw new SwissQrCodeReferenceException("QR-references is invalid. Checksum error.");
                }
                else if (referenceType == ReferenceType.SCOR && referenceTextType == ReferenceTextType.CreditorReferenceIso11649)
                {
                    if (reference!.Length > 25)
                        throw new SwissQrCodeReferenceException("Creditor references (ISO 11649) have to be shorter than 26 chars.");
                    if (ContainsLineBreak(reference))
                        throw new SwissQrCodeReferenceException("Reference text must not contain line breaks.");
                    if (!Regex.IsMatch(reference, @"\A[Rr][Ff][0-9]{2}[A-Za-z0-9]{1,21}\z"))
                        throw new SwissQrCodeReferenceException("Creditor references must start with RF, followed by two check digits and 1 to 21 alphanumeric characters.");
                    reference = reference.ToUpperInvariant();
                    if (!IsValidCreditorReference(reference))
                        throw new SwissQrCodeReferenceException("Creditor reference is invalid. Checksum error.");
                }
                else
                {
                    throw new SwissQrCodeReferenceException("The reference text type must match the reference type.");
                }

                _reference = reference;
            }

            private static bool IsValidCreditorReference(string reference)
            {
                int checkDigits = (reference[2] - '0') * 10 + reference[3] - '0';
                if (checkDigits is < 2 or > 98)
                    return false;

                int remainder = 0;
                for (int i = 0; i < reference.Length; i++)
                {
                    char character = reference[(i + 4) % reference.Length];
                    if (character <= '9')
                        remainder = (remainder * 10 + character - '0') % 97;
                    else
                        remainder = (remainder * 100 + character - 'A' + 10) % 97;
                }

                return remainder == 1;
            }

            /// <summary>
            /// Gets the reference type.
            /// </summary>
            public ReferenceType RefType { get; }

            /// <summary>
            /// Gets the reference text.
            /// </summary>
            public string? ReferenceText => string.IsNullOrEmpty(_reference) ? null : _reference;

            /// <summary>
            /// Reference type. A QR-IBAN requires QRR, while an ordinary IBAN accepts SCOR or NON.
            /// </summary>
            public enum ReferenceType
            {
                /// <summary>
                /// QR Reference
                /// </summary>
                QRR,
                /// <summary>
                /// Creditor Reference
                /// </summary>
                SCOR,
                /// <summary>
                /// No Reference
                /// </summary>
                NON
            }

            /// <summary>
            /// Represents the text type for the reference.
            /// </summary>
            public enum ReferenceTextType
            {
                /// <summary>
                /// QR Reference Text
                /// </summary>
                QrReference,
                /// <summary>
                /// Creditor Reference ISO 11649
                /// </summary>
                CreditorReferenceIso11649
            }

            /// <summary>
            /// Represents exceptions specific to SwissQrCode references.
            /// </summary>
            public class SwissQrCodeReferenceException : Exception
            {
                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeReferenceException"/> class.
                /// </summary>
                public SwissQrCodeReferenceException()
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeReferenceException"/> class with a specified error message.
                /// </summary>
                /// <param name="message">The message that describes the error.</param>
                public SwissQrCodeReferenceException(string message)
                    : base(message)
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeReferenceException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
                /// </summary>
                /// <param name="message">The error message that explains the reason for the exception.</param>
                /// <param name="inner">The exception that is the cause of the current exception.</param>
                public SwissQrCodeReferenceException(string message, Exception inner)
                    : base(message, inner)
                {
                }
            }
        }

        /// <summary>
        /// Represents an IBAN with type information.
        /// </summary>
        public class Iban
        {
            private readonly string _iban;
            private readonly IbanType _ibanType;

            /// <summary>
            /// IBAN object with type information
            /// </summary>
            /// <param name="iban">IBAN</param>
            /// <param name="ibanType">Type of IBAN (normal or QR-IBAN)</param>
            public Iban(string iban, IbanType ibanType)
            {
                if (ibanType == IbanType.Iban && !IsValidIban(iban))
                    throw new SwissQrCodeIbanException("The IBAN entered isn't valid.");
                if (ibanType == IbanType.QrIban && !IsValidQRIban(iban))
                    throw new SwissQrCodeIbanException("The QR-IBAN entered isn't valid.");
                if (!iban.StartsWith("CH", StringComparison.Ordinal) && !iban.StartsWith("LI", StringComparison.Ordinal))
                    throw new SwissQrCodeIbanException("The IBAN must start with \"CH\" or \"LI\".");
                string compactIban = iban.Replace("-", "").Replace(" ", "");
                if (compactIban.Length != 21)
                    throw new SwissQrCodeIbanException("A Swiss QR-bill IBAN must contain 21 characters.");
                if (ibanType == IbanType.Iban && IsValidQRIban(compactIban))
                    throw new SwissQrCodeIbanException("This IBAN contains a QR-IID. Pass IbanType.QrIban.");
                _iban = compactIban;
                _ibanType = ibanType;
            }

            /// <summary>
            /// Gets a value indicating whether this is a QR-IBAN.
            /// </summary>
            public bool IsQrIban => _ibanType == IbanType.QrIban;

            /// <summary>
            /// Converts the IBAN object to its string representation.
            /// </summary>
            /// <returns>A string representation of the IBAN.</returns>
            public override string ToString()
                => _iban.Replace("-", "").Replace("\n", "").Replace(" ", "");

            /// <summary>
            /// Represents the type of IBAN.
            /// </summary>
            public enum IbanType
            {
                /// <summary>
                /// Regular IBAN
                /// </summary>
                Iban,
                /// <summary>
                /// QR-IBAN
                /// </summary>
                QrIban
            }

            /// <summary>
            /// Represents exceptions specific to SwissQrCode IBANs.
            /// </summary>
            public class SwissQrCodeIbanException : Exception
            {
                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeIbanException"/> class.
                /// </summary>
                public SwissQrCodeIbanException()
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeIbanException"/> class with a specified error message.
                /// </summary>
                /// <param name="message">The message that describes the error.</param>
                public SwissQrCodeIbanException(string message)
                    : base(message)
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeIbanException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
                /// </summary>
                /// <param name="message">The error message that explains the reason for the exception.</param>
                /// <param name="inner">The exception that is the cause of the current exception.</param>
                public SwissQrCodeIbanException(string message, Exception inner)
                    : base(message, inner)
                {
                }
            }
        }

        /// <summary>
        /// Represents contact information.
        /// </summary>
        public class Contact
        {
            private static readonly HashSet<string> _twoLetterCodes = ValidTwoLetterCodes();
            private readonly string _br = "\r\n";
            private readonly string _name, _zipCode, _city, _country;
            private readonly string? _streetOrAddressline1, _houseNumberOrAddressline2;
            private readonly AddressType _adrType;

            internal bool IsStructuredAddress => _adrType == AddressType.StructuredAddress;

            /// <summary>
            /// Contact type. Can be used for payee, ultimate payee, etc. with address in structured mode (S).
            /// </summary>
            /// <param name="name">Last name or company (optional first name)</param>
            /// <param name="zipCode">Zip-/Postcode</param>
            /// <param name="city">City name</param>
            /// <param name="country">Two-letter country code as defined in ISO 3166-1</param>
            /// <param name="street">Streetname without house number</param>
            /// <param name="houseNumber">House number</param>
            [Obsolete("This constructor is deprecated. Use WithStructuredAddress instead.")]
            public Contact(string name, string zipCode, string city, string country, string? street = null, string? houseNumber = null) : this(name, zipCode, city, country, street, houseNumber, AddressType.StructuredAddress)
            {
            }


            /// <summary>
            /// Contact type. Can be used for payee, ultimate payee, etc. with address in combined mode (K).
            /// </summary>
            /// <param name="name">Last name or company (optional first name)</param>
            /// <param name="country">Two-letter country code as defined in ISO 3166-1</param>
            /// <param name="addressLine1">Adress line 1</param>
            /// <param name="addressLine2">Adress line 2</param>
            [Obsolete("This constructor is deprecated. Use WithCombinedAddress instead.")]
            public Contact(string name, string country, string addressLine1, string addressLine2) : this(name, null, null, country, addressLine1, addressLine2, AddressType.CombinedAddress)
            {
            }

            /// <summary>
            /// Creates a contact with structured address.
            /// </summary>
            public static Contact WithStructuredAddress(string name, string zipCode, string city, string country, string? street = null, string? houseNumber = null)
                => new Contact(name, zipCode, city, country, street, houseNumber, AddressType.StructuredAddress);

            /// <summary>
            /// Creates a contact with combined address.
            /// </summary>
            public static Contact WithCombinedAddress(string name, string country, string addressLine1, string addressLine2)
                => new Contact(name, null, null, country, addressLine1, addressLine2, AddressType.CombinedAddress);


            private Contact(string name, string? zipCode, string? city, string country, string? streetOrAddressline1, string? houseNumberOrAddressline2, AddressType addressType)
            {
                _adrType = addressType;

                if (string.IsNullOrEmpty(name))
                    throw new SwissQrCodeContactException("Name must not be empty.");
                if (name.Length > 70)
                    throw new SwissQrCodeContactException("Name must be shorter than 71 chars.");
                if (!Regex.IsMatch(name, CHARSET_PATTERN))
                    throw new SwissQrCodeContactException("Name contains characters outside the Swiss QR Code character set.");
                _name = name;

                if (AddressType.StructuredAddress == _adrType)
                {
                    if (!string.IsNullOrEmpty(streetOrAddressline1) && (streetOrAddressline1!.Length > 70))
                        throw new SwissQrCodeContactException("Street must be shorter than 71 chars.");
                    if (!string.IsNullOrEmpty(streetOrAddressline1) && !Regex.IsMatch(streetOrAddressline1, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("Street contains characters outside the Swiss QR Code character set.");
                    _streetOrAddressline1 = streetOrAddressline1;

                    if (!string.IsNullOrEmpty(houseNumberOrAddressline2) && houseNumberOrAddressline2!.Length > 16)
                        throw new SwissQrCodeContactException("House number must be shorter than 17 chars.");
                    if (!string.IsNullOrEmpty(houseNumberOrAddressline2) && !Regex.IsMatch(houseNumberOrAddressline2, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("House number contains characters outside the Swiss QR Code character set.");
                    _houseNumberOrAddressline2 = houseNumberOrAddressline2;
                }
                else
                {
                    if (!string.IsNullOrEmpty(streetOrAddressline1) && (streetOrAddressline1!.Length > 70))
                        throw new SwissQrCodeContactException("Address line 1 must be shorter than 71 chars.");
                    if (!string.IsNullOrEmpty(streetOrAddressline1) && !Regex.IsMatch(streetOrAddressline1, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("Address line 1 contains characters outside the Swiss QR Code character set.");
                    _streetOrAddressline1 = streetOrAddressline1;

                    if (string.IsNullOrEmpty(houseNumberOrAddressline2))
                        throw new SwissQrCodeContactException("Address line 2 must be provided for combined addresses (address line-based addresses).");
                    if (!string.IsNullOrEmpty(houseNumberOrAddressline2) && (houseNumberOrAddressline2!.Length > 70))
                        throw new SwissQrCodeContactException("Address line 2 must be shorter than 71 chars.");
                    if (!string.IsNullOrEmpty(houseNumberOrAddressline2) && !Regex.IsMatch(houseNumberOrAddressline2, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("Address line 2 contains characters outside the Swiss QR Code character set.");
                    _houseNumberOrAddressline2 = houseNumberOrAddressline2;
                }

                if (AddressType.StructuredAddress == _adrType)
                {
                    if (string.IsNullOrEmpty(zipCode))
                        throw new SwissQrCodeContactException("Zip code must not be empty.");
                    if (zipCode!.Length > 16)
                        throw new SwissQrCodeContactException("Zip code must be shorter than 17 chars.");
                    if (!Regex.IsMatch(zipCode, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("Zip code contains characters outside the Swiss QR Code character set.");
                    _zipCode = zipCode;

                    if (string.IsNullOrEmpty(city))
                        throw new SwissQrCodeContactException("City must not be empty.");
                    if (city!.Length > 35)
                        throw new SwissQrCodeContactException("City name must be shorter than 36 chars.");
                    if (!Regex.IsMatch(city, CHARSET_PATTERN))
                        throw new SwissQrCodeContactException("City name contains characters outside the Swiss QR Code character set.");
                    _city = city;
                }
                else
                {
                    _zipCode = _city = string.Empty;
                }

                if (!IsValidTwoLetterCode(country))
                    throw new SwissQrCodeContactException("Country must be a valid \"two letter\" country code as defined by ISO 3166-1, but it isn't.");

                _country = country;
            }

            private static bool IsValidTwoLetterCode(string code) => _twoLetterCodes.Contains(code);

            private static HashSet<string> ValidTwoLetterCodes()
            {
                string[] codes = new string[] { "AF", "AL", "DZ", "AS", "AD", "AO", "AI", "AQ", "AG", "AR", "AM", "AW", "AU", "AT", "AZ", "BS", "BH", "BD", "BB", "BY", "BE", "BZ", "BJ", "BM", "BT", "BO", "BQ", "BA", "BW", "BV", "BR", "IO", "BN", "BG", "BF", "BI", "CV", "KH", "CM", "CA", "KY", "CF", "TD", "CL", "CN", "CX", "CC", "CO", "KM", "CG", "CD", "CK", "CR", "CI", "HR", "CU", "CW", "CY", "CZ", "DK", "DJ", "DM", "DO", "EC", "EG", "SV", "GQ", "ER", "EE", "SZ", "ET", "FK", "FO", "FJ", "FI", "FR", "GF", "PF", "TF", "GA", "GM", "GE", "DE", "GH", "GI", "GR", "GL", "GD", "GP", "GU", "GT", "GG", "GN", "GW", "GY", "HT", "HM", "VA", "HN", "HK", "HU", "IS", "IN", "ID", "IR", "IQ", "IE", "IM", "IL", "IT", "JM", "JP", "JE", "JO", "KZ", "KE", "KI", "KP", "KR", "KW", "KG", "LA", "LV", "LB", "LS", "LR", "LY", "LI", "LT", "LU", "MO", "MG", "MW", "MY", "MV", "ML", "MT", "MH", "MQ", "MR", "MU", "YT", "MX", "FM", "MD", "MC", "MN", "ME", "MS", "MA", "MZ", "MM", "NA", "NR", "NP", "NL", "NC", "NZ", "NI", "NE", "NG", "NU", "NF", "MP", "MK", "NO", "OM", "PK", "PW", "PS", "PA", "PG", "PY", "PE", "PH", "PN", "PL", "PT", "PR", "QA", "RE", "RO", "RU", "RW", "BL", "SH", "KN", "LC", "MF", "PM", "VC", "WS", "SM", "ST", "SA", "SN", "RS", "SC", "SL", "SG", "SX", "SK", "SI", "SB", "SO", "ZA", "GS", "SS", "ES", "LK", "SD", "SR", "SJ", "SE", "CH", "SY", "TW", "TJ", "TZ", "TH", "TL", "TG", "TK", "TO", "TT", "TN", "TR", "TM", "TC", "TV", "UG", "UA", "AE", "GB", "US", "UM", "UY", "UZ", "VU", "VE", "VN", "VG", "VI", "WF", "EH", "YE", "ZM", "ZW", "AX", "XK" };
                return new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
            }

            /// <summary>
            /// Returns a string that represents the contact information in the format required for Swiss QR codes.
            /// </summary>
            /// <returns>A string representing the contact information.</returns>
            public override string ToString()
            {
                var contactData = new StringBuilder();
                contactData.AppendInvariant($"{(AddressType.StructuredAddress == _adrType ? "S" : "K")}{_br}"); //AdrTp
                contactData.AppendInvariant($"{_name.Replace("\n", "")}{_br}"); //Name
                contactData.AppendInvariant($"{(!string.IsNullOrEmpty(_streetOrAddressline1) ? _streetOrAddressline1!.Replace("\n", "") : string.Empty)}{_br}"); //StrtNmOrAdrLine1
                contactData.AppendInvariant($"{(!string.IsNullOrEmpty(_houseNumberOrAddressline2) ? _houseNumberOrAddressline2!.Replace("\n", "") : string.Empty)}{_br}"); //BldgNbOrAdrLine2
                contactData.AppendInvariant($"{_zipCode.Replace("\n", "")}{_br}"); //PstCd
                contactData.AppendInvariant($"{_city.Replace("\n", "")}{_br}"); //TwnNm
                contactData.AppendInvariant($"{_country}{_br}"); //Ctry
                return contactData.ToString();
            }

            /// <summary>
            /// Defines the type of address.
            /// </summary>
            public enum AddressType
            {
                /// <summary>
                /// Structured Address
                /// </summary>
                StructuredAddress,
                /// <summary>
                /// Combined Address
                /// </summary>
                CombinedAddress
            }

            /// <summary>
            /// Represents errors that occur during the creation of a Swiss QR code contact.
            /// </summary>
            public class SwissQrCodeContactException : Exception
            {
                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeContactException"/> class.
                /// </summary>
                public SwissQrCodeContactException()
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeContactException"/> class with a specified error message.
                /// </summary>
                /// <param name="message">The message that describes the error.</param>
                public SwissQrCodeContactException(string message)
                    : base(message)
                {
                }

                /// <summary>
                /// Initializes a new instance of the <see cref="SwissQrCodeContactException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
                /// </summary>
                /// <param name="message">The error message that explains the reason for the exception.</param>
                /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
                public SwissQrCodeContactException(string message, Exception inner)
                    : base(message, inner)
                {
                }
            }
        }

        /// <summary>
        /// Returns a string that represents the entire Swiss QR code payload.
        /// </summary>
        /// <returns>A string representing the Swiss QR code payload.</returns>
        public override string ToString()
        {
            static void AppendEmptyAddressLines(StringBuilder builder, string lineBreak, int count)
            {
                for (int i = 0; i < count; i++)
                    builder.Append(lineBreak);
            }

            //Header "logical" element
            var swissQrCodePayload = new StringBuilder();
            swissQrCodePayload.AppendInvariant($"SPC{_br}"); //QRType
            swissQrCodePayload.AppendInvariant($"0200{_br}"); //Version
            swissQrCodePayload.AppendInvariant($"1{_br}"); //Coding

            //CdtrInf "logical" element
            swissQrCodePayload.AppendInvariant($"{_iban}{_br}"); //IBAN

            //Cdtr "logical" element
            swissQrCodePayload.Append(_creditor.ToString());

            //UltmtCdtr "logical" element
            //Since version 2.0 ultimate creditor was marked as "for future use" and has to be delivered empty in any case!
            AppendEmptyAddressLines(swissQrCodePayload, _br, 7);

            //CcyAmtDate "logical" element
            //Amoutn has to use . as decimal seperator in any case. See https://www.paymentstandards.ch/dam/downloads/ig-qr-bill-en.pdf page 27.
            swissQrCodePayload.AppendInvariant($"{_amount:0.00}{_br}"); //Amt
            swissQrCodePayload.AppendInvariant($"{_currency}{_br}"); //Ccy
            //Removed in S-QR version 2.0
            //swissQrCodePayload.AppendInvariant($"{(requestedDateOfPayment != null ? ((DateTime)requestedDateOfPayment).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty)}{_br}"); //ReqdExctnDt

            //UltmtDbtr "logical" element
            if (_debitor != null)
                swissQrCodePayload.Append(_debitor.ToString());
            else
                AppendEmptyAddressLines(swissQrCodePayload, _br, 7);

            //RmtInf "logical" element
            swissQrCodePayload.AppendInvariant($"{_reference.RefType}{_br}"); //Tp
            swissQrCodePayload.AppendInvariant($"{(!string.IsNullOrEmpty(_reference.ReferenceText) ? _reference.ReferenceText : string.Empty)}{_br}"); //Ref

            //AddInf "logical" element
            swissQrCodePayload.AppendInvariant($"{(!string.IsNullOrEmpty(_additionalInformation.UnstructureMessage) ? _additionalInformation.UnstructureMessage : string.Empty)}{_br}"); //Ustrd
            swissQrCodePayload.AppendInvariant($"{_additionalInformation.Trailer}{_br}"); //Trailer
            // SIX section 4.1.4 allows additional fields to be omitted only at the end.
            if (_additionalInformation.BillInformation != null || !string.IsNullOrEmpty(_alternativeProcedure1) || !string.IsNullOrEmpty(_alternativeProcedure2))
                swissQrCodePayload.AppendInvariant($"{_additionalInformation.BillInformation}{_br}"); //StrdBkgInf

            //AltPmtInf "logical" element
            if (!string.IsNullOrEmpty(_alternativeProcedure1))
                swissQrCodePayload.AppendInvariant($"{_alternativeProcedure1}{_br}"); //AltPmt
            if (!string.IsNullOrEmpty(_alternativeProcedure2))
                swissQrCodePayload.AppendInvariant($"{_alternativeProcedure2}{_br}"); //AltPmt

            string result = swissQrCodePayload.ToString();

            //S-QR specification 2.0, chapter 4.2.3
            if (result.EndsWith(_br, StringComparison.Ordinal))
                result = result.Remove(result.Length - _br.Length);

            return result;
        }




        /// <summary>
        /// ISO 4217 currency codes.
        /// </summary>
        public enum Currency
        {
            /// <summary>
            /// Swiss Franc
            /// </summary>
            CHF = 756,
            /// <summary>
            /// Euro
            /// </summary>
            EUR = 978
        }

        /// <summary>
        /// Represents errors that occur during Swiss QR Code generation.
        /// </summary>
        public class SwissQrCodeException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="SwissQrCodeException"/> class.
            /// </summary>
            public SwissQrCodeException()
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="SwissQrCodeException"/> class with a specified error message.
            /// </summary>
            /// <param name="message">The message that describes the error.</param>
            public SwissQrCodeException(string message)
                : base(message)
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="SwissQrCodeException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
            /// </summary>
            /// <param name="message">The error message that explains the reason for the exception.</param>
            /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
            public SwissQrCodeException(string message, Exception inner)
                : base(message, inner)
            {
            }
        }
    }
}
