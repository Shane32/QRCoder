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
        private SegmentStart[]? _prefixSegments;
        private int _plannedVersionGroup;
        private int _bitLength;

        public static bool CanEncode(string plainText) => IsValidISO(plainText);

        public override EncodingMode EncodingMode => EncodingMode.Byte;

        public OptimizedLatin1DataSegment(string plainText)
            : base(plainText)
        {
        }

        public override int GetBitLength(int version)
        {
            PlanSegments(version);
            return _bitLength;
        }

        private void PlanSegments(int version)
        {
            // The optimal plan can change only when the character count fields change width.
            int versionGroup = version < 10 ? 1 : version < 27 ? 10 : 27;
            if (_plannedVersionGroup == versionGroup)
                return;

            _plannedVersionGroup = versionGroup;
            if (Text.Length > MAX_CHARACTER_COUNT)
            {
                _bitLength = int.MaxValue;
                return;
            }

            _bitLength = 0;
            if (Text.Length == 0)
                return;

            int numericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Numeric) * COST_UNITS_PER_BIT;
            int alphanumericHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Alphanumeric) * COST_UNITS_PER_BIT;
            int byteHeaderCost = GetSegmentHeaderLength(version, EncodingMode.Byte) * COST_UNITS_PER_BIT;
            SegmentStart[] prefixSegments = _prefixSegments ??= new SegmentStart[Text.Length];

            // Even the largest symbol in each version group runs out of data bits before
            // any segment can exceed its mode's character count field.
            var numeric = new ActiveSegment();
            var alphanumeric = new ActiveSegment();
            var bytes = new ActiveSegment();
            for (int i = 0; i < Text.Length; i++)
            {
                int prefixCost = _bitLength * COST_UNITS_PER_BIT;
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
                _bitLength = (best.Cost + COST_UNITS_PER_BIT - 1) / COST_UNITS_PER_BIT;
                prefixSegments[i] = new SegmentStart(best.Start, mode);
            }
        }

        public override int WriteTo(BitArray bitArray, int startIndex, int version)
        {
            PlanSegments(version);
            int endIndex = startIndex + _bitLength;
            int bitIndex = endIndex;

            // Follow the optimal prefix choices backward and write each segment
            // directly at its final offset.
            for (int end = Text.Length; end > 0;)
            {
                SegmentStart segment = _prefixSegments![end - 1];
                int length = end - segment.Index;
                switch (segment.Mode)
                {
                    case EncodingMode.Numeric:
                        bitIndex -= NumericDataSegment.GetBitLength(length, version);
                        NumericDataSegment.WriteTo(Text, segment.Index, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Alphanumeric:
                        bitIndex -= AlphanumericDataSegment.GetBitLength(length, version);
                        AlphanumericDataSegment.WriteTo(Text, segment.Index, length, bitArray, bitIndex, version);
                        break;
                    case EncodingMode.Byte:
                        bitIndex -= GetSegmentHeaderLength(version, EncodingMode.Byte) + length * 8;
                        int index = WriteSegmentHeader(EncodingMode.Byte, length, version, bitArray, bitIndex);
                        for (int i = segment.Index; i < end; i++)
                        {
                            index = DecToBin(Text[i], 8, bitArray, index);
                        }
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported encoding mode");
                }
                end = segment.Index;
            }

            System.Diagnostics.Debug.Assert(bitIndex == startIndex);
            return endIndex;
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

        private readonly struct SegmentStart(int index, EncodingMode mode)
        {
            public int Index { get; } = index;
            public EncodingMode Mode { get; } = mode;
        }
    }
}
