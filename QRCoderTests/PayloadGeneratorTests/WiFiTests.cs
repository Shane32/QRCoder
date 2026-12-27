namespace QRCoderTests.PayloadGeneratorTests;

public class WiFiTests
{
    [Fact]
    public void wifi_should_build_wep()
    {
        string ssid = "MyWiFiSSID";
        string password = "7heP4assw0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WEP;
        bool hideSSID = false;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WEP;S:MyWiFiSSID;P:7heP4assw0rd;;");
    }

    [Fact]
    public void wifi_should_build_wpa()
    {
        string ssid = "MyWiFiSSID";
        string password = "7heP4assw0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = false;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:MyWiFiSSID;P:7heP4assw0rd;;");
    }

    [Fact]
    public void wifi_should_build_wpa2()
    {
        string ssid = "MyWiFiSSID";
        string password = "7heP4assw0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA2;
        bool hideSSID = false;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA2;S:MyWiFiSSID;P:7heP4assw0rd;;");
    }

    [Fact]
    public void wifi_should_ignore_hiddenSSID_param()
    {
        string ssid = "MyWiFiSSID";
        string password = "7heP4assw0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:MyWiFiSSID;P:7heP4assw0rd;;");
    }


    [Fact]
    public void wifi_should_add_hiddenSSID_param()
    {
        string ssid = "M\\y;W,i:FiSSID";
        string password = "7heP4assw0rd\\;:,";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:M\\\\y\\;W\\,i\\:FiSSID;P:7heP4assw0rd\\\\\\;\\:\\,;H:true;");
    }


    [Fact]
    public void wifi_should_escape_double_quotes()
    {
        string ssid = "\"foo;bar\\baz\"";
        string password = "7he\"P4ss\"w0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode);

        generator.ToString().ShouldBe("WIFI:T:WPA;S:\\\"foo\\;bar\\\\baz\\\";P:7he\\\"P4ss\\\"w0rd;;");
    }


    [Fact]
    public void wifi_should_escape_input()
    {
        string ssid = "MyWiFiSSID";
        string password = "7heP4assw0rd";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:MyWiFiSSID;P:7heP4assw0rd;H:true;");
    }


    [Fact]
    public void wifi_should_escape_hex_style1()
    {
        string ssid = "A9B7F18CCE";
        string password = "00105F0E6";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:\"A9B7F18CCE\";P:\"00105F0E6\";H:true;");
    }


    [Fact]
    public void wifi_should_escape_hex_style2()
    {
        string ssid = "a9b7f18cce";
        string password = "00105f0Ee6";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:\"a9b7f18cce\";P:\"00105f0Ee6\";H:true;");
    }


    [Fact]
    public void wifi_should_escape_hex_style3()
    {
        string ssid = "0xA9B7F18CCE";
        string password = "0x00105F0E6";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:\"0xA9B7F18CCE\";P:\"0x00105F0E6\";H:true;");
    }


    [Fact]
    public void wifi_should_escape_hex_style4()
    {
        string ssid = "0XA9B7F18CCE";
        string password = "0X00105F0E6";
        PayloadGenerator.WiFi.Authentication authmode = PayloadGenerator.WiFi.Authentication.WPA;
        bool hideSSID = true;

        var generator = new PayloadGenerator.WiFi(ssid, password, authmode, hideSSID);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:\"0XA9B7F18CCE\";P:\"0X00105F0E6\";H:true;");
    }

    [Theory]
    [InlineData("ABC123\n")]
    [InlineData("0xABC123\n")]
    public void wifi_should_only_quote_complete_hex_strings(string value)
    {
        var generator = new PayloadGenerator.WiFi(value, value, PayloadGenerator.WiFi.Authentication.WPA);

        generator.ToString().ShouldBe($"WIFI:T:WPA;S:{value};P:{value};;");
    }

    [Fact]
    public void wifi_rejects_an_empty_ssid()
    {
        ArgumentException error = Should.Throw<ArgumentException>(() => new PayloadGenerator.WiFi("", "", PayloadGenerator.WiFi.Authentication.nopass));
        error.ParamName.ShouldBe("ssid");
    }

    [Fact]
    public void wifi_preserves_whitespace_in_the_ssid()
    {
        var generator = new PayloadGenerator.WiFi(" Network ", "", PayloadGenerator.WiFi.Authentication.nopass);
        var result = new ZXing.Result(generator.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.WifiParsedResult>()
            .Ssid.ShouldBe(" Network ");
    }

    [Theory]
    [InlineData(PayloadGenerator.WiFi.Authentication.WEP)]
    [InlineData(PayloadGenerator.WiFi.Authentication.WPA)]
    [InlineData(PayloadGenerator.WiFi.Authentication.WPA2)]
    public void wifi_rejects_an_empty_password_for_secured_networks(PayloadGenerator.WiFi.Authentication authentication)
    {
        ArgumentException error = Should.Throw<ArgumentException>(() => new PayloadGenerator.WiFi("Network", "", authentication));
        error.ParamName.ShouldBe("password");
    }

    [Fact]
    public void wifi_allows_an_empty_password_for_open_networks()
    {
        var generator = new PayloadGenerator.WiFi("Network", "", PayloadGenerator.WiFi.Authentication.nopass);
        generator.ToString().ShouldBe("WIFI:T:nopass;S:Network;P:;;");
    }
}
