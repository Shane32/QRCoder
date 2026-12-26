using static QRCoder.PayloadGenerator.BitcoinLikeCryptoCurrencyAddress.BitcoinLikeCryptoCurrencyType;

namespace QRCoderTests.PayloadGeneratorTests;

public class BitcoinCashAddressTests
{
    private const string CASH_ADDRESS = "qpm2qsznhks23z7629mms6s4cwef74vcwvy22gdx6a";
    private const string UPPERCASE_CASH_ADDRESS = "QPM2QSZNHKS23Z7629MMS6S4CWEF74VCWVY22GDX6A";
    private const string MIXED_CASE_CASH_ADDRESS = "qPm2qsznhks23z7629mms6s4cwef74vcwvy22gdx6a";
    private const string LONG_CASH_ADDRESS = "qvch8mmxy0rtfrlarg7ucrxxfzds5pamg73h7370aa87d80gyhqxq5nlegake";
    private const string UPPERCASE_LONG_CASH_ADDRESS = "QVCH8MMXY0RTFRLARG7UCRXXFZDS5PAMG73H7370AA87D80GYHQXQ5NLEGAKE";
    private const string LEGACY_PUBLIC_KEY_HASH_ADDRESS = "1BpEi6DfDAUFd7GtittLSdBeYJvcoaVggu";
    private const string LEGACY_SCRIPT_HASH_ADDRESS = "3CWFddi6m4ndiGyKqzYvsFYagqDLPVMTzC";
    private const string LEGACY_SCRIPT_HASH_32_ADDRESS = "BkrSgcn3pcKYg1uMGuGDEz5wAYNfVoBMY8GDZcAJRhp8X61mKD";

    [Theory]
    [InlineData(CASH_ADDRESS, CASH_ADDRESS)]
    [InlineData(UPPERCASE_CASH_ADDRESS, CASH_ADDRESS)]
    [InlineData("bitcoincash:" + CASH_ADDRESS, CASH_ADDRESS)]
    [InlineData("BITCOINCASH:" + UPPERCASE_CASH_ADDRESS, CASH_ADDRESS)]
    [InlineData(UPPERCASE_LONG_CASH_ADDRESS, LONG_CASH_ADDRESS)]
    [InlineData("BITCOINCASH:" + UPPERCASE_LONG_CASH_ADDRESS, LONG_CASH_ADDRESS)]
    public void bitcoincash_address_generator_emits_one_lowercase_cashaddr_prefix(string address, string lowercaseCashAddress)
    {
        string expected = $"bitcoincash:{lowercaseCashAddress}?message=Coffee%20%26%20cake";

        new PayloadGenerator.BitcoinCashAddress(address, null, message: "Coffee & cake").ToString().ShouldBe(expected);
        new PayloadGenerator.BitcoinLikeCryptoCurrencyAddress(BitcoinCash, address, null, message: "Coffee & cake").ToString().ShouldBe(expected);
    }

    [Theory]
    [InlineData("bchtest:pr6m7j9njldwwzlg9v7v53unlr4jkmx6eyvwc0uz5t")]
    [InlineData("bchreg:qqqqzqsrqszsvpcgpy9qkrqdpc83qygjzvxawl7f0c")]
    public void bitcoincash_address_generator_preserves_explicit_cashaddr_network(string address)
    {
        string expected = $"{address}?label=Test%20Network";

        foreach (string input in new[] { address, address.ToUpperInvariant() })
        {
            new PayloadGenerator.BitcoinCashAddress(input, null, "Test Network").ToString().ShouldBe(expected);
            new PayloadGenerator.BitcoinLikeCryptoCurrencyAddress(BitcoinCash, input, null, "Test Network").ToString().ShouldBe(expected);
        }
    }

