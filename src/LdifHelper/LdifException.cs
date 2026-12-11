namespace LdifHelper;

using static LdifHelper.Reading.LdifErrorMessages;

/// <summary>
/// Represents the base exception for all LDIF-related errors.
/// </summary>
public abstract class LdifException : Exception
{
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

    /// <summary>
    /// Prevents a default instance of the <see cref="LdifException"/> class from being created.
    /// </summary>
    private LdifException()
    {
    }

    /// <summary>
    /// Gets additional diagnostic information that supplements the <see cref="Exception.Message"/>.
    /// </summary>
    public string? Detail { get; init; }

    /// <summary>
    /// Gets the line range indicating where the error occurred.
    /// </summary>
    /// <remarks>
    /// Omit the end value to indicate that the error occurs on a single line and not a range of lines.
    /// </remarks>
    public (long Start, long? End)? LineRange
    {
        get;
        init => field = value switch
        {
            { Start: < 1 } => throw new ArgumentOutOfRangeException(nameof(LineRange), "The start line number cannot be less than 1."),
            { End: { } end } range when end < range.Start => throw new ArgumentOutOfRangeException(nameof(LineRange), "The end line number cannot precede the start line number."),
            _ => value
        };
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The message is composed of the following parts, each included only when available:
    /// <list type="number">
    /// <item>The location, formatted as <c>Line N:</c> for a single line or <c>Lines N-M:</c> for a range, when <see cref="LineRange"/> is set.</item>
    /// <item>The message supplied when the exception was created.</item>
    /// <item>The <see cref="Detail"/>, separated by a space, when it is not empty or white space.</item>
    /// </list>
    /// Because the composed text is the message, <see cref="Exception.ToString"/> retains the type name, inner exception and stack trace.
    /// </remarks>
    public override string Message => CreateLdifErrorMessage(base.Message, LineRange, Detail);
}