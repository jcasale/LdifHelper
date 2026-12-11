namespace LdifHelper;

using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

using LdifHelper.Syntax;

/// <summary>
/// Represents an LDAP v3 control.
/// </summary>
public sealed record LdapControl
{
    private readonly string? _stringValue;
    private readonly ImmutableArray<byte> _bytesValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdapControl"/> class.
    /// </summary>
    /// <param name="oid">The object identifier of the control type.</param>
    /// <param name="isCritical">A value indicating whether the control is critical (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="oid"/> is not a valid ldap-oid.</exception>
    public LdapControl(string oid, bool? isCritical)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(oid);
        ArgumentException.ThrowIfInvalidOid(oid);

        Oid = oid;
        IsCritical = isCritical;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdapControl"/> class.
    /// </summary>
    /// <param name="oid">The object identifier of the control type.</param>
    /// <param name="isCritical">A value indicating whether the control is critical (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <param name="value">The control value, which can be empty or whitespace.</param>
    /// <param name="isUrl">A value indicating whether the control value is in URL form (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="oid"/> is not a valid ldap-oid.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public LdapControl(string oid, bool? isCritical, string value, bool isUrl)
        : this(oid, isCritical)
    {
        ArgumentNullException.ThrowIfNull(value);

        _stringValue = value;
        IsUrl = isUrl;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdapControl"/> class.
    /// </summary>
    /// <param name="oid">The object identifier of the control type.</param>
    /// <param name="isCritical">A value indicating whether the control is critical (<see langword="true"/>) or not (<see langword="false"/>).</param>
    /// <param name="value">The binary control value, which is copied unless it is already an <see cref="ImmutableArray{T}"/>, and can be empty.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="oid"/> is not a valid ldap-oid.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public LdapControl(string oid, bool? isCritical, IEnumerable<byte> value)
        : this(oid, isCritical)
    {
        ArgumentNullException.ThrowIfNull(value);

        var array = value is ImmutableArray<byte> immutable ? immutable : [.. value];

        _bytesValue = array.IsDefault ? [] : array;
    }

    /// <summary>
    /// Gets the object identifier of the control type.
    /// </summary>
    public string Oid { get; }

    /// <summary>
    /// Gets a value indicating whether the control is critical (<see langword="true"/>) or not (<see langword="false"/>).
    /// </summary>
    public bool? IsCritical { get; }

    /// <summary>
    /// Gets a value indicating whether the control value is in URL form (<see langword="true"/>) or not (<see langword="false"/>).
    /// </summary>
    public bool IsUrl { get; }

    /// <summary>
    /// Gets the control value when it is text.
    /// </summary>
    /// <param name="value">When this method returns <see langword="true"/>, the control value; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the control has a text value; <see langword="false"/> if it is binary or has no value.</returns>
    public bool TryGetString([NotNullWhen(true)] out string? value)
    {
        value = _stringValue;

        return value is not null;
    }

    /// <summary>
    /// Gets the control value when it is binary.
    /// </summary>
    /// <param name="value">When this method returns <see langword="true"/>, the control value; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the control has a binary value; <see langword="false"/> if it is text or has no value.</returns>
    public bool TryGetBytes([NotNullWhen(true)] out IReadOnlyList<byte>? value)
    {
        value = _bytesValue.IsDefault ? null : _bytesValue;

        return value is not null;
    }

    /// <inheritdoc/>
    public bool Equals(LdapControl? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        if (!StringComparer.Ordinal.Equals(Oid, other.Oid) || IsCritical != other.IsCritical || IsUrl != other.IsUrl)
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

        hash.Add(Oid, StringComparer.Ordinal);
        hash.Add(IsCritical.HasValue);
        hash.Add(IsCritical.GetValueOrDefault());
        hash.Add(IsUrl);
        hash.Add(_stringValue, StringComparer.Ordinal);

        if (!_bytesValue.IsDefault)
        {
            foreach (var b in _bytesValue.AsSpan())
            {
                hash.Add(b);
            }
        }

        return hash.ToHashCode();
    }
}