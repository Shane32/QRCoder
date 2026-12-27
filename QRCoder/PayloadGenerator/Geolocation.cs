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
        /// Initializes a location using decimal degrees.
        /// </summary>
        /// <param name="latitude">Latitude from -90 to 90 degrees.</param>
        /// <param name="longitude">Longitude from -180 to 180 degrees.</param>
        /// <param name="encoding">Encoding type for the location.</param>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate is outside its allowed range.</exception>
        public Geolocation(decimal latitude, decimal longitude, GeolocationEncoding encoding = GeolocationEncoding.GEO)
        {
            _latitude = FormatCoordinate(latitude, 90, nameof(latitude));
            _longitude = FormatCoordinate(longitude, 180, nameof(longitude));
            _encoding = encoding;
        }

        /// <summary>
        /// Initializes a location from decimal coordinate strings.
        /// </summary>
        /// <param name="latitude">Latitude from -90 to 90 degrees, with a period or comma as the decimal separator.</param>
        /// <param name="longitude">Longitude from -180 to 180 degrees, with a period or comma as the decimal separator.</param>
        /// <param name="encoding">Encoding type for the location.</param>
        /// <exception cref="ArgumentNullException">A coordinate is null.</exception>
        /// <exception cref="ArgumentException">A coordinate has invalid decimal syntax.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate is outside its allowed range.</exception>
        [Obsolete("Use the constructor that takes decimal coordinates.")]
        public Geolocation(string latitude, string longitude, GeolocationEncoding encoding = GeolocationEncoding.GEO)
        {
            _latitude = NormalizeCoordinate(latitude, 90, 2, nameof(latitude));
            _longitude = NormalizeCoordinate(longitude, 180, 3, nameof(longitude));
            _encoding = encoding;
        }

        private static string FormatCoordinate(decimal value, int maximum, string parameterName)
        {
            if (value < -maximum || value > maximum)
                throw new ArgumentOutOfRangeException(parameterName, value, $"The coordinate must be between -{maximum} and {maximum} degrees.");

            return value.ToString("0.############################", CultureInfo.InvariantCulture);
        }

        private static string NormalizeCoordinate(string value, int maximum, int wholeDigitLimit, string parameterName)
        {
            if (value == null)
                throw new ArgumentNullException(parameterName);

            string coordinate = value.Replace(',', '.');
            Match match = Regex.Match(coordinate, @"\A(?<whole>-?[0-9]{1,3})(?:\.(?<fraction>[0-9]+))?\z");
            if (!match.Success)
                throw new ArgumentException("Expected a decimal coordinate.", parameterName);

            string wholePart = match.Groups["whole"].Value;
            if (wholePart.Length - (wholePart[0] == '-' ? 1 : 0) > wholeDigitLimit)
                throw new ArgumentException("The coordinate has too many digits before the decimal point.", parameterName);

            // Check the whole and fractional parts separately to validate input beyond decimal precision.
            int whole = int.Parse(wholePart, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            if (whole < -maximum || whole > maximum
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
