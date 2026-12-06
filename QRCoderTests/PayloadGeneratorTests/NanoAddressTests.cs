using System.Globalization;
using System.Numerics;

namespace QRCoderTests.PayloadGeneratorTests;

public class NanoAddressTests
{
    private const string SAMPLE_ADDRESS = "nano_3wm37qz19zhei7nzscjcopbrbnnachs4p1gnwo5oroi3qonw6inwgoeuufdp";
    private const string ZERO_ADDRESS = "nano_1111111111111111111111111111111111111111111111111111hifc8npp";

    [Fact]
    public void nano_address_generator_can_generate_address()
    {
        decimal amount = 1m;
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, amount, label, message);

        generator
            .ToString()
            .ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=1000000000000000000000000000000&label=Some%20Label%20to%20Encode&message=Some%20Message%20to%20Encode");
    }

    [Theory]
    [InlineData(SAMPLE_ADDRESS)]
    [InlineData(ZERO_ADDRESS)]
    [InlineData("nano_3zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzc3yoon41")]
    public void nano_address_generator_can_generate_address_only(string address)
    {
        var generator = new PayloadGenerator.NanoAddress(address);

        generator
            .ToString()
            .ShouldBe($"nano:{address}");
    }

    [Fact]
    public void nano_address_generator_canonicalizes_legacy_prefix()
    {
        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS.Replace("nano_", "xrb_"));

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}");
    }

    [Theory]
    [InlineData("nano_", "NANO_")]
    [InlineData("nano_", "XRB_")]
    [InlineData("3wm", "3Wm")]
    [InlineData("ufdp", "ufdP")]
    public void nano_address_generator_should_throw_on_uppercase_address(string original, string replacement)
    {
        string address = SAMPLE_ADDRESS.Replace(original, replacement);

        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(address));

        exception.ParamName.ShouldBe("address");
    }

    public static TheoryData<string> MalformedAddresses => new()
    {
        SAMPLE_ADDRESS.Replace("nano_", "ban_"),
        SAMPLE_ADDRESS.Replace("nano_", "nano-"),
        SAMPLE_ADDRESS.Substring(0, SAMPLE_ADDRESS.Length - 1),
        SAMPLE_ADDRESS + "\n",
        ZERO_ADDRESS.Replace("nano_1", "nano_4"),
        SAMPLE_ADDRESS.Replace("nano_3w", "nano_3l"),
        SAMPLE_ADDRESS.Replace("ufdp", "ufd0"),
    };

    [Theory]
    [MemberData(nameof(MalformedAddresses))]
    public void nano_address_generator_should_throw_on_malformed_address(string address)
    {
        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(address));

        exception.ParamName.ShouldBe("address");
    }

    public static TheoryData<string> AddressesWithInvalidChecksums => new()
    {
        SAMPLE_ADDRESS.Replace("nano_3", "nano_1"),
        SAMPLE_ADDRESS.Replace("ufdp", "ufd1"),
    };

    [Theory]
    [MemberData(nameof(AddressesWithInvalidChecksums))]
    public void nano_address_generator_should_throw_when_address_checksum_does_not_match(string address)
    {
        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(address));

        exception.ParamName.ShouldBe("address");
    }

    [Fact]
    public void nano_address_generator_converts_fraction_to_exact_raw_amount()
    {
        decimal amount = 1.2345678901234567890123456789m;

        var generator = PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, amount);

        generator
            .ToString()
            .ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=1234567890123456789012345678900");
    }

    [Fact]
    public void nano_address_generator_formats_amount_independent_of_current_culture()
    {
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, amountXno: 1.5m)
                .ToString()
                .ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=1500000000000000000000000000000");
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void nano_address_generator_converts_smallest_positive_decimal_to_raw_amount()
    {
        var generator = PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, 1e-28m);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=100");
    }

    [Fact]
    public void nano_address_generator_converts_largest_supported_xno_amount()
    {
        var generator = PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, 340282366.92093846346337460743m);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=340282366920938463463374607430000000000");
    }

    [Fact]
    public void nano_address_generator_includes_zero_amount()
    {
        var generator = PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, 0m);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount=0");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("1234567890123456789012345678901")]
    [InlineData("340282366920938463463374607431768211455")]
    public void nano_address_generator_keeps_exact_raw_amount(string amount)
    {
        var amountRaw = BigInteger.Parse(amount, CultureInfo.InvariantCulture);

        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, amountRaw);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount={amount}");
    }

#if NET7_0_OR_GREATER
    [Fact]
    public void nano_address_generator_omits_null_uint128_amount()
    {
        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, (UInt128?)null);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("340282366920938463463374607431768211455")]
    public void nano_address_generator_keeps_exact_uint128_amount(string amount)
    {
        var amountRaw = UInt128.Parse(amount, CultureInfo.InvariantCulture);
        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, amountRaw);

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?amount={amount}");
    }
#endif

    [Fact]
    public void nano_address_generator_should_skip_missing_amount_and_label()
    {
        string message = "Some Message to Encode";

        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, message: message);

        generator
            .ToString()
            .ShouldBe($"nano:{SAMPLE_ADDRESS}?message=Some%20Message%20to%20Encode");
    }

    [Fact]
    public void nano_address_generator_can_generate_long_escaped_label()
    {
        string label = new(' ', 100);
        string escapedLabel = string.Concat(Enumerable.Repeat("%20", label.Length));

        var generator = new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, label: label, message: "note");

        generator.ToString().ShouldBe($"nano:{SAMPLE_ADDRESS}?label={escapedLabel}&message=note");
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
        ArgumentOutOfRangeException exception = Should.Throw<ArgumentOutOfRangeException>(() => PayloadGenerator.NanoAddress.FromXno(SAMPLE_ADDRESS, amountXno));

        exception.ParamName.ShouldBe("amountXno");
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("340282366920938463463374607431768211456")]
    public void nano_address_generator_should_throw_on_out_of_range_raw_amount(string amount)
    {
        var amountRaw = BigInteger.Parse(amount, CultureInfo.InvariantCulture);

        ArgumentOutOfRangeException exception = Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.NanoAddress(SAMPLE_ADDRESS, amountRaw));

        exception.ParamName.ShouldBe("amountRaw");
    }

    [Fact]
    public void nano_address_generator_should_throw_no_address_exception()
    {
        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.NanoAddress(""));

        exception.ParamName.ShouldBe("address");
    }
}
