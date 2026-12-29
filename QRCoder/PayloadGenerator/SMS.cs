namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates an SMS payload.
    /// </summary>
    public class SMS : Payload
    {
        private readonly string _number, _subject;
        private readonly SMSEncoding _encoding;

        /// <summary>
        /// Creates an SMS payload without text.
        /// </summary>
        /// <param name="number">Receiver phone number. Standard SMS requires global numbers or local numbers with a phone-context parameter.</param>
        /// <param name="encoding">Encoding type.</param>
        /// <exception cref="ArgumentNullException"><paramref name="number"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or contains only spaces, or a local recipient lacks a valid phone-context parameter in standard SMS mode.</exception>
        public SMS(string number, SMSEncoding encoding = SMSEncoding.SMS)
            : this(number, string.Empty, encoding)
        {
        }

        /// <summary>
        /// Creates an SMS payload with text (subject).
        /// </summary>
        /// <param name="number">Receiver phone number. Standard SMS requires global numbers or local numbers with a phone-context parameter.</param>
        /// <param name="subject">Text of the SMS.</param>
        /// <param name="encoding">Encoding type.</param>
        /// <exception cref="ArgumentNullException"><paramref name="number"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or contains only spaces, or a local recipient lacks a valid phone-context parameter in standard SMS mode.</exception>
        public SMS(string number, string subject, SMSEncoding encoding = SMSEncoding.SMS)
        {
            if (number == null)
                throw new ArgumentNullException(nameof(number));

            _number = number.Replace(" ", string.Empty);
            if (_number.Length == 0)
                throw new ArgumentException("The phone number must not be empty.", nameof(number));

            if (encoding == SMSEncoding.SMS)
            {
                foreach (string recipient in _number.Split(','))
                    RequireLocalPhoneContext(recipient);
            }

            _subject = subject;
            _encoding = encoding;
        }

        /// <summary>
        /// Returns the SMS payload as a string.
        /// </summary>
        /// <returns>The SMS payload as a string.</returns>
        public override string ToString() => _encoding switch
        {
            SMSEncoding.SMS => $"sms:{_number}{(string.IsNullOrEmpty(_subject) ? string.Empty : $"?body={Uri.EscapeDataString(_subject)}")}",
            SMSEncoding.SMS_iOS => $"sms:{_number}{(string.IsNullOrEmpty(_subject) ? string.Empty : $";body={Uri.EscapeDataString(_subject)}")}",
            SMSEncoding.SMSTO => $"SMSTO:{_number}:{_subject}",
            _ => string.Empty,
        };

#pragma warning disable CA1707 // Underscore in identifier
        /// <summary>
        /// Specifies the encoding type for the SMS payload.
        /// </summary>
        public enum SMSEncoding
        {
            /// <summary>
            /// Standard SMS encoding.
            /// </summary>
            SMS,
            /// <summary>
            /// SMSTO encoding.
            /// </summary>
            SMSTO,
            /// <summary>
            /// Uses the legacy iOS convention of appending a <c>;body=</c> field.
            /// </summary>
            /// <remarks>
            /// Message prefill depends on the scanner and the receiving app. Use the constructor without a message
            /// to generate the recipient-only link documented in the Apple URL Scheme Reference.
            /// </remarks>
            SMS_iOS
        }
#pragma warning restore CA1707 // Underscore in identifier
    }
}
