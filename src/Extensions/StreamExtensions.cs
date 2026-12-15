using System.Security.Cryptography;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Extension methods for <see cref="Stream"/>.
/// </summary>
public static class StreamExtensions
{
    #region Methods
    // --- Public API ---
    /// <summary>
    /// Reads the entire content of a seekable stream from its start, or from the current position if the stream cannot seek.
    /// Restores the original position of a seekable stream afterwards.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to read from.</param>
    /// <returns>A byte array containing the content of the <see cref="Stream"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    public static byte[] ReadToEnd(this Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream, nameof(stream));

        long originalPosition = 0;
        if (stream.CanSeek)
        {
            originalPosition = stream.Position;
            stream.Position = 0;
        }

        try
        {
            return stream.ReadAllBytes();
        }
        finally
        {
            if (stream.CanSeek)
            {
                stream.Position = originalPosition;
            }
        }
    }

    /// <summary>
    /// Reads all bytes from the stream from its current position and returns them as a byte array.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to read from.</param>
    /// <returns>A byte array containing the remaining content of the <see cref="Stream"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    /// <remarks>On success the stream is at end of input and remains open.</remarks>
    public static byte[] ReadAllBytes(this Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream, nameof(stream));

        // MemoryStream.ToArray ignores Position, so it is only valid from the start.
        if (stream is MemoryStream ms && ms.Position == 0)
        {
            ms.Position = ms.Length;
            return ms.ToArray();
        }

        // Pre-size the buffer when the remaining length is known to avoid internal resizing.
        long remaining = stream.CanSeek ? stream.Length - stream.Position : 0;
        int capacity = remaining > 0 && remaining <= 1024 * 1024 ? (int)remaining : 0;

        using var memoryStream = new MemoryStream(capacity);
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }

    /// <summary>Reads remaining bytes up to an inclusive limit. Leaves the stream open.</summary>
    /// <remarks>Reads at most one extra byte to detect overflow. Requires EOF to succeed.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The limit is negative.</exception>
    /// <exception cref="InvalidDataException">Input exceeds the limit.</exception>
    public static byte[] ReadAllBytes(this Stream stream, int maxBytes)
    {
        using var output = new MemoryStream();
        stream.CopyBounded(output, maxBytes);
        return output.ToArray();
    }

    /// <summary>Reads remaining bytes asynchronously up to an inclusive limit, leaving the stream open.</summary>
    /// <remarks>Reads at most one extra byte to detect overflow. Requires EOF to succeed.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The limit is negative.</exception>
    /// <exception cref="InvalidDataException">Input exceeds the limit.</exception>
    public static async Task<byte[]> ReadAllBytesAsync(this Stream stream, int maxBytes, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(stream);
        ThrowHelper.ThrowIfNegative(maxBytes);
        cancellationToken.ThrowIfCancellationRequested();
        using var output = new MemoryStream();
        var buffer = new byte[RequestSize(8192, maxBytes)];
        int remaining = maxBytes;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int count = await stream.ReadAsync(buffer.AsMemory(0, RequestSize(buffer.Length, remaining)), cancellationToken).ConfigureAwait(false);
            if (count == 0) return output.ToArray();
            AppendBounded(output, buffer.AsSpan(0, count), ref remaining);
        }
    }

    /// <summary>Returns the uppercase SHA-256 hex digest of the remaining bytes without buffering the entire stream.</summary>
    /// <remarks>Leaves the stream open at EOF on success. A digest alone does not authenticate the source.</remarks>
    public static async Task<string> ComputeSha256HexAsync(this Stream stream, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(stream);
        cancellationToken.ThrowIfCancellationRequested();
#if NET6_0_OR_GREATER
        return (await SHA256.HashDataAsync(stream, cancellationToken).ConfigureAwait(false)).ToHex();
#else
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[16384];
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int count = await stream.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            if (count == 0) return hash.GetHashAndReset().ToHex();
            hash.AppendData(buffer, 0, count);
        }
