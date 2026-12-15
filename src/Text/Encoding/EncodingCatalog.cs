using System.Text;

namespace SilverBullet.Extras;

/// <summary>Thread-safe registry of stable encoding keys, display names and ordered groups.</summary>
/// <remarks>Keys are trimmed and compared ordinally ignoring case. Treat shared encoding instances as immutable.</remarks>
public static class EncodingCatalog
{
    #region Constructor
    static EncodingCatalog()
    {
#if NET11_0_OR_GREATER
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        Add(DefaultKey, "UTF-8", () => new UTF8Encoding(false));
        Add("utf-8-bom", "UTF-8 (BOM)", () => new UTF8Encoding(true));
        Add("utf-16le", "UTF-16 LE", () => Encoding.Unicode);
        Add("utf-16be", "UTF-16 BE", () => Encoding.BigEndianUnicode);
        Add("utf-32", "UTF-32", () => Encoding.UTF32);
        Add("ascii", "ASCII", () => Encoding.ASCII);
        Add("iso-8859-1", "ISO-8859-1 (Latin-1)", () => Encoding.GetEncoding(28591));
        Add("windows-1252", "Windows-1252", () => Encoding.GetEncoding(1252));
        Add("windows-1256", "Windows-1256 (Arabic)", () => Encoding.GetEncoding(1256));
        Add("ibm437", "IBM437", () => Encoding.GetEncoding(437));
        BuiltInKeys = Array.AsReadOnly(Keys.ToArray());

        AddGroup(GroupUnicode, DefaultKey, "utf-8-bom", "utf-16le", "utf-16be", "utf-32");
        AddGroup(GroupWestern, "ascii", "iso-8859-1", "windows-1252", "ibm437");
        AddGroup(GroupLegacyArabic, "windows-1256");
        AddGroup(DefaultGroupKey, DefaultKey, "utf-8-bom", "utf-16le", "utf-16be", "utf-32", "ascii", "iso-8859-1");
        ReservedGroups = new HashSet<string>(GroupOrder, Comparer);
    }
    #endregion

    #region Constants
    /// <summary>UTF-8 without a preamble.</summary>
    public const string DefaultKey = "utf-8";
    /// <summary>Common encodings not requiring legacy code pages.</summary>
    public const string DefaultGroupKey = "default";
    /// <summary>Dynamic group containing all registered keys.</summary>
    public const string GroupAll = "all";
    /// <summary>Unicode encodings.</summary>
    public const string GroupUnicode = "unicode";
    /// <summary>Western single-byte encodings.</summary>
    public const string GroupWestern = "western";
    /// <summary>Legacy Arabic and Persian encodings.</summary>
    public const string GroupLegacyArabic = "legacy-arabic";
    #endregion

    #region Fields
    private static readonly object Gate = new();
    private static readonly StringComparer Comparer = StringComparer.OrdinalIgnoreCase;
    private static readonly Dictionary<string, Entry> Entries = new(Comparer);
    private static readonly Dictionary<string, string[]> Groups = new(Comparer);
    private static readonly List<string> Keys = new();
    private static readonly List<string> GroupOrder = new() { GroupAll };
    private static readonly HashSet<string> ReservedGroups;
    #endregion

    #region Events
    /// <summary>Raised synchronously outside the lock after changes. Unsubscribe on disposal; dispatch UI work to its owner.</summary>
    public static event EventHandler? Changed;
    #endregion

    #region Properties
    /// <summary>Immutable predefined keys in display order.</summary>
    public static IReadOnlyList<string> BuiltInKeys { get; }

    /// <summary>Snapshot in registration order, built-ins first.</summary>
    public static IReadOnlyList<string> AllKeys { get { lock (Gate) return Keys.ToArray(); } }

    /// <summary>Snapshot of group names in registration order, starting with all.</summary>
    public static IReadOnlyList<string> GroupKeys { get { lock (Gate) return GroupOrder.ToArray(); } }
    #endregion

