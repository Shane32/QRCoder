#pragma warning disable CA5350 // Weak cryptography algorithm (SHA1).

using System.IO;
using QRCoder.Exceptions;
using ZXing.Common;
using ECCLevel = QRCoder.QRCodeGenerator.ECCLevel;
using QrDecoder = ZXing.QrCode.Internal.Decoder;
using RussiaPaymentOrder = QRCoder.PayloadGenerator.RussiaPaymentOrder;

namespace QRCoderTests;

public class QRGeneratorTests
{
    [Fact]
    public void validate_antilogtable()
    {
        string checkString = string.Empty;
        ReadOnlySpan<byte> gField = QRCodeGenerator.GaloisField._integerValueByAlphaExponent;
        gField.Length.ShouldBe(256);
        for (int i = 0; i < gField.Length; i++)
        {
            checkString += i + "," + gField[i] + ",:";
        }
        checkString.ShouldBe("0,1,:1,2,:2,4,:3,8,:4,16,:5,32,:6,64,:7,128,:8,29,:9,58,:10,116,:11,232,:12,205,:13,135,:14,19,:15,38,:16,76,:17,152,:18,45,:19,90,:20,180,:21,117,:22,234,:23,201,:24,143,:25,3,:26,6,:27,12,:28,24,:29,48,:30,96,:31,192,:32,157,:33,39,:34,78,:35,156,:36,37,:37,74,:38,148,:39,53,:40,106,:41,212,:42,181,:43,119,:44,238,:45,193,:46,159,:47,35,:48,70,:49,140,:50,5,:51,10,:52,20,:53,40,:54,80,:55,160,:56,93,:57,186,:58,105,:59,210,:60,185,:61,111,:62,222,:63,161,:64,95,:65,190,:66,97,:67,194,:68,153,:69,47,:70,94,:71,188,:72,101,:73,202,:74,137,:75,15,:76,30,:77,60,:78,120,:79,240,:80,253,:81,231,:82,211,:83,187,:84,107,:85,214,:86,177,:87,127,:88,254,:89,225,:90,223,:91,163,:92,91,:93,182,:94,113,:95,226,:96,217,:97,175,:98,67,:99,134,:100,17,:101,34,:102,68,:103,136,:104,13,:105,26,:106,52,:107,104,:108,208,:109,189,:110,103,:111,206,:112,129,:113,31,:114,62,:115,124,:116,248,:117,237,:118,199,:119,147,:120,59,:121,118,:122,236,:123,197,:124,151,:125,51,:126,102,:127,204,:128,133,:129,23,:130,46,:131,92,:132,184,:133,109,:134,218,:135,169,:136,79,:137,158,:138,33,:139,66,:140,132,:141,21,:142,42,:143,84,:144,168,:145,77,:146,154,:147,41,:148,82,:149,164,:150,85,:151,170,:152,73,:153,146,:154,57,:155,114,:156,228,:157,213,:158,183,:159,115,:160,230,:161,209,:162,191,:163,99,:164,198,:165,145,:166,63,:167,126,:168,252,:169,229,:170,215,:171,179,:172,123,:173,246,:174,241,:175,255,:176,227,:177,219,:178,171,:179,75,:180,150,:181,49,:182,98,:183,196,:184,149,:185,55,:186,110,:187,220,:188,165,:189,87,:190,174,:191,65,:192,130,:193,25,:194,50,:195,100,:196,200,:197,141,:198,7,:199,14,:200,28,:201,56,:202,112,:203,224,:204,221,:205,167,:206,83,:207,166,:208,81,:209,162,:210,89,:211,178,:212,121,:213,242,:214,249,:215,239,:216,195,:217,155,:218,43,:219,86,:220,172,:221,69,:222,138,:223,9,:224,18,:225,36,:226,72,:227,144,:228,61,:229,122,:230,244,:231,245,:232,247,:233,243,:234,251,:235,235,:236,203,:237,139,:238,11,:239,22,:240,44,:241,88,:242,176,:243,125,:244,250,:245,233,:246,207,:247,131,:248,27,:249,54,:250,108,:251,216,:252,173,:253,71,:254,142,:255,1,:");

        ReadOnlySpan<byte> gField2 = QRCodeGenerator.GaloisField._alphaExponentByIntegerValue;
        gField2.Length.ShouldBe(256);
        string checkString2 = string.Empty;
        for (int i = 0; i < gField2.Length; i++)
        {
            checkString2 += i + "," + gField2[i] + ",:";
        }
        checkString2.ShouldBe("0,0,:1,0,:2,1,:3,25,:4,2,:5,50,:6,26,:7,198,:8,3,:9,223,:10,51,:11,238,:12,27,:13,104,:14,199,:15,75,:16,4,:17,100,:18,224,:19,14,:20,52,:21,141,:22,239,:23,129,:24,28,:25,193,:26,105,:27,248,:28,200,:29,8,:30,76,:31,113,:32,5,:33,138,:34,101,:35,47,:36,225,:37,36,:38,15,:39,33,:40,53,:41,147,:42,142,:43,218,:44,240,:45,18,:46,130,:47,69,:48,29,:49,181,:50,194,:51,125,:52,106,:53,39,:54,249,:55,185,:56,201,:57,154,:58,9,:59,120,:60,77,:61,228,:62,114,:63,166,:64,6,:65,191,:66,139,:67,98,:68,102,:69,221,:70,48,:71,253,:72,226,:73,152,:74,37,:75,179,:76,16,:77,145,:78,34,:79,136,:80,54,:81,208,:82,148,:83,206,:84,143,:85,150,:86,219,:87,189,:88,241,:89,210,:90,19,:91,92,:92,131,:93,56,:94,70,:95,64,:96,30,:97,66,:98,182,:99,163,:100,195,:101,72,:102,126,:103,110,:104,107,:105,58,:106,40,:107,84,:108,250,:109,133,:110,186,:111,61,:112,202,:113,94,:114,155,:115,159,:116,10,:117,21,:118,121,:119,43,:120,78,:121,212,:122,229,:123,172,:124,115,:125,243,:126,167,:127,87,:128,7,:129,112,:130,192,:131,247,:132,140,:133,128,:134,99,:135,13,:136,103,:137,74,:138,222,:139,237,:140,49,:141,197,:142,254,:143,24,:144,227,:145,165,:146,153,:147,119,:148,38,:149,184,:150,180,:151,124,:152,17,:153,68,:154,146,:155,217,:156,35,:157,32,:158,137,:159,46,:160,55,:161,63,:162,209,:163,91,:164,149,:165,188,:166,207,:167,205,:168,144,:169,135,:170,151,:171,178,:172,220,:173,252,:174,190,:175,97,:176,242,:177,86,:178,211,:179,171,:180,20,:181,42,:182,93,:183,158,:184,132,:185,60,:186,57,:187,83,:188,71,:189,109,:190,65,:191,162,:192,31,:193,45,:194,67,:195,216,:196,183,:197,123,:198,164,:199,118,:200,196,:201,23,:202,73,:203,236,:204,127,:205,12,:206,111,:207,246,:208,108,:209,161,:210,59,:211,82,:212,41,:213,157,:214,85,:215,170,:216,251,:217,96,:218,134,:219,177,:220,187,:221,204,:222,62,:223,90,:224,203,:225,89,:226,95,:227,176,:228,156,:229,169,:230,160,:231,81,:232,11,:233,245,:234,22,:235,235,:236,122,:237,117,:238,44,:239,215,:240,79,:241,174,:242,213,:243,233,:244,230,:245,231,:246,173,:247,232,:248,116,:249,214,:250,244,:251,234,:252,168,:253,80,:254,88,:255,175,:");
    }

    [Fact]
    public void validate_generator_polynomial_coefficients()
    {
        // Dividing x^numEccWords by the monic generator yields its non-leading coefficients.
        var data = new QRCodeGenerator.DataBuffer(8);
        data.SetBit(7); // one data codeword with value 1

        for (int numEccWords = 1; numEccWords < 32; numEccWords++)
        {
            var expected = GaloisFieldPolynomial.CalculateGeneratorPolynomial(numEccWords);
            byte[] actual = new byte[numEccWords];

            QRCodeGenerator.CalculateECCWords(data, 0, data.Length, actual);

            for (int i = 0; i < actual.Length; i++)
            {
                byte expectedCoefficient = expected[expected.Degree - 1 - i];
                actual[i].ShouldBe(QRCodeGenerator.GaloisField.GetIntValFromAlphaExp(expectedCoefficient));
            }
        }
    }

    private readonly struct GaloisFieldPolynomial
    {
        public GaloisFieldPolynomial(int degree)
        {
            Coefficients = new byte[degree + 1];
        }

        private byte[] Coefficients { get; }

        public int Degree => Coefficients.Length - 1;

        public ref byte this[int index] => ref Coefficients[index];

        public static GaloisFieldPolynomial CalculateGeneratorPolynomial(int numEccWords)
        {
            var generatorPolynomial = new GaloisFieldPolynomial(1);
            var multiplierPolynomial = new GaloisFieldPolynomial(1);

            for (byte i = 1; i < numEccWords; i++)
            {
                multiplierPolynomial[0] = i;

                generatorPolynomial *= multiplierPolynomial;
            }

            return generatorPolynomial;
        }

        public static GaloisFieldPolynomial operator *(GaloisFieldPolynomial left, GaloisFieldPolynomial right)
        {
            var result = new GaloisFieldPolynomial(left.Degree + right.Degree);

            for (int i = 0; i < left.Coefficients.Length; i++)
            {
                for (int j = 0; j < right.Coefficients.Length; j++)
                {
                    result[i + j] ^= QRCodeGenerator.GaloisField._integerValueByAlphaExponent[ShrinkAlphaExp(left[i] + right[j])];
                }
            }

            for (int i = 0; i < result.Coefficients.Length; i++)
            {
                result[i] = QRCodeGenerator.GaloisField._alphaExponentByIntegerValue[result[i]];
            }

            return result;

            static byte ShrinkAlphaExp(int alphaExp)
                => (byte)(alphaExp + (alphaExp >>> 8));
        }
    }

