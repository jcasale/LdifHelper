namespace LdifHelper;

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using static LdifHelper.Constants;
using static LdifHelper.ErrorMessages;
using static LdifHelper.LineParser;
using static LdifHelper.Validator;

public static partial class LdifSerializer
{
    /// <summary>
    /// Creates an attrval-spec from a successfully parsed value.
    /// </summary>
    /// <param name="kind">The kind of value that was parsed.</param>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="stringValue">The text value when <paramref name="kind"/> is <see cref="ValueKind.String"/> or <see cref="ValueKind.Url"/>.</param>
    /// <param name="bytesValue">The decoded value when <paramref name="kind"/> is <see cref="ValueKind.Bytes"/>, which is owned by the result.</param>
    /// <returns>The attrval-spec.</returns>
    private static AttrvalSpec CreateAttrvalSpec(ValueKind kind, string name, IList<string> options, string? stringValue, byte[]? bytesValue) => kind switch
    {
        ValueKind.String => new(name, options, stringValue!, false),
        ValueKind.Url => new(name, options, stringValue!, true),
        ValueKind.Bytes => new(name, options, ImmutableCollectionsMarshal.AsImmutableArray(bytesValue!)),
        _ => throw new UnreachableException($"An attrval-spec cannot be created from a value of kind \"{kind}\".")
    };

    /// <summary>
    /// Creates a control from a successfully parsed value.
    /// </summary>
    /// <param name="kind">The kind of value that was parsed.</param>
    /// <param name="oid">The object identifier of the control type.</param>
    /// <param name="isCritical">The optional criticality of the control.</param>
    /// <param name="stringValue">The text value when <paramref name="kind"/> is <see cref="ControlKind.String"/> or <see cref="ControlKind.Url"/>.</param>
    /// <param name="bytesValue">The decoded value when <paramref name="kind"/> is <see cref="ControlKind.Bytes"/>, which is owned by the result.</param>
    /// <returns>The control.</returns>
    private static LdapControl CreateControl(ControlKind kind, string oid, bool? isCritical, string? stringValue, byte[]? bytesValue) => kind switch
    {
        ControlKind.NoValue => new(oid, isCritical),
        ControlKind.String => new(oid, isCritical, stringValue!, false),
        ControlKind.Url => new(oid, isCritical, stringValue!, true),
        ControlKind.Bytes => new(oid, isCritical, ImmutableCollectionsMarshal.AsImmutableArray(bytesValue!)),
        _ => throw new UnreachableException($"A control cannot be created from a value of kind \"{kind}\".")
    };

    /// <summary>
    /// Determines whether a record in the specified state can be closed at EOF instead of an empty line.
    /// </summary>
    /// <remarks>
    /// The <see cref="IsRecordClosableAtEof"/> method is a strict subset of the <see cref="IsRecordOpen"/> method.
    /// A record must be open to be closable, and a closable record can be finalized at EOF exactly as an empty line would.
    /// </remarks>
    /// <param name="state">The parser state to check.</param>
    /// <returns><see langword="true"/> if the record can be closed at EOF; otherwise, <see langword="false"/>.</returns>
    private static bool IsRecordClosableAtEof(ReaderState state) => state is
        ReaderState.ContentRecordBody or
        ReaderState.ChangeAddBody or
        ReaderState.ChangeDeleteBody or
        ReaderState.ChangeModDnNewSuperior or
        ReaderState.ChangeModDnClosing or
        ReaderState.ChangeModifyModSpec;

