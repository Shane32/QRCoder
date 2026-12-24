namespace QRCoderTests.PayloadGeneratorTests;

public class IbanTests
{
    [Fact]
    public void iban_validator_validate_german_iban()
    {
        string iban = "DE15268500010154131577";

        bool result = PayloadGenerator.IsValidIban(iban);

        result.ShouldBe<bool>(true);
    }

    [Fact]
    public void iban_validator_validate_swiss_iban()
    {
        string iban = "CH1900767000U00121977";

        bool result = PayloadGenerator.IsValidIban(iban);

        result.ShouldBe<bool>(true);
    }

    [Theory]
    [InlineData("NO9386011117947")]
    [InlineData("be68 5390-0754 7034")]
    public void iban_validator_validates_short_registered_formats(string iban)
        => PayloadGenerator.IsValidIban(iban).ShouldBeTrue();

    [Theory]
    [InlineData("")]
    [InlineData("DE1")]
    [InlineData("NO698601111794")]
    [InlineData("DE15268500010154131577\n")]
    [InlineData("DE1526850001015413157!")]
    [InlineData("DE00000000000000000066")]
    [InlineData("DE01000000000000000048")]
    [InlineData("DE99000000000000000030")]
    public void iban_validator_rejects_invalid_structure(string iban)
        => PayloadGenerator.IsValidIban(iban).ShouldBeFalse();

    [Fact]
    public void iban_validator_invalidates_iban()
    {
        string iban = "DE29268500010154131577";

        bool result = PayloadGenerator.IsValidIban(iban);

        result.ShouldBe<bool>(false);
    }

    [Fact]
    public void qriban_validator_validates_iban()
    {
        string iban = "CH2430043000000789012";

        bool result = PayloadGenerator.IsValidQRIban(iban);

        result.ShouldBe<bool>(true);
    }

    [Fact]
    public void qriban_validator_invalidates_iban()
    {
        string iban = "CH3908704016075473007";

        bool result = PayloadGenerator.IsValidQRIban(iban);

        result.ShouldBe<bool>(false);
    }
}
