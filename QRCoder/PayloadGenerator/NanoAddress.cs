namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Nano (XNO) payment addresses.
    /// </summary>
    public class NanoAddress : Payload
    {
        private readonly string _address;
        private readonly string? _amount, _label, _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoAddress"/> class.
        /// Generates a Nano payment payload (nano:address?amount=raw). QR Codes with this payload can open a Nano wallet.
        /// </summary>
        /// <param name="address">The Nano address of the payment receiver (e.g. nano_...).</param>
        /// <param name="amount">The amount to transfer in raw, as an integer string (1 XNO = 10^30 raw). Raw amounts exceed the range of the built-in numeric types, so they are passed as a string of digits.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when the address is null or empty, or when the amount is not an integer string of digits.</exception>
        public NanoAddress(string address, string? amount = null, string? label = null, string? message = null)
        {
            if (string.IsNullOrEmpty(address))
                throw new ArgumentException("The address is mandatory and has to be set.", nameof(address));
            _address = address;

            if (!string.IsNullOrEmpty(amount))
            {
                foreach (char c in amount!)
                {
                    if (c < '0' || c > '9')
                        throw new ArgumentException("The amount must be given in raw as an integer string of digits.", nameof(amount));
                }
                _amount = amount;
            }

            if (!string.IsNullOrEmpty(label))
            {
                _label = Uri.EscapeDataString(label);
            }

            if (!string.IsNullOrEmpty(message))
            {
                _message = Uri.EscapeDataString(message);
            }
        }

        /// <summary>
        /// Returns a string representation of the Nano address payload.
        /// </summary>
        /// <returns>A string representation of the Nano address payload.</returns>
        public override string ToString()
        {
            string? query = null;

            var queryValues = new KeyValuePair<string, string?>[]{
              new KeyValuePair<string, string?>("amount", _amount),
              new KeyValuePair<string, string?>("label", _label),
              new KeyValuePair<string, string?>("message", _message)
            };

            if (queryValues.Any(keyPair => !string.IsNullOrEmpty(keyPair.Value)))
            {
                query = $"?{string.Join("&", queryValues
                    .Where(keyPair => !string.IsNullOrEmpty(keyPair.Value))
                    .Select(keyPair => $"{keyPair.Key}={keyPair.Value}")
                    .ToArray())}";
            }

            return $"nano:{_address}{query}";
        }
    }
}