    /// <summary>
    /// Determines whether the specified state indicates a record is currently open.
    /// </summary>
    /// <remarks>
    /// The <see cref="IsRecordOpen"/> method is a superset of the <see cref="IsRecordClosableAtEof"/> method.
    /// The records that cannot be closed at EOF are those which still require additional data.
    /// </remarks>
    /// <param name="state">The parser state to check.</param>
    /// <returns><see langword="true"/> if a record is open; otherwise, <see langword="false"/>.</returns>
    private static bool IsRecordOpen(ReaderState state) => state is
        ReaderState.Discriminating or
        ReaderState.ContentRecordBody or
        ReaderState.ChangeRecordControls or
        ReaderState.ChangeAddBody or
        ReaderState.ChangeDeleteBody or
        ReaderState.ChangeModDnNewRdn or
        ReaderState.ChangeModDnDeleteOldRdn or
        ReaderState.ChangeModDnNewSuperior or
        ReaderState.ChangeModDnClosing or
        ReaderState.ChangeModifyModSpec or
        ReaderState.ChangeModifyAttrvalSpec;

    /// <summary>
    /// Parses LDIF (LDAP Data Interchange Format) content.
    /// </summary>
    /// <param name="reader">The text reader that provides the LDIF content to parse, which has already been validated.</param>
    /// <param name="readerOptions">The options that control how the content is read, which have already been validated.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>An asynchronous sequence of LDIF records parsed from the content.</returns>
    /// <exception cref="LdifLineReaderException">Thrown when an error occurs reading the LDIF content or a logical line is malformed or too long.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    private static async IAsyncEnumerable<LdifRecord> ReadRecordsAsync(TextReader reader, LdifReaderOptions readerOptions, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // The caller retains ownership of the reader, so leave it open when the line reader is disposed.
        using var lineReader = new LdifLineReader(reader, true, maxLineLength: readerOptions.MaxLogicalLineLength);

        var state = ReaderState.Version;

        string? distinguishedName = null;
        IList<string> options = [];
        var attributes = new List<AttrvalSpec>();
        var controls = new List<LdapControl>();
        string? newRdn = null;
        bool? deleteOldRdn = null;
        string? newSuperior = null;
        ModSpecType modSpecType = default;
        string? modSpecName = null;
        IList<string> modSpecOptions = [];
        var changes = new List<ModSpec>();

