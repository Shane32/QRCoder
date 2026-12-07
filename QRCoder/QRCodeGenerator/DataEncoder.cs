#if HAS_SPAN
using System.Buffers;
using SegmentTrace = System.Span<ushort>;
#else
using SegmentTrace = ushort[];
#endif

namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Encodes a single-mode segment or plans the shortest mixed-mode encoding of Latin-1 text.
    /// </summary>
    private readonly ref struct DataEncoder
    {
        // Version 40-L holds at most 7089 characters, even in Numeric mode.
        private const int MAX_CHARACTER_COUNT = 7089;
        private const int COST_UNITS_PER_BIT = 6;
        // The starting index fits in 13 bits, leaving 3 bits for the mode (1, 2, or 4).
        private const int INDEX_BITS = 13;
        private const int INDEX_MASK = (1 << INDEX_BITS) - 1;
#if HAS_SPAN
        private const int MAX_STACK_ENTRIES = 512;
#endif

        private readonly DataSegment? _segment;
        private readonly string _text;
        private readonly SegmentTrace _trace;

        /// <summary>
        /// Gets the mode used in capacity errors. Mixed-mode Latin-1 input uses the Byte mode capacity.
        /// </summary>
        public EncodingMode EncodingMode => _segment?.EncodingMode ?? EncodingMode.Byte;

        /// <summary>
        /// Initializes an encoder that uses a single data segment for sizing and writing.
        /// </summary>
        /// <param name="segment">The segment to encode.</param>
        public DataEncoder(DataSegment segment)
        {
            _segment = segment;
            _text = segment.Text;
            _trace = default!;
        }

        private DataEncoder(string text, SegmentTrace trace)
        {
            _text = text;
            _trace = trace;
        }

        /// <summary>
        /// Selects a QR code version and writes the shortest supported encoding of the Latin-1 text.
        /// </summary>
        /// <param name="text">The Latin-1 text to encode.</param>
        /// <param name="eccLevel">The resolved error correction level.</param>
        /// <param name="requestedVersion">A version from 1 to 40, or -1 to select the smallest fitting version.</param>
        /// <param name="eccInfo">The capacity and error correction parameters for the selected version.</param>
        /// <param name="dataEnd">The bit offset immediately after the encoded payload.</param>
        /// <returns>The data buffer with the encoded payload.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The requested version is invalid.</exception>
        /// <exception cref="Exceptions.DataTooLongException">The text exceeds the applicable capacity.</exception>
        public static BitArray EncodeLatin1(string text, ECCLevel eccLevel, int requestedVersion, out ECCInfo eccInfo, out int dataEnd)
        {
            int traceLength = text.Length <= MAX_CHARACTER_COUNT ? text.Length : 0;
#if HAS_SPAN
            // Keep the trace alive from version selection through writing the selected plan.
            if (traceLength <= MAX_STACK_ENTRIES)
                return EncodeData(new DataEncoder(text, stackalloc ushort[traceLength]), eccLevel, requestedVersion, out eccInfo, out dataEnd);

            ushort[] rented = ArrayPool<ushort>.Shared.Rent(traceLength);
            try
            {
                return EncodeData(new DataEncoder(text, rented.AsSpan(0, traceLength)), eccLevel, requestedVersion, out eccInfo, out dataEnd);
            }
            finally
            {
                ArrayPool<ushort>.Shared.Return(rented);
            }
#else
            return EncodeData(new DataEncoder(text, traceLength == 0 ? null! : new ushort[traceLength]), eccLevel, requestedVersion, out eccInfo, out dataEnd);
#endif
        }

        /// <summary>
        /// Measures the encoded payload and records the selected segment boundaries for mixed-mode input.
        /// </summary>
        /// <param name="version">The standard QR code version that determines the segment header widths.</param>
        /// <returns>The total number of bits including segment headers, or <see cref="int.MaxValue"/> if the Latin-1 text exceeds the maximum character count.</returns>
        public int GetBitLength(int version)
        {
            if (_segment != null)
                return _segment.GetBitLength(version);

            if (_text.Length > MAX_CHARACTER_COUNT)
                return int.MaxValue;

            int numericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Numeric) * COST_UNITS_PER_BIT;
            int alphanumericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Alphanumeric) * COST_UNITS_PER_BIT;
            int byteHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Byte) * COST_UNITS_PER_BIT;
            int bitLength = 0;

            // Even the largest symbol in each version group runs out of data bits before
            // any segment can exceed its mode's character count field.
            var numeric = new ActiveSegment();
            var alphanumeric = new ActiveSegment();
            var bytes = new ActiveSegment();
            for (int i = 0; i < _text.Length; i++)
            {
                int prefixCost = bitLength * COST_UNITS_PER_BIT;
                char c = _text[i];
                bytes.AddCharacter(i, prefixCost + byteHeaderCost, 8 * COST_UNITS_PER_BIT);
                ActiveSegment best = bytes;
                EncodingMode mode = EncodingMode.Byte;

                if (AlphanumericEncoder.CanEncode(c))
                {
                    alphanumeric.AddCharacter(i, prefixCost + alphanumericHeaderCost, 11 * COST_UNITS_PER_BIT / 2);
                    if (alphanumeric.Cost < best.Cost)
                    {
                        best = alphanumeric;
                        mode = EncodingMode.Alphanumeric;
                    }
                }
                else
                {
                    alphanumeric.Reset();
                }

                if (IsInRange(c, '0', '9'))
                {
                    numeric.AddCharacter(i, prefixCost + numericHeaderCost, 10 * COST_UNITS_PER_BIT / 3);
                    if (numeric.Cost < best.Cost)
                    {
                        best = numeric;
                        mode = EncodingMode.Numeric;
                    }
                }
                else
                {
                    numeric.Reset();
                }

                // Round only when ending a segment. While it is open, the character
                // costs are exactly 10/3, 11/2, and 8 bits, so the cheapest open
                // segment in each mode stays cheapest when extended.
                bitLength = (best.Cost + COST_UNITS_PER_BIT - 1) / COST_UNITS_PER_BIT;
                _trace[i] = (ushort)(best.Start | ((int)mode << INDEX_BITS));
            }

            return bitLength;
        }

        /// <summary>
        /// Writes the encoded payload starting at bit zero.
        /// </summary>
        /// <param name="bitArray">The destination bit buffer.</param>
        /// <param name="version">The selected standard QR code version.</param>
        /// <param name="bitLength">The payload length returned by <see cref="GetBitLength"/> for the selected version group.</param>
        /// <returns>The bit offset immediately after the encoded payload.</returns>
        public int WriteTo(BitArray bitArray, int version, int bitLength)
        {
            if (_segment != null)
                return _segment.WriteTo(bitArray, 0, version);

            int bitIndex = bitLength;

            // Follow the optimal prefix choices backward and write each segment
            // directly at its final offset.
            for (int end = _text.Length; end > 0;)
            {
                ushort entry = _trace[end - 1];
                int start = entry & INDEX_MASK;
                int length = end - start;
                switch ((EncodingMode)(entry >> INDEX_BITS))
                {
                    case EncodingMode.Numeric:
                        bitIndex -= NumericDataSegment.GetBitLength(length, version);
                        NumericDataSegment.WriteTo(_text, start, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Alphanumeric:
                        bitIndex -= AlphanumericDataSegment.GetBitLength(length, version);
                        AlphanumericDataSegment.WriteTo(_text, start, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Byte:
                        bitIndex -= GetSegmentHeaderLength(version, EncodingMode.Byte) + length * 8;
                        int index = WriteSegmentHeader(EncodingMode.Byte, length, version, bitArray, bitIndex);
                        for (int i = start; i < end; i++)
                        {
                            index = DecToBin(_text[i], 8, bitArray, index);
                        }
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported encoding mode");
                }
                end = start;
            }

            System.Diagnostics.Debug.Assert(bitIndex == 0);
            return bitLength;
        }

        private struct ActiveSegment
        {
            /// <summary>
            /// Gets the unrounded cost of the current candidate in sixths of a bit.
            /// </summary>
            public int Cost { get; private set; }

            /// <summary>
            /// Gets the index of the first character in the current candidate.
            /// </summary>
            public int Start { get; private set; }

            /// <summary>
            /// Initializes the state with no active candidate.
            /// </summary>
            public ActiveSegment() => Cost = int.MaxValue;

            /// <summary>
            /// Keeps the cheaper of starting a new candidate and extending the current one.
            /// </summary>
            /// <param name="index">The character index where a new segment would start.</param>
            /// <param name="newSegmentCost">The cost of the preceding prefix and the new segment header in sixths of a bit.</param>
            /// <param name="characterCost">The cost of encoding the current character in sixths of a bit.</param>
            public void AddCharacter(int index, int newSegmentCost, int characterCost)
            {
                if (newSegmentCost < Cost)
                {
                    Start = index;
                    Cost = newSegmentCost;
                }

                Cost += characterCost;
            }

            /// <summary>
            /// Discards the candidate when the mode cannot encode the current character.
            /// </summary>
            public void Reset() => Cost = int.MaxValue;
        }
    }
}
