# Getting started with SilverBullet.Extras

[Documentation](README.md) · [Public API](API.md) · [Troubleshooting](FAQ.md)

## Guard contracts

```csharp
static void Validate(string? name, int count, double ratio)
{
    ThrowHelper.ThrowIfNullOrWhiteSpace(name);
    ThrowHelper.ThrowIfNegativeOrZero(count);
    ThrowHelper.ThrowIfNotFinite(ratio);
    ThrowHelper.ThrowIfOutOfRange(ratio, 0d, 1d);
}
```

- C# 10+ supplies argument expressions on both targets. For complex expressions or sensitive literals pass `paramName:` explicitly. For string guards the second positional argument is a message format, not the name.
- `ThrowIf...` guards return on success. Boolean guards take a failure flag except `ThrowIfFalse`, which takes a required condition. A guard such as `ThrowIfDirectoryNotFound(!Directory.Exists(path), "Missing directory.")` does not inspect the file system itself.
- `Throw...` methods always throw. Factories such as `Argument(...)` only construct exceptions: use `throw ThrowHelper.Argument(...)`. Custom generic throws use public constructors via reflection; prefer typed guards when available.
- Range endpoints are inclusive. `ThrowIfOutOfRange<T>` compares in the inferred type and rejects `float` and `double` NaN, including NaN bounds. Pass all operands in the same type to avoid implicit widening. The four one-sided comparison guards follow `Comparer<T>.Default`; use `ThrowIfNotFinite` first if infinity or NaN must fail. Sign and zero guards take `double`.
- For collections `ThrowIfEmpty` distinguishes null from empty. `ThrowIfNullOrEmpty` uses `ArgumentException` for both and can advance a one-shot enumerable.
- `ThrowIfOutsideCurrentDirectory` checks lexical containment only, not symlinks or file access permissions.

**Migration from pre-release source:** replace `ThrowIfTrue` with `ThrowIfInvalidOperation`, `ThrowInvalidArgument` with `ThrowArgument`, `ThrowIfNotInRange` with `ThrowIfOutOfRange` (use named `paramName:`), and `ThrowIfNotInCWD` with `ThrowIfOutsideCurrentDirectory`. Use `ThrowIfNull(resource)` for null checks and `ThrowIfDisposed(isDisposed, objectName)` for actual state. `ThrowIfNotOneOf` now takes `paramName` then `message`. The four comparison guards use `(value, limit, paramName)` and throw `ArgumentOutOfRangeException`. Unsupported inner-exception parameters were removed; recompile consumers and review positional arguments, especially those before `params` arrays.

## Install

After the first NuGet publication, run this in your application directory:

```sh
dotnet add package SilverBullet.Extras --version 1.0.0
```

To try an unpublished build with the .NET 11 SDK, start from the repository root and create a disposable console app under the ignored `artifacts` directory:

```sh
dotnet pack src -c Release -o artifacts/feed
dotnet new console -o artifacts/demo -f net11.0
cd artifacts/demo
dotnet add package SilverBullet.Extras --version 1.0.0 --no-restore
dotnet restore --source ../feed --source https://api.nuget.org/v3/index.json --packages ../demo-cache
```

Replace `Program.cs` with the example below and run `dotnet run --no-restore`. All examples use the same public namespace, regardless of the source folder.

## A small end-to-end example

```csharp
using SilverBullet.Extras;

var label = 42.ToWords("fa");
var quantity = label.ToNumber("fa");
var json = new { Quantity = quantity }.SerializeCamelCase();
var compressed = json.Zip();
var result = compressed.Unzip(maxBytes: 4096).DeserializeObject<Dictionary<string, long>>();
Console.WriteLine($"{label} = {result!["quantity"]}");
```

Expected output: `چهل و دو = 42`. The dictionary lookup uses `quantity` because the writer used camel case. For typed models, configure the same naming policy on read and write. See [JSON contracts](JSON.md).

## Conversions

