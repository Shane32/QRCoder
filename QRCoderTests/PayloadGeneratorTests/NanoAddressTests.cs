using System.Globalization;
using System.Numerics;

namespace QRCoderTests.PayloadGeneratorTests;

public class NanoAddressTests
{
    [Fact]
    public void nano_address_generator_can_generate_address()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        decimal amount = 1m;
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = PayloadGenerator.NanoAddress.FromXno(address, amount, label, message);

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
    public void nano_address_generator_converts_fraction_to_exact_raw_amount()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        decimal amount = 1.2345678901234567890123456789m;

        var generator = PayloadGenerator.NanoAddress.FromXno(address, amount);

        generator
            .ToString()
            .ShouldBe($"nano:{address}?amount=1234567890123456789012345678900");
    }

    [Fact]
    public void nano_address_generator_formats_amount_independent_of_current_culture()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            PayloadGenerator.NanoAddress.FromXno(address, amountXno: 1.5m)
                .ToString()
                .ShouldBe($"nano:{address}?amount=1500000000000000000000000000000");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void nano_address_generator_converts_smallest_positive_decimal_to_raw_amount()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var generator = PayloadGenerator.NanoAddress.FromXno(address, 1e-28m);

        generator.ToString().ShouldBe($"nano:{address}?amount=100");
    }

    [Fact]
    public void nano_address_generator_converts_largest_supported_xno_amount()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var generator = PayloadGenerator.NanoAddress.FromXno(address, 340282366.92093846346337460743m);

        generator.ToString().ShouldBe($"nano:{address}?amount=340282366920938463463374607430000000000");
    }

    [Fact]
    public void nano_address_generator_includes_zero_amount()
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var generator = PayloadGenerator.NanoAddress.FromXno(address, 0m);

        generator.ToString().ShouldBe($"nano:{address}?amount=0");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("1234567890123456789012345678901")]
    [InlineData("340282366920938463463374607431768211455")]
    public void nano_address_generator_keeps_exact_raw_amount(string amount)
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        var amountRaw = BigInteger.Parse(amount, CultureInfo.InvariantCulture);

        var generator = new PayloadGenerator.NanoAddress(address, amountRaw);

        generator.ToString().ShouldBe($"nano:{address}?amount={amount}");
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

    public static TheoryData<decimal> OutOfRangeXnoAmounts => new()
    {
        decimal.MinValue,
        -1e-28m,
        340282366.92093846346337460744m,
        decimal.MaxValue,
    };

    [Theory]
    [MemberData(nameof(OutOfRangeXnoAmounts))]
    public void nano_address_generator_should_throw_on_out_of_range_xno_amount(decimal amountXno)
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";

        var exception = Should.Throw<ArgumentOutOfRangeException>(() => PayloadGenerator.NanoAddress.FromXno(address, amountXno));

        exception.ParamName.ShouldBe("amountXno");
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("340282366920938463463374607431768211456")]
    public void nano_address_generator_should_throw_on_out_of_range_raw_amount(string amount)
    {
        string address = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
        var amountRaw = BigInteger.Parse(amount, CultureInfo.InvariantCulture);

        var exception = Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.NanoAddress(address, amountRaw));

        exception.ParamName.ShouldBe("amountRaw");
    }

    [Fact]
    public void nano_address_generator_should_throw_no_address_exception()
    {
        var exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(""));

        exception.ParamName.ShouldBe("address");
    }
}
