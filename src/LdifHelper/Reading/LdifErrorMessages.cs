namespace LdifHelper.Reading;

using System.Globalization;

/// <summary>
/// Represents the helpers used to compose LDIF (LDAP Data Interchange Format) error messages.
/// </summary>
internal static class LdifErrorMessages
{
    /// <summary>
    /// Creates an error message made of an optional location, the message text and optional diagnostic information.
    /// </summary>
    /// <remarks>
    /// The location is formatted as <c>Line N:</c> when the end of the range is <see langword="null"/> and as <c>Lines N-M:</c> otherwise.
    /// </remarks>
    /// <param name="message">The error message.</param>
    /// <param name="lineRange">The line range where the error occurred, or <see langword="null"/> if the error is not related to a line.</param>
    /// <param name="detail">The additional diagnostic information, or <see langword="null"/> if there is none.</param>
    /// <returns>The message, prefixed with the location when a line range is specified and followed by the detail when it is not blank.</returns>
    public static string CreateLdifErrorMessage(string message, (long Start, long? End)? lineRange = null, string? detail = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (lineRange is var (start, end))
        {
            message = end is null
                ? string.Create(CultureInfo.InvariantCulture, $"Line {start}: {message}")
                : string.Create(CultureInfo.InvariantCulture, $"Lines {start}-{end}: {message}");
        }

        if (!string.IsNullOrWhiteSpace(detail))
        {
            message = $"{message} {detail}";
        }

        return message;
    }
}