namespace LdifHelper;

/// <summary>
/// Represents a change record that deletes an existing LDAP entry in an LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record LdifChangeDeleteRecord : LdifChangeRecord
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeDeleteRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to delete.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    public LdifChangeDeleteRecord(string distinguishedName, IEnumerable<LdapControl> controls)
        : base(distinguishedName, controls)
    {
    }
}