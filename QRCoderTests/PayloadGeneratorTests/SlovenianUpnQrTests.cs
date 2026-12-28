namespace QRCoderTests.PayloadGeneratorTests;

public class SlovenianUpnQrTests
{
    [Theory]
    [InlineData("Payer\nName", "Invoice", "OTHR", "payerName")]
    [InlineData("Payer", "Invoice\r\n12", "OTHR", "description")]
    [InlineData("Payer", "Invoice", "ABCD\rEF", "code")]
    public void slovenian_upnqr_generator_should_reject_embedded_line_breaks(string payerName, string description, string code, string parameter)
    {
        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.SlovenianUpnQr(
            payerName, "Address", "City", "Recipient", "Recipient Address", "Recipient City",
            "SI56011006001234567", description, 10, code: code));

        exception.ParamName.ShouldBe(parameter);
    }

    [Fact]
    public void slovenian_upnqr_generator_should_generate_payload_simple()
    {
        string payerName = "Janez Novak";
        string payerAddress = "Slovenska cesta 1";
        string payerPlace = "1000 Ljubljana";
        string recipientName = "Podjetje d.o.o.";
        string recipientAddress = "Trzaska cesta 10";
        string recipientPlace = "2000 Maribor";
        string recipientIban = "SI56011006001234567";
        string description = "Payment for services";
        decimal amount = 150.50m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        generator
            .ToString()
            .ShouldBe("UPNQR\n\n\n\n\nJanez Novak\nSlovenska cesta 1\n1000 Ljubljana\n00000015050\n\n\nOTHR\nPayment for services\n\nSI56011006001234567\nSI00\nPodjetje d.o.o.\nTrzaska cesta 10\n2000 Maribor\n167\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_generate_payload_with_deadline()
    {
        string payerName = "Marko Kovac";
        string payerAddress = "Celovska cesta 20";
        string payerPlace = "1000 Ljubljana";
        string recipientName = "Test Company";
        string recipientAddress = "Main Street 5";
        string recipientPlace = "3000 Celje";
        string recipientIban = "SI56020170014356205";
        string description = "Invoice payment";
        decimal amount = 99.99m;
        var deadline = new DateTime(2024, 12, 31);

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount, deadline);

        string payload = generator.ToString();

        payload.ShouldContain("31.12.2024\n");
        payload.ShouldContain("00000009999\n");
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("ABCDE")]
    [InlineData("ABC1")]
    [InlineData("ABC\u010C")]
    public void slovenian_upnqr_generator_should_reject_invalid_purpose_codes(string code)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.SlovenianUpnQr(
            "Payer", "Street", "City", "Recipient", "Street", "City",
            "SI56011006001234567", "Payment", 10, code: code)).ParamName.ShouldBe("code");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_generate_payload_with_custom_code()
    {
        string payerName = "Ana Horvat";
        string payerAddress = "Dunajska cesta 100";
        string payerPlace = "1000 Ljubljana";
        string recipientName = "Service Provider";
        string recipientAddress = "Business Park 1";
        string recipientPlace = "4000 Kranj";
        string recipientIban = "SI56031234567890123";
        string description = "Monthly subscription";
        decimal amount = 25.00m;
        string code = "GDSV";

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            recipientSiModel: "SI00", recipientSiReference: "", code: code);

        string payload = generator.ToString();

        payload.ShouldContain("GDSV\n");
        payload.ShouldContain("00000002500\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_generate_payload_with_reference()
    {
        string payerName = "Peter Zupan";
        string payerAddress = "Smartinska cesta 50";
        string payerPlace = "1000 Ljubljana";
        string recipientName = "Utility Company";
        string recipientAddress = "Energy Street 15";
        string recipientPlace = "1000 Ljubljana";
        string recipientIban = "SI56191234567890123";
        string description = "Electricity bill";
        decimal amount = 75.25m;
        string recipientSiModel = "SI12";
        string recipientSiReference = "00012345678901234";

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            recipientSiModel: recipientSiModel, recipientSiReference: recipientSiReference);

        string payload = generator.ToString();

        payload.ShouldContain("SI1200012345678901234\n");
        payload.ShouldContain("00000007525\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_limit_payer_name_length()
    {
        string payerName = "This is a very long name that exceeds the maximum allowed length of 33 characters";
        string payerAddress = "Address 1";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        // Name should be truncated to 33 characters
        payload.ShouldContain("This is a very long name that exc\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_limit_description_length()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "This is a very long description that exceeds the maximum allowed length of 42 characters for the purpose field";
        decimal amount = 50.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        // Description should be truncated to 42 characters
        payload.ShouldContain("This is a very long description that excee\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_format_amount_correctly()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";

        // Test various amounts
        var generator1 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 0.01m);
        generator1.ToString().ShouldContain("00000000001\n");

        var generator2 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 1.00m);
        generator2.ToString().ShouldContain("00000000100\n");

        var generator3 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 1234.56m);
        generator3.ToString().ShouldContain("00000123456\n");

        var generator4 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 999999.99m);
        generator4.ToString().ShouldContain("00099999999\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_calculate_checksum_correctly()
    {
        string payerName = "Test Payer";
        string payerAddress = "Test Address";
        string payerPlace = "Test City";
        string recipientName = "Test Recipient";
        string recipientAddress = "Test Recipient Address";
        string recipientPlace = "Test Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Test Payment";
        decimal amount = 100.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        // Checksum should be at the end as a 3-digit number
        string[] lines = payload.Split('\n');
        string checksumLine = lines[lines.Length - 2]; // Second to last line (last is empty)
        checksumLine.Length.ShouldBe(3);
        int.TryParse(checksumLine, out _).ShouldBeTrue();
    }

    [Fact]
    public void slovenian_upnqr_generator_should_trim_whitespace()
    {
        string payerName = "  Payer Name  ";
        string payerAddress = "  Address  ";
        string payerPlace = "  City  ";
        string recipientName = "  Recipient  ";
        string recipientAddress = "  Recipient Address  ";
        string recipientPlace = "  Recipient City  ";
        string recipientIban = "  SI56011006001234567  ";
        string description = "  Payment  ";
        decimal amount = 50.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        payload.ShouldContain("Payer Name\n");
        payload.ShouldContain("Address\n");
        payload.ShouldContain("City\n");
        payload.ShouldContain("SI56011006001234567\n");
        payload.ShouldContain("Payment\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_uppercase_code_and_iban()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "si56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;
        string code = "othr";

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            code: code);

        string payload = generator.ToString();

        payload.ShouldContain("OTHR\n");
        payload.ShouldContain("SI56011006001234567\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_set_correct_qr_properties()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        generator.Version.ShouldBe(15);
        generator.EccLevel.ShouldBe(QRCodeGenerator.ECCLevel.M);
        generator.EciMode.ShouldBe(QRCodeGenerator.EciMode.Iso8859_2);
    }

    [Fact]
    public void slovenian_upnqr_generator_should_handle_zero_amount()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 0.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        payload.ShouldContain("00000000000\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_encode_compact_iban_and_reference()
    {
        var formatted = new PayloadGenerator.SlovenianUpnQr("Payer", "Street", "City",
            "Recipient", "Street", "City", "SI56 0203 6025 3863 406", "Payment", 10,
            recipientSiModel: "SI 00", recipientSiReference: "123 456-7");
        var compact = new PayloadGenerator.SlovenianUpnQr("Payer", "Street", "City",
            "Recipient", "Street", "City", "SI56020360253863406", "Payment", 10,
            recipientSiModel: "SI00", recipientSiReference: "123456-7");

        formatted.ToString().ShouldBe(compact.ToString());
    }

    [Fact]
    public void slovenian_upnqr_generator_should_limit_iban_length()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567890123456789012345"; // Too long
        string description = "Payment";
        decimal amount = 100.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount);

        string payload = generator.ToString();

        // IBAN should be truncated to 34 characters
        payload.ShouldContain("SI56011006001234567890123456789012\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_limit_reference_length()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;
        string recipientSiModel = "SI12";
        string recipientSiReference = "123456789012345678901234567890"; // Too long

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            recipientSiModel: recipientSiModel, recipientSiReference: recipientSiReference);

        string payload = generator.ToString();

        // Reference should be truncated to 22 characters
        payload.ShouldContain("SI121234567890123456789012\n");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_handle_empty_deadline()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            deadline: null);

        string payload = generator.ToString();

        // Should have empty line for deadline
        string[] lines = payload.Split('\n');
        lines[13].ShouldBe(""); // Deadline line should be empty
        lines[15].ShouldBe("SI99");
    }

    [Fact]
    public void slovenian_upnqr_generator_should_uppercase_si_model()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";
        decimal amount = 100.00m;
        string recipientSiModel = "si12";

        var generator = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, amount,
            recipientSiModel: recipientSiModel);

        string payload = generator.ToString();

        payload.ShouldContain("SI12\n");
    }

