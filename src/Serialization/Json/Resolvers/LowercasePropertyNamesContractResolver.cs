using System.Text.Json;

namespace SilverBullet.Extras;

/// <summary>Applies invariant lowercase naming to every character of a JSON property name.</summary>
public sealed class LowercasePropertyNamesContractResolver : JsonNamingPolicy
{
    #region Methods
    /// <summary>Returns the invariant lowercase form without changing word boundaries.</summary>
    public override string ConvertName(string name) => name.ToLowerInvariant();
    #endregion
}
