namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Bitcoin payment addresses.
    /// </summary>
    public class BitcoinAddress : BitcoinLikeCryptoCurrencyAddress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BitcoinAddress"/> class.
        /// Generates a Bitcoin payment payload. QR Codes with this payload can open a payment app.
        /// </summary>
        /// <param name="address">The Bitcoin address of the payment receiver.</param>
        /// <param name="amount">The amount of Bitcoin to transfer.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        [Obsolete("Use FromAmount with a decimal amount.")]
        public BitcoinAddress(string address, double? amount, string? label = null, string? message = null)
            : base(BitcoinLikeCryptoCurrencyType.Bitcoin, address, amount, label, message) { }

        private BitcoinAddress(string address, decimal? amount, string? label, string? message)
            : base(BitcoinLikeCryptoCurrencyType.Bitcoin, address, amount, label, message) { }

        /// <summary>
        /// Creates a Bitcoin payment payload with an exact amount in coins.
        /// </summary>
        /// <param name="address">The recipient's address.</param>
        /// <param name="amount">An optional, nonnegative amount with at most eight fractional places.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>The payment payload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The amount is negative or requires rounding to eight decimal places.</exception>
        public static BitcoinAddress FromAmount(string address, decimal? amount = null, string? label = null, string? message = null)
            => new BitcoinAddress(address, amount, label, message);
    }
}
