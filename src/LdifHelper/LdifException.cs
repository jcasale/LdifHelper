namespace LdifHelper;

/// <summary>
/// Represents the base exception for all LDIF-related errors.
/// </summary>
public abstract class LdifException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LdifException"/> class.
    /// </summary>
    protected LdifException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    protected LdifException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    protected LdifException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}