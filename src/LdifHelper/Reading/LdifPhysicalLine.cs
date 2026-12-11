namespace LdifHelper.Reading;

using System.Diagnostics;

/// <summary>
/// Represents a single physical line in an LDIF (LDAP Data Interchange Format) file.
/// </summary>
/// <remarks>
/// The line number will be zero if the original content was empty to start with.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly record struct LdifPhysicalLine
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifPhysicalLine"/> struct.
    /// </summary>
    /// <param name="lineNumber">The one-based line number of the physical line.</param>
    /// <param name="text">The text content of the physical line, or null if the line has no content.</param>
    public LdifPhysicalLine(long lineNumber, string? text)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(lineNumber);

        LineNumber = lineNumber;
        Text = text;
    }

    /// <summary>
    /// Gets the one-based line number of the physical line.
    /// </summary>
    public long LineNumber { get; }

    /// <summary>
    /// Gets the text content associated with the physical line.
    /// </summary>
    public string? Text { get; }

    /// <summary>
    /// Gets the text shown for the instance in the debugger.
    /// </summary>
    private string DebuggerDisplay =>
        Text?.Length > 64
            ? $"{{{Text[..64]}...}}"
            : $"{{{Text}}}";
}