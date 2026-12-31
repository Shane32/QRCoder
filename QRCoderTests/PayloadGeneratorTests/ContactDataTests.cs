namespace QRCoderTests.PayloadGeneratorTests;

public class ContactDataTests
{
    [Fact]
    public void contactdata_generator_can_generate_payload_simple_mecard()
    {
        string firstname = "John";
        string lastname = "Doe";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.MeCard;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname);

        generator
            .ToString()
            .ShouldBe("MECARD:N:Doe,John;;");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_mecard()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.MeCard;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("MECARD:N:Doe,John;ORG:Johnny's Badass Programming;TITLE:Badass Manager;TEL:+4253212222;TEL:+421701234567;TEL:+4253211337;EMAIL:me@john.doe;NOTE:Badass programmer.;BDAY:19700201;ADR:,,Long street 42,Super-Town,,12345,Starlight Country;URL:http\\://john.doe;NICKNAME:Johnny;;");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_mecard_reversed()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.MeCard;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, addressOrder: PayloadGenerator.ContactData.AddressOrder.Reversed, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("MECARD:N:Doe,John;ORG:Johnny's Badass Programming;TITLE:Badass Manager;TEL:+4253212222;TEL:+421701234567;TEL:+4253211337;EMAIL:me@john.doe;NOTE:Badass programmer.;BDAY:19700201;ADR:,,42 Long street,Super-Town,,12345,Starlight Country;URL:http\\://john.doe;NICKNAME:Johnny;;");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_vcard21()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard21;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:2.1\r\nN:Doe;John;;;\r\nFN:John Doe\r\nORG:Johnny's Badass Programming\r\nTITLE:Badass Manager\r\nTEL;HOME;VOICE:+4253212222\r\nTEL;HOME;CELL:+421701234567\r\nTEL;WORK;VOICE:+4253211337\r\nADR;HOME;PREF:;;Long street 42;Super-Town;;12345;Starlight Country\r\nBDAY:19700201\r\nURL:http://john.doe\r\nEMAIL:me@john.doe\r\nNOTE:Badass programmer.\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_vcard3()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard3;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:3.0\r\nN:Doe;John;;;\r\nFN:John Doe\r\nORG:Johnny's Badass Programming\r\nTITLE:Badass Manager\r\nTEL;TYPE=HOME,VOICE:+4253212222\r\nTEL;TYPE=HOME,CELL:+421701234567\r\nTEL;TYPE=WORK,VOICE:+4253211337\r\nADR;TYPE=HOME,PREF:;;Long street 42;Super-Town;;12345;Starlight Country\r\nBDAY:19700201\r\nURL:http://john.doe\r\nEMAIL:me@john.doe\r\nNOTE:Badass programmer.\r\nNICKNAME:Johnny\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_vcard4()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard4;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:4.0\r\nN:Doe;John;;;\r\nFN:John Doe\r\nORG:Johnny's Badass Programming\r\nTITLE:Badass Manager\r\nTEL;TYPE=home,voice;VALUE=uri:tel:+4253212222\r\nTEL;TYPE=home,cell;VALUE=uri:tel:+421701234567\r\nTEL;TYPE=work,voice;VALUE=uri:tel:+4253211337\r\nADR;TYPE=home;PREF=1:;;Long street 42;Super-Town;;12345;Starlight Country\r\nBDAY:19700201\r\nURL:http://john.doe\r\nEMAIL:me@john.doe\r\nNOTE:Badass programmer.\r\nNICKNAME:Johnny\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_can_generate_payload_full_vcard4_reverse()
    {
        string firstname = "John";
        string lastname = "Doe";
        string nickname = "Johnny";
        string org = "Johnny's Badass Programming";
        string orgTitle = "Badass Manager";
        string phone = "+4253212222";
        string mobilePhone = "+421701234567";
        string workPhone = "+4253211337";
        string email = "me@john.doe";
        var birthday = new DateTime(1970, 02, 01);
        string website = "http://john.doe";
        string street = "Long street";
        string houseNumber = "42";
        string city = "Super-Town";
        string zipCode = "12345";
        string country = "Starlight Country";
        string note = "Badass programmer.";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard4;

        var generator = new PayloadGenerator.ContactData(outputType, firstname, lastname, nickname, phone, mobilePhone, workPhone, email, birthday, website, street, houseNumber, city, zipCode, country, note, addressOrder: PayloadGenerator.ContactData.AddressOrder.Reversed, org: org, orgTitle: orgTitle);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:4.0\r\nN:Doe;John;;;\r\nFN:John Doe\r\nORG:Johnny's Badass Programming\r\nTITLE:Badass Manager\r\nTEL;TYPE=home,voice;VALUE=uri:tel:+4253212222\r\nTEL;TYPE=home,cell;VALUE=uri:tel:+421701234567\r\nTEL;TYPE=work,voice;VALUE=uri:tel:+4253211337\r\nADR;TYPE=home;PREF=1:;;42 Long street;Super-Town;;12345;Starlight Country\r\nBDAY:19700201\r\nURL:http://john.doe\r\nEMAIL:me@john.doe\r\nNOTE:Badass programmer.\r\nNICKNAME:Johnny\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_can_generate_work_address_vcard3()
    {
        string firstname = "John";
        string lastname = "Doe";
        string street = "Office Boulevard";
        string houseNumber = "100";
        string city = "Business City";
        string zipCode = "54321";
        string country = "Workland";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard3;

        var generator = new PayloadGenerator.ContactData(
            outputType, firstname, lastname,
            nickname: null, phone: null, mobilePhone: null, workPhone: null,
            email: null, birthday: null, website: null,
            street: street, houseNumber: houseNumber, city: city,
            zipCode: zipCode, country: country, note: null, stateRegion: null,
            addressOrder: PayloadGenerator.ContactData.AddressOrder.Default,
            org: null, orgTitle: null,
            addressType: PayloadGenerator.ContactData.AddressType.Work);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:3.0\r\nN:Doe;John;;;\r\nFN:John Doe\r\nADR;TYPE=WORK:;;Office Boulevard 100;Business City;;54321;Workland\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_can_generate_work_preferred_address_vcard4()
    {
        string firstname = "Jane";
        string lastname = "Smith";
        string street = "Corporate Street";
        string houseNumber = "200";
        string city = "Metro City";
        string zipCode = "98765";
        string country = "Businessland";
        PayloadGenerator.ContactData.ContactOutputType outputType = PayloadGenerator.ContactData.ContactOutputType.VCard4;

        var generator = new PayloadGenerator.ContactData(
            outputType, firstname, lastname,
            nickname: null, phone: null, mobilePhone: null, workPhone: null,
            email: null, birthday: null, website: null,
            street: street, houseNumber: houseNumber, city: city,
            zipCode: zipCode, country: country, note: null, stateRegion: null,
            addressOrder: PayloadGenerator.ContactData.AddressOrder.Default,
            org: null, orgTitle: null,
            addressType: PayloadGenerator.ContactData.AddressType.WorkPreferred);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:4.0\r\nN:Smith;Jane;;;\r\nFN:Jane Smith\r\nADR;TYPE=work;PREF=1:;;Corporate Street 200;Metro City;;98765;Businessland\r\nEND:VCARD\r\n");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard3, "3.0", "HOME,PREF")]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard4, "4.0", "home;PREF=1")]
    public void contactdata_generator_should_escape_text_values_vcard(PayloadGenerator.ContactData.ContactOutputType outputType, string version, string addressType)
    {
        var generator = new PayloadGenerator.ContactData(outputType, "John", "Doe, Jr.", nickname: "J,D", email: "me@john.doe", website: "http://john.doe/a,b;c", street: "Long street; Building", houseNumber: "4,2", city: "Super\\Town", zipCode: "12345", country: "USA", note: "Line one\r\nLine two\nLine three\rEnd", org: "Doe; Sons, Inc.", orgTitle: "Buyer, Seller");

        generator
            .ToString()
            .ShouldBe($"BEGIN:VCARD\r\nVERSION:{version}\r\nN:Doe\\, Jr.;John;;;\r\nFN:John Doe\\, Jr.\r\nORG:Doe\\; Sons\\, Inc.\r\nTITLE:Buyer\\, Seller\r\nADR;TYPE={addressType}:;;Long street\\; Building 4\\,2;Super\\\\Town;;12345;USA\r\nURL:http://john.doe/a,b;c\r\nEMAIL:me@john.doe\r\nNOTE:Line one\\nLine two\\nLine three\\nEnd\r\nNICKNAME:J\\,D\r\nEND:VCARD\r\n");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard3, "\\;")]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard4, ";")]
    public void contactdata_generator_should_escape_semicolons_by_value_type_vcard(PayloadGenerator.ContactData.ContactOutputType outputType, string textSemicolon)
    {
        string payload = new PayloadGenerator.ContactData(outputType, "Jane", "Doe; Smith", nickname: "J;D", note: "One; two", orgTitle: "Buyer; Seller").ToString();

        payload.ShouldContain("\r\nN:Doe\\; Smith;Jane;;;\r\n");
        payload.ShouldContain($"\r\nFN:Jane Doe{textSemicolon} Smith\r\n");
        payload.ShouldContain($"\r\nTITLE:Buyer{textSemicolon} Seller\r\n");
        payload.ShouldContain($"\r\nNOTE:One{textSemicolon} two\r\n");
        payload.ShouldContain($"\r\nNICKNAME:J{textSemicolon}D\r\n");
    }

