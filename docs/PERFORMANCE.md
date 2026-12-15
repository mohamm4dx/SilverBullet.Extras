# Performance measurements

`benchmark.csv` is a single Linux x64 sandbox run with .NET SDK 11.0.101, runtime 11.0.1, Release, tiered compilation disabled. The harness checks output parity before timing. Each row reports the median of nine batches after three warm-up batches. Managed bytes are from `GC.GetAllocatedBytesForCurrentThread` and exclude setup, native allocations and other threads. Each batch uses the iteration count in the CSV. CPU time is not isolated; wall-clock numbers are indicative, not a guarantee or a CI threshold.

```sh
dotnet build benchmarks -c Release
DOTNET_TieredCompilation=0 dotnet benchmarks/bin/Release/net11.0/SilverBullet.Extras.Benchmarks.dll
```

The original rows reproduce the supplied algorithms for valid inputs: splitting a 4,608-character string with mixed LF/CRLF, creating an intermediate char array to encode 4,096 bytes, and decoding 8,192 hex digits using two-character substrings. Data generation uses seed 17. These are algorithm comparisons in one executable, not full builds of a previous package. The JSON and GZip rows have no baseline. Results do not measure the Standard asset. For a reliable comparison rerun on an idle machine, keep runtime settings identical and inspect allocations as well as time.
