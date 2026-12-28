namespace QRCoder;

internal static class SingleExtensions
{
    /// <summary>
    /// Converts a single-precision value to decimal with the precision used by casts before .NET 11.
    /// </summary>
    internal static decimal ToLegacyDecimal(this float value)
    {
        if (Environment.Version.Major < 11)
            return (decimal)value;

        // Preserve the cast's exception for nonfinite values when using the G7 compatibility conversion.
        if (float.IsNaN(value) || float.IsInfinity(value))
            throw new OverflowException("A nonfinite floating-point value cannot be converted to decimal.");

#if NETSTANDARD2_0
        // The span-based formatting and parsing overloads require .NET Standard 2.1.
        return decimal.Parse(value.ToString("G7", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
#else
        Span<char> text = stackalloc char[32];
        value.TryFormat(text, out int length, "G7", CultureInfo.InvariantCulture);
        return decimal.Parse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture);
#endif
    }
}
