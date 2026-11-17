namespace LdifHelper.Tests.Stubs;

/// <summary>
/// Represents a <see cref="StringReader"/> that mimics a non-seekable source by always returning <c>-1</c> from <see cref="Peek"/>.
/// </summary>
/// <param name="value">The string to read from.</param>
public sealed class NonPeekableStringReader(string value) : StringReader(value)
{
    /// <inheritdoc/>
    public override int Peek() => -1;
}