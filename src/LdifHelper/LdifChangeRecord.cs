namespace LdifHelper;

using System.Text;

using LdifHelper.Comparers;
using LdifHelper.Syntax;

/// <summary>
/// Represents the base LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public abstract record LdifChangeRecord : LdifRecord
{
    private static readonly MultisetComparer<LdapControl> ControlComparer = new(EqualityComparer<LdapControl>.Default);

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    private protected LdifChangeRecord(string distinguishedName, IEnumerable<LdapControl> controls)
        : base(distinguishedName)
    {
        ArgumentNullException.ThrowIfNull(controls);

        Controls = [.. controls];

        ArgumentException.ThrowIfAnyNull(Controls, nameof(controls));
    }

    /// <summary>
    /// Gets the collection of LDAP controls associated with the change record.
    /// </summary>
    public IReadOnlyList<LdapControl> Controls { get; }

    /// <inheritdoc/>
    public virtual bool Equals(LdifChangeRecord? other)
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

        return ControlComparer.Equals(Controls, other.Controls);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), ControlComparer.GetHashCode(Controls));

    /// <summary>
    /// Appends the members of the record to the specified builder, representing collections by their counts.
    /// </summary>
    /// <param name="builder">The builder to append the members to.</param>
    /// <returns><see langword="true"/> if members were appended; otherwise, <see langword="false"/>.</returns>
    protected override bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        base.PrintMembers(builder);
        builder.Append(", Controls (count) = ").Append(Controls.Count);

        return true;
    }
}