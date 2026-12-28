namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a WhatsApp message payload for QR codes.
    /// </summary>
    public class WhatsAppMessage : Payload
    {
        private readonly string _number, _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppMessage"/> class with a receiver number and message.
        /// </summary>
        /// <param name="number">
        /// Receiver phone number in full international format. 
        /// Omit the leading plus sign and international access prefix, as well as spaces, brackets, and dashes.
        /// </param>
        /// <param name="message">The message to be sent.</param>
        public WhatsAppMessage(string number, string message)
        {
            _number = number;
            _message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WhatsAppMessage"/> class with a message only.
        /// When scanned, the user is asked to choose a contact to receive the message.
        /// </summary>
        /// <param name="message">The message to be sent.</param>
        public WhatsAppMessage(string message)
        {
            _number = string.Empty;
            _message = message;
        }

        /// <summary>
        /// Returns the WhatsApp message payload as a string.
        /// </summary>
        /// <returns>The WhatsApp message URL as a string.</returns>
        public override string ToString()
        {
            string cleanedPhone = Regex.Replace(_number, @"[ ()-]", string.Empty).TrimStart('+', '0');
            return ($"https://wa.me/{cleanedPhone}?text={Uri.EscapeDataString(_message)}");
        }
    }
}
