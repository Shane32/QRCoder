namespace QRCoderTests.PayloadGeneratorTests;

public class BitcoinAddressTests
{
    [Fact]
    public void bitcoin_address_generator_can_generate_address()
    {
        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        double amount = .123;
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = new PayloadGenerator.BitcoinAddress(address, amount, label, message);

        generator
            .ToString()
            .ShouldBe("bitcoin:175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W?label=Some%20Label%20to%20Encode&message=Some%20Message%20to%20Encode&amount=.123");
    }

    [Fact]
    public void bitcoin_address_generator_should_skip_missing_label()
    {
        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        double amount = .123;
        string message = "Some Message to Encode";


        var generator = new PayloadGenerator.BitcoinAddress(address, amount, null, message);

        generator
            .ToString()
            .ShouldNotContain("label");
    }

    [Fact]
    public void bitcoin_address_generator_should_skip_missing_message()
    {
        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        double amount = .123;


        var generator = new PayloadGenerator.BitcoinAddress(address, amount);

        generator
            .ToString()
            .ShouldNotContain("message");
    }

    [Fact]
    public void bitcoin_address_generator_should_round_to_satoshi()
    {
        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        double amount = .123456789;


        var generator = new PayloadGenerator.BitcoinAddress(address, amount);

        generator
            .ToString()
            .ShouldContain("amount=.12345679");
    }

    [Fact]
    public void bitcoin_address_generator_disregards_current_culture()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        double amount = .123;


        var generator = new PayloadGenerator.BitcoinAddress(address, amount);

        generator
            .ToString()
            .ShouldBe("bitcoin:175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W?amount=.123");

        Thread.CurrentThread.CurrentCulture = currentCulture;
    }

    [Fact]
    public void bitcoin_address_generator_should_preserve_eight_decimal_places_for_large_amount()
    {
        var generator = new PayloadGenerator.BitcoinAddress("175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W", 20999999.99999999);

        generator.ToString().ShouldBe("bitcoin:175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W?amount=20999999.99999999");
    }
}
