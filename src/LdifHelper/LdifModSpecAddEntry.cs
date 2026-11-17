namespace LdifHelper;

/// <summary>
/// Represents a mod-spec add entry in a change-modify LDIF (LDAP Data Interchange Format) change record.
/// </summary>
public sealed record LdifModSpecAddEntry : LdifModSpec
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifModSpecAddEntry"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="attributes">A collection of zero or more attribute-value specifications, each with the same name and options as the mod-spec.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name, an option is not valid, or an attribute has a different name or different options than the mod-spec.</exception>
    public LdifModSpecAddEntry(string name, IEnumerable<string> options, IEnumerable<LdifAttrvalSpec> attributes)
        : base(name, options, attributes)
    {
    }
}