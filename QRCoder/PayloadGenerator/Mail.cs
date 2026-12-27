namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates an email payload that can be used to create a QR code for sending an email.
    /// </summary>
    public class Mail : Payload
    {
        private readonly string? _mailReceiver, _subject, _message;
        private readonly MailEncoding _encoding;


        /// <summary>
        /// Creates an email payload with subject and message/text.
        /// </summary>
        /// <param name="mailReceiver">Receiver's email address. For MAILTO, supply an unescaped address or a comma-separated list of unescaped addresses.</param>
        /// <param name="subject">Subject line of the email.</param>
        /// <param name="message">Message content of the email.</param>
        /// <param name="encoding">Payload encoding type. Choose dependent on your QR Code scanner app.</param>
        public Mail(string? mailReceiver = null, string? subject = null, string? message = null, MailEncoding encoding = MailEncoding.MAILTO)
        {
            if (encoding == MailEncoding.SMTP)
            {
                if (mailReceiver?.Contains(':') == true)
                    throw new ArgumentException("Use MAILTO for a recipient containing a colon.", nameof(mailReceiver));
                if (subject?.Contains(':') == true)
                    throw new ArgumentException("Use MAILTO for a subject containing a colon.", nameof(subject));
            }

            _mailReceiver = encoding == MailEncoding.MAILTO ? EscapeMailtoRecipients(mailReceiver) : mailReceiver;
            _subject = subject;
            _message = message;
            _encoding = encoding;
        }

        /// <summary>
        /// Returns the email payload as a string.
        /// </summary>
        /// <returns>The email payload as a string.</returns>
        public override string ToString()
        {
            switch (_encoding)
            {
                case MailEncoding.MAILTO:
                    var parts = new List<string>();
                    if (!string.IsNullOrEmpty(_subject))
                        parts.Add($"subject={Uri.EscapeDataString(_subject)}");
                    if (_message is { Length: > 0 })
                    {
                        // RFC 6068, section 5 requires CRLF for each body line break.
                        string normalizedMessage = _message.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
                        parts.Add($"body={Uri.EscapeDataString(normalizedMessage)}");
                    }
                    string queryString = parts.Count > 0 ? $"?{string.Join("&", parts.ToArray())}" : "";
                    return $"mailto:{_mailReceiver}{queryString}";
                case MailEncoding.MATMSG:
                    return $"MATMSG:TO:{_mailReceiver};SUB:{EscapeInput(_subject ?? "")};BODY:{EscapeInput(_message ?? "")};;";
                case MailEncoding.SMTP:
                    return $"SMTP:{_mailReceiver}:{_subject}:{_message}";
                default:
                    return string.Empty;
            }
        }

        private static string EscapeMailtoRecipients(string? recipients)
        {
            if (recipients is not { Length: > 0 })
                return string.Empty;

            var escaped = new StringBuilder(recipients.Length);
            int componentStart = 0;
            char closingDelimiter = '\0';
            for (int i = 0; i < recipients.Length; i++)
            {
                char character = recipients[i];
                if (closingDelimiter != '\0')
                {
                    if (character == '\\' && i + 1 < recipients.Length)
                        i++;
                    else if (character == closingDelimiter)
                        closingDelimiter = '\0';
                }
                else if (character is '"' or '[')
                {
                    // Separators inside quoted local parts or domain literals are address data.
                    closingDelimiter = character == '"' ? '"' : ']';
                }
                else if (character is '@' or ',')
                {
                    escaped.Append(Uri.EscapeDataString(recipients.Substring(componentStart, i - componentStart).Trim()));
                    escaped.Append(character);
                    componentStart = i + 1;
                }
            }
            escaped.Append(Uri.EscapeDataString(recipients.Substring(componentStart).Trim()));
            return escaped.ToString();
        }

        /// <summary>
        /// Defines the encoding types for the email payload.
        /// </summary>
        public enum MailEncoding
        {
            /// <summary>
            /// Uses the "mailto:" URI scheme.
            /// </summary>
            MAILTO,

            /// <summary>
            /// Uses the "MATMSG:" format.
            /// </summary>
            MATMSG,

            /// <summary>
            /// Uses the legacy "SMTP:" format. For recipients or subjects containing a colon, use <see cref="MAILTO"/>.
            /// </summary>
            SMTP
        }
    }
}
