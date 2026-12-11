namespace LdifHelper.Comparers;

/// <summary>
/// Represents an equality comparer that compares two string collections as multi-sets.
/// </summary>
/// <remarks>
/// Compares collections as multi-sets, preserving duplicate counts without regard to
/// element order. The underlying implementation uses nested iteration rather than
/// a frequency map to avoid additional allocations.
/// </remarks>
internal sealed class StringMultisetComparer : EqualityComparer<IEnumerable<string>>
{
    private readonly MultisetComparer<string> _comparer;

    /// <summary>
    /// Initializes a new instance of the <see cref="StringMultisetComparer"/> class.
    /// </summary>
    /// <param name="comparison">The string comparison rules to compare strings with.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="comparison"/> is not <see cref="StringComparison.Ordinal"/> or <see cref="StringComparison.OrdinalIgnoreCase"/>.
    /// </exception>
    public StringMultisetComparer(StringComparison comparison)
    {
        if (comparison is not (StringComparison.Ordinal or StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentOutOfRangeException(nameof(comparison), comparison, "Only Ordinal and OrdinalIgnoreCase are supported.");
        }

        _comparer = new(StringComparer.FromComparison(comparison));
    }

    /// <summary>
    /// Gets an instance of the <see cref="StringMultisetComparer"/> that compares
    /// strings using ordinal (binary) sort rules.
    /// </summary>
    public static StringMultisetComparer Ordinal { get; } = new(StringComparison.Ordinal);

    /// <summary>
    /// Gets an instance of the <see cref="StringMultisetComparer"/> that compares
    /// strings using ordinal (binary) sort rules and ignores the case of the
    /// strings being compared.
    /// </summary>
    public static StringMultisetComparer OrdinalIgnoreCase { get; } = new(StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc/>
    public override bool Equals(IEnumerable<string>? x, IEnumerable<string>? y) => _comparer.Equals(x, y);

    /// <inheritdoc/>
    public override int GetHashCode(IEnumerable<string> obj) => _comparer.GetHashCode(obj);
}