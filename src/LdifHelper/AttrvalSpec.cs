namespace LdifHelper;

using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

/// <summary>
/// Represents an attribute-value specification in an LDIF (LDAP Data Interchange Format) record.
/// </summary>
public sealed record AttrvalSpec : AttributeDescription
{
    private readonly string? _stringValue;
    private readonly ImmutableArray<byte> _bytesValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="AttrvalSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="value">The attribute value, which can be empty or whitespace.</param>
    /// <param name="isUrl">A value indicating whether the attribute value is in URL form (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name or an option is not valid.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public AttrvalSpec(string name, IEnumerable<string> options, string value, bool isUrl)
        : base(name, options)
    {
        ArgumentNullException.ThrowIfNull(value);

        _stringValue = value;
        IsUrl = isUrl;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AttrvalSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="value">The binary attribute value, which is copied and can be empty.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name or an option is not valid.</exception>
    public AttrvalSpec(string name, IEnumerable<string> options, ReadOnlySpan<byte> value)
        : base(name, options) => _bytesValue = [.. value];

    /// <summary>
    /// Initializes a new instance of the <see cref="AttrvalSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="value">The binary attribute value, which is stored without being copied and can be empty. A default array is treated as empty.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name or an option is not valid.</exception>
    [OverloadResolutionPriority(1)]
    public AttrvalSpec(string name, IEnumerable<string> options, ImmutableArray<byte> value)
        : base(name, options) => _bytesValue = value.IsDefault ? [] : value;

    /// <summary>
    /// Gets a value indicating whether the attribute value is in URL form (<see langword="true"/>) or not (<see langword="false"/>).
    /// </summary>
    public bool IsUrl { get; }

    /// <summary>
    /// Gets the attribute value when it is text.
    /// </summary>
    /// <param name="value">When this method returns <see langword="true"/>, the attribute value; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the attribute value is text; otherwise, <see langword="false"/>.</returns>
    public bool TryGetString([NotNullWhen(true)] out string? value)
    {
        value = _stringValue;

        return value is not null;
    }

    /// <summary>
    /// Gets the attribute value when it is binary.
    /// </summary>
    /// <param name="value">When this method returns <see langword="true"/>, a view over the stored attribute value, which can be empty; otherwise, an empty value.</param>
    /// <returns><see langword="true"/> if the attribute value is binary; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBytes(out ReadOnlyMemory<byte> value)
    {
        value = _bytesValue.AsMemory();

        return !_bytesValue.IsDefault;
    }

    /// <inheritdoc/>
    public bool Equals(AttrvalSpec? other)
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

        if (IsUrl != other.IsUrl)
        {
            return false;
        }

        if (!StringComparer.Ordinal.Equals(_stringValue, other._stringValue))
        {
            return false;
        }

        if (_bytesValue.IsDefault || other._bytesValue.IsDefault)
        {
            return _bytesValue.IsDefault && other._bytesValue.IsDefault;
        }

        return _bytesValue.AsSpan().SequenceEqual(other._bytesValue.AsSpan());
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode hash = default;

        hash.Add(base.GetHashCode());
        hash.Add(IsUrl);

        if (_bytesValue.IsDefault)
        {
            hash.Add(false);
            hash.Add(_stringValue, StringComparer.Ordinal);
        }
        else
        {
            hash.Add(true);

            foreach (var value in _bytesValue.AsSpan())
            {
                hash.Add(value);
            }
        }

        return hash.ToHashCode();
    }
}