    #region Methods
    /// <summary>Checks membership without loading a code page.</summary>
    public static bool Contains(string? key) => Lookup(key) != null;

    /// <summary>Checks for a user-defined key.</summary>
    public static bool IsCustom(string? key) => Lookup(key) is { Custom: true };

    /// <summary>Gets the display name, or the trimmed key if unknown.</summary>
    public static string GetDisplayName(string? key) => Lookup(key)?.Name ?? key?.Trim() ?? string.Empty;

    /// <summary>Tries to load a catalog encoding. On failure returns false and supplies the BOM-free default.</summary>
    public static bool TryGet(string? key, out Encoding encoding)
    {
        var found = Lookup(key)?.Load();
        encoding = found ?? DefaultEncoding;
        return found != null;
    }

    private static Encoding DefaultEncoding => Lookup(DefaultKey)!.Value.Value;

    /// <summary>Gets the selected encoding. Blank selects the default; unavailable or unknown keys throw.</summary>
    public static Encoding Get(string? key)
    {
        if (string.IsNullOrWhiteSpace(key)) return DefaultEncoding;
        return Lookup(key)?.Load() ?? throw new ArgumentException($"Unknown or unavailable encoding key '{key}'.", nameof(key));
    }

    /// <summary>First key matching the code page, ignoring preamble differences. Built-ins win.</summary>
    public static string? FindKey(Encoding encoding)
    {
        ThrowHelper.ThrowIfNull(encoding);
        Entry[] snapshot;
        lock (Gate) snapshot = Keys.Select(key => Entries[key]).ToArray();
        int page = encoding.CodePage;
        return snapshot.FirstOrDefault(e => e.Load()?.CodePage == page)?.Key;
    }

    /// <summary>Canonicalizes a key, alias or code page. Direct keys preserve their BOM selection.</summary>
    public static bool TryNormalizeKey(string? input, out string key)
    {
        key = Lookup(input)?.Key ?? string.Empty;
        if (key.Length != 0) return true;
        if (!EncodingResolver.TryFindEncoding(input, out var encoding)) return false;
        key = FindKey(encoding) ?? string.Empty;
        return key.Length != 0;
    }

    /// <summary>Validates a resolver name without registering a key.</summary>
    public static bool IsValidName(string? ianaOrCodePageName, out string? error)
    {
        bool valid = EncodingResolver.TryFindEncoding(ianaOrCodePageName, out _);
        error = valid ? null : $"Unsupported encoding: '{ianaOrCodePageName}'.";
        return valid;
    }

    /// <summary>Checks for a built-in or custom group.</summary>
    public static bool ContainsGroup(string? groupKey)
    {
        string key = groupKey?.Trim() ?? string.Empty;
        lock (Gate) return Comparer.Equals(key, GroupAll) || Groups.ContainsKey(key);
    }

    /// <summary>Returns current registered members in group order, skipping missing keys.</summary>
    public static IReadOnlyList<string> GetGroup(string? groupKey)
    {
        string key = groupKey?.Trim() ?? string.Empty;
        if (Comparer.Equals(key, GroupAll)) return AllKeys;
        lock (Gate)
        {
            if (!Groups.TryGetValue(key, out var members)) return Array.Empty<string>();
            return members.Where(Entries.ContainsKey).Select(k => Entries[k].Key).ToArray();
        }
    }

    /// <summary>Partitions distinct nonblank keys into canonical and unknown keys in input order. Null selects all.</summary>
    public static IReadOnlyList<string> Filter(IEnumerable<string>? keys, out IReadOnlyList<string> unknownKeys)
    {
        var unknown = new List<string>();
        unknownKeys = unknown;
        if (keys == null) return AllKeys;
        var candidates = Clean(keys);
        var valid = new List<string>();
        lock (Gate)
        {
            foreach (string key in candidates)
            {
                if (Entries.TryGetValue(key, out var entry)) valid.Add(entry.Key);
                else unknown.Add(key);
            }
        }
        return valid;
    }

