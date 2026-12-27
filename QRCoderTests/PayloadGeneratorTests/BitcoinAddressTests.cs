namespace QRCoderTests.PayloadGeneratorTests;

public class BitcoinAddressTests
{
    [Theory]
    [InlineData("tb1qghfhmd4zh7ncpmxl3qzhmq566jk8ckq4gafnmq")]
    [InlineData("TB1QGHFHMD4ZH7NCPMXL3QZHMQ566JK8CKQ4GAFNMQ")]
    public void bitcoin_address_generator_emits_testnet_segwit_in_tb_parameter(string address)
    {
        var generator = new PayloadGenerator.BitcoinAddress(address, .123, label: "Test payment");

        generator.ToString().ShouldBe($"bitcoin:?tb={address}&label=Test%20payment&amount=.123");
    }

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

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(-1)]
    [InlineData(0.000000001)]
    public void bitcoin_address_generator_should_reject_invalid_amounts(double amount)
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.BitcoinAddress(address, amount))
            .ParamName.ShouldBe("amount");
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
}
