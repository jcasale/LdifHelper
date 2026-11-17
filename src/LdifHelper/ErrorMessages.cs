namespace LdifHelper;

using System.Globalization;

/// <summary>
/// Represents the helpers used to compose LDIF (LDAP Data Interchange Format) error messages.
/// </summary>
internal static class ErrorMessages
{
    /// <summary>
    /// Creates an error message prefixed with the line range where the error occurred.
    /// </summary>
    /// <remarks>
    /// The location is formatted as <c>Line N:</c> when both line numbers are equal and as <c>Lines N-M:</c> otherwise.
    /// </remarks>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    /// <returns>The message, prefixed with the location.</returns>
    public static string CreateLdifErrorMessage(string message, long startLineNumber, long endLineNumber) =>
        startLineNumber == endLineNumber
            ? string.Create(CultureInfo.InvariantCulture, $"Line {startLineNumber}: {message}")
            : string.Create(CultureInfo.InvariantCulture, $"Lines {startLineNumber}-{endLineNumber}: {message}");

    /// <summary>
    /// Creates an error message prefixed with the line range where the error occurred and followed by optional diagnostic information.
    /// </summary>
    /// <remarks>
    /// The location is formatted as <c>Line N:</c> when both line numbers are equal and as <c>Lines N-M:</c> otherwise.
    /// </remarks>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    /// <param name="detail">The additional diagnostic information, or <see langword="null"/> if there is none.</param>
    /// <returns>The message, prefixed with the location and followed by the detail when it is not empty or white space.</returns>
    public static string CreateLdifErrorMessage(string message, long startLineNumber, long endLineNumber, string? detail)
    {
        var result = CreateLdifErrorMessage(message, startLineNumber, endLineNumber);

        return string.IsNullOrWhiteSpace(detail)
            ? result
            : $"{result} {detail}";
    }
}