namespace LdifHelper.Reading;

/// <summary>
/// Represents the possible LDIF mod-spec types.
/// </summary>
internal enum LdifModSpecType
{
    /// <summary>
    /// Represents the default, unused type.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represents a change-add entry.
    /// </summary>
    Add,

    /// <summary>
    /// Represents a change-delete entry.
    /// </summary>
    Delete,

    /// <summary>
    /// Represents a change-replace entry.
    /// </summary>
    Replace
}