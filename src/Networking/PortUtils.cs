using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;

namespace SilverBullet.Extras;

/// <summary>
/// A helper class for working with port validation.
/// </summary>
public static class PortUtils
{
    #region Methods
    /// <summary>
    /// Validates a port number.
    /// </summary>
    /// <param name="port">The port number to validate.</param>
    /// <returns><see langword="true"/> if the port is within 0 to 65535; otherwise, <see langword="false"/>.</returns>
    public static bool ValidatePort(int port)
    {
        return port >= IPEndPoint.MinPort && port <= IPEndPoint.MaxPort;
    }

    /// <summary>
    /// Checks if a TCP port is in use by an active connection or a listener.
    /// </summary>
    /// <param name="port">The port number to check.</param>
    /// <returns><see langword="true"/> if the port is in use; otherwise, <see langword="false"/>.</returns>
    public static bool IsTcpPortInUse(int port)
    {
        var properties = IPGlobalProperties.GetIPGlobalProperties();

        // Connections alone miss sockets that are only listening.
        return properties.GetActiveTcpConnections().Any(c => c.LocalEndPoint.Port == port)
            || properties.GetActiveTcpListeners().Any(l => l.Port == port);
    }

    /// <summary>
    /// Parses a string to an integer port value.
    /// </summary>
    /// <param name="port">The string representing the port value.</param>
    /// <returns>The parsed integer value. The range is not validated; use <see cref="ValidatePort(int)"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="port"/> is not a valid integer.</exception>
    public static int ParsePort(string port)
    {
        ThrowHelper.ThrowIfInvalidArgument(
            !int.TryParse(port, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed),
            "Invalid port value!",
            nameof(port));

        return parsed;
    }
    #endregion
}