    /// <summary>Registers or replaces a custom key using a name, alias or numeric code page.</summary>
    public static void Register(string key, string ianaOrCodePageName, string? displayName = null)
    {
        if (!EncodingResolver.TryFindEncoding(ianaOrCodePageName, out var encoding))
            throw new ArgumentException($"Unsupported encoding: '{ianaOrCodePageName}'.", nameof(ianaOrCodePageName));
        Register(key, encoding, displayName);
    }

    /// <summary>Registers or replaces a custom encoding. Do not mutate the shared instance afterwards.</summary>
    public static void Register(string key, Encoding encoding, string? displayName = null)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(key);
        ThrowHelper.ThrowIfNull(encoding);
        key = key.Trim();
        lock (Gate)
        {
            if (Entries.TryGetValue(key, out var old))
            {
                if (!old.Custom) throw new ArgumentException("Cannot replace a predefined encoding.", nameof(key));
                key = old.Key;
            }
            else Keys.Add(key);
            string name = string.IsNullOrWhiteSpace(displayName) ? key : displayName.Trim();
            Entries[key] = new Entry(key, name, () => encoding, true);
        }
        Changed?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>Removes a custom encoding without deleting group declarations.</summary>
    public static bool Unregister(string? key)
    {
        lock (Gate)
        {
            if (!Entries.TryGetValue(key?.Trim() ?? string.Empty, out var entry) || !entry.Custom) return false;
            Entries.Remove(entry.Key);
            Keys.Remove(entry.Key);
        }
        Changed?.Invoke(null, EventArgs.Empty);
        return true;
    }

    /// <summary>Registers or replaces an ordered group. Members may be registered later.</summary>
    public static void RegisterGroup(string groupKey, params string[] encodingKeys)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(groupKey);
        ThrowHelper.ThrowIfNull(encodingKeys);
        groupKey = groupKey.Trim();
        if (ReservedGroups.Contains(groupKey)) throw new ArgumentException("Reserved group.", nameof(groupKey));
        string[] members = Clean(encodingKeys);
        if (members.Length == 0) throw new ArgumentException("A group needs at least one key.", nameof(encodingKeys));
        lock (Gate) AddGroup(groupKey, members);
        Changed?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>Removes a custom group, leaving its encodings intact.</summary>
    public static bool UnregisterGroup(string? groupKey)
    {
        string key = groupKey?.Trim() ?? string.Empty;
        lock (Gate)
        {
            if (ReservedGroups.Contains(key) || !Groups.Remove(key)) return false;
            GroupOrder.RemoveAll(k => Comparer.Equals(k, key));
        }
        Changed?.Invoke(null, EventArgs.Empty);
        return true;
    }

    private static string[] Clean(IEnumerable<string> keys)
    {
        var seen = new HashSet<string>(Comparer);
        return keys.Where(k => !string.IsNullOrWhiteSpace(k)).Select(k => k.Trim()).Where(seen.Add).ToArray();
    }

    private static Entry? Lookup(string? key)
    {
        lock (Gate) return Entries.TryGetValue(key?.Trim() ?? string.Empty, out var entry) ? entry : null;
    }

    private static void Add(string key, string name, Func<Encoding> factory)
    {
        Entries.Add(key, new Entry(key, name, factory, false));
        Keys.Add(key);
    }

    private static void AddGroup(string key, params string[] members)
    {
        if (!Groups.ContainsKey(key)) GroupOrder.Add(key);
        Groups[key] = members;
    }
    #endregion

    #region Nested types
    private sealed class Entry(string key, string name, Func<Encoding> factory, bool custom)
    {
        public string Key { get; } = key;
        public string Name { get; } = name;
        public bool Custom { get; } = custom;
        // Do not cache failures: a host may register a legacy provider after a first lookup.
        public Lazy<Encoding> Value { get; } = new(factory, LazyThreadSafetyMode.PublicationOnly);

        public Encoding? Load()
        {
            try { return Value.Value; }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException) { return null; }
        }
    }
    #endregion
}
