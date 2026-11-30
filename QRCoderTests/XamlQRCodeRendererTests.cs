#if TEST_XAML
using System.Windows.Media;
using QRCoder.Xaml;

namespace QRCoderTests;

public class XamlQRCodeRendererTests
{
    [Fact]
    public void can_create_xaml_qrcode_standard_graphic()
    {
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.H);
        DrawingImage xCode = new XamlQRCode(data).GetGraphic(10);

        Bitmap bmp = HelperFunctions.BitmapSourceToBitmap(xCode);
        bmp.ShouldMatchApproved();
    }


    [Fact]
    public void can_instantate_qrcode_parameterless()
    {
        var svgCode = new XamlQRCode();
        svgCode.ShouldNotBeNull();
        svgCode.ShouldBeOfType<XamlQRCode>();
    }

    /*
    [Fact]
    public void can_render_qrcode_from_helper()
    {
        //Create QR code                   
        var bmp = BitmapQRCodeHelper.GetQRCode("This is a quick test! 123#?", 10, Color.Black, Color.White, QRCodeGenerator.ECCLevel.H);

        var result = HelperFunctions.BitmapToHash(bmp);
        result.ShouldBe("e8c61b8f0455924fe08ba68686d0d296");
    }
    */
}
#endif
