namespace QRCoderTests.PayloadGeneratorTests;

public class GeolocationTests
{
    [Theory]
    [InlineData("91", "0", "latitude")]
    [InlineData("0", "-181", "longitude")]
    [InlineData("90.0000000000000000000000000000001", "0", "latitude")]
    [InlineData("0", "-180,0000000000000000000000000000001", "longitude")]
    public void geolocation_rejects_out_of_range_coordinates(string latitude, string longitude, string parameter)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new PayloadGenerator.Geolocation(latitude, longitude))
            .ParamName.ShouldBe(parameter);
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("+51")]
    [InlineData("5e1")]
    [InlineData("51.")]
    public void geolocation_rejects_invalid_coordinate_syntax(string latitude)
    {
        Should.Throw<ArgumentException>(() => new PayloadGenerator.Geolocation(latitude, "0"))
            .ParamName.ShouldBe("latitude");
    }

    [Fact]
    public void geolocation_boundary_values_are_readable_by_zxing()
    {
        var generator = new PayloadGenerator.Geolocation("-90.000", "180,00");
        var result = new ZXing.Result(generator.ToString(), null, null, ZXing.BarcodeFormat.QR_CODE);
        ZXing.Client.Result.GeoParsedResult parsed = ZXing.Client.Result.ResultParser.parseResult(result).ShouldBeOfType<ZXing.Client.Result.GeoParsedResult>();

        parsed.Latitude.ShouldBe(-90);
        parsed.Longitude.ShouldBe(180);
    }

    [Fact]
    public void geolocation_should_build_type_GEO()
    {
        string latitude = "51.227741";
        string longitude = "6.773456";
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GEO;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }


    [Fact]
    public void geolocation_should_build_type_GoogleMaps()
    {
        string latitude = "51.227741";
        string longitude = "6.773456";
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GoogleMaps;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("http://maps.google.com/maps?q=51.227741,6.773456");
    }


    [Fact]
    public void geolocation_should_escape_input()
    {
        string latitude = "51,227741";
        string longitude = "6,773456";
        PayloadGenerator.Geolocation.GeolocationEncoding encoding = PayloadGenerator.Geolocation.GeolocationEncoding.GEO;

        var generator = new PayloadGenerator.Geolocation(latitude, longitude, encoding);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }


    [Fact]
    public void geolocation_should_add_unused_params()
    {
        string latitude = "51.227741";
        string longitude = "6.773456";

        var generator = new PayloadGenerator.Geolocation(latitude, longitude);

        generator.ToString().ShouldBe("geo:51.227741,6.773456");
    }
}
