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
            if (!IsValidBic(bic, _version == GirocodeVersion.Version1))
                throw new GirocodeException("The BIC entered isn't valid.");
            _bic = bic?.Replace(" ", "").ToUpperInvariant() ?? string.Empty;
            RejectLineBreaks(name, nameof(name));
            RejectLineBreaks(purposeOfCreditTransfer, nameof(purposeOfCreditTransfer));
            RejectLineBreaks(remittanceInformation, nameof(remittanceInformation));
            RejectLineBreaks(messageToGirocodeUser, nameof(messageToGirocodeUser));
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

        private static void RejectLineBreaks(string value, string paramName)
        {
            if (value.IndexOfAny(_lineBreakCharacters) >= 0)
                throw new GirocodeException($"The {paramName} field must not contain a line break.");
        }

        /// <summary>
        /// Returns the Girocode payload as a string.
        /// </summary>
        /// <returns>The Girocode payload as a string.</returns>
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

            string payload = girocodePayload.ToString().TrimEnd('\n');
            return _encoding == GirocodeEncoding.ISO_8859_10 ? payload : ConvertStringToEncoding(payload, EncodingName);
        }

        private string EncodingName => _encoding.ToString().Replace("_", "-");

        internal byte[] ToBytes()
            => _encoding == GirocodeEncoding.ISO_8859_10 ? EncodeLatin6(ToString()) : Encoding.GetEncoding(EncodingName).GetBytes(ToString());

        private static byte[] EncodeLatin6(string payload)
        {
            // ISO-8859-10 maps bytes below A0 directly. The remaining characters are in byte order.
            const string upperCharacters =
                "\u00A0\u0104\u0112\u0122\u012A\u0128\u0136\u00A7\u013B\u0110\u0160\u0166\u017D\u00AD\u016A\u014A" +
                "\u00B0\u0105\u0113\u0123\u012B\u0129\u0137\u00B7\u013C\u0111\u0161\u0167\u017E\u2015\u016B\u014B" +
                "\u0100\u00C1\u00C2\u00C3\u00C4\u00C5\u00C6\u012E\u010C\u00C9\u0118\u00CB\u0116\u00CD\u00CE\u00CF" +
                "\u00D0\u0145\u014C\u00D3\u00D4\u00D5\u00D6\u0168\u00D8\u0172\u00DA\u00DB\u00DC\u00DD\u00DE\u00DF" +
                "\u0101\u00E1\u00E2\u00E3\u00E4\u00E5\u00E6\u012F\u010D\u00E9\u0119\u00EB\u0117\u00ED\u00EE\u00EF" +
                "\u00F0\u0146\u014D\u00F3\u00F4\u00F5\u00F6\u0169\u00F8\u0173\u00FA\u00FB\u00FC\u00FD\u00FE\u0138";
            byte[] bytes = new byte[payload.Length];
            for (int i = 0; i < payload.Length; i++)
            {
                char character = payload[i];
                if (character < '\u00A0')
                {
                    bytes[i] = (byte)character;
                    continue;
                }

                int index = upperCharacters.IndexOf(character);
                bytes[i] = index >= 0 ? (byte)(index + 0xA0) : (byte)'?';
            }
            return bytes;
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
