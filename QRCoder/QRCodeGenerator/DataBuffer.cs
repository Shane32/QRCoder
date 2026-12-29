using System.Diagnostics;

namespace QRCoder;

public partial class QRCodeGenerator
{
    /// <summary>
    /// Stores QR code data with the most significant bit first in each byte.
    /// </summary>
    /// <remarks>
    /// Before writing, the destination bits must be zero. Writes preserve neighboring bits that share a byte with the destination.
    /// </remarks>
    internal readonly struct DataBuffer
    {
        public DataBuffer(int length)
        {
            Debug.Assert(length >= 0);
            Bytes = new byte[(length + 7) >>> 3];
            Length = length;
        }

        public byte[] Bytes { get; }
        public int Length { get; }

        public bool this[int index]
        {
            get
            {
                Debug.Assert((uint)index < (uint)Length);

                GetByteIndexAndBitOffset(index, out int byteIndex, out int bitOffset);
                int bitMask = 128 >> bitOffset;

                return (Bytes[byteIndex] & bitMask) != 0;
            }
        }

        public void SetBit(int index)
        {
            Debug.Assert((uint)index < (uint)Length);

            GetByteIndexAndBitOffset(index, out int byteIndex, out int bitOffset);
            int bitMask = 128 >> bitOffset;

            ref byte b = ref Bytes[byteIndex];

            Debug.Assert((b & bitMask) == 0);

            b |= (byte)bitMask;
        }

        public void WriteByte(int index, byte value)
        {
            Debug.Assert((uint)index < (uint)Length);
            Debug.Assert(index + 8 <= Length);

            GetByteIndexAndBitOffset(index, out int byteIndex, out int bitOffset);

            if (bitOffset == 0)
            {
                Debug.Assert(Bytes[byteIndex] == 0, "Bits should not be set already.");
                Bytes[byteIndex] = value;
            }
            else
            {
                bitOffset = 8 - bitOffset;

                int offsetValue = value << bitOffset;

                ref byte bl = ref Bytes[byteIndex + 1];
                ref byte bh = ref Bytes[byteIndex];

                unchecked
                {
                    Debug.Assert((bl & (byte)(0xFF << bitOffset)) == 0, "Bits should not be set already.");
                    Debug.Assert((bh & (byte)~(0xFF << bitOffset)) == 0, "Bits should not be set already.");

                    // Write the value
                    bl |= (byte)offsetValue;
                    bh |= (byte)(offsetValue >>> 8);
                }
            }
        }

        /// <summary>
        /// Converts a value to binary and stores the result in a DataBuffer starting from a specific index.
        /// </summary>
        /// <param name="index">The starting index in the DataBuffer where the bits will be stored.</param>
        /// <param name="value">The decimal number to convert to binary.</param>
        /// <param name="bitCount">The number of bits to use for the binary representation.</param>
        /// <returns>The next index in the DataBuffer after the last bit placed.</returns>
        public int WriteBits(int index, int value, int bitCount)
        {
            Debug.Assert((uint)index < (uint)Length);
            Debug.Assert(value >= 0);
            Debug.Assert((uint)bitCount <= 24);
            Debug.Assert(index + bitCount <= Length);
            Debug.Assert(value < 1 << bitCount, "Value should not contain more than bitCount bits.");

            // Do we have a partial byte to fill, and do we have enough bits to do so?
            int bitsInFirstByte = (8 - index) & 7;
            if (bitsInFirstByte > 0 && bitsInFirstByte <= bitCount)
            {
                bitCount -= bitsInFirstByte;
                int firstByteBits = value >>> bitCount;
                ref byte firstByte = ref Bytes[index >>> 3];

                Debug.Assert((firstByte & (1 << bitsInFirstByte) - 1) == 0, "Bits should not be set already.");

                firstByte |= (byte)firstByteBits;
                index += bitsInFirstByte;
            }

            // Fill bytes while we have enough bits to do so.
            while (bitCount >= 8)
            {
                Debug.Assert(Bytes[index >>> 3] == 0, "Bits should not be set already.");

                bitCount -= 8;
                Bytes[index >>> 3] = (byte)(value >>> bitCount);
                index += 8;
            }

            // Place the remaining bits.
            for (int i = bitCount - 1; i >= 0; i--)
            {
                // Check each bit from most significant to least significant
                if ((value & (1 << i)) != 0)
                    SetBit(index);
                index++;
            }

            return index;
        }

        private static void GetByteIndexAndBitOffset(int index, out int byteIndex, out int bitOffset)
        {
            byteIndex = index >>> 3;
            bitOffset = index & 7;
        }
    }
}
