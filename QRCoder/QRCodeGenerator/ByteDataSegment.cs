using System.Buffers;

namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Data segment for byte mode encoding (used for UTF-8 and other text encodings).
    /// </summary>
    private sealed class ByteDataSegment : DataSegment
    {
        private readonly Encoding _encoding;
        private readonly EciMode? _eciAssignment;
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
        /// <param name="encoding">The byte encoding to use.</param>
        /// <param name="eciAssignment">The ECI assignment to write, if any.</param>
        /// <param name="includeUtf8BOM">Whether to include a UTF-8 BOM for legacy callers.</param>
        public ByteDataSegment(string text, Encoding encoding, EciMode? eciAssignment, bool includeUtf8BOM = false)
            : base(text)
        {
            _encoding = encoding;
            _eciAssignment = eciAssignment;
            _includeUtf8BOM = includeUtf8BOM;
            _byteCount = encoding.GetByteCount(text);
        }

        /// <summary>
        /// Calculates the total bit length for this segment when encoded for a specific QR code version.
        /// </summary>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The total number of bits required for this segment</returns>
        public override int GetBitLength(int version)
        {
            int eciBits = _eciAssignment.HasValue ? 12 : 0;
            return eciBits + GetSegmentHeaderLength(version, EncodingMode.Byte) + CharacterCount * 8;
        }

        /// <summary>
        /// Writes this data segment starting at bit zero in the DataBuffer.
        /// </summary>
        /// <param name="dataBuffer">The target DataBuffer to write to</param>
        /// <param name="version">The QR code version (1-40, or -1 to -4 for Micro QR)</param>
        /// <returns>The next index in the DataBuffer after the last bit written</returns>
        public override int WriteTo(DataBuffer dataBuffer, int version)
        {
            int index = 0;

            // write eci mode if present
            if (_eciAssignment is EciMode eciAssignment)
            {
                index = dataBuffer.WriteBits(index, (int)EncodingMode.ECI, 4);
                dataBuffer.WriteByte(index, (byte)eciAssignment);
                index += 8;
            }

            index = WriteSegmentHeader(EncodingMode.Byte, CharacterCount, version, dataBuffer, index);
            if (_includeUtf8BOM)
                index = dataBuffer.WriteBits(index, 0xEFBBBF, 24);

#if !NETSTANDARD2_0
            const int maxStackBytes = 512;
            byte[]? rented = null;
            Span<byte> bytes = (_byteCount <= maxStackBytes
                ? stackalloc byte[maxStackBytes]
                : rented = ArrayPool<byte>.Shared.Rent(_byteCount)
            ).Slice(0, _byteCount);

            try
            {
                _encoding.GetBytes(Text, bytes);
                return CopyToDataBuffer(bytes, dataBuffer, index);
            }
            finally
            {
                if (rented != null)
                    ArrayPool<byte>.Shared.Return(rented);
            }
#else
            return CopyToDataBuffer(_encoding.GetBytes(Text), dataBuffer, index);
#endif
        }
    }

    private const int ISO_8859_1_CODE_PAGE = 28591;
    private const int ISO_8859_2_CODE_PAGE = 28592;
    private const int UTF8_CODE_PAGE = 65001;

    private static readonly Encoding _iso8859_1 =
#if NET5_0_OR_GREATER
        Encoding.Latin1;
#else
        Encoding.GetEncoding(ISO_8859_1_CODE_PAGE);
#endif
    private static Encoding? _iso8859_2;

    private static ByteDataSegment CreateExplicitByteSegment(string plainText, EciMode eciMode, Encoding? textEncoding)
    {
        if (textEncoding == null)
            return new ByteDataSegment(plainText, GetEciEncoding(eciMode), eciMode);
        if (eciMode == EciMode.NoEci)
            return new ByteDataSegment(plainText, textEncoding, null);

        EciMode? encodingAssignment = textEncoding.CodePage switch
        {
            ISO_8859_1_CODE_PAGE => EciMode.Iso8859_1,
            ISO_8859_2_CODE_PAGE => EciMode.Iso8859_2,
            UTF8_CODE_PAGE => EciMode.Utf8,
            _ => null,
        };
        if (eciMode == EciMode.Default && encodingAssignment == null)
            throw new ArgumentException("The encoding has no supported ECI assignment. Use EciMode.NoEci to encode without a header.", nameof(textEncoding));
        if (eciMode != EciMode.Default && eciMode != encodingAssignment)
            throw new ArgumentException("The encoding does not match the specified ECI assignment.", nameof(textEncoding));
        if (eciMode == EciMode.Default && encodingAssignment == EciMode.Iso8859_1)
            encodingAssignment = null;

        return new ByteDataSegment(plainText, textEncoding, encodingAssignment);
    }

    private static Encoding GetEciEncoding(EciMode eciMode)
        => eciMode switch
        {
            EciMode.Iso8859_1 => _iso8859_1,
            // On .NET Core this code page requires a registered CodePagesEncodingProvider.
            EciMode.Iso8859_2 => _iso8859_2 ??= Encoding.GetEncoding(ISO_8859_2_CODE_PAGE),
            EciMode.Utf8 => Encoding.UTF8,
            _ => throw new ArgumentOutOfRangeException(nameof(eciMode), eciMode, "Unsupported ECI mode."),
        };

    private static ByteDataSegment CreateLegacyByteSegment(string plainText, bool forceUtf8, bool utf8BOM, EciMode eciMode)
    {
        Encoding encoding = eciMode switch
        {
            EciMode.Default or EciMode.NoEci when !forceUtf8 && IsValidISO(plainText) => _iso8859_1,
            EciMode.Iso8859_1 or EciMode.Iso8859_2 => GetEciEncoding(eciMode),
            _ => Encoding.UTF8,
        };
        EciMode? assignment = eciMode is EciMode.Default or EciMode.NoEci ? null : eciMode;
        return new ByteDataSegment(plainText, encoding, assignment, utf8BOM && encoding.CodePage == UTF8_CODE_PAGE);
    }
}
