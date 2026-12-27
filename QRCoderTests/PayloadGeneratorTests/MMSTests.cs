using ZXing;
using ZXing.Client.Result;
using ZXing.Common;
using MMSEncoding = QRCoder.PayloadGenerator.MMS.MMSEncoding;
using QrDecoder = ZXing.QrCode.Internal.Decoder;

namespace QRCoderTests.PayloadGeneratorTests;

public class MMSTests
{
    [Fact]
    public void mms_should_build_type_MMS()
    {
        string number = "01601234567";
        string message = "A tiny MMS";
        MMSEncoding encoding = MMSEncoding.MMS;

        var generator = new PayloadGenerator.MMS(number, message, encoding);

        generator.ToString().ShouldBe("mms:01601234567?body=A%20tiny%20MMS");
    }

    [Fact]
    public void mmsto_should_encode_text_as_a_subject_header()
    {
        var payload = new PayloadGenerator.MMS("+12125550123", "Café: tea & cake?", MMSEncoding.MMSTO);

        payload.ToString().ShouldBe("mmsto:+12125550123?subject=Caf%C3%A9%3A%20tea%20%26%20cake%3F");
    }

    [Fact]
    public void mmsto_zxing_should_keep_unicode_body_literal()
    {
        var payload = new PayloadGenerator.MMS("01601234567", "A tiny MMS: café & tea", MMSEncoding.MMSTO_ZXING);

        payload.ToString().ShouldBe("mmsto:01601234567:A tiny MMS: café & tea");
    }

    [Fact]
    public void mmsto_zxing_should_round_trip_ascii_body()
    {
        const string number = "01601234567";
        const string message = "A tiny MMS: tea & cake?";
        var payload = new PayloadGenerator.MMS(number, message, MMSEncoding.MMSTO_ZXING);

        using QRCodeData qr = QRCodeGenerator.GenerateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        DecoderResult decoded = new QrDecoder().decode(HelperFunctions.GetQrSymbol(qr), null);
        decoded.ShouldNotBeNull();

        var result = new Result(decoded.Text, null, null, BarcodeFormat.QR_CODE);
        SMSParsedResult parsed = ResultParser.parseResult(result).ShouldBeOfType<SMSParsedResult>();
        parsed.Numbers.ShouldBe(new[] { number });
        parsed.Body.ShouldBe(message);
        parsed.Subject.ShouldBeNull();
    }

    [Theory]
    [InlineData(MMSEncoding.MMSTO)]
    [InlineData(MMSEncoding.MMSTO_ZXING)]
    public void mmsto_without_text_contains_only_the_number(MMSEncoding encoding)
    {
        var generator = new PayloadGenerator.MMS("+12125550123", encoding);

        generator.ToString().ShouldBe("mmsto:+12125550123");
    }

    [Fact]
    public void mms_should_not_add_unused_params()
    {
        string number = "01601234567";

        var generator = new PayloadGenerator.MMS(number);
        generator.ToString().ShouldBe("mms:01601234567");
    }
}
