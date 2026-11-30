# Migration Guide: QRCoder v2

This guide helps you migrate from QRCoder v1.x to v2.x.

## New Features

_Coming soon - this section will be populated as new features are added to v2._

## Breaking Changes

### 1. Minimum framework version is now .NET Standard 2.0

Upgrade your project to one of the following frameworks if required:

- .NET Framework 4.6.2 or higher
- .NET Core 2.0 or higher
- .NET 5 or higher

### 2. System.Drawing renderers moved to a separate package and namespace

Install the [QRCoder.SystemDrawing](https://www.nuget.org/packages/QRCoder.SystemDrawing) NuGet package and add `using QRCoder.SystemDrawing;` to use the moved renderers and helpers.

| v1 type | v2 type |
|---------|---------|
| `QRCoder.QRCode` | `QRCoder.SystemDrawing.BitmapQRCode` |
| `QRCoder.QRCodeHelper` | `QRCoder.SystemDrawing.BitmapQRCodeHelper` |
| `QRCoder.ArtQRCode` | `QRCoder.SystemDrawing.ArtQRCode` |
| `QRCoder.ArtQRCodeHelper` | `QRCoder.SystemDrawing.ArtQRCodeHelper` |

### 3. Base64QRCode only supports PNG format

Base64QRCode now only supports PNG format. To use other image formats, use a different renderer and convert to base64:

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

The same setup applies to `PayloadGenerator.Girocode` when you select a legacy encoding such as `GirocodeEncoding.ISO_8859_2`.

Add the `System.Text.Encoding.CodePages` NuGet package to your app if `CodePagesEncodingProvider` is unavailable. Register the provider once at application startup, before serializing a payload that uses one of these encodings.

```csharp
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
```

For Windows-1251 and KOI8-R payment orders, pass the result of `ToBytes()` to `QRCodeGenerator.CreateQrCode()` to preserve the selected encoding.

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