#pragma warning disable CS0618 // Exercise the legacy double constructors.
    [Theory]
    [InlineData(25000000.00, "02500000000")]
    [InlineData(999999999.99, "99999999999")]
    public void slovenian_upnqr_generator_should_preserve_large_amounts(double amount, string encodedAmount)
    {
        var generator = new PayloadGenerator.SlovenianUpnQr("Payer", "Street", "City",
            "Recipient", "Street", "City", "SI56011006001234567", "Payment", amount, "SI00", "", "OTHR");

        generator.ToString().Split('\n')[8].ShouldBe(encodedAmount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1000000000.00)]
    public void slovenian_upnqr_generator_should_reject_amounts_that_do_not_fit(double amount)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.SlovenianUpnQr("Payer", "Street", "City",
            "Recipient", "Street", "City", "SI56011006001234567", "Payment", amount, "SI00", "", "OTHR")).ParamName.ShouldBe("amount");
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MaxValue)]
    public void slovenian_upnqr_legacy_constructor_rejects_amounts_outside_the_decimal_range(double amount)
    {
        Should.Throw<OverflowException>(() => new PayloadGenerator.SlovenianUpnQr("Payer", "Street", "City",
            "Recipient", "Street", "City", "SI56011006001234567", "Payment", amount, "SI00", "", "OTHR"));
    }
