using System.IO.Compression;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>Compresses UTF-8 text to GZip bytes and decodes it with optional output limits.</summary>
public static class GZipExtensions
{
    #region Methods
    /// <summary>Copies the remaining bytes to the destination without closing either stream.</summary>
    public static void CopyTo(Stream src, Stream dest) => src.CopyTo(dest);

    /// <summary>Encodes text as UTF-8 and returns a complete GZip payload.</summary>
    public static byte[] Zip(this string str)
    {
        var bytes = Encoding.UTF8.GetBytes(str);
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true))
            gzip.Write(bytes, 0, bytes.Length);
        return output.ToArray();
    }

    /// <summary>Expands GZip bytes to text. Prefer the bounded overload for external data.</summary>
    public static string Unzip(this byte[] bytes) => Unzip(bytes, int.MaxValue);

    /// <summary>Expands GZip data while limiting UTF-8 bytes, not characters.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The byte limit is negative.</exception>
    /// <exception cref="InvalidDataException">The expanded payload exceeds the limit or the stream is invalid.</exception>
    public static string Unzip(this byte[] bytes, int maxBytes)
    {
        using var input = new MemoryStream(bytes, writable: false);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        return ReadText(gzip, maxBytes);
    }

    /// <summary>Checks each decompressed block before appending it to the UTF-8 buffer.</summary>
    internal static string ReadText(Stream source, int maxBytes)
    {
        using var output = new MemoryStream();
        source.CopyBounded(output, maxBytes);
        return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int)output.Length);
    }
    #endregion
}
