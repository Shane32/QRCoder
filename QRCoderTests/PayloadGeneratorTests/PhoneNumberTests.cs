namespace QRCoderTests.PayloadGeneratorTests;

public class PhoneNumberTests
{
    [Fact]
    public void telephone_uri_removes_spaces_from_the_subscriber()
    {
        string payload = new PayloadGenerator.PhoneNumber("+1 (212) 555-0123;ext=5").ToString();

        payload.ShouldBe("tel:+1(212)555-0123;ext=5");
        Uri.IsWellFormedUriString(payload, UriKind.Absolute).ShouldBeTrue();
    }

    [Fact]
    public void phonenumber_should_build()
    {
        string number = "+495321123456";

        var generator = new PayloadGenerator.PhoneNumber(number);

        generator.ToString().ShouldBe("tel:+495321123456");
    }
}
