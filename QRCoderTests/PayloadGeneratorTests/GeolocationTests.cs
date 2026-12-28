namespace QRCoderTests.PayloadGeneratorTests;

public class GeolocationTests
{
    [Fact]
    public void geolocation_should_build_type_GEO()
    {
        double latitude = 51.227741;
        double longitude = 6.773456;
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GEO;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }


    [Fact]
    public void geolocation_should_build_type_GoogleMaps()
    {
        double latitude = 51.227741;
        double longitude = 6.773456;
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GoogleMaps;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("http://maps.google.com/maps?q=51.227741,6.773456");
    }


    [Theory]
    [InlineData(PayloadGenerator.Geolocation.GeolocationEncoding.GEO, "geo:51.2277415,-6.773456")]
    [InlineData(PayloadGenerator.Geolocation.GeolocationEncoding.GoogleMaps, "http://maps.google.com/maps?q=51.2277415,-6.773456")]
    public void geolocation_rounds_coordinates_to_at_most_seven_decimal_places(
        PayloadGenerator.Geolocation.GeolocationEncoding encoding, string expected)
    {
        var generator = new PayloadGenerator.Geolocation(51.22774148, -6.77345604, encoding);

        generator.ToString().ShouldBe(expected);
    }

    [Fact]
    public void geolocation_formats_small_values_without_exponents_or_negative_zero()
    {
        var generator = new PayloadGenerator.Geolocation(1e-7, -1e-9);

        generator.ToString().ShouldBe("geo:0.0000001,0");
    }

    [Fact]
    public void geolocation_checks_numeric_bounds_before_formatting()
    {
        var boundary = new PayloadGenerator.Geolocation(90, -180);
        boundary.ToString().ShouldBe("geo:90,-180");
        var result = new ZXing.Result(boundary.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.GeoParsedResult parsed = ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.GeoParsedResult>();
        parsed.Latitude.ShouldBe(90);
        parsed.Longitude.ShouldBe(-180);
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(-90.00000001, 0))
            .ParamName.ShouldBe("latitude");
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(0, 180.00000001))
            .ParamName.ShouldBe("longitude");
    }

    [Theory]
    [InlineData(double.NaN, 0, "latitude")]
    [InlineData(0, double.NaN, "longitude")]
    [InlineData(double.PositiveInfinity, 0, "latitude")]
    [InlineData(0, double.NegativeInfinity, "longitude")]
    public void geolocation_rejects_nonfinite_coordinates(double latitude, double longitude, string parameter)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(latitude, longitude))
            .ParamName.ShouldBe(parameter);
    }

#pragma warning disable CS0618 // Exercise the legacy constructor.
    [Fact]
    public void geolocation_rejects_unsupported_encoding_in_constructors()
    {
        var encoding = (PayloadGenerator.Geolocation.GeolocationEncoding)(-1);

        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(0, 0, encoding))
            .ParamName.ShouldBe("encoding");
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation("0", "0", encoding))
            .ParamName.ShouldBe("encoding");
    }

    [Theory]
    [InlineData("51,22774148", "6,77345604")]
    [InlineData("+051.22774148", "0006.77345604")]
    public void geolocation_parses_legacy_coordinate_strings(string latitude, string longitude)
    {
        var generator = new PayloadGenerator.Geolocation(latitude, longitude);

        generator.ToString().ShouldBe("geo:51.2277415,6.773456");
    }

    [Theory]
    [InlineData(null, "0", "latitude")]
    [InlineData("0", null, "longitude")]
    [InlineData("", "0", "latitude")]
    [InlineData("0", "5.1.2", "longitude")]
    [InlineData("51,2.3", "0", "latitude")]
    [InlineData("51e0", "0", "latitude")]
    public void geolocation_rejects_unparseable_coordinate_strings(string? latitude, string? longitude, string parameter)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.Geolocation(latitude!, longitude!))
            .ParamName.ShouldBe(parameter);
    }

    [Fact]
    public void geolocation_checks_parsed_bounds_before_formatting()
    {
        Should.Throw<ArgumentOutOfRangeException>(() =>
            new PayloadGenerator.Geolocation("90.00000001", "0")).ParamName.ShouldBe("latitude");
        new PayloadGenerator.Geolocation("-90.000", "180,00").ToString().ShouldBe("geo:-90,180");
    }
#pragma warning restore CS0618

    [Fact]
    public void geolocation_should_add_unused_params()
    {
        double latitude = 51.227741;
        double longitude = 6.773456;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }
}
