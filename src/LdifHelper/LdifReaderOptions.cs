namespace LdifHelper;

/// <summary>
/// Represents the options that control how LDIF (LDAP Data Interchange Format) content is read.
/// </summary>
public sealed record LdifReaderOptions
{
    /// <summary>
    /// Gets a value indicating whether a change-add record without any attrval-spec entries is returned instead of causing an exception.
    /// </summary>
    /// <remarks>
    /// RFC 2849 requires a change-add record to contain at least one attrval-spec entry, so enabling this option accepts non-compliant content.
    /// </remarks>
    /// <value><see langword="true"/> to return change-add records that have no attributes; <see langword="false"/> to throw a <see cref="LdifSyntaxException"/>.</value>
    public bool AllowEmptyChangeAdd { get; init; }
}