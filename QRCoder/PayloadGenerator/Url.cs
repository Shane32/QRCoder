namespace QRCoder;

public static partial class PayloadGenerator
{
    /// <summary>
    /// Generates a URL payload for QR codes.
    /// </summary>
    public class Url : Payload
    {
        private readonly string _url;

        /// <summary>
        /// Initializes a new instance of the <see cref="Url"/> class.
        /// </summary>
        /// <param name="url">The target URL. If the protocol is not specified, the http protocol will be added.</param>
        public Url(string url)
        {
            _url = url;
        }

        /// <summary>
        /// Returns the URL payload as a string.
        /// </summary>
        /// <returns>The URL payload as a string, ensuring it starts with "http://" if no protocol is specified.</returns>
        public override string ToString()
        {
            if (_url.StartsWith("//", StringComparison.Ordinal))
                return $"http:{_url}";

            int schemeEnd = _url.IndexOf(':');
            // Prefer a bare host and port when the text after the colon is a port number.
            if (schemeEnd > 0 && Uri.CheckSchemeName(_url.Substring(0, schemeEnd))
                && !Regex.IsMatch(_url, @"\A[^:/?#]+:[0-9]+(?:[/?#]|\z)"))
                return _url;

            return $"http://{_url}";
        }
    }
}
