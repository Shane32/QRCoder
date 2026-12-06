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

        public EncodingMode EncodingMode => _segment?.EncodingMode ?? EncodingMode.Byte;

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
            public int Cost { get; private set; }
            public int Start { get; private set; }

            public ActiveSegment() => Cost = int.MaxValue;

            public void AddCharacter(int index, int newSegmentCost, int characterCost)
            {
                if (newSegmentCost < Cost)
                {
                    Start = index;
                    Cost = newSegmentCost;
                }

                Cost += characterCost;
            }

            public void Reset() => Cost = int.MaxValue;
        }
    }
}
