namespace LdifHelper;

/// <summary>
/// Represents the exception thrown when an LDIF syntax error occurs.
/// </summary>
public sealed class LdifSyntaxException : LdifException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifSyntaxException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public LdifSyntaxException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifSyntaxException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public LdifSyntaxException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}