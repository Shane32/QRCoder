namespace QRCoderTests;

public class PostscriptQRCodeRendererTests
{
    [Fact]
    public void can_render_postscript_qrcode_simple()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string ps = new PostscriptQRCode(data).GetGraphic(5);
        ps.ShouldMatchApproved(x => x.NoDiff());
    }

    [Fact]
    public void can_render_postscript_qrcode_eps()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string ps = new PostscriptQRCode(data).GetGraphic(5, true);
        ps.ShouldMatchApproved(x => x.NoDiff());
    }

    [Fact]
    public void can_render_postscript_qrcode_size()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string ps = new PostscriptQRCode(data).GetGraphic(new Size(33, 33));
        ps.ShouldMatchApproved(x => x.NoDiff());
    }

    [Fact]
    public void can_render_postscript_qrcode_size_no_quiet_zones()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string ps = new PostscriptQRCode(data).GetGraphic(new Size(50, 50), false);
        ps.ShouldMatchApproved(x => x.NoDiff());
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void points_per_module_is_kept_with_and_without_quiet_zones(bool drawQuietZones, bool useColor)
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("test", QRCodeGenerator.ECCLevel.L, requestedVersion: 1);
        var qrCode = new PostscriptQRCode(data);

        string ps = useColor
            ? qrCode.GetGraphic(5, Color.Black, Color.White, drawQuietZones)
            : qrCode.GetGraphic(5, "#000000", "#ffffff", drawQuietZones);

        // Version 1 has 21 modules per side, or 29 with quiet zones.
        int size = (drawQuietZones ? 29 : 21) * 5;
        ps.ShouldContain($"%%BoundingBox: 0 0 {size} {size}");
        ps.ShouldContain($"/sz {size} def");
        ps.ShouldContain("/sc 5 def");
    }

    [Fact]
    public void can_render_postscript_qrcode_colors()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string ps = new PostscriptQRCode(data).GetGraphic(5, Color.Red, Color.Blue);
        ps.ShouldMatchApproved(x => x.NoDiff());
    }

    [Fact]
    public void can_render_postscript_qrcode_short_hex_colors()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        var qrCode = new PostscriptQRCode(data);
        qrCode.GetGraphic(5, "#F80", "#1aC").ShouldBe(qrCode.GetGraphic(5, "#FF8800", "#11AACC"));
    }
}
