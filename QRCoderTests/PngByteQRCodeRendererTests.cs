using System.IO;
using System.IO.Compression;

namespace QRCoderTests;

/****************************************************************************************************
 * Note: Test cases compare the outcome visually even if it's slower than a byte-wise compare.
 *       This is necessary, because the Deflate implementation differs on the different target
 *       platforms and thus the outcome, even if visually identical, differs. Thus only a visual
 *       test method makes sense. In addition bytewise differences shouldn't be important, if the
 *       visual outcome is identical and thus the qr code is identical/scannable.
 ****************************************************************************************************/
public class PngByteQRCodeRendererTests
{


    [Fact]
    public void can_render_pngbyte_qrcode_blackwhite()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        byte[] pngCodeGfx = new PngByteQRCode(data).GetGraphic(5);
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Theory]
    [InlineData(3, true)]
    [InlineData(195, false)] // A version 1 row is 513 bytes with its filter byte, so it uses the pool.
    public void pngbyte_scanlines_have_the_expected_length_and_adler_checksum(int pixelsPerModule, bool drawQuietZones)
    {
        using QRCodeData data = QRCodeGenerator.GenerateQrCode("PNG test", QRCodeGenerator.ECCLevel.L, requestedVersion: 1);
        using var renderer = new PngByteQRCode(data);
        byte[] png = renderer.GetGraphic(pixelsPerModule, drawQuietZones);

        // For grayscale PNG, IDAT follows the signature and IHDR without a palette.
        const int idatOffset = 8 + 12 + 13;
        int idatLength = (int)ReadUInt32BigEndian(png, idatOffset);
        int idatDataOffset = idatOffset + 8;
        const int zlibHeaderLength = 2;
        const int zlibChecksumLength = 4;
        using var rawDeflate = new MemoryStream(png, idatDataOffset + zlibHeaderLength, idatLength - zlibHeaderLength - zlibChecksumLength);
        using var deflate = new DeflateStream(rawDeflate, CompressionMode.Decompress);
        using var decompressed = new MemoryStream();
        deflate.CopyTo(decompressed);
        byte[] scanlines = decompressed.ToArray();

        int size = (data.ModuleMatrix.Count - (drawQuietZones ? 0 : 8)) * pixelsPerModule;
        scanlines.Length.ShouldBe(((size + 7) / 8 + 1) * size);

        const uint AdlerBase = 65521;
        uint s1 = 1, s2 = 0;
        foreach (byte value in scanlines)
        {
            s1 = (s1 + value) % AdlerBase;
            s2 = (s2 + s1) % AdlerBase;
        }

        ReadUInt32BigEndian(png, idatDataOffset + idatLength - zlibChecksumLength).ShouldBe((s2 << 16) | s1);

        static uint ReadUInt32BigEndian(byte[] bytes, int offset)
            => ((uint)bytes[offset] << 24) | ((uint)bytes[offset + 1] << 16) | ((uint)bytes[offset + 2] << 8) | bytes[offset + 3];
    }

    [Fact]
    public void can_render_pngbyte_qrcode_color()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        byte[] pngCodeGfx = new PngByteQRCode(data).GetGraphic(5, new byte[] { 255, 0, 0 }, new byte[] { 0, 0, 255 });
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Fact]
    public void can_render_pngbyte_qrcode_drawing_color()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        byte[] pngCodeGfx = new PngByteQRCode(data).GetGraphic(5, Color.Red, Color.Blue);
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Fact]
    public void can_render_pngbyte_qrcode_color_with_alpha()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        byte[] pngCodeGfx = new PngByteQRCode(data).GetGraphic(5, new byte[] { 255, 255, 255, 127 }, new byte[] { 0, 0, 255 });
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Fact]
    public void can_render_pngbyte_qrcode_color_without_quietzones()
    {
        //Create QR code
        var gen = new QRCodeGenerator();
        QRCodeData data = gen.CreateQrCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L);
        byte[] pngCodeGfx = new PngByteQRCode(data).GetGraphic(5, new byte[] { 255, 255, 255, 127 }, new byte[] { 0, 0, 255 }, false);
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Fact]
    public void can_instantate_pngbyte_qrcode_parameterless()
    {
        var pngCode = new PngByteQRCode();
        pngCode.ShouldNotBeNull();
        pngCode.ShouldBeOfType<PngByteQRCode>();
    }

    [Fact]
    public void can_render_pngbyte_qrcode_from_helper()
    {
        //Create QR code                   
        byte[] pngCodeGfx = PngByteQRCodeHelper.GetQRCode("This is a quick test! 123#?", QRCodeGenerator.ECCLevel.L, 10);
        pngCodeGfx.ShouldMatchApprovedImage();
    }

    [Fact]
    public void can_render_pngbyte_qrcode_from_helper_2()
    {
        //Create QR code                   
        byte[] pngCodeGfx = PngByteQRCodeHelper.GetQRCode("This is a quick test! 123#?", 5, new byte[] { 255, 255, 255, 127 }, new byte[] { 0, 0, 255 }, QRCodeGenerator.ECCLevel.L);
        pngCodeGfx.ShouldMatchApprovedImage();
    }
}
