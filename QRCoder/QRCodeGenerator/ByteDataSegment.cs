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
        private readonly EciMode? _eciMode;
        private readonly bool _includeUtf8BOM;
        private readonly int _byteCount;

        public override int CharacterCount => checked(_byteCount + (_includeUtf8BOM ? 3 : 0));

        /// <summary>
        /// Gets the encoding mode (always Byte)
        /// </summary>
        public override EncodingMode EncodingMode => EncodingMode.Byte;

        /// <summary>
        /// Initializes a new instance of the ByteDataSegment class.
        /// </summary>
        /// <param name="text">The text to encode</param>
        /// <param name="encoding">The byte encoding to use.</param>
        /// <param name="eciMode">The ECI assignment to write, or <see langword="null"/> to omit the marker.</param>
        /// <param name="includeUtf8BOM">Whether to include a UTF-8 BOM for legacy callers.</param>
        public ByteDataSegment(string text, Encoding encoding, EciMode? eciMode, bool includeUtf8BOM = false)
            : base(text)
        {
            if (eciMode is not (null or EciMode.Iso8859_1 or EciMode.Iso8859_2 or EciMode.Utf8))
                throw new ArgumentOutOfRangeException(nameof(eciMode), eciMode, "Unsupported ECI mode.");

            _encoding = encoding;
            _eciMode = eciMode;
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
            int eciBits = _eciMode.HasValue ? 12 : 0;
            return checked(eciBits + GetSegmentHeaderLength(version, EncodingMode.Byte) + CharacterCount * 8);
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
            if (_eciMode is EciMode eciAssignment)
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

    private static Encoding GetEciEncoding(EciMode eciMode)
        => eciMode switch
        {
            EciMode.Iso8859_1 => _iso8859_1,
            // On .NET Core this code page requires a registered CodePagesEncodingProvider.
            EciMode.Iso8859_2 => _iso8859_2 ??= Encoding.GetEncoding(ISO_8859_2_CODE_PAGE),
            EciMode.Utf8 => Encoding.UTF8,
            _ => throw new ArgumentOutOfRangeException(nameof(eciMode), eciMode, "Unsupported ECI mode."),
        };
}
