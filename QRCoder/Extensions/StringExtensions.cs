using System.Runtime.CompilerServices;

namespace QRCoder;

internal static class StringExtensions
{
    /// <summary>
    /// Converts a hex color string into a caller-provided buffer without allocating.
    /// </summary>
    /// <param name="colorString">Color in HEX format like #ffffff.</param>
    /// <param name="color">The buffer receiving the color bytes.</param>
    /// <param name="allowExtraBytes">Whether to parse and discard color bytes beyond the buffer length.</param>
    internal static void HexColorToBytes(this string colorString, Span<byte> color, bool allowExtraBytes = false)
    {
        int offset = colorString.StartsWith('#') ? 1 : 0;
        int byteCount = (colorString.Length - offset) / 2;
        if (byteCount < color.Length || (!allowExtraBytes && byteCount != color.Length))
            throw new ArgumentException("Color length must match the destination buffer length", nameof(color));

        for (int i = 0; i < color.Length; i++)
            color[i] = ParseHexByte(colorString, i * 2 + offset);

        for (int i = color.Length; i < byteCount; i++)
            _ = ParseHexByte(colorString, i * 2 + offset);
    }

    private static byte ParseHexByte(string colorString, int offset)
#if NETSTANDARD2_0
        => byte.Parse(colorString.Substring(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
#else
        => byte.Parse(colorString.AsSpan(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
#endif

    /// <summary>
    /// Appends an interpolated string using invariant culture formatting.
    /// The handler writes directly to <paramref name="sb"/> during interpolation, without an intermediate string on .NET 6+.
    /// </summary>
#pragma warning disable IDE0060 // The handler writes to the receiver before this method runs.
    internal static void AppendInvariant(
        this StringBuilder sb,
        [InterpolatedStringHandlerArgument(nameof(sb))] ref InvariantInterpolatedStringHandler handler)
    {
        // The handler has already appended the interpolated string to sb.
    }
#pragma warning restore IDE0060

    /// <summary>
    /// Appends an integer value to the StringBuilder using invariant culture formatting.
    /// </summary>
    /// <param name="sb">The StringBuilder to append to.</param>
    /// <param name="num">The integer value to append.</param>
    internal static void AppendInvariant(this StringBuilder sb, int num)
    {
#if NET6_0_OR_GREATER
        sb.AppendInvariant($"{num}");
#else
#if !NETSTANDARD2_0
        Span<char> buffer = stackalloc char[16];
        if (num.TryFormat(buffer, out int charsWritten, default, CultureInfo.InvariantCulture))
        {
            sb.Append(buffer.Slice(0, charsWritten));
            return;
        }
#endif
        sb.Append(num.ToString(CultureInfo.InvariantCulture));
#endif
    }

    /// <summary>
    /// Appends a float value to the StringBuilder using invariant culture formatting with G7 precision.
    /// </summary>
    /// <param name="sb">The StringBuilder to append to.</param>
    /// <param name="num">The float value to append.</param>
    internal static void AppendInvariant(this StringBuilder sb, float num)
    {
#if NET6_0_OR_GREATER
        sb.AppendInvariant($"{num:G7}");
#else
#if !NETSTANDARD2_0
        Span<char> buffer = stackalloc char[16];
        if (num.TryFormat(buffer, out int charsWritten, "G7", CultureInfo.InvariantCulture))
        {
            sb.Append(buffer.Slice(0, charsWritten));
            return;
        }
#endif
        sb.Append(num.ToString("G7", CultureInfo.InvariantCulture));
#endif
    }

#if NETSTANDARD2_0
    public static bool StartsWith(this string target, char value)
    {
        return target.Length > 0 && target[0] == value;
    }
#endif
}
