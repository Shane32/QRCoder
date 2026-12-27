namespace QRCoderTests.PayloadGeneratorTests;

public class SMSTests
{
    [Fact]
    public void standard_sms_removes_spaces_from_recipients()
    {
        string payload = new PayloadGenerator.SMS("+1 212 555 0123, +1 (212) 555 0100", "A short message").ToString();

        payload.ShouldBe("sms:+12125550123,+1(212)5550100?body=A%20short%20message");
        Uri.IsWellFormedUriString(payload, UriKind.Absolute).ShouldBeTrue();
    }

    [Fact]
    public void sms_should_build_type_SMS()
    {
        string number = "01601234567";
        string message = "A small SMS";
        PayloadGenerator.SMS.SMSEncoding encoding = PayloadGenerator.SMS.SMSEncoding.SMS;

        var generator = new PayloadGenerator.SMS(number, message, encoding);

        generator.ToString().ShouldBe("sms:01601234567?body=A%20small%20SMS");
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
        string number = "01601234567";

        var generator = new PayloadGenerator.SMS(number);

        generator.ToString().ShouldBe("sms:01601234567");
    }
}
