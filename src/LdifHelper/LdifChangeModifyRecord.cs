namespace LdifHelper;

using System.Text;

using LdifHelper.Syntax;

/// <summary>
/// Represents a change record that modifies an existing LDAP entry in an LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record LdifChangeModifyRecord : LdifChangeRecord
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeModifyRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to modify.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    /// <param name="changes">A collection of zero or more mod-specs.</param>
    public LdifChangeModifyRecord(string distinguishedName, IEnumerable<LdapControl> controls, IEnumerable<LdifModSpec> changes)
        : base(distinguishedName, controls)
    {
        ArgumentNullException.ThrowIfNull(changes);

        Changes = [.. changes];

        ArgumentException.ThrowIfAnyNull(Changes, nameof(changes));
    }

    /// <summary>
    /// Gets the collection of LDIF mod-specs associated with the change record.
    /// </summary>
    public IReadOnlyList<LdifModSpec> Changes { get; }

    /// <inheritdoc/>
    public bool Equals(LdifChangeModifyRecord? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        if (!base.Equals(other))
        {
            return false;
        }

        return Changes.SequenceEqual(other.Changes);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode hash = default;

        hash.Add(base.GetHashCode());
        foreach (var change in Changes)
        {
            hash.Add(change);
        }

        return hash.ToHashCode();
    }

    /// <summary>
    /// Appends the members of the record to the specified builder, representing collections by their counts.
    /// </summary>
    /// <param name="builder">The builder to append the members to.</param>
    /// <returns><see langword="true"/> if members were appended; otherwise, <see langword="false"/>.</returns>
    protected override bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (base.PrintMembers(builder))
        {
            builder.Append(", ");
        }

        builder.Append("Changes (count) = ").Append(Changes.Count);

        return true;
    }
}