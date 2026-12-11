namespace LdifHelper;

using LdifHelper.Syntax;

/// <summary>
/// Represents a change record that modifies the distinguished name of an existing LDAP entry in an LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record LdifChangeModDnRecord : LdifChangeRecord
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeModDnRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to modify.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    /// <param name="newRdn">The new relative distinguished name.</param>
    /// <param name="deleteOldRdn">A value indicating whether to delete the old relative distinguished name (<see langword="true"/>) or retain it (<see langword="false"/>).</param>
    /// <param name="newSuperior">The new superior distinguished name.</param>
    public LdifChangeModDnRecord(string distinguishedName, IEnumerable<LdapControl> controls, string newRdn, bool deleteOldRdn, string? newSuperior)
        : base(distinguishedName, controls)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newRdn);

        if (newSuperior is not null)
        {
            ArgumentException.ThrowIfInvalidDistinguishedName(newSuperior);
        }

        NewRdn = newRdn;
        DeleteOldRdn = deleteOldRdn;
        NewSuperior = newSuperior;
    }

    /// <summary>
    /// Gets the new relative distinguished name.
    /// </summary>
    public string NewRdn { get; }

    /// <summary>
    /// Gets a value indicating whether to delete the old relative distinguished name (<see langword="true"/>) or retain it (<see langword="false"/>).
    /// </summary>
    public bool DeleteOldRdn { get; }

    /// <summary>
    /// Gets the new superior distinguished name.
    /// </summary>
    public string? NewSuperior { get; }
}