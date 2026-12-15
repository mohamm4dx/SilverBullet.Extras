# FAQ and troubleshooting

[Documentation](README.md) · [Usage guide](GUIDE.md) · [API reference](API.md)

### Which assembly will NuGet choose?

A .NET 11 app normally selects `lib/net11.0`. Compatible older .NET targets can select `lib/netstandard2.1`. Check your project's `obj/project.assets.json` under `targets` for the actual selection. .NET Framework does not implement .NET Standard 2.1. Testing the Standard assembly on .NET 11 does not prove compatibility with every consumer runtime.

### Why is a local package still showing an old API?

NuGet caches packages by ID and version. Test rebuilds of an unpublished version with an isolated packages directory, for example `dotnet restore --packages ./artifacts/isolated-cache --force`. Use `dotnet run --no-restore` afterwards. Once published, ship changes under a new version.

### Why does an extension method not appear?

Check the package reference in the calling project and import `SilverBullet.Extras`. If a framework extension collides with a helper, call its static class directly, for example `StreamExtensions.ReadAllBytes(stream)`. Use a type alias if both `System.Numerics.BitOperations` and `SilverBullet.Extras.BitOperations` are imported.

### Why do JSON fields disappear or read back as zero?

Check casing, property visibility and your options. The compact preset skips default values, whereas parameterless `SerializeObject()` does not use that preset. `SerializeCamelCase()` changes output names, not the default input matching policy. See [JSON contracts](JSON.md).

### Why does decompression fail?

Keep `Zip` with `Unzip` and `Compress` with `Decompress`. The first format is binary GZip; the second is Base64-encoded Deflate. A byte limit applies to decoded UTF-8 bytes, not characters. Check transport corruption and expected size rather than silently retrying without a limit.

### Can I rely on path checks or random helpers for security?

No. A lexical path check cannot establish where a symlink resolves. Use operating-system access controls. For secrets use `System.Security.Cryptography.RandomNumberGenerator`, not `Randomizer` or `FakeRNG`. Legacy authentication utilities are for interoperability, not new authentication designs.

### Why do image methods fail on Linux?

The bitmap and graphics helpers rely on System.Drawing.Common, supported on Windows on modern .NET. Keep these calls in a Windows-specific path. Native interop also depends on operating system, architecture and installed libraries.

### Where should I report a problem?

For ordinary bugs, [open an issue](https://github.com/mohamm4dx/SilverBullet.Extras/issues/new) with the package version, runtime, OS and minimal example. For sensitive issues follow [the security policy](../SECURITY.md) instead.
