namespace LdifHelper.Reading;

/// <summary>
/// Represents the outcome of parsing the value of an LDAP control.
/// </summary>
internal enum LdifControlKind
{
    /// <summary>
    /// Represents a failure parsing the control.
    /// </summary>
    Invalid = 0,

    /// <summary>
    /// Represents the absence of a value.
    /// </summary>
    NoValue,

    /// <summary>
    /// Represents a plain text value that may be empty but not <see langword="null"/>.
    /// </summary>
    String,

    /// <summary>
    /// Represents a plain text value in URL form.
    /// </summary>
    Url,

    /// <summary>
    /// Represents a value in Base64 form that has been decoded to bytes.
    /// </summary>
    Bytes
}