    [Theory]
    [InlineData(MIXED_CASE_CASH_ADDRESS)]
    [InlineData("bitcoincash:" + MIXED_CASE_CASH_ADDRESS)]
    [InlineData("BitcoinCash:" + CASH_ADDRESS)]
    [InlineData("bitcoincash:" + UPPERCASE_CASH_ADDRESS)]
    [InlineData("BITCOINCASH:" + CASH_ADDRESS)]
    public void bitcoincash_address_generator_rejects_mixed_case_cashaddr(string address)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.BitcoinCashAddress(address, null)).ParamName.ShouldBe("address");
        Should.Throw<ArgumentException>(() => new PayloadGenerator.BitcoinLikeCryptoCurrencyAddress(BitcoinCash, address, null)).ParamName.ShouldBe("address");
    }

    [Theory]
    [InlineData("", LEGACY_PUBLIC_KEY_HASH_ADDRESS)]
    [InlineData("bitcoincash:", LEGACY_PUBLIC_KEY_HASH_ADDRESS)]
    [InlineData("BITCOINCASH:", LEGACY_PUBLIC_KEY_HASH_ADDRESS)]
    [InlineData("", LEGACY_SCRIPT_HASH_ADDRESS)]
    [InlineData("bitcoincash:", LEGACY_SCRIPT_HASH_ADDRESS)]
    [InlineData("BITCOINCASH:", LEGACY_SCRIPT_HASH_ADDRESS)]
    [InlineData("", LEGACY_SCRIPT_HASH_32_ADDRESS)]
    [InlineData("bitcoincash:", LEGACY_SCRIPT_HASH_32_ADDRESS)]
    [InlineData("BITCOINCASH:", LEGACY_SCRIPT_HASH_32_ADDRESS)]
    public void bitcoincash_address_generator_preserves_legacy_address_case(string prefix, string legacyAddress)
    {
        string address = prefix + legacyAddress;
        string expected = $"bitcoincash:{legacyAddress}";

        new PayloadGenerator.BitcoinCashAddress(address, null).ToString().ShouldBe(expected);
        new PayloadGenerator.BitcoinLikeCryptoCurrencyAddress(BitcoinCash, address, null).ToString().ShouldBe(expected);
    }

    [Fact]
    public void bitcoincash_address_generator_can_generate_address()
    {
        string address = CASH_ADDRESS;
        double amount = .123;
        string label = "Some Label to Encode";
        string message = "Some Message to Encode";

        var generator = new PayloadGenerator.BitcoinCashAddress(address, amount, label, message);

        generator
            .ToString()
            .ShouldBe($"bitcoincash:{CASH_ADDRESS}?label=Some%20Label%20to%20Encode&message=Some%20Message%20to%20Encode&amount=.123");
    }

    [Fact]
    public void bitcoincash_address_generator_should_skip_missing_label()
    {
        string address = CASH_ADDRESS;
        double amount = .123;
        string message = "Some Message to Encode";


        var generator = new PayloadGenerator.BitcoinCashAddress(address, amount, null, message);

        generator
            .ToString()
            .ShouldNotContain("label");
    }

    [Fact]
    public void bitcoincash_address_generator_should_skip_missing_message()
    {
        string address = CASH_ADDRESS;
        double amount = .123;


        var generator = new PayloadGenerator.BitcoinCashAddress(address, amount);

        generator
            .ToString()
            .ShouldNotContain("message");
    }

    [Fact]
    public void bitcoincash_address_generator_should_round_to_satoshi()
    {
        string address = CASH_ADDRESS;
        double amount = .123456789;


        var generator = new PayloadGenerator.BitcoinCashAddress(address, amount);

        generator
            .ToString()
            .ShouldContain("amount=.12345679");
    }

    [Fact]
    public void bitcoincash_address_generator_disregards_current_culture()
    {
#if NETCOREAPP1_1
        var currentCulture = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("de-DE");
#else
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
#endif

        string address = CASH_ADDRESS;
        double amount = .123;


        var generator = new PayloadGenerator.BitcoinCashAddress(address, amount);

        generator
            .ToString()
            .ShouldBe($"bitcoincash:{CASH_ADDRESS}?amount=.123");

#if NETCOREAPP1_1
        CultureInfo.DefaultThreadCurrentCulture = currentCulture;
#else
        Thread.CurrentThread.CurrentCulture = currentCulture;
#endif
    }
}
