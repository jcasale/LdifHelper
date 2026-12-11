namespace Common.Utilities;

using System.Text;

using LdifHelper;

/// <summary>
/// Represents string helper utilities for tests.
/// </summary>
public static class StringHelpers
{
    /// <summary>
    /// Combines multiple strings into a single string with each input string separated by a newline.
    /// </summary>
    /// <remarks>
    /// Each line, including the last, is terminated with the specified line terminator, and an empty line produces a blank line.
    /// </remarks>
    /// <param name="newLineKind">The kind of line terminator to append to each line.</param>
    /// <param name="lines">An array of strings to be merged into a single string.</param>
    /// <returns>A string containing all input strings concatenated with newline characters.</returns>
    public static string MergeLines(LdifWriterNewLineKind newLineKind, params string[] lines)
    {
        var newLine = newLineKind switch
        {
            LdifWriterNewLineKind.Windows => "\r\n",
            LdifWriterNewLineKind.Unix => "\n",
            _ => throw new ArgumentOutOfRangeException(nameof(newLineKind), newLineKind, "The value must be a defined newline kind.")
        };

        var buffer = new StringBuilder();

        foreach (var line in lines)
        {
            buffer.Append(line).Append(newLine);
        }

        return buffer.ToString();
    }
}