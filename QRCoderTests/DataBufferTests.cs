namespace QRCoderTests;

public class DataBufferTests
{
    [Theory]
    [InlineData(0, 0b11111111, 0b11111111, 0b00000000)]
    [InlineData(0, 0b00000000, 0b00000000, 0b00000000)]
    [InlineData(2, 0b11111111, 0b00111111, 0b11000000)]
    [InlineData(4, 0b10000001, 0b00001000, 0b00010000)]
    [InlineData(2, 0b01111110, 0b00011111, 0b10000000)]
    [InlineData(4, 0b01111110, 0b00000111, 0b11100000)]
    [InlineData(4, 0b00001110, 0b00000000, 0b11100000)]
    public void validate_WriteByte(int index, byte value, byte expected0, byte expected1)
    {
        var dataBuffer = new QRCodeGenerator.DataBuffer(16);
        dataBuffer.Bytes.Length.ShouldBe(2);

        dataBuffer.WriteByte(index, value);

        dataBuffer.Bytes[0].ShouldBe(expected0);
        dataBuffer.Bytes[1].ShouldBe(expected1);
    }

    [Theory]
    [InlineData(0, 4, 0b1111, 0b11110000)]
    [InlineData(0, 4, 0b1011, 0b10110000)]
    [InlineData(4, 4, 0b1011, 0b00001011)]
    [InlineData(6, 4, 0b1011, 0b1100000000000010)]
    [InlineData(6, 12, 0b101011111101, 0b010000001011111100000010)]
    public void validate_WriteBits(int index, int bits, int value, int expected)
    {
        var dataBuffer = new QRCodeGenerator.DataBuffer(32);
        dataBuffer.Bytes.Length.ShouldBe(4);

        dataBuffer.WriteBits(index, value, bits);

        (dataBuffer.Bytes[0] | dataBuffer.Bytes[1] << 8 | dataBuffer.Bytes[2] << 16 | dataBuffer.Bytes[3] << 24).ShouldBe(expected);
    }

    [Fact]
    public void unaligned_writes_preserve_adjacent_bits_in_shared_bytes()
    {
        var dataBuffer = new QRCodeGenerator.DataBuffer(48);
        byte[] expected = [0xDE, 0xFB, 0xBB, 0xF5, 0xCA, 0x7B];

        // Write the surrounding fields first so both unaligned writes share bytes with already written bits.
        dataBuffer.WriteBits(0, 0xD, 4).ShouldBe(4);
        dataBuffer.WriteBits(28, 0x5C, 8).ShouldBe(36);
        dataBuffer.WriteBits(44, 0xB, 4).ShouldBe(48);

        dataBuffer.WriteByte(36, 0xA7);
        dataBuffer.WriteBits(4, 0xEFBBBF, 24).ShouldBe(28);

        dataBuffer.Bytes.ShouldBe(expected);
    }
}
