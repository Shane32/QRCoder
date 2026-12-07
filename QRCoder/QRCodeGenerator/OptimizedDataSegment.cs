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
    /// Data segment that optimizes encoding by analyzing character patterns and switching between
    /// encoding modes (Numeric, Alphanumeric, Byte) to minimize the total bit length.
    /// It does not support Kanji mode.
    /// </summary>
    private sealed class OptimizedLatin1DataSegment : DataSegment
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

        /// <summary>
        /// Checks if the given string can be encoded using optimized Latin-1 encoding.
        /// Returns true if all characters are within the ISO-8859-1 range (0x00-0xFF).
        /// </summary>
        /// <param name="plainText">The text to check</param>
        /// <returns>True if the text can be encoded as ISO-8859-1, false otherwise</returns>
        public static bool CanEncode(string plainText) => IsValidISO(plainText);

        /// <summary>
        /// Gets the encoding mode (used only for DataTooLongException)
        /// </summary>
        public override EncodingMode EncodingMode => EncodingMode.Byte;

        /// <summary>
        /// Initializes a new instance of the <see cref="OptimizedLatin1DataSegment"/> class.
        /// </summary>
        /// <param name="plainText">The text to encode with optimized mode switching</param>
        public OptimizedLatin1DataSegment(string plainText)
            : base(plainText)
        {
        }

        /// <summary>
        /// Calculates the total bit length for this segment when encoded for a specific QR code version.
        /// </summary>
        /// <param name="version">The standard QR code version (1-40)</param>
        /// <returns>The total number of bits including segment headers, or <see cref="int.MaxValue"/> if the text exceeds the maximum character count.</returns>
        public override int GetBitLength(int version)
            => Text.Length <= MAX_CHARACTER_COUNT ? PlanSegments(version, default!) : int.MaxValue;

        /// <summary>
        /// Writes this data segment to an existing BitArray at the specified index.
        /// </summary>
        /// <param name="bitArray">The target BitArray to write to</param>
        /// <param name="startIndex">The starting index in the BitArray</param>
        /// <param name="version">The standard QR code version (1-40)</param>
        /// <returns>The next index in the BitArray after the last bit written</returns>
        public override int WriteTo(BitArray bitArray, int startIndex, int version)
        {
            int length = Text.Length;
            if (length == 0)
                return startIndex;

            System.Diagnostics.Debug.Assert(length <= MAX_CHARACTER_COUNT);
#if HAS_SPAN
            if (length <= MAX_STACK_ENTRIES)
                return WriteSegments(bitArray, startIndex, version, stackalloc ushort[length]);

            ushort[] rented = ArrayPool<ushort>.Shared.Rent(length);
            try
            {
                return WriteSegments(bitArray, startIndex, version, rented.AsSpan(0, length));
            }
            finally
            {
                ArrayPool<ushort>.Shared.Return(rented);
            }
#else
            return WriteSegments(bitArray, startIndex, version, new ushort[length]);
#endif
        }

        /// <summary>
        /// Measures the same segments that will be emitted once the version is known.
        /// Records boundaries only when preparing to write the selected version.
        /// </summary>
        private int PlanSegments(int version, SegmentTrace trace)
        {
            int numericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Numeric) * COST_UNITS_PER_BIT;
            int alphanumericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Alphanumeric) * COST_UNITS_PER_BIT;
            int byteHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Byte) * COST_UNITS_PER_BIT;
            int bitLength = 0;

            // Even the largest symbol in each version group runs out of data bits before
            // any segment can exceed its mode's character count field.
            var numeric = new ActiveSegment();
            var alphanumeric = new ActiveSegment();
            var bytes = new ActiveSegment();
            for (int i = 0; i < Text.Length; i++)
            {
                int prefixCost = bitLength * COST_UNITS_PER_BIT;
                char c = Text[i];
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
                if (trace is { Length: > 0 })
                    trace[i] = (ushort)(best.Start | ((int)mode << INDEX_BITS));
            }

            return bitLength;
        }

        /// <summary>
        /// Plans the segments for the selected version and writes them to the bit buffer at the specified offset.
        /// </summary>
        private int WriteSegments(BitArray bitArray, int startIndex, int version, SegmentTrace trace)
        {
            int endIndex = startIndex + PlanSegments(version, trace);
            int bitIndex = endIndex;

            // Follow the optimal prefix choices backward and write each segment
            // directly at its final offset.
            for (int end = Text.Length; end > 0;)
            {
                ushort entry = trace[end - 1];
                int start = entry & INDEX_MASK;
                int length = end - start;
                switch ((EncodingMode)(entry >> INDEX_BITS))
                {
                    case EncodingMode.Numeric:
                        bitIndex -= NumericDataSegment.GetBitLength(length, version);
                        NumericDataSegment.WriteTo(Text, start, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Alphanumeric:
                        bitIndex -= AlphanumericDataSegment.GetBitLength(length, version);
                        AlphanumericDataSegment.WriteTo(Text, start, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Byte:
                        bitIndex -= GetSegmentHeaderLength(version, EncodingMode.Byte) + length * 8;
                        int index = WriteSegmentHeader(EncodingMode.Byte, length, version, bitArray, bitIndex);
                        // write data - encode as ISO-8859-1
                        for (int i = start; i < end; i++)
                        {
                            index = DecToBin(Text[i], 8, bitArray, index);
                        }
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported encoding mode");
                }
                end = start;
            }

            System.Diagnostics.Debug.Assert(bitIndex == startIndex);
            return endIndex;
        }

        /// <summary>
        /// Tracks the starting index and cost of the cheapest open segment for one encoding mode.
        /// </summary>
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
            public ActiveSegment()
            {
                Cost = int.MaxValue;
            }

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
