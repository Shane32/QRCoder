namespace QRCoderTests;

public class SvgQRCodeRendererTests
{
    [Fact]
    public void can_render_svg_qrcode_simple_unscaled()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string svg = new SvgQRCode(data).GetGraphic();
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_simple()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string svg = new SvgQRCode(data).GetGraphic(5);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = new SvgQRCode(data).GetGraphic(10, Color.Red, Color.White);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_viewbox_mode()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = new SvgQRCode(data).GetGraphic(new Size(128, 128));
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_viewbox_mode_viewboxattr()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = new SvgQRCode(data).GetGraphic(new Size(128, 128), sizingMode: SvgQRCode.SizingMode.ViewBoxAttribute);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_without_quietzones()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = new SvgQRCode(data).GetGraphic(10, Color.Red, Color.White, false);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_without_quietzones_hex()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = new SvgQRCode(data).GetGraphic(10, "#000000", "#ffffff", false);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

#if SYSTEM_DRAWING
    [Fact]
    public void can_render_svg_qrcode_with_png_logo_bitmap()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909346
        Bitmap logoBitmap = HelperFunctions.GetIconBitmap();
        var logoObj = new SvgQRCode.SvgLogo(iconRasterized: logoBitmap, 15);
        logoObj.GetMediaType().ShouldBe(SvgQRCode.SvgLogo.MediaType.PNG);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.DarkGray, Color.White, logo: logoObj);

        // remove PNG encoded bitmap from SVG and verify it separately (to avoid diffs due to different encoding settings of System.Drawing)
        var regex = new Regex(
            @"<image\b[^>]*\bxlink:href\s*=\s*[""']data:[^;""']+;base64,([A-Za-z0-9+/=]+)[""']",
            RegexOptions.IgnoreCase);
        Match match = regex.Match(svg);
        if (!match.Success || match.Groups.Count < 2)
            throw new InvalidOperationException("Could not find embedded image data in SVG output.");
        string base64Data = match.Groups[1].Value;
        byte[] imageData = Convert.FromBase64String(base64Data);
        imageData.ShouldMatchApprovedImage(discriminator: "embeddedLogo");
        svg = svg.Replace(base64Data, "=====BASE64DATA=====");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_with_png_logo_bitmap_without_background()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909346
        Bitmap logoBitmap = HelperFunctions.GetIconBitmap();
        var logoObj = new SvgQRCode.SvgLogo(iconRasterized: logoBitmap, 15, false);
        logoObj.GetMediaType().ShouldBe(SvgQRCode.SvgLogo.MediaType.PNG);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.DarkGray, Color.White, logo: logoObj);

        // remove PNG encoded bitmap from SVG and verify it separately (to avoid diffs due to different encoding settings of System.Drawing)
        var regex = new Regex(
            @"<image\b[^>]*\bxlink:href\s*=\s*[""']data:[^;""']+;base64,([A-Za-z0-9+/=]+)[""']",
            RegexOptions.IgnoreCase);
        Match match = regex.Match(svg);
        if (!match.Success || match.Groups.Count < 2)
            throw new InvalidOperationException("Could not find embedded image data in SVG output.");
        string base64Data = match.Groups[1].Value;
        byte[] imageData = Convert.FromBase64String(base64Data);
        imageData.ShouldMatchApprovedImage(discriminator: "embeddedLogo");
        svg = svg.Replace(base64Data, "=====BASE64DATA=====");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_with_png_logo_bitmap_without_quietzones()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909346
        Bitmap logoBitmap = HelperFunctions.GetIconBitmap();
        var logoObj = new SvgQRCode.SvgLogo(iconRasterized: logoBitmap, 15);
        logoObj.GetMediaType().ShouldBe(SvgQRCode.SvgLogo.MediaType.PNG);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.Black, Color.White, drawQuietZones: false, logo: logoObj);

        // remove PNG encoded bitmap from SVG and verify it separately (to avoid diffs due to different encoding settings of System.Drawing)
        var regex = new Regex(
            @"<image\b[^>]*\bxlink:href\s*=\s*[""']data:[^;""']+;base64,([A-Za-z0-9+/=]+)[""']",
            RegexOptions.IgnoreCase);
        Match match = regex.Match(svg);
        if (!match.Success || match.Groups.Count < 2)
            throw new InvalidOperationException("Could not find embedded image data in SVG output.");
        string base64Data = match.Groups[1].Value;
        byte[] imageData = Convert.FromBase64String(base64Data);
        imageData.ShouldMatchApprovedImage(discriminator: "embeddedLogo");
        svg = svg.Replace(base64Data, "=====BASE64DATA=====");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }
