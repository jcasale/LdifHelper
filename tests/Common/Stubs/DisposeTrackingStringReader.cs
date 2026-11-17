namespace Common.Stubs;

/// <summary>
/// Represents a <see cref="StringReader"/> that records whether it was disposed.
/// </summary>
/// <param name="value">The string to read from.</param>
public sealed class DisposeTrackingStringReader(string value) : StringReader(value)
{
    /// <summary>
    /// Gets a value indicating whether the reader was disposed.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;

        base.Dispose(disposing);
    }
}