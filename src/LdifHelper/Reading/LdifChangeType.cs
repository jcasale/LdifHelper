namespace LdifHelper.Reading;

/// <summary>
/// Represents the possible LDIF (LDAP Data Interchange Format) change record types.
/// </summary>
internal enum LdifChangeType
{
    /// <summary>
    /// Represents the default, unused type.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represents an LDIF change-add type.
    /// </summary>
    Add,

    /// <summary>
    /// Represents an LDIF change-delete type.
    /// </summary>
    Delete,

    /// <summary>
    /// Represents an LDIF change-modrdn type.
    /// </summary>
    ModRdn,

    /// <summary>
    /// Represents an LDIF change-moddn type.
    /// </summary>
    ModDn,

    /// <summary>
    /// Represents an LDIF change-modify type.
    /// </summary>
    Modify
}