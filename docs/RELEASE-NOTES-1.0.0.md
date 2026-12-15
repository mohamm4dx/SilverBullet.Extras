# SilverBullet.Extras 1.0.0

The first release brings bilingual number conversion, text and stream utilities, System.Text.Json contracts, collection helpers and concurrency tools together in one package.

## Highlights

- Bind translated labels with `LocalizedTextBinding` and refresh them on language changes without referencing WPF in the library.
- Select encodings by stable key or group, and compose string transformations in order. [Text and WPF guide](https://github.com/mohamm4dx/SilverBullet.Extras/blob/v1.0.0/docs/TEXT.md).
- Convert English and Persian number words and normalize mixed Persian, Arabic-Indic and ASCII digits without losing leading zeroes.
- Read streams with explicit byte limits, use cancellation with async reads, and compute SHA-256 checksums without buffering entire files.
- Navigate nested JSON with JSON Pointer and distinguish missing values from explicit JSON nulls.
- Limit expanded GZip and Deflate payloads. Validate arguments with typed guards and caller-expression support.

## Install

```sh
dotnet add package SilverBullet.Extras --version 1.0.0
```

Use `using SilverBullet.Extras;`. The package targets `net11.0` and `netstandard2.1`, not .NET Framework. Bitmap and Graphics APIs require Windows on modern .NET. Users migrating from pre-release source should review the [changelog](https://github.com/mohamm4dx/SilverBullet.Extras/blob/v1.0.0/CHANGELOG.md), particularly JSON and guard contracts.

[Usage guide](https://github.com/mohamm4dx/SilverBullet.Extras/blob/v1.0.0/docs/GUIDE.md) · [API reference](https://github.com/mohamm4dx/SilverBullet.Extras/blob/v1.0.0/docs/API.md)
