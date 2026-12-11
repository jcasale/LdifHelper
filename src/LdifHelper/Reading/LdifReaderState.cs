namespace LdifHelper.Reading;

/// <summary>
/// Represents the state of the LDIF reader state machine.
/// </summary>
internal enum LdifReaderState
{
    /// <summary>
    /// Represents the default, unused state.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represents the initial state without an open record, checking for an optional version-spec.
    /// </summary>
    Version,

    /// <summary>
    /// Represents the initial state without an open record, expecting a dn-spec.
    /// </summary>
    InitialDistinguishedName,

    /// <summary>
    /// Represents the content-mode state without an open record, looking for the next record's dn-spec.
    /// </summary>
    ContentDistinguishedName,

    /// <summary>
    /// Represents the changes-mode state without an open record, looking for the next record's dn-spec.
    /// </summary>
    ChangesDistinguishedName,

    /// <summary>
    /// Indicates that the first record is open, discriminating between content and changes.
    /// </summary>
    Discriminating,

    /// <summary>
    /// Indicates a content record is open, reading attrval-specs.
    /// </summary>
    ContentRecordBody,

    /// <summary>
    /// Indicates a change record is open, reading optional controls.
    /// </summary>
    ChangeRecordControls,

    /// <summary>
    /// Indicates a change record is open, parsing the changetype line.
    /// </summary>
    ChangeRecordChangeType,

    /// <summary>
    /// Indicates a change-add record is open, reading attrval-specs.
    /// </summary>
    ChangeAddBody,

    /// <summary>
    /// Indicates a change-delete record is open, expecting the terminating empty line.
    /// </summary>
    ChangeDeleteBody,

    /// <summary>
    /// Indicates a change-moddn record is open, expecting the newrdn line.
    /// </summary>
    ChangeModDnNewRdn,

    /// <summary>
    /// Indicates a change-moddn record is open, expecting the deleteoldrdn line.
    /// </summary>
    ChangeModDnDeleteOldRdn,

    /// <summary>
    /// Indicates a change-moddn record is open, expecting an optional newsuperior or an empty line.
    /// </summary>
    ChangeModDnNewSuperior,

    /// <summary>
    /// Indicates a change-moddn record is open, newsuperior parsed, expecting an empty line to close the record.
    /// </summary>
    ChangeModDnClosing,

    /// <summary>
    /// Indicates a change-modify record is open, expecting a mod-spec or an empty line to close the record.
    /// </summary>
    ChangeModifyModSpec,

    /// <summary>
    /// Indicates a change-modify record is open, inside a mod-spec, reading attrval-specs or a <c>-</c> terminator.
    /// </summary>
    ChangeModifyAttrvalSpec,

    /// <summary>
    /// Indicates a change-modify record is open, a mod-spec terminated by <c>-</c>, adding it to the mod-spec list.
    /// </summary>
    ChangeModifyModSpecFinalizing
}