namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Litecoin payment addresses.
    /// </summary>
    public class LitecoinAddress : BitcoinLikeCryptoCurrencyAddress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LitecoinAddress"/> class.
        /// Generates a Litecoin payment payload. QR Codes with this payload can open a payment app.
        /// </summary>
        /// <param name="address">The Litecoin address of the payment receiver.</param>
        /// <param name="amount">The amount of Litecoin to transfer.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        [Obsolete("Use FromAmount with a decimal amount.")]
        public LitecoinAddress(string address, double? amount, string? label = null, string? message = null)
            : base(BitcoinLikeCryptoCurrencyType.Litecoin, address, amount, label, message) { }

        private LitecoinAddress(string address, decimal? amount, string? label, string? message)
            : base(BitcoinLikeCryptoCurrencyType.Litecoin, address, amount, label, message) { }

        /// <summary>
        /// Creates a Litecoin payment payload with an exact amount in coins.
        /// </summary>
        /// <param name="address">The recipient's address.</param>
        /// <param name="amount">An optional, nonnegative amount with at most eight fractional places.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>The payment payload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The amount is negative or requires rounding to eight decimal places.</exception>
        public static LitecoinAddress FromAmount(string address, decimal? amount = null, string? label = null, string? message = null)
            => new LitecoinAddress(address, amount, label, message);
    }
}
