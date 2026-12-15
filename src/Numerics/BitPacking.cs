namespace SilverBullet.Extras;

/// <summary>
/// Provides methods for packing and unpacking data between byte arrays and integral types
/// in both big-endian and little-endian formats.
/// </summary>
public static class BitPacking
{
    #region Methods
    /// <summary>
    /// Converts four bytes from a byte array into a uint in big-endian format.
    /// </summary>
    /// <param name="bytes">The byte array containing the bytes to convert.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    /// <returns>A uint value represented by the specified bytes.</returns>
    public static uint UInt32FromBEBytes(byte[] bytes, int offset)
    {
        return
            (uint)bytes[offset + 0] << 24 |
            (uint)bytes[offset + 1] << 16 |
            (uint)bytes[offset + 2] << 8 |
            bytes[offset + 3];
    }

    /// <summary>
    /// Converts eight bytes from a byte array into a ulong in big-endian format.
    /// </summary>
    /// <param name="bytes">The byte array containing the bytes to convert.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    /// <returns>A ulong value represented by the specified bytes.</returns>
    public static ulong UInt64FromBEBytes(byte[] bytes, int offset)
    {
        return
            (ulong)bytes[offset + 0] << 56 |
            (ulong)bytes[offset + 1] << 48 |
            (ulong)bytes[offset + 2] << 40 |
            (ulong)bytes[offset + 3] << 32 |
            (ulong)bytes[offset + 4] << 24 |
            (ulong)bytes[offset + 5] << 16 |
            (ulong)bytes[offset + 6] << 8 |
            bytes[offset + 7];
    }

    /// <summary>
    /// Converts three bytes from a byte array into a uint in little-endian format.
    /// </summary>
    /// <param name="bytes">The byte array containing the bytes to convert.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    /// <returns>A uint value represented by the specified bytes.</returns>
    public static uint UInt24FromLEBytes(byte[] bytes, int offset)
    {
        return
            (uint)bytes[offset + 2] << 16 |
            (uint)bytes[offset + 1] << 8 |
            bytes[offset + 0];
    }

    /// <summary>
    /// Converts four bytes from a byte array into a uint in little-endian format.
    /// </summary>
    /// <param name="bytes">The byte array containing the bytes to convert.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    /// <returns>A uint value represented by the specified bytes.</returns>
    public static uint UInt32FromLEBytes(byte[] bytes, int offset)
    {
        return
            (uint)bytes[offset + 3] << 24 |
            UInt24FromLEBytes(bytes, offset);
    }

    /// <summary>
    /// Packs a uint value into a byte array in big-endian format.
    /// </summary>
    /// <param name="value">The uint value to pack.</param>
    /// <param name="bytes">The byte array to write the packed bytes into.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    public static void BEBytesFromUInt32(uint value, byte[] bytes, int offset)
    {
        bytes[offset + 0] = (byte)(value >> 24);
        bytes[offset + 1] = (byte)(value >> 16);
        bytes[offset + 2] = (byte)(value >> 8);
        bytes[offset + 3] = (byte)(value);
    }

    /// <summary>
    /// Packs a ulong value into a byte array in big-endian format.
    /// </summary>
    /// <param name="value">The ulong value to pack.</param>
    /// <param name="bytes">The byte array to write the packed bytes into.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    public static void BEBytesFromUInt64(ulong value, byte[] bytes, int offset)
    {
        bytes[offset + 0] = (byte)(value >> 56);
        bytes[offset + 1] = (byte)(value >> 48);
        bytes[offset + 2] = (byte)(value >> 40);
        bytes[offset + 3] = (byte)(value >> 32);
        bytes[offset + 4] = (byte)(value >> 24);
        bytes[offset + 5] = (byte)(value >> 16);
        bytes[offset + 6] = (byte)(value >> 8);
        bytes[offset + 7] = (byte)(value);
    }

    /// <summary>
    /// Packs a uint value into a byte array in little-endian format.
    /// </summary>
    /// <param name="value">The uint value to pack.</param>
    /// <param name="bytes">The byte array to write the packed bytes into.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    public static void LEBytesFromUInt24(uint value, byte[] bytes, int offset)
    {
        bytes[offset + 2] = (byte)(value >> 16);
        bytes[offset + 1] = (byte)(value >> 8);
        bytes[offset + 0] = (byte)(value);
    }

    /// <summary>
    /// Packs a uint value into a byte array in little-endian format.
    /// </summary>
    /// <param name="value">The uint value to pack.</param>
    /// <param name="bytes">The byte array to write the packed bytes into.</param>
    /// <param name="offset">The starting index in the byte array.</param>
    public static void LEBytesFromUInt32(uint value, byte[] bytes, int offset)
    {
        bytes[offset + 3] = (byte)(value >> 24);
        LEBytesFromUInt24(value, bytes, offset);
    }
    #endregion
}
