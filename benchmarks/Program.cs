using System.Diagnostics;
using System.Globalization;
using SilverBullet.Extras;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var data = new byte[4096];
new Random(17).NextBytes(data);
var hex = Convert.ToHexString(data);
var text = string.Concat(Enumerable.Repeat("one\r\ntwo\n", 512));
var compressed = text.Zip();
var model = new { Value = 42, Name = "sample" };
if (OriginalHex(data) != data.ToHex() || !OriginalDecode(hex).SequenceEqual(hex.ToByteArray()) || OriginalLines(text) != text.CountLines())
    throw new InvalidOperationException("Baseline mismatch");
Console.WriteLine("operation,median_ns_per_op,median_bytes_per_op,iterations_per_sample");
Measure("lines_original", () => OriginalLines(text), 500);
Measure("lines_current", () => text.CountLines(), 10000);
Measure("encode_original", () => OriginalHex(data), 500);
Measure("encode_current", () => data.ToHex(), 500);
Measure("decode_original", () => OriginalDecode(hex), 100);
Measure("decode_current", () => hex.ToByteArray(), 1000);
Measure("json_current", () => model.SerializeCamelCase(), 5000);
Measure("gzip_read_current", () => compressed.Unzip(text.Length), 500);

static int OriginalLines(string input) => input.Split(["\r\n", "\n"], StringSplitOptions.None).Length;
static string OriginalHex(byte[] bytes)
{
    static char Digit(int n) => (char)(n < 10 ? '0' + n : 'A' + n - 10);
    var chars = new char[bytes.Length * 2];
    for (int i = 0; i < bytes.Length; i++)
    {
        chars[i*2] = Digit(bytes[i] >> 4);
        chars[i*2+1] = Digit(bytes[i] & 15);
    }
    return new string(chars);
}
static byte[] OriginalDecode(string hex)
{
    var bytes = new byte[hex.Length / 2];
    for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i*2,2),16);
    return bytes;
}
static void Measure<T>(string name, Func<T> work, int iterations)
{
    var time = new double[9];
    var bytes = new double[9];
    T? last = default;
    for (int sample = -3; sample < time.Length; sample++)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < iterations; i++) last = work();
        var elapsed = Stopwatch.GetElapsedTime(start);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        GC.KeepAlive(last);
        if (sample < 0) continue;
        time[sample] = elapsed.TotalNanoseconds / iterations;
        bytes[sample] = (double)allocated / iterations;
    }
    Array.Sort(time);
    Array.Sort(bytes);
    Console.WriteLine($"{name},{time[4]:F1},{bytes[4]:F1},{iterations}");
}
