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
        decimal amount = 1.3m;
        var generator = new PayloadGenerator.MoneroTransaction(address, amount);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?tx_amount=1.3");
    }


    [Fact]
    public void monero_generator_can_generate_payload_named_param()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        string recipient = "Raffael Herrmann";
        var generator = new PayloadGenerator.MoneroTransaction(address, options: new() { RecipientName = recipient });

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?recipient_name=Raffael%20Herrmann");
    }


    [Fact]
    public void monero_generator_can_generate_payload_full_param()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        decimal amount = 1.3m;
        string recipient = "Raffael Herrmann";
        string description = "Monero transaction via QrCoder.NET.";
        var generator = new PayloadGenerator.MoneroTransaction(address, amount, new() { RecipientName = recipient, Description = description });

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?recipient_name=Raffael%20Herrmann&tx_amount=1.3&tx_description=Monero%20transaction%20via%20QrCoder.NET.");
    }


    [Fact]
    public void monero_generator_should_throw_wrong_amount_exception()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        decimal amount = -1m;

        PayloadGenerator.MoneroTransaction.MoneroTransactionException exception = Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() => new PayloadGenerator.MoneroTransaction(address, amount));

        exception.Message.ShouldBe("Value of 'txAmount' must be greater than 0.");
    }


    [Fact]
    public void monero_generator_preserves_exact_atomic_units()
    {
        const string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";

        new PayloadGenerator.MoneroTransaction(address, 0.000000000001m).ToString()
            .ShouldBe($"monero:{address}?tx_amount=0.000000000001");
        new PayloadGenerator.MoneroTransaction(address, 18446744.073709551615m).ToString()
            .ShouldBe($"monero:{address}?tx_amount=18446744.073709551615");
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            new PayloadGenerator.MoneroTransaction(address, 0.0000000000001m));
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            new PayloadGenerator.MoneroTransaction(address, 18446744.073709551616m));
    }

    [Fact]
    public void legacy_monero_constructor_rejects_payment_ids_and_preserves_other_details()
    {
        const string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";

#pragma warning disable CS0618 // Exercise the legacy constructor.
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            new PayloadGenerator.MoneroTransaction(address, null, "1234567890123456", null, null))
            .Message.ShouldContain("integrated address");
        new PayloadGenerator.MoneroTransaction(address, 0.000001f, null, "Alice", "Coffee").ToString()
            .ShouldBe($"monero:{address}?recipient_name=Alice&tx_amount=0.000001&tx_description=Coffee");
        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
            new PayloadGenerator.MoneroTransaction(address, float.NaN, null, null, null));
#pragma warning restore CS0618
    }

    [Fact]
    public void legacy_monero_constructor_rounds_to_seven_significant_digits()
    {
        const string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";

#pragma warning disable CS0618 // Exercise the legacy constructor.
        new PayloadGenerator.MoneroTransaction(address, 1_000_000.24f, null, null, null).ToString()
            .ShouldBe($"monero:{address}?tx_amount=1000000");
        new PayloadGenerator.MoneroTransaction(address, 18_446_744f, null, null, null).ToString()
            .ShouldBe($"monero:{address}?tx_amount=18446740");
#pragma warning restore CS0618
        new PayloadGenerator.MoneroTransaction(address, 1_000_000.24m).ToString()
            .ShouldBe($"monero:{address}?tx_amount=1000000.24");
    }

    [Fact]
    public void monero_generator_should_throw_no_address_exception()
    {
        string address = "";

        PayloadGenerator.MoneroTransaction.MoneroTransactionException exception = Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() => new PayloadGenerator.MoneroTransaction(address));

        exception.Message.ShouldBe("The address is mandatory and has to be set.");
    }
}
