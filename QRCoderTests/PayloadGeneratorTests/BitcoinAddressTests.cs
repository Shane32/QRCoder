namespace QRCoderTests.PayloadGeneratorTests;

public class BitcoinAddressTests
{
    [Theory]
    [InlineData("tb1qghfhmd4zh7ncpmxl3qzhmq566jk8ckq4gafnmq")]
    [InlineData("TB1QGHFHMD4ZH7NCPMXL3QZHMQ566JK8CKQ4GAFNMQ")]
    public void bitcoin_address_generator_emits_testnet_segwit_in_tb_parameter(string address)
    {
        var generator = new PayloadGenerator.BitcoinAddress(address, .123m, label: "Test payment");

        generator.ToString().ShouldBe($"bitcoin:?tb={address}&label=Test%20payment&amount=.123");
    }

    [Fact]
    public void bitcoin_address_generator_can_generate_address()
    {
        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        decimal amount = .123m;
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
        decimal amount = .123m;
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
        decimal amount = .123m;


        var generator = new PayloadGenerator.BitcoinAddress(address, amount);

        generator
            .ToString()
            .ShouldNotContain("message");
    }

    [Theory]
    [InlineData(.123456789, ".12345679")]
    [InlineData(.123456785, ".12345679")]
    [InlineData(.000000005, ".00000001")]
    public void bitcoin_address_generator_should_round_to_satoshi(double amount, string expected)
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

#pragma warning disable CS0618 // Exercise legacy rounding.
        var generator = new PayloadGenerator.BitcoinAddress(address, amount, null, null);
#pragma warning restore CS0618

        generator.ToString().ShouldBe($"bitcoin:{address}?amount={expected}");
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    [InlineData(double.NegativeInfinity)]
    public void bitcoin_legacy_constructor_rejects_amounts_outside_the_decimal_range(double amount)
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

#pragma warning disable CS0618 // Exercise the legacy constructor.
        Should.Throw<OverflowException>(() => new PayloadGenerator.BitcoinAddress(address, amount, null, null));
#pragma warning restore CS0618
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0.000000001)]
    public void bitcoin_address_generator_should_reject_invalid_amounts(double amount)
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

#pragma warning disable CS0618 // It must remain safe to pass legacy double values.
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.BitcoinAddress(address, amount, null, null))
            .ParamName.ShouldBe("amount");
#pragma warning restore CS0618
    }

    [Fact]
    public void bitcoin_address_generator_disregards_current_culture()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

        string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";
        decimal amount = .123m;


        var generator = new PayloadGenerator.BitcoinAddress(address, amount);

        generator
            .ToString()
            .ShouldBe("bitcoin:175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W?amount=.123");

        Thread.CurrentThread.CurrentCulture = currentCulture;
    }

    [Fact]
    public void bitcoin_decimal_amount_preserves_the_last_satoshi()
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

        new PayloadGenerator.BitcoinAddress(address, 20999999.99999999m).ToString()
            .ShouldBe($"bitcoin:{address}?amount=20999999.99999999");
        Should.Throw<ArgumentOutOfRangeException>(() =>
            new PayloadGenerator.BitcoinAddress(address, 0.000000001m)).ParamName.ShouldBe("amount");
        Should.Throw<ArgumentOutOfRangeException>(() =>
            new PayloadGenerator.BitcoinAddress(address, -1m)).ParamName.ShouldBe("amount");
    }

    [Fact]
    public void bitcoin_decimal_constructor_rounds_amount_when_formatted()
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

        new PayloadGenerator.BitcoinAddress(address, .123456785m).ToString()
            .ShouldBe($"bitcoin:{address}?amount=.12345679");
    }

    [Fact]
    public void bitcoin_legacy_constructor_rounds_to_fifteen_significant_digits()
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

#pragma warning disable CS0618 // Exercise the legacy constructor.
        new PayloadGenerator.BitcoinAddress(address, 20999999.99999999, null, null).ToString()
            .ShouldBe($"bitcoin:{address}?amount=21000000");
#pragma warning restore CS0618
    }

    [Fact]
    public void bitcoin_decimal_constructor_is_preferred_for_null_and_integer_amounts()
    {
        const string address = "175tWpb8K1S7NmH4Zx6rewF9WQrcZv245W";

        new PayloadGenerator.BitcoinAddress(address).ToString().ShouldBe($"bitcoin:{address}");
        new PayloadGenerator.BitcoinAddress(address, null, null, null).ToString().ShouldBe($"bitcoin:{address}");
        new PayloadGenerator.BitcoinAddress(address, 1, null, null).ToString().ShouldBe($"bitcoin:{address}?amount=1");
    }
}
