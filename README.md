# SilverBullet.Extras

[Repository](https://github.com/mohamm4dx/SilverBullet.Extras/) · [Guide](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/docs/GUIDE.md) · [API reference](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/docs/API.md) · [Documentation](https://github.com/mohamm4dx/SilverBullet.Extras/tree/main/docs) · [Issues](https://github.com/mohamm4dx/SilverBullet.Extras/issues) · [Releases](https://github.com/mohamm4dx/SilverBullet.Extras/releases)

Small .NET utilities for bilingual number conversion, text processing, JSON contracts, streams, collections and concurrency. The library ships `net11.0` and `netstandard2.1` assemblies under one namespace. It does not target .NET Framework. Bitmap and Graphics APIs use System.Drawing.Common and require Windows on modern .NET.

## Install

After publication, run `dotnet add package SilverBullet.Extras --version 1.0.0`. For local installation before publication, see the [guide](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/docs/GUIDE.md).

```csharp
using SilverBullet.Extras;

var words = 42.ToWords("fa");              // چهل و دو
long number = words.ToNumber("fa");       // 42
string json = new { ItemId = number }.SerializeCamelCase();
byte[] payload = json.Zip();
string text = payload.Unzip(maxBytes: 4096);
string hex = new byte[] { 0, 255 }.ToHex(); // 00FF
```

## Working with external input

```csharp
using System.Text.Json;
using SilverBullet.Extras;

using var input = "{\"orders\":[{\"code\":\"۰۰١۲\"}]}".ToMemoryStream();
byte[] bytes = await input.ReadAllBytesAsync(maxBytes: 65536);
using var doc = JsonDocument.Parse(bytes);
if (doc.RootElement.TryGetByPointer("/orders/0/code", out var code)
    && code.ValueKind == JsonValueKind.String)
{
    string id = code.GetString()!.ToAsciiDigits(); // "0012"
    Console.WriteLine(id.ToPersianDigits());      // ۰۰۱۲
}
```

For a file checksum, use `await stream.ComputeSha256HexAsync(cancellationToken)`. It hashes the remaining bytes without loading the entire file into memory. [More examples and limits](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/docs/GUIDE.md#bounded-input-and-checksums).

## Localization and output formatting

```csharp
using SilverBullet.Extras;

var save = LocalizedText.FromResource("Button.Save", "Save");
string label = save.Resolve((key, fallback) => key == "Button.Save" ? "ذخیره" : fallback);
var choices = EncodingCatalog.GetGroup(EncodingCatalog.GroupUnicode);
string output = " ab ۰١ ".TransformString(StringTransformation.Trim,
    StringTransformation.Uppercase, StringTransformation.AsciiDigits,
    StringTransformation.UrlEncode); // AB%2001
```

See [WPF bindings, resource lookup and encoding choices](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/docs/TEXT.md) for UI refresh, fallback rules and legacy code-page registration on .NET Standard.

## Contracts worth knowing

- `SerializeObject()` uses System.Text.Json defaults. Pass `SerializerUtils.GetJsonSerializerSettings()` to omit default values. Copy the options before editing them. No arbitrary CLR type activation from JSON.
- `Zip` returns GZip bytes; `Compress` returns Base64 Deflate. Supply a decompressed UTF-8 byte limit for external input. The matching decoders are `Unzip` and `Decompress`.
- `CountLines()` counts LF separators plus one, including a trailing blank line. `CountOccurrences()` counts non-overlapping ordinal matches and returns -1 for no match or an empty search term.
- `ReadAllBytes()` consumes the remaining stream. `ReadToEnd()` reads from the beginning and restores position when seekable. Neither closes the stream.
- `IsSubPathOf()` compares normalized paths, not symlink targets. It is not a filesystem access control check.
- `SizeConverter.ToBytes` treats KB and KiB as 1024 bytes for compatibility. Unix time helpers interpret unspecified DateTime values as UTC.

## Build from source

Open `SilverBullet.Extras.slnx` in a Visual Studio version that supports .NET 11. Solution Explorer groups the projects under `src`, `tests` and `benchmarks`. Workflows, documentation and repository files are under `.github`, `docs` and `Solution Items`.

For the command line, install the .NET 11 SDK and run from the repository root:

```sh
dotnet restore
dotnet build -c Release --no-restore -warnaserror
dotnet run -c Release --project tests --no-build
dotnet run -c Release --project tests -p:UseStandard=true
dotnet run -c Release --project benchmarks --no-build
dotnet pack src -c Release --no-build -o artifacts
```

Tests use the xUnit v3 executable runner, not a test adapter. Both runs use the .NET 11 runtime; each checks the actual loaded library target. See `docs/JSON.md`, `docs/PERFORMANCE.md`, `docs/RELEASE.md` and `CHANGELOG.md` in the source repository.

## Community & Support

Join the SilverBullet community to stay informed about new releases,
development updates, tutorials, and practical examples.

[![Telegram](https://img.shields.io/badge/Telegram-Join%20Channel-26A5E4?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/SilverBullet_Soft)
[![GitHub Discussions](https://img.shields.io/badge/GitHub-Discussions-8250DF?style=for-the-badge&logo=github&logoColor=white)](https://github.com/mohamm4dx/SilverBullet.Extras/discussions)
[![GitHub Issues](https://img.shields.io/badge/GitHub-Issues-238636?style=for-the-badge&logo=github&logoColor=white)](https://github.com/mohamm4dx/SilverBullet.Extras/issues)

- **Telegram** — Release announcements, news, and development updates.
- **Discussions** — Questions, ideas, and community conversations.
- **Issues** — Bug reports and feature requests.

## License

[MIT](https://github.com/mohamm4dx/SilverBullet.Extras/blob/main/LICENSE) · Copyright (c) 2026 SilverBullet Team contributors
