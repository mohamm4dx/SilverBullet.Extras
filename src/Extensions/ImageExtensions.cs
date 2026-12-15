using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for images.
/// </summary>
#if NET11_0_OR_GREATER
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
public static class ImageExtensions
{
    #region Fields
    /// <summary>
    /// List of allowed image file extensions.
    /// </summary>
    public static readonly List<string> AllowedExtensions = new List<string>
    {
        ".JPG",
        ".JPEG",
        ".JPE",
        ".BMP",
        ".ICO",
        ".PNG"
    };

    private static readonly HttpClient HttpClient = new();
    #endregion

    #region Methods
    /// <summary>
    /// Converts an image file at the specified path to a base64-encoded string.
    /// </summary>
    /// <param name="path">The path to the image file.</param>
    /// <returns>A base64-encoded string representing the image.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null, empty, or whitespace.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
    /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
    public static string ToBase64(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, paramName: nameof(path));

        var bytes = File.ReadAllBytes(path);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Converts an image to a new <see cref="Bitmap"/> with the specified pixel format.
    /// </summary>
    /// <param name="image">The image to convert.</param>
    /// <param name="pixelFormat">The target pixel format.</param>
    /// <returns>A new <see cref="Bitmap"/> with the specified pixel format.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static Bitmap ChangePixelFormat(this Image image, PixelFormat pixelFormat)
    {
        ThrowHelper.ThrowIfNull(image, nameof(image));

        using Bitmap orig = new(image);
        Bitmap clone = new(orig.Width, orig.Height, pixelFormat);
        try
        {
            using (Graphics gr = Graphics.FromImage(clone))
            {
                gr.DrawImage(orig, new Rectangle(0, 0, clone.Width, clone.Height));
            }
            return clone;
        }
        catch
        {
            clone.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Converts a <see cref="Bitmap"/> to a <see cref="MemoryStream"/>, positioned at the start.
    /// Saves in the bitmap's raw format when possible, otherwise in BMP.
    /// </summary>
    /// <param name="bmp">The bitmap to convert.</param>
    /// <returns>A <see cref="MemoryStream"/> containing the image data.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bmp"/> is null.</exception>
    public static MemoryStream ToMemoryStream(this Bitmap bmp)
    {
        ThrowHelper.ThrowIfNull(bmp, nameof(bmp));

        var ms = new MemoryStream();
        try
        {
            bmp.Save(ms, bmp.RawFormat);
        }
        catch (ExternalException)
        {
            // A failed save may leave partial data, so start over with a fresh stream.
            ms.Dispose();
            ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Bmp);
        }
        ms.Position = 0;
        return ms;
    }

    /// <summary>
    /// Converts an Image to a byte array using the specified format.
    /// </summary>
    /// <param name="image">The image to convert.</param>
    /// <param name="format">The image format to use (default is PNG).</param>
    /// <returns>A byte array representing the image.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static byte[] ToByteArray(this Image image, ImageFormat? format = null)
    {
        ThrowHelper.ThrowIfNull(image, nameof(image));

        using var ms = new MemoryStream();
        image.Save(ms, format ?? ImageFormat.Png);
        return ms.ToArray();
    }

    /// <summary>
    /// Copies the raw pixel data of a <see cref="Bitmap"/> into a byte array.
    /// Rows are copied in memory order, including any row padding (stride).
    /// </summary>
    /// <param name="image">The bitmap whose pixel data is copied.</param>
    /// <returns>A new byte array containing the pixel data. The caller owns this copy.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static byte[] ToBytes(this Bitmap image)
    {
        ThrowHelper.ThrowIfNull(image, nameof(image));

        var rect = new Rectangle(0, 0, image.Width, image.Height);
        BitmapData data = image.LockBits(rect, ImageLockMode.ReadOnly, image.PixelFormat);
        try
        {
            int stride = data.Stride;
            int absStride = Math.Abs(stride);
            // For bottom-up bitmaps (negative stride) the block starts at the last row in memory.
            IntPtr start = stride < 0 ? IntPtr.Add(data.Scan0, (image.Height - 1) * stride) : data.Scan0;

            var bytes = new byte[absStride * image.Height];
            Marshal.Copy(start, bytes, 0, bytes.Length);
            return bytes;
        }
        finally
        {
            image.UnlockBits(data);
        }
    }

    /// <summary>
    /// Decodes a base64-encoded string to a Bitmap.
    /// </summary>
    /// <param name="input">The base64-encoded string, optionally as a data URI.</param>
    /// <returns>A <see cref="Bitmap"/> representing the decoded image, independent of the source stream.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> is null.</exception>
    public static Bitmap Base64ToBmp(this string input)
    {
        ThrowHelper.ThrowIfNull(input, nameof(input));

        var bytes = Convert.FromBase64String(NormalizeBase64ForImage(input));
        using var ms = new MemoryStream(bytes, 0, bytes.Length);
        // GDI+ needs the source stream for the image's lifetime, so copy into a standalone bitmap.
        using var decoded = Image.FromStream(ms);
        return new Bitmap(decoded);
    }

    /// <summary>
    /// Creates a non-indexed bitmap image from the source bitmap, allowing for better image manipulation.
    /// This method draws the original bitmap onto a new 32-bit ARGB bitmap.
    /// </summary>
    /// <param name="bmp">The source bitmap image to convert.</param>
    /// <returns>A new <see cref="Bitmap"/> that is non-indexed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bmp"/> is null.</exception>
    public static Bitmap CreateNonIndexed(this Bitmap bmp)
    {
        ThrowHelper.ThrowIfNull(bmp, nameof(bmp));

        var outputBmp = new Bitmap(bmp.Width, bmp.Height);
        using Graphics graphics = Graphics.FromImage(outputBmp);
        graphics.DrawImage(bmp, 0, 0);
        return outputBmp;
    }

    /// <summary>
    /// Converts a Bitmap to a base64-encoded JPEG string.
    /// </summary>
    /// <param name="bmp">The bitmap to convert.</param>
    /// <returns>A base64-encoded string representing the image in JPEG format.</returns>
    /// <remarks>
    /// JPEG has no alpha channel, so transparent areas are not preserved.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bmp"/> is null.</exception>
    public static string ToBase64(this Bitmap bmp)
    {
        ThrowHelper.ThrowIfNull(bmp, nameof(bmp));

        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Jpeg);
        return Convert.ToBase64String(ms.ToArray());
    }

