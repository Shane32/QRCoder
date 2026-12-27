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
}
