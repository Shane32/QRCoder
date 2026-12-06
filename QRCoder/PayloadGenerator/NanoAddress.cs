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
        private const string NANO_PREFIX = "nano_";
        private const string LEGACY_PREFIX = "xrb_";
        private const string ADDRESS_ALPHABET = "13456789abcdefghijkmnopqrstuwxyz";
        private const int ENCODED_ADDRESS_LENGTH = 60;
        private const int PUBLIC_KEY_LENGTH = 32;
        private const int CHECKSUM_LENGTH = 5;

#if NET7_0_OR_GREATER
        // The raw limit in XNO, rounded down to the 20 fractional digits decimal can hold here.
        private const decimal MAX_XNO_AMOUNT = 340282366.92093846346337460743m;
        private static readonly UInt128 _rawPerXno = (UInt128)1_000_000_000_000_000UL * 1_000_000_000_000_000UL;
#else
        private static readonly BigInteger _rawPerXno = BigInteger.Pow(10, 30);
#endif
        private static readonly BigInteger _maxRawAmount = (BigInteger.One << 128) - BigInteger.One;
        private readonly string _address;
        private readonly string? _amount, _label, _message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoAddress"/> class.
        /// Generates a Nano payment payload (nano:address?amount=raw). QR Codes with this payload can open a Nano wallet.
        /// </summary>
        /// <param name="address">The lowercase Nano address of the payment receiver, with a nano_ or xrb_ prefix.</param>
        /// <param name="amountRaw">The amount to transfer in raw units (1 XNO = 10^30 raw). Omit this argument to let the payer choose the amount.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when the address is null, empty, malformed, or has an invalid checksum.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount is outside the range from 0 to 2^128 - 1 raw.</exception>
        public NanoAddress(string address, BigInteger? amountRaw = null, string? label = null, string? message = null)
            : this(
                NormalizeAddress(address),
                amountRaw is BigInteger raw
#if NET7_0_OR_GREATER
                    ? ValidateRawAmount(raw, nameof(amountRaw)).ToString(CultureInfo.InvariantCulture)
#else
                    ? ValidateRawAmount(raw, nameof(amountRaw))
#endif
                    : null,
                label, message)
        {
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Initializes a new instance of the <see cref="NanoAddress"/> class with a 128-bit unsigned raw amount.
        /// </summary>
        /// <param name="address">The lowercase Nano address of the payment receiver, with a nano_ or xrb_ prefix.</param>
        /// <param name="amountRaw">The amount to transfer in raw units (1 XNO = 10^30 raw). Pass null to let the payer choose the amount.</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <exception cref="ArgumentException">Thrown when the address is null, empty, malformed, or has an invalid checksum.</exception>
        public NanoAddress(string address, UInt128? amountRaw, string? label = null, string? message = null)
            : this(NormalizeAddress(address), amountRaw?.ToString(CultureInfo.InvariantCulture), label, message)
        {
        }
#endif

        private NanoAddress(string normalizedAddress, string? amount, string? label, string? message)
        {
            _address = normalizedAddress;
            _amount = amount;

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
        /// Creates a Nano payment payload with an amount specified in Nano (XNO).
        /// </summary>
        /// <param name="address">The lowercase Nano address of the payment receiver, with a nano_ or xrb_ prefix.</param>
        /// <param name="amountXno">The amount to transfer in Nano (XNO). The payload expresses it in raw units (1 XNO = 10^30 raw).</param>
        /// <param name="label">A reference label.</param>
        /// <param name="message">A reference text or message.</param>
        /// <returns>A Nano address payload.</returns>
        /// <exception cref="ArgumentException">Thrown when the address is null, empty, malformed, or has an invalid checksum.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the amount converts to a value outside the range from 0 to 2^128 - 1 raw.</exception>
        public static NanoAddress FromXno(string address, decimal amountXno, string? label = null, string? message = null)
        {
#if NET7_0_OR_GREATER
            if (amountXno < 0 || amountXno > MAX_XNO_AMOUNT)
                throw new ArgumentOutOfRangeException(nameof(amountXno), "The amount must be between 0 and 2^128 - 1 raw.");
#endif

            decimal wholeXno = decimal.Truncate(amountXno);
            // Scale all 28 possible fractional digits exactly in decimal, then finish the shift in integer arithmetic.
            decimal scaledFraction = (amountXno - wholeXno) * 1e28m;
#if NET7_0_OR_GREATER
            UInt128 amountRaw = (UInt128)wholeXno * _rawPerXno + (UInt128)scaledFraction * 100;
            return new NanoAddress(address, amountRaw, label, message);
#else
            BigInteger amountRaw = (BigInteger)wholeXno * _rawPerXno + (BigInteger)scaledFraction * 100;
            string amount = ValidateRawAmount(amountRaw, nameof(amountXno));
            return new NanoAddress(NormalizeAddress(address), amount, label, message);
#endif
        }

#if NET7_0_OR_GREATER
        private static UInt128 ValidateRawAmount(BigInteger amountRaw, string parameterName)
#else
        private static string ValidateRawAmount(BigInteger amountRaw, string parameterName)
#endif
        {
            if (amountRaw.Sign < 0 || amountRaw > _maxRawAmount)
                throw new ArgumentOutOfRangeException(parameterName, "The amount must be between 0 and 2^128 - 1 raw.");

#if NET7_0_OR_GREATER
            return (UInt128)amountRaw;
#else
            return amountRaw.ToString(CultureInfo.InvariantCulture);
#endif
        }

        private static string NormalizeAddress(string address)
        {
            if (string.IsNullOrEmpty(address))
                throw new ArgumentException("The address is mandatory and has to be set.", nameof(address));

            if (address.StartsWith(LEGACY_PREFIX, StringComparison.Ordinal))
                address = NANO_PREFIX + address.Remove(0, LEGACY_PREFIX.Length);

            if (address.Length != NANO_PREFIX.Length + ENCODED_ADDRESS_LENGTH ||
                !address.StartsWith(NANO_PREFIX, StringComparison.Ordinal) ||
                address[NANO_PREFIX.Length] is not ('1' or '3'))
            {
                throw new ArgumentException("The Nano address format is invalid.", nameof(address));
            }

            var decoded = new byte[PUBLIC_KEY_LENGTH + CHECKSUM_LENGTH];
            int byteIndex = 0;
            int buffer = 0;
            int bufferedBits = -4; // Skip the four leading zero bits in the encoded public key.
            for (int i = NANO_PREFIX.Length; i < address.Length; i++)
            {
                int digit = ADDRESS_ALPHABET.IndexOf(address[i]);
                if (digit < 0)
                    throw new ArgumentException("The Nano address format is invalid.", nameof(address));

                buffer = (buffer << 5) | digit;
                bufferedBits += 5;
                if (bufferedBits >= 8)
                {
                    bufferedBits -= 8;
                    decoded[byteIndex++] = (byte)(buffer >> bufferedBits);
                    buffer &= (1 << bufferedBits) - 1;
                }
            }

            // Nano stores the checksum bytes in reverse digest order.
            ulong checksum = 0;
            for (int i = PUBLIC_KEY_LENGTH; i < decoded.Length; i++)
                checksum = (checksum << 8) | decoded[i];

            if (checksum != ComputeAddressChecksum(decoded))
                throw new ArgumentException("The Nano address checksum is invalid.", nameof(address));

            return address;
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

        private static readonly ulong[] _blake2bInitializationVector =
        {
            0x6a09e667f3bcc908UL, 0xbb67ae8584caa73bUL, 0x3c6ef372fe94f82bUL, 0xa54ff53a5f1d36f1UL,
            0x510e527fade682d1UL, 0x9b05688c2b3e6c1fUL, 0x1f83d9abfb41bd6bUL, 0x5be0cd19137e2179UL,
        };

        private static readonly byte[,] _blake2bMessageSchedule =
        {
            {  0,  1,  2,  3,  4,  5,  6,  7,  8,  9, 10, 11, 12, 13, 14, 15 },
            { 14, 10,  4,  8,  9, 15, 13,  6,  1, 12,  0,  2, 11,  7,  5,  3 },
            { 11,  8, 12,  0,  5,  2, 15, 13, 10, 14,  3,  6,  7,  1,  9,  4 },
            {  7,  9,  3,  1, 13, 12, 11, 14,  2,  6,  5, 10,  4,  0, 15,  8 },
            {  9,  0,  5,  7,  2,  4, 10, 15, 14,  1, 11, 12,  6,  8,  3, 13 },
            {  2, 12,  6, 10,  0, 11,  8,  3,  4, 13,  7,  5, 15, 14,  1,  9 },
            { 12,  5,  1, 15, 14, 13,  4, 10,  0,  7,  6,  3,  9,  2,  8, 11 },
            { 13, 11,  7, 14, 12,  1,  3,  9,  5,  0, 15,  4,  8,  6,  2, 10 },
            {  6, 15, 14,  9, 11,  3,  0,  8, 12,  2, 13,  7,  1,  4, 10,  5 },
            { 10,  2,  8,  4,  7,  6,  1,  5, 15, 11,  9, 14,  3, 12, 13,  0 },
        };

        // RFC 7693 BLAKE2b, specialized for one 32-byte public key and a 5-byte digest.
        private static ulong ComputeAddressChecksum(byte[] decodedAddress)
        {
            var message = new ulong[16];
            for (int i = 0; i < PUBLIC_KEY_LENGTH; i++)
                message[i / 8] |= (ulong)decodedAddress[i] << (8 * (i % 8));

            var state = new ulong[16];
            Array.Copy(_blake2bInitializationVector, 0, state, 0, 8);
            Array.Copy(_blake2bInitializationVector, 0, state, 8, 8);

            // Fanout and depth are 1, and the hash uses no key.
            ulong initialHashWord = state[0] ^ (0x01010000UL | CHECKSUM_LENGTH);
            state[0] = initialHashWord;
            state[12] ^= PUBLIC_KEY_LENGTH;
            state[14] = ~state[14]; // This is the final message block.

            for (int round = 0; round < 12; round++)
            {
                int schedule = round % 10;
                Mix(0, 4, 8, 12, 0);
                Mix(1, 5, 9, 13, 2);
                Mix(2, 6, 10, 14, 4);
                Mix(3, 7, 11, 15, 6);
                Mix(0, 5, 10, 15, 8);
                Mix(1, 6, 11, 12, 10);
                Mix(2, 7, 8, 13, 12);
                Mix(3, 4, 9, 14, 14);

                void Mix(int a, int b, int c, int d, int offset)
                {
                    state[a] = unchecked(state[a] + state[b] + message[_blake2bMessageSchedule[schedule, offset]]);
                    state[d] = RotateRight(state[d] ^ state[a], 32);
                    state[c] = unchecked(state[c] + state[d]);
                    state[b] = RotateRight(state[b] ^ state[c], 24);
                    state[a] = unchecked(state[a] + state[b] + message[_blake2bMessageSchedule[schedule, offset + 1]]);
                    state[d] = RotateRight(state[d] ^ state[a], 16);
                    state[c] = unchecked(state[c] + state[d]);
                    state[b] = RotateRight(state[b] ^ state[c], 63);
                }
            }

            return (initialHashWord ^ state[0] ^ state[8]) & ((1UL << (8 * CHECKSUM_LENGTH)) - 1);

            static ulong RotateRight(ulong value, int bits) => (value >> bits) | (value << (64 - bits));
        }
    }
}
#endif
