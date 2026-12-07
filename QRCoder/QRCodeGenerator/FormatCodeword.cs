namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Represents the 15-bit format codeword for a standard or Micro QR code.
    /// </summary>
    private readonly struct FormatCodeword
    {
        private readonly int _bits;

        private FormatCodeword(int bits)
        {
            _bits = bits;
        }

        /// <summary>
        /// Encodes the format information and applies the fixed format mask for the symbol.
        /// </summary>
        /// <param name="version">The symbol version, 1 through 40 for standard QR or -1 through -4 for Micro QR.</param>
        /// <param name="level">The error correction level of the symbol.</param>
        /// <param name="maskPattern">The selected data mask index in the encoder's shared mask table.</param>
        /// <returns>The five format data bits followed by ten BCH parity bits, XORed with the fixed format mask.</returns>
        public static FormatCodeword Create(int version, ECCLevel level, int maskPattern)
        {
            int data;
            int formatMask;
            if (version > 0)
            {
                // The two error correction level bits precede the three data mask bits.
                int levelBits = level switch
                {
                    ECCLevel.L => 1,
                    ECCLevel.H => 2,
                    ECCLevel.Q => 3,
                    _ => 0
                };
                data = (levelBits << 3) | maskPattern;
                formatMask = 0x5412;
            }
            else
            {
                // Micro QR combines the version and error correction level into a three-bit symbol number.
                int symbolNumber = version switch
                {
                    -1 => 0,
                    -2 => level == ECCLevel.L ? 1 : 2,
                    -3 => level == ECCLevel.L ? 3 : 4,
                    _ => level switch { ECCLevel.L => 5, ECCLevel.M => 6, _ => 7 }
                };
                // Convert the shared mask index to the two-bit mask number that follows the symbol number.
                int microMask = maskPattern switch
                {
                    1 => 0,
                    4 => 1,
                    6 => 2,
                    _ => 3
                };
                data = (symbolNumber << 2) | microMask;
                formatMask = 0x4445;
            }

            // Both QR variants use the same BCH generator, then apply their fixed format mask to all 15 bits.
            return new(GetBchCodeword(data, dataBits: 5, parityBits: 10, generator: 0x537) ^ formatMask);
        }

        /// <summary>
        /// Gets the bit at the specified index.
        /// </summary>
        /// <param name="index">The bit index from 0 to 14, starting at the least significant bit.</param>
        /// <returns><see langword="true"/> if the bit is set, or <see langword="false"/> otherwise.</returns>
        public bool GetBit(int index) => (_bits & (1 << index)) != 0;
    }
}
