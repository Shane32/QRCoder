using System.Drawing;
using BenchmarkDotNet.Attributes;
using QRCoder;
using QRCoder.SystemDrawing;

namespace QRCoderBenchmarks;

[MemoryDiagnoser]
public class QRCodeRendererBenchmark
{
    private readonly Dictionary<string, QRCodeData> _samples;

    public QRCodeRendererBenchmark()
    {
        QRCodeGenerator.ECCLevel eccLvl = QRCoder.QRCodeGenerator.ECCLevel.L;
        _samples = new Dictionary<string, QRCodeData>()
        {
            { "small", QRCoder.QRCodeGenerator.GenerateQrCode("ABCD", eccLvl) },
            { "medium", QRCoder.QRCodeGenerator.GenerateQrCode("https://github.com/Shane32/QRCoder/blob/f89aa90081f369983a9ba114e49cc6ebf0b2a7b1/QRCoder/Framework4.0Methods/Stream4Methods.cs", eccLvl) },
            { "big", QRCoder.QRCodeGenerator.GenerateQrCode( new string('a', 2600), eccLvl) }
        };
    }

    [Benchmark]
    public void RenderQRCodeSmall()
    {
        var qrCode = new BitmapQRCode(_samples["small"]);
        using Bitmap bmp = qrCode.GetGraphic(10);
    }

    [Benchmark]
    public void RenderQRCodeMedium()
    {
        var qrCode = new BitmapQRCode(_samples["medium"]);
        using Bitmap bmp = qrCode.GetGraphic(10);
    }

    [Benchmark]
    public void RenderQRCodeBig()
    {
        var qrCode = new BitmapQRCode(_samples["big"]);
        using Bitmap bmp = qrCode.GetGraphic(10);
    }

    [Benchmark]
    public void RenderQRCodeHuge()
    {
        var qrCode = new BitmapQRCode(_samples["big"]);
        using Bitmap bmp = qrCode.GetGraphic(50);
    }
}
