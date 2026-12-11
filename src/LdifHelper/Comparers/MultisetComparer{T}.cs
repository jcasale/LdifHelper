namespace LdifHelper.Comparers;

/// <summary>
/// Compares collections as multi-sets, preserving duplicate counts without regard to order.
/// </summary>
/// <remarks>
/// Uses nested iteration rather than a frequency map to avoid additional allocations.
/// This approach is efficient for small collections, although its quadratic time
/// complexity makes it less suitable for larger collections.
/// </remarks>
/// <typeparam name="T">The type of elements in the enumerable.</typeparam>
internal sealed class MultisetComparer<T> : EqualityComparer<IEnumerable<T>>
{
    private const int NullHash = unchecked((int)0x9E3779B9);

    private readonly IEqualityComparer<T> _elementComparer;

    /// <summary>
    /// Initializes a new instance of the <see cref="MultisetComparer{T}"/> class.
    /// </summary>
    /// <param name="elementComparer">The object comparison rules to compare objects with.</param>
    public MultisetComparer(IEqualityComparer<T> elementComparer) =>
        _elementComparer = elementComparer ?? throw new ArgumentNullException(nameof(elementComparer));

    /// <inheritdoc/>
    public override bool Equals(IEnumerable<T>? x, IEnumerable<T>? y)
    {
        if (ReferenceEquals(x, y))
        {
            return true;
        }

        if (x is null || y is null)
        {
            return false;
        }

        // Reject unequal collections without enumerating when counts are available.
        if (x.TryGetNonEnumeratedCount(out var xCount) &&
            y.TryGetNonEnumeratedCount(out var yCount) &&
            xCount != yCount)
        {
            return false;
        }

        var xItems = x as IReadOnlyList<T> ?? [.. x];
        var yItems = y as IReadOnlyList<T> ?? [.. y];

        if (xItems.Count != yItems.Count)
        {
            return false;
        }

        // Compare multiplicities without sorting or allocating frequency maps.
        for (var i = 0; i < xItems.Count; i++)
        {
            // Skip values whose multiplicity has already been checked.
            var alreadyChecked = false;

            for (var j = 0; j < i; j++)
            {
                if (_elementComparer.Equals(xItems[i], xItems[j]))
                {
                    alreadyChecked = true;

                    break;
                }
            }

            if (alreadyChecked)
            {
                continue;
            }

            var xCountForItem = 0;
            var yCountForItem = 0;

            foreach (var item in xItems)
            {
                if (_elementComparer.Equals(xItems[i], item))
                {
                    xCountForItem++;
                }
            }

            foreach (var item in yItems)
            {
                if (_elementComparer.Equals(xItems[i], item))
                {
                    yCountForItem++;
                }
            }

            if (xCountForItem != yCountForItem)
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc/>
    public override int GetHashCode(IEnumerable<T> obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        // Commutative sum preserves order independence and multiplicity.
        unchecked
        {
            var sum = 0;
            var count = 0;

            foreach (var item in obj)
            {
                sum += item is null ? NullHash : _elementComparer.GetHashCode(item);
                count++;
            }

            return HashCode.Combine(sum, count);
        }
    }
}