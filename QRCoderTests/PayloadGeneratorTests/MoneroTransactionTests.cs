namespace QRCoderTests.PayloadGeneratorTests;

public class MoneroTransactionTests
{
    [Fact]
    public void monero_generator_can_generate_payload_simple()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        var generator = new PayloadGenerator.MoneroTransaction(address);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em");
    }

    [Fact]
    public void monero_generator_can_generate_payload_first_param()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        float amount = 1.3f;
        var generator = new PayloadGenerator.MoneroTransaction(address, amount);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?tx_amount=1.3");
    }

    [Theory]
    [InlineData(0.000001f, "0.000001")]
    [InlineData(0.000000000001f, "0.000000000001")]
    public void monero_generator_emits_small_amounts_without_an_exponent(float amount, string expected)
    {
        const string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";

        new PayloadGenerator.MoneroTransaction(address, amount).ToString().ShouldBe($"monero:{address}?tx_amount={expected}");
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(0.0000000000001f)]
    public void monero_generator_rejects_invalid_floating_amounts(float amount)
    {
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            new PayloadGenerator.MoneroTransaction("46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em", amount));
    }

    [Fact]
    public void monero_generator_preserves_exact_xmr_amount()
    {
        const string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";

        PayloadGenerator.MoneroTransaction.FromXmr(address, 18446744.073709551615m).ToString()
            .ShouldBe($"monero:{address}?tx_amount=18446744.073709551615");
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            PayloadGenerator.MoneroTransaction.FromXmr(address, 18446744.073709551616m));
    }


    [Fact]
    public void monero_generator_can_generate_payload_named_param()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        string recipient = "Raffael Herrmann";
        var generator = new PayloadGenerator.MoneroTransaction(address, recipientName: recipient);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?recipient_name=Raffael%20Herrmann");
    }


    [Fact]
    public void monero_generator_can_generate_payload_full_param()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        float amount = 1.3f;
        string paymentId = "1234567890123456789012345678901234567890123456789012345678901234";
        string recipient = "Raffael Herrmann";
        string description = "Monero transaction via QrCoder.NET.";
        var generator = new PayloadGenerator.MoneroTransaction(address, amount, paymentId, recipient, description);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?tx_payment_id=1234567890123456789012345678901234567890123456789012345678901234&recipient_name=Raffael%20Herrmann&tx_amount=1.3&tx_description=Monero%20transaction%20via%20QrCoder.NET.");
    }


    [Fact]
    public void monero_generator_should_throw_wrong_amount_exception()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        float amount = -1f;

        PayloadGenerator.MoneroTransaction.MoneroTransactionException exception = Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() => new PayloadGenerator.MoneroTransaction(address, amount));

        exception.Message.ShouldBe("Value of 'txAmount' must be greater than 0.");
    }


    [Fact]
    public void monero_generator_should_throw_no_address_exception()
    {
        string address = "";

        PayloadGenerator.MoneroTransaction.MoneroTransactionException exception = Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() => new PayloadGenerator.MoneroTransaction(address));

        exception.Message.ShouldBe("The address is mandatory and has to be set.");
    }
}
