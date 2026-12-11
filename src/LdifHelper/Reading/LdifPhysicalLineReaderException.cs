namespace LdifHelper.Reading;

/// <summary>
/// Represents the exception thrown when an error occurs with the LDIF physical line reader.
/// </summary>
public sealed class LdifPhysicalLineReaderException : LdifException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifPhysicalLineReaderException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public LdifPhysicalLineReaderException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifPhysicalLineReaderException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public LdifPhysicalLineReaderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}