#endif

    [Fact]
    public void can_render_svg_qrcode_with_png_logo_bytearray()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909346
        byte[] logoBitmap = HelperFunctions.GetIconBytes();
        var logoObj = new SvgQRCode.SvgLogo(iconRasterized: logoBitmap, 15);
        logoObj.GetMediaType().ShouldBe(SvgQRCode.SvgLogo.MediaType.PNG);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.DarkGray, Color.White, logo: logoObj);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_with_svg_logo_embedded()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909361
        string logoSvg = HelperFunctions.GetIconSvg();
        var logoObj = new SvgQRCode.SvgLogo(logoSvg, 20);
        logoObj.GetMediaType().ShouldBe(SvgQRCode.SvgLogo.MediaType.SVG);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.DarkGray, Color.White, logo: logoObj);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Fact]
    public void can_render_svg_qrcode_with_svg_logo_image_tag()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);

        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909361
        string logoSvg = HelperFunctions.GetIconSvg();
        var logoObj = new SvgQRCode.SvgLogo(logoSvg, 20, iconEmbedded: false);

        string svg = new SvgQRCode(data).GetGraphic(10, Color.DarkGray, Color.White, logo: logoObj);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Theory]
    [InlineData("<!DOCTYPE svg><svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1 1\"/>")]
    [InlineData("<?xml version=\"1.0\"?><!DOCTYPE svg [<!ENTITY ns_svg \"http://www.w3.org/2000/svg\">]><svg xmlns=\"&ns_svg;\" viewBox=\"0 0 1 1\"/>")]
    public void embedded_svg_logo_with_doctype_renders_well_formed_svg(string logoSvg)
    {
        using var gen = new QRCodeGenerator();
        using QRCodeData data = gen.CreateQrCode("test", QRCodeGenerator.ECCLevel.H);
        using var qrCode = new SvgQRCode(data);

        string svg = qrCode.GetGraphic(10, "#000000", "#ffffff", logo: new SvgQRCode.SvgLogo(logoSvg));

        // Parsing fails if the logo's DOCTYPE ends up inside the QR code's root element.
        System.Xml.Linq.XNamespace ns = "http://www.w3.org/2000/svg";
        System.Xml.Linq.XDocument.Parse(svg).Root!.Elements(ns + "svg").Count().ShouldBe(1);
    }

    [Theory]
    [InlineData("width=\"48\" height=\"24\"", "0 0 48 24")]
    [InlineData("width=\"48px\" height=\"24.5px\"", "0 0 48 24.5")]
    [InlineData("width=\"1in\" height=\"72pt\"", "0 0 96 96")]
    [InlineData("width=\"25.4mm\" height=\"2.54cm\"", "0 0 96 96")]
    [InlineData("width=\"6pc\" height=\"96\"", "0 0 96 96")]
    [InlineData("width=\"48\" height=\"24\" viewBox=\"1 2 3 4\"", "1 2 3 4")] // an existing viewBox is kept
    [InlineData("width=\"100%\" height=\"100%\"", null)]
    [InlineData("width=\"0\" height=\"24\"", null)]
    [InlineData("width=\"48\"", null)]
    [InlineData("", null)]
    public void embedded_svg_logo_without_viewbox_is_scaled(string attributes, string? expectedViewBox)
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("A", QRCodeGenerator.ECCLevel.H);
        var logo = new SvgQRCode.SvgLogo($"<svg xmlns=\"http://www.w3.org/2000/svg\" {attributes}/>", 20);

        string svg = new SvgQRCode(data).GetGraphic(10, "#000000", "#ffffff", logo: logo);

        System.Xml.Linq.XElement logoElement = System.Xml.Linq.XDocument.Parse(svg).Root!.Elements().Last();
        logoElement.Name.LocalName.ShouldBe("svg");
        (logoElement.Attribute("viewBox")?.Value).ShouldBe(expectedViewBox);
        logoElement.Attribute("width")!.Value.ShouldBe("5.8");
        logoElement.Attribute("height")!.Value.ShouldBe("5.8");
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("fr-FR")]
    public void svg_logo_coordinates_use_invariant_culture(string cultureName)
    {
        CultureInfo currentCulture = System.Threading.Thread.CurrentThread.CurrentCulture;
        try
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);

            using var gen = new QRCodeGenerator();
            using QRCodeData data = gen.CreateQrCode("test", QRCodeGenerator.ECCLevel.H, requestedVersion: 1);
            using var qrCode = new SvgQRCode(data);
            var logo = new SvgQRCode.SvgLogo("<svg xmlns=\"http://www.w3.org/2000/svg\"/>", 20, iconEmbedded: false);

            string svg = qrCode.GetGraphic(10, "#000000", "#ffffff", logo: logo);

            // Version 1 includes 29 modules with quiet zones, giving a 5.8-module logo centered at 11.6.
            svg.ShouldContain("<image x=\"11.6\" y=\"11.6\" width=\"5.8\" height=\"5.8\"");
        }
        finally
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = currentCulture;
        }
    }

    [Fact]
    public void can_instantate_parameterless()
    {
        var svgCode = new SvgQRCode();
        svgCode.ShouldNotBeNull();
        svgCode.ShouldBeOfType<SvgQRCode>();
    }

    [Fact]
    public void can_render_svg_qrcode_from_helper()
    {
        //Create QR code                   
        string svg = SvgQRCodeHelper.GetQRCode("A", 2, "#000000", "#ffffff", QRCodeGenerator.ECCLevel.Q);
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void can_render_svg_qrcode_blue_light_with_half_red_dark(bool useColor)
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string svg = useColor
            ? new SvgQRCode(data).GetGraphic(10, Color.FromArgb(128, 255, 0, 0), Color.Blue)
            : new SvgQRCode(data).GetGraphic(10, "#FF000080", "#0000FF");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void can_render_svg_qrcode_transparent_light_with_black_dark(bool useColor)
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string svg = useColor
            ? new SvgQRCode(data).GetGraphic(10, Color.Black, Color.Transparent)
            : new SvgQRCode(data).GetGraphic(10, "#000", "transparent");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void can_render_svg_qrcode_transparent_light_with_half_red_dark(bool useColor)
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        string svg = useColor
            ? new SvgQRCode(data).GetGraphic(10, Color.FromArgb(128, 255, 0, 0), Color.Transparent)
            : new SvgQRCode(data).GetGraphic(10, "#FF000080", "transparent");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void can_render_svg_qrcode_transparent_dark_with_black_light(bool useColor)
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        string svg = useColor
            ? new SvgQRCode(data).GetGraphic(10, Color.Transparent, Color.Black)
            : new SvgQRCode(data).GetGraphic(10, "transparent", "#000");
        svg.ShouldMatchApproved(x => x.NoDiff().WithFileExtension("svg"));
    }
}
