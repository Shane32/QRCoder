namespace QRCoderTests.PayloadGeneratorTests;

public class MMSTests
{
    [Fact]
    public void mms_should_build_type_MMS()
    {
        string number = "01601234567";
        string message = "A tiny MMS";
        PayloadGenerator.MMS.MMSEncoding encoding = PayloadGenerator.MMS.MMSEncoding.MMS;

        var generator = new PayloadGenerator.MMS(number, message, encoding);

        generator.ToString().ShouldBe("mms:01601234567?body=A%20tiny%20MMS");
    }


    [Fact]
    public void mms_should_build_type_MMSTO()
    {
        string number = "01601234567";
        string message = "A tiny MMS: café & tea";
        PayloadGenerator.MMS.MMSEncoding encoding = PayloadGenerator.MMS.MMSEncoding.MMSTO;

        var generator = new PayloadGenerator.MMS(number, message, encoding);

        string payload = generator.ToString();
        payload.ShouldBe("mmsto:01601234567:A tiny MMS: café & tea");

        var result = new ZXing.Result(payload, null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.SMSParsedResult parsed = ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.SMSParsedResult>();
        parsed.Numbers.ShouldBe(new[] { number });
        parsed.Body.ShouldBe(message);
    }

    [Fact]
    public void mmsto_without_body_contains_only_the_number()
    {
        var generator = new PayloadGenerator.MMS("+12125550123", PayloadGenerator.MMS.MMSEncoding.MMSTO);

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
