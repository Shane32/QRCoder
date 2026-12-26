namespace QRCoderTests.PayloadGeneratorTests;

public class UrlTests
{
    [Theory]
    [InlineData("httpbin.org", "http://httpbin.org")]
    [InlineData("ftp://example.com/resource", "ftp://example.com/resource")]
    [InlineData("mailto:test@example.com", "mailto:test@example.com")]
    [InlineData("localhost:8080/resource", "http://localhost:8080/resource")]
    [InlineData("//example.com/resource", "http://example.com/resource")]
    public void url_uses_the_scheme_delimiter(string input, string expected)
    {
        string payload = new PayloadGenerator.Url(input).ToString();

        payload.ShouldBe(expected);
        Uri.IsWellFormedUriString(payload, UriKind.Absolute).ShouldBeTrue();
    }

    [Fact]
    public void url_should_build_http()
    {
        string url = "http://code-bude.net";

        var generator = new PayloadGenerator.Url(url);

        generator.ToString().ShouldBe("http://code-bude.net");
    }


    [Fact]
    public void url_should_build_https()
    {
        string url = "https://code-bude.net";

        var generator = new PayloadGenerator.Url(url);

        generator.ToString().ShouldBe("https://code-bude.net");
    }


    [Fact]
    public void url_should_build_https_all_caps()
    {
        string url = "HTTPS://CODE-BUDE.NET";

        var generator = new PayloadGenerator.Url(url);

        generator.ToString().ShouldBe("HTTPS://CODE-BUDE.NET");
    }


    [Fact]
    public void url_should_add_http()
    {
        string url = "code-bude.net";

        var generator = new PayloadGenerator.Url(url);

        generator.ToString().ShouldBe("http://code-bude.net");
    }
}
