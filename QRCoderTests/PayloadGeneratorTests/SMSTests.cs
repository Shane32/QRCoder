namespace QRCoderTests.PayloadGeneratorTests;

public class SMSTests
{
    [Fact]
    public void sms_accepts_a_local_recipient_with_context()
    {
        var generator = new PayloadGenerator.SMS("+12125550123,7042;phone-context=+1-914-555", "Hello");

        generator.ToString().ShouldBe("sms:+12125550123,7042;phone-context=+1-914-555?body=Hello");
    }

    [Theory]
    [InlineData("7042")]
    [InlineData("7042;phone-context=")]
    [InlineData("+12125550123,7042")]
    public void sms_requires_context_for_each_local_recipient(string number)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.SMS(number)).ParamName.ShouldBe("number");
    }

    [Fact]
    public void sms_should_build_type_SMS()
    {
        string number = "+491601234567";
        string message = "A small SMS";
        PayloadGenerator.SMS.SMSEncoding encoding = PayloadGenerator.SMS.SMSEncoding.SMS;

        var generator = new PayloadGenerator.SMS(number, message, encoding);

        generator.ToString().ShouldBe("sms:+491601234567?body=A%20small%20SMS");
    }


    [Fact]
    public void sms_should_build_type_SMS_iOS()
    {
        string number = "01601234567";
        string message = "A small SMS";
        PayloadGenerator.SMS.SMSEncoding encoding = PayloadGenerator.SMS.SMSEncoding.SMS_iOS;

        var generator = new PayloadGenerator.SMS(number, message, encoding);

        generator.ToString().ShouldBe("sms:01601234567;body=A%20small%20SMS");
    }

    [Fact]
    public void sms_ios_without_a_message_uses_the_recipient_only_link()
    {
        var generator = new PayloadGenerator.SMS("+12125550123", PayloadGenerator.SMS.SMSEncoding.SMS_iOS);

        generator.ToString().ShouldBe("sms:+12125550123");
    }


    [Fact]
    public void sms_should_build_type_SMSTO()
    {
        string number = "01601234567";
        string message = "A small SMS";
        PayloadGenerator.SMS.SMSEncoding encoding = PayloadGenerator.SMS.SMSEncoding.SMSTO;

        var generator = new PayloadGenerator.SMS(number, message, encoding);

        generator.ToString().ShouldBe("SMSTO:01601234567:A small SMS");
    }


    [Fact]
    public void sms_should_not_add_unused_params()
    {
        string number = "+491601234567";

        var generator = new PayloadGenerator.SMS(number);

        generator.ToString().ShouldBe("sms:+491601234567");
    }
}
