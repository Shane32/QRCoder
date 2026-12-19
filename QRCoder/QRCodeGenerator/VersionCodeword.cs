namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Represents the 18-bit version codeword in a standard QR code of version 7 or higher.
    /// </summary>
    private readonly struct VersionCodeword
    {
        private readonly int _bits;

        private VersionCodeword(int bits)
        {
            _bits = bits;
        }

        /// <summary>
        /// Encodes a QR code version as six version bits followed by twelve BCH parity bits.
        /// </summary>
        /// <param name="version">The standard QR code version, from 7 to 40.</param>
        /// <returns>The encoded version codeword.</returns>
        public static VersionCodeword Create(int version) =>
            new(GetBchCodeword(version, dataBits: 6, parityBits: 12, generator: 0x1F25));

        /// <summary>
        /// Gets the bit at the specified index.
        /// </summary>
        /// <param name="index">The bit index from 0 to 17, starting at the least significant bit.</param>
        /// <returns><see langword="true"/> if the bit is set, or <see langword="false"/> otherwise.</returns>
        public bool GetBit(int index) => (_bits & (1 << index)) != 0;
    }
}
