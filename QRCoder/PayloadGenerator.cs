#if NETSTANDARD1_3
using System.Reflection;
#endif

namespace QRCoder;

/// <summary>
/// Provides utility methods for generating QR code payloads.
/// </summary>
public static partial class PayloadGenerator
{
    private static void RequireLocalPhoneContext(string number)
    {
        string subscriber = number.TrimStart();
        if (subscriber.Length != 0 && subscriber[0] == '+')
            return;

        const string globalContext = @"\+[0-9().-]*[0-9][0-9().-]*";
        const string domainLabel = @"[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?";
        const string topLabel = @"[A-Za-z](?:[A-Za-z0-9-]*[A-Za-z0-9])?";
        const string phoneContext = @";(?i:phone-context)=(?:" + globalContext + @"|(?:" + domainLabel + @"\.)*" + topLabel + @"\.?)(?=;|\z)";
        if (!Regex.IsMatch(number, phoneContext))
            throw new ArgumentException("Local telephone numbers require a phone-context parameter.", nameof(number));
    }

    /// <summary>
    /// Validates the structure and checksum of an IBAN.
    /// </summary>
    /// <param name="iban">The IBAN to validate.</param>
    /// <returns>True if the IBAN is valid; otherwise, false.</returns>
    internal static bool IsValidIban(string iban)
    {
        //Clean IBAN
        string ibanCleared = iban.Replace(" ", "").Replace("-", "");

        // Norway's registered IBAN has 11 BBAN characters. ISO 13616 permits up to 30.
        if (!Regex.IsMatch(ibanCleared, @"\A[A-Za-z]{2}[0-9]{2}[A-Za-z0-9]{11,30}\z"))
            return false;

        ibanCleared = ibanCleared.ToUpperInvariant();

        //Check IBAN checksum
        string reorderedIban = $"{ibanCleared.Substring(4)}{ibanCleared.Substring(0, 4)}";
        var sumBuilder = new StringBuilder(reorderedIban.Length * 2);
        foreach (char c in reorderedIban)
        {
            if (char.IsLetter(c))
                sumBuilder.Append((c - 55).ToString(CultureInfo.InvariantCulture));
            else
                sumBuilder.Append(c);
        }
        string sum = sumBuilder.ToString();

        // ISO 13616-1 limits check digits to 02 through 98.
        int checkDigits = (ibanCleared[2] - '0') * 10 + (ibanCleared[3] - '0');
        if (checkDigits is < 2 or > 98)
            return false;

        int m = 0;
        for (int i = 0; i < (int)Math.Ceiling((sum.Length - 2) / 7d); i++)
        {
            int offset = (i == 0 ? 0 : 2);
            int start = i * 7 + offset;
#if NET5_0_OR_GREATER
            string n = string.Concat(i == 0 ? "" : m.ToString(CultureInfo.InvariantCulture), sum.AsSpan(start, Math.Min(9 - offset, sum.Length - start)));
#else
            string n = (i == 0 ? "" : m.ToString(CultureInfo.InvariantCulture)) + sum.Substring(start, Math.Min(9 - offset, sum.Length - start));
#endif
            if (!int.TryParse(n, NumberStyles.Any, CultureInfo.InvariantCulture, out m))
                break;
            m %= 97;
        }
        return m == 1;
    }

    /// <summary>
    /// Validates the structure and checksum of a QR IBAN.
    /// </summary>
    /// <param name="iban">The QR IBAN to validate.</param>
    /// <returns>True if the QR IBAN is valid; otherwise, false.</returns>
    internal static bool IsValidQRIban(string iban)
    {
        bool foundQrIid = false;
        try
        {
            string ibanCleared = iban.ToUpperInvariant().Replace(" ", "").Replace("-", "");
            int possibleQrIid = Convert.ToInt32(ibanCleared.Substring(4, 5), CultureInfo.InvariantCulture);
            foundQrIid = possibleQrIid >= 30000 && possibleQrIid <= 31999;
        }
        catch { }
        return IsValidIban(iban) && foundQrIid;
    }

    /// <summary>
    /// Validates the structure of a BIC.
    /// </summary>
    /// <param name="bic">The BIC to validate.</param>
    /// <returns>True if the BIC is valid; otherwise, false.</returns>
    private static bool IsValidBic(string bic)
        => Regex.IsMatch(bic.Replace(" ", ""), @"\A([a-zA-Z0-9]{4}[a-zA-Z]{2}[a-zA-Z0-9]{2}([a-zA-Z0-9]{3})?)\z");

    /// <summary>
    /// Validates the structure of a BIC with optional requirement check.
    /// </summary>
    /// <param name="bic">The BIC to validate.</param>
    /// <param name="required">Whether the BIC is required. If false, null/empty values are considered valid.</param>
    /// <returns>True if the BIC is valid; otherwise, false.</returns>
    private static bool IsValidBic(string? bic, bool required)
    {
        if (string.IsNullOrEmpty(bic))
            return !required;
        return IsValidBic(bic!);
    }

    /// <summary>
    /// Converts a string to a specified encoding.
    /// </summary>
    /// <param name="message">The string to convert.</param>
    /// <param name="encoding">The encoding to use.</param>
    /// <returns>The converted string.</returns>
    private static string ConvertStringToEncoding(string message, string encoding)
    {
        var iso = Encoding.GetEncoding(encoding);
        Encoding utf8 = Encoding.UTF8;
        byte[] utfBytes = utf8.GetBytes(message);
        byte[] isoBytes = Encoding.Convert(utf8, iso, utfBytes);
        return iso.GetString(isoBytes);
    }

    /// <summary>
    /// Escapes forbidden characters in a string.
    /// </summary>
    /// <param name="inp">The input string.</param>
    /// <param name="simple">Indicates whether to use a simple escape mode.</param>
    /// <returns>The escaped string.</returns>
    private static string EscapeInput(string inp, bool simple = false)
    {
        char[] forbiddenChars = { '\\', ';', ',', ':' };
        if (simple)
        {
            forbiddenChars = new char[1] { ':' };
        }
        foreach (char c in forbiddenChars)
        {
            inp = inp.Replace(c.ToString(), "\\" + c);
        }
        return inp;
    }



    /// <summary>
    /// Validates a string using the Mod10 checksum algorithm.
    /// </summary>
    /// <param name="digits">The string to validate.</param>
    /// <returns>True if the string is valid; otherwise, false.</returns>
    public static bool ChecksumMod10(string digits)
    {
        if (string.IsNullOrEmpty(digits) || digits.Length < 2)
            return false;
        int[] mods = new int[] { 0, 9, 4, 6, 8, 2, 7, 1, 3, 5 };

        int remainder = 0;
        for (int i = 0; i < digits.Length - 1; i++)
        {
            int num = Convert.ToInt32(digits[i]) - 48;
            remainder = mods[(num + remainder) % 10];
        }
        int checksum = (10 - remainder) % 10;
        return checksum == Convert.ToInt32(digits[digits.Length - 1]) - 48;
    }

    /// <summary>
    /// Checks if a string is in hexadecimal format.
    /// </summary>
    /// <param name="inp">The input string.</param>
    /// <returns>True if the string is in hexadecimal format; otherwise, false.</returns>
    private static bool isHexStyle(string inp)
        => Regex.IsMatch(inp, @"\A(?:0[xX])?[0-9a-fA-F]+\z");
}
