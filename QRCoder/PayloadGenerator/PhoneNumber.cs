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
        /// <param name="number">Phone number of the receiver.</param>
        /// <exception cref="ArgumentNullException"><paramref name="number"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="number"/> is empty or contains only spaces.</exception>
        public PhoneNumber(string number)
        {
            if (number == null)
                throw new ArgumentNullException(nameof(number));

            _number = number.Replace(" ", string.Empty);
            if (_number.Length == 0)
                throw new ArgumentException("The phone number must not be empty.", nameof(number));
        }

        /// <summary>
        /// Returns the phone call payload as a string.
        /// </summary>
        /// <returns>The phone call payload as a string.</returns>
        public override string ToString()
            => $"tel:{_number}";
    }
}
