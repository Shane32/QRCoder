#if !NET35
using System.Numerics;
#endif

namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Nano (XNO) payment addresses.
    /// </summary>
    public class NanoAddress : Payload
    {
        private const int RAW_DECIMAL_PLACES = 30;
        private readonly string _address;
        private readonly string? _amount, _label, _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoAddress"/> class.
        /// Generates a Nano payment payload (nano:address?amount=raw). QR Codes with this payload can open a Nano wallet.
        /// </summary>
        /// <param name="address">The Nano address of the payment receiver (e.g. nano_...).</param>
        /// <param name="amountXno">The amount to transfer in Nano (XNO). The payload expresses it in raw units (1 XNO = 10^30 raw).</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when the address is null or empty, or when the amount is negative.</exception>
        public NanoAddress(string address, decimal? amountXno = null, string? label = null, string? message = null)
            : this(address, label, message)
        {
            if (amountXno < 0)
                throw new ArgumentException("The amount must be non-negative.", nameof(amountXno));

            if (amountXno.HasValue)
                _amount = FormatRawAmount(amountXno.Value);
        }

#if !NET35
        /// <summary>
        /// Creates a Nano payment payload with an amount specified directly in raw units.
        /// </summary>
        /// <param name="address">The Nano address of the payment receiver (e.g. nano_...).</param>
        /// <param name="amountRaw">The amount to transfer in raw units (1 XNO = 10^30 raw).</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>A Nano address payload.</returns>
        /// <exception cref="ArgumentException">Thrown when the address is null or empty, or when the amount is negative.</exception>
        public static NanoAddress FromRaw(string address, BigInteger amountRaw, string? label = null, string? message = null)
            => new NanoAddress(address, amountRaw, label, message);

        private NanoAddress(string address, BigInteger amountRaw, string? label, string? message)
            : this(address, label, message)
        {
            if (amountRaw.Sign < 0)
                throw new ArgumentException("The amount must be non-negative.", nameof(amountRaw));

            _amount = amountRaw.ToString(CultureInfo.InvariantCulture);
        }
#endif

        private NanoAddress(string address, string? label, string? message)
        {
            if (string.IsNullOrEmpty(address))
                throw new ArgumentException("The address is mandatory and has to be set.", nameof(address));
            _address = address;

            if (!string.IsNullOrEmpty(label))
            {
                _label = Uri.EscapeDataString(label);
            }

            if (!string.IsNullOrEmpty(message))
            {
                _message = Uri.EscapeDataString(message);
            }
        }

        private static string FormatRawAmount(decimal amount)
        {
            if (amount == 0)
                return "0";

            // Shift the decimal point in the exact digits to keep the full range of decimal amounts.
            string digits = amount.ToString(CultureInfo.InvariantCulture);
            int decimalPoint = digits.IndexOf('.');
            int fractionalDigits = decimalPoint < 0 ? 0 : digits.Length - decimalPoint - 1;
            if (decimalPoint >= 0)
                digits = digits.Remove(decimalPoint, 1).TrimStart('0');

            return digits.PadRight(digits.Length + RAW_DECIMAL_PLACES - fractionalDigits, '0');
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
