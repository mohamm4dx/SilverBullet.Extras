using System.ComponentModel;

namespace SilverBullet.Extras;

/// <summary>A framework-neutral binding source for one localized label. No static event subscription is required.</summary>
public sealed class LocalizedTextBinding : INotifyPropertyChanged
{
    #region Constructor
    /// <summary>Creates a label using an optional per-view resolver instead of the application resolver.</summary>
    public LocalizedTextBinding(LocalizedText text, Func<string, string, string?>? resolver = null)
    {
        _text = text;
        _resolver = resolver;
    }
    #endregion

    #region Fields
    private readonly LocalizedText _text;
    private readonly Func<string, string, string?>? _resolver;
    #endregion

    #region Events
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;
    #endregion

    #region Properties
    /// <summary>Current display text. A supplied per-view resolver is called directly and may throw.</summary>
    public string Value => _resolver == null ? _text.TrySafeResolve() : _text.Resolve(_resolver);
    #endregion

    #region Methods
    /// <summary>Notify bindings after a language or resource change. Call on the owning UI thread.</summary>
    public void Refresh() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
    #endregion
}
