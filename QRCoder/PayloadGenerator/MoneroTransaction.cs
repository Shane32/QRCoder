namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a Monero transaction payload for QR codes.
    /// </summary>
    public class MoneroTransaction : Payload
    {
        private readonly string _address;
        private readonly string? _recipientName, _txDescription;
        private readonly decimal? _txAmount;

        /// <summary>
        /// Creates a Monero transaction payload with an exact amount in XMR.
        /// </summary>
        /// <param name="address">Receiver's Monero address.</param>
        /// <param name="txAmount">Optional amount in XMR, expressed in whole atomic units.</param>
        /// <param name="options">Optional recipient name and payment description.</param>
        /// <exception cref="MoneroTransactionException">The address is empty or the amount is outside the supported range or precision.</exception>
        public MoneroTransaction(string address, decimal? txAmount = null, Options? options = null)
            : this(address, txAmount, options?.RecipientName, options?.Description) { }

        /// <summary>
        /// Creates a Monero transaction payload using the legacy floating-point signature.
        /// </summary>
        /// <param name="address">Receiver's Monero address.</param>
        /// <param name="txAmount">Optional amount in XMR. Conversion to decimal rounds to at most seven significant digits.</param>
        /// <param name="txPaymentId">Reserved for compatibility. Supply null or use an integrated address.</param>
        /// <param name="recipientName">Recipient's name.</param>
        /// <param name="txDescription">Payment description.</param>
        /// <exception cref="MoneroTransactionException">The address or amount is invalid, or a standalone payment ID was supplied.</exception>
        [Obsolete("Use the decimal constructor with Options. Use an integrated address if a payment ID is required.")]
        public MoneroTransaction(string address, float? txAmount, string? txPaymentId, string? recipientName, string? txDescription)
            : this(address, ConvertLegacyAmount(txAmount, txPaymentId), recipientName, txDescription) { }

        private MoneroTransaction(string address, decimal? txAmount, string? recipientName, string? txDescription)
        {
            if (string.IsNullOrEmpty(address))
                throw new MoneroTransactionException("The address is mandatory and has to be set.");
            if (txAmount is decimal amount)
            {
                if (amount <= 0)
                    throw new MoneroTransactionException("Value of 'txAmount' must be greater than 0.");

                const decimal maxAmount = 18446744.073709551615m; // ulong.MaxValue in atomic units.
                if (amount > maxAmount || decimal.Round(amount, 12) != amount)
                    throw new MoneroTransactionException("The transaction amount must be a whole number of atomic units within the Monero amount range.");
            }

            _address = address;
            _txAmount = txAmount;
            _recipientName = recipientName;
            _txDescription = txDescription;
        }

        private static decimal? ConvertLegacyAmount(float? txAmount, string? txPaymentId)
        {
            if (!string.IsNullOrEmpty(txPaymentId))
                throw new MoneroTransactionException("Standalone payment IDs are not supported. Use an integrated address instead.");

            if (txAmount is not float amount)
                return null;
            try
            {
                decimal converted = (decimal)amount;
                if (converted <= 0 || converted >= 100_000_000m)
                    return converted;

                // .NET 11 retains more digits in the cast. Keep seven for the legacy API.
                // Valid XMR amounts have at most eight whole digits, so only tens need rounding above the decimal point.
                int decimalPlaces = 6 - (int)Math.Floor(Math.Log10(amount));
                return decimalPlaces < 0
                    ? decimal.Round(converted / 10m) * 10m
                    : decimal.Round(converted, Math.Min(decimalPlaces, 28));
            }
            catch (OverflowException exception)
            {
                throw new MoneroTransactionException("The transaction amount must be a finite decimal value.", exception);
            }
        }

        /// <summary>
        /// Optional details for a Monero transaction.
        /// </summary>
        public sealed class Options
        {
            /// <summary>
            /// Gets or sets the recipient's name.
            /// </summary>
            public string? RecipientName { get; set; }

            /// <summary>
            /// Gets or sets the payment description.
            /// </summary>
            public string? Description { get; set; }
        }

        /// <summary>
        /// Returns the Monero transaction payload as a URI string.
        /// </summary>
        /// <returns>The Monero transaction payload as a URI string.</returns>
        public override string ToString()
        {
            string moneroUri = $"monero:{_address}{(!string.IsNullOrEmpty(_recipientName) || !string.IsNullOrEmpty(_txDescription) || _txAmount != null ? "?" : string.Empty)}";
            moneroUri += (!string.IsNullOrEmpty(_recipientName) ? $"recipient_name={Uri.EscapeDataString(_recipientName)}&" : string.Empty);
            moneroUri += (_txAmount != null ? $"tx_amount={_txAmount.Value.ToString("0.############", CultureInfo.InvariantCulture)}&" : string.Empty);
            moneroUri += (!string.IsNullOrEmpty(_txDescription) ? $"tx_description={Uri.EscapeDataString(_txDescription)}" : string.Empty);
            return moneroUri.TrimEnd('&');
        }


        /// <summary>
        /// Exception class for Monero transaction errors.
        /// </summary>
        public class MoneroTransactionException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="MoneroTransactionException"/> class.
            /// </summary>
            public MoneroTransactionException()
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="MoneroTransactionException"/> class with a specified error message.
            /// </summary>
            /// <param name="message">The message that describes the error.</param>
            public MoneroTransactionException(string message)
                : base(message)
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="MoneroTransactionException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
            /// </summary>
            /// <param name="message">The message that describes the error.</param>
            /// <param name="inner">The exception that is the cause of the current exception.</param>
            public MoneroTransactionException(string message, Exception inner)
                : base(message, inner)
            {
            }
        }
    }
}
