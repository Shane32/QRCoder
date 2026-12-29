using QRCoder.Exceptions;
using ZXing.Common;
using ECCLevel = QRCoder.QRCodeGenerator.ECCLevel;
using EciMode = QRCoder.QRCodeGenerator.EciMode;
using QrDecoder = ZXing.QrCode.Internal.Decoder;

namespace QRCoderTests;

public class TextEncodingTests
{
    [Theory]
    [InlineData("€")]
    [InlineData("🙂")]
    public void text_outside_latin1_uses_utf8_eci_by_default(string text)
    {
        byte[] expected = Encoding.UTF8.GetBytes(text);

        AssertByteSegment(new QRCodeGenerator().CreateQrCode(text, ECCLevel.M), expected, 26);
        AssertByteSegment(QRCodeGenerator.GenerateQrCode(text, ECCLevel.M), expected, 26);
        AssertByteSegment(QRCodeGenerator.GenerateQrCode(new SamplePayload(text)), expected, 26);
    }

    [Fact]
    public void latin1_text_uses_latin1_bytes_without_eci()
    {
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("é\u0080ÿ", ECCLevel.M);

        AssertByteSegment(qr, [0xe9, 0x80, 0xff]);
    }

    [Fact]
    public void automatic_eci_counts_toward_symbol_capacity()
    {
        // Version 1-L can hold 17 bytes without the 12-bit ECI segment.
        string text = "€" + new string('a', 14);
        byte[] expected = Encoding.UTF8.GetBytes(text);

        QRCodeData automatic = QRCodeGenerator.GenerateQrCode(text, ECCLevel.L, default, default, default);
        automatic.Version.ShouldBe(2);
        AssertByteSegment(automatic, expected, 26);

        Should.Throw<DataTooLongException>(() => QRCodeGenerator.GenerateQrCode(text, ECCLevel.L, requestedVersion: 1));

        QRCodeData fixedSize = QRCodeGenerator.GenerateQrCode(text, ECCLevel.L, requestedVersion: 3);
        fixedSize.Version.ShouldBe(3);
        AssertByteSegment(fixedSize, expected, 26);

        QRCodeData unmarked = QRCodeGenerator.GenerateQrCode(text, ECCLevel.L, EciMode.NoEci, requestedVersion: 1);
        unmarked.Version.ShouldBe(1);
        AssertByteSegment(unmarked, expected);
    }

    [Fact]
    public void explicit_utf8_encoding_infers_eci_and_does_not_add_its_preamble()
    {
        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("é", ECCLevel.M, textEncoding: encoding);

        AssertByteSegment(qr, [0xc3, 0xa9], 26);
    }

    [Theory]
    [InlineData(EciMode.Default, null)]
    [InlineData(EciMode.Iso8859_1, 3)]
    public void explicit_latin1_encoding_only_writes_eci_when_requested(EciMode eciMode, int? assignment)
    {
        var latin1 = Encoding.GetEncoding(28591);
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("ABC", ECCLevel.M, eciMode: eciMode, textEncoding: latin1);

        AssertByteSegment(qr, [0x41, 0x42, 0x43], assignment);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("ABC")]
    public void explicit_eci_writes_its_marker_even_for_compactable_text(string text)
    {
        QRCodeData qr = QRCodeGenerator.GenerateQrCode(text, ECCLevel.M, eciMode: EciMode.Utf8);

        AssertByteSegment(qr, Encoding.UTF8.GetBytes(text), 26);
    }

    [Fact]
    public void explicit_encoding_can_be_used_without_an_eci_assignment()
    {
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("ABC", ECCLevel.M, eciMode: EciMode.NoEci, textEncoding: Encoding.Unicode);

        AssertByteSegment(qr, [0x41, 0x00, 0x42, 0x00, 0x43, 0x00]);
    }

    [Theory]
    [InlineData(28591, EciMode.Utf8)]
    [InlineData(65001, EciMode.Iso8859_1)]
    [InlineData(1200, EciMode.Default)]
    public void invalid_encoding_and_eci_combinations_are_rejected(int codePage, EciMode eciMode)
    {
        var encoding = Encoding.GetEncoding(codePage);

        Should.Throw<ArgumentException>(() => QRCodeGenerator.GenerateQrCode("ABC", ECCLevel.M, eciMode: eciMode, textEncoding: encoding));
    }

    [Theory]
    [InlineData("é")]
    [InlineData("€")]
    public void payload_can_choose_utf8_without_an_eci_marker(string text)
    {
        var payload = new SamplePayload(text, EciMode.NoEci, Encoding.UTF8);

        AssertByteSegment(QRCodeGenerator.GenerateQrCode(payload), Encoding.UTF8.GetBytes(text));
    }

    [Fact]
    public void legacy_overload_still_supports_forcing_utf8()
    {
#pragma warning disable CS0618 // Only the obsolete overload has the forceUtf8 parameter.
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("é", ECCLevel.M, forceUtf8: true, utf8BOM: false, eciMode: EciMode.Default, requestedVersion: -1);
#pragma warning restore CS0618

        AssertByteSegment(qr, [0xc3, 0xa9]);
    }

    [Fact]
    public void legacy_overload_rejects_an_undefined_eci_assignment()
    {
        const EciMode unsupportedMode = (EciMode)0x11a; // A byte cast would truncate this to UTF-8's assignment 26.
#pragma warning disable CS0618 // Force the legacy byte encoding path.
        ArgumentOutOfRangeException exception = Should.Throw<ArgumentOutOfRangeException>(() =>
            QRCodeGenerator.GenerateQrCode("ABC", ECCLevel.M, forceUtf8: true, utf8BOM: false, eciMode: unsupportedMode, requestedVersion: -1));
#pragma warning restore CS0618

        exception.ParamName.ShouldBe("eciMode");
        exception.ActualValue.ShouldBe(unsupportedMode);
    }

    [Fact]
    public void legacy_overload_automatically_marks_utf8_with_default_options()
    {
#pragma warning disable CS0618 // Verify the defaults passed by callers compiled against the former optional parameters.
        QRCodeData qr = QRCodeGenerator.GenerateQrCode("€", ECCLevel.M, false, false, EciMode.Default, -1);
#pragma warning restore CS0618

        qr.Version.ShouldBe(1);
        AssertByteSegment(qr, [0xe2, 0x82, 0xac], 26);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void legacy_overload_rejects_null_plaintext_with_encoding_flags(bool forceUtf8, bool utf8Bom)
    {
#pragma warning disable CS0618 // Verify null handling with the legacy encoding flags.
        ArgumentNullException ex = Should.Throw<ArgumentNullException>(() =>
            QRCodeGenerator.GenerateQrCode(null!, ECCLevel.M, forceUtf8, utf8Bom, EciMode.Default, -1));
#pragma warning restore CS0618

        ex.ParamName.ShouldBe("plainText");
    }

    private static void AssertByteSegment(QRCodeData qr, byte[] expectedBytes, int? eciAssignment = null)
    {
        DecoderResult decoded = new QrDecoder().decode(HelperFunctions.GetQrSymbol(qr), null);
        HelperFunctions.AssertQrByteSegment(decoded, expectedBytes, eciAssignment);
    }

    private sealed class SamplePayload(string text, EciMode eciMode = EciMode.Default, Encoding? textEncoding = null) : PayloadGenerator.Payload
    {
        public override EciMode EciMode { get; } = eciMode;

        public override Encoding? TextEncoding { get; } = textEncoding;

        public override string ToString() => text;
    }
}