#pragma warning restore CS0618

    [Fact]
    public void slovenian_upnqr_generator_should_round_amount_correctly()
    {
        string payerName = "Payer";
        string payerAddress = "Address";
        string payerPlace = "City";
        string recipientName = "Recipient";
        string recipientAddress = "Recipient Address";
        string recipientPlace = "Recipient City";
        string recipientIban = "SI56011006001234567";
        string description = "Payment";

        // Test rounding
        var generator1 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 10.555m);
        generator1.ToString().ShouldContain("00000001056\n"); // Rounds to 10.56

        var generator2 = new PayloadGenerator.SlovenianUpnQr(
            payerName, payerAddress, payerPlace,
            recipientName, recipientAddress, recipientPlace,
            recipientIban, description, 10.545m);
        generator2.ToString().ShouldContain("00000001054\n"); // Rounds to 10.54
    }

    [Fact]
    public void slovenian_upnqr_accepts_the_full_eleven_digit_amount()
    {
        var payment = new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", 999999999.99m);
        payment.ToString().Split('\n')[8].ShouldBe("99999999999");

        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", 1000000000m))
            .ParamName.ShouldBe("amount");
    }

    [Fact]
    public void slovenian_upnqr_legacy_constructors_preserve_fifteen_significant_digits()
    {
        const double amount = 10.54500000000001;

#pragma warning disable CS0618 // Exercise the legacy double constructors.
        var withoutDeadline = new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", amount, "SI00", "", "OTHR");
        var withDeadline = new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", amount, new DateTime(2024, 12, 31), "SI99", "", "OTHR");
#pragma warning restore CS0618

        withoutDeadline.ToString().Split('\n')[8].ShouldBe("00000001054");
        withDeadline.ToString().Split('\n')[8].ShouldBe("00000001054");
    }

    [Fact]
    public void slovenian_upnqr_prefers_decimal_constructors_for_integer_amounts()
    {
        var withoutDeadline = new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", 10, "SI00", "", "OTHR");
        var withDeadline = new PayloadGenerator.SlovenianUpnQr("Payer", "Address", "City",
            "Recipient", "Address", "City", "SI56011006001234567", "Payment", 10, new DateTime(2024, 12, 31), "SI99", "", "OTHR");

        withoutDeadline.ToString().Split('\n')[8].ShouldBe("00000001000");
        withDeadline.ToString().Split('\n')[8].ShouldBe("00000001000");
    }
}
