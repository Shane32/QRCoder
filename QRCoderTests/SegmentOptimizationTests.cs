using ZXing.Common;
using ZXing.QrCode.Internal;
using ECCLevel = QRCoder.QRCodeGenerator.ECCLevel;
using QrDecoder = ZXing.QrCode.Internal.Decoder;
using QrVersion = ZXing.QrCode.Internal.Version;

namespace QRCoderTests;

public class SegmentOptimizationTests
{
    private const int MODE_BITS = 4;
    private const string ALPHANUMERIC_CHARACTERS = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:";

    [Theory]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(26)]
    [InlineData(27)]
    public void generates_the_shortest_encoding_across_version_groups(int version)
    {
        string[] payloads =
        [
            string.Concat(Enumerable.Repeat("A" + new string('1', 14) + "a", 8)),
            "",
            "7",
            "42",
            "0123456789",
            "AZ$%*+-./: ",
            "lowercase@\u00E9",
            "aA1111",
            "A11111111a",
            "AB111111111111111CDabcd11111111A",
        ];

        QrVersion qrVersion = QrVersion.getVersionForNumber(version);
        foreach (string payload in payloads)
        {
            string context = $"Payload \"{payload}\" at version {version}-H";
            using QRCodeData qr = QRCodeGenerator.GenerateQrCode(payload, ECCLevel.H, requestedVersion: version);
            qr.Version.ShouldBe(version, context);

            DecoderResult decoded = new QrDecoder().decode(HelperFunctions.GetQrSymbol(qr), null);
            decoded.ShouldNotBeNull(context);
            decoded.Text.ShouldBe(payload, context);
            GetEncodedBitLength(decoded.RawBytes, qrVersion).ShouldBe(GetShortestBitLength(payload, qrVersion), context);
        }
    }

    private static int GetShortestBitLength(string payload, QrVersion version)
    {
        int numericHeader = MODE_BITS + Mode.NUMERIC.getCharacterCountBits(version);
        int alphanumericHeader = MODE_BITS + Mode.ALPHANUMERIC.getCharacterCountBits(version);
        int byteHeader = MODE_BITS + Mode.BYTE.getCharacterCountBits(version);
        int[] prefixBits = new int[payload.Length + 1];

        // Try every start position and valid mode for each prefix's final segment.
        // Each test payload fits all three character-count fields.
        for (int end = 1; end <= payload.Length; end++)
        {
            bool numeric = true;
            bool alphanumeric = true;
            int best = int.MaxValue;
            for (int start = end - 1; start >= 0; start--)
            {
                char c = payload[start];
                int count = end - start;
                numeric &= c is >= '0' and <= '9';
                alphanumeric &= ALPHANUMERIC_CHARACTERS.Contains(c);

                best = Math.Min(best, prefixBits[start] + byteHeader + count * 8);
                if (numeric)
                    best = Math.Min(best, prefixBits[start] + numericHeader + (count * 10 + 2) / 3);
                if (alphanumeric)
                    best = Math.Min(best, prefixBits[start] + alphanumericHeader + (count * 11 + 1) / 2);
            }

            prefixBits[end] = best;
        }

        return prefixBits[payload.Length];
    }

    private static int GetEncodedBitLength(byte[] dataCodewords, QrVersion version)
    {
        // The decoder provides the corrected data codewords in payload order.
        var bits = new BitSource(dataCodewords);
        int bitLength = 0;
        while (bits.available() >= MODE_BITS)
        {
            Mode mode = Mode.forBits(bits.readBits(MODE_BITS));
            if (mode == Mode.TERMINATOR)
                break;

            int count = bits.readBits(mode.getCharacterCountBits(version));
            int dataBits = mode.Bits switch
            {
                1 => (count / 3) * 10 + (count % 3 == 0 ? 0 : 1 + (count % 3) * 3),
                2 => (count / 2) * 11 + (count % 2) * 6,
                4 => count * 8,
                _ => throw new InvalidOperationException($"Unexpected segment mode {mode}."),
            };

            for (int remaining = dataBits; remaining > 0; remaining -= 32)
                bits.readBits(Math.Min(remaining, 32));

            bitLength = bits.ByteOffset * 8 + bits.BitOffset;
        }

        return bitLength;
    }
}
