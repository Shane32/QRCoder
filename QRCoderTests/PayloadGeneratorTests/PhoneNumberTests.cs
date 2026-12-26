namespace QRCoderTests.PayloadGeneratorTests;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("7042;phone-context=+1-914-555")]
    [InlineData("7042;phone-context=example.com")]
    public void telephone_uri_keeps_a_local_number_with_context(string number)
    {
        var generator = new PayloadGenerator.PhoneNumber(number);

        generator.ToString().ShouldBe($"tel:{number}");
    }

    [Theory]
    [InlineData("7042")]
    [InlineData("7042;phone-context=")]
    [InlineData("7042;phone-context=+")]
    public void telephone_uri_requires_context_for_local_numbers(string number)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.PhoneNumber(number)).ParamName.ShouldBe("number");
    }

    [Fact]
    public void phonenumber_should_build()
    {
        string number = "+495321123456";

        var generator = new PayloadGenerator.PhoneNumber(number);

        generator.ToString().ShouldBe("tel:+495321123456");
    }
}