#endif
    }

    internal static void CopyBounded(this Stream stream, MemoryStream output, int maxBytes)
    {
        ThrowHelper.ThrowIfNull(stream);
        ThrowHelper.ThrowIfNegative(maxBytes);
        Span<byte> buffer = stackalloc byte[4096];
        int remaining = maxBytes;
        while (true)
        {
            int count = stream.Read(buffer[..RequestSize(buffer.Length, remaining)]);
            if (count == 0) return;
            AppendBounded(output, buffer[..count], ref remaining);
        }
    }

    // Probe for EOF without overflowing when the limit is int.MaxValue.
    private static int RequestSize(int capacity, int remaining) => remaining < capacity ? remaining + 1 : capacity;

    private static void AppendBounded(MemoryStream output, ReadOnlySpan<byte> data, ref int remaining)
    {
        if (data.Length > remaining) throw new InvalidDataException("Data exceeds the byte limit.");
        output.Write(data);
        remaining -= data.Length;
    }

    /// <summary>
    /// Converts the remaining content of the <see cref="Stream"/> to a Base64 encoded string.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to convert.</param>
    /// <returns>The Base64 encoded string representing the content of the <see cref="Stream"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    public static string ConvertToBase64(this Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream, nameof(stream));

        if (stream.GetType() == typeof(MemoryStream) && stream is MemoryStream memory && memory.TryGetBuffer(out var segment))
        {
            long position = memory.Position;
            if (position >= segment.Count) return string.Empty;
            string text = Convert.ToBase64String(segment.Array!, segment.Offset + (int)position, segment.Count - (int)position);
            if (position != 0) memory.Position = memory.Length;
            return text;
        }
        return Convert.ToBase64String(stream.ReadAllBytes());
    }

    /// <summary>
    /// Reads a line from the <see cref="Stream"/>, ending at CRLF or LF. The line terminator is not included.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> from which the line is to be read.</param>
    /// <returns>The line as a byte array, or <see langword="null"/> if no bytes were readable.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> is null.</exception>
    /// <remarks>Reads one byte at a time, so a buffered stream is recommended.</remarks>
    public static byte[]? ReadLineAsBytes(this Stream stream)
    {
        ThrowHelper.ThrowIfNull(stream, nameof(stream));

        using var ms = new MemoryStream();
        while (true)
        {
            int justRead = stream.ReadByte();

            if (justRead == -1)
            {
                if (ms.Length > 0)
                {
                    break;
                }

                return null;
            }

            char readChar = (char)justRead;

            // Do not write \r or \n.
            if (readChar != '\r' && readChar != '\n')
            {
                ms.WriteByte((byte)justRead);
            }

            if (readChar == '\n')
            {
                break;
            }
        }

        return ms.ToArray();
    }

    /// <summary>
    /// Converts the input string into a new <see cref="MemoryStream"/>.
    /// </summary>
    /// <param name="str">The input string to convert.</param>
    /// <param name="encoding">The encoding used to write the string. Defaults to <see cref="Encoding.UTF8"/> if null.</param>
    /// <returns>A writable <see cref="MemoryStream"/> containing the encoded bytes, positioned at 0.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="str"/> is null.</exception>
    public static MemoryStream ToMemoryStream(this string str, Encoding? encoding = null)
    {
        ThrowHelper.ThrowIfNull(str, nameof(str));

        encoding ??= Encoding.UTF8;

        // Encoding directly into the stream's buffer avoids a StreamWriter and its flush.
        return new MemoryStream(encoding.GetBytes(str));
    }

    /// <summary>
    /// Reads a line from the <see cref="Stream"/> and decodes it. See <see cref="ReadLineAsBytes"/> for line rules.
    /// </summary>
    /// <param name="stream">The <see cref="Stream"/> to read from.</param>
    /// <param name="encoding">The encoding used to decode the line.</param>
    /// <returns>The decoded line, or <see langword="null"/> if nothing could be read.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="stream"/> or <paramref name="encoding"/> is null.</exception>
    public static string? ReadLineAsString(this Stream stream, Encoding encoding)
    {
        ThrowHelper.ThrowIfNull(stream, nameof(stream));
        ThrowHelper.ThrowIfNull(encoding, nameof(encoding));

        byte[]? readFromStream = stream.ReadLineAsBytes();
        return readFromStream != null ? encoding.GetString(readFromStream) : null;
    }
    #endregion
}