    /// <summary>
    /// Retrieves a stream from the specified URL.
    /// </summary>
    /// <param name="url">The URL to retrieve the stream from.</param>
    /// <returns>A <see cref="Stream"/> with the response body. The caller must dispose it.</returns>
    /// <exception cref="ArgumentException"><paramref name="url"/> is null, empty, or whitespace.</exception>
    /// <exception cref="HttpRequestException">Thrown when the request fails or returns a non-success status code.</exception>
    public static Stream GetStream(string url)
    {
        return GetStreamAsync(url).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Retrieves a stream from the specified URL.
    /// </summary>
    /// <param name="url">The URL to retrieve the stream from.</param>
    /// <returns>A task that returns a <see cref="Stream"/> with the response body. The caller must dispose it.</returns>
    /// <exception cref="ArgumentException"><paramref name="url"/> is null, empty, or whitespace.</exception>
    /// <exception cref="HttpRequestException">Thrown when the request fails or returns a non-success status code.</exception>
    public static async Task<Stream> GetStreamAsync(string url)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(url, paramName: nameof(url));

        // The response is intentionally not disposed here, because disposing it would close the returned stream.
        var response = await HttpClient.GetAsync(url).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
    }

    // --- Internal ---
    /// <summary>
    /// Fixes a base64-encoded image string by removing line breaks, spaces, escaped slashes, and any data URI prefix.
    /// </summary>
    /// <param name="image">base64 image</param>
    internal static string NormalizeBase64ForImage(this string image)
    {
        var builder = new StringBuilder(image, image.Length);
        builder.Replace("\r\n", string.Empty).Replace(" ", string.Empty);
        builder.Replace(@"\/", "/");

        var normalized = builder.ToString();
        int marker = normalized.IndexOf("base64,", StringComparison.Ordinal);
        return marker >= 0 ? normalized.Substring(marker + "base64,".Length) : normalized;
    }
    #endregion
}
