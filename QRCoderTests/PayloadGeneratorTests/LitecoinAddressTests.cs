namespace QRCoderTests.PayloadGeneratorTests;

public class LitecoinAddressTests
{
    [Fact]
    public void litecoin_address_generator_can_generate_address()
    {
        string address = "LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54";
        decimal amount = .123m;
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = PayloadGenerator.LitecoinAddress.FromAmount(address, amount, label, message);

        generator
            .ToString()
            .ShouldBe("litecoin:LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54?label=Some%20Label%20to%20Encode&message=Some%20Message%20to%20Encode&amount=.123");
    }

    [Fact]
    public void litecoin_address_generator_should_skip_missing_label()
    {
        string address = "LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54";
        decimal amount = .123m;
        string message = "Some Message to Encode";


        var generator = PayloadGenerator.LitecoinAddress.FromAmount(address, amount, null, message);

        generator
            .ToString()
            .ShouldNotContain("label");
    }

    [Fact]
    public void litecoin_address_generator_should_skip_missing_message()
    {
        string address = "LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54";
        decimal amount = .123m;


        var generator = PayloadGenerator.LitecoinAddress.FromAmount(address, amount);

        generator
            .ToString()
            .ShouldNotContain("message");
    }

    [Fact]
    public void litecoin_address_generator_should_round_to_satoshi()
    {
        string address = "LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54";
        double amount = .123456789;


#pragma warning disable CS0618 // Exercise legacy rounding.
        var generator = new PayloadGenerator.LitecoinAddress(address, amount);
#pragma warning restore CS0618

        generator
            .ToString()
            .ShouldContain("amount=.12345679");
    }

    [Fact]
    public void litecoin_address_generator_disregards_current_culture()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

        string address = "LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54";
        decimal amount = .123m;


        var generator = PayloadGenerator.LitecoinAddress.FromAmount(address, amount);

        generator
            .ToString()
            .ShouldBe("litecoin:LY1t7iLnwtPCb1DPZP38FA835XzFqXBq54?amount=.123");

        Thread.CurrentThread.CurrentCulture = currentCulture;
    }
}
