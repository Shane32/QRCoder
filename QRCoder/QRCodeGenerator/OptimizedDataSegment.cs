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
    /// Finds the shortest standard QR encoding of Latin-1 text using Numeric, Alphanumeric, and Byte modes.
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
        /// Gets the mode used to report capacity errors for mixed-mode Latin-1 text.
        /// </summary>
        public override EncodingMode EncodingMode => EncodingMode.Byte;

        /// <summary>
        /// Initializes the mixed-mode encoder for Latin-1 text.
        /// </summary>
        /// <param name="text">The Latin-1 text to encode.</param>
        public OptimizedLatin1DataSegment(string text)
            : base(text)
        {
        }

        /// <summary>
        /// Checks whether all characters can be encoded in Latin-1.
        /// </summary>
        /// <param name="text">The text to check.</param>
        /// <returns><see langword="true"/> if the encoder supports the text.</returns>
        public static bool CanEncode(string text) => IsValidISO(text);

        /// <summary>
        /// Calculates the minimum encoded length for the specified version.
        /// </summary>
        /// <param name="version">The standard QR code version that determines the segment header widths.</param>
        /// <returns>The total number of bits including segment headers, or <see cref="int.MaxValue"/> if the text exceeds the maximum character count.</returns>
        public override int GetBitLength(int version)
            => Text.Length <= MAX_CHARACTER_COUNT ? PlanSegments(version, default!) : int.MaxValue;

        /// <summary>
        /// Plans and writes the segments for the selected version.
        /// </summary>
        /// <param name="bitArray">The destination bit buffer.</param>
        /// <param name="startIndex">The bit offset at which to write the payload.</param>
        /// <param name="version">The selected standard QR code version.</param>
        /// <returns>The bit offset immediately after the encoded payload.</returns>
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

        // Record boundaries only when preparing to write the selected version.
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
