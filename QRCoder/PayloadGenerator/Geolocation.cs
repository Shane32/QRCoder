namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a geo location payload. Supports raw location (GEO encoding) or Google Maps link (GoogleMaps encoding).
    /// </summary>
    public class Geolocation : Payload
    {
        private readonly string _latitude, _longitude;
        private readonly GeolocationEncoding _encoding;

        /// <summary>
        /// Initializes a new instance of the <see cref="Geolocation"/> class.
        /// Supports raw location (GEO encoding) or Google Maps link (GoogleMaps encoding).
        /// </summary>
        /// <param name="latitude">Decimal latitude from -90 to 90 degrees.</param>
        /// <param name="longitude">Decimal longitude from -180 to 180 degrees.</param>
        /// <param name="encoding">Encoding type - GEO or GoogleMaps.</param>
        public Geolocation(string latitude, string longitude, GeolocationEncoding encoding = GeolocationEncoding.GEO)
        {
            _latitude = NormalizeCoordinate(latitude, 90, nameof(latitude));
            _longitude = NormalizeCoordinate(longitude, 180, nameof(longitude));
            _encoding = encoding;
        }

        private static string NormalizeCoordinate(string value, int maximum, string parameterName)
        {
            string coordinate = value.Replace(',', '.');
            Match match = Regex.Match(coordinate, @"\A(?<whole>-?[0-9]+)(?:\.(?<fraction>[0-9]+))?\z");
            if (!match.Success)
                throw new ArgumentException("Expected a decimal coordinate.", parameterName);

            if (!int.TryParse(match.Groups["whole"].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int whole)
                || whole < -maximum || whole > maximum
                || (Math.Abs(whole) == maximum && match.Groups["fraction"].Value.Trim('0').Length != 0))
                throw new ArgumentOutOfRangeException(parameterName, value, $"The coordinate must be between -{maximum} and {maximum} degrees.");

            return coordinate;
        }

        /// <summary>
        /// Returns a string representation of the geolocation payload.
        /// </summary>
        /// <returns>A string representation of the geolocation payload in the specified encoding format.</returns>
        public override string ToString() => _encoding switch
        {
            GeolocationEncoding.GEO => $"geo:{_latitude},{_longitude}",
            GeolocationEncoding.GoogleMaps => $"http://maps.google.com/maps?q={_latitude},{_longitude}",
            _ => "geo:",
        };

        /// <summary>
        /// Defines the encoding types for geolocation payloads.
        /// </summary>
        public enum GeolocationEncoding
        {
            /// <summary>
            /// GEO encoding type.
            /// </summary>
            GEO,

            /// <summary>
            /// Google Maps encoding type.
            /// </summary>
            GoogleMaps
        }
    }
}
