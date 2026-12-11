namespace LdifHelper.Reading;

using System.Diagnostics;
using System.Globalization;

/// <summary>
/// Represents a single logical line in an LDIF (LDAP Data Interchange Format) file.
/// </summary>
/// <remarks>
/// A logical line may consist of one physical line or multiple folded lines that have been unfolded.
/// The line numbers will both be zero if the original content was empty to start with.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly record struct LdifLogicalLine
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifLogicalLine"/> struct.
    /// </summary>
    /// <param name="startLineNumber">The one-based line number at which the logical line starts.</param>
    /// <param name="endLineNumber">The one-based line number at which the logical line ends.</param>
    /// <param name="text">The text content of the logical line, or null if the line has no content.</param>
    public LdifLogicalLine(long startLineNumber, long endLineNumber, string? text)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startLineNumber);
        ArgumentOutOfRangeException.ThrowIfLessThan(endLineNumber, startLineNumber);

        StartLineNumber = startLineNumber;
        EndLineNumber = endLineNumber;
        Text = text;
    }

    /// <summary>
    /// Gets the one-based line number at which the logical line starts.
    /// </summary>
    public long StartLineNumber { get; }

    /// <summary>
    /// Gets the one-based line number at which the logical line ends.
    /// </summary>
    public long EndLineNumber { get; }

    /// <summary>
    /// Gets the text content associated with the line.
    /// </summary>
    public string? Text { get; }

    /// <summary>
    /// Gets the text shown for the instance in the debugger.
    /// </summary>
    private string DebuggerDisplay =>
        string.Create(CultureInfo.InvariantCulture, $"{{Start: {StartLineNumber} End: {EndLineNumber} \"{(Text?.Length > 64 ? Text[..64] : Text)}\"}}");

    /// <summary>
    /// Converts a <see cref="LdifLogicalLine"/> to the line range it occupies.
    /// </summary>
    /// <remarks>
    /// The end of the range is <see langword="null"/> when the logical line occupies a single physical line.
    /// </remarks>
    /// <param name="line">The <see cref="LdifLogicalLine"/> to convert.</param>
    /// <returns>A tuple containing the start line number and, when the line spans more than one physical line, the end line number.</returns>
    public static implicit operator (long Start, long? End)(LdifLogicalLine line) =>
        (line.StartLineNumber, line.StartLineNumber == line.EndLineNumber ? null : line.EndLineNumber);
}