namespace SilverBullet.Extras;

/// <summary>
/// Contains constant values, command codes, and status bytes defined in the SOCKS4 and SOCKS5 protocol specifications.
/// </summary>
public static class SocksProtocolConstants
{
    #region Constants
    // --- General ---
    /// <summary>
    /// The default port number for SOCKS proxy servers (usually 1080).
    /// </summary>
    public const int DefaultPort = 1080;

    // --- SOCKS4 ---
    /// <summary>
    /// The version number for SOCKS4 protocol (0x04).
    /// </summary>
    public const byte Socks4Version = 0x04;

    /// <summary>
    /// SOCKS4 Command: Connect (CONNECT) - Establishes a TCP connection to the target host.
    /// </summary>
    public const byte Socks4CommandConnect = 0x01;

    /// <summary>
    /// SOCKS4 Command: Bind (BIND) - Used for protocols requiring the server to accept incoming connections (e.g., FTP).
    /// </summary>
    public const byte Socks4CommandBind = 0x02;

    /// <summary>
    /// SOCKS4 Reply: Request Granted (0x5A) - The connection was successfully established.
    /// </summary>
    public const byte Socks4RequestGranted = 0x5A;

    /// <summary>
    /// SOCKS4 Reply: Request Rejected (0x5B) - The connection failed or was rejected.
    /// </summary>
    public const byte Socks4RequestRejected = 0x5B;

    /// <summary>
    /// SOCKS4 Reply: Request Rejected because SOCKS server cannot connect to identd on the client (0x5C).
    /// </summary>
    public const byte Socks4RequestRejectedNoIdentd = 0x5C;

    /// <summary>
    /// SOCKS4 Reply: Request Rejected because the client program and identd report different user-ids (0x5D).
    /// </summary>
    public const byte Socks4RequestRejectedIdMismatch = 0x5D;

    // SOCKS5
    /// <summary>
    /// The version number for SOCKS5 protocol (0x05).
    /// </summary>
    public const byte Socks5Version = 0x05;

    // --- Authentication Methods ---
    /// <summary>
    /// SOCKS5 Auth Method: No authentication required (0x00).
    /// </summary>
    public const byte Socks5AuthMethodNoAuth = 0x00;

    /// <summary>
    /// SOCKS5 Auth Method: GSSAPI (0x01).
    /// </summary>
    public const byte Socks5AuthMethodGssApi = 0x01;

    /// <summary>
    /// SOCKS5 Auth Method: Username/Password (0x02).
    /// </summary>
    public const byte Socks5AuthMethodUserPass = 0x02;

    /// <summary>
    /// SOCKS5 Auth Method: No acceptable methods were found (0xFF).
    /// </summary>
    public const byte Socks5AuthMethodNoAcceptable = 0xFF;

    // --- Commands ---
    /// <summary>
    /// SOCKS5 Command: Connect (0x01).
    /// </summary>
    public const byte Socks5CommandConnect = 0x01;

    /// <summary>
    /// SOCKS5 Command: Bind (0x02).
    /// </summary>
    public const byte Socks5CommandBind = 0x02;

    /// <summary>
    /// SOCKS5 Command: UDP Associate (0x03) - Establishes a UDP relay.
    /// </summary>
    public const byte Socks5CommandUdpAssociate = 0x03;

    // --- Address Types ---
    /// <summary>
    /// SOCKS5 Address Type: IPv4 (0x01) - 4 bytes.
    /// </summary>
    public const byte Socks5AddressTypeIPv4 = 0x01;

    /// <summary>
    /// SOCKS5 Address Type: Domain Name (0x03) - 1 byte length + string bytes.
    /// </summary>
    public const byte Socks5AddressTypeDomain = 0x03;

    /// <summary>
    /// SOCKS5 Address Type: IPv6 (0x04) - 16 bytes.
    /// </summary>
    public const byte Socks5AddressTypeIPv6 = 0x04;

    // --- Replies (Status Codes) ---
    /// <summary>
    /// SOCKS5 Reply: Succeeded (0x00).
    /// </summary>
    public const byte Socks5StatusSucceeded = 0x00;

    /// <summary>
    /// SOCKS5 Reply: General SOCKS server failure (0x01).
    /// </summary>
    public const byte Socks5StatusGeneralFailure = 0x01;

    /// <summary>
    /// SOCKS5 Reply: Connection not allowed by ruleset (0x02).
    /// </summary>
    public const byte Socks5StatusConnectionNotAllowed = 0x02;

    /// <summary>
    /// SOCKS5 Reply: Network unreachable (0x03).
    /// </summary>
    public const byte Socks5StatusNetworkUnreachable = 0x03;

    /// <summary>
    /// SOCKS5 Reply: Host unreachable (0x04).
    /// </summary>
    public const byte Socks5StatusHostUnreachable = 0x04;

    /// <summary>
    /// SOCKS5 Reply: Connection refused (0x05).
    /// </summary>
    public const byte Socks5StatusConnectionRefused = 0x05;

    /// <summary>
    /// SOCKS5 Reply: TTL expired (0x06).
    /// </summary>
    public const byte Socks5StatusTtlExpired = 0x06;

    /// <summary>
    /// SOCKS5 Reply: Command not supported (0x07).
    /// </summary>
    public const byte Socks5StatusCommandNotSupported = 0x07;

    /// <summary>
    /// SOCKS5 Reply: Address type not supported (0x08).
    /// </summary>
    public const byte Socks5StatusAddressTypeNotSupported = 0x08;
    #endregion
}
