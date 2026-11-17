namespace LdifHelper;

using static LdifHelper.ErrorMessages;

/// <summary>
/// Represents the exception thrown when an LDIF syntax error occurs.
/// </summary>
public sealed class LdifSyntaxException : LdifException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifSyntaxException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    public LdifSyntaxException(string message, long startLineNumber, long endLineNumber)
        : base(message)
    {
        StartLineNumber = startLineNumber;
        EndLineNumber = endLineNumber;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifSyntaxException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="startLineNumber">The starting line number where the error occurred.</param>
    /// <param name="endLineNumber">The ending line number where the error occurred.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public LdifSyntaxException(string message, long startLineNumber, long endLineNumber, Exception innerException)
        : base(message, innerException)
    {
        StartLineNumber = startLineNumber;
        EndLineNumber = endLineNumber;
    }

    /// <summary>
    /// Gets additional diagnostic information if available.
    /// </summary>
    public string? Detail { get; init; }

    /// <summary>
    /// Gets the starting line number where the error occurred.
    /// </summary>
    public long StartLineNumber { get; }

    /// <summary>
    /// Gets the ending line number where the error occurred.
    /// </summary>
    public long EndLineNumber { get; }

    /// <inheritdoc/>
    public override string Message => CreateLdifErrorMessage(base.Message, StartLineNumber, EndLineNumber, Detail);
}