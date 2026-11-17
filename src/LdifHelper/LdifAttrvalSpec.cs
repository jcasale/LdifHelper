namespace LdifHelper;

using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Represents an attribute-value specification in an LDIF (LDAP Data Interchange Format) record.
/// </summary>
public sealed record LdifAttrvalSpec : LdifAttributeDescription
{
    private readonly string? _stringValue;
    private readonly ImmutableArray<byte> _bytesValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifAttrvalSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="value">The attribute value, which can be empty or whitespace.</param>
    /// <param name="isUrl">A value indicating whether the attribute value is in URL form (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name or an option is not valid.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public LdifAttrvalSpec(string name, IEnumerable<string> options, string value, bool isUrl)
        : base(name, options)
    {
        ArgumentNullException.ThrowIfNull(value);

        _stringValue = value;
        IsUrl = isUrl;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifAttrvalSpec"/> class.
    /// </summary>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">A collection of zero or more attribute options.</param>
    /// <param name="value">The binary attribute value, which is copied unless it is already an <see cref="ImmutableArray{T}"/>, and can be empty.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is not a valid attribute name or an option is not valid.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public LdifAttrvalSpec(string name, IEnumerable<string> options, IEnumerable<byte> value)
        : base(name, options)
    {
        ArgumentNullException.ThrowIfNull(value);

        var array = value is ImmutableArray<byte> immutable ? immutable : [.. value];

        _bytesValue = array.IsDefault ? [] : array;
    }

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
    /// <param name="value">When this method returns <see langword="true"/>, the attribute value; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the attribute value is binary; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBytes([NotNullWhen(true)] out IReadOnlyList<byte>? value)
    {
        if (_bytesValue.IsDefault)
        {
            value = null;

            return false;
        }

        value = _bytesValue;

        return true;
    }

    /// <inheritdoc/>
    public bool Equals(LdifAttrvalSpec? other)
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