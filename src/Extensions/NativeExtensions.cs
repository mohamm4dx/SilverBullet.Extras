using System.Runtime.InteropServices;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for native (unmanaged) interoperability operations,
/// including pointer reads, UTF-8 string conversion, and length calculation.
/// Intended for internal use in P/Invoke or native library integration.
/// </summary>
public static class NativeExtensions
{
    #region Methods
    /// <summary>
    /// Reads a UTF-8 string from an unmanaged pointer and then frees the memory block with <see cref="Marshal.FreeHGlobal(IntPtr)"/>.
    /// </summary>
    /// <param name="ptr">A pointer to a null-terminated UTF-8 string allocated with <see cref="Marshal.AllocHGlobal(int)"/>.
    /// After this call the pointer is invalid.</param>
    /// <returns>The string at the pointer, or an empty string if <paramref name="ptr"/> is zero.</returns>
    /// <remarks>
    /// Ownership: this method frees <paramref name="ptr"/>. Do not free it again, and do not use it after the call.
    /// To read a string without taking ownership, use <see cref="Marshal.PtrToStringUTF8(IntPtr)"/>.
    /// </remarks>
    public static string ToUtf8String(this IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            return string.Empty;

        var bytes = new byte[ptr.GetStringLength()];

        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = Marshal.ReadByte(ptr, i);
        }

        Marshal.FreeHGlobal(ptr);

        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Converts a string to a null-terminated UTF-8 block in unmanaged memory.
    /// </summary>
    /// <param name="value">The string to convert.</param>
    /// <returns>
    /// A pointer to memory allocated with <see cref="Marshal.AllocHGlobal(int)"/>, which the caller must free
    /// with <see cref="Marshal.FreeHGlobal(IntPtr)"/>. Returns <see cref="IntPtr.Zero"/> if <paramref name="value"/> is null or empty.
    /// </returns>
    public static IntPtr ToUnmanagedUtf8String(this string? value)
    {
        if (string.IsNullOrEmpty(value))
            return IntPtr.Zero;

        // The extra zero byte is the UTF-8 null terminator.
        byte[] utf8 = Encoding.UTF8.GetBytes(value);
        byte[] bytes = new byte[utf8.Length + 1];
        Buffer.BlockCopy(utf8, 0, bytes, 0, utf8.Length);

        IntPtr ptr = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, ptr, bytes.Length);
        return ptr;
    }

    /// <summary>
    /// Reads a 32-bit signed integer from an unmanaged pointer.
    /// </summary>
    /// <param name="ptr">The pointer to read from.</param>
    /// <returns>The integer value.</returns>
    /// <exception cref="ArgumentException"><paramref name="ptr"/> is zero.</exception>
    public static int ReadInt32(this IntPtr ptr)
    {
        ThrowHelper.ThrowIfInvalidArgument(ptr == IntPtr.Zero, "Pointer must not be zero.", nameof(ptr));
        return Marshal.ReadInt32(ptr);
    }

    /// <summary>
    /// Reads a 64-bit signed integer from an unmanaged pointer.
    /// </summary>
    /// <param name="ptr">The pointer to read from.</param>
    /// <returns>The long value.</returns>
    /// <exception cref="ArgumentException"><paramref name="ptr"/> is zero.</exception>
    public static long ReadInt64(this IntPtr ptr)
    {
        ThrowHelper.ThrowIfInvalidArgument(ptr == IntPtr.Zero, "Pointer must not be zero.", nameof(ptr));
        return Marshal.ReadInt64(ptr);
    }

    /// <summary>
    /// Reads a boolean from an unmanaged pointer as a 32-bit value (0 = false, non-zero = true).
    /// This matches the Win32 <c>BOOL</c> type. For a 1-byte C <c>bool</c>, use <see cref="Marshal.ReadByte(IntPtr)"/> instead.
    /// </summary>
    /// <param name="ptr">The pointer to read from.</param>
    /// <returns>The boolean value.</returns>
    /// <exception cref="ArgumentException"><paramref name="ptr"/> is zero.</exception>
    public static bool ReadBoolean(this IntPtr ptr)
    {
        ThrowHelper.ThrowIfInvalidArgument(ptr == IntPtr.Zero, "Pointer must not be zero.", nameof(ptr));
        return Marshal.ReadInt32(ptr) != 0;
    }

    /// <summary>
    /// Calculates the length of a null-terminated UTF-8 string in bytes, excluding the terminator.
    /// </summary>
    /// <param name="ptr">The pointer to the string.</param>
    /// <returns>The number of bytes before the null terminator, or 0 if <paramref name="ptr"/> is zero.</returns>
    public static int GetStringLength(this IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            return 0;

        int length = 0;
        while (Marshal.ReadByte(ptr, length) != 0)
            length++;

        return length;
    }
    #endregion
}
