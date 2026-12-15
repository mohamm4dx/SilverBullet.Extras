namespace SilverBullet.Extras;

/// <summary>
/// Represents a custom attribute that associates a command string with an enum value.
/// This attribute allows for the definition of a human-readable command format for individual
/// entries in enumerations, enhancing code clarity and providing better context
/// for each enum value during runtime.
///
/// <para>
/// This attribute is intended for use only with enum fields, providing a structured
/// way to define both the human-readable name and the corresponding underlying command
/// string for each enum value. When using this attribute, developers can easily retrieve
/// the command string associated with an enum value, facilitating better integration with
/// systems or APIs that rely on such commands.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public sealed class CommandAttribute : Attribute
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="CommandAttribute"/> class with the specified command.
    /// </summary>
    /// <param name="command">The command string associated with the enum value.</param>
    public CommandAttribute(string command)
    {
        Command = command;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the command string associated with the enum value.
    /// </summary>
    public string Command { get; }
    #endregion
}
