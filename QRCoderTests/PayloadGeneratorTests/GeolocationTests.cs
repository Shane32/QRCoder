namespace QRCoderTests.PayloadGeneratorTests;

public class GeolocationTests
{
    [Fact]
    public void geolocation_should_build_type_GEO()
    {
        decimal latitude = 51.227741m;
        decimal longitude = 6.773456m;
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GEO;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }


    [Fact]
    public void geolocation_should_build_type_GoogleMaps()
    {
        decimal latitude = 51.227741m;
        decimal longitude = 6.773456m;
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GoogleMaps;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("http://maps.google.com/maps?q=51.227741,6.773456");
    }


    [Fact]
    public void geolocation_formats_small_decimal_values_without_exponents()
    {
        var generator = new PayloadGenerator.Geolocation(0.0000000000000000000000000001m, -180.000m);

        generator.ToString().ShouldBe("geo:0.0000000000000000000000000001,-180");
    }

    [Fact]
    public void geolocation_checks_decimal_bounds_for_both_axes()
    {
        var boundary = new PayloadGenerator.Geolocation(90m, -180m);
        boundary.ToString().ShouldBe("geo:90,-180");
        var result = new ZXing.Result(boundary.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.GeoParsedResult parsed = ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.GeoParsedResult>();
        parsed.Latitude.ShouldBe(90);
        parsed.Longitude.ShouldBe(-180);
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(-90.00001m, 0m))
            .ParamName.ShouldBe("latitude");
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(0m, 180.00001m))
            .ParamName.ShouldBe("longitude");
    }

#pragma warning disable CS0618 // Exercise the legacy constructor.
    [Fact]
    public void geolocation_should_escape_input()
    {
        var generator = new PayloadGenerator.Geolocation("51,227741", "6,773456");

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }

    [Theory]
    [InlineData("090", "0", "latitude")]
    [InlineData("0", "0051", "longitude")]
    [InlineData("+51", "0", "latitude")]
    [InlineData("51e0", "0", "latitude")]
    public void geolocation_rejects_invalid_text_syntax(string latitude, string longitude, string parameter)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.Geolocation(latitude, longitude))
            .ParamName.ShouldBe(parameter);
    }

    [Fact]
    public void geolocation_checks_text_bounds_without_rounding()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            new PayloadGenerator.Geolocation("90.00000000000000000000000000001", "0")).ParamName.ShouldBe("latitude");
        new PayloadGenerator.Geolocation("-90.000", "180,00").ToString().ShouldBe("geo:-90.000,180.00");
    }
#pragma warning restore CS0618

    [Fact]
    public void geolocation_should_add_unused_params()
    {
        decimal latitude = 51.227741m;
        decimal longitude = 6.773456m;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }
}
