using System.Net;
using System.Net.Sockets;

namespace SilverBullet.Extras;

/// <summary>
/// A helper class for working with IP addresses and ports.
/// </summary>
public static class HostUtils
{
    #region Methods
    /// <summary>
    /// Converts a port number to an array of bytes.
    /// </summary>
    /// <param name="port">The port number to convert.</param>
    /// <returns>An array of bytes representing the port.</returns>
    public static byte[] GetPortBytes(int port)
    {
        var array = new byte[2];

        array[0] = (byte)(port / 256);
        array[1] = (byte)(port % 256);

        return array;
    }

    /// <summary>
    /// Asynchronously gets the IP address bytes for a given destination host.
    /// </summary>
    /// <param name="destinationHost">The destination host name or IP address.</param>
    /// <param name="preferIpv4">Whether to prefer IPv4 addresses if available.</param>
    /// <returns>The IP address bytes.</returns>
    public static async Task<byte[]> GetIPAddressBytesAsync(string destinationHost, bool preferIpv4 = true)
    {
        if (!IPAddress.TryParse(destinationHost, out var ipAddr))
        {
            try
            {
                var ips = await Dns.GetHostAddressesAsync(destinationHost).ConfigureAwait(false);

                if (ips.Length > 0)
                {
                    if (preferIpv4)
                    {
                        foreach (var ip in ips)
                        {
                            var ipBytes = ip.GetAddressBytes();
                            if (ipBytes.Length == 4)
                            {
                                return ipBytes;
                            }
                        }
                    }

                    ipAddr = ips[0];
                }
            }
            catch (Exception ex)
            {
                if (ex is SocketException || ex is ArgumentException)
                {
                    throw new WebException("Failed to get host address", ex);
                }

                throw;
            }
        }

        return (ipAddr ?? throw new WebException("Host has no addresses.")).GetAddressBytes();
    }

    /// <summary>
    /// Attempts to resolve the given host to an IP address. If the host is already a valid IP address, it returns the IP address.
    /// </summary>
    /// <param name="host">The hostname or IP address string.</param>
    /// <returns>The resolved IP address or the original IP if the host was already a valid IP address.</returns>
    public static IPAddress ResolveHostToIPAddress(string host)
    {
        // Try to parse the host as an IP address, otherwise resolve it using DNS
        return IPAddress.TryParse(host, out var ip) ?
            ip : Dns.GetHostAddresses(host)[0];
    }
    #endregion
}
