namespace QRCoderTests.PayloadGeneratorTests;

public class OneTimePasswordTests
{
    [Fact]
    public void one_time_password_generator_time_based_generates_with_standard_options()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google");
    }


    [Fact]
    public void one_time_password_generator_time_based_generates_with_standard_options_escapes_issuer_and_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google Google",
            Label = "test/test@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google%20Google:test%2Ftest%40google.com?secret=pwq65q55&issuer=Google%20Google");
    }


    [Fact]
    public void one_time_password_generator_hmac_based_generates_with_standard_options()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 500,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&counter=500");
    }

    [Fact]
    public void one_time_password_generator_hmac_based_generates_with_standard_options_escapes_issuer_and_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google Google",
            Label = "test/test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 500,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google%20Google:test%2Ftest%40google.com?secret=pwq65q55&issuer=Google%20Google&counter=500");
    }

    [Fact]
    public void one_time_password_generator_totp_with_sha256_algorithm()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA256,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA256");
    }

    [Fact]
    public void one_time_password_generator_totp_with_sha512_algorithm()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA512,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA512");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_sha256_algorithm()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 100,
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA256,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA256&counter=100");
    }

    [Fact]
    public void one_time_password_generator_totp_with_8_digits()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Digits = 8,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&digits=8");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_8_digits()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 250,
            Digits = 8,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&digits=8&counter=250");
    }

    [Fact]
    public void one_time_password_generator_totp_with_custom_period()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Period = 60,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&period=60");
    }

    [Fact]
    public void one_time_password_generator_totp_with_all_custom_parameters()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA512,
            Digits = 8,
            Period = 60,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA512&digits=8&period=60");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_all_custom_parameters()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 999,
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA256,
            Digits = 7,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA256&digits=7&counter=999");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_default_counter()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            // Counter not set, should default to 1
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&counter=1");
    }

    [Fact]
    public void one_time_password_generator_totp_default_period_not_included()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Period = 30, // Default value, should not be included in output
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google");
    }

    [Fact]
    public void one_time_password_generator_totp_default_digits_not_included()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Digits = 6, // Default value, should not be included in output
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google");
    }

    [Fact]
    public void one_time_password_generator_totp_default_algorithm_not_included()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA1, // Default value, should not be included in output
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google");
    }

    [Fact]
    public void one_time_password_generator_should_throw_when_secret_is_null()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = null!,
            Issuer = "Google",
            Label = "test@google.com",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Secret must be a filled out base32 encoded string");
    }

    [Fact]
    public void one_time_password_generator_should_throw_when_secret_is_empty()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "",
            Issuer = "Google",
            Label = "test@google.com",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Secret must be a filled out base32 encoded string");
    }

    [Fact]
    public void one_time_password_generator_should_throw_when_secret_is_whitespace()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "   ",
            Issuer = "Google",
            Label = "test@google.com",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Secret must be a filled out base32 encoded string");
    }

    [Fact]
    public void one_time_password_generator_should_throw_when_issuer_contains_colon()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google:Company",
            Label = "test@google.com",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Issuer must not have a ':'");
    }

    [Fact]
    public void one_time_password_generator_should_throw_when_label_contains_colon()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test:user@google.com",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Label must not have a ':'");
    }

    [Fact]
    public void one_time_password_generator_totp_should_throw_when_period_is_null()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Period = null,
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Period must be set when using OneTimePasswordAuthType.TOTP");
    }

    [Fact]
    public void one_time_password_generator_totp_with_only_issuer()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google?secret=pwq65q55&issuer=Google");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_only_issuer()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 100,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google?secret=pwq65q55&issuer=Google&counter=100");
    }

    [Fact]
    public void one_time_password_generator_totp_with_only_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Label = "test@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/test%40google.com?secret=pwq65q55");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_only_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 100,
        };

        pg.ToString().ShouldBe("otpauth://hotp/test%40google.com?secret=pwq65q55&counter=100");
    }

    [Fact]
    public void one_time_password_generator_totp_should_throw_without_an_account_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("An account label must be set for the OTP URI.");
    }

    [Fact]
    public void one_time_password_generator_hotp_should_throw_without_an_account_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 50,
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("An account label must be set for the OTP URI.");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_zero_counter()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 0,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&counter=0");
    }

    [Fact]
    public void one_time_password_generator_hotp_should_throw_with_negative_counter()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "JBSWY3DP",
            Label = "account",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = -1,
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("The HOTP counter must be nonnegative.");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_sha512_algorithm()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 200,
            AuthAlgorithm = PayloadGenerator.OneTimePassword.OneTimePasswordAuthAlgorithm.SHA512,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&algorithm=SHA512&counter=200");
    }

    [Fact]
    public void one_time_password_generator_should_strip_spaces_from_secret()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55 abcd efgh",
            Issuer = "Google",
            Label = "test@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55abcdefgh&issuer=Google");
    }

    [Theory]
    [InlineData("MZXW6===")]
    [InlineData("MZX W6")]
    public void one_time_password_generator_should_emit_base32_without_padding(string secret)
    {
        var pg = new PayloadGenerator.OneTimePassword { Secret = secret, Label = "account" };

        pg.ToString().ShouldBe("otpauth://totp/account?secret=MZXW6");
    }

    [Theory]
    [InlineData("MZXW0")]
    [InlineData("ABC")]
    [InlineData("MZ=XW6")]
    [InlineData("MZXW6=")]
    [InlineData("========")]
    [InlineData("MZXW6&issuer=Example")]
    public void one_time_password_generator_should_throw_with_invalid_base32_secret(string secret)
    {
        var pg = new PayloadGenerator.OneTimePassword { Secret = secret, Label = "account" };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("Secret must be a filled out base32 encoded string");
    }

    [Fact]
    public void one_time_password_generator_totp_with_special_characters_in_label()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test+user@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%2Buser%40google.com?secret=pwq65q55&issuer=Google");
    }

    [Fact]
    public void one_time_password_generator_totp_with_special_characters_in_issuer()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google & Company",
            Label = "test@google.com",
        };

        pg.ToString().ShouldBe("otpauth://totp/Google%20%26%20Company:test%40google.com?secret=pwq65q55&issuer=Google%20%26%20Company");
    }

    [Fact]
    public void one_time_password_generator_hotp_with_large_counter()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Type = PayloadGenerator.OneTimePassword.OneTimePasswordAuthType.HOTP,
            Counter = 999999999,
        };

        pg.ToString().ShouldBe("otpauth://hotp/Google:test%40google.com?secret=pwq65q55&issuer=Google&counter=999999999");
    }

    [Fact]
    public void one_time_password_generator_totp_with_large_period()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Period = 3600,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&period=3600");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void one_time_password_generator_totp_should_throw_with_nonpositive_period(int period)
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "JBSWY3DP",
            Label = "account",
            Period = period,
        };

        Should.Throw<InvalidOperationException>(() => pg.ToString())
            .Message.ShouldBe("The TOTP period must be greater than zero.");
    }

    [Fact]
    public void one_time_password_generator_totp_with_large_digits()
    {
        var pg = new PayloadGenerator.OneTimePassword
        {
            Secret = "pwq6 5q55",
            Issuer = "Google",
            Label = "test@google.com",
            Digits = 10,
        };

        pg.ToString().ShouldBe("otpauth://totp/Google:test%40google.com?secret=pwq65q55&issuer=Google&digits=10");
    }
}
