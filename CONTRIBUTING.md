# Contributing

Use [Issues](https://github.com/mohamm4dx/SilverBullet.Extras/issues) for bugs and proposals, and submit [pull requests](https://github.com/mohamm4dx/SilverBullet.Extras/pulls) against `main`. For vulnerabilities follow [SECURITY.md](SECURITY.md) instead.

Document new public APIs with XML comments, update [the API reference](docs/API.md) and group related members with `#region` as in the surrounding code.

Build with the .NET 11 SDK using the commands in README.md. Keep the public contract consistent between targets. Include a regression test for a fix and state any compatibility impact. For a performance change, check equivalent outputs before comparing Release measurements and document the input and runtime. Do not commit credentials, build output or package binaries.
