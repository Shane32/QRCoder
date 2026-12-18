using QRCoder;
using Shouldly;
using Xunit;

namespace QRCoderApiTests;

public class NanoAddressTests
{
    private const string SAMPLE_ADDRESS = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

    [Fact]
    public void OmitsNullUInt128Amount()
    {
        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, (UInt128?)null);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("340282366920938463463374607431768211455")]
    public void KeepsExactUInt128Amount(string amount)
    {
        var amountRaw = UInt128.Parse(amount, CultureInfo.InvariantCulture);
        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, amountRaw);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount={amount}");
    }
}