Append the following snippets to the console example. Keep the culture code consistent for a round trip and keep timestamp units explicit.

```csharp
long original = 1234L.ToWords("en").ToNumber("en");
long bytes = SizeConverter.ToBytes("1.5 MB"); // 1,572,864
long stamp = DateTime.UnixEpoch.AddTicks(-1).ToUnixTimeSeconds(); // -1
DateTime instant = stamp.FromUnixTimeSeconds();
```

`KB` and `KiB` both mean 1024 bytes here. Unix conversion interprets unspecified dates as UTC. Conversion to whole seconds loses fractions; use milliseconds if that is the unit expected by the receiving system.

## Localization and configurable output

See [text operations](TEXT.md) for `LocalizedText`, per-window WPF bindings, culture-specific formatting, `EncodingCatalog` groups, and ordered `TransformString` pipelines.

## Digit conversion

`"۰۰١۲".ToAsciiDigits()` returns `"0012"`; `"0012".ToPersianDigits()` returns `"۰۰۱۲"`. Both accept mixed ASCII, Persian and Arabic-Indic digits. Leading zeroes, punctuation, other scripts and whitespace are preserved. This is not numeric parsing or input validation. For nested JSON values, see [JSON Pointer](JSON.md#json-pointer).

## Bounded input and checksums

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await using var file = File.OpenRead("orders.json");
byte[] data = await file.ReadAllBytesAsync(1024 * 1024, timeout.Token);
file.Position = 0; // Seekable file; hash the entire file, not just the unread tail.
string checksum = await file.ComputeSha256HexAsync(timeout.Token);
```

- `ReadAllBytes(maxBytes)` and its async counterpart work from the current position without seeking. An exact fit succeeds at EOF. A negative limit throws `ArgumentOutOfRangeException`; overflow throws `InvalidDataException` after consuming one extra byte. Zero only accepts empty input. A limit caps payload size, not total allocated memory.
- Use a finite stream or a framed message: the EOF probe can wait on a live connection. Cancellation depends on the underlying stream. These methods never close or rewind the input.
- For large files, skip the byte-array read and hash directly. `ComputeSha256HexAsync` returns 64 uppercase hex characters. Compare with a digest from a trusted source; an untrusted checksum does not establish authenticity.

## Streams and compression

```csharp
using var input = new MemoryStream(new byte[] { 10, 20, 30 });
input.Position = 1;
var whole = input.ReadToEnd();    // 10, 20, 30; position restored to 1
var tail = input.ReadAllBytes();  // 20, 30; position now 3
Console.WriteLine(tail.ToHex()); // 141E

var encoded = "درود".Compress();
Console.WriteLine(encoded.Decompress(maxBytes: 64));
```

The caller owns the stream. A non-seekable stream cannot rewind. `Zip` returns binary GZip; `Compress` returns Base64 Deflate. Set an output limit appropriate to your application for both decoders. Handle `InvalidDataException` at the input boundary. The limit does not cap the original request size.

## Coordinate asynchronous work

```csharp
using var gate = new AsyncSemaphoreLock();
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
using (await gate.LockAsync(deadline.Token))
{
    await Task.Delay(1, deadline.Token); // replace with the protected operation
}
```

Share the same gate across operations that must not overlap. Dispose the acquired handle even when work fails; the `using` statement does that here. Dispose the gate only after all callers finish. For independent keys use `AsyncLocker`; for parallel reads and exclusive writes use `AsyncReadWriteLock` and pair each successful entry with its matching exit in `finally`.

## Choosing the next API

- [Text, paths and collections](API.md#extensions): `CountLines` includes a trailing empty line. `CountOccurrences` returns -1 for no match. `IsSubPathOf` compares paths lexically; it cannot enforce filesystem permissions.
- [Serialization](API.md#serialization): use a copy of the read-only options for custom converters. Do not opt secrets into private-member serialization.
- [Platform compatibility](FAQ.md): review Windows-only drawing APIs before deploying to Linux. The package is not a .NET Framework library.
