namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a phone call payload.
    /// </summary>
    public class PhoneNumber : Payload
    {
        private readonly string _number;

        /// <summary>
        /// Initializes a new instance of the <see cref="PhoneNumber"/> class.
        /// </summary>
        /// <param name="number">Global phone number, or a local number with a phone-context parameter.</param>
        public PhoneNumber(string number)
        {
            RequireLocalPhoneContext(number);
            _number = number;
        }

        /// <summary>
        /// Returns the phone call payload as a string.
        /// </summary>
        /// <returns>The phone call payload as a string.</returns>
        public override string ToString()
            => $"tel:{_number}";
    }
}
