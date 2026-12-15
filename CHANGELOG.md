# Changelog
# Changelog

## [1.0.0](https://github.com/mohamm4dx/SilverBullet.Extras/releases/tag/v1.0.0) — 2026-12-15

First package candidate. Targets .NET 11 and .NET Standard 2.1.

- Added `LocalizedText`, `LocalizedTextBinding`, `EncodingCatalog` and ordered `StringTransformation` pipelines. [WPF and configuration examples](docs/TEXT.md).
- Extended `EncodingResolver` to accept numeric code pages. The .NET 11 catalog registers the legacy code-page provider on first use; .NET Standard hosts supply their own provider.
- Added bounded `ReadAllBytes` and `ReadAllBytesAsync` for seekable and non-seekable streams. GZip and Deflate share the same synchronous limit checks.
- Added `ComputeSha256HexAsync` for streaming file checksums and `ToAsciiDigits` / `ToPersianDigits` for mixed-script identifiers.
- Added `JsonElement.TryGetByPointer` for nested JSON lookups with escaped keys and array indices. See [examples](docs/JSON.md#json-pointer).

- Consolidated `ThrowHelper` guards before the first release. See [guard contracts and migration notes](docs/GUIDE.md#guard-contracts). Fixed unsigned flag validation, range diagnostics, and the odd-length `FromHex` case when padding is disabled.
- Removed unnecessary `partial` modifiers from `StringExtensions`, `ScriptUtils` and `RegexPatternUtils`. Clarified nullable contracts and renamed the private script declaration pattern.
- Renamed `IsNullable()` to `IsNullableValueType()` and `IsNullableType()` to `CanBeNull()` without changing their results. `ReflectionCache.TotalCacheSize` now reads both counts under one lock.
- Included XML documentation for IntelliSense, a [usage guide](docs/GUIDE.md) and a [public API index](docs/API.md).
- Grouped library code and tests by feature. Moved `SocksProtocolConstants` from `SilverBullet.Extras.Common` to `SilverBullet.Extras`.
- Replaced the previous JSON dependency with System.Text.Json. Converter signatures, resolver setup and polymorphic payloads have changed; see docs/JSON.md.
- Added bounded GZip and Deflate decompression. Corrected stream position handling, Unicode URL chunk boundaries, negative Unix timestamps and lexical path comparisons.
- Reduced intermediate allocations in line counting, hexadecimal conversion and array operations. Added reproducible local microbenchmarks.
- Included English and Persian number round-trip tests, JSON contract tests and verification of both target assemblies.
