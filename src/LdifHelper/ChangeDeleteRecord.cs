namespace LdifHelper;

/// <summary>
/// Represents a change record that deletes an existing LDAP entry in an LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record ChangeDeleteRecord : ChangeRecord
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeDeleteRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to delete.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    public ChangeDeleteRecord(string distinguishedName, IEnumerable<LdapControl> controls)
        : base(distinguishedName, controls)
    {
    }
}