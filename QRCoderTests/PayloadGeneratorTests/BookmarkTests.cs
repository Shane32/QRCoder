namespace QRCoderTests.PayloadGeneratorTests;

public class BookmarkTests
{
    [Fact]
    public void bookmark_should_build()
    {
        string url = "http://code-bude.net";
        string title = "A nerd's blog";

        var generator = new PayloadGenerator.Bookmark(url, title);

        generator.ToString().ShouldBe("MEBKM:TITLE:A nerd's blog;URL:http\\://code-bude.net;;");
    }


    [Fact]
    public void bookmark_should_escape_input()
    {
        string url = "http://code-bude.net/fake,url.html";
        string title = "A nerd's blog: \\All;the;things\\";

        var generator = new PayloadGenerator.Bookmark(url, title);

        generator.ToString().ShouldBe("MEBKM:TITLE:A nerd's blog\\: \\\\All\\;the\\;things\\\\;URL:http\\://code-bude.net/fake\\,url.html;;");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void bookmark_rejects_a_blank_url(string url)
    {
        ArgumentException error = Should.Throw<ArgumentException>(() => new PayloadGenerator.Bookmark(url, "A bookmark"));
        error.ParamName.ShouldBe("url");
    }

    [Fact]
    public void bookmark_is_recognized_by_zxing()
    {
        var generator = new PayloadGenerator.Bookmark("https://example.com", "A bookmark");
        var result = new ZXing.Result(generator.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.URIParsedResult>()
            .URI.ShouldBe("https://example.com");
    }
}
