#if HAS_SPAN
using System.Buffers;
#endif

namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Data segment for byte mode encoding (used for UTF-8 and other text encodings).
    /// </summary>
    private sealed class ByteDataSegment : DataSegment
    {
        private readonly Encoding _encoding;
        private readonly EciMode _eciMode;
        private readonly bool _includeUtf8BOM;
        private readonly int _byteCount;

        public override int CharacterCount => _byteCount + (_includeUtf8BOM ? 3 : 0);

        /// <summary>
        /// Gets the encoding mode (always Byte)
        /// </summary>
        public override EncodingMode EncodingMode => EncodingMode.Byte;

        /// <summary>
        /// Initializes a new instance of the ByteDataSegment class.
        /// </summary>
        /// <param name="text">The text to encode</param>
        /// <param name="forceUtf8">Whether to force UTF-8 encoding</param>
        /// <param name="utf8BOM">Whether to include UTF-8 BOM</param>
        /// <param name="eciMode">The ECI mode to use</param>
        public ByteDataSegment(string text, bool forceUtf8, bool utf8BOM, EciMode eciMode)
            : base(text)
        {
            _eciMode = eciMode;
            _encoding = GetTargetEncoding(text, eciMode, utf8BOM, forceUtf8, out _includeUtf8BOM);
            _byteCount = _encoding.GetByteCount(text);
        }

        /// <summary>
        /// Calculates the total bit length for this segment when encoded for a specific QR code version.
        /// </summary>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The total number of bits required for this segment</returns>
        public override int GetBitLength(int version)
        {
            int eciBits = _eciMode == EciMode.Default ? 0 : 12;
            return eciBits + GetSegmentHeaderLength(version, EncodingMode.Byte) + CharacterCount * 8;
        }

        /// <summary>
        /// Writes this data segment to an existing BitArray at the specified index.
        /// </summary>
        /// <param name="bitArray">The target BitArray to write to</param>
        /// <param name="startIndex">The starting index in the BitArray</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The next index in the BitArray after the last bit written</returns>
        public override int WriteTo(BitArray bitArray, int startIndex, int version)
        {
            int index = startIndex;

            // write eci mode if present
            if (_eciMode != EciMode.Default)
            {
                index = DecToBin((int)EncodingMode.ECI, 4, bitArray, index);
                index = DecToBin((int)_eciMode, 8, bitArray, index);
            }

            index = WriteSegmentHeader(EncodingMode.Byte, CharacterCount, version, bitArray, index);
            if (_includeUtf8BOM)
                index = DecToBin(0xEFBBBF, 24, bitArray, index);

#if HAS_SPAN
            const int maxStackBytes = 512;
            byte[]? rented = null;
            Span<byte> bytes = _byteCount <= maxStackBytes
                ? stackalloc byte[_byteCount]
                : (rented = ArrayPool<byte>.Shared.Rent(_byteCount)).AsSpan(0, _byteCount);
            try
            {
                _encoding.GetBytes(Text, bytes);
                return CopyToBitArray(bytes, bitArray, index);
            }
            finally
            {
                if (rented != null)
                    ArrayPool<byte>.Shared.Return(rented);
            }
#else
            return CopyToBitArray(_encoding.GetBytes(Text), bitArray, index);
#endif
        }
    }

    private static readonly Encoding _iso8859_1 =
#if NET5_0_OR_GREATER
        Encoding.Latin1;
#else
        Encoding.GetEncoding(28591); // ISO-8859-1
#endif
    private static Encoding? _iso8859_2;

    /// <summary>
    /// Determines the target encoding for the given text and encoding parameters.
    /// </summary>
    /// <param name="plainText">The text to be encoded.</param>
    /// <param name="eciMode">The ECI mode that specifies the character encoding to use.</param>
    /// <param name="utf8BOM">Specifies whether to include a Byte Order Mark (BOM) for UTF-8 encoding.</param>
    /// <param name="forceUtf8">Forces UTF-8 encoding regardless of the text content's compatibility with ISO-8859-1.</param>
    /// <param name="includeUtf8BOM">Output parameter indicating whether the UTF-8 BOM should be included.</param>
    /// <returns>The encoding to use for the text.</returns>
    private static Encoding GetTargetEncoding(string plainText, EciMode eciMode, bool utf8BOM, bool forceUtf8, out bool includeUtf8BOM)
    {
        Encoding targetEncoding;

        // Check if the text is valid ISO-8859-1 and UTF-8 is not forced, then encode using ISO-8859-1.
        if (eciMode == EciMode.Default && !forceUtf8 && IsValidISO(plainText))
        {
            targetEncoding = _iso8859_1;
            includeUtf8BOM = false;
        }
        else
        {
            // Determine the encoding based on the specified ECI mode.
            switch (eciMode)
            {
                case EciMode.Iso8859_1:
                    // Convert text to ISO-8859-1 and encode.
                    targetEncoding = _iso8859_1;
                    includeUtf8BOM = false;
                    break;
                case EciMode.Iso8859_2:
                    // Note: ISO-8859-2 is not natively supported on .NET Core
                    //
                    // Users must install the System.Text.Encoding.CodePages package and call Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
                    // before using this encoding mode.
                    _iso8859_2 ??= Encoding.GetEncoding(28592); // ISO-8859-2
                    // Convert text to ISO-8859-2 and encode.
                    targetEncoding = _iso8859_2;
                    includeUtf8BOM = false;
                    break;
                case EciMode.Default:
                case EciMode.Utf8:
                default:
                    // Handle UTF-8 encoding, optionally adding a BOM if specified.
                    targetEncoding = Encoding.UTF8;
                    includeUtf8BOM = utf8BOM;
                    break;
            }
        }

        return targetEncoding;
    }
}
