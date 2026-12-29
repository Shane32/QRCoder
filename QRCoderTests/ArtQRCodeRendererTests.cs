namespace QRCoderTests;

public class ArtQRCodeRendererTests
{
    [Fact]
    public void can_create_standard_qrcode_graphic()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        Bitmap bmp = new ArtQRCode(data).GetGraphic(10);
        bmp.ShouldMatchApproved();
    }

    [Fact]
    public void can_create_standard_qrcode_graphic_with_custom_finder()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        var finder = new Bitmap(70, 70);
        using (var g = Graphics.FromImage(finder))
        {
            g.FillRectangle(Brushes.Red, 0, 0, 70, 70);
        }
        Bitmap bmp = new ArtQRCode(data).GetGraphic(10, Color.Black, Color.White, Color.Transparent, finderPatternImage: finder);
        bmp.ShouldMatchApproved();
    }

    [Fact]
    public void can_create_standard_qrcode_graphic_without_quietzone()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        Bitmap bmp = new ArtQRCode(data).GetGraphic(10, Color.Black, Color.White, Color.Transparent, drawQuietZones: false);
        bmp.ShouldMatchApproved();
    }

    [Fact]
    public void can_create_standard_qrcode_graphic_with_background()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        Bitmap bmp = new ArtQRCode(data).GetGraphic(HelperFunctions.GetIconBitmap());
        //Used logo is licensed under public domain. Ref.: https://thenounproject.com/Iconathon1/collection/redefining-women/?i=2909346
        bmp.ShouldMatchApproved();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void micro_qrcode_has_only_one_finder_pattern(bool drawQuietZones)
    {
        const int pixelsPerModule = 10;
        QRCodeData data = QRCodeGenerator.GenerateMicroQrCode("12345", QRCodeGenerator.ECCLevel.L);
        using Bitmap bmp = new ArtQRCode(data).GetGraphic(pixelsPerModule, Color.Black, Color.White, Color.Blue, pixelSizeFactor: 0.5, drawQuietZones: drawQuietZones);

        int offset = drawQuietZones ? 4 : 0;
        int matrixOffset = 4 - offset;
        int numModules = bmp.Width / pixelsPerModule;
        for (int y = 0; y < numModules; y++)
        {
            for (int x = 0; x < numModules; x++)
            {
                // Modules of the finder pattern are filled squares, all others are dots that leave the corner of the module empty
                bool isFinder = x >= offset && x < offset + 7 && y >= offset && y < offset + 7;
                bool isFilled = bmp.GetPixel(x * pixelsPerModule, y * pixelsPerModule).ToArgb() != Color.Blue.ToArgb();
                isFilled.ShouldBe(isFinder, $"module {x},{y}");

                // The center of every module shows its color, whether it is a square or a dot
                Color expected = data.ModuleMatrix[y + matrixOffset][x + matrixOffset] ? Color.Black : Color.White;
                Color center = bmp.GetPixel(x * pixelsPerModule + pixelsPerModule / 2, y * pixelsPerModule + pixelsPerModule / 2);
                center.ToArgb().ShouldBe(expected.ToArgb(), $"center of module {x},{y}");
            }
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void micro_qrcode_custom_finder_does_not_cover_data(bool drawQuietZones)
    {
        const int pixelsPerModule = 10;
        QRCodeData data = QRCodeGenerator.GenerateMicroQrCode("12345", QRCodeGenerator.ECCLevel.L);
        using var finder = new Bitmap(70, 70);
        using (var g = Graphics.FromImage(finder))
        {
            g.FillRectangle(Brushes.Red, 0, 0, 70, 70);
        }
        using Bitmap bmp = new ArtQRCode(data).GetGraphic(pixelsPerModule, Color.Black, Color.White, Color.White, drawQuietZones: drawQuietZones, finderPatternImage: finder);

        int offset = drawQuietZones ? 4 : 0;
        int matrixOffset = 4 - offset;
        int numModules = bmp.Width / pixelsPerModule;
        for (int y = 0; y < numModules; y++)
        {
            for (int x = 0; x < numModules; x++)
            {
                bool isFinder = x >= offset && x < offset + 7 && y >= offset && y < offset + 7;
                Color expected = isFinder ? Color.Red : data.ModuleMatrix[y + matrixOffset][x + matrixOffset] ? Color.Black : Color.White;
                Color center = bmp.GetPixel(x * pixelsPerModule + pixelsPerModule / 2, y * pixelsPerModule + pixelsPerModule / 2);
                center.ToArgb().ShouldBe(expected.ToArgb(), $"module {x},{y}");
            }
        }
    }

    [Fact]
    public void should_throw_pixelfactor_oor_exception()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        var aCode = new ArtQRCode(data);

        ArgumentOutOfRangeException exception = Should.Throw<ArgumentOutOfRangeException>(() => aCode.GetGraphic(10, Color.Black, Color.White, Color.Transparent, pixelSizeFactor: 2));
        exception.Message.ShouldStartWith("The parameter pixelSizeFactor must be between 0 and 1. (0-100%)");
    }

    [Fact]
    public void can_render_artqrcode_from_helper()
    {
        //Create QR code
#pragma warning disable CS0618 // Verify the legacy renderer helper.
        Bitmap bmp = ArtQRCodeHelper.GetQRCode("A", 10, Color.Black, Color.White, Color.Transparent, QRCodeGenerator.ECCLevel.L);
#pragma warning restore CS0618
        bmp.ShouldMatchApproved();
    }
}
