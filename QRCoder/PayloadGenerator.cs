#if NETSTANDARD1_3
using System.Reflection;
#endif

namespace QRCoder;

/// <summary>
/// Provides utility methods for generating QR code payloads.
/// </summary>
public static partial class PayloadGenerator
{
    /// <summary>
    /// Validates the structure and checksum of an IBAN.
    /// </summary>
    /// <param name="iban">The IBAN to validate.</param>
    /// <returns>True if the IBAN is valid; otherwise, false.</returns>
    internal static bool IsValidIban(string iban)
    {
        string ibanCleared = iban.Replace(" ", "").Replace("-", "");
        // Norway has the shortest registered IBAN (15 characters). ISO 13616 allows up to 34.
        if (!Regex.IsMatch(ibanCleared, @"\A[A-Za-z]{2}[0-9]{2}[A-Za-z0-9]{11,30}\z"))
            return false;

        // Process the account number first, then wrap around to the two-letter country code.
        int remainder = 0;
        for (int i = 4; i < ibanCleared.Length + 2; i++)
        {
            char c = char.ToUpperInvariant(ibanCleared[i % ibanCleared.Length]);
            // Letters are encoded as two digits from 10 (A) to 35 (Z).
            remainder = c >= 'A'
                ? (remainder * 100 + (c - 'A' + 10)) % 97
                : (remainder * 10 + (c - '0')) % 97;
        }

        // Append 00 to calculate the expected check digits.
        int checkDigits = (ibanCleared[2] - '0') * 10 + (ibanCleared[3] - '0');
        return checkDigits == 98 - (remainder * 100) % 97;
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
        => Regex.IsMatch(bic.Replace(" ", ""), @"\A[A-Za-z0-9]{4}[A-Za-z]{2}[A-Za-z0-9]{2}(?:[A-Za-z0-9]{3})?\z");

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
    private static bool IsHexStyle(string inp)
        => Regex.IsMatch(inp, @"\A(?:0[xX])?[0-9A-Fa-f]+\z");
}
