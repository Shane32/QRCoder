namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a payload for Bitcoin Cash payment addresses.
    /// </summary>
    public class BitcoinCashAddress : BitcoinLikeCryptoCurrencyAddress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BitcoinCashAddress"/> class.
        /// Generates a Bitcoin Cash payment payload. QR Codes with this payload can open a payment app.
        /// </summary>
        /// <param name="address">The Bitcoin Cash payment address in CashAddr or legacy Base58 format, optionally prefixed with <c>bitcoincash:</c>, <c>bchtest:</c>, or <c>bchreg:</c>.</param>
        /// <param name="amount">The amount of Bitcoin Cash to transfer.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when a CashAddr address mixes uppercase and lowercase letters.</exception>
        [Obsolete("Use FromAmount with a decimal amount.")]
        public BitcoinCashAddress(string address, double? amount, string? label = null, string? message = null)
            : base(BitcoinLikeCryptoCurrencyType.BitcoinCash, address, amount, label, message) { }

        private BitcoinCashAddress(string address, decimal? amount, string? label, string? message)
            : base(BitcoinLikeCryptoCurrencyType.BitcoinCash, address, amount, label, message) { }

        /// <summary>
        /// Creates a Bitcoin Cash payment payload with an exact amount in coins.
        /// </summary>
        /// <param name="address">The recipient's address.</param>
        /// <param name="amount">An optional, nonnegative amount with at most eight fractional places.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>The payment payload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The amount is negative or requires rounding to eight decimal places.</exception>
        public static BitcoinCashAddress FromAmount(string address, decimal? amount = null, string? label = null, string? message = null)
            => new BitcoinCashAddress(address, amount, label, message);
    }
}
