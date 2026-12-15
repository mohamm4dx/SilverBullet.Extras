using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>
/// Uniquely identifies a log event. Can be used for filtering and alerting.
/// </summary>
public readonly struct EventId : IEquatable<EventId>
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="EventId"/> structure.
    /// </summary>
    /// <param name="id">A unique integer identifier for the event.</param>
    /// <param name="name">An optional human-readable name for the event, or <see langword="null"/>.</param>
    public EventId(int id, string? name = null)
    {
        Id = id;
        Name = name;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the numeric identifier for this event.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets the optional name for this event, or <see langword="null"/> when none was given.
    /// </summary>
    public string? Name { get; }
    #endregion

    #region Methods
    /// <summary>
    /// Returns <see cref="Name"/> when it is set; otherwise returns the numeric <see cref="Id"/>.
    /// </summary>
    /// <returns>The event name or its numeric identifier as a string.</returns>
    public override string ToString() => Name ?? Id.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Determines whether this event has the same <see cref="Id"/> as <paramref name="other"/>.
    /// <see cref="Name"/> is not compared.
    /// </summary>
    /// <param name="other">The event to compare with.</param>
    /// <returns><see langword="true"/> when the identifiers are equal; otherwise <see langword="false"/>.</returns>
    public bool Equals(EventId other) => Id == other.Id;

    /// <summary>
    /// Determines whether <paramref name="obj"/> is an <see cref="EventId"/> with the same <see cref="Id"/>.
    /// </summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true"/> when the objects are equal; otherwise <see langword="false"/>.</returns>
    public override bool Equals(object? obj) => obj is EventId other && Equals(other);

    /// <summary>
    /// Returns the hash code of <see cref="Id"/>, which is consistent with <see cref="Equals(EventId)"/>.
    /// </summary>
    /// <returns>The hash code of the identifier.</returns>
    public override int GetHashCode() => Id.GetHashCode();

    /// <summary>
    /// Determines whether two events have the same <see cref="Id"/>.
    /// </summary>
    /// <param name="left">The first event.</param>
    /// <param name="right">The second event.</param>
    /// <returns><see langword="true"/> when the identifiers are equal; otherwise <see langword="false"/>.</returns>
    public static bool operator ==(EventId left, EventId right) => left.Equals(right);

    /// <summary>
    /// Determines whether two events have different <see cref="Id"/> values.
    /// </summary>
    /// <param name="left">The first event.</param>
    /// <param name="right">The second event.</param>
    /// <returns><see langword="true"/> when the identifiers differ; otherwise <see langword="false"/>.</returns>
    public static bool operator !=(EventId left, EventId right) => !left.Equals(right);
    #endregion
}
