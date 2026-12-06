namespace QRCoderTests.PayloadGeneratorTests;

public class NanoAddressTests
{
    [Fact]
    public void nano_address_generator_can_generate_address()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        string amount = "1000000000000000000000000000000";
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = new PayloadGenerator.NanoAddress(address, amount, label, message);

        generator
            .ToString()
            .ShouldBe("nano:nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp?amount=1000000000000000000000000000000&label=Some%20Label%20to%20Encode&message=Some%20Message%20to%20Encode");
    }

    [Fact]
    public void nano_address_generator_can_generate_address_only()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var generator = new PayloadGenerator.NanoAddress(address);

        generator
            .ToString()
            .ShouldBe("nano:nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp");
    }

    [Fact]
    public void nano_address_generator_keeps_exact_raw_amount()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        string amount = "1234567890123456789012345678901";

        var generator = new PayloadGenerator.NanoAddress(address, amount);

        generator
            .ToString()
            .ShouldBe("nano:nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp?amount=1234567890123456789012345678901");
    }

    [Fact]
    public void nano_address_generator_should_skip_missing_amount_and_label()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        string message = "Some Message to Encode";

        var generator = new PayloadGenerator.NanoAddress(address, message: message);

        generator
            .ToString()
            .ShouldBe("nano:nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp?message=Some%20Message%20to%20Encode");
    }

    [Theory]
    [InlineData("1.5")]
    [InlineData("-1")]
    [InlineData("1e30")]
    [InlineData(" 1")]
    public void nano_address_generator_should_throw_on_non_integer_amount(string amount)
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(address, amount));

        exception.ParamName.ShouldBe("amount");
    }

    [Fact]
    public void nano_address_generator_should_throw_no_address_exception()
    {
        var exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(""));

        exception.ParamName.ShouldBe("address");
    }
}
