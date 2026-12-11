namespace LdifHelper;

using System.Collections.Immutable;
using System.Text;

using LdifHelper.Comparers;
using LdifHelper.Syntax;

/// <summary>
/// Represents an attribute name and options for a record in an LDIF (LDAP Data Interchange Format) record.
/// </summary>
public abstract record LdifAttributeDescription
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifAttributeDescription"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name, or an option is not valid.</exception>
    private protected LdifAttributeDescription(string name, IEnumerable<string> options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfInvalidAttributeName(name);
        ArgumentNullException.ThrowIfNull(options);

        Name = name;

        var immutableOptions = options is ImmutableArray<string> immutable
            ? immutable.IsDefault ? [] : immutable
            : [.. options];

        foreach (var option in immutableOptions)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(option, nameof(options));
            ArgumentException.ThrowIfInvalidOption(option, nameof(options));
        }

        Options = immutableOptions;
    }

    /// <summary>
    /// Gets the attribute name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the attribute options.
    /// </summary>
    public IReadOnlyList<string> Options { get; }

    /// <inheritdoc/>
    /// <remarks>
    /// Option comparison ignores order and casing but preserves duplicate counts.
    /// </remarks>
    public virtual bool Equals(LdifAttributeDescription? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        if (!StringComparer.OrdinalIgnoreCase.Equals(Name, other.Name))
        {
            return false;
        }

        return StringMultisetComparer.OrdinalIgnoreCase.Equals(Options, other.Options);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode hash = default;

        hash.Add(Name, StringComparer.OrdinalIgnoreCase);
        hash.Add(StringMultisetComparer.OrdinalIgnoreCase.GetHashCode(Options));

        return hash.ToHashCode();
    }

    /// <summary>
    /// Appends the members of the record to the specified builder, representing collections by their counts.
    /// </summary>
    /// <param name="builder">The builder to append the members to.</param>
    /// <returns><see langword="true"/> if members were appended; otherwise, <see langword="false"/>.</returns>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Append("Name = ").Append(Name);
        builder.Append(", Options (count) = ").Append(Options.Count);

        return true;
    }
}