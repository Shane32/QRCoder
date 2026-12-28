namespace QRCoder;

internal static class DoubleExtensions
{
    /// <summary>
    /// Parses the invariant round-trip representation of a double as a decimal.
    /// </summary>
    internal static bool TryToRoundTripDecimal(this double value, out decimal result)
    {
#if NETSTANDARD2_0
        return decimal.TryParse(value.ToString("R", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
#else
        Span<char> text = stackalloc char[32];
        value.TryFormat(text, out int length, "R", CultureInfo.InvariantCulture);
        return decimal.TryParse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture, out result);
#endif
    }
}
