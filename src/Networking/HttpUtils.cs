using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Provides utility methods for working with the HTTP protocol.
/// </summary>
public static class HttpUtils
{
    #region Constants
    /// <summary>
    /// Represents a new line in the HTTP protocol.
    /// </summary>
    public const string NewLine = "\r\n";
    #endregion

    #region Fields
    /// <summary>
    /// A certificate validation callback that accepts every certificate.
    /// Using it disables TLS server authentication.
    /// </summary>
    public static readonly RemoteCertificateValidationCallback AcceptAllCertificationsCallback = AcceptAllCertifications;

    /// <summary>
    /// Represents a dictionary of file extensions and their corresponding MIME types.
    /// Keys are compared case-insensitively.
    /// </summary>
    public static readonly Dictionary<string, string> MimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
    {
      ".323",
      "text/h323"
    }, {
      ".aaf",
      "application/octet-stream"
    }, {
      ".aca",
      "application/octet-stream"
    }, {
      ".accdb",
      "application/msaccess"
    }, {
      ".accde",
      "application/msaccess"
    }, {
      ".accdt",
      "application/msaccess"
    }, {
      ".acx",
      "application/internet-property-stream"
    }, {
      ".afm",
      "application/octet-stream"
    }, {
      ".ai",
      "application/postscript"
    }, {
      ".aif",
      "audio/x-aiff"
    }, {
      ".aifc",
      "audio/aiff"
    }, {
      ".aiff",
      "audio/aiff"
    }, {
      ".application",
      "application/x-ms-application"
    }, {
      ".art",
      "image/x-jg"
    }, {
      ".asd",
      "application/octet-stream"
    }, {
      ".asf",
      "video/x-ms-asf"
    }, {
      ".asi",
      "application/octet-stream"
    }, {
      ".asm",
      "text/plain"
    }, {
      ".asr",
      "video/x-ms-asf"
    }, {
      ".asx",
      "video/x-ms-asf"
    }, {
      ".atom",
      "application/atom+xml"
    }, {
      ".au",
      "audio/basic"
    }, {
      ".avi",
      "video/x-msvideo"
    }, {
      ".axs",
      "application/olescript"
    }, {
      ".bas",
      "text/plain"
    }, {
      ".bcpio",
      "application/x-bcpio"
    }, {
      ".bin",
      "application/octet-stream"
    }, {
      ".bmp",
      "image/bmp"
    }, {
      ".c",
      "text/plain"
    }, {
      ".cab",
      "application/octet-stream"
    }, {
      ".calx",
      "application/vnd.ms-office.calx"
    }, {
      ".cat",
      "application/vnd.ms-pki.seccat"
    }, {
      ".cdf",
      "application/x-cdf"
    }, {
      ".chm",
      "application/octet-stream"
    }, {
      ".class",
      "application/x-java-applet"
    }, {
      ".clp",
      "application/x-msclip"
    }, {
      ".cmx",
      "image/x-cmx"
    }, {
      ".cnf",
      "text/plain"
    }, {
      ".cod",
      "image/cis-cod"
    }, {
      ".cpio",
      "application/x-cpio"
    }, {
      ".cpp",
      "text/plain"
    }, {
      ".crd",
      "application/x-mscardfile"
    }, {
      ".crl",
      "application/pkix-crl"
    }, {
      ".crt",
      "application/x-x509-ca-cert"
    }, {
      ".csh",
      "application/x-csh"
    }, {
      ".css",
      "text/css"
    }, {
      ".csv",
      "application/octet-stream"
    }, {
      ".cur",
      "application/octet-stream"
    }, {
      ".dcr",
      "application/x-director"
    }, {
      ".deploy",
      "application/octet-stream"
    }, {
      ".der",
      "application/x-x509-ca-cert"
    }, {
      ".dib",
      "image/bmp"
    }, {
      ".dir",
      "application/x-director"
    }, {
      ".disco",
      "text/xml"
    }, {
      ".dll",
      "application/x-msdownload"
    }, {
      ".dll.config",
      "text/xml"
    }, {
      ".dlm",
      "text/dlm"
    }, {
      ".doc",
      "application/msword"
    }, {
      ".docm",
      "application/vnd.ms-word.document.macroEnabled.12"
    }, {
      ".docx",
      "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    }, {
      ".dot",
      "application/msword"
    }, {
      ".dotm",
      "application/vnd.ms-word.template.macroEnabled.12"
    }, {
      ".dotx",
      "application/vnd.openxmlformats-officedocument.wordprocessingml.template"
    }, {
      ".dsp",
      "application/octet-stream"
    }, {
      ".dtd",
      "text/xml"
    }, {
      ".dvi",
      "application/x-dvi"
    }, {
      ".dwf",
      "drawing/x-dwf"
    }, {
      ".dwp",
      "application/octet-stream"
    }, {
      ".dxr",
      "application/x-director"
    }, {
      ".eml",
      "message/rfc822"
    }, {
      ".emz",
      "application/octet-stream"
    }, {
      ".eot",
      "application/octet-stream"
    }, {
      ".eps",
      "application/postscript"
    }, {
      ".etx",
      "text/x-setext"
    }, {
      ".evy",
      "application/envoy"
    }, {
      ".exe",
      "application/octet-stream"
    }, {
      ".exe.config",
      "text/xml"
    }, {
      ".fdf",
      "application/vnd.fdf"
    }, {
      ".fif",
      "application/fractals"
    }, {
      ".fla",
      "application/octet-stream"
    }, {
      ".flr",
      "x-world/x-vrml"
    }, {
      ".flv",
      "video/x-flv"
    }, {
      ".gif",
      "image/gif"
    }, {
      ".gtar",
      "application/x-gtar"
    }, {
      ".gz",
      "application/x-gzip"
    }, {
      ".h",
      "text/plain"
    }, {
      ".hdf",
      "application/x-hdf"
    }, {
      ".hdml",
      "text/x-hdml"
    }, {
      ".hhc",
      "application/x-oleobject"
    }, {
      ".hhk",
      "application/octet-stream"
    }, {
      ".hhp",
      "application/octet-stream"
    }, {
      ".hlp",
      "application/winhlp"
    }, {
      ".hqx",
      "application/mac-binhex40"
    }, {
      ".hta",
      "application/hta"
    }, {
      ".htc",
      "text/x-component"
    }, {
      ".htm",
      "text/html"
    }, {
      ".html",
      "text/html"
    }, {
      ".htt",
      "text/webviewhtml"
    }, {
      ".hxt",
      "text/html"
    }, {
      ".ico",
      "image/x-icon"
    }, {
      ".ics",
      "application/octet-stream"
    }, {
      ".ief",
      "image/ief"
    }, {
      ".iii",
      "application/x-iphone"
    }, {
      ".inf",
      "application/octet-stream"
    }, {
      ".ins",
      "application/x-internet-signup"
    }, {
      ".isp",
      "application/x-internet-signup"
    }, {
      ".IVF",
      "video/x-ivf"
    }, {
      ".jar",
      "application/java-archive"
    }, {
      ".java",
      "application/octet-stream"
    }, {
      ".jck",
      "application/liquidmotion"
    }, {
      ".jcz",
      "application/liquidmotion"
    }, {
      ".jfif",
      "image/pjpeg"
    }, {
      ".jpb",
      "application/octet-stream"
    }, {
      ".jpe",
      "image/jpeg"
    }, {
      ".jpeg",
      "image/jpeg"
    }, {
      ".jpg",
      "image/jpeg"
    }, {
      ".js",
      "application/x-javascript"
    }, {
      ".jsx",
      "text/jscript"
    }, {
      ".latex",
      "application/x-latex"
    }, {
      ".lit",
      "application/x-ms-reader"
    }, {
      ".lpk",
      "application/octet-stream"
    }, {
      ".lsf",
      "video/x-la-asf"
    }, {
      ".lsx",
      "video/x-la-asf"
    }, {
      ".lzh",
      "application/octet-stream"
    }, {
      ".m13",
      "application/x-msmediaview"
    }, {
      ".m14",
      "application/x-msmediaview"
    }, {
      ".m1v",
      "video/mpeg"
    }, {
      ".m3u",
      "audio/x-mpegurl"
    }, {
      ".man",
      "application/x-troff-man"
    }, {
      ".manifest",
      "application/x-ms-manifest"
    }, {
      ".map",
      "text/plain"
    }, {
      ".mdb",
      "application/x-msaccess"
    }, {
      ".mdp",
      "application/octet-stream"
    }, {
      ".me",
      "application/x-troff-me"
    }, {
      ".mht",
      "message/rfc822"
    }, {
      ".mhtml",
      "message/rfc822"
    }, {
      ".mid",
      "audio/mid"
    }, {
      ".midi",
      "audio/mid"
    }, {
      ".mix",
      "application/octet-stream"
    }, {
      ".mmf",
      "application/x-smaf"
    }, {
      ".mno",
      "text/xml"
    }, {
      ".mny",
      "application/x-msmoney"
    }, {
      ".mov",
      "video/quicktime"
    }, {
      ".movie",
      "video/x-sgi-movie"
    }, {
      ".mp2",
      "video/mpeg"
    }, {
      ".mp3",
      "audio/mpeg"
    }, {
      ".mpa",
      "video/mpeg"
    }, {
      ".mpe",
      "video/mpeg"
    }, {
      ".mpeg",
      "video/mpeg"
    }, {
      ".mpg",
      "video/mpeg"
    }, {
      ".mpp",
      "application/vnd.ms-project"
    }, {
      ".mpv2",
      "video/mpeg"
    }, {
      ".ms",
      "application/x-troff-ms"
    }, {
      ".msi",
      "application/octet-stream"
    }, {
      ".mso",
      "application/octet-stream"
    }, {
      ".mvb",
      "application/x-msmediaview"
    }, {
      ".mvc",
      "application/x-miva-compiled"
    }, {
      ".nc",
      "application/x-netcdf"
    }, {
      ".nsc",
      "video/x-ms-asf"
    }, {
      ".nws",
      "message/rfc822"
    }, {
      ".ocx",
      "application/octet-stream"
    }, {
      ".oda",
      "application/oda"
    }, {
      ".odc",
      "text/x-ms-odc"
    }, {
      ".ods",
      "application/oleobject"
    }, {
      ".one",
      "application/onenote"
    }, {
      ".onea",
      "application/onenote"
    }, {
      ".onetoc",
      "application/onenote"
    }, {
      ".onetoc2",
      "application/onenote"
    }, {
      ".onetmp",
      "application/onenote"
    }, {
      ".onepkg",
      "application/onenote"
    }, {
      ".osdx",
      "application/opensearchdescription+xml"
    }, {
      ".p10",
      "application/pkcs10"
    }, {
      ".p12",
      "application/x-pkcs12"
    }, {
      ".p7b",
      "application/x-pkcs7-certificates"
    }, {
      ".p7c",
      "application/pkcs7-mime"
    }, {
      ".p7m",
      "application/pkcs7-mime"
    }, {
      ".p7r",
      "application/x-pkcs7-certreqresp"
    }, {
      ".p7s",
      "application/pkcs7-signature"
    }, {
      ".pbm",
      "image/x-portable-bitmap"
    }, {
      ".pcx",
      "application/octet-stream"
    }, {
      ".pcz",
      "application/octet-stream"
    }, {
      ".pdf",
      "application/pdf"
    }, {
      ".pfb",
      "application/octet-stream"
    }, {
      ".pfm",
      "application/octet-stream"
    }, {
      ".pfx",
      "application/x-pkcs12"
    }, {
      ".pgm",
      "image/x-portable-graymap"
    }, {
      ".pko",
      "application/vnd.ms-pki.pko"
    }, {
      ".pma",
      "application/x-perfmon"
    }, {
      ".pmc",
      "application/x-perfmon"
    }, {
      ".pml",
      "application/x-perfmon"
    }, {
      ".pmr",
      "application/x-perfmon"
    }, {
      ".pmw",
      "application/x-perfmon"
    }, {
      ".png",
      "image/png"
    }, {
      ".pnm",
      "image/x-portable-anymap"
    }, {
      ".pnz",
      "image/png"
    }, {
      ".pot",
      "application/vnd.ms-powerpoint"
    }, {
      ".potm",
      "application/vnd.ms-powerpoint.template.macroEnabled.12"
    }, {
      ".potx",
      "application/vnd.openxmlformats-officedocument.presentationml.template"
    }, {
      ".ppam",
      "application/vnd.ms-powerpoint.addin.macroEnabled.12"
    }, {
      ".ppm",
      "image/x-portable-pixmap"
    }, {
      ".pps",
      "application/vnd.ms-powerpoint"
    }, {
      ".ppsm",
      "application/vnd.ms-powerpoint.slideshow.macroEnabled.12"
    }, {
      ".ppsx",
      "application/vnd.openxmlformats-officedocument.presentationml.slideshow"
    }, {
      ".ppt",
      "application/vnd.ms-powerpoint"
    }, {
      ".pptm",
      "application/vnd.ms-powerpoint.presentation.macroEnabled.12"
    }, {
      ".pptx",
      "application/vnd.openxmlformats-officedocument.presentationml.presentation"
    }, {
      ".prf",
      "application/pics-rules"
    }, {
      ".prm",
      "application/octet-stream"
    }, {
      ".prx",
      "application/octet-stream"
    }, {
      ".ps",
      "application/postscript"
    }, {
      ".psd",
      "application/octet-stream"
    }, {
      ".psm",
      "application/octet-stream"
    }, {
      ".psp",
      "application/octet-stream"
    }, {
      ".pub",
      "application/x-mspublisher"
    }, {
      ".qt",
      "video/quicktime"
    }, {
      ".qtl",
      "application/x-quicktimeplayer"
    }, {
      ".qxd",
      "application/octet-stream"
    }, {
      ".ra",
      "audio/x-pn-realaudio"
    }, {
      ".ram",
      "audio/x-pn-realaudio"
    }, {
      ".rar",
      "application/octet-stream"
    }, {
      ".ras",
      "image/x-cmu-raster"
    }, {
      ".rf",
      "image/vnd.rn-realflash"
    }, {
      ".rgb",
      "image/x-rgb"
    }, {
      ".rm",
      "application/vnd.rn-realmedia"
    }, {
      ".rmi",
      "audio/mid"
    }, {
      ".roff",
      "application/x-troff"
    }, {
      ".rpm",
      "audio/x-pn-realaudio-plugin"
    }, {
      ".rtf",
      "application/rtf"
    }, {
      ".rtx",
      "text/richtext"
    }, {
      ".scd",
      "application/x-msschedule"
    }, {
      ".sct",
      "text/scriptlet"
    }, {
      ".sea",
      "application/octet-stream"
    }, {
      ".setpay",
      "application/set-payment-initiation"
    }, {
      ".setreg",
      "application/set-registration-initiation"
    }, {
      ".sgml",
      "text/sgml"
    }, {
      ".sh",
      "application/x-sh"
    }, {
      ".shar",
      "application/x-shar"
    }, {
      ".sit",
      "application/x-stuffit"
    }, {
      ".sldm",
      "application/vnd.ms-powerpoint.slide.macroEnabled.12"
    }, {
      ".sldx",
      "application/vnd.openxmlformats-officedocument.presentationml.slide"
    }, {
      ".smd",
      "audio/x-smd"
    }, {
      ".smi",
      "application/octet-stream"
    }, {
      ".smx",
      "audio/x-smd"
    }, {
      ".smz",
      "audio/x-smd"
    }, {
      ".snd",
      "audio/basic"
    }, {
      ".snp",
      "application/octet-stream"
    }, {
      ".spc",
      "application/x-pkcs7-certificates"
    }, {
      ".spl",
      "application/futuresplash"
    }, {
      ".src",
      "application/x-wais-source"
    }, {
      ".ssm",
      "application/streamingmedia"
    }, {
      ".sst",
      "application/vnd.ms-pki.certstore"
    }, {
      ".stl",
      "application/vnd.ms-pki.stl"
    }, {
      ".sv4cpio",
      "application/x-sv4cpio"
    }, {
      ".sv4crc",
      "application/x-sv4crc"
    }, {
      ".swf",
      "application/x-shockwave-flash"
    }, {
      ".t",
      "application/x-troff"
    }, {
      ".tar",
      "application/x-tar"
    }, {
      ".tcl",
      "application/x-tcl"
    }, {
      ".tex",
      "application/x-tex"
    }, {
      ".texi",
      "application/x-texinfo"
    }, {
      ".texinfo",
      "application/x-texinfo"
    }, {
      ".tgz",
      "application/x-compressed"
    }, {
      ".thmx",
      "application/vnd.ms-officetheme"
    }, {
      ".thn",
      "application/octet-stream"
    }, {
      ".tif",
      "image/tiff"
    }, {
      ".tiff",
      "image/tiff"
    }, {
      ".toc",
      "application/octet-stream"
    }, {
      ".tr",
      "application/x-troff"
    }, {
      ".trm",
      "application/x-msterminal"
    }, {
      ".tsv",
      "text/tab-separated-values"
    }, {
      ".ttf",
      "application/octet-stream"
    }, {
      ".txt",
      "text/plain"
    }, {
      ".u32",
      "application/octet-stream"
    }, {
      ".uls",
      "text/iuls"
    }, {
      ".ustar",
      "application/x-ustar"
    }, {
      ".vbs",
      "text/vbscript"
    }, {
      ".vcf",
      "text/x-vcard"
    }, {
      ".vcs",
      "text/plain"
    }, {
      ".vdx",
      "application/vnd.ms-visio.viewer"
    }, {
      ".vml",
      "text/xml"
    }, {
      ".vsd",
      "application/vnd.visio"
    }, {
      ".vss",
      "application/vnd.visio"
    }, {
      ".vst",
      "application/vnd.visio"
    }, {
      ".vsto",
      "application/x-ms-vsto"
    }, {
      ".vsw",
      "application/vnd.visio"
    }, {
      ".vsx",
      "application/vnd.visio"
    }, {
      ".vtx",
      "application/vnd.visio"
    }, {
      ".wav",
      "audio/wav"
    }, {
      ".wax",
      "audio/x-ms-wax"
    }, {
      ".wbmp",
      "image/vnd.wap.wbmp"
    }, {
      ".wcm",
      "application/vnd.ms-works"
    }, {
      ".wdb",
      "application/vnd.ms-works"
    }, {
      ".wks",
      "application/vnd.ms-works"
    }, {
      ".wm",
      "video/x-ms-wm"
    }, {
      ".wma",
      "audio/x-ms-wma"
    }, {
      ".wmd",
      "application/x-ms-wmd"
    }, {
      ".wmf",
      "application/x-msmetafile"
    }, {
      ".wml",
      "text/vnd.wap.wml"
    }, {
      ".wmlc",
      "application/vnd.wap.wmlc"
    }, {
      ".wmls",
      "text/vnd.wap.wmlscript"
    }, {
      ".wmlsc",
      "application/vnd.wap.wmlscriptc"
    }, {
      ".wmp",
      "video/x-ms-wmp"
    }, {
      ".wmv",
      "video/x-ms-wmv"
    }, {
      ".wmx",
      "video/x-ms-wmx"
    }, {
      ".wmz",
      "application/x-ms-wmz"
    }, {
      ".wps",
      "application/vnd.ms-works"
    }, {
      ".wri",
      "application/x-mswrite"
    }, {
      ".wrl",
      "x-world/x-vrml"
    }, {
      ".wrz",
      "x-world/x-vrml"
    }, {
      ".wsdl",
      "text/xml"
    }, {
      ".wvx",
      "video/x-ms-wvx"
    }, {
      ".x",
      "application/directx"
    }, {
      ".xaf",
      "x-world/x-vrml"
    }, {
      ".xaml",
      "application/xaml+xml"
    }, {
      ".xap",
      "application/x-silverlight-app"
    }, {
      ".xbap",
      "application/x-ms-xbap"
    }, {
      ".xbm",
      "image/x-xbitmap"
    }, {
      ".xdr",
      "text/plain"
    }, {
      ".xla",
      "application/vnd.ms-excel"
    }, {
      ".xlam",
      "application/vnd.ms-excel.addin.macroEnabled.12"
    }, {
      ".xlc",
      "application/vnd.ms-excel"
    }, {
      ".xlm",
      "application/vnd.ms-excel"
    }, {
      ".xls",
      "application/vnd.ms-excel"
    }, {
      ".xlsb",
      "application/vnd.ms-excel.sheet.binary.macroEnabled.12"
    }, {
      ".xlsm",
      "application/vnd.ms-excel.sheet.macroEnabled.12"
    }, {
      ".xlsx",
      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    }, {
      ".xlt",
      "application/vnd.ms-excel"
    }, {
      ".xltm",
      "application/vnd.ms-excel.template.macroEnabled.12"
    }, {
      ".xltx",
      "application/vnd.openxmlformats-officedocument.spreadsheetml.template"
    }, {
      ".xlw",
      "application/vnd.ms-excel"
    }, {
      ".xml",
      "text/xml"
    }, {
      ".xof",
      "x-world/x-vrml"
    }, {
      ".xpm",
      "image/x-xpixmap"
    }, {
      ".xps",
      "application/vnd.ms-xpsdocument"
    }, {
      ".xsd",
      "text/xml"
    }, {
      ".xsf",
      "text/xml"
    }, {
      ".xsl",
      "text/xml"
    }, {
      ".xslt",
      "text/xml"
    }, {
      ".xsn",
      "application/octet-stream"
    }, {
      ".xtp",
      "application/octet-stream"
    }, {
      ".xwd",
      "image/x-xwindowdump"
    }, {
      ".z",
      "application/x-compress"
    }, {
      ".zip",
      "application/x-zip-compressed"
    }
    };
    #endregion

    #region Methods
    /// <summary>
    /// Encodes a string for safe transmission to an HTTP server.
    /// Spaces are encoded as <c>+</c>.
    /// </summary>
    /// <param name="str">The string to be encoded.</param>
    /// <param name="encoding">The encoding used to convert data to a sequence of bytes. If parameter value is <see langword="null"/>, <see cref="System.Text.Encoding.UTF8"/> will be used.</param>
    /// <returns>The encoded string, or <see cref="string.Empty"/> if <paramref name="str"/> is <see langword="null"/> or empty.</returns>
    public static string UrlEncode(string? str, Encoding? encoding = null)
    {
        if (string.IsNullOrEmpty(str))
        {
            return string.Empty;
        }

        encoding = encoding ?? Encoding.UTF8;
        byte[] bytes = encoding.GetBytes(str);
        int spaceCount = 0;
        int otherCharCount = 0;
        for (int i = 0; i < bytes.Length; i++)
        {
            char c = (char)bytes[i];
            if (c == ' ')
            {
                spaceCount++;
            }
            else if (!IsUrlSafeChar(c))
            {
                otherCharCount++;
            }
        }

        if (spaceCount == 0 && otherCharCount == 0)
        {
            return str;
        }

        int bufferIndex = 0;
        byte[] buffer = new byte[bytes.Length + (otherCharCount * 2)];
        for (int i = 0; i < bytes.Length; i++)
        {
            char c = (char)bytes[i];
            if (IsUrlSafeChar(c))
            {
                buffer[bufferIndex++] = bytes[i];
            }
            else if (c == ' ')
            {
                buffer[bufferIndex++] = (byte)
                '+';
            }
            else
            {
                buffer[bufferIndex++] = (byte)
                '%';
                buffer[bufferIndex++] = (byte)IntToHex((bytes[i] >> 4) & 15);
                buffer[bufferIndex++] = (byte)IntToHex(bytes[i] & 15);
            }
        }

        return Encoding.ASCII.GetString(buffer);
    }

    /// <summary>
    /// Converts parameters to a query string.
    /// </summary>
    /// <param name="parameters">Parameters.</param>
    /// <param name="valuesUnescaped">Specifies whether to skip encoding parameter values in the query string.</param>
    /// <param name="keysUnescaped">Specifies whether to skip encoding parameter names in the query string.</param>
    /// <returns>Query string.</returns>
    /// <exception cref="System.ArgumentNullException">The value of the <paramref name="parameters"/> parameter is <see langword="null"/>.</exception>
    public static string ToQueryString(IEnumerable<KeyValuePair<string, string>> parameters, bool valuesUnescaped = false, bool keysUnescaped = false)
    {
        ThrowHelper.ThrowIfNull(parameters, nameof(parameters));

        var queryBuilder = new StringBuilder();
        foreach (var param in parameters)
        {
            if (string.IsNullOrEmpty(param.Key))
            {
                continue;
            }

            queryBuilder.Append(keysUnescaped ? param.Key : Uri.EscapeDataString(param.Key));
            queryBuilder.Append('=');
            queryBuilder.Append(valuesUnescaped ? param.Value : Uri.EscapeDataString(param.Value ?? string.Empty));
            queryBuilder.Append('&');
        }

        if (queryBuilder.Length != 0)
        {
            queryBuilder.Remove(queryBuilder.Length - 1, 1);
        }

        return queryBuilder.ToString();
    }

    /// <summary>
    /// Determines and returns the MIME type based on the file extension.
    /// </summary>
    /// <param name="extension">File extension, including the leading dot. Compared case-insensitively.</param>
    /// <returns>The MIME type, or <c>application/octet-stream</c> if the extension is unknown.</returns>
    /// <exception cref="System.ArgumentNullException">The value of the <paramref name="extension"/> parameter is <see langword="null"/>.</exception>
    public static string DetermineMediaType(string extension)
    {
        ThrowHelper.ThrowIfNull(extension, nameof(extension));

        return MimeTypes.TryGetValue(extension, out string? mediaType) ? mediaType : "application/octet-stream";
    }

    /// <summary>
    /// Converts parameters to a POST request string.
    /// </summary>
    /// <param name="parameters">Parameters.</param>
    /// <param name="dontEscape">Specifies whether to skip encoding parameter values.</param>
    /// <param name="encoding">The encoding used to convert parameters for the request string. If parameter value is <see langword="null"/>, <see cref="System.Text.Encoding.UTF8"/> will be used.</param>
    /// <returns>Request string.</returns>
    /// <exception cref="System.ArgumentNullException">The value of the <paramref name="parameters"/> parameter is <see langword="null"/>.</exception>
    public static string ToPostQueryString(IEnumerable<KeyValuePair<string, string>> parameters, bool dontEscape, Encoding? encoding = null)
    {
        ThrowHelper.ThrowIfNull(parameters, nameof(parameters));

        var queryBuilder = new StringBuilder();
        foreach (var param in parameters)
        {
            if (string.IsNullOrEmpty(param.Key))
            {
                continue;
            }

            queryBuilder.Append(param.Key);
            queryBuilder.Append('=');
            if (dontEscape)
            {
                queryBuilder.Append(param.Value);
            }
            else
            {
                queryBuilder.Append(UrlEncode(param.Value ?? string.Empty, encoding));
            }

            queryBuilder.Append('&');
        }

        if (queryBuilder.Length != 0)
        {
            queryBuilder.Remove(queryBuilder.Length - 1, 1);
        }

        return queryBuilder.ToString();
    }

    /// <summary>
    /// Generates a random string to be used as a multipart boundary.
    /// Format: ------WebKitFormBoundary + 16 random chars (lowercase).
    /// </summary>
    /// <returns>The generated boundary string.</returns>
    public static string GenerateMultipartBoundary()
    {
        var builder = new StringBuilder(16);
        var random = Randomizer.Instance;
        for (int i = 0; i < 16; i++)
        {
            builder.Append((char)random.Next('a', 'z' + 1));
        }

        return $"------WebKitFormBoundary{builder}";
    }

    /// <summary>
    /// Generates a random User-Agent for the IE browser.
    /// </summary>
    /// <returns>Random User-Agent for the IE browser.</returns>
    public static string IEUserAgent()
    {
        string windowsVersion = RandomWindowsVersion();
        string version;
        string mozillaVersion;
        string trident;
        string otherParams;
        switch (Randomizer.Instance.Next(3))
        {
            case 0:
                version = "9.0";
                mozillaVersion = "5.0";
                trident = "5.0";
                otherParams = ".NET CLR 2.0.50727; .NET CLR 3.5.30729";
                break;
            case 1:
                version = "9.0";
                mozillaVersion = "5.0";
                trident = "5.0";
                otherParams = ".NET CLR 2.0.50727; Media Center PC 5.0; .NET CLR 3.5.30729";
                break;
            default:
                version = "10.0";
                mozillaVersion = "5.0";
                trident = "6.0";
                otherParams = ".NET CLR 2.0.50727; .NET CLR 3.5.30729; .NET CLR 3.0.30729; Media Center PC 6.0; .NET4.0C; .NET4.0E";
                break;
        }

        return string.Format(
          "Mozilla/{0} (compatible; MSIE {1}; {2}; Trident/{3}; {4})",
          mozillaVersion, version, windowsVersion, trident, otherParams);
    }

    /// <summary>
    /// Generates a random User-Agent for the Opera browser.
    /// </summary>
    /// <returns>Random User-Agent for the Opera browser.</returns>
    public static string OperaUserAgent()
    {
        string version;
        string presto;
        switch (Randomizer.Instance.Next(4))
        {
            case 0:
                version = "12.16";
                presto = "2.12.388";
                break;
            case 1:
                version = "12.14";
                presto = "2.12.388";
                break;
            case 2:
                version = "12.02";
                presto = "2.10.289";
                break;
            default:
                version = "12.00";
                presto = "2.10.181";
                break;
        }

        return string.Format(
          "Opera/9.80 ({0}; U) Presto/{1} Version/{2}",
          RandomWindowsVersion(), presto, version);
    }

    /// <summary>
    /// Generates a random User-Agent for the Chrome browser.
    /// </summary>
    /// <returns>Random User-Agent for the Chrome browser.</returns>
    public static string ChromeUserAgent()
    {
        string version;
        const string safari = "537.36";
        switch (Randomizer.Instance.Next(5))
        {
            case 0:
                version = "41.0.2228.0";
                break;
            case 1:
                version = "41.0.2227.1";
                break;
            case 2:
                version = "41.0.2224.3";
                break;
            case 3:
                version = "41.0.2225.0";
                break;
            default:
                version = "41.0.2226.0";
                break;
        }

        return string.Format(
          "Mozilla/5.0 ({0}) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/{1} Safari/{2}",
          RandomWindowsVersion(), version, safari);
    }

    /// <summary>
    /// Generates a random User-Agent for the Firefox browser.
    /// </summary>
    /// <returns>Random User-Agent for the Firefox browser.</returns>
    public static string FirefoxUserAgent()
    {
        string gecko;
        string version;
        switch (Randomizer.Instance.Next(5))
        {
            case 0:
                version = "36.0";
                gecko = "20100101";
                break;
            case 1:
                version = "33.0";
                gecko = "20100101";
                break;
            case 2:
                version = "31.0";
                gecko = "20100101";
                break;
            case 3:
                version = "29.0";
                gecko = "20120101";
                break;
            default:
                version = "28.0";
                gecko = "20100101";
                break;
        }

        return string.Format(
          "Mozilla/5.0 ({0}; rv:{1}) Gecko/{2} Firefox/{1}",
          RandomWindowsVersion(), version, gecko);
    }

    /// <summary>
    /// Generates a random User-Agent for the Opera Mini mobile browser.
    /// </summary>
    /// <returns>Random User-Agent for the Opera Mini mobile browser.</returns>
    public static string OperaMiniUserAgent()
    {
        string os;
        string miniVersion;
        string version;
        string presto;
        switch (Randomizer.Instance.Next(3))
        {
            case 0:
                os = "iOS";
                miniVersion = "7.0.73345";
                version = "11.62";
                presto = "2.10.229";
                break;
            case 1:
                os = "J2ME/MIDP";
                miniVersion = "7.1.23511";
                version = "12.00";
                presto = "2.10.181";
                break;
            default:
                os = "Android";
                miniVersion = "7.5.54678";
                version = "12.02";
                presto = "2.10.289";
                break;
        }

        return string.Format(
          "Opera/9.80 ({0}; Opera Mini/{1}/28.2555; U; ru) Presto/{2} Version/{3}",
          os, miniVersion, presto, version);
    }

    /// <summary>
    /// Returns a random User-Agent header value based on the popularity of Chrome / Firefox / Opera.
    /// </summary>
    /// <returns>A string representing the User-Agent header value.</returns>
    public static string RandomUserAgent()
    {
        int rand = Randomizer.Instance.Next(99) + 1;
        if (rand <= 70)
        {
            return ChromeUserAgent();
        }

        if (rand <= 85)
        {
            return FirefoxUserAgent();
        }

        if (rand <= 91)
        {
            return IEUserAgent();
        }

        if (rand <= 96)
        {
            return OperaUserAgent();
        }

        return OperaMiniUserAgent();
    }

    /// <summary>
    /// Callback method used to accept all SSL certificates.
    /// </summary>
    /// <param name="sender">The sender of the callback.</param>
    /// <param name="certification">The SSL certificate to validate.</param>
    /// <param name="chain">The chain of certificates associated with the SSL certificate.</param>
    /// <param name="sslPolicyErrors">Errors encountered during SSL certificate validation.</param>
    /// <returns>Always <c>true</c>.</returns>
    private static bool AcceptAllCertifications(object? sender, X509Certificate? certification, X509Chain? chain, SslPolicyErrors sslPolicyErrors) => true;

    /// <summary>
    /// Checks if a character is a safe character for a URL.
    /// </summary>
    /// <param name="c">The character to check.</param>
    /// <returns><c>true</c> if the character is safe; otherwise, <c>false</c>.</returns>
    private static bool IsUrlSafeChar(char c)
    {
        if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
        {
            return true;
        }

        switch (c)
        {
            case '(':
            case ')':
            case '*':
            case '-':
            case '.':
            case '\'':
            case '!':
                return true;
        }

        return false;
    }

    /// <summary>
    /// Converts an integer to a hexadecimal character.
    /// </summary>
    /// <param name="i">The integer to convert.</param>
    /// <returns>The hexadecimal character.</returns>
    private static char IntToHex(int i)
    {
        if (i <= 9)
        {
            return (char)(i + 48);
        }

        return (char)((i - 10) + 65);
    }

    /// <summary>
    /// Generates a random Windows version string.
    /// </summary>
    /// <returns>A random Windows version string.</returns>
    private static string RandomWindowsVersion()
    {
        string windowsVersion;
        switch (Randomizer.Instance.Next(4))
        {
            case 0:
                windowsVersion = "Windows NT 5.1";
                break;
            case 1:
                windowsVersion = "Windows NT 6.0";
                break;
            case 2:
                windowsVersion = "Windows NT 6.1";
                break;
            default:
                windowsVersion = "Windows NT 6.2";
                break;
        }

        // Roughly one in five clients reports a 64-bit OS under WOW64.
        if (Randomizer.Instance.NextDouble() < 0.2)
        {
            windowsVersion += "; WOW64";
        }

        return windowsVersion;
    }
    #endregion
}
