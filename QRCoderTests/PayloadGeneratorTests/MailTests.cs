namespace QRCoderTests.PayloadGeneratorTests;

public class MailTests
{
    [Fact]
    public void mail_should_build_type_mailto()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        string message = "Just see if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MAILTO;

        var generator = new PayloadGenerator.Mail(receiver, subject, message, encoding);

        generator.ToString().ShouldBe("mailto:john@doe.com?subject=A%20test%20mail&body=Just%20see%20if%20it%20works%21");
    }


    [Fact]
    public void mail_should_build_type_mailto_receiver_only()
    {
        string receiver = "john@doe.com";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MAILTO;

        var generator = new PayloadGenerator.Mail(mailReceiver: receiver, encoding: encoding);

        generator.ToString().ShouldBe("mailto:john@doe.com");
    }


    [Fact]
    public void mail_should_build_type_mailto_subject_only()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MAILTO;

        var generator = new PayloadGenerator.Mail(receiver, subject, encoding: encoding);

        generator.ToString().ShouldBe("mailto:john@doe.com?subject=A%20test%20mail");
    }

    [Fact]
    public void mail_should_build_type_mailto_message_only()
    {
        string receiver = "john@doe.com";
        string message = "Just see if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MAILTO;

        var generator = new PayloadGenerator.Mail(receiver, message: message, encoding: encoding);

        generator.ToString().ShouldBe("mailto:john@doe.com?body=Just%20see%20if%20it%20works%21");
    }

    [Fact]
    public void mail_should_build_type_mailto_no_receiver()
    {
        string subject = "A test mail";
        string message = "Just see if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MAILTO;

        var generator = new PayloadGenerator.Mail(subject: subject, message: message, encoding: encoding);

        generator.ToString().ShouldBe("mailto:?subject=A%20test%20mail&body=Just%20see%20if%20it%20works%21");
    }

    [Theory]
    [InlineData("news&updates@example.com, team%notes@example.org", "news%26updates@example.com,team%25notes@example.org")]
    [InlineData("\"Lena, team@west\"@example.com, sam@example.org", "%22Lena%2C%20team%40west%22@example.com,sam@example.org")]
    [InlineData("\"Season\\\"s, notices\"@example.com", "%22Season%5C%22s%2C%20notices%22@example.com")]
    [InlineData("inbox@[IPv6:2001:db8::1]", "inbox@%5BIPv6%3A2001%3Adb8%3A%3A1%5D")]
    [InlineData("support+receipts@example.com", "support%2Breceipts@example.com")]
    public void mail_should_escape_mailto_recipient_parts(string receiver, string encodedReceiver)
    {
        var generator = new PayloadGenerator.Mail(receiver, subject: "A test mail");

        generator.ToString().ShouldBe($"mailto:{encodedReceiver}?subject=A%20test%20mail");
    }

    [Fact]
    public void mail_should_normalize_mailto_body_line_breaks()
    {
        var generator = new PayloadGenerator.Mail("john@doe.com", message: "First\nSecond\rThird\r\nFourth\r\n");

        generator.ToString().ShouldBe("mailto:john@doe.com?body=First%0D%0ASecond%0D%0AThird%0D%0AFourth%0D%0A");
    }

    [Fact]
    public void mail_should_build_type_MATMSG()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        string message = "Just see if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MATMSG;

        var generator = new PayloadGenerator.Mail(receiver, subject, message, encoding);

        generator.ToString().ShouldBe("MATMSG:TO:john@doe.com;SUB:A test mail;BODY:Just see if it works!;;");
    }


    [Fact]
    public void mail_should_build_type_SMTP()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        string message = "Just see if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.SMTP;

        var generator = new PayloadGenerator.Mail(receiver, subject, message, encoding);

        generator.ToString().ShouldBe("SMTP:john@doe.com:A test mail:Just see if it works!");
    }


    [Fact]
    public void mail_should_escape_input_MATMSG()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        string message = "Just see if \\:;, it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.MATMSG;

        var generator = new PayloadGenerator.Mail(receiver, subject, message, encoding);

        generator.ToString().ShouldBe("MATMSG:TO:john@doe.com;SUB:A test mail;BODY:Just see if \\\\\\:\\;\\, it works!;;");
    }

    [Fact]
    public void smtp_preserves_colons_in_the_message_body()
    {
        string receiver = "john@doe.com";
        string subject = "A test mail";
        string message = "Just see: if it works!";
        PayloadGenerator.Mail.MailEncoding encoding = PayloadGenerator.Mail.MailEncoding.SMTP;

        var generator = new PayloadGenerator.Mail(receiver, subject, message, encoding);

        string payload = generator.ToString();
        payload.ShouldBe("SMTP:john@doe.com:A test mail:Just see: if it works!");

        var result = new ZXing.Result(payload, null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.EmailAddressParsedResult parsed = ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.EmailAddressParsedResult>();
        parsed.Subject.ShouldBe(subject);
        parsed.Body.ShouldBe(message);
    }

    [Theory]
    [InlineData("john@doe.com", "A:B", "subject")]
    [InlineData("john@[IPv6:2001:db8::1]", "Subject", "mailReceiver")]
    public void smtp_rejects_colons_in_fields_before_the_body(string receiver, string subject, string parameter)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.Mail(receiver, subject, encoding: PayloadGenerator.Mail.MailEncoding.SMTP))
            .ParamName.ShouldBe(parameter);
    }
}
