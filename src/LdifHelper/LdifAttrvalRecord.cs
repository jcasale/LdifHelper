namespace LdifHelper;

using System.Text;

using LdifHelper.Comparers;
using LdifHelper.Syntax;

/// <summary>
/// Represents a collection of attribute-value pairs describing an LDAP entry in an LDIF (LDAP Data Interchange Format) record.
/// </summary>
public sealed record LdifAttrvalRecord : LdifRecord
{
    private static readonly MultisetComparer<LdifAttrvalSpec> AttributeComparer = new(EqualityComparer<LdifAttrvalSpec>.Default);

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifAttrvalRecord"/> class.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the LDIF record.</param>
    /// <param name="attributes">A collection of one or more attribute-value specifications.</param>
    public LdifAttrvalRecord(string distinguishedName, IEnumerable<LdifAttrvalSpec> attributes)
        : base(distinguishedName)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        Attributes = [.. attributes];

        ArgumentException.ThrowIfAnyNull(Attributes, nameof(attributes));

        ArgumentOutOfRangeException.ThrowIfZero(Attributes.Count, nameof(attributes));
    }

    /// <summary>
    /// Gets the attribute-value specifications.
    /// </summary>
    public IReadOnlyList<LdifAttrvalSpec> Attributes { get; }

    /// <inheritdoc/>
    public bool Equals(LdifAttrvalRecord? other)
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

        base.PrintMembers(builder);
        builder.Append(", Attributes (count) = ").Append(Attributes.Count);

        return true;
    }
}