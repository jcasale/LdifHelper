namespace LdifHelper;

/// <summary>
/// Represents the options that control how LDIF (LDAP Data Interchange Format) content is written.
/// </summary>
public sealed record LdifWriterOptions
{
    /// <summary>
    /// Gets a value indicating whether lines longer than <see cref="MaximumLineLength"/> characters are folded.
    /// </summary>
    /// <value><see langword="true"/> to fold long lines; <see langword="false"/> to write every line unfolded, ignoring <see cref="MaximumLineLength"/>. The default is <see langword="true"/>.</value>
    public bool FoldLines { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the LDIF version header is written.
    /// </summary>
    /// <value><see langword="true"/> to write the <c>version: 1</c> header; otherwise, <see langword="false"/>. The default is <see langword="true"/>.</value>
    public bool IncludeHeader { get; init; } = true;

    /// <summary>
    /// Gets the maximum number of characters in a line, including the leading space of a continuation line, when <see cref="FoldLines"/> is enabled.
    /// </summary>
    /// <value>The maximum line length. The default is <c>76</c>.</value>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is less than <c>3</c>, the smallest length that can hold a leading space and a surrogate pair.</exception>
    public int MaximumLineLength
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 3);

            field = value;
        }
    } = 76;

    /// <summary>
    /// Gets the kind of line terminator written between lines.
    /// </summary>
    /// <value>The line terminator kind. The default is <see cref="LdifWriterNewLineKind.Windows"/>.</value>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not a defined <see cref="LdifWriterNewLineKind"/> member.</exception>
    public LdifWriterNewLineKind NewLineKind
    {
        get;
        init
        {
            if (!Enum.IsDefined(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The value must be a defined newline kind.");
            }

            field = value;
        }
    }
}