    [Fact]
    public void contactdata_generator_should_only_escape_component_separators_vcard21()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard21, "John", "Doe, Jr.", street: "Long street; Building", houseNumber: "42", city: "Super-Town", note: "One; two, three", org: "Doe; Sons, Inc.", orgTitle: "Buyer; Seller", addressOrder: PayloadGenerator.ContactData.AddressOrder.Reversed);

        generator
            .ToString()
            .ShouldBe("BEGIN:VCARD\r\nVERSION:2.1\r\nN:Doe, Jr.;John;;;\r\nFN:John Doe, Jr.\r\nORG:Doe\\; Sons, Inc.\r\nTITLE:Buyer; Seller\r\nADR;HOME;PREF:;;42 Long street\\; Building;Super-Town;;;\r\nNOTE:One; two, three\r\nEND:VCARD\r\n");
    }

    [Fact]
    public void contactdata_generator_should_encode_multiline_vcard21_properties()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard21,
            "Ana\nLu", "Döe;Jr", street: "Main\r\nSt", houseNumber: "42", note: "Room = 4\rFloor 2");

        string payload = generator.ToString().Replace("=\r\n", string.Empty);
        const string parameters = ";CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:";

        payload.ShouldContain($"\r\nN{parameters}D=C3=B6e\\;Jr;Ana=0D=0ALu;;;\r\n");
        payload.ShouldContain($"\r\nFN{parameters}Ana=0D=0ALu=20D=C3=B6e;Jr\r\n");
        payload.ShouldContain($"\r\nADR;HOME;PREF{parameters};;Main=0D=0ASt=2042;;;;\r\n");
        payload.ShouldContain($"\r\nNOTE{parameters}Room=20=3D=204=0D=0AFloor=202\r\n");
    }

    [Fact]
    public void contactdata_generator_should_wrap_quoted_printable_vcard21_lines()
    {
        const string property = "NOTE;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:";
        string firstPart = new string('a', 74 - property.Length);
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard21,
            "Jane", "Doe", note: $"{firstPart}\nCafé");

        generator.ToString().ShouldContain($"\r\n{property}{firstPart}=\r\n=0D=0ACaf=C3=A9\r\n");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard21)]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard3)]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard4)]
    public void contactdata_generator_should_reject_line_breaks_in_vcard_phone_numbers_and_websites(
        PayloadGenerator.ContactData.ContactOutputType outputType)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.ContactData(outputType, "Jane", "Doe", phone: "+1\r5551234567"))
            .ParamName.ShouldBe("phone");
        Should.Throw<ArgumentException>(() => new PayloadGenerator.ContactData(outputType, "Jane", "Doe", mobilePhone: "+1\n5551234567"))
            .ParamName.ShouldBe("mobilePhone");
        Should.Throw<ArgumentException>(() => new PayloadGenerator.ContactData(outputType, "Jane", "Doe", workPhone: "+1\r\n5551234567"))
            .ParamName.ShouldBe("workPhone");
        Should.Throw<ArgumentException>(() => new PayloadGenerator.ContactData(outputType, "Jane", "Doe", website: "https://example.com/\nabout"))
            .ParamName.ShouldBe("website");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard3)]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard4)]
    public void contactdata_generator_should_generate_vcard_qr_bytes_in_utf8(PayloadGenerator.ContactData.ContactOutputType outputType)
    {
        var generator = new PayloadGenerator.ContactData(outputType, "José", "Téllez");

        QRCodeData qr = QRCodeGenerator.GenerateQrCode(generator);
        ZXing.Common.DecoderResult decoded = new ZXing.QrCode.Internal.Decoder().decode(HelperFunctions.GetQrSymbol(qr), null);

        decoded.ShouldNotBeNull();
        HelperFunctions.AssertQrByteSegment(decoded, Encoding.UTF8.GetBytes(generator.ToString()), eciAssignment: 26);
    }

    [Fact]
    public void contactdata_generator_mecard_should_escape_special_characters()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, "John", "Doe, Jr.", email: "me@john.doe", website: "http://john.doe/a;b", street: "Long street; Building", houseNumber: "4,2", city: "Super\\Town", note: "Door code: 12;34");

        generator
            .ToString()
            .ShouldBe("MECARD:N:Doe\\, Jr.,John;EMAIL:me@john.doe;NOTE:Door code\\: 12\\;34;ADR:,,Long street\\; Building 4\\,2,Super\\\\Town,,,;URL:http\\://john.doe/a\\;b;;");
    }

    [Theory]
    [InlineData("John", "", "MECARD:N:John;;")]
    [InlineData("", "Doe", "MECARD:N:Doe;;")]
    public void contactdata_generator_mecard_should_support_a_single_name(string firstname, string lastname, string expected)
        => new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, firstname, lastname).ToString().ShouldBe(expected);

    [Fact]
    public void contactdata_generator_mecard_should_use_crlf_inside_note_and_address()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, "John", "Doe",
            street: "Main\nStreet", houseNumber: "12\rA", city: "New\r\nTown", stateRegion: "Some\rRegion", zipCode: "12\n345",
            country: "Some\n\rCountry", note: "First; line\rSecond\nThird\\part\r\nFourth\r\n\nFifth", website: "https://example.com");

        generator.ToString().ShouldBe("MECARD:N:Doe,John;NOTE:First\\; line\r\nSecond\r\nThird\\\\part\r\nFourth\r\n\r\nFifth;"
            + "ADR:,,Main\r\nStreet 12\r\nA,New\r\nTown,Some\r\nRegion,12\r\n345,Some\r\n\r\nCountry;URL:https\\://example.com;;");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.AddressOrder.Default, "  \rMain\n", "42\n  ", "  \r\nMain\r\n 42\r\n  ")]
    [InlineData(PayloadGenerator.ContactData.AddressOrder.Reversed, "Main\r  ", "  \n42\r", "  \r\n42\r\n Main\r\n  ")]
    [InlineData(PayloadGenerator.ContactData.AddressOrder.Default, " Main Street ", null, " Main Street ")]
    [InlineData(PayloadGenerator.ContactData.AddressOrder.Reversed, "", " 42 ", " 42 ")]
    [InlineData(PayloadGenerator.ContactData.AddressOrder.Default, " ", "", " ")]
    public void contactdata_generator_mecard_should_preserve_whitespace_in_street_components(
        PayloadGenerator.ContactData.AddressOrder order, string? street, string? houseNumber, string expectedStreet)
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, "John", "Doe",
            street: street, houseNumber: houseNumber, addressOrder: order);

        generator.ToString().ShouldBe($"MECARD:N:Doe,John;ADR:,,{expectedStreet},,,,;;");
    }

    [Theory]
    [InlineData("firstname", "\r")]
    [InlineData("lastname", "\n")]
    [InlineData("nickname", "\r\n")]
    [InlineData("org", "\n")]
    [InlineData("orgTitle", "\r\n")]
    [InlineData("phone", "\r")]
    [InlineData("mobilePhone", "\n")]
    [InlineData("workPhone", "\r\n")]
    [InlineData("email", "\r")]
    [InlineData("website", "\n")]
    public void contactdata_generator_mecard_should_reject_line_breaks_in_single_line_fields(string parameterName, string lineBreak)
    {
        string invalidValue = $"First{lineBreak}Second";
        ArgumentException exception = Should.Throw<ArgumentException>(() => new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard,
            firstname: parameterName == "firstname" ? invalidValue : "John",
            lastname: parameterName == "lastname" ? invalidValue : "Doe",
            nickname: parameterName == "nickname" ? invalidValue : null,
            org: parameterName == "org" ? invalidValue : null,
            orgTitle: parameterName == "orgTitle" ? invalidValue : null,
            phone: parameterName == "phone" ? invalidValue : null,
            mobilePhone: parameterName == "mobilePhone" ? invalidValue : null,
            workPhone: parameterName == "workPhone" ? invalidValue : null,
            email: parameterName == "email" ? invalidValue : null,
            website: parameterName == "website" ? invalidValue : null));

        exception.ParamName.ShouldBe(parameterName);
    }

    [Fact]
    public void contactdata_generator_vcard_should_still_escape_line_breaks_in_names()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard3, "John\nPaul", "Doe");

        generator.ToString().ShouldContain("\r\nN:Doe;John\\nPaul;;;\r\n");
    }

    [Fact]
    public void mecard_retains_the_title_extension_when_zxing_ignores_it()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard,
            "John", "Doe", orgTitle: "Engineer");
        string payload = generator.ToString();
        payload.ShouldContain("TITLE:Engineer;");

        var result = new ZXing.Result(payload, null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.AddressBookParsedResult>()
            .Title.ShouldBeNull();
    }

    [Theory]
    [InlineData("+1 212 555 0123", ";VALUE=uri:tel:+12125550123")]
    [InlineData("tel:+1-212-555-0123;ext=42", ";VALUE=uri:tel:+1-212-555-0123;ext=42")]
    [InlineData("+12125550123;isub=12%23", ";VALUE=uri:tel:+12125550123;isub=12%23")]
    [InlineData("555-0123;phone-context=example.com", ";VALUE=uri:tel:555-0123;phone-context=example.com")]
    [InlineData("*123#;phone-context=example.com", ";VALUE=uri:tel:*123#;phone-context=example.com")]
    [InlineData("AB;PHONE-CONTEXT=+1-212", ";VALUE=uri:tel:AB;PHONE-CONTEXT=+1-212")]
    [InlineData("555 0123", ":555 0123")]
    [InlineData("555,0123", ":555\\,0123")]
    [InlineData("+12125550123;isub=12%2", ":+12125550123;isub=12%2")]
    [InlineData("5550123;phone-context=123", ":5550123;phone-context=123")]
    [InlineData("5550123;phone-context=+()", ":5550123;phone-context=+()")]
    [InlineData("+12125550123;phone-context=+", ":+12125550123;phone-context=+")]
    [InlineData("7042;phone-context=a;phone-context=b", ":7042;phone-context=a;phone-context=b")]
    public void vcard4_uses_a_tel_uri_for_global_numbers_and_local_numbers_with_context(string phone, string expectedValue)
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard4,
            "Jane", "Doe", phone: phone, mobilePhone: phone, workPhone: phone);

        string payload = generator.ToString();
        payload.ShouldContain($"TEL;TYPE=home,voice{expectedValue}\r\n");
        payload.ShouldContain($"TEL;TYPE=home,cell{expectedValue}\r\n");
        payload.ShouldContain($"TEL;TYPE=work,voice{expectedValue}\r\n");
    }

    [Theory]
    [InlineData("", "")]
    [InlineData(" ", "\t")]
    public void mecard_rejects_a_blank_contact_name(string firstName, string lastName)
    {
        ArgumentException error = Should.Throw<ArgumentException>(() =>
            new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, firstName, lastName, phone: "5550100"));
        error.ParamName.ShouldBe("firstname");
    }

    [Fact]
    public void mecard_with_one_name_is_recognized_by_zxing()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.MeCard, "", "Doe");
        var result = new ZXing.Result(generator.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.AddressBookParsedResult>()
            .Names.ShouldHaveSingleItem().ShouldBe("Doe");
    }

    [Fact]
    public void vcard21_declares_utf8_for_single_line_non_ascii_text()
    {
        var generator = new PayloadGenerator.ContactData(PayloadGenerator.ContactData.ContactOutputType.VCard21,
            "José", "Test", note: "Café");

        string payload = generator.ToString();
        payload.ShouldContain("N;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:Test;Jos=C3=A9;;;\r\n");
        payload.ShouldContain("FN;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:Jos=C3=A9=20Test\r\n");
        payload.ShouldContain("NOTE;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:Caf=C3=A9\r\n");

        var result = new ZXing.Result(payload, null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.AddressBookParsedResult>()
            .Names.ShouldHaveSingleItem().ShouldBe("José Test");
    }

    [Theory]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard3)]
    [InlineData(PayloadGenerator.ContactData.ContactOutputType.VCard4)]
    public void vcard_folds_long_content_lines_without_splitting_unicode(PayloadGenerator.ContactData.ContactOutputType outputType)
    {
        string prefix = new string('a', 69);
        string note = prefix + "é" + new string('b', 70) + "😀";
        var generator = new PayloadGenerator.ContactData(outputType, "Jane", "Doe", note: note);

        string payload = generator.ToString();
        payload.ShouldContain($"NOTE:{prefix}\r\n é{new string('b', 70)}\r\n 😀\r\n");
        Regex.Split(payload, "\r\n").ShouldAllBe(line => Encoding.UTF8.GetByteCount(line) <= 75);
    }
}
