# Migration Guide: QRCoder v2

This guide helps you migrate from QRCoder v1.x to v2.x.

## New Features

- `PayloadGenerator.MMS.MMSEncoding.MMSTO_COLON` generates colon-delimited `mmsto:` payloads.
- `PayloadGenerator.RussiaPaymentOrder.OptionalFields` supports custom field aliases through `AddCustomField` and field priority through `SetFieldOrder`.

## Breaking Changes

### 1. Minimum framework version is now .NET Standard 2.0

Upgrade your project to one of the following frameworks if required:

- .NET Framework 4.6.2 or higher
- .NET Core 2.0 or higher
- .NET 5 or higher

For WPF applications using `QRCoder.Xaml`, target .NET Framework 4.6.2 or later, or .NET 6 or later on Windows.

### 2. System.Drawing renderers moved to a separate package and namespace

Install the [QRCoder.SystemDrawing](https://www.nuget.org/packages/QRCoder.SystemDrawing) NuGet package and add `using QRCoder.SystemDrawing;` to use the moved renderers and helpers.

| v1 type | v2 type |
|---------|---------|
| `QRCoder.QRCode` | `QRCoder.SystemDrawing.BitmapQRCode` |
| `QRCoder.QRCodeHelper` | `QRCoder.SystemDrawing.BitmapQRCodeHelper` |
| `QRCoder.ArtQRCode` | `QRCoder.SystemDrawing.ArtQRCode` |
| `QRCoder.ArtQRCodeHelper` | `QRCoder.SystemDrawing.ArtQRCodeHelper` |

### 3. Base64QRCode only supports PNG format

For PNG output, create `Base64QRCode` from `QRCodeData` and call `GetGraphic` without an `imgType` argument. The legacy image-type overloads and `Base64QRCode.ImageType` are obsolete. Requesting a format other than PNG through a legacy overload throws `NotSupportedException`.

If you passed a `Bitmap` icon to `Base64QRCode.GetGraphic`, render it with `BitmapQRCode.GetGraphic` and save the result as PNG before converting it to base64. Pass `iconBorderWidth: 6` if you relied on the v1 Base64 renderer's default icon border.

To produce base64-encoded JPEG output, render a bitmap and save it as JPEG before encoding it.

```csharp
using System.Drawing.Imaging;
using QRCoder;
using QRCoder.SystemDrawing;

// Generate QR code data
var qrCodeData = QRCodeGenerator.GenerateQrCode("Hello World", QRCodeGenerator.ECCLevel.Q);

// Use BitmapQRCode to get a bitmap
var qrCode = new BitmapQRCode(qrCodeData);
using var bitmap = qrCode.GetGraphic(20);

// Convert bitmap to JPEG byte array
using var ms = new MemoryStream();
bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
byte[] jpegBytes = ms.ToArray();

// Convert to base64
string base64String = Convert.ToBase64String(jpegBytes);
```

### 4. SvgQRCode logos must be PNG byte arrays or SVG strings

SvgQRCode logos now require PNG-encoded byte arrays or SVG strings instead of Bitmap instances. Use the SvgLogo constructor with either a byte array for PNG images or a string for SVG content.

```csharp
using System.Drawing;
using QRCoder;
using System.Drawing.Imaging;

// Convert a Bitmap to PNG byte array
using var bitmap = new Bitmap("logo.jpg");
using var ms = new MemoryStream();
bitmap.Save(ms, ImageFormat.Png);
byte[] pngBytes = ms.ToArray();

// Create SvgLogo with PNG byte array
var logo = new SvgQRCode.SvgLogo(pngBytes, iconSizePercent: 15);

// Generate QR code with logo
var qrCodeData = QRCodeGenerator.GenerateQrCode("Hello World", QRCodeGenerator.ECCLevel.Q);
var qrCode = new SvgQRCode(qrCodeData);
string svg = qrCode.GetGraphic(20, "#000000", "#ffffff", true, SvgQRCode.SizingMode.WidthHeightAttribute, logo);
```

### 5. Legacy code page registration

QRCoder v2 removes the `System.Text.Encoding.CodePages` dependency from the core package.

In v1, `PayloadGenerator.RussiaPaymentOrder` registered the provider automatically in `ToBytes()` and `ToString()` on .NET Core and .NET 5+. In v2, register it before using `CharacterSets.windows_1251` or `CharacterSets.koi8_r`. The default `CharacterSets.utf_8` works without registration.

The same setup applies when you select a legacy encoding such as `GirocodeEncoding.ISO_8859_2` for a `Girocode` payload or use `EciMode.Iso8859_2` to encode text.

Add the `System.Text.Encoding.CodePages` NuGet package to your app if `CodePagesEncodingProvider` is unavailable. Register the provider once at application startup, before serializing a payload or generating a QR code that uses one of these encodings.

```csharp
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
```

Pass the `RussiaPaymentOrder` or `Girocode` payload object directly to `QRCodeGenerator.GenerateQrCode()` to preserve its selected encoding. `RussiaPaymentOrder.ToString()` returns the original text before charset substitutions. For raw bytes, replace the removed `ToBytes()` method with `payment.TextEncoding.GetBytes(payment.ToString())`.

Without registration, a Windows-1251 payment order on .NET 6 throws this exception.

```text
System.ArgumentException: 'windows-1251' is not a supported encoding name. For information on defining a custom encoding, see the documentation for the Encoding.RegisterProvider method. (Parameter 'name')
```

### 6. COM activation and parameterless renderer constructors removed

Existing COM clients can continue using their v1.x integration or call v2 through their own COM-visible .NET wrapper.

Replace parameterless renderer construction and `SetQRCodeData` with a constructor that takes `QRCodeData`. If you implement a custom renderer, pass the data to the `AbstractQRCode` base constructor.

```csharp
using QRCoder;

var data = QRCodeGenerator.GenerateQrCode("Hello World", QRCodeGenerator.ECCLevel.Q);
var renderer = new PngByteQRCode(data);
byte[] png = renderer.GetGraphic(20);
```

### 7. Disposal removed from QR code generators, data, and renderers

Use regular local variables for `QRCodeGenerator`, `QRCodeData`, and built-in renderers, and remove calls to their `Dispose()` methods. You can reuse the same `QRCodeData` across renderers.

Continue disposing resources you own, such as a `Bitmap` returned by a System.Drawing renderer. If a custom subclass owns disposable resources, implement `IDisposable` on that subclass.

### 8. Compact ASCII renderer polarity

The compact ASCII renderer (`AsciiQRCode.GetGraphicSmall()` and the compact `AsciiQRCodeHelper.GetQRCode()` overload) now matches the full-size ASCII renderer's default polarity. Colors may appear reversed after upgrading. Verify the output and flip `invert` if needed.

### 9. Payment payloads take decimal amounts

Use `decimal` variables or literals such as `12.34m` for payment amounts. The legacy floating-point constructors are obsolete and require callers to supply all arguments that were previously optional.

| Payload | v1 input | v2 input |
|---------|----------|----------|
| `BitcoinAddress`, `BitcoinCashAddress`, `LitecoinAddress`, `BitcoinLikeCryptoCurrencyAddress` | `double? amount` | Optional `decimal? amount` in coins. The URI rounds to eight decimal places. Negative amounts and positive amounts too small to round to one atomic unit are rejected. |
| `SlovenianUpnQr` | `double amount` | `decimal amount` in euros in both constructors. The payload rounds to the nearest cent, with midpoint values rounded to even. |
| `MoneroTransaction` | `float? txAmount` | `decimal? txAmount` in XMR. A supplied amount must be positive and represent a whole number of atomic units, with up to 12 decimal places. |
| `RussiaPaymentOrder.OptionalFields.Sum` and `.AddAmount` | `string?` in kopecks | `decimal?` in rubles. Use `null` to omit the field. The payload still writes whole kopecks. |

When migrating stored Russian payment values, divide the original kopeck count by `100m`. For example, `Sum = "12345"` becomes `Sum = 123.45m` and still serializes as `Sum=12345`. The setters reject negative amounts, fractional kopecks, and values that exceed 18 digits of kopecks.

### 10. Monero metadata uses `Options`

Move `recipientName` to `Options.RecipientName` and `txDescription` to `Options.Description`. Use an integrated address if the payment requires an ID. The obsolete constructor throws if you pass a nonempty standalone `txPaymentId`.

```csharp
var payment = new PayloadGenerator.MoneroTransaction(address, 0.125m,
    new PayloadGenerator.MoneroTransaction.Options
    {
        RecipientName = "Example Shop",
        Description = "Invoice 123"
    });
```

If your app matches Monero URI strings, update it to accept `monero:address`. In v1, the payload used `monero://address`.

### 11. Geolocation takes numeric coordinates

Replace coordinate strings with `double` values in decimal degrees, for example `new PayloadGenerator.Geolocation(47.3768866, 8.541694)`. Coordinates must be finite and within ±90° latitude and ±180° longitude. The URI uses a period as the decimal separator and writes up to seven decimal places. The obsolete string constructor parses and validates its inputs using the same limits.

### 12. Enum string helpers removed

If your code uses `QRCoder.Extensions.CustomExtensions.GetStringValue()` or `QRCoder.Extensions.StringValueAttribute`, replace them with your own enum-to-string mapping. For example, map `SvgQRCode.SvgLogo.MediaType.PNG` to `image/png` and `SvgQRCode.SvgLogo.MediaType.SVG` to `image/svg+xml` when you need those MIME types in your own code.

### 13. Stricter payload validation and updated serialization

- **Swiss QR bills.** Use `SwissQrCode.Contact.WithStructuredAddress` for creditor and debtor addresses. `SwissQrCode` rejects combined addresses and checks the IBAN length and type as well as the payment reference format and checksum.
- **Girocode and Slovenian UPN QR.** Remove embedded line breaks from individual fields. `Girocode` requires a beneficiary name and limits the encoded payload to 331 bytes. For Girocode version `002`, supply the beneficiary bank's BIC if the IBAN country code is outside the European Economic Area (EEA), such as `CH` for Switzerland. Version `001` requires a BIC for every beneficiary. `SlovenianUpnQr` requires a purpose code of four ASCII letters.
- **Calendar events.** Supply timed `CalendarEvent` start and end values that are both UTC or both floating. The end must be on or after the start. Both formats now use CRLF and declare all-day dates with `VALUE=DATE`. The complete iCalendar format folds long lines and uses UTF-8 when you pass the payload to `QRCodeGenerator.GenerateQrCode()`.
- **Phone calls and standard SMS.** Pass full international numbers with a leading `+` and country calling code, such as `+12125550123`. For a local number, include a valid `phone-context`, such as `7042;phone-context=example.com`. `PhoneNumber` and `SMS` with the default `SMSEncoding.SMS` throw `ArgumentException` if a local number lacks a valid context. Standard SMS checks each recipient in a comma-separated list.
- **vCard 4.0 phone fields.** `ContactData` writes full international numbers and local numbers with a valid `phone-context` as `tel:` URIs with spaces removed. It writes display numbers such as `555 0123` as escaped text. Update any code that expects all home, mobile, or work numbers to use `VALUE=uri`.
- **Bitcoin testnet SegWit.** `BitcoinAddress` now puts `tb1…` addresses in the `tb` query parameter, as in `bitcoin:?tb=tb1…`. Update testnet URI parsers and expected payload strings to read the address from `tb`. Testnet wallets need support for this parameter to open these links. [BIP 321](https://bips.dev/321/#uris)
- **OTP, Wi-Fi, and MeCard.** Supply an account label or issuer and a valid Base32 secret for `OneTimePassword`, with a positive TOTP period or a nonnegative HOTP counter. `WiFi` requires a network name and a password for secured networks. MeCard requires a first name or last name.
- **BezahlCode contacts.** For `BezahlCode.AuthorityType.contact_v2`, pass a complete `account` and `bnc` pair or a complete `iban` and `bic` pair. Leave both fields of the unused pair empty. The constructor throws `BezahlCodeException` if neither pair is complete or if fields from both pairs are supplied.

### 14. Other renderer output changes

- Full-size `AsciiQRCode.GetGraphic()` and `GetLineByLineGraphic()` can produce different row counts with custom module strings. For example, four-character module strings with `repeatPerModule: 1` now use two rows per module instead of three.
- `PostscriptQRCode.GetGraphic` now computes its output dimensions from the visible module count when you pass `pointsPerModule` and `drawQuietZones: false`. Use a `Size` overload if your layout requires fixed dimensions.
- `ArtQRCode` draws custom finder artwork only over the top-left finder pattern for Micro QR codes. Refresh expected images that include the extra patterns from v1.

### 15. Standard QR codes identify UTF-8 text with ECI

`generator.CreateQrCode(text, eccLevel)` and `QRCodeGenerator.GenerateQrCode(text, eccLevel)` use compact numeric, alphanumeric, and Latin-1 encoding where possible. If the text cannot be represented in Latin-1, the generator encodes it in UTF-8 and writes Extended Channel Interpretation (ECI) assignment 26 so scanners can identify the encoding. The 12-bit ECI header can increase the minimum symbol version. If the text no longer fits your fixed version, raise `requestedVersion` or use automatic sizing.

`GenerateMicroQrCode` throws `ArgumentException` for text outside Latin-1. Use standard QR generation for that text.

The generator overloads with `forceUtf8` and `utf8BOM` are obsolete. The current `CreateQrCode` and `GenerateQrCode` text overloads accept optional `eciMode`, `textEncoding`, and `requestedVersion` settings. For automatic sizing, omit `requestedVersion` or pass `null` or `-1`.

Supplying `textEncoding` or an explicit ECI assignment puts the whole string into one byte-mode segment, even for numeric or alphanumeric input. This can also increase the required version. If a legacy call supplied an ECI assignment for text that used numeric or alphanumeric mode, omit the assignment to keep compact encoding.

When you supply `textEncoding` with `EciMode.Default`, Latin-1 uses no header, ISO-8859-2 uses ECI 4, and UTF-8 uses ECI 26. If you supply both an encoding and an explicit assignment, they must match. For encodings without a supported assignment, pass `EciMode.NoEci`.

To keep the old automatic encoding behavior, pass `EciMode.NoEci` by itself. The generator still uses compact modes for Latin-1 text and falls back to UTF-8 without an ECI header. To always use UTF-8, pass `EciMode.Utf8` to write the header or combine `Encoding.UTF8` with `EciMode.NoEci` to match `forceUtf8: true` with the old default ECI and no BOM.

```csharp
using System.Text;
using QRCoder;

var marked = QRCodeGenerator.GenerateQrCode("Café", QRCodeGenerator.ECCLevel.M,
    eciMode: QRCodeGenerator.EciMode.Utf8);
var unmarked = QRCodeGenerator.GenerateQrCode("Café", QRCodeGenerator.ECCLevel.M,
    eciMode: QRCodeGenerator.EciMode.NoEci, textEncoding: Encoding.UTF8);
```

The current overloads omit the byte-order mark. If you need a UTF-8 BOM, use either obsolete generator overload and supply all six arguments. To force unmarked UTF-8 with a BOM, pass `forceUtf8: true`, `utf8BOM: true`, and `eciMode: EciMode.Default`. Pass `requestedVersion: -1` for automatic sizing.

Pass payload objects directly to `GenerateQrCode` to apply their encoding settings. Custom payloads can override `TextEncoding` to force byte mode with their chosen encoding and `EciMode` to choose or suppress the header. `Girocode` and `RussiaPaymentOrder` use their declared encodings with no ECI because their payloads identify the encoding. `Girocode.ToString()` now returns the original text and enforces the 331-byte encoded size limit. The QR generator applies any character substitutions required by the declared encoding.

### 16. Renderer helpers with legacy encoding options

`GetQRCode` helper overloads with `forceUtf8` and `utf8BOM` are obsolete, even when you omit those arguments. Move encoding and version options to `QRCodeGenerator.GenerateQrCode`. Pass the resulting `QRCodeData` to the renderer constructor, then pass your rendering options to `GetGraphic`. For compact ASCII output, use `AsciiQRCode.GetGraphicSmall`.

The shorter `GetQRCode` overloads on `BitmapByteQRCodeHelper`, `PdfByteQRCodeHelper`, and `PngByteQRCodeHelper` remain available for default colors and encoding.

```csharp
using QRCoder;

var data = QRCodeGenerator.GenerateQrCode("Café", QRCodeGenerator.ECCLevel.M,
    eciMode: QRCodeGenerator.EciMode.Utf8, requestedVersion: 2);
byte[] png = new PngByteQRCode(data).GetGraphic(20,
    darkColorRgba: new byte[] { 24, 49, 83 },
    lightColorRgba: new byte[] { 255, 255, 255 });
```
