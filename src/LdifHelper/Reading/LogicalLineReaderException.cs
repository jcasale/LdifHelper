namespace LdifHelper.Reading;

/// <summary>
/// Represents the exception thrown when an error occurs with the LDIF logical line reader.
/// </summary>
public sealed class LogicalLineReaderException : LdifException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LogicalLineReaderException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public LogicalLineReaderException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogicalLineReaderException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public LogicalLineReaderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}