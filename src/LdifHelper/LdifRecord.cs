namespace LdifHelper;

using System.Text;

using LdifHelper.Syntax;

/// <summary>
/// Represents the base class for an LDIF (LDAP Data Interchange Format) record.
/// </summary>
public abstract record LdifRecord
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record.</param>
    private protected LdifRecord(string distinguishedName)
    {
        ArgumentNullException.ThrowIfNull(distinguishedName);
        ArgumentException.ThrowIfInvalidDistinguishedName(distinguishedName);

        DistinguishedName = distinguishedName;
    }

    /// <summary>
    /// Gets the distinguished name of the LDIF record.
    /// </summary>
    public string DistinguishedName { get; }

    /// <inheritdoc/>
    public virtual bool Equals(LdifRecord? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return other is not null && StringComparer.Ordinal.Equals(DistinguishedName, other.DistinguishedName);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(DistinguishedName);

    /// <summary>
    /// Appends the members of the record to the specified builder.
    /// </summary>
    /// <param name="builder">The builder to append the members to.</param>
    /// <returns><see langword="true"/> if members were appended; otherwise, <see langword="false"/>.</returns>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Append("DistinguishedName = ").Append(DistinguishedName);

        return true;
    }
}