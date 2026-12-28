namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Bitcoin-like cryptocurrency payment addresses.
    /// </summary>
    public class BitcoinLikeCryptoCurrencyAddress : Payload
    {
        private readonly BitcoinLikeCryptoCurrencyType _currencyType;
        private readonly string _address;
        private readonly string? _cashAddressScheme;
        private readonly string? _label, _message;
        private readonly decimal? _amount;

        /// <summary>
        /// Initializes a new instance of the <see cref="BitcoinLikeCryptoCurrencyAddress"/> class.
        /// Generates a Bitcoin-like cryptocurrency payment payload. QR Codes with this payload can open a payment app.
        /// </summary>
        /// <param name="currencyType">The type of Bitcoin-like cryptocurrency.</param>
        /// <param name="address">The cryptocurrency address of the payment receiver. Bitcoin Cash addresses can include the <c>bitcoincash:</c>, <c>bchtest:</c>, or <c>bchreg:</c> prefix.</param>
        /// <param name="amount">The amount of coins to transfer.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>           
        /// <exception cref="ArgumentException">Thrown when a Bitcoin Cash address in CashAddr format mixes uppercase and lowercase letters.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount is negative, is not finite, or is positive but too small to round to one atomic unit.</exception>
        [Obsolete("Use FromAmount with a decimal amount.")]
        public BitcoinLikeCryptoCurrencyAddress(BitcoinLikeCryptoCurrencyType currencyType, string address, double? amount, string? label = null, string? message = null)
            : this(currencyType, address, ConvertLegacyAmount(amount), label, message) { }

        /// <summary>
        /// Creates a payment payload with an exact amount in coins.
        /// </summary>
        /// <param name="currencyType">The cryptocurrency.</param>
        /// <param name="address">The recipient's address.</param>
        /// <param name="amount">An optional, nonnegative amount with at most eight fractional places.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>The payment payload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The amount is negative or requires rounding to eight decimal places.</exception>
        public static BitcoinLikeCryptoCurrencyAddress FromAmount(BitcoinLikeCryptoCurrencyType currencyType, string address, decimal? amount = null, string? label = null, string? message = null)
            => new BitcoinLikeCryptoCurrencyAddress(currencyType, address, amount, label, message);

        internal BitcoinLikeCryptoCurrencyAddress(BitcoinLikeCryptoCurrencyType currencyType, string address, decimal? amount, string? label, string? message)
        {
            if (amount is decimal value && (value < 0 || decimal.Round(value, 8) != value))
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be nonnegative and representable in whole atomic units.");
            _currencyType = currencyType;
            _address = currencyType == BitcoinLikeCryptoCurrencyType.BitcoinCash && address is not null
                ? NormalizeBitcoinCashAddress(address, out _cashAddressScheme)
                : address!;

            if (!string.IsNullOrEmpty(label))
            {
                _label = Uri.EscapeDataString(label);
            }

            if (!string.IsNullOrEmpty(message))
            {
                _message = Uri.EscapeDataString(message);
            }

            _amount = amount;
        }

        internal static decimal? ConvertLegacyAmount(double? amount)
        {
            if (amount is not double value)
                return null;

            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be nonnegative.");

            decimal converted;
            try
            {
                converted = value.ToLegacyDecimal();
            }
            catch (OverflowException)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be finite and within the decimal range.");
            }

            decimal rounded = decimal.Round(converted, 8, MidpointRounding.AwayFromZero);
            if (value > 0 && rounded == 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "A positive amount must round to at least one atomic unit.");

            return rounded;
        }

        private static string NormalizeBitcoinCashAddress(string address, out string scheme)
        {
            const string mainnetScheme = "bitcoincash";
            int separatorIndex = address.IndexOf(':');
            string prefix = separatorIndex < 0 ? string.Empty : address.Substring(0, separatorIndex).ToLowerInvariant();
            bool hasNetworkPrefix = prefix is mainnetScheme or "bchtest" or "bchreg";
            string body = hasNetworkPrefix ? address.Substring(separatorIndex + 1) : address;
            scheme = hasNetworkPrefix ? prefix : mainnetScheme;

            // CashAddr has fixed lengths for each hash size and uses a Base32 alphabet.
            // Preserve the original casing of legacy Base58 addresses.
            const string cashAddrAlphabet = "qpzry9x8gf2tvdw0s3jn54khce6mua7l";
            if (body.Length is not (42 or 48 or 55 or 61 or 74 or 87 or 100 or 112) ||
                !body.All(c => c <= '\x7f' && cashAddrAlphabet.Contains(char.ToLowerInvariant(c))))
            {
                return body;
            }

            // An explicit CashAddr prefix must use the same case as its body.
            if (address.Any(char.IsLower) && address.Any(char.IsUpper))
                throw new ArgumentException("A CashAddr address cannot mix uppercase and lowercase letters.", nameof(address));

            return body.ToLowerInvariant();
        }

        /// <summary>
        /// Returns a string representation of the Bitcoin-like cryptocurrency address payload.
        /// </summary>
        /// <returns>A string representation of the cryptocurrency address payload.</returns>
        public override string ToString()
        {
            string? query = null;

            var queryValues = new KeyValuePair<string, string?>[]{
              new KeyValuePair<string, string?>("label", _label),
              new KeyValuePair<string, string?>("message", _message),
              new KeyValuePair<string, string?>("amount", _amount.HasValue ? _amount.Value.ToString("#.########", CultureInfo.InvariantCulture) : null)
            };

            if (queryValues.Any(keyPair => !string.IsNullOrEmpty(keyPair.Value)))
            {
                query = $"?{string.Join("&", queryValues
                    .Where(keyPair => !string.IsNullOrEmpty(keyPair.Value))
                    .Select(keyPair => $"{keyPair.Key}={keyPair.Value}")
                    .ToArray())}";
            }

#pragma warning disable CA2263 // Generic Enum.GetName is unavailable on legacy targets.
            string scheme = _cashAddressScheme ?? Enum.GetName(typeof(BitcoinLikeCryptoCurrencyType), _currencyType)!.ToLowerInvariant();
#pragma warning restore CA2263
            return $"{scheme}:{_address}{query}";
        }

        /// <summary>
        /// Enumerates Bitcoin-like cryptocurrencies.
        /// </summary>
        public enum BitcoinLikeCryptoCurrencyType
        {
            /// <summary>
            /// Bitcoin.
            /// </summary>
            Bitcoin,

            /// <summary>
            /// Bitcoin Cash.
            /// </summary>
            BitcoinCash,

            /// <summary>
            /// Litecoin.
            /// </summary>
            Litecoin
        }
    }
}
