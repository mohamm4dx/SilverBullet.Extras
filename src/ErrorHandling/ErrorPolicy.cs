namespace SilverBullet.Extras;

/// <summary>Chooses how a reader, writer or schema reacts when input is invalid.</summary>
public enum ErrorPolicy
{
    #region Values
    /// <summary>Propagates the failure to the caller.</summary>
    Throw,

    /// <summary>Restores the captured state and returns the current value.</summary>
    Keep,

    /// <summary>Restores the captured state and returns the supplied reset value.</summary>
    Reset
    #endregion
}
