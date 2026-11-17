namespace LdifHelper;

/// <summary>
/// Represents the kind of line terminator written between lines of LDIF (LDAP Data Interchange Format) content.
/// </summary>
public enum LdifWriterNewLineKind
{
    /// <summary>
    /// Terminates lines with a carriage return followed by a line feed.
    /// </summary>
    Windows = 0,

    /// <summary>
    /// Terminates lines with a line feed.
    /// </summary>
    Unix
}