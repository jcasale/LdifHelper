namespace LdifHelper;

using System.Text;

using LdifHelper.Comparers;
using LdifHelper.Syntax;

/// <summary>
/// Represents the base class for a mod-spec in a change-modify LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public abstract record LdifModSpec : LdifAttributeDescription
{
    private static readonly MultisetComparer<LdifAttrvalSpec> AttributeComparer = new(EqualityComparer<LdifAttrvalSpec>.Default);

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifModSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="attributes">A collection of zero or more attribute-value specifications, each with the same name and options as the mod-spec.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name, an option is not valid, an attribute is <see langword="null"/>, or an attribute has a different name or different options than the mod-spec.</exception>
    private protected LdifModSpec(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes)
        : base(name, options)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        Attributes = [.. attributes];

        ArgumentException.ThrowIfAnyNull(Attributes, nameof(attributes));

        foreach (var attribute in Attributes)
        {
            if (!string.Equals(Name, attribute.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"The attribute-value specification \"{attribute.Name}\" has a different name than the mod-spec \"{Name}\".", nameof(attributes));
            }

            if (!StringMultisetComparer.OrdinalIgnoreCase.Equals(Options, attribute.Options))
            {
                throw new ArgumentException($"The attribute-value specification \"{attribute.Name}\" has different options than the mod-spec.", nameof(attributes));
            }
        }
    }

    /// <summary>
    /// Gets the attribute-value specifications.
    /// </summary>
    public IReadOnlyList<LdifAttrvalSpec> Attributes { get; }

    /// <inheritdoc/>
    public virtual bool Equals(LdifModSpec? other)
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