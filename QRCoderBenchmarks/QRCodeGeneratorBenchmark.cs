using BenchmarkDotNet.Attributes;
using QRCoder;
using static QRCoder.QRCodeGenerator;

namespace QRCoderBenchmarks;

[MemoryDiagnoser]
public class QRCodeGeneratorBenchmark
{
    private readonly string _longText = new('a', 2600);
    private readonly string _digits = new('7', 4096);
    private readonly string _unicode = string.Concat(Enumerable.Repeat("Café 東京 ", 64));
    private readonly byte[] _binary = new byte[512];

    public QRCodeGeneratorBenchmark()
    {
        new Random(42).NextBytes(_binary);
    }

    [Benchmark]
    public QRCodeData CreateQRCode() => GenerateQrCode("HTTP://WWW.GOOGLE.COM/", ECCLevel.L);

    [Benchmark]
    public QRCodeData CreateQRCodeMultiMode() => GenerateQrCode(
        "HTTPS://GITHUB.COM/Shane32/QRCoder/blob/F89AA90081F369983A9BA114E49CC6EBF0B2A7B1/QRCoder/Framework4.0Methods/Stream4Methods.cs", ECCLevel.L);

    [Benchmark]
    public QRCodeData CreateQRCodeLong() => GenerateQrCode(
        "https://github.com/Shane32/QRCoder/blob/f89aa90081f369983a9ba114e49cc6ebf0b2a7b1/QRCoder/Framework4.0Methods/Stream4Methods.cs", ECCLevel.H);

    [Benchmark]
    public QRCodeData CreateQRCodeLongest() => GenerateQrCode(_longText, ECCLevel.L);

    [Benchmark]
    public QRCodeData Numeric() => GenerateQrCode(_digits, ECCLevel.M);

    [Benchmark]
    public QRCodeData Binary() => GenerateQrCode(_binary, ECCLevel.Q);

    [Benchmark]
    public QRCodeData Utf8() => GenerateQrCode(_unicode, ECCLevel.M, utf8BOM: true, eciMode: EciMode.Utf8);

    [Benchmark]
    public QRCodeData Micro() => GenerateMicroQrCode("12345");
}