    [Theory]
    [InlineData("54321", ECCLevel.Default, "ZfnO93tpy9jjaACKXue2VsACXxY", 11)] //verified
    [InlineData("3", ECCLevel.Default, "Zrp4VGjnF2nj/zQCqSz7g8x6OXg", 11)] // Micro QR mask IDs 1 and 3 tie at 85, so mask 1 wins.
    [InlineData("00000000", ECCLevel.M, "lEBc3nKaK0UpMfenT5FTX02Zgfg", 13)] //verified
    [InlineData("123456789", ECCLevel.L, "gCY4Cj1uLhI/0JjWG1F9kC4S1+I", 13)] //verified
    [InlineData("abcd56789012345", ECCLevel.L, "kqcKfCCdu1VTjjtsmK4iBav9FTs", 17)] //verified
    [InlineData("abc", ECCLevel.M, "334sxrtY5KkNZRGj1pBgb87/cFc", 15)] //reads fine, but unable to verify repeating pattern
    [InlineData("ééééééé", ECCLevel.M, "NqTHCU965WV99kVDiOqsPKYoXEI", 15)] // Seven Latin-1 bytes fill M3-M.
    [InlineData("ABCDEFGHIJKLMNOPQR", ECCLevel.M, "6wDTTApiAonkc6zZk451niMR06Y", 17)] // M4 with M - 18 chars for M4
    [InlineData("ABCDEFGHIJKLM", ECCLevel.Q, "RptOJSwvxUmQYoQXIPf9c1L4Ayc", 17)] // M4 with Q - 13 chars for M4
    public void validate_micro_qr_code(string input, ECCLevel eccLevel, string expectedHash, int expectedSize)
    {
        QRCodeData qrData = QRCodeGenerator.GenerateMicroQrCode(input, eccLevel);
        (qrData.ModuleMatrix.Count - 8).ShouldBe(expectedSize); // exclude padding
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        byte[] hash = System.Security.Cryptography.SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(result));
        string hashString = Convert.ToBase64String(hash);
        hashString.TrimEnd('=').ShouldBe(expectedHash);
    }

    [Theory]
    // version 1 numeric
    [InlineData("1", "KWw84nkWZLMh5LqAJ/4s/4mW/08", 21)]
    [InlineData("12", "+MdvzzZYQNF3d+6NuZGSmqmCmXY", 21)]
    [InlineData("123", "meNWffAoC6ozzXEdDpEjixvBAME", 21)]
    [InlineData("1234", "rOI2dmjilbVXsk4m2sJjAWybMto", 21)]
    [InlineData("12345", "gVrbNyJNTkLCoXhLA1g1vGUlQvI", 21)]
    [InlineData("123456", "TsdKS6PDgtq1b2stRT1C90DiGik", 21)]
    [InlineData("1234567", "pbpVWmVQPjeRSPk/8GIlAbtPPlY", 21)]
    [InlineData("12345678", "ng29QoMxhqMsygeU7t2Ic9RB2hk", 21)]
    [InlineData("123456789", "Xb/EHaUUUU+22a4Hm/2Sr+O1zv0", 21)]
    [InlineData("1234567890", "X0kmbmnqpAFjTuS0SQAEkphAaok", 21)]
    [InlineData("1234567890123456", "afOstf4rTgaLUaHL/Vb23vzjQFM", 21)]
    [InlineData("12345678901234567", "S0BOgmRblr9Bb6Lpkf62WfYIj58", 21)]
    // version 2 numeric
    [InlineData("123456789012345678", "qs5j+bBK3fdRgoQg1N00vUF7f0g", 25)]
    [InlineData("1234567890123456789012345678901234", "mu6wUZp+uXqXGyYFduQZt38Jbu0", 25)]
    // version 3 numeric
    [InlineData("12345678901234567890123456789012345", "AiWiTB6xreLc514aHw4StDsomvk", 29)]
    [InlineData("1234567890123456789012345678901234567890123456789012345678", "WNLD0ved5WdysFG1uqNBBV7ItKI", 29)]
    // version 4 numeric
    [InlineData("12345678901234567890123456789012345678901234567890123456789", "cV6Rijj6q3f/dUlDVOZD3DafrMM", 33)]

    // version 1 alphanumeric
    [InlineData("A", "YUpoycThbE3FwkkHaO6GYqe9V+c", 21)]
    [InlineData("AB", "UnUHZDgLdnYIy0iN31sguw2qbh8", 21)]
    [InlineData("ABC", "GVB3xcSMAawwOZlq0hiF9hqVldg", 21)]
    [InlineData("ABCD", "jATOwpwGVWpou3WtKiq4DX4jWkk", 21)]
    [InlineData("ABCDE", "m/LrK4iP22OW9RmC2r2dnDFd4wE", 21)]
    [InlineData("ABCDEF", "p8acVHkm3z751oh5yK4mBBRMUuE", 21)]
    [InlineData("ABCDEFG", "md1jFcZSqDmQ2KeFTwKJVFrfZko", 21)]
    [InlineData("ABCDEFGH", "XvL+fpHNqQQ2FHUCXraQw77DGns", 21)]
    [InlineData("ABCDEFGHI", "k+DTXI3yht473k9lvYLMdHf0V/0", 21)]
    [InlineData("ABCDEFGHIJ", "f9uful+85iSlJVJAFc5zEk04eMc", 21)]
    // version 2 alphanumeric
    [InlineData("ABCDEFGHIJK", "qiXut4Jz2zX8Tl9DSXxIo+bqjZY", 25)]
    [InlineData("ABCDEFGHIJKL", "wSpjZmpo9CEjlxlYF18xEa6BMYM", 25)]
    [InlineData("ABCDEFGHIJKLM", "utCYtAtJp+GdKS6y6A7jQuES6kA", 25)]
    [InlineData("ABCDEFGHIJKLMN", "jhzNewJNcC875mlYI31BkVgx0G0", 25)]
    [InlineData("ABCDEFGHIJKLMNO", "eWCSdyn3EH3uFDig1a0NUYZFlO0", 25)]
    [InlineData("ABCDEFGHIJKLMNOP", "glV9FE+UQPDkplgOXFhk3Ll29pI", 25)]
    [InlineData("ABCDEFGHIJKLMNOPQ", "Crlq92Pqiw8X9EIG6KFCvStNQuI", 25)]
    [InlineData("ABCDEFGHIJKLMNOPQR", "lIG8/YBsD0uK+Dop6QfvD7IFdAY", 25)]
    [InlineData("ABCDEFGHIJKLMNOPQRS", "rsDPSYotVP65kLAxP3fzbGqt6wc", 25)]
    [InlineData("ABCDEFGHIJKLMNOPQRST", "yOb1jCKlj3wqdczHEPRdWxafvNU", 25)]
    // version 3 alphanumeric
    [InlineData("ABCDEFGHIJKLMNOPQRSTU", "U4YNhfjgJbprsTurHs4E7Mi2sS8", 29)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUV", "s9WCvPzYhXrwzNoVbDocQtse1w8", 29)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVW", "6vZ9rDMy1GUVEcnL2ErJFOxqWI0", 29)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWX", "C9LlmjRV+TPDkR03MlgDvo/DP+U", 29)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXY", "+EtALGm0mrDrnZVW54WdXG612P0", 29)]
    // version 3 mixed alphanumeric and numeric
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZ789012345", "p6g2boxpOgIFCN2htd/BqlEh3Kg", 29)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZ7890123456", "yeSWa6Zl290KFazKU2Mdnzen7ak", 29)]

    // version 1 binary
    [InlineData("a", "zd6kApf0BQSE5W8fhCijkz6wzKA", 21)]
    [InlineData("ab", "mXAUC/dqcqqj6SzC+Us6NiYzzCM", 21)]
    [InlineData("abc", "6Y3HGyOFxhZUYINks/hzE2DjulM", 21)]
    [InlineData("abcd", "ssvlMmEub85t1d0R/aZG+Qgpa+0", 21)]
    [InlineData("abcde", "At93DjDyAtIkTCpOwD3p/lSqFz4", 21)]
    [InlineData("abcdef", "Q8BU1lCJJA/UesKGvszQTptskSk", 21)]
    [InlineData("abcdefg", "2AceZvcjIpEBCh5FIc1esXsaEY4", 21)]
    // version 2 binary
    [InlineData("abcdefgh", "kl8bx15B4ApauURa0nlD71NPk+I", 25)]
    [InlineData("abcdefghi", "v9rI0/2a8nYxM9MerzxSCwT6EKs", 25)]
    [InlineData("abcdefghij", "yE59+LfDLQCt2VXCuhnz9aFIoMk", 25)]
    [InlineData("abcdefghijk", "nVne+lyjPV5XDMKqa0+oNfxZTgI", 25)]
    [InlineData("abcdefghijkl", "QUeDHmjQDyHvbe5r8tViXxBcHv0", 25)]
    [InlineData("abcdefghijklm", "WtN1tTti8hV4vvH5vX6obIPdjpM", 25)]
    [InlineData("abcdefghijklmn", "AT5SPNUPL3wG0r4XXPBzSAK2sIE", 25)]
    // version 3 binary
    [InlineData("abcdefghijklmno", "N04AFOJlXQRjeXijWoy4rsBNZGg", 29)]
    [InlineData("abcdefghijklmnop", "a4tgwBApGX0+P4yiwR/wUtLAxQA", 29)]
    [InlineData("abcdefghijklmnopq", "MFLd+exCRrUZkqfw5UTqY2QZ1n0", 29)]
    [InlineData("abcdefghijklmnopqr", "aSYOJXfFAjxrtBWnBQqHWrC8Zv0", 29)]
    [InlineData("abcdefghijklmnopqrs", "K9Uic6+NO2rPy/Hfo4fEhXkUw2Q", 29)]
    [InlineData("abcdefghijklmnopqrst", "eKVJvIH8J1waEb3UHRdXYAWLezc", 29)]
    [InlineData("abcdefghijklmnopqrstu", "ylmFLWV1grM2MoTFpdngo05fdyI", 29)]
    [InlineData("abcdefghijklmnopqrstuv", "Z0IETxnf8x+pTU2nuj1hxg2G/pQ", 29)]
    [InlineData("abcdefghijklmnopqrstuvw", "oHzGRWtkI+a30AF5JILT6HON7Zc", 29)]
    [InlineData("abcdefghijklmnopqrstuvwx", "NRIoT6rGd3HWrBq4JhBWvbwYp9g", 29)]
    // version 4 binary
    [InlineData("abcdefghijklmnopqrstuvwxy", "RMSyMOBpdBYphJPkXR/xA/ekPoo", 33)]
    [InlineData("abcdefghijklmnopqrstuvwxyz", "BAMiY251UapecfI+v2C3cX2EBH4", 33)]
    // version 5 binary
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghi", "yV9Cd3xiW2HRzSIMq3eLTIrdqVQ", 37)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghij", "mV/R+gMAwN+lO8ByXhU5IyZp39Y", 37)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijk", "sIb5hBRamy+MIgaFakCCGnDM9yU", 37)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijkl", "2/PZLsxe4c/R/tStrn9pcB8EUOQ", 37)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklm", "KFReyVpr4rq5c+ELZBt/ZuhQkYM", 37)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmn", "IwlWmCnXp0FSr+WUp/igMuQKHQo", 37)]
    // version 7 binary
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefg", "bisFBjhANRxoF9JDCBSODvsSKqk", 45)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefgh", "MwRnhkqr5CM17xtcQycytd+d+Fs", 45)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghi", "PFlhVI0La4/qOweduCP2WfedoCQ", 45)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghij", "ZwMdK51id9A99IxefE01o5ZtkN4", 45)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghijk", "HM6MMwWDmJ0PTLLBWzIo7Q0YvmA", 45)]
    public void can_encode_various_strings_ecc_h(string input, string expectedHash, int expectedSize)
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode(input, ECCLevel.H);
        (qrData.ModuleMatrix.Count - 8).ShouldBe(expectedSize); // exclude padding
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        byte[] hash = System.Security.Cryptography.SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(result));
        string hashString = Convert.ToBase64String(hash);
        hashString.TrimEnd('=').ShouldBe(expectedHash);
    }

    [Theory]
    // Version 1
    [InlineData(17, ECCLevel.L, "iOaoY7YsHAYGNRn+Tpnt74IQoVw=", 21)]
    [InlineData(14, ECCLevel.M, "JV2XYoq8nt/lWipVkwvvSbNvFVQ=", 21)]
    [InlineData(11, ECCLevel.Q, "44vd54SCPFEevWN9PKC5swEpVmU=", 21)]
    [InlineData(7, ECCLevel.H, "FvR2FAU+4sltHMS969/Y1FAHZRA=", 21)]
    // Version 2
    [InlineData(32, ECCLevel.L, "vM4eIrKbner3NxjRznd6kZLbyck=", 25)]
    [InlineData(26, ECCLevel.M, "mesaTID5N92ar2fyElorp7zcSVg=", 25)]
    [InlineData(20, ECCLevel.Q, "mg1Z+VPVuxMoGwvgRzJrW4NHehA=", 25)]
    [InlineData(14, ECCLevel.H, "6T0I6Z9AmN9yNIvan82NQqAMATc=", 25)]
    // Version 3
    [InlineData(53, ECCLevel.L, "O8Wkal/iDmCnENBubqR0HXOo/RY=", 29)]
    [InlineData(42, ECCLevel.M, "NCjzwIm3l5urwU4EcFGK5DD1y9U=", 29)]
    [InlineData(32, ECCLevel.Q, "kR+4FNybKyAiGDLPDnzIslvjypQ=", 29)]
    [InlineData(24, ECCLevel.H, "ZamyoGRJG7mGMY6nzz8r3+q0z18=", 29)]
    // Version 4
    [InlineData(78, ECCLevel.L, "P3Dx7gDjD2L94wPyL23AO/z5+Yk=", 33)]
    [InlineData(62, ECCLevel.M, "wDUcQmVTCcTx6sStDlPG4Wsn5FU=", 33)]
    [InlineData(46, ECCLevel.Q, "3mYP2cHqQysy93UC4NGUnNwfj10=", 33)]
    [InlineData(34, ECCLevel.H, "5ovh+NFiGh6soAuNNTWqxenM8cw=", 33)]
    // Version 5
    [InlineData(106, ECCLevel.L, "0vZswNhwdcCcj2GpwucfkcnlG/M=", 37)]
    [InlineData(84, ECCLevel.M, "AWlV4NsbRtkmH2/vfBxTahIiG7U=", 37)]
    [InlineData(60, ECCLevel.Q, "8w35kxFqvcMajba9IvRhjbOn0Js=", 37)]
    [InlineData(44, ECCLevel.H, "+d0gLH3v9FG+w/hhv+zDm2Y3IVw=", 37)]
    // Version 6
    [InlineData(134, ECCLevel.L, "CNyyNDIylrMi97DwuNh6JAgHlw8=", 41)]
    [InlineData(106, ECCLevel.M, "z4LUkv75O26FLaVo823TMLv9Owg=", 41)]
    [InlineData(74, ECCLevel.Q, "NgCKIxbeuSt24C9M067nDGopKgU=", 41)]
    [InlineData(58, ECCLevel.H, "Bzp923oooHYWoQfETFENmb5wup0=", 41)]
    // Version 7
    [InlineData(154, ECCLevel.L, "ftMeEbWj6D0lyOBVsAnTCq0UV0s=", 45)]
    [InlineData(122, ECCLevel.M, "zif9uHXnPgo+OeIN95xU3iqcexk=", 45)]
    [InlineData(86, ECCLevel.Q, "wApf2GzMYIQlYw4ws3k6Wi1DqMU=", 45)]
    [InlineData(64, ECCLevel.H, "i8llCv2L4dwlW5E8+mswsAa+Zo4=", 45)]
    // Version 8
    [InlineData(192, ECCLevel.L, "DSph/W1Nq2VAKFxgRq0VeqTP54g=", 49)]
    [InlineData(152, ECCLevel.M, "j06phyT/k6pXqf935BuaMxUjckk=", 49)]
    [InlineData(108, ECCLevel.Q, "RufVav4xUUuL/K5ELnH3/qUrEf8=", 49)]
    [InlineData(84, ECCLevel.H, "oG538pE6ac81I2of3LzIHQ6+Dxg=", 49)]
    // Version 9
    [InlineData(230, ECCLevel.L, "LBs30yL9Rec1qFdPwKz4nBrDraY=", 53)]
    [InlineData(180, ECCLevel.M, "c0DN8hFoX6SEkVKr/yVA79SZE4g=", 53)]
    [InlineData(130, ECCLevel.Q, "XdZ3zNyz14Sq0fv9KjonZK7ok04=", 53)]
    [InlineData(98, ECCLevel.H, "9NE1egSXCdGY8AiY4LhHM6sO/jA=", 53)]
    // Version 10
    [InlineData(271, ECCLevel.L, "gyox9Nk2DCPzVeL2E1V/P5XsuNY=", 57)]
    [InlineData(213, ECCLevel.M, "iqS7CNYuwZpw47/SnM8JAcWkhCE=", 57)]
    [InlineData(151, ECCLevel.Q, "vVdh2R+yWmSeDc7iCKonTTcs4ok=", 57)]
    [InlineData(119, ECCLevel.H, "n79CbR/JZZC30sDIDjdFAgurzR4=", 57)]
    // Version 11
    [InlineData(321, ECCLevel.L, "R77LLVhO+/YE8WKmn3CV9f/I9ZY=", 61)]
    [InlineData(251, ECCLevel.M, "l/IFWD6Pkm1TZHFc4ZuFLWDrfdc=", 61)]
    [InlineData(177, ECCLevel.Q, "SxVElF8qBWe0oXXGn57CoI6iglo=", 61)]
    [InlineData(137, ECCLevel.H, "GrHJ2EiDMJ/cXpjcITvypJZZGrY=", 61)]
    // Version 12
    [InlineData(367, ECCLevel.L, "rCv4hIrv0obcHALDSvzN/5zwCfg=", 65)]
    [InlineData(287, ECCLevel.M, "mBC3lYhpNuCa2TbD/h+F6gFH8f4=", 65)]
    [InlineData(203, ECCLevel.Q, "2Gpr+HihG8dDshcf96n2lNopsiM=", 65)]
    [InlineData(155, ECCLevel.H, "eMjatzihLLJH1KZ56GAmaXyf/os=", 65)]
    // Version 13
    [InlineData(425, ECCLevel.L, "mmPOWpjyRZWVC+JRJFDpufEqbUk=", 69)]
    [InlineData(331, ECCLevel.M, "nujBdyCZyO4HoHL4uLYIucd/MA4=", 69)]
    [InlineData(241, ECCLevel.Q, "IT+VAECAcwuZqJdQft5fWo/UTMs=", 69)]
    [InlineData(177, ECCLevel.H, "7JczSXSWYg5XXPhdqLx4Lb411lU=", 69)]
    // Version 14
    [InlineData(458, ECCLevel.L, "a/hMcMmEajVBC3kj8ILzRdGR4t0=", 73)]
    [InlineData(362, ECCLevel.M, "M7D1Cm0FeVbNeiZd+yUPp/8lDfU=", 73)]
    [InlineData(258, ECCLevel.Q, "KAnpA9g4esUdsXHLBpIVvbJ/Dsw=", 73)]
    [InlineData(194, ECCLevel.H, "gs48PFtIXdBTsNB5CIDK4IopcMU=", 73)]
    // Version 15
    [InlineData(520, ECCLevel.L, "L1/Q9lMcmGeNwY4RbBTfFKk2CAQ=", 77)]
    [InlineData(412, ECCLevel.M, "7Z4o8qbi+HXAh5wSBlg/KO8VWl8=", 77)]
    [InlineData(292, ECCLevel.Q, "v52Vt1lJpaEOWkfIsmRMeF2VkZ4=", 77)]
    [InlineData(220, ECCLevel.H, "0c8GsO3CIWhcJYcQDE92+l+w7rQ=", 77)]
    // Version 16
    [InlineData(586, ECCLevel.L, "M66FY6iMOawr2JoEInl0KBKQ1nI=", 81)]
    [InlineData(450, ECCLevel.M, "5u8qfYfrBGxzyesU/xepVqwaWWw=", 81)]
    [InlineData(322, ECCLevel.Q, "QnNtWtlQDmt6cu535YqceOZAyVY=", 81)]
    [InlineData(250, ECCLevel.H, "w2O4eKcEL43ibEH/dDzbNqGDFaM=", 81)]
    // Version 17
    [InlineData(644, ECCLevel.L, "7uG763m0mGPJdY9nwquzdiR4Yu8=", 85)]
    [InlineData(504, ECCLevel.M, "FJuxPTwkgTFHIiFOKfdMMjins2Y=", 85)]
    [InlineData(364, ECCLevel.Q, "JPuf2oD8xEeJSY/bhIO7VCbDxfI=", 85)]
    [InlineData(280, ECCLevel.H, "iepqbSMD9KO0jdaBHdDD3CN/ELA=", 85)]
    // Version 18
    [InlineData(718, ECCLevel.L, "tg9fRcelrfpz1muMC3bp9Rd+d+Q=", 89)]
    [InlineData(560, ECCLevel.M, "ZiJ3ALPxKefddqcbFsaLVtaqu4M=", 89)]
    [InlineData(394, ECCLevel.Q, "TetEWsqYm2DnePzsBN2n2TZI1qw=", 89)]
    [InlineData(310, ECCLevel.H, "g3SqiNtegQKKWz0fphMJNbMnauI=", 89)]
    // Version 19
    [InlineData(792, ECCLevel.L, "G3wlYoJhuxgOMAhwlBSlenIPzQE=", 93)]
    [InlineData(624, ECCLevel.M, "zlQfupN9mxSqabm5IH0Au5UltHA=", 93)]
    [InlineData(442, ECCLevel.Q, "ZTqF6EL1yCtaRxB2/fwuOUQVyDo=", 93)]
    [InlineData(338, ECCLevel.H, "R2zVkSuv/xkSn5tz4RW/8z1Tu+U=", 93)]
    // Version 20
    [InlineData(858, ECCLevel.L, "picn/dsww2hy+2gWQCFJfWRryvM=", 97)]
    [InlineData(666, ECCLevel.M, "65jjl86TbBbuzJk6n42DYMGWVtI=", 97)]
    [InlineData(482, ECCLevel.Q, "78k1kZhh228wPC1HNLuHR2E2rXI=", 97)]
    [InlineData(382, ECCLevel.H, "cjCcbhd7GuNpePeTVeEXS11ZrXk=", 97)]
    // Version 21
    [InlineData(929, ECCLevel.L, "88t3Y6RQA+g+6r8mp9RUuMkZGP0=", 101)]
    [InlineData(711, ECCLevel.M, "Xlq1Xfk881mzrCO+Iu8kK8brGBg=", 101)]
    [InlineData(509, ECCLevel.Q, "KkN2utAu40CZuKCUN0jLWJ+Vd6o=", 101)]
    [InlineData(403, ECCLevel.H, "L44GKy1dAMakEhA4UO3rZscrjys=", 101)]
    // Version 22
    [InlineData(1003, ECCLevel.L, "QN5/o8D8VuuH8hDP+DIItgKwPb0=", 105)]
    [InlineData(779, ECCLevel.M, "K6ss7doERSJbYd2EAWWgB8q/tjQ=", 105)]
    [InlineData(565, ECCLevel.Q, "uO4I8RZ1QBgOdlV36LGFCHeNOzk=", 105)]
    [InlineData(439, ECCLevel.H, "wdAxJat/xdz5D/A53Twe7LijnHg=", 105)]
    // Version 23
    [InlineData(1091, ECCLevel.L, "ZIkAmmyIUotcDSfA4APqqBrb1WY=", 109)]
    [InlineData(857, ECCLevel.M, "7h/MVR1ognfK4SVDRmfgyy7UJVA=", 109)]
    [InlineData(611, ECCLevel.Q, "NYW8AFfV48ojWSAiZjnMYR98o78=", 109)]
    [InlineData(461, ECCLevel.H, "7rQgH3LE/YyOjpqH3XficevFSaU=", 109)]
    // Version 24
    [InlineData(1171, ECCLevel.L, "0pNvS9HfwsAOLG6/U1PXKMyoc6I=", 113)]
    [InlineData(911, ECCLevel.M, "555aDmkhsRGE2li1z81j6mVMh7s=", 113)]
    [InlineData(661, ECCLevel.Q, "UJQmA6QoWlN3r8BEF+zIFvWsoJ4=", 113)]
    [InlineData(511, ECCLevel.H, "emTvRmvoSWFRHLljWXOzvUjpLX0=", 113)]
    // Version 25
    [InlineData(1273, ECCLevel.L, "vf+HWAPl5vJXIKHrZCPHjAInuo4=", 117)]
    [InlineData(997, ECCLevel.M, "v+H4HXOL3tO5/QIsK1IYPGu+zA0=", 117)]
    [InlineData(715, ECCLevel.Q, "rc+LXSs8ILA84TabFJ5b45gX0n8=", 117)]
    [InlineData(535, ECCLevel.H, "ZidXJ+kT23SwS9+xbLZ755ATt4g=", 117)]
    // Version 26
    [InlineData(1367, ECCLevel.L, "QPNW+iYKQdJClPaZsuTUju6dsQE=", 121)]
    [InlineData(1059, ECCLevel.M, "NLTDTTGBmvzR6TOUSxTF/EY4oLI=", 121)]
    [InlineData(751, ECCLevel.Q, "MoOh9EA/7kESiuzy6YHJWcjujMM=", 121)]
    [InlineData(593, ECCLevel.H, "16reau4y5ukinTo0YfM1ToP+/nE=", 121)]
    // Version 27
    [InlineData(1465, ECCLevel.L, "NeSmv01ZOFMeRCxIu6AshMdonOM=", 125)]
    [InlineData(1125, ECCLevel.M, "4xKzxZ7KvzpFAlFmEXYXDHuKh2A=", 125)]
    [InlineData(805, ECCLevel.Q, "LWbwDKIZKwqnfJQncZM+SXJ2qmg=", 125)]
    [InlineData(625, ECCLevel.H, "ks+3sSJU4VFavu6ILO7zFVQZVqc=", 125)]
    // Version 28
    [InlineData(1528, ECCLevel.L, "h64k62PMqcq+hpKSUEFbfNwOlxY=", 129)]
    [InlineData(1190, ECCLevel.M, "H8mNI2+l1xp6LAJKc54t6BcTgXE=", 129)]
    [InlineData(868, ECCLevel.Q, "s+IrQoE960X/7R6mFQyw6w3d0C4=", 129)]
    [InlineData(658, ECCLevel.H, "ugGZT7++E0kKqEi1lOwpgGIuilU=", 129)]
    // Version 29
    [InlineData(1628, ECCLevel.L, "ZJ2nILLA7z8tcMK/NUayp0gd+Ws=", 133)]
    [InlineData(1264, ECCLevel.M, "oVnYNf73ATNLaLNV+Kcsk/kkJ5g=", 133)]
    [InlineData(908, ECCLevel.Q, "G/4ZQB/lgaaP8cfzy6tyQkA4LCk=", 133)]
    [InlineData(698, ECCLevel.H, "snR+O40DDNFn6tGio9X3Qx7Yj6I=", 133)]
    // Version 30
    [InlineData(1732, ECCLevel.L, "QnOSXQy6rgnX3mOEFilBMYagxd4=", 137)]
    [InlineData(1370, ECCLevel.M, "JV+jGwxg94rTaQB1pYEbyznyBg4=", 137)]
    [InlineData(982, ECCLevel.Q, "nI2Xd3XP9ozg+YUns5VN1JvyLqg=", 137)]
    [InlineData(742, ECCLevel.H, "YZKS3IH1kVNvndDJHxQGdRk6WNY=", 137)]
    // Version 31
    [InlineData(1840, ECCLevel.L, "jjvNCmxgZzQnl0gtfx8AXGDzr64=", 141)]
    [InlineData(1452, ECCLevel.M, "8P5rLwbI3czsK65jSnWYHK540ps=", 141)]
    [InlineData(1030, ECCLevel.Q, "Z/+XPRRYe4AL90fdeD2pd9BtEJo=", 141)]
    [InlineData(790, ECCLevel.H, "cauLAUrqzrUlDce6QvLc0QDVb8o=", 141)]
    // Version 32
    [InlineData(1952, ECCLevel.L, "heo6yDq1jE3lrJBGQRWFq6Yxw4Y=", 145)]
    [InlineData(1538, ECCLevel.M, "Owl+uFMlPWFUDa14YKPHl6Iz2rw=", 145)]
    [InlineData(1112, ECCLevel.Q, "iH25k4mUj1LZFfH9RlRU7w1mvgU=", 145)]
    [InlineData(842, ECCLevel.H, "u6fkuEiZbHyROePmzV22/fi4BUQ=", 145)]
    // Version 33
    [InlineData(2068, ECCLevel.L, "d9ATU4zloW1TWbDyFUQRnstXX80=", 149)]
    [InlineData(1628, ECCLevel.M, "jJxIdcbC4JK6ilHF3tCLUN2z12Q=", 149)]
    [InlineData(1168, ECCLevel.Q, "ODr9TeLZGwhJOkKiFTNfzxGeD5E=", 149)]
    [InlineData(898, ECCLevel.H, "FxTOLRMB5YQw1y4Z2mxTOv+5p3g=", 149)]
    // Version 34
    [InlineData(2188, ECCLevel.L, "hOS3RBFGQAIBqVxI1dJD3DMbPiM=", 153)]
    [InlineData(1722, ECCLevel.M, "6ljLKSekU2f3IZSVYt2SmkCwxcQ=", 153)]
    [InlineData(1228, ECCLevel.Q, "CMPPw3e2cUtxuPp6vyW4FLgltdg=", 153)]
    [InlineData(958, ECCLevel.H, "ZHTja2LTLTgrd9Ha0awn5HiB9Pk=", 153)]
    // Version 35
    [InlineData(2303, ECCLevel.L, "pmSX3DjwSMpia+KAM+MYi+jAyN4=", 157)]
    [InlineData(1809, ECCLevel.M, "Uk6fudf3ij96QeYbDKMqyuC7ccY=", 157)]
    [InlineData(1283, ECCLevel.Q, "Sss6YeZZjl/eA019B0vHOMAivG0=", 157)]
    [InlineData(983, ECCLevel.H, "NXJCn5THFStoGeJdQ3gqVfpSQic=", 157)]
    // Version 36
    [InlineData(2431, ECCLevel.L, "3aSKsgEZlsJ6PisZN9f55NPecHg=", 161)]
    [InlineData(1911, ECCLevel.M, "OmKYn++0akH80oMbs/CAUCoHFsY=", 161)]
    [InlineData(1351, ECCLevel.Q, "WWyI18sPU1e4z7/D6/tND0oJhps=", 161)]
    [InlineData(1051, ECCLevel.H, "m38wtnevvqtYxDfS4dM7xDMaI/M=", 161)]
    // Version 37
    [InlineData(2563, ECCLevel.L, "YV6EWRw9/HGfVO0COUoQ94uGRRg=", 165)]
    [InlineData(1989, ECCLevel.M, "/KjlKPlECYqj/pX/Dz3wl9lLKsE=", 165)]
    [InlineData(1423, ECCLevel.Q, "mI+9aaDdXQHxir65csXwE487Zvg=", 165)]
    [InlineData(1093, ECCLevel.H, "f+oGwtL745K4S3x25qNBY8XCGyA=", 165)]
    // Version 38
    [InlineData(2699, ECCLevel.L, "jFAE8Cw77UN/uf8rndzymM7Idwc=", 169)]
    [InlineData(2099, ECCLevel.M, "roNsVHUcMngjE4/GyJop++9eeRs=", 169)]
    [InlineData(1499, ECCLevel.Q, "G2/TnwE1HSnoTytk0mr4552oIos=", 169)]
    [InlineData(1139, ECCLevel.H, "fou4BP/tpD9oxj7KeXyzZ6Fo+xc=", 169)]
    // Version 39
    [InlineData(2809, ECCLevel.L, "IZ2L6FrpTQdjqls020r8YEWiFU8=", 173)]
    [InlineData(2213, ECCLevel.M, "iybO3rmtGmgVRcOYkDnfrH7Scpo=", 173)]
    [InlineData(1579, ECCLevel.Q, "O8jQuoPVybJuJy9ULv/xfJKA29Y=", 173)]
    [InlineData(1219, ECCLevel.H, "FD2FN7bSh8ispau30YQRyNN5LL0=", 173)]
    // Version 40
    [InlineData(2953, ECCLevel.L, "a+80y4pPAhCywuraFrnMSTFRRmo=", 177)]
    [InlineData(2331, ECCLevel.M, "jLKuYZ7beIij+5j9Ko6GRxZVzaA=", 177)]
    [InlineData(1663, ECCLevel.Q, "G1vhiI8anCkTOgeQPQAVH3xcSk8=", 177)]
    [InlineData(1273, ECCLevel.H, "A0HAgMWn4TvnFfSnnEhQ0cVXcNU=", 177)]
    public void can_encode_various_strings_various_ecc(int inputChars, ECCLevel eccLevel, string expectedHash, int expectedSize)
    {
        string input = new string('a', inputChars);
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode(input, eccLevel);
        (qrData.ModuleMatrix.Count - 8).ShouldBe(expectedSize); // exclude padding
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        byte[] hash = System.Security.Cryptography.SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(result));
        string hashString = Convert.ToBase64String(hash);
        hashString.ShouldBe(expectedHash);
    }

    [Fact]
    public void validate_alphanumencdict()
    {
        // Get the _map
        ReadOnlySpan<byte> mapBytes = QRCodeGenerator.AlphanumericEncoder._map;

        // Create a dictionary from the byte array (char -> int mapping, excluding 255)
        var charToIntDict = new Dictionary<char, int>();
        for (int i = 0; i < mapBytes.Length; i++)
        {
            if (mapBytes[i] != 255)
            {
                charToIntDict[(char)i] = mapBytes[i];
            }
        }

        // Verify CanEncode for all possible char values (0-65535)
        for (int i = 0; i < 65536; i++)
        {
            char c = (char)i;
            bool canEncode = QRCodeGenerator.AlphanumericEncoder.CanEncode(c);
            bool shouldEncode = charToIntDict.ContainsKey(c);

            canEncode.ShouldBe(shouldEncode, $"CanEncode mismatch for char '{c}' (code {i})");
        }

        // Assemble the string as before and validate
        string checkString = string.Empty;
        foreach (KeyValuePair<char, int> kvp in charToIntDict.OrderBy(x => x.Value))
        {
            checkString += $"{kvp.Key},{kvp.Value}:";
        }
        checkString.ShouldBe("0,0:1,1:2,2:3,3:4,4:5,5:6,6:7,7:8,8:9,9:A,10:B,11:C,12:D,13:E,14:F,15:G,16:H,17:I,18:J,19:K,20:L,21:M,22:N,23:O,24:P,25:Q,26:R,27:S,28:T,29:U,30:V,31:W,32:X,33:Y,34:Z,35: ,36:$,37:%,38:*,39:+,40:-,41:.,42:/,43::,44:");
    }

    [Fact]
    public void can_recognize_enconding_numeric()
    {
        int result = (int)QRCodeGenerator.GetEncodingFromPlaintext("0123456789", false);

        result.ShouldBe(1);
    }


    [Fact]
    public void can_recognize_enconding_alphanumeric()
    {
        int result = (int)QRCodeGenerator.GetEncodingFromPlaintext("0123456789ABC", false);

        result.ShouldBe(2);
    }


    [Fact]
    public void can_recognize_enconding_forced_bytemode()
    {
        int result = (int)QRCodeGenerator.GetEncodingFromPlaintext("0123456789", true);

        result.ShouldBe(4);
    }


    [Fact]
    public void can_recognize_enconding_byte()
    {
        int result = (int)QRCodeGenerator.GetEncodingFromPlaintext("0123456789äöüß", false);

        result.ShouldBe(4);
    }

    [Fact]
    public void can_encode_numeric()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("123", ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111011111011111110000000010000010010100100000100000000101110100110001011101000000001011101001110010111010000000010111010001010101110100000000100000100001101000001000000001111111010101011111110000000000000000111110000000000000000110110100110101000001000000001110110000001010101100000000000110111100001101110000000000101111010011000001111000000000011101111100010011010000000000000000111110010101100000000111111100010111110001000000001000001000011101110010000000010111010101110110110100000000101110101011100011100000000001011101001100010001110000000010000010101001101010100000000111111101101000001110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_numeric_2()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("1234567", ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111011111011111110000000010000010010100100000100000000101110100110001011101000000001011101001110010111010000000010111010001010101110100000000100000100001101000001000000001111111010101011111110000000000000000111110000000000000000110110100110101000001000000000100000000101010111100000000010110110100001101000000000000101110001101000001111000000001110111111000010010010000000000000000100110010011100000000111111100100111111101000000001000001000111101110110000000010111010110110110110100000000101110101101100011100000000001011101000100010011110000000010000010100001101010100000000111111101111000000110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_numeric_3()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("12345678901", ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111010111011111110000000010000010001100100000100000000101110101101001011101000000001011101011001010111010000000010111010100100101110100000000100000100111101000001000000001111111010101011111110000000000000000000110000000000000000111100101111110011101000000001110010101011110011110000000010011010000100000010000000000010010010111001110001000000000101101011001001000100000000000000000111100100100100000000111111100111100101101000000001000001001100001101010000000010111010001011111000100000000101110101011001011010000000001011101011001011011000000000010000010111001001101100000000111111101000010010010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_alphanumeric()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("123ABC", ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111010111011111110000000010000010001100100000100000000101110101101001011101000000001011101011001010111010000000010111010100100101110100000000100000100111101000001000000001111111010101011111110000000000000000000110000000000000000111100101111110011101000000000111100010011110001110000000000100010100100000001000000000011110011111001110011000000001111101110101001000000000000000000000111100100100100000000111111100001100100110000000001000001000100001111110000000010111010010011111010100000000101110101111001011110000000001011101010101011000000000000010000010111001000010000000000111111101010010010010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_byte_long()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("https://github.com/Shane32/QRCoder/blob/f89aa90081f369983a9ba114e49cc6ebf0b2a7b1/QRCoder/Framework4.0Methods/Stream4Methods.cs", ECCLevel.H);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000011111110111011110011001011001111110100001111110001011011111110000000010000010100110100001000000101000011110000111111001011010000010000000010111010111101110010100000011111010001101111101110111010111010000000010111010011000001001010001010111110101001011000010101010111010000000010111010010010100000010111111111110111100111110111110010111010000000010000010101101111011000001111000111010110101111011100010000010000000011111110101010101010101010101010101010101010101010101011111110000000000000000111101010100111001111000101000000100010001010000000000000000000111010110101000110101000101111110110110001001111011111001110000000000010000110011101010010010100001010100101100100010010110001000000000010101111110100010001000110001000001000011010011111111001111110000000000000000010001011101010110001111111001100110111001010011100010000000000100011110110110010110101011001111001011101010111100110011110000000000010100111000110101110011010111100111011110110101000111101100000000011001111110001100000000100111110001111000001001100101000001110000000010111101011110000000010010001110111000001000111000001010100010000000001111011000010001111111101100110011111111011000110111111011010000000010101000011010011011000011101001001000110111110111000011010100000000000111011100011011110110111001101101110010000001100111101010110000000010100000111100001011000111111011011000111110110001001011110100000000001010110011101010101001111011101100111011111001010001001001010000000000000101111001011101111110110000010000001111000111000110010000000000001001111001000111100111001110011111001001100011010110000100110000000010110101011011000101000101000011110001010010101001100100010000000000000000011001000001111000110110100000110010111001111010101101010000000000001100010101111011011001101111101001001010000111001110110000000000001011011011010110100000010111100001100000101000000111011110010000000001101100000010111011001010011100100110110010100100001100100010000000011101111110001001000011001111111101110001111000011011111111110000000011101000101001110011011101011000100111100011100110011000100000000000010001010100100000010111100111010110100110100001001001010100110000000011111000100011010000010110111000111101011110100100011000100010000000011011111110011000110110000001111101100001111010010011111101110000000001010101001000011110111110101010011101100111100001011111001100000000011010111110111000010100100001101000011110001101111111111011010000000000000000100110010011101011101001101111010011011010001000010000000000010100110111001000010100011110011010000101100010111111100001110000000001110100011110001111010101000100101111011111000001011111000000000000001100111100001001010100101111100110101101000011010111010000110000000001011100001110010110101011111011100100111010101000001100000000000000011001110000011111001111001000000110100000001011111010010111010000000011100001100011100011001100100110101110111111101101001110010100000000000100110100100000110000100100110001110101001110101011010101010000000000101100010101110101110111101101111010101010101101100110010010000000000001010001100111001111111100011001100100100001011111111110010000000011110000101001111010010101001011101110010111110101010010001000000000000010010100001011100111111111111100110000100011010110110111010000000011100000111111100101001011010010101001001010101011001100000000000000011110111111100000101010110101000111110110101001100110011111010000000011001100110010000100110010100000001101101011100000011000011000000000000111110110001011010010100000010111011011001000101111011010110000000011101001111111010110001001000111111001111011001101000000000110000000011110010010100111111101010101111100010000111001110011111101010000000000000000100100001011110000101000111100001011000110011000100100000000011111110000011111010110111011010100110101110011111101010100110000000010000010011011000101110101001000110100011001111000001000110110000000010111010101001000000000101101111100111100110000110111111101000000000010111010110001111001110110110000111100111011100010011011110010000000010111010100101010100001111011100001110010100011001100000011010000000010000010000100100101000100000010001001011001111000001010000010000000011111110001100100110010101000111001011000110010111001000111110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_byte_mixed_mode()
    {
        var gen = new QRCodeGenerator();
        // create QR code with these data segments
        // 1. Alphanumeric: "HTTPS://GITHUB.COM/S"
        // 2. Byte:         "hane32/QRCoder/commit"
        // 3. Alphanumeric: "/F7C9426ECBB"
        // 4. Byte:         "a"
        // 5. Numeric:      "8614681"
        // 6. Alphanumeric: "C954CEAA50113C26555C7"
        QRCodeData qrData = gen.CreateQrCode("HTTPS://GITHUB.COM/Shane32/QRCoder/commit/F7C9426ECBBa8614681C954CEAA50113C26555C7", ECCLevel.L);
        qrData.Version.ShouldBe(4); // without mixed mode it would be version 5
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111010000010001111001011111110000000010000010100110010001101110100000100000000101110101100100011111011101011101000000001011101011101110110000100010111010000000010111010011011100011110100101110100000000100000101110011100001111001000001000000001111111010101010101010101011111110000000000000000001101001100111110000000000000000110011100010100101001011100101111000000000011000110000110110100010100110000000000011101110111000000011010101110000000000000010001000100101110001001010110101000000000110101010010110101001111110011010000000010001101011011101001110001101011100000000101011111011101111001101011101110000000001011100001110110110011100000101100000000010001110110011000011111111110000100000000010001000110011100110101110100110000000001001111101100100111111010110011100000000011110000111010001011000001000110100000000010010111011110100110111100010010000000001000000110001010001001010111111100000000000101111101100111111010011111000100000000001101010111000011001001100010010000000001111111010010010100011001111111110000000000000000110111000011110010001110000000000111111100101000111000101101010000000000001000001011100001010010001000100010000000010111010100101101101110011111011000000000101110100110001011011100010001111000000001011101001101110011101000010101000000000010000010110100010111110111000110100000000111111101010100011001101110101011000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
        var asciiRenderer = new AsciiQRCode(qrData);
        string asciiArt = asciiRenderer.GetGraphic(1);
        asciiArt.ShouldMatchApproved(x => x.NoDiff());
    }

    [Theory]
    [InlineData(7, -1, 8)]
    [InlineData(8, -1, 9)]
    [InlineData(8, 9, 9)]
    [InlineData(8, 10, 10)]
    public void can_encode_mixed_mode_payload_across_version_groups(int repetitions, int requestedVersion, int expectedVersion)
    {
        string payload = string.Concat(Enumerable.Repeat("A" + new string('1', 14) + "a", repetitions));
        QRCodeData qr = QRCodeGenerator.GenerateQrCode(payload, ECCLevel.H, requestedVersion: requestedVersion);
        qr.Version.ShouldBe(expectedVersion);

        DecoderResult decoded = new ZXing.QrCode.Internal.Decoder().decode(HelperFunctions.GetQrSymbol(qr), null);
        decoded.ShouldNotBeNull();
        decoded.Text.ShouldBe(payload);
        decoded.ECLevel.ShouldBe("H");
    }

    [Fact]
    public void mixed_mode_payload_throws_when_requested_version_is_too_small()
    {
        string payload = string.Concat(Enumerable.Repeat("A" + new string('1', 14) + "a", 8));
        Should.Throw<DataTooLongException>(() => QRCodeGenerator.GenerateQrCode(payload, ECCLevel.H, requestedVersion: 8));
    }

    [Fact]
    public void can_encode_a_late_mode_switch_near_maximum_capacity()
    {
        string payload = new string('1', 7080) + "a";
        QRCodeData qr = QRCodeGenerator.GenerateQrCode(payload, ECCLevel.L);
        qr.Version.ShouldBe(40);

        DecoderResult decoded = new ZXing.QrCode.Internal.Decoder().decode(HelperFunctions.GetQrSymbol(qr), null);
        decoded.ShouldNotBeNull();
        decoded.Text.ShouldBe(payload);
        decoded.ECLevel.ShouldBe("L");
    }

    [Fact]
    public void can_encode_byte()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("äöü", ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111001011011111110000000010000010011100100000100000000101110101101101011101000000001011101001010010111010000000010111010001010101110100000000100000100000101000001000000001111111010101011111110000000000000000110110000000000000000111011111111011000100000000001001110001100010000010000000010011110001010001001000000000110011010000001000110000000001110001111001010110110000000000000000111101010011100000000111111101111011100110000000001000001010011101110010000000010111010110101110010100000000101110100110001000110000000001011101011001000100010000000010000010100000100011000000000111111101110101010111000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_utf8()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("https://en.wikipedia.org/wiki/🍕", ECCLevel.L, QRCodeGenerator.EciMode.Utf8);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000011111110101011010011101111111000000001000001001111100001110100000100000000101110101110000011000010111010000000010111010111010111100101011101000000001011101010011010111010101110100000000100000100011010001110010000010000000011111110101010101010101111111000000000000000000101000011100000000000000000111100101011110101011100111010000000001011000101011111010011101010000000001010011101111101001111011101000000000111011011110000010001100000100000000000000010011010101100000000000000000001100110101011011111001101110000000000000011100001010101010110101000000000000111001011100110111111110011000000001110101011001011001000100011000000000000101010100001010111111000000000000010111010101001111100000001110000000000010110100010111111100100010100000000011101111010011101111111101010000000000000000110000001000100010010000000001111111001100011001010101101000000000100000100111111111011000111000000000010111010010100011010111110111000000001011101010110100011100101011000000000101110101100101111100101111010000000010000010111011001111000001101000000001111111011110000100000110101000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_encode_utf8_bom()
    {
        var gen = new QRCodeGenerator();
#pragma warning disable CS0618 // The obsolete overload still supports a UTF-8 BOM.
        QRCodeData qrData = gen.CreateQrCode("https://en.wikipedia.org/wiki/🍕", ECCLevel.L, true, true, QRCodeGenerator.EciMode.Utf8, requestedVersion: -1);
#pragma warning restore CS0618
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000011111110010001101010101111111000000001000001011011000110000100000100000000101110100111010101111010111010000000010111010110100100010101011101000000001011101000101111000010101110100000000100000101010000111000010000010000000011111110101010101010101111111000000000000000000001010101110000000000000000111110111110101010100101010100000000000100000110000101000001100101000000000001001001011000011010000111100000000100010001111000001111110111010000000010110111010100011100100101111000000000001010001101101001000010100100000000100001101110011001010000001010000000001011001100011001111111010111000000000010001010101011110010100000100000000100100010000000000010110010000000000010110110010110000101010101100000000001001100100010010100111101101100000000101010110011000111101111100100000000000000000111011110011100011010000000001111111011100110010010101110000000000100000100100110010101000110110000000010111010110010111101111110011000000001011101010100000100010110100000000000101110101001100111110110111100000000010000010111100101111100100001000000001111111011110001110100111000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_generate_from_bytes()
    {
        byte[] test_data = { 49, 50, 51, 65, 66, 67 }; //123ABC
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode(test_data, ECCLevel.L);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111011001011111110000000010000010010010100000100000000101110101010101011101000000001011101010010010111010000000010111010111000101110100000000100000100000001000001000000001111111010101011111110000000000000000011000000000000000000111100101010010011101000000001011100001001001001110000000010101011111011111110100000000000101000000110000000000000001011001001010100110000000000000000000110001000101000000000111111100110011011110000000001000001001111110111010000000010111010011100100101100000000101110101110010010010000000001011101011010100011000000000010000010110110101000100000000111111101011100010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void can_generate_from_bytes_with_all_zero_blocks()
    {
        // The version 39-H symbol's data and parity were verified against ZXing.Net.
        QRCodeData data = QRCodeGenerator.GenerateQrCode(new byte[1200], ECCLevel.H);
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        byte[] hash = sha256.ComputeHash(data.GetRawData(QRCodeData.Compression.Uncompressed));

        byte[] expectedHash = [
            0x54, 0xf3, 0x3f, 0x90, 0x17, 0x65, 0xef, 0x34, 0xcc, 0xa6, 0x45, 0xac, 0xf5, 0x2c, 0xc2, 0x58,
            0x21, 0xd4, 0x8b, 0xcb, 0xbc, 0x8f, 0x4e, 0x66, 0x5e, 0x4a, 0xe5, 0xc5, 0xb6, 0x53, 0xfb, 0xed
        ];
        hash.ShouldBe(expectedHash);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    public void both_version_40_h_block_sizes_write_all_30_zero_parity_bytes(int dataCodewords)
    {
        var data = new QRCodeGenerator.DataBuffer(dataCodewords * 8);
        // Start with a dirty scratch buffer to verify that the active parity bytes are cleared.
        byte[] remainder = Enumerable.Repeat((byte)0xff, 30).ToArray();

        QRCodeGenerator.CalculateECCWords(data, 0, data.Length, remainder);

        remainder.ShouldBe(new byte[30]);
    }

    [Fact]
    public void zero_prefix_before_nonzero_data_produces_the_reference_parity()
    {
        // Second data block of the version 6-L symbol for 88 NUL bytes followed by 32 'A' bytes.
        byte[] codewords = [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x04,
            0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14,
            0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x14, 0x10,
            0xec, 0x11, 0xec, 0x11, 0xec, 0x11, 0xec, 0x11, 0xec, 0x11, 0xec, 0x11, 0xec, 0x11
        ];

        var data = new QRCodeGenerator.DataBuffer(codewords.Length * 8);
        Array.Copy(codewords, data.Bytes, codewords.Length);

        byte[] remainder = new byte[18];

        QRCodeGenerator.CalculateECCWords(data, 0, data.Length, remainder);

        // Generated independently with ZXing.Net 0.16.11.
        byte[] expected = [0x8e, 0x3c, 0xaa, 0xd4, 0x79, 0x06, 0x22, 0x0b, 0x00, 0x0f, 0x25, 0x97, 0x3c, 0x85, 0x2b, 0x2e, 0x50, 0x36];
        remainder.ShouldBe(expected);
    }

    [Fact]
    public void trim_leading_zeros_works()
    {
        var gen = new QRCodeGenerator();
        QRCodeData qrData = gen.CreateQrCode("this is a test", ECCLevel.M);
        string result = string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        result.ShouldBe("0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000001111111001101011111110000000010000010010000100000100000000101110101101101011101000000001011101010001010111010000000010111010101010101110100000000100000101010101000001000000001111111010101011111110000000000000000110010000000000000000101111100011101111100000000001110100011110001100010000000001100011010110010011000000000100111000011010011100000000001001011001101011000100000000000000000100100001001100000000111111100111110001110000000001000001010011000011010000000010111010101110111101100000000101110101000000110100000000001011101011111000010000000000010000010010011010010000000000111111101101111100010000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000");
    }

    [Fact]
    public void isValidIso_works()
    {
        // see private method: QRCodeGenerator.IsValidISO

        var _iso88591ExceptionFallback = Encoding.GetEncoding(28591, new EncoderExceptionFallback(), new DecoderExceptionFallback()); // ISO-8859-1

        IsValidISO("abc").ShouldBeTrue();
        IsValidISO("äöü").ShouldBeTrue();
        IsValidISO("🍕").ShouldBeFalse();

        bool IsValidISO(string input)
        {
            try
            {
                _ = _iso88591ExceptionFallback.GetByteCount(input);
                return true;
            }
            catch (EncoderFallbackException)
            {
                return false;
            }
        }
    }

    [Fact]
    public void ecc_level_from_payload_works()
    {
        string stringValue = "this is a test";

        // set up baselines
        string expectedL = Encode(QRCodeGenerator.GenerateQrCode(stringValue, QRCodeGenerator.ECCLevel.L));
        string expectedM = Encode(QRCodeGenerator.GenerateQrCode(stringValue, QRCodeGenerator.ECCLevel.M));
        string expectedQ = Encode(QRCodeGenerator.GenerateQrCode(stringValue, QRCodeGenerator.ECCLevel.Q));
        string expectedH = Encode(QRCodeGenerator.GenerateQrCode(stringValue, QRCodeGenerator.ECCLevel.H));

        // ensure that the baselines are different from each other
        expectedL.ShouldNotBe(expectedM);
        expectedL.ShouldNotBe(expectedQ);
        expectedL.ShouldNotBe(expectedH);
        expectedM.ShouldNotBe(expectedQ);
        expectedM.ShouldNotBe(expectedH);
        expectedQ.ShouldNotBe(expectedH);

        // validate that any ECC level can be used when the payload specifies a default ECC level
        var payloadDefault = new SamplePayload(stringValue, QRCodeGenerator.ECCLevel.Default);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault)).ShouldBe(expectedM);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault, QRCodeGenerator.ECCLevel.Default)).ShouldBe(expectedM);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault, QRCodeGenerator.ECCLevel.L)).ShouldBe(expectedL);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault, QRCodeGenerator.ECCLevel.M)).ShouldBe(expectedM);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault, QRCodeGenerator.ECCLevel.Q)).ShouldBe(expectedQ);
        Encode(QRCodeGenerator.GenerateQrCode(payloadDefault, QRCodeGenerator.ECCLevel.H)).ShouldBe(expectedH);

        // validate that the ECC level specified in the payload is used when default is specified,
        //   or checks that the selected ECC level matches the payload ECC level, throwing an exception otherwise
        Verify(QRCodeGenerator.ECCLevel.L, expectedL);
        Verify(QRCodeGenerator.ECCLevel.M, expectedM);
        Verify(QRCodeGenerator.ECCLevel.Q, expectedQ);
        Verify(QRCodeGenerator.ECCLevel.H, expectedH);


        void Verify(QRCodeGenerator.ECCLevel eccLevel, string expected)
        {
            var payload = new SamplePayload(stringValue, eccLevel);
            Encode(QRCodeGenerator.GenerateQrCode(payload)).ShouldBe(expected);
#if NET5_0_OR_GREATER
            ECCLevel[] eccLevels = Enum.GetValues<ECCLevel>();
#else
            var eccLevels = (ECCLevel[])Enum.GetValues(typeof(ECCLevel));
#endif
            foreach (ECCLevel ecc in eccLevels)
            {
                if (ecc == eccLevel || ecc == QRCodeGenerator.ECCLevel.Default)
                    Encode(QRCodeGenerator.GenerateQrCode(payload, ecc)).ShouldBe(expected);
                else
                    Should.Throw<ArgumentOutOfRangeException>(() => Encode(QRCodeGenerator.GenerateQrCode(payload, ecc)));
            }
        }

        string Encode(QRCodeData qrData) => string.Join("", qrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
    }

    private sealed class SamplePayload : PayloadGenerator.Payload
    {
        private readonly string _data;
        private readonly QRCodeGenerator.ECCLevel _eccLevel;

        public SamplePayload(string data, QRCodeGenerator.ECCLevel eccLevel)
        {
            _data = data;
            _eccLevel = eccLevel;
        }

        public override QRCodeGenerator.ECCLevel EccLevel => _eccLevel;

        public override string ToString() => _data;
    }

    [Theory]
    [InlineData(RussiaPaymentOrder.CharacterSets.utf_8, "utf-8", "Café")]
    [InlineData(RussiaPaymentOrder.CharacterSets.windows_1251, "windows-1251", "Банк")]
    [InlineData(RussiaPaymentOrder.CharacterSets.koi8_r, "koi8-r", "Банк")]
    public void russia_payment_order_object_preserves_payment_bytes(RussiaPaymentOrder.CharacterSets characterSet, string encodingName, string name)
    {
#if !NETFRAMEWORK
        if (characterSet != RussiaPaymentOrder.CharacterSets.utf_8)
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        var payment = new RussiaPaymentOrder(name, "40702810138250123017", "Bank", "044525225", "30101810400000000225", characterSet: characterSet);
        string expectedText = $"ST0001{(int)characterSet}|Name={name}|PersonalAcc=40702810138250123017|BankName=Bank|BIC=044525225|CorrespAcc=30101810400000000225";
        byte[] expectedBytes = Encoding.GetEncoding(encodingName).GetBytes(expectedText);
        var decoder = new QrDecoder();

        QRCodeData defaultQrCode = QRCodeGenerator.GenerateQrCode(payment);
        DecoderResult defaultResult = decoder.decode(HelperFunctions.GetQrSymbol(defaultQrCode), null);
        HelperFunctions.AssertQrByteSegment(defaultResult, expectedBytes);
        defaultResult.ECLevel.ShouldBe("M");

        QRCodeData explicitQrCode = QRCodeGenerator.GenerateQrCode(payment, ECCLevel.Q);
        DecoderResult explicitResult = decoder.decode(HelperFunctions.GetQrSymbol(explicitQrCode), null);
        HelperFunctions.AssertQrByteSegment(explicitResult, expectedBytes);
        explicitResult.ECLevel.ShouldBe("Q");
    }

    [Fact]
    public void russia_payment_order_object_preserves_fixed_version_and_ecc_level()
    {
        var payment = new FixedVersionRussiaPaymentOrder();

        QRCodeData qrCode = QRCodeGenerator.GenerateQrCode(payment);
        qrCode.Version.ShouldBe(payment.Version);
        DecoderResult decoded = new QrDecoder().decode(HelperFunctions.GetQrSymbol(qrCode), null);
        decoded.ECLevel.ShouldBe("H");
        HelperFunctions.AssertQrByteSegment(decoded, Encoding.UTF8.GetBytes(payment.ToString()));
        Should.Throw<ArgumentOutOfRangeException>(() => QRCodeGenerator.GenerateQrCode(payment, ECCLevel.L));
    }

    private sealed class FixedVersionRussiaPaymentOrder : RussiaPaymentOrder
    {
        public FixedVersionRussiaPaymentOrder()
            : base("Café", "40702810138250123017", "Bank", "044525225", "30101810400000000225")
        {
        }

        public override int Version => 15;

        public override ECCLevel EccLevel => ECCLevel.H;
    }

    [Theory]
    [InlineData(QRCodeData.Compression.Uncompressed)]
    [InlineData(QRCodeData.Compression.Deflate)]
    [InlineData(QRCodeData.Compression.GZip)]
    public void can_save_and_load_qrcode_data(QRCodeData.Compression compressionMode)
    {
        // Arrange - Create a QR code
        QRCodeData originalQrData = QRCodeGenerator.GenerateQrCode("https://github.com/Shane32/QRCoder", ECCLevel.H);
        string originalMatrix = string.Join("", originalQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Act - Get raw data and reload it
        byte[] rawData = originalQrData.GetRawData(compressionMode);
        var reloadedQrData = new QRCodeData(rawData, compressionMode);
        string reloadedMatrix = string.Join("", reloadedQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Assert - Verify the data matches
        reloadedQrData.Version.ShouldBe(originalQrData.Version);
        reloadedQrData.ModuleMatrix.Count.ShouldBe(originalQrData.ModuleMatrix.Count);
        reloadedMatrix.ShouldBe(originalMatrix);
    }

    [Theory]
    [InlineData(QRCodeData.Compression.Uncompressed)]
    [InlineData(QRCodeData.Compression.Deflate)]
    [InlineData(QRCodeData.Compression.GZip)]
    public void can_save_and_load_qrcode_data_to_file(QRCodeData.Compression compressionMode)
    {
        // Arrange - Create a QR code
        QRCodeData originalQrData = QRCodeGenerator.GenerateQrCode("https://github.com/Shane32/QRCoder", ECCLevel.H);
        string originalMatrix = string.Join("", originalQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        string filePath = System.IO.Path.GetTempFileName();

        // Act - Save raw data and reload it
        originalQrData.SaveRawData(filePath, compressionMode);
        var reloadedQrData = new QRCodeData(filePath, compressionMode);
        string reloadedMatrix = string.Join("", reloadedQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Assert - Verify the data matches
        reloadedQrData.Version.ShouldBe(originalQrData.Version);
        reloadedQrData.ModuleMatrix.Count.ShouldBe(originalQrData.ModuleMatrix.Count);
        reloadedMatrix.ShouldBe(originalMatrix);

        System.IO.File.Delete(filePath);
    }

    [Theory]
    [InlineData(QRCodeData.Compression.Uncompressed)]
    [InlineData(QRCodeData.Compression.Deflate)]
    [InlineData(QRCodeData.Compression.GZip)]
    public void can_save_and_load_micro_qrcode_data(QRCodeData.Compression compressionMode)
    {
        // Arrange - Create a QR code
        QRCodeData originalQrData = QRCodeGenerator.GenerateMicroQrCode("abcd");
        string originalMatrix = string.Join("", originalQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Act - Get raw data and reload it
        byte[] rawData = originalQrData.GetRawData(compressionMode);
        var reloadedQrData = new QRCodeData(rawData, compressionMode);
        string reloadedMatrix = string.Join("", reloadedQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Assert - Verify the data matches
        reloadedQrData.Version.ShouldBe(originalQrData.Version);
        reloadedQrData.ModuleMatrix.Count.ShouldBe(originalQrData.ModuleMatrix.Count);
        reloadedMatrix.ShouldBe(originalMatrix);
    }

    [Theory]
    [InlineData(QRCodeData.Compression.Uncompressed)]
    [InlineData(QRCodeData.Compression.Deflate)]
    [InlineData(QRCodeData.Compression.GZip)]
    public void can_save_and_load_qrcode_data_to_stream(QRCodeData.Compression compressionMode)
    {
        // Arrange - Create a QR code, and a stream that already has other content
        QRCodeData originalQrData = QRCodeGenerator.GenerateQrCode("https://github.com/Shane32/QRCoder", ECCLevel.H);
        string originalMatrix = string.Join("", originalQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        using var stream = new MemoryStream();
        stream.WriteByte(0xFF);

        // Act - Save raw data and reload it from where it starts
        originalQrData.SaveRawData(stream, compressionMode);
        stream.Position = 1; // also verifies that the stream was left open
        var reloadedQrData = QRCodeData.LoadRawData(stream, compressionMode);
        string reloadedMatrix = string.Join("", reloadedQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Assert - Verify the data matches
        stream.CanRead.ShouldBeTrue();
        stream.ToArray().Skip(1).ShouldBe(originalQrData.GetRawData(compressionMode));
        reloadedQrData.Version.ShouldBe(originalQrData.Version);
        reloadedMatrix.ShouldBe(originalMatrix);
    }

    [Fact]
    public void save_and_load_raw_data_throw_when_stream_is_null()
    {
        QRCodeData qrData = QRCodeGenerator.GenerateQrCode("abcd", ECCLevel.L);
        Stream stream = null!;

        Should.Throw<ArgumentNullException>(() => qrData.SaveRawData(stream, QRCodeData.Compression.Uncompressed));
        Should.Throw<ArgumentNullException>(() => QRCodeData.LoadRawData(stream, QRCodeData.Compression.Uncompressed));
    }

    [Theory]
    [InlineData(QRCodeData.Compression.Uncompressed)]
    [InlineData(QRCodeData.Compression.Deflate)]
    [InlineData(QRCodeData.Compression.GZip)]
    public async Task CanSaveAndLoadQrCodeDataToStreamAsync(QRCodeData.Compression compressionMode)
    {
        // Arrange - Create a QR code, and a stream that rejects synchronous reads and writes
        QRCodeData originalQrData = QRCodeGenerator.GenerateQrCode("https://github.com/Shane32/QRCoder", ECCLevel.H);
        string originalMatrix = string.Join("", originalQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());
        using var innerStream = new MemoryStream();
        using var stream = new AsyncOnlyStream(innerStream);

        // Act - Save raw data and reload it
        await originalQrData.SaveRawDataAsync(stream, compressionMode);
        stream.Position = 0; // also verifies that the stream was left open
        QRCodeData reloadedQrData = await QRCodeData.LoadRawDataAsync(stream, compressionMode);
        string reloadedMatrix = string.Join("", reloadedQrData.ModuleMatrix.Select(x => x.ToBitString()).ToArray());

        // Assert - Verify the data matches
        innerStream.CanRead.ShouldBeTrue();
        innerStream.ToArray().ShouldBe(originalQrData.GetRawData(compressionMode));
        reloadedQrData.Version.ShouldBe(originalQrData.Version);
        reloadedMatrix.ShouldBe(originalMatrix);
    }

    [Fact]
    public async Task SaveAndLoadRawDataHonorCancellationAsync()
    {
        QRCodeData qrData = QRCodeGenerator.GenerateQrCode("abcd", ECCLevel.L);
        using var stream = new MemoryStream(qrData.GetRawData(QRCodeData.Compression.Uncompressed));
        var canceled = new CancellationToken(canceled: true);

        await Should.ThrowAsync<OperationCanceledException>(() => qrData.SaveRawDataAsync(stream, QRCodeData.Compression.Uncompressed, canceled));
        await Should.ThrowAsync<OperationCanceledException>(() => QRCodeData.LoadRawDataAsync(stream, QRCodeData.Compression.Uncompressed, canceled));
    }

    [Fact]
    public async Task SaveAndLoadRawDataThrowWhenStreamIsNullAsync()
    {
        QRCodeData qrData = QRCodeGenerator.GenerateQrCode("abcd", ECCLevel.L);

        await Should.ThrowAsync<ArgumentNullException>(() => qrData.SaveRawDataAsync(null!, QRCodeData.Compression.Uncompressed));
        await Should.ThrowAsync<ArgumentNullException>(() => QRCodeData.LoadRawDataAsync(null!, QRCodeData.Compression.Uncompressed));
    }

    /// <summary>
    /// Wraps a stream, rejecting synchronous reads and writes as ASP.NET Core does for request and response bodies.
    /// </summary>
#pragma warning disable CA1844 // Provide memory-based overrides of async methods when subclassing Stream
    private sealed class AsyncOnlyStream(Stream inner) : Stream
#pragma warning restore CA1844
    {
        public override bool CanRead => inner.CanRead;
        public override bool CanSeek => inner.CanSeek;
        public override bool CanWrite => inner.CanWrite;
        public override long Length => inner.Length;
        public override long Position { get => inner.Position; set => inner.Position = value; }
        public override void Flush() => throw new InvalidOperationException("Synchronous operations are disallowed.");
        public override int Read(byte[] buffer, int offset, int count) => throw new InvalidOperationException("Synchronous operations are disallowed.");
        public override void Write(byte[] buffer, int offset, int count) => throw new InvalidOperationException("Synchronous operations are disallowed.");
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => inner.ReadAsync(buffer, offset, count, cancellationToken);
        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => inner.WriteAsync(buffer, offset, count, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);
        public override void SetLength(long value) => inner.SetLength(value);
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                inner.Dispose();
            base.Dispose(disposing);
        }
    }

    [Fact]
    public void micro_qr_throws_when_data_too_long_for_any_version()
    {
        // M4-L fits 21 alphanumeric characters.
        string input = new string('A', 22);
        DataTooLongException ex = Should.Throw<QRCoder.Exceptions.DataTooLongException>(() =>
            QRCodeGenerator.GenerateMicroQrCode(input, ECCLevel.L));
        ex.Message.ShouldContain("is 21 bytes");
    }

    [Fact]
    public void micro_qr_throws_when_data_too_long_for_selected_version()
    {
        // Seven alphanumeric characters fit in M3-L, one more than M2-L can hold.
        string input = new string('A', 7);
        DataTooLongException ex = Should.Throw<QRCoder.Exceptions.DataTooLongException>(() =>
            QRCodeGenerator.GenerateMicroQrCode(input, ECCLevel.L, -2));
        ex.Message.ShouldContain("is 6 bytes");
    }

    [Fact]
    public void qr_throws_when_data_too_long_for_any_version()
    {
        // Version 40 with L can hold max 4296 alphanumeric characters
        string input = new string('A', 4297);
        DataTooLongException ex = Should.Throw<QRCoder.Exceptions.DataTooLongException>(() =>
            QRCodeGenerator.GenerateQrCode(input, ECCLevel.L));
        ex.Message.ShouldContain("exceeds the maximum size", Case.Insensitive);
    }

    [Fact]
    public void qr_throws_when_data_too_long_for_selected_version()
    {
        // Version 1 with L can hold max 25 alphanumeric characters, but version 2 can hold 47
        string input = new string('A', 26);
        DataTooLongException ex = Should.Throw<QRCoder.Exceptions.DataTooLongException>(() =>
            QRCodeGenerator.GenerateQrCode(input, ECCLevel.L, requestedVersion: 1));
        ex.Message.ShouldContain("exceeds the maximum size", Case.Insensitive);
    }

    [Fact]
    public void micro_qr_throws_on_invalid_version_too_low()
    {
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateMicroQrCode("test", ECCLevel.L, -5));
        ex.ParamName.ShouldBe("requestedVersion");
        ex.Message.ShouldContain("must be -1 to -4");
    }

    [Fact]
    public void micro_qr_throws_on_invalid_version_too_high()
    {
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateMicroQrCode("test", ECCLevel.L, 1));
        ex.ParamName.ShouldBe("requestedVersion");
        ex.Message.ShouldContain("must be -1 to -4");
    }

    [Fact]
    public void micro_qr_throws_on_ecc_level_h()
    {
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateMicroQrCode("test", ECCLevel.H));
        ex.ParamName.ShouldBe("eccLevel");
        ex.Message.ShouldContain("does not support error correction level H");
    }

    [Fact]
    public void micro_qr_throws_on_ecc_level_q_without_m4()
    {
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateMicroQrCode("test", ECCLevel.Q, -3));
        ex.ParamName.ShouldBe("eccLevel");
        ex.Message.ShouldContain("only supports error correction level Q for version M4");
    }

    [Fact]
    public void micro_qr_throws_on_non_default_ecc_with_m1()
    {
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateMicroQrCode("1", ECCLevel.L, -1));
        ex.ParamName.ShouldBe("eccLevel");
        ex.Message.ShouldContain("Please specify ECCLevel.Default for version M1");
    }

    [Fact]
    public void micro_qr_throws_on_null_plaintext()
    {
        ArgumentNullException ex = Should.Throw<ArgumentNullException>(() =>
            QRCodeGenerator.GenerateMicroQrCode(null!, ECCLevel.L));
        ex.ParamName.ShouldBe("plainText");
    }

    [Theory]
    [InlineData("€")]
    [InlineData("🙂")]
    public void micro_qr_throws_for_text_outside_latin1(string input)
    {
        ArgumentException ex = Should.Throw<ArgumentException>(() =>
            QRCodeGenerator.GenerateMicroQrCode(input, ECCLevel.M));
        ex.ParamName.ShouldBe("plainText");
    }

    [Fact]
    public void qr_throws_on_null_payload()
    {
        ArgumentNullException ex = Should.Throw<ArgumentNullException>(() =>
            QRCodeGenerator.GenerateQrCode(payload: null!, eccLevel: ECCLevel.L));
        ex.ParamName.ShouldBe("payload");
    }

    [Fact]
    public void qr_throws_on_null_binary_data()
    {
        ArgumentNullException ex = Should.Throw<ArgumentNullException>(() =>
            QRCodeGenerator.GenerateQrCode(binaryData: null!, eccLevel: ECCLevel.L));
        ex.ParamName.ShouldBe("binaryData");
    }

    [Fact]
    public void throws_on_invalid_ecc_level_cast()
    {
        var invalidEccLevel = (ECCLevel)99;
        ArgumentOutOfRangeException ex = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateQrCode("test", invalidEccLevel));
        ex.ParamName.ShouldBe("eccLevel");
        ex.Message.ShouldContain("Invalid error correction level");
    }

    [Fact]
    public void micro_qr_should_auto_select_m4_for_ecc_level_q()
    {
        // Q level is only supported on M4, so the generator should automatically select M4
        QRCodeData qrData = QRCodeGenerator.GenerateMicroQrCode("ABC", ECCLevel.Q);
        (qrData.ModuleMatrix.Count - 8).ShouldBe(17); // M4 size is 17x17
        qrData.Version.ShouldBe(-4);
    }

    [Fact]
    public void mixed_mode_payload_near_byte_capacity_fits_requested_version()
    {
        const string runs = "111111a111111a111111a111111a111111a111111";
        // Version 10-H can hold 119 bytes in a single Byte segment.
        string payload = new string('a', 119 - runs.Length) + runs;
        QRCodeData qr = QRCodeGenerator.GenerateQrCode(payload, ECCLevel.H, requestedVersion: 10);
        qr.Version.ShouldBe(10);

        DecoderResult decoded = new ZXing.QrCode.Internal.Decoder().decode(HelperFunctions.GetQrSymbol(qr), null);
        decoded.ShouldNotBeNull();
        decoded.Text.ShouldBe(payload);
        decoded.ECLevel.ShouldBe("H");
    }
}

public static class ExtensionMethods
{
    public static string ToBitString(this BitArray bits)
    {
        int bitLength = bits.Length;
        char[] sb = new char[bitLength];
        for (int i = 0; i < bitLength; i++)
        {
            sb[i] = bits[i] ? '1' : '0';
        }

        return new string(sb);
    }
}
