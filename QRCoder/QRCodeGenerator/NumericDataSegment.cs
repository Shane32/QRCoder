namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Data segment optimized for numeric data encoding.
    /// </summary>
    private sealed class NumericDataSegment : DataSegment
    {
        /// <summary>
        /// Gets the encoding mode (always Numeric)
        /// </summary>
        public override EncodingMode EncodingMode => EncodingMode.Numeric;

        /// <summary>
        /// Initializes a new instance of the NumericDataSegment class.
        /// </summary>
        /// <param name="numericText">The numeric text to encode (should only contain digits)</param>
        public NumericDataSegment(string numericText)
            : base(numericText)
        {
        }

        /// <summary>
        /// Calculates the total bit length for this segment when encoded for a specific QR code version.
        /// </summary>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The total number of bits required for this segment</returns>
        public override int GetBitLength(int version)
        {
            return GetBitLength(Text.Length, version);
        }

        /// <summary>
        /// Calculates the total bit length for encoding numeric text of a given length for a specific QR code version.
        /// Includes mode indicator, count indicator, and data bits.
        /// </summary>
        /// <param name="textLength">The length of the numeric text</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The total number of bits required</returns>
        public static int GetBitLength(int textLength, int version)
        {
            int dataLength = textLength / 3 * 10 + (textLength % 3 == 1 ? 4 : textLength % 3 == 2 ? 7 : 0);
            return GetSegmentHeaderLength(version, EncodingMode.Numeric) + dataLength;
        }

        /// <summary>
        /// Writes this data segment to an existing DataBuffer at the specified index.
        /// </summary>
        /// <param name="dataBuffer">The target DataBuffer to write to</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// 
        /// <returns>The next index in the DataBuffer after the last bit written</returns>
        public override int WriteTo(DataBuffer dataBuffer, int version)
        {
            return WriteTo(Text, 0, Text.Length, dataBuffer, 0, version);
        }

        /// <summary>
        /// Writes a portion of numeric text to a DataBuffer at the specified index.
        /// Includes mode indicator, count indicator, and data bits.
        /// </summary>
        /// <param name="text">The full numeric text</param>
        /// <param name="startIndex">The starting index in the text to encode from</param>
        /// <param name="length">The number of characters to encode</param>
        /// <param name="dataBuffer">The target DataBuffer to write to</param>
        /// <param name="bitIndex">The starting index in the DataBuffer</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The next index in the DataBuffer after the last bit written</returns>
        public static int WriteTo(string text, int startIndex, int length, DataBuffer dataBuffer, int bitIndex, int version)
        {
            bitIndex = WriteSegmentHeader(EncodingMode.Numeric, length, version, dataBuffer, bitIndex);
            return PlainTextToBinaryNumeric(text, startIndex, length, dataBuffer, bitIndex);
        }
    }

    /// <summary>
    /// Converts a portion of numeric plain text into a binary format specifically optimized for QR codes, writing directly to an existing DataBuffer.
    /// Numeric compression groups up to 3 digits into 10 bits, less for remaining digits if they do not complete a group of three.
    /// </summary>
    /// <param name="plainText">The numeric text to be encoded, which should only contain digit characters.</param>
    /// <param name="offset">The starting index in the text to encode from.</param>
    /// <param name="length">The number of characters to encode.</param>
    /// <param name="dataBuffer">The target DataBuffer to write to.</param>
    /// <param name="bitIndex">The starting index in the DataBuffer where bits will be written.</param>
    /// <returns>The next index in the DataBuffer after the last bit written.</returns>
    private static int PlainTextToBinaryNumeric(string plainText, int offset, int length, DataBuffer dataBuffer, int bitIndex)
    {
        while (length >= 3)
        {
            int value = (plainText[offset] - '0') * 100 + (plainText[offset + 1] - '0') * 10 + (plainText[offset + 2] - '0');
            bitIndex = dataBuffer.WriteBits(bitIndex, value, 10);
            offset += 3;
            length -= 3;
        }

        if (length == 2)
            return dataBuffer.WriteBits(bitIndex, (plainText[offset] - '0') * 10 + (plainText[offset + 1] - '0'), 7);
        if (length == 1)
            return dataBuffer.WriteBits(bitIndex, plainText[offset] - '0', 4);

        return bitIndex;
    }
}
