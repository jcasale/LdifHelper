namespace LdifHelper.Reading;

/// <summary>
/// Represents the outcome of parsing the value of an LDIF attrval-spec.
/// </summary>
internal enum LdifValueKind
{
    /// <summary>
    /// Represents a failure parsing the value.
    /// </summary>
    Invalid = 0,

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