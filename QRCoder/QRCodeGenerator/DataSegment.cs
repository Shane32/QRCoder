namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Represents an abstract data segment for QR code encoding.
    /// </summary>
    private abstract class DataSegment
    {
        /// <summary>
        /// The text to encode
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// The number of characters (bytes for byte mode) written in the count indicator.
        /// </summary>
        public virtual int CharacterCount => Text.Length;

        /// <summary>
        /// Gets the encoding mode for this segment (Numeric, Alphanumeric, Byte, etc.)
        /// </summary>
        public abstract EncodingMode EncodingMode { get; }

        /// <summary>
        /// Initializes a new instance of the DataSegment class.
        /// </summary>
        /// <param name="text">The text to encode</param>
        protected DataSegment(string text)
        {
            Text = text;
        }

        /// <summary>
        /// Writes this data segment to an existing BitArray at the specified index for a specific QR code version.
        /// Chains to the next segment if present.
        /// </summary>
        /// <param name="bitArray">The target BitArray to write to</param>
        /// <param name="startIndex">The starting index in the BitArray where writing should begin</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The next index in the BitArray after the last bit written</returns>
        public abstract int WriteTo(BitArray bitArray, int startIndex, int version);

        /// <summary>
        /// Builds a complete BitArray from this data segment for a specific QR code version.
        /// </summary>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>A BitArray containing the complete encoded segment</returns>
        public BitArray ToBitArray(int version)
        {
            var bitArray = new BitArray(GetBitLength(version));
            WriteTo(bitArray, 0, version);
            return bitArray;
        }

        /// <summary>
        /// Calculates the total bit length for this segment when encoded for a specific QR code version.
        /// Includes the length of all chained segments.
        /// </summary>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The total number of bits required for this segment including mode indicator, count indicator, and data</returns>
        public abstract int GetBitLength(int version);
    }

    /// <summary>
    /// Calculates the length of a segment header for the selected QR version and mode.
    /// </summary>
    /// <param name="version">The symbol version, 1 to 40 for standard QR or -1 to -4 for Micro QR.</param>
    /// <param name="mode">The encoding mode of the segment.</param>
    /// <returns>The total number of bits used by the mode and character count indicators.</returns>
    private static int GetSegmentHeaderLength(int version, EncodingMode mode)
    {
        int modeBits = version > 0 ? 4 : -version - 1;
        return modeBits + GetCountIndicatorLength(version, mode);
    }

    /// <summary>
    /// Writes the mode and character count indicators for a standard or Micro QR segment.
    /// </summary>
    /// <param name="mode">The encoding mode of the segment.</param>
    /// <param name="count">The encoded byte count in byte mode, or the character count in other modes.</param>
    /// <param name="version">The symbol version, 1 to 40 for standard QR or -1 to -4 for Micro QR.</param>
    /// <param name="bits">The destination bit buffer.</param>
    /// <param name="index">The bit offset where the header begins.</param>
    /// <returns>The bit offset immediately after the header.</returns>
    private static int WriteSegmentHeader(EncodingMode mode, int count, int version, BitArray bits, int index)
    {
        if (version > 0)
        {
            index = DecToBin((int)mode, 4, bits, index);
        }
        else
        {
            // Micro QR uses a 0- to 3-bit mode indicator for versions M1 through M4.
            int microMode = mode switch
            {
                EncodingMode.Numeric => 0,
                EncodingMode.Alphanumeric => 1,
                EncodingMode.Byte => 2,
                _ => 3
            };
            index = DecToBin(microMode, -version - 1, bits, index);
        }
        return DecToBin(count, GetCountIndicatorLength(version, mode), bits, index);
    }
}
