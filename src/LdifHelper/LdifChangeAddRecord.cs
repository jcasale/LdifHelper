namespace LdifHelper;

using System.Text;

using LdifHelper.Comparers;
using LdifHelper.Syntax;

/// <summary>
/// Represents a change record that adds a new LDAP entry in an LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record LdifChangeAddRecord : LdifChangeRecord
{
    private static readonly MultisetComparer<LdifAttrvalSpec> AttributeComparer = new(EqualityComparer<LdifAttrvalSpec>.Default);

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeAddRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to add.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    /// <param name="attributes">A collection of one or more attribute-value specifications.</param>
    public LdifChangeAddRecord(string distinguishedName, IEnumerable<LdapControl> controls, IEnumerable<LdifAttrvalSpec> attributes)
        : this(distinguishedName, controls, attributes, false)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifChangeAddRecord"/> class.
    /// </summary>
    /// <remarks>
    /// This constructor exists to support reading LDIF content from common, but non-compliant directory servers.
    /// </remarks>
    /// <param name="distinguishedName">The distinguished name of the LDIF record to add.</param>
    /// <param name="controls">The optional collection of LDAP controls associated with the change record.</param>
    /// <param name="attributes">A collection of attribute-value specifications.</param>
    /// <param name="allowEmptyAttributes"><see langword="true"/> to accept an empty <paramref name="attributes"/> collection, which RFC 2849 does not permit; otherwise, <see langword="false"/>.</param>
    internal LdifChangeAddRecord(string distinguishedName, IEnumerable<LdapControl> controls, IEnumerable<LdifAttrvalSpec> attributes, bool allowEmptyAttributes)
        : base(distinguishedName, controls)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        Attributes = [.. attributes];

        ArgumentException.ThrowIfAnyNull(Attributes, nameof(attributes));

        if (!allowEmptyAttributes)
        {
            ArgumentOutOfRangeException.ThrowIfZero(Attributes.Count, nameof(attributes));
        }
    }

    /// <summary>
    /// Gets the attribute-value specifications.
    /// </summary>
    public IReadOnlyList<LdifAttrvalSpec> Attributes { get; }

    /// <inheritdoc/>
    public bool Equals(LdifChangeAddRecord? other)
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

        return AttributeComparer.Equals(Attributes, other.Attributes);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), AttributeComparer.GetHashCode(Attributes));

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

        builder.Append("Attributes (count) = ").Append(Attributes.Count);

        return true;
    }
}