using System.Runtime.CompilerServices;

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
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount is negative or positive but too small to round to one atomic unit.</exception>
        /// <exception cref="OverflowException">Thrown when the amount is nonfinite or outside the decimal range.</exception>
        [Obsolete("Use the constructor that takes a decimal amount.")]
        [OverloadResolutionPriority(-1)]
        public BitcoinCashAddress(string address, double? amount, string? label, string? message)
            : this(address, amount?.ToLegacyDecimal(), label, message) { }

        /// <summary>
        /// Creates a Bitcoin Cash payment payload with a decimal amount in coins.
        /// </summary>
        /// <param name="address">The recipient's address.</param>
        /// <param name="amount">An optional, nonnegative amount in coins. The payload rounds it to eight decimal places.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount is negative or positive but too small to round to one atomic unit.</exception>
        public BitcoinCashAddress(string address, decimal? amount = null, string? label = null, string? message = null)
            : base(BitcoinLikeCryptoCurrencyType.BitcoinCash, address, amount, label, message) { }
    }
}
