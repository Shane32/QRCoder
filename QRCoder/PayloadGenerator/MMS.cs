namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a MMS (Multimedia Messaging Service) payload for QR codes.
    /// </summary>
    public class MMS : Payload
    {
        private readonly string _number, _subject;
        private readonly MMSEncoding _encoding;

        /// <summary>
        /// Creates a MMS payload without text.
        /// </summary>
        /// <param name="number">Receiver phone number.</param>
        /// <param name="encoding">Encoding type.</param>
        public MMS(string number, MMSEncoding encoding = MMSEncoding.MMS)
        {
            _number = number;
            _subject = string.Empty;
            _encoding = encoding;
        }

        /// <summary>
        /// Creates an MMS payload with text.
        /// </summary>
        /// <param name="number">Receiver phone number.</param>
        /// <param name="subject">
        /// The MMS subject for <see cref="MMSEncoding.MMSTO"/>, or the message body for
        /// <see cref="MMSEncoding.MMS"/> and <see cref="MMSEncoding.MMSTO_COLON"/>. Pass an empty string to omit the text.
        /// </param>
        /// <param name="encoding">Encoding type.</param>
        public MMS(string number, string subject, MMSEncoding encoding = MMSEncoding.MMS)
        {
            _number = number;
            _subject = subject;
            _encoding = encoding;
        }

        /// <summary>
        /// Returns the MMS payload as a string.
        /// </summary>
        /// <returns>The MMS payload as a string.</returns>
        public override string ToString() => _encoding switch
        {
            MMSEncoding.MMSTO => $"mmsto:{_number}{(string.IsNullOrEmpty(_subject) ? string.Empty : $"?subject={Uri.EscapeDataString(_subject)}")}",
            MMSEncoding.MMSTO_COLON => $"mmsto:{_number}{(string.IsNullOrEmpty(_subject) ? string.Empty : $":{_subject}")}",
            MMSEncoding.MMS => $"mms:{_number}{(string.IsNullOrEmpty(_subject) ? string.Empty : $"?body={Uri.EscapeDataString(_subject)}")}",
            _ => string.Empty,
        };

#pragma warning disable CA1707 // Underscore in identifier
        /// <summary>
        /// Defines the encoding types for the MMS payload.
        /// </summary>
        public enum MMSEncoding
        {
            /// <summary>
            /// Uses the "mms:" URI scheme.
            /// </summary>
            MMS,

            /// <summary>
            /// Uses the OMA URI format <c>mmsto:number?subject=subject</c> with a percent-encoded subject.
            /// With empty text, emits only <c>mmsto:number</c>.
            /// </summary>
            MMSTO,

            /// <summary>
            /// Uses the colon-delimited scanner format <c>mmsto:number:body</c> with the message body appended verbatim.
            /// With empty text, emits only <c>mmsto:number</c>.
            /// </summary>
            MMSTO_COLON
        }
#pragma warning restore CA1707 // Underscore in identifier
    }
}
