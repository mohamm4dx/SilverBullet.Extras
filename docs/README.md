# SilverBullet.Extras documentation

[Project home](https://github.com/mohamm4dx/SilverBullet.Extras/) · [Releases](https://github.com/mohamm4dx/SilverBullet.Extras/releases) · [Report a bug](https://github.com/mohamm4dx/SilverBullet.Extras/issues/new)

Start with the [installation and usage guide](GUIDE.md). For a method name, overload or source link, use the [public API reference](API.md). In Visual Studio, hover over a member to read the XML documentation installed with the package.

## Find a feature

| Task | Entry points |
| --- | --- |
| Bind localized labels in WPF | [Resource lookup and MVVM](TEXT.md#wpf-and-mvvm) |
| Filter encodings and transform output | [Encoding choices](TEXT.md#encoding-choices) · [Transformations](TEXT.md#ordered-transformations) |
| Read bounded streams or hash files | [Bounded input and checksums](GUIDE.md#bounded-input-and-checksums) |
| Normalize mixed Persian, Arabic-Indic and ASCII digits | [Digit conversion](GUIDE.md#digit-conversion) |
| Look up a nested JSON value without a model | [JSON Pointer](JSON.md#json-pointer) |
| Convert Persian or English number words, sizes and Unix timestamps | [Converters](API.md#converters) |
| Process strings, collections, paths, streams and compressed text | [Extensions](API.md#extensions) |
| Configure JSON contracts, dates, private members and naming policies | [JSON guide](JSON.md) · [Serialization](API.md#serialization) |
| Observe set changes and coordinate asynchronous work | [Collections](API.md#collections) · [Concurrency](API.md#concurrency) |
| Parse cookies, MIME headers and encoded text | [Networking](API.md#networking) · [Text](API.md#text) |
| Work with bits and numeric values | [Numerics](API.md#numerics) |
| Report failures and log application events | [Error handling](API.md#errorhandling) · [Exceptions](API.md#exceptions) · [Logging](API.md#logging) |
| Inspect types and platform capabilities | [Attributes](API.md#attributes) · [Runtime](API.md#runtime) · [Interop](API.md#interop) |
| Review compatibility helpers and their limitations | [Security APIs](API.md#security) · [Security policy](../SECURITY.md) |

## For maintainers

- [FAQ and troubleshooting](FAQ.md) — target selection, JSON and compression failures.
- [Performance](PERFORMANCE.md) — measurement setup and [raw results](benchmark.csv).
- [Contributing](../CONTRIBUTING.md) — build and review expectations. Local test logs: [.NET 11](test-net11.txt) and [.NET Standard 2.1 asset](test-standard.txt).
- [Release procedure](RELEASE.md) — first push, release tags and NuGet publishing. See also the [changelog](../CHANGELOG.md) and [MIT license](../LICENSE).
