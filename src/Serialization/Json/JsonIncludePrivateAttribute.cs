namespace SilverBullet.Extras;

/// <summary>
/// Attribute to indicate that a private member (property or field) should be included during JSON serialization.
/// <para>
/// <b>Note:</b> This attribute does not work out-of-the-box with default settings.
/// It must be used in conjunction with <see cref="PrivateContractResolver"/> to take effect.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
public sealed class JsonIncludePrivateAttribute : Attribute
{
}
