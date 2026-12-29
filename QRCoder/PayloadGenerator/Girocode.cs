namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates the payload for a Girocode (QR-Code with credit transfer information).
    /// </summary>
    public class Girocode : Payload
    {
        //Keep in mind, that the ECC level has to be set to "M" when generating a Girocode!
        //Girocode specification: http://www.europeanpaymentscouncil.eu/index.cfm/knowledge-bank/epc-documents/quick-response-code-guidelines-to-enable-data-capture-for-the-initiation-of-a-sepa-credit-transfer/epc069-12-quick-response-code-guidelines-to-enable-data-capture-for-the-initiation-of-a-sepa-credit-transfer1/

        private static readonly char[] _lineBreakCharacters = { '\r', '\n' };
        private readonly string _br = "\n";
        private readonly string _iban, _bic, _name, _purposeOfCreditTransfer, _remittanceInformation, _messageToGirocodeUser;
        private readonly decimal? _amount;
        private readonly GirocodeVersion _version;
        private readonly GirocodeEncoding _encoding;
        private readonly TypeOfRemittance _typeOfRemittance;

        /// <summary>
        /// Gets the ECC level required for Girocode, which is always set to M.
        /// </summary>
        public override QRCodeGenerator.ECCLevel EccLevel => QRCodeGenerator.ECCLevel.M;

        /// <summary>
        /// Gets the character encoding declared by the Girocode payload.
        /// </summary>
        public override Encoding TextEncoding => DeclaredEncoding;

        /// <summary>
        /// Gets the ECI mode. Girocode declares its character set in the payload.
        /// </summary>
        public override QRCodeGenerator.EciMode EciMode => QRCodeGenerator.EciMode.NoEci;

        private Encoding DeclaredEncoding => Encoding.GetEncoding(_encoding.ToString().Replace("_", "-"));

        /// <summary>
        /// Initializes a new instance of the <see cref="Girocode"/> class, which contains a payload for a Girocode (QR-Code with credit transfer information).
        /// </summary>
        /// <param name="iban">Account number of the Beneficiary. Only IBAN is allowed.</param>
        /// <param name="bic">BIC of the Beneficiary Bank.</param>
        /// <param name="name">Name of the Beneficiary.</param>
        /// <param name="amount">Amount of the Credit Transfer in Euro, from 0.01 to 999999999.99 inclusive, with at most two decimal places.</param>
        /// <param name="remittanceInformation">Remittance Information (Purpose-/reference text). (optional)</param>
        /// <param name="typeOfRemittance">Type of remittance information. Either structured (e.g. ISO 11649 RF Creditor Reference) and max. 35 chars or unstructured and max. 140 chars.</param>
        /// <param name="purposeOfCreditTransfer">Purpose of the Credit Transfer (optional)</param>
        /// <param name="messageToGirocodeUser">Beneficiary to originator information. (optional)</param>
        /// <param name="version">Girocode version. Either 001 or 002. Default: 001.</param>
        /// <param name="encoding">Encoding of the Girocode payload. Default: ISO-8859-1</param>
        /// <exception cref="GirocodeException">Thrown when the input values are not valid according to the Girocode specification.</exception>
        public Girocode(string iban, string? bic, string name, decimal amount, string remittanceInformation = "", TypeOfRemittance typeOfRemittance = TypeOfRemittance.Unstructured, string purposeOfCreditTransfer = "", string messageToGirocodeUser = "", GirocodeVersion version = GirocodeVersion.Version1, GirocodeEncoding encoding = GirocodeEncoding.ISO_8859_1)
            : this(iban, bic, name, (decimal?)amount, remittanceInformation, typeOfRemittance, purposeOfCreditTransfer, messageToGirocodeUser, version, encoding)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Girocode"/> class, which contains a payload for a Girocode (QR-Code with credit transfer information).
        /// </summary>
        /// <param name="iban">Account number of the Beneficiary. Only IBAN is allowed.</param>
        /// <param name="bic">BIC of the Beneficiary Bank.</param>
        /// <param name="name">Name of the Beneficiary.</param>
        /// <param name="amount">Amount of the Credit Transfer in Euro, from 0.01 to 999999999.99 inclusive, with at most two decimal places. Null or omitted leaves the amount empty for the payer to enter.</param>
        /// <param name="remittanceInformation">Remittance Information (Purpose-/reference text). (optional)</param>
        /// <param name="typeOfRemittance">Type of remittance information. Either structured (e.g. ISO 11649 RF Creditor Reference) and max. 35 chars or unstructured and max. 140 chars.</param>
        /// <param name="purposeOfCreditTransfer">Purpose of the Credit Transfer (optional)</param>
        /// <param name="messageToGirocodeUser">Beneficiary to originator information. (optional)</param>
        /// <param name="version">Girocode version. Either 001 or 002. Default: 001.</param>
        /// <param name="encoding">Encoding of the Girocode payload. Default: ISO-8859-1</param>
        /// <exception cref="GirocodeException">Thrown when the input values are not valid according to the Girocode specification.</exception>
        public Girocode(string iban, string? bic, string name, decimal? amount = null, string remittanceInformation = "", TypeOfRemittance typeOfRemittance = TypeOfRemittance.Unstructured, string purposeOfCreditTransfer = "", string messageToGirocodeUser = "", GirocodeVersion version = GirocodeVersion.Version1, GirocodeEncoding encoding = GirocodeEncoding.ISO_8859_1)
        {
            _version = version;
            _encoding = encoding;
            if (!IsValidIban(iban))
                throw new GirocodeException("The IBAN entered isn't valid.");
            _iban = iban.Replace(" ", "").Replace("-", "").ToUpperInvariant();
            bool requiresBic = _version == GirocodeVersion.Version1 || !IsEeaCountry(_iban.Substring(0, 2));
            if (!IsValidBic(bic, requiresBic))
                throw new GirocodeException("The BIC entered isn't valid.");
            _bic = bic?.Replace(" ", "").ToUpperInvariant() ?? string.Empty;
            RejectLineBreaks(name, nameof(name));
            RejectLineBreaks(purposeOfCreditTransfer, nameof(purposeOfCreditTransfer));
            RejectLineBreaks(remittanceInformation, nameof(remittanceInformation));
            RejectLineBreaks(messageToGirocodeUser, nameof(messageToGirocodeUser));
            if (string.IsNullOrWhiteSpace(name))
                throw new GirocodeException("The payee name is required.");
            if (name.Length > 70)
                throw new GirocodeException("(Payee-)Name must be shorter than 71 chars.");
            _name = name;
            if (amount.HasValue && amount.Value.ToString(CultureInfo.InvariantCulture).Contains('.') && amount.Value.ToString(CultureInfo.InvariantCulture).Split('.')[1].TrimEnd('0').Length > 2)
                throw new GirocodeException("Amount must have less than 3 digits after decimal point.");
            if (amount < 0.01m || amount > 999999999.99m)
                throw new GirocodeException("Amount has to be at least 0.01 and must be smaller or equal to 999999999.99.");
            _amount = amount;
            if (purposeOfCreditTransfer.Length > 4)
                throw new GirocodeException("Purpose of credit transfer can only have 4 chars at maximum.");
            _purposeOfCreditTransfer = purposeOfCreditTransfer;
            if (typeOfRemittance == TypeOfRemittance.Unstructured && remittanceInformation.Length > 140)
                throw new GirocodeException("Unstructured reference texts have to be shorter than 141 chars.");
            if (typeOfRemittance == TypeOfRemittance.Structured && remittanceInformation.Length > 35)
                throw new GirocodeException("Structured reference texts have to be shorter than 36 chars.");
            _typeOfRemittance = typeOfRemittance;
            _remittanceInformation = remittanceInformation;
            if (messageToGirocodeUser.Length > 70)
                throw new GirocodeException("Message to the Girocode-User reader texts have to be shorter than 71 chars.");
            _messageToGirocodeUser = messageToGirocodeUser;
        }

        // The beneficiary IBAN identifies the country known when generating an EPC payment QR.
        private static bool IsEeaCountry(string country)
            => country is "AT" or "BE" or "BG" or "HR" or "CY" or "CZ" or "DK" or "EE" or "FI" or "FR"
                or "DE" or "GR" or "HU" or "IE" or "IT" or "LV" or "LT" or "LU" or "MT" or "NL"
                or "PL" or "PT" or "RO" or "SK" or "SI" or "ES" or "SE" or "IS" or "LI" or "NO";

        private static void RejectLineBreaks(string value, string paramName)
        {
            if (value.IndexOfAny(_lineBreakCharacters) >= 0)
                throw new GirocodeException($"The {paramName} field must not contain a line break.");
        }

        /// <summary>
        /// Returns the Girocode payload as a string.
        /// </summary>
        /// <returns>The Girocode payload as a string.</returns>
        /// <exception cref="GirocodeException">The encoded payload exceeds 331 bytes.</exception>
        public override string ToString()
        {
            var girocodePayload = new StringBuilder();
            girocodePayload.AppendInvariant($"BCD{_br}");
            girocodePayload.AppendInvariant($"{(_version == GirocodeVersion.Version1 ? "001" : "002")}{_br}");
            girocodePayload.AppendInvariant($"{(int)_encoding + 1}{_br}");
            girocodePayload.AppendInvariant($"SCT{_br}");
            girocodePayload.AppendInvariant($"{_bic}{_br}");
            girocodePayload.AppendInvariant($"{_name}{_br}");
            girocodePayload.AppendInvariant($"{_iban}{_br}");
            if (_amount.HasValue)
                girocodePayload.Append(string.Format(CultureInfo.InvariantCulture, "EUR{0:0.00}", _amount.Value));
            girocodePayload.Append(_br);
            girocodePayload.AppendInvariant($"{_purposeOfCreditTransfer}{_br}");
            girocodePayload.AppendInvariant($"{(_typeOfRemittance == TypeOfRemittance.Structured ? _remittanceInformation : string.Empty)}{_br}");
            girocodePayload.AppendInvariant($"{(_typeOfRemittance == TypeOfRemittance.Unstructured ? _remittanceInformation : string.Empty)}{_br}");
            girocodePayload.Append(_messageToGirocodeUser);

            Encoding encoding = DeclaredEncoding;
            byte[] bytes = encoding.GetBytes(girocodePayload.ToString().TrimEnd('\n'));
            if (bytes.Length > 331)
                throw new GirocodeException("A Girocode must not exceed 331 bytes.");
            return encoding.GetString(bytes);
        }

        /// <summary>
        /// Defines the Girocode version.
        /// </summary>
        public enum GirocodeVersion
        {
            /// <summary>
            /// Girocode version 1.
            /// </summary>
            Version1,

            /// <summary>
            /// Girocode version 2.
            /// </summary>
            Version2
        }

        /// <summary>
        /// Defines the type of remittance information.
        /// </summary>
        public enum TypeOfRemittance
        {
            /// <summary>
            /// Structured remittance information.
            /// </summary>
            Structured,

            /// <summary>
            /// Unstructured remittance information.
            /// </summary>
            Unstructured
        }

#pragma warning disable CA1707 // Underscore in identifier
        /// <summary>
        /// Defines the encoding types for Girocode payloads.
        /// </summary>
        public enum GirocodeEncoding
        {
            /// <summary>
            /// UTF-8 encoding.
            /// </summary>
            UTF_8,

            /// <summary>
            /// ISO-8859-1 encoding.
            /// </summary>
            ISO_8859_1,

            /// <summary>
            /// ISO-8859-2 encoding.
            /// </summary>
            ISO_8859_2,

            /// <summary>
            /// ISO-8859-4 encoding.
            /// </summary>
            ISO_8859_4,

            /// <summary>
            /// ISO-8859-5 encoding.
            /// </summary>
            ISO_8859_5,

            /// <summary>
            /// ISO-8859-7 encoding.
            /// </summary>
            ISO_8859_7,

            /// <summary>
            /// ISO-8859-10 encoding.
            /// </summary>
            ISO_8859_10,

            /// <summary>
            /// ISO-8859-15 encoding.
            /// </summary>
            ISO_8859_15
        }
#pragma warning restore CA1707 // Underscore in identifier

        /// <summary>
        /// Represents errors that occur during Girocode generation.
        /// </summary>
        public class GirocodeException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="GirocodeException"/> class.
            /// </summary>
            public GirocodeException()
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="GirocodeException"/> class with a specified error message.
            /// </summary>
            /// <param name="message">The message that describes the error.</param>
            public GirocodeException(string message)
                : base(message)
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="GirocodeException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
            /// </summary>
            /// <param name="message">The error message that explains the reason for the exception.</param>
            /// <param name="inner">The exception that is the cause of the current exception, or a null reference if no inner exception is specified.</param>
            public GirocodeException(string message, Exception inner)
                : base(message, inner)
            {
            }
        }
    }
}