        while (true)
        {
            var eof = !await lineReader.ReadAsync(cancellationToken).ConfigureAwait(false);

            // Skip comment lines, including folded ones, before they reach the state machine.
            if (!eof && lineReader.Current is ['#', ..])
            {
                continue;
            }

            // At the end of input, allow a complete record to fall through. The empty span acts as a terminating empty line,
            // so the state machine yields the record and the "if (eof)" check exits the loop. Otherwise, exit now and let
            // the open record check after the loop handle any incomplete record.
            if (eof && !IsRecordClosableAtEof(state))
            {
                break;
            }

            // The current line is a view into the line reader's buffer, which is empty at the end of input.
            var span = lineReader.Current;

            string dn;
            string name;
            string? stringValue;
            byte[]? bytesValue;
            ValueKind kind;
            bool isEncoded;
            string? error;

            switch (state)
            {
                // A new LDIF file has started, checking for an optional version-spec.
                case ReaderState.Version:

                    state = ReaderState.InitialDistinguishedName;

                    // If a version-spec is present, it must be the first line.
                    if (span.StartsWith(PrefixVersionSpec, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!TryParseVersionSpec(span, out var version, out error))
                        {
                            throw new LdifSyntaxException("Invalid version-number.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };
                        }

                        if (!IsValidVersion(version))
                        {
                            throw new LdifSyntaxException("The version-number value must be \"1\".", lineReader.StartLineNumber, lineReader.EndLineNumber);
                        }

                        break;
                    }

                    // Begin looking for a dn-spec.
                    goto case ReaderState.InitialDistinguishedName;

                // A new LDIF file has started with or without a version-spec, expecting a dn-spec.
                case ReaderState.InitialDistinguishedName:

                    // Skip any leading empty lines before the start of the first record.
                    if (span.IsEmpty)
                    {
                        break;
                    }

                    if (!TryParseDnSpec(span, out dn, out isEncoded, out error))
                    {
                        throw new LdifSyntaxException("Invalid dn-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("A record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("A record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber, e);
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("A record contains an invalid dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = "A distinguished name cannot consist only of white-space characters."
                        };
                    }

                    state = ReaderState.Discriminating;

                    break;

                // The LDIF file is discriminating between content and changes.
                case ReaderState.Discriminating:

                    // An optional control line indicates the input file must contain change records.
                    if (span.StartsWith(PrefixControl, StringComparison.OrdinalIgnoreCase))
                    {
                        // Set the state to change records.
                        state = ReaderState.ChangeRecordControls;

                        goto case ReaderState.ChangeRecordControls;
                    }

                    // A changetype line indicates the input file must contain change records.
                    if (span.StartsWith(PrefixChangeType, StringComparison.OrdinalIgnoreCase))
                    {
                        goto case ReaderState.ChangeRecordChangeType;
                    }

                    // The input file must contain attrval records.
                    state = ReaderState.ContentRecordBody;

                    goto case ReaderState.ContentRecordBody;

                // A new attrval record is opening.
                case ReaderState.ContentDistinguishedName:

                    // Skip any leading empty lines before the start of a new record.
                    if (span.IsEmpty)
                    {
                        break;
                    }

                    if (!TryParseDnSpec(span, out dn, out isEncoded, out error))
                    {
                        throw new LdifSyntaxException("An attrval record contains an invalid dn-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("An attrval record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("An attrval record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber, e);
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("An attrval record contains an invalid dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = "A distinguished name cannot consist only of white-space characters."
                        };
                    }

                    state = ReaderState.ContentRecordBody;

                    break;

                // A new change record is opening.
                case ReaderState.ChangesDistinguishedName:

                    // Skip any leading empty lines before the start of a new record.
                    if (span.IsEmpty)
                    {
                        break;
                    }

                    if (!TryParseDnSpec(span, out dn, out isEncoded, out error))
                    {
                        throw new LdifSyntaxException("A change record contains an invalid dn-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("A change record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("A change record contains an invalid Base64 encoded dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber, e);
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("A change record contains an invalid dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = "A distinguished name cannot consist only of white-space characters."
                        };
                    }

                    state = ReaderState.ChangeRecordControls;

                    break;

                // An open change record is parsing controls or starting the change record.
                case ReaderState.ChangeRecordControls:

                    // Continue parsing optional controls.
                    if (span.StartsWith(PrefixControl, StringComparison.OrdinalIgnoreCase))
                    {
                        var controlKind = TryParseControl(span, out var controlType, out var criticality, out stringValue, out bytesValue, out error);

                        if (controlKind is ControlKind.Invalid)
                        {
                            throw new LdifSyntaxException("A change record contains an invalid control.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };
                        }

                        controls.Add(CreateControl(controlKind, controlType, criticality, stringValue, bytesValue));

                        break;
                    }

                    // Otherwise a change record is required.
                    if (span.StartsWith(PrefixChangeType, StringComparison.OrdinalIgnoreCase))
                    {
                        goto case ReaderState.ChangeRecordChangeType;
                    }

                    throw new LdifSyntaxException("A change record requires a changetype line after the dn or control lines.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                // An open change record is discriminating the type.
                case ReaderState.ChangeRecordChangeType:

                    if (!TryParseChangeRecord(span, out var changeType, out error))
                    {
                        throw new LdifSyntaxException("A change record contains an invalid changetype.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    state = changeType switch
                    {
                        ChangeType.Add => ReaderState.ChangeAddBody,
                        ChangeType.Delete => ReaderState.ChangeDeleteBody,
                        ChangeType.ModDn or ChangeType.ModRdn => ReaderState.ChangeModDnNewRdn,
                        ChangeType.Modify => ReaderState.ChangeModifyModSpec,
                        _ => throw new UnreachableException(CreateLdifErrorMessage($"A change record contains an unknown changetype: \"{changeType}\".", lineReader.StartLineNumber, lineReader.EndLineNumber))
                    };

                    break;

                // An open change-add record is either continuing or closing.
                case ReaderState.ChangeAddBody:

                    if (span.IsEmpty)
                    {
                        // Finalize change-add record.
                        if (distinguishedName is null)
                        {
                            throw new UnreachableException(CreateLdifErrorMessage("A change-add record was terminated without a dn.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                        }

                        if (attributes.Count == 0 && !readerOptions.AllowEmptyChangeAdd)
                        {
                            throw new LdifSyntaxException("A change-add record requires at least one attrval-spec entry.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                        }

                        yield return new ChangeAddRecord(distinguishedName, controls, attributes, readerOptions.AllowEmptyChangeAdd);

                        distinguishedName = null;
                        controls.Clear();
                        attributes.Clear();

                        state = ReaderState.ChangesDistinguishedName;

                        break;
                    }

                    kind = TryParseAttrvalSpec(span, out name, options, out stringValue, out bytesValue, out error);

                    if (kind is ValueKind.Invalid)
                    {
                        throw new LdifSyntaxException("A change-add record contains an invalid attrval-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    attributes.Add(CreateAttrvalSpec(kind, name, options, stringValue, bytesValue));

                    options.Clear();

                    break;

                // An open change-delete record is closing.
                case ReaderState.ChangeDeleteBody:

                    if (span.IsEmpty)
                    {
                        // Finalize change-delete record.
                        if (distinguishedName is null)
                        {
                            throw new UnreachableException(CreateLdifErrorMessage("A change-delete record was terminated without a dn.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                        }

                        yield return new ChangeDeleteRecord(distinguishedName, controls);

                        distinguishedName = null;
                        controls.Clear();

                        state = ReaderState.ChangesDistinguishedName;

                        break;
                    }

                    throw new LdifSyntaxException("A change-delete record cannot contain any content.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                // An open change-moddn record is continuing with a newrdn line.
                case ReaderState.ChangeModDnNewRdn:

                    if (!span.StartsWith(PrefixNewRdn, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a newrdn line after the changetype line.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out bytesValue, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid newrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the newrdn value in URL form.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                        case ValueKind.Bytes:

                            try
                            {
                                newRdn = StrictUtf8.GetString(bytesValue.AsSpan());
                            }
                            catch (Exception e)
                            {
                                throw new LdifSyntaxException("A change-moddn contains an invalid Base64 encoded newrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber, e);
                            }

                            if (string.IsNullOrWhiteSpace(newRdn))
                            {
                                throw new LdifSyntaxException("A change-moddn record requires a newrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                            }

                            break;

                        case ValueKind.String:

                            newRdn = stringValue;

                            break;

                        default:

                            throw new UnreachableException(CreateLdifErrorMessage($"Unexpected newrdn type: \"{kind}\".", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (string.IsNullOrWhiteSpace(newRdn))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a newrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    state = ReaderState.ChangeModDnDeleteOldRdn;

                    break;

                // An open change-moddn record is continuing with a deleteoldrdn line.
                case ReaderState.ChangeModDnDeleteOldRdn:

                    if (!span.StartsWith(PrefixDeleteOldRdn, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a deleteoldrdn line after the newrdn line.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out _, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid deleteoldrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };

                        case ValueKind.Bytes:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the deleteoldrdn value in Base64-encoded form.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the deleteoldrdn value in URL form.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                        case ValueKind.String:

                            break;

                        default:

                            throw new UnreachableException(CreateLdifErrorMessage($"Unexpected deleteoldrdn type: \"{kind}\".", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (string.Equals(stringValue, "0", StringComparison.Ordinal))
                    {
                        deleteOldRdn = false;
                    }
                    else if (string.Equals(stringValue, "1", StringComparison.Ordinal))
                    {
                        deleteOldRdn = true;
                    }
                    else
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a deleteoldrdn value of \"0\" or \"1\".", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    state = ReaderState.ChangeModDnNewSuperior;

                    break;

                // An open change-moddn record is either continuing with a newsuperior line or closing.
                case ReaderState.ChangeModDnNewSuperior:

                    if (span.IsEmpty)
                    {
                        goto case ReaderState.ChangeModDnClosing;
                    }

                    if (!span.StartsWith(PrefixNewSuperior, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an unexpected line after the deleteoldrdn line.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out bytesValue, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid newsuperior value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                            {
                                Detail = error
                            };

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the newsuperior value in URL form.", lineReader.StartLineNumber, lineReader.EndLineNumber);

                        case ValueKind.Bytes:

                            try
                            {
                                newSuperior = StrictUtf8.GetString(bytesValue.AsSpan());
                            }
                            catch (Exception e)
                            {
                                throw new LdifSyntaxException("A change-moddn contains an invalid Base64 encoded newsuperior value.", lineReader.StartLineNumber, lineReader.EndLineNumber, e);
                            }

                            break;

                        case ValueKind.String:

                            newSuperior = stringValue ?? string.Empty;

                            break;

                        default:

                            throw new UnreachableException(CreateLdifErrorMessage($"Unexpected newsuperior type: \"{kind}\".", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (!IsValidDistinguishedName(newSuperior))
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an invalid newsuperior value.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = "A distinguished name cannot consist only of white-space characters."
                        };
                    }

                    state = ReaderState.ChangeModDnClosing;

                    break;

                // An open change-moddn record has parsed newsuperior and is expecting an empty line to close.
                case ReaderState.ChangeModDnClosing:

                    if (!span.IsEmpty)
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an unexpected line after the newsuperior line.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    // Finalize the change-moddn record with or without a newsuperior value.
                    if (distinguishedName is null)
                    {
                        throw new UnreachableException(CreateLdifErrorMessage("A change-moddn record was terminated without a dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (string.IsNullOrEmpty(newRdn))
                    {
                        throw new UnreachableException(CreateLdifErrorMessage("A change-moddn record was terminated without a newrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (deleteOldRdn is null)
                    {
                        throw new UnreachableException(CreateLdifErrorMessage("A change-moddn record was terminated without a deleteoldrdn value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    if (state == ReaderState.ChangeModDnClosing && newSuperior is null)
                    {
                        throw new UnreachableException(CreateLdifErrorMessage("A change-moddn record was terminated without a newsuperior value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    yield return new ChangeModDnRecord(distinguishedName, controls, newRdn, deleteOldRdn.Value, newSuperior);

                    distinguishedName = null;
                    controls.Clear();
                    newRdn = null;
                    deleteOldRdn = null;
                    newSuperior = null;

                    state = ReaderState.ChangesDistinguishedName;

                    break;

                // An open change-modify record is discriminating the mod-spec type or closing.
                case ReaderState.ChangeModifyModSpec:

                    if (span.IsEmpty)
                    {
                        // Finalize change-modify record.
                        if (distinguishedName is null)
                        {
                            throw new UnreachableException(CreateLdifErrorMessage("A change-modify record was terminated without a dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                        }

                        yield return new ChangeModifyRecord(distinguishedName, controls, changes);

                        distinguishedName = null;
                        controls.Clear();
                        changes.Clear();

                        state = ReaderState.ChangesDistinguishedName;

                        break;
                    }

                    if (!TryParseModSpec(span, out modSpecType, out modSpecName, modSpecOptions, out error))
                    {
                        throw new LdifSyntaxException("A change-modify record requires a valid mod-spec line after the changetype line.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    state = ReaderState.ChangeModifyAttrvalSpec;

                    break;

                // An open change-modify record is either continuing with an attrval-spec line or closing the mod-spec.
                case ReaderState.ChangeModifyAttrvalSpec:

                    if (span.IsEmpty)
                    {
                        throw new LdifSyntaxException("A change-modify record contains an empty line in the middle of a mod-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    if (span.Length == 1 && span[0] == '-')
                    {
                        goto case ReaderState.ChangeModifyModSpecFinalizing;
                    }

                    kind = TryParseAttrvalSpec(span, out name, options, out stringValue, out bytesValue, out error);

                    if (kind is ValueKind.Invalid)
                    {
                        throw new LdifSyntaxException("A change-modify record contains an invalid attrval-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    if (!string.Equals(modSpecName, name, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-modify record contains an attrval-spec with a different attribute name than the mod-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    if (!StringMultisetComparer.OrdinalIgnoreCase.Equals(modSpecOptions, options))
                    {
                        throw new LdifSyntaxException("A change-modify record contains an attrval-spec with different options than the mod-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    attributes.Add(CreateAttrvalSpec(kind, name, options, stringValue, bytesValue));

                    options.Clear();

                    break;

                // An open attrval record is either continuing or closing.
                case ReaderState.ContentRecordBody:

                    if (span.IsEmpty)
                    {
                        // Finalize attrval record.
                        if (distinguishedName is null)
                        {
                            throw new UnreachableException(CreateLdifErrorMessage("An attrval record was terminated without a dn value.", lineReader.StartLineNumber, lineReader.EndLineNumber));
                        }

                        if (attributes.Count == 0)
                        {
                            throw new LdifSyntaxException("An attrval record requires at least one attrval-spec entry.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                        }

                        yield return new AttrvalRecord(distinguishedName, attributes);

                        distinguishedName = null;
                        attributes.Clear();

                        state = ReaderState.ContentDistinguishedName;

                        break;
                    }

                    kind = TryParseAttrvalSpec(span, out name, options, out stringValue, out bytesValue, out error);

                    if (kind is ValueKind.Invalid)
                    {
                        throw new LdifSyntaxException("An attrval record contains an invalid attrval-spec.", lineReader.StartLineNumber, lineReader.EndLineNumber)
                        {
                            Detail = error
                        };
                    }

                    attributes.Add(CreateAttrvalSpec(kind, name, options, stringValue, bytesValue));

                    options.Clear();

                    break;

                // An open change-modify record is finalizing the mod-spec.
                case ReaderState.ChangeModifyModSpecFinalizing:

                    if (string.IsNullOrEmpty(modSpecName))
                    {
                        throw new LdifSyntaxException("A change-modify record contains a mod-spec that was terminated without an attribute name.", lineReader.StartLineNumber, lineReader.EndLineNumber);
                    }

                    switch (modSpecType)
                    {
                        case ModSpecType.Add:

                            changes.Add(new ModSpecAddEntry(modSpecName, modSpecOptions, attributes));

                            break;

                        case ModSpecType.Delete:

                            changes.Add(new ModSpecDeleteEntry(modSpecName, modSpecOptions, attributes));

                            break;

                        case ModSpecType.Replace:

                            changes.Add(new ModSpecReplaceEntry(modSpecName, modSpecOptions, attributes));

                            break;

                        default:

                            throw new UnreachableException(CreateLdifErrorMessage($"Unknown mod-spec type: \"{modSpecType}\".", lineReader.StartLineNumber, lineReader.EndLineNumber));
                    }

                    modSpecType = default;
                    modSpecName = null;
                    modSpecOptions.Clear();
                    attributes.Clear();

                    state = ReaderState.ChangeModifyModSpec;

                    break;

                default:

                    throw new UnreachableException(CreateLdifErrorMessage($"Unknown LDIF reader state: \"{state}\".", lineReader.StartLineNumber, lineReader.EndLineNumber));
            }

            // The record that was open at the end of input has been yielded above, so stop reading.
            if (eof)
            {
                break;
            }
        }

        if (IsRecordOpen(state))
        {
            throw new LdifSyntaxException("The LDIF input has ended with an open record.", lineReader.StartLineNumber, lineReader.EndLineNumber);
        }
    }
}