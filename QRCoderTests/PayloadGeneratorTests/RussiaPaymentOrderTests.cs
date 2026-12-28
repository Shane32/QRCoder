using TechCode = QRCoder.PayloadGenerator.RussiaPaymentOrder.TechCode;

namespace QRCoderTests.PayloadGeneratorTests;

public class RussiaPaymentOrderTests
{
    [Theory]
    [InlineData("")]
    [InlineData("text")]
    [InlineData("-25")]
    [InlineData("1.25")]
    [InlineData("12 50")]
    public void russia_payment_order_rejects_non_integer_additional_amounts(string value)
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields();
        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => fields.AddAmount = value);
    }

    [Fact]
    public void russiapayment_decimal_amounts_are_encoded_in_kopecks()
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields();
        fields.SetAmountInRubles(9999999999999999.99m);
        fields.SetAdditionalAmountInRubles(0.01m);

        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "0", fields);

        string[] encodedFields = generator.ToString().Split('|');
        encodedFields.ShouldContain("Sum=999999999999999999");
        encodedFields.ShouldContain("AddAmount=1");

        fields.SetAmountInRubles(0m);
        fields.SetAdditionalAmountInRubles(decimal.MaxValue);
        encodedFields = generator.ToString().Split('|');
        encodedFields.ShouldContain("Sum=0");
        encodedFields.ShouldContain("AddAmount=7922816251426433759354395033500");

        fields.SetAmountInRubles(null);
        fields.SetAdditionalAmountInRubles(null);
        string cleared = generator.ToString();
        cleared.ShouldNotContain("|Sum=");
        cleared.ShouldNotContain("|AddAmount=");
    }

    [Fact]
    public void russiapayment_decimal_amounts_reject_invalid_values()
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields { Sum = "001" };

        Should.Throw<ArgumentOutOfRangeException>(() => fields.SetAmountInRubles(0.001m));
        Should.Throw<ArgumentOutOfRangeException>(() => fields.SetAmountInRubles(10000000000000000m));
        Should.Throw<ArgumentOutOfRangeException>(() => fields.SetAdditionalAmountInRubles(-1m));
        fields.Sum.ShouldBe("001");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_mandatory_fields()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810965770000413";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_without_correspondent_account()
    {
        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "0");

        generator.ToString().Split('|').ShouldContain("CorrespAcc=0");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_encoding_win1251()
    {
#if !NETFRAMEWORK
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810965770000413";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, null, PayloadGenerator.RussiaPaymentOrder.CharacterSets.windows_1251);
        generator.ToBytes().ShouldMatchApproved("txt");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_encoding_koi8()
    {
#if !NETFRAMEWORK
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810965770000413";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, null, PayloadGenerator.RussiaPaymentOrder.CharacterSets.koi8_r);
        generator.ToBytes().ShouldMatchApproved("txt");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_custom_separator()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО | \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc);

        generator
            .ToString()
            .ShouldBe($"ST00012#Name={name}#PersonalAcc={account}#BankName={bankName}#BIC={bic}#CorrespAcc={correspAcc}");
    }

    [Fact]
    public void russiapayment_generator_should_use_custom_separator_for_optional_fields()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            LastName = "Herrmann",
            Purpose = "Invoice 7 | March",
            Sum = "125000"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012#Name={name}#PersonalAcc={account}#BankName={bankName}#BIC={bic}#CorrespAcc={correspAcc}#Sum=125000#Purpose=Invoice 7 | March#LastName=Herrmann");
    }

    [Theory]
    [InlineData("Invoice \uFF5C March", "Invoice | March", '#')]
    [InlineData("Invoice | \uFF03 March", "Invoice | # March", ';')]
    public void russiapayment_generator_chooses_separator_from_encoded_values(string purpose, string encodedPurpose, char separator)
    {
#if !NETFRAMEWORK
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields { Purpose = purpose };
        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", fields,
            PayloadGenerator.RussiaPaymentOrder.CharacterSets.windows_1251);

        string payload = generator.ToString();
        payload[7].ShouldBe(separator);
        payload.Split(separator).ShouldContain($"Purpose={encodedPurpose}");
    }

    [Fact]
    public void russiapayment_generator_can_add_custom_optional_fields()
    {
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields { Purpose = "Rent" };
        optionalFields.AddCustomField("Order_Id", "|#;:^=value");
        optionalFields.AddCustomField("order_id", "updated");
        optionalFields.AddCustomField("Branch2", "west");

        var order = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", optionalFields);
        string payload = order.ToString();

        payload.ShouldStartWith("ST00012~");
        payload.ShouldContain("~CorrespAcc=30101810400000000225~Purpose=Rent~Order_Id=|#;:^=value~order_id=updated~Branch2=west");
    }

    [Theory]
    [InlineData("")]
    [InlineData("Order id")]
    [InlineData("OrderId=1")]
    [InlineData("OrderId\n")]
    [InlineData("Заказ")]
    [InlineData("bIc")]
    [InlineData("PURPOSE")]
    public void russiapayment_generator_rejects_invalid_or_reserved_custom_aliases(string alias)
    {
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields();

        Should.Throw<ArgumentException>(() => optionalFields.AddCustomField(alias, "value"));
    }

    [Fact]
    public void russiapayment_generator_should_throw_no_separator_exception()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО | \"БАНК\"";
        string name = "|@;:^_~{}!#$%&()*+,/"; //All chars that could be used as separator
        string correspAcc = "30101810400000000225";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc);

        PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException exception = Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => generator.ToString());
        exception.Message.ShouldBe("No valid separator found.");
    }

    [Theory]
    [InlineData(PayloadGenerator.RussiaPaymentOrder.CharacterSets.utf_8)]
    [InlineData(PayloadGenerator.RussiaPaymentOrder.CharacterSets.windows_1251)]
    [InlineData(PayloadGenerator.RussiaPaymentOrder.CharacterSets.koi8_r)]
    public void russiapayment_generator_can_generate_payload_with_maximum_mandatory_field_lengths(PayloadGenerator.RussiaPaymentOrder.CharacterSets characterSet)
    {
#if !NETFRAMEWORK
        if (characterSet != PayloadGenerator.RussiaPaymentOrder.CharacterSets.utf_8)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        string account = "40702810138250123017";
        string bic = "044525225";
        string name = new string('Ж', 160);
        string bankName = new string('Б', 45);
        string correspAcc = "30101810400000000225";
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, characterSet: characterSet);

        // This block has 299 characters, but takes more than 300 bytes in UTF-8.
        generator.ToString().ShouldStartWith($"ST0001{(int)characterSet}|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}");
    }

    [Fact]
    public void russiapayment_generator_should_throw_no_data_too_long_exception()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "ОАО | \"БАНК\"";
        string name = "A name";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            FirstName = "Another long long long long long long long long long long long long long long firstname",
            LastName = "Another long long long long long long long long long long long long long long lastname",
            Category = "A pretty long long long long long long long long long long long long long category",
            Sum = "125000"
        };
        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        // The 300-character limit applies only to the mandatory fields.
        // See https://github.com/Shane32/QRCoder/issues/392
        Should.NotThrow(() => generator.ToString());
    }

    [Fact]
    public void russiapayment_generator_should_throw_must_not_be_null_exception()
    {
        string? account = null;
        string bic = "044525225";
        string bankName = "ОАО | \"БАНК\"";
        string name = "|@;:^_~{}!#$%&()*+,/";
        string correspAcc = "30101810400000000225";

        PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException exception = Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => new PayloadGenerator.RussiaPaymentOrder(name, account!, bankName, bic, correspAcc));
        exception.Message.ShouldBe($"The input for 'PersonalAcc' must not be null.");
    }

    [Theory]
    [InlineData("abcd")]
    [InlineData("044525225\n")]
    [InlineData("04452522\u0665")]
    public void russiapayment_generator_should_throw_unmatched_pattern_exception(string bic)
    {
        string account = "40702810138250123017";
        string bankName = "ОАО | \"БАНК\"";
        string name = "|@;:^_~{}!#$%&()*+,/";
        string correspAcc = "30101810400000000225";

        PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException exception = Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc));
        exception.Message.ShouldStartWith($"The input for 'BIC' ({bic}) doesn't match the pattern ");
    }

    [Fact]
    public void russiapayment_generator_rejects_trailing_line_feeds_in_validated_fields()
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields();

        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() =>
            new PayloadGenerator.RussiaPaymentOrder("Payee\n", "40702810138250123017", "Bank", "044525225", "30101810400000000225"));
        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => fields.Sum = "125000\n");
    }

    [Fact]
    public void russiapayment_generator_rejects_non_ascii_account_digits()
    {
        const string validAccount = "40702810138250123017";
        const string nonAsciiAccount = "4\u0660702810138250123017";

        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() =>
            new PayloadGenerator.RussiaPaymentOrder("Payee", nonAsciiAccount, "Bank", "044525225", validAccount));
        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() =>
            new PayloadGenerator.RussiaPaymentOrder("Payee", validAccount, "Bank", "044525225", nonAsciiAccount));
    }

    [Fact]
    public void russiapayment_generator_rejects_non_ascii_sum_digits()
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields();

        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => fields.Sum = "12500\u0660");
    }

    [Fact]
    public void russiapayment_generator_limits_purpose_to_210_characters()
    {
        string purpose = new string('A', 210);
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields { Purpose = purpose };
        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", fields);

        generator.ToString().Split('|').ShouldContain($"Purpose={purpose}");
        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => fields.Purpose = purpose + 'A');
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_some_additional_fields()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            FirstName = "Raffael",
            LastName = "Herrmann",
            Sum = "125000"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|Sum={optionalFields.Sum}|LastName={optionalFields.LastName}|FirstName={optionalFields.FirstName}");
    }

    [Fact]
    public void russiapayment_generator_orders_optional_fields_by_priority()
    {
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields
        {
            FirstName = "Anna",
            LastName = "Smith",
            Purpose = "Rent",
            Sum = "125000"
        };
        optionalFields.SetFieldOrder("lastName", "UIN", "PURPOSE");
        var order = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", optionalFields);

        order.ToString().ShouldContain("|CorrespAcc=30101810400000000225|LastName=Smith|Purpose=Rent|Sum=125000|FirstName=Anna");

        optionalFields.SetFieldOrder();

        order.ToString().ShouldContain("|CorrespAcc=30101810400000000225|Sum=125000|Purpose=Rent|LastName=Smith|FirstName=Anna");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_all_additional_fields_pt1()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            FirstName = "R",
            MiddleName = "C",
            LastName = "Hann",
            Sum = "1250",
            AddAmount = "10",
            BirthDate = new DateTime(1990, 1, 1),
            Category = "1",
            CBC = "CBC1",
            ChildFio = "J Doe",
            ClassNum = "1",
            Contract = "99",
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|Sum={optionalFields.Sum}|CBC=CBC1|LastName=Hann|FirstName=R|MiddleName=C|Contract=99|ChildFio=J Doe|BirthDate=01.01.1990|Category=1|ClassNum=1|AddAmount=10");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_all_additional_fields_pt2()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            CounterId = "1234",
            CounterVal = "9999",
            DocDate = new DateTime(2021, 11, 8),
            DocIdx = "A1",
            DocNo = "11",
            DrawerStatus = "D1",
            ExecId = "77",
            Flat = "5a",
            InstNum = "987",
            KPP = "KPP1",
            OKTMO = "112233"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|DrawerStatus=D1|KPP=KPP1|OKTMO=112233|DocNo=11|DocDate=08.11.2021|DocIdx=A1|Flat=5a|CounterId=1234|CounterVal=9999|InstNum=987|ExecId=77");
    }


    [Fact]
    public void russiapayment_generator_can_generate_payload_all_additional_fields_pt3()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            PayeeINN = "INN1",
            PayerAddress = "Street 1, 123 City",
            PayerIdNum = "555",
            PayerIdType = "X",
            PayerINN = "INN2",
            PaymPeriod = "12",
            PaymTerm = "A",
            PaytReason = "01",
            PensAcc = "SNILS_NO"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|PayeeINN=INN1|PayerINN=INN2|PaytReason=01|PayerAddress=Street 1, 123 City|PensAcc=SNILS_NO|PayerIdType=X|PayerIdNum=555|PaymTerm=A|PaymPeriod=12");
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_all_additional_fields_pt4()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            PersAcc = "2222",
            PersonalAccount = "3333",
            Phone = "0012345",
            Purpose = "Test",
            QuittDate = new DateTime(2021, 2, 1),
            QuittId = "7",
            RegType = "y",
            RuleId = "2",
            ServiceName = "Bank"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|Purpose=Test|PersonalAccount=3333|PersAcc=2222|Phone=0012345|ServiceName=Bank|QuittId=7|QuittDate=01.02.2021|RuleId=2|RegType=y");
    }

    [Theory]
    [InlineData(TechCode.Мобильная_связь_стационарный_телефон, "01")]
    [InlineData(TechCode.Коммунальные_услуги_ЖКХAFN, "02")]
    [InlineData(TechCode.ГИБДД_налоги_пошлины_бюджетные_платежи, "03")]
    [InlineData(TechCode.Охранные_услуги, "04")]
    [InlineData(TechCode.Услуги_оказываемые_УФМС, "05")]
    [InlineData(TechCode.ПФР, "06")]
    [InlineData(TechCode.Погашение_кредитов, "07")]
    [InlineData(TechCode.Образовательные_учреждения, "08")]
    [InlineData(TechCode.Интернет_и_ТВ, "09")]
    [InlineData(TechCode.Электронные_деньги, "10")]
    [InlineData(TechCode.Отдых_и_путешествия, "11")]
    [InlineData(TechCode.Инвестиции_и_страхование, "12")]
    [InlineData(TechCode.Спорт_и_здоровье, "13")]
    [InlineData(TechCode.Благотворительные_и_общественные_организации, "14")]
    [InlineData(TechCode.Прочие_услуги, "15")]
    public void russiapayment_generator_serializes_technical_code_from_gost_table(TechCode code, string expected)
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields { TechCode = code };
        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", fields);

        generator.ToString().Split('|').ShouldContain($"TechCode={expected}");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    public void russiapayment_generator_rejects_unknown_technical_code(int code)
    {
        var fields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields
        {
            TechCode = (TechCode)code
        };
        var generator = new PayloadGenerator.RussiaPaymentOrder("Payee", "40702810138250123017", "Bank", "044525225", "30101810400000000225", fields);

        Should.Throw<PayloadGenerator.RussiaPaymentOrder.RussiaPaymentOrderException>(() => generator.ToString());
    }

    [Fact]
    public void russiapayment_generator_can_generate_payload_all_additional_fields_pt5()
    {
        string account = "40702810138250123017";
        string bic = "044525225";
        string bankName = "=ОАО \"БАНК\"";
        string name = "ООО «Три кита»";
        string correspAcc = "30101810400000000225";
        var optionalFields = new PayloadGenerator.RussiaPaymentOrder.OptionalFields()
        {
            SpecFio = "T. Eacher",
            TaxPaytKind = "99",
            TaxPeriod = "31",
            TechCode = PayloadGenerator.RussiaPaymentOrder.TechCode.ГИБДД_налоги_пошлины_бюджетные_платежи,
            UIN = "1a2b"
        };

        var generator = new PayloadGenerator.RussiaPaymentOrder(name, account, bankName, bic, correspAcc, optionalFields);

        generator
            .ToString()
            .ShouldBe($"ST00012|Name={name}|PersonalAcc={account}|BankName={bankName}|BIC={bic}|CorrespAcc={correspAcc}|TaxPeriod=31|TaxPaytKind=99|SpecFio=T. Eacher|UIN=1a2b|TechCode=03");
    }
}
