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
        string recipient = "Raffael Herrmann";
        string description = "Monero transaction via QrCoder.NET.";
        var generator = new PayloadGenerator.MoneroTransaction(address, amount, recipientName: recipient, txDescription: description);

        generator
            .ToString()
            .ShouldBe("monero:46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em?recipient_name=Raffael%20Herrmann&tx_amount=1.3&tx_description=Monero%20transaction%20via%20QrCoder.NET.");
    }

    [Fact]
    public void monero_generator_should_reject_standalone_payment_id()
    {
        string address = "46BeWrHpwXmHDpDEUmZBWZfoQpdc6HaERCNmx1pEYL2rAcuwufPN9rXHHtyUA4QVy66qeFQkn6sfK8aHYjA3jk3o1Bv16em";
        string paymentId = "1234567890123456";

        Should.Throw<PayloadGenerator.MoneroTransaction.MoneroTransactionException>(() =>
                new PayloadGenerator.MoneroTransaction(address, txPaymentId: paymentId))
            .Message.ShouldBe("Standalone payment IDs are not supported. Use an integrated address instead.");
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
