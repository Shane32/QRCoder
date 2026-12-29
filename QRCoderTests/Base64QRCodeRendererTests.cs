namespace QRCoderTests;

public class Base64QRCodeRendererTests
{
    private readonly QRCodeData _data;

    public Base64QRCodeRendererTests()
    {
        var gen = new QRCodeGenerator();
        _data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
    }

    [Fact]
    public void can_render_base64_qrcode_blackwhite()
    {
        byte[] pngCodeGfx = new PngByteQRCode(_data).GetGraphic(5);
        string base64QRCode = new Base64QRCode(_data).GetGraphic(5);
        base64QRCode.ShouldBe(Convert.ToBase64String(pngCodeGfx));
    }

    [Fact]
    public void can_render_base64_qrcode_twice()
    {
        var renderer = new Base64QRCode(_data);
        string firstImage = renderer.GetGraphic(5);
        renderer.GetGraphic(5).ShouldBe(firstImage);
    }

    [Fact]
    public void can_render_base64_qrcode_noquietzones()
    {
        byte[] pngCodeGfx = new PngByteQRCode(_data).GetGraphic(5, false);
        string base64QRCode = new Base64QRCode(_data).GetGraphic(5, Color.Black, Color.White, false);
        base64QRCode.ShouldBe(Convert.ToBase64String(pngCodeGfx));
    }

    [Fact]
    public void can_render_base64_qrcode_color()
    {
        byte[] pngCodeGfx = new PngByteQRCode(_data).GetGraphic(5, new byte[] { 255, 0, 0 }, new byte[] { 0, 0, 255 });
        string base64QRCode = new Base64QRCode(_data).GetGraphic(5, Color.Red, Color.Blue);
        base64QRCode.ShouldBe(Convert.ToBase64String(pngCodeGfx));
    }

    [Theory]
    [InlineData("#000", "#fff", "#000000", "#ffffff")]
    [InlineData("#F80", "#1aC", "#FF8800", "#11AACC")]
    public void can_render_base64_qrcode_short_hex_colors(string darkColor, string lightColor, string fullDarkColor, string fullLightColor)
    {
        var renderer = new Base64QRCode(_data);
        renderer.GetGraphic(5, darkColor, lightColor).ShouldBe(renderer.GetGraphic(5, fullDarkColor, fullLightColor));
    }

    [Fact]
    public void can_render_base64_qrcode_transparent()
    {
        byte[] pngCodeGfx = new PngByteQRCode(_data).GetGraphic(5, new byte[] { 0, 255, 0, 255 }, new byte[] { 255, 255, 255, 0 });
        string base64QRCode = new Base64QRCode(_data).GetGraphic(5, Color.Lime, Color.Transparent);
        base64QRCode.ShouldBe(Convert.ToBase64String(pngCodeGfx));
    }

    [Fact]
    public void can_render_base64_qrcode_jpeg_throws_exception()
    {
        NotSupportedException ex = Should.Throw<NotSupportedException>(() =>
        {
#pragma warning disable CS0618 // Type or member is obsolete
            new Base64QRCode(_data).GetGraphic(5, Color.Black, Color.White, true, Base64QRCode.ImageType.Jpeg);
#pragma warning restore CS0618 // Type or member is obsolete
        });
        ex.Message.ShouldContain("Only PNG format is supported");
        ex.Message.ShouldContain("Jpeg");
    }
}
