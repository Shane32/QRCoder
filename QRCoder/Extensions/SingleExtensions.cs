namespace QRCoder;

internal static class SingleExtensions
{
    /// <summary>
    /// Converts a single-precision value to decimal with the precision used by casts before .NET 11.
    /// </summary>
    internal static decimal ToLegacyDecimal(this float value)
    {
#if NET11_0_OR_GREATER
        // Preserve the cast's exception for nonfinite values when using the G7 compatibility conversion.
        if (!float.IsFinite(value))
            throw new OverflowException("A nonfinite floating-point value cannot be converted to decimal.");

        Span<char> text = stackalloc char[32];
        value.TryFormat(text, out int length, "G7", CultureInfo.InvariantCulture);
        return decimal.Parse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture);
#else
        return (decimal)value;
#endif
    }
}
