namespace LdifHelper.Writing;

/// <summary>
/// Represents the kind of LDIF content, which is defined by the first record written and which every later record must match.
/// </summary>
internal enum LdifRecordKind
{
    /// <summary>
    /// Represents the default, undetermined kind.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represents attrval records, as found in <c>ldif-content</c>.
    /// </summary>
    Attrval,

    /// <summary>
    /// Represents change records, as found in <c>ldif-changes</c>.
    /// </summary>
    Change
}