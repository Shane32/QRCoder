#if !NET35
using System.Numerics;

namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Nano (XNO) payment addresses.
    /// </summary>
    public class NanoAddress : Payload
    {
        private static readonly BigInteger _rawPerXno = BigInteger.Pow(10, 30);
        private static readonly BigInteger _maxRawAmount = (BigInteger.One << 128) - BigInteger.One;
        private readonly string _address;
        private readonly string? _amount, _label, _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoAddress"/> class.
        /// Generates a Nano payment payload (nano:address?amount=raw). QR Codes with this payload can open a Nano wallet.
        /// </summary>
        /// <param name="address">The Nano address of the payment receiver (e.g. nano_...).</param>
        /// <param name="amountRaw">The amount to transfer in raw units (1 XNO = 10^30 raw). Omit this argument to let the payer choose the amount.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when the address is null or empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount is outside the range from 0 to 2^128 - 1 raw.</exception>
        public NanoAddress(string address, BigInteger? amountRaw = null, string? label = null, string? message = null)
            : this(address, amountRaw, label, message, nameof(amountRaw))
        {
        }

        /// <summary>
        /// Creates a Nano payment payload with an amount specified in Nano (XNO).
        /// </summary>
        /// <param name="address">The Nano address of the payment receiver (e.g. nano_...).</param>
        /// <param name="amountXno">The amount to transfer in Nano (XNO). The payload expresses it in raw units (1 XNO = 10^30 raw).</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>A Nano address payload.</returns>
        /// <exception cref="ArgumentException">Thrown when the address is null or empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount converts to a value outside the range from 0 to 2^128 - 1 raw.</exception>
        public static NanoAddress FromXno(string address, decimal amountXno, string? label = null, string? message = null)
        {
            decimal wholeXno = decimal.Truncate(amountXno);
            // Scale all 28 possible fractional digits exactly in decimal, then finish the shift in BigInteger.
            decimal scaledFraction = (amountXno - wholeXno) * 1e28m;
            BigInteger amountRaw = (BigInteger)wholeXno * _rawPerXno + (BigInteger)scaledFraction * 100;
            return new NanoAddress(address, amountRaw, label, message, nameof(amountXno));
        }

        private NanoAddress(string address, BigInteger? amountRaw, string? label, string? message, string amountParameterName)
        {
            if (string.IsNullOrEmpty(address))
                throw new ArgumentException("The address is mandatory and has to be set.", nameof(address));
            _address = address;

            if (amountRaw is BigInteger raw)
            {
                if (raw.Sign < 0 || raw > _maxRawAmount)
                    throw new ArgumentOutOfRangeException(amountParameterName, "The amount must be between 0 and 2^128 - 1 raw.");

                _amount = raw.ToString(CultureInfo.InvariantCulture);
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
#endif
