namespace LdifHelper;

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using LdifHelper.Comparers;
using LdifHelper.Reading;

using static LdifHelper.Reading.ErrorMessages;
using static LdifHelper.Reading.LineParser;
using static LdifHelper.Syntax.Constants;
using static LdifHelper.Syntax.Validator;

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
    /// <exception cref="InvalidOperationException">Thrown when the <paramref name="kind"/> is not a kind that can create an attrval-spec.</exception>
    private static AttrvalSpec CreateAttrvalSpec(ValueKind kind, string name, IList<string> options, string? stringValue, byte[]? bytesValue) => kind switch
    {
        ValueKind.String => new(name, options, stringValue!, false),
        ValueKind.Url => new(name, options, stringValue!, true),
        ValueKind.Bytes => new(name, options, ImmutableCollectionsMarshal.AsImmutableArray(bytesValue!)),
        _ => throw new InvalidOperationException($"An attrval-spec cannot be created from a value of kind \"{kind}\".")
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
    /// <exception cref="InvalidOperationException">Thrown when the <paramref name="kind"/> is not a kind that can create a control.</exception>
    private static LdapControl CreateControl(ControlKind kind, string oid, bool? isCritical, string? stringValue, byte[]? bytesValue) => kind switch
    {
        ControlKind.NoValue => new(oid, isCritical),
        ControlKind.String => new(oid, isCritical, stringValue!, false),
        ControlKind.Url => new(oid, isCritical, stringValue!, true),
        ControlKind.Bytes => new(oid, isCritical, ImmutableCollectionsMarshal.AsImmutableArray(bytesValue!)),
        _ => throw new InvalidOperationException($"A control cannot be created from a value of kind \"{kind}\".")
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
    /// <exception cref="PhysicalLineReaderException">Thrown when an error occurs reading the LDIF content.</exception>
    /// <exception cref="LogicalLineReaderException">Thrown when an error occurs parsing an LDIF logical line.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the parser reaches an inconsistent internal state.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    private static async IAsyncEnumerable<LdifRecord> ReadRecordsAsync(TextReader reader, LdifReaderOptions readerOptions, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var physicalReader = new PhysicalLineReader(reader);
        var logicalReader = new LogicalLineReader(physicalReader);

        var state = ReaderState.Version;
        LogicalLine line;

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
            line = await logicalReader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            var eof = line.Text is null;

            // The final record is not required to be followed by an empty line, so at the end of input treat it as closed.
            if (eof && !IsRecordClosableAtEof(state))
            {
                break;
            }

            var span = eof ? [] : line.Text.AsSpan();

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
                            throw new LdifSyntaxException("Invalid version-number.")
                            {
                                LineRange = line,
                                Detail = error
                            };
                        }

                        if (!IsValidVersion(version))
                        {
                            throw new LdifSyntaxException("The version-number value must be \"1\".")
                            {
                                LineRange = line
                            };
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
                        throw new LdifSyntaxException("Invalid dn-spec.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("A record contains an invalid Base64 encoded dn value.")
                            {
                                LineRange = line,
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("A record contains an invalid Base64 encoded dn value.", e)
                            {
                                LineRange = line
                            };
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("A record contains an invalid dn value.")
                        {
                            LineRange = line,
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
                        throw new LdifSyntaxException("An attrval record contains an invalid dn-spec.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("An attrval record contains an invalid Base64 encoded dn value.")
                            {
                                LineRange = line,
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("An attrval record contains an invalid Base64 encoded dn value.", e)
                            {
                                LineRange = line
                            };
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("An attrval record contains an invalid dn value.")
                        {
                            LineRange = line,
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
                        throw new LdifSyntaxException("A change record contains an invalid dn-spec.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    if (isEncoded)
                    {
                        if (!TryDecodeBase64(dn, out bytesValue, out error))
                        {
                            throw new LdifSyntaxException("A change record contains an invalid Base64 encoded dn value.")
                            {
                                LineRange = line,
                                Detail = error
                            };
                        }

                        try
                        {
                            distinguishedName = StrictUtf8.GetString(bytesValue!);
                        }
                        catch (Exception e)
                        {
                            throw new LdifSyntaxException("A change record contains an invalid Base64 encoded dn value.", e)
                            {
                                LineRange = line
                            };
                        }
                    }
                    else
                    {
                        distinguishedName = dn;
                    }

                    if (!IsValidDistinguishedName(distinguishedName))
                    {
                        throw new LdifSyntaxException("A change record contains an invalid dn value.")
                        {
                            LineRange = line,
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
                            throw new LdifSyntaxException("A change record contains an invalid control.")
                            {
                                LineRange = line,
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

                    throw new LdifSyntaxException("A change record requires a changetype line after the dn or control lines.")
                    {
                        LineRange = line
                    };

                // An open change record is discriminating the type.
                case ReaderState.ChangeRecordChangeType:

                    if (!TryParseChangeRecord(span, out var changeType, out error))
                    {
                        throw new LdifSyntaxException("A change record contains an invalid changetype.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    state = changeType switch
                    {
                        ChangeType.Add => ReaderState.ChangeAddBody,
                        ChangeType.Delete => ReaderState.ChangeDeleteBody,
                        ChangeType.ModDn or ChangeType.ModRdn => ReaderState.ChangeModDnNewRdn,
                        ChangeType.Modify => ReaderState.ChangeModifyModSpec,
                        _ => throw new InvalidOperationException(CreateLdifErrorMessage($"A change record contains an unknown changetype: \"{changeType}\".", line))
                    };

                    break;

                // An open change-add record is either continuing or closing.
                case ReaderState.ChangeAddBody:

                    if (span.IsEmpty)
                    {
                        // Finalize change-add record.
                        if (distinguishedName is null)
                        {
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-add record was terminated without a dn.", line));
                        }

                        if (attributes.Count == 0 && !readerOptions.AllowEmptyChangeAdd)
                        {
                            throw new LdifSyntaxException("A change-add record requires at least one attrval-spec entry.")
                            {
                                LineRange = line
                            };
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
                        throw new LdifSyntaxException("A change-add record contains an invalid attrval-spec.")
                        {
                            LineRange = line,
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
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-delete record was terminated without a dn.", line));
                        }

                        yield return new ChangeDeleteRecord(distinguishedName, controls);

                        distinguishedName = null;
                        controls.Clear();

                        state = ReaderState.ChangesDistinguishedName;

                        break;
                    }

                    throw new LdifSyntaxException("A change-delete record cannot contain any content.")
                    {
                        LineRange = line
                    };

                // An open change-moddn record is continuing with a newrdn line.
                case ReaderState.ChangeModDnNewRdn:

                    if (!span.StartsWith(PrefixNewRdn, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a newrdn line after the changetype line.")
                        {
                            LineRange = line
                        };
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out bytesValue, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid newrdn value.")
                            {
                                LineRange = line,
                                Detail = error
                            };

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the newrdn value in URL form.")
                            {
                                LineRange = line
                            };

                        case ValueKind.Bytes:

                            try
                            {
                                newRdn = StrictUtf8.GetString(bytesValue.AsSpan());
                            }
                            catch (Exception e)
                            {
                                throw new LdifSyntaxException("A change-moddn contains an invalid Base64 encoded newrdn value.", e)
                                {
                                    LineRange = line
                                };
                            }

                            if (string.IsNullOrWhiteSpace(newRdn))
                            {
                                throw new LdifSyntaxException("A change-moddn record requires a newrdn value.")
                                {
                                    LineRange = line
                                };
                            }

                            break;

                        case ValueKind.String:

                            newRdn = stringValue;

                            break;

                        default:

                            throw new InvalidOperationException(CreateLdifErrorMessage($"Unexpected newrdn type: \"{kind}\".", line));
                    }

                    if (string.IsNullOrWhiteSpace(newRdn))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a newrdn value.")
                        {
                            LineRange = line
                        };
                    }

                    state = ReaderState.ChangeModDnDeleteOldRdn;

                    break;

                // An open change-moddn record is continuing with a deleteoldrdn line.
                case ReaderState.ChangeModDnDeleteOldRdn:

                    if (!span.StartsWith(PrefixDeleteOldRdn, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record requires a deleteoldrdn line after the newrdn line.")
                        {
                            LineRange = line
                        };
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out _, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid deleteoldrdn value.")
                            {
                                LineRange = line,
                                Detail = error
                            };

                        case ValueKind.Bytes:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the deleteoldrdn value in Base64-encoded form.")
                            {
                                LineRange = line
                            };

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the deleteoldrdn value in URL form.")
                            {
                                LineRange = line
                            };

                        case ValueKind.String:

                            break;

                        default:

                            throw new InvalidOperationException(CreateLdifErrorMessage($"Unexpected deleteoldrdn type: \"{kind}\".", line));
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
                        throw new LdifSyntaxException("A change-moddn record requires a deleteoldrdn value of \"0\" or \"1\".")
                        {
                            LineRange = line
                        };
                    }

                    state = ReaderState.ChangeModDnNewSuperior;

                    break;

                // An open change-moddn record is either continuing with a newsuperior line or closing.
                case ReaderState.ChangeModDnNewSuperior:

                    if (span.IsEmpty)
                    {
                        // Finalize change-moddn record (without newsuperior).
                        if (distinguishedName is null)
                        {
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a dn value.", line));
                        }

                        if (string.IsNullOrEmpty(newRdn))
                        {
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a newrdn value.", line));
                        }

                        if (deleteOldRdn is null)
                        {
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a deleteoldrdn value.", line));
                        }

                        yield return new ChangeModDnRecord(distinguishedName, controls, newRdn, deleteOldRdn.Value, newSuperior);

                        distinguishedName = null;
                        controls.Clear();
                        newRdn = null;
                        deleteOldRdn = null;
                        newSuperior = null;

                        state = ReaderState.ChangesDistinguishedName;

                        break;
                    }

                    if (!span.StartsWith(PrefixNewSuperior, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an unexpected line after the deleteoldrdn line.")
                        {
                            LineRange = line
                        };
                    }

                    kind = TryParseAttrvalSpec(span, out _, options, out stringValue, out bytesValue, out error);

                    options.Clear();

                    switch (kind)
                    {
                        case ValueKind.Invalid:

                            throw new LdifSyntaxException("A change-moddn record contains an invalid newsuperior value.")
                            {
                                LineRange = line,
                                Detail = error
                            };

                        case ValueKind.Url:

                            throw new LdifSyntaxException("A change-moddn record cannot specify the newsuperior value in URL form.")
                            {
                                LineRange = line
                            };

                        case ValueKind.Bytes:

                            try
                            {
                                newSuperior = StrictUtf8.GetString(bytesValue.AsSpan());
                            }
                            catch (Exception e)
                            {
                                throw new LdifSyntaxException("A change-moddn contains an invalid Base64 encoded newsuperior value.", e)
                                {
                                    LineRange = line
                                };
                            }

                            break;

                        case ValueKind.String:

                            newSuperior = stringValue ?? string.Empty;

                            break;

                        default:

                            throw new InvalidOperationException(CreateLdifErrorMessage($"Unexpected newsuperior type: \"{kind}\".", line));
                    }

                    if (!IsValidDistinguishedName(newSuperior))
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an invalid newsuperior value.")
                        {
                            LineRange = line,
                            Detail = "A distinguished name cannot consist only of white-space characters."
                        };
                    }

                    state = ReaderState.ChangeModDnClosing;

                    break;

                // An open change-moddn record has parsed newsuperior and is expecting an empty line to close.
                case ReaderState.ChangeModDnClosing:

                    if (!span.IsEmpty)
                    {
                        throw new LdifSyntaxException("A change-moddn record contains an unexpected line after the newsuperior line.")
                        {
                            LineRange = line
                        };
                    }

                    // Finalize change-moddn record (with newsuperior).
                    if (distinguishedName is null)
                    {
                        throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a dn value.", line));
                    }

                    if (string.IsNullOrEmpty(newRdn))
                    {
                        throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a newrdn value.", line));
                    }

                    if (deleteOldRdn is null)
                    {
                        throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a deleteoldrdn value.", line));
                    }

                    if (newSuperior is null)
                    {
                        throw new InvalidOperationException(CreateLdifErrorMessage("A change-moddn record was terminated without a newsuperior value.", line));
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
                            throw new InvalidOperationException(CreateLdifErrorMessage("A change-modify record was terminated without a dn value.", line));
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
                        throw new LdifSyntaxException("A change-modify record requires a valid mod-spec line after the changetype line.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    state = ReaderState.ChangeModifyAttrvalSpec;

                    break;

                // An open change-modify record is either continuing with an attrval-spec line or closing the mod-spec.
                case ReaderState.ChangeModifyAttrvalSpec:

                    if (span.IsEmpty)
                    {
                        throw new LdifSyntaxException("A change-modify record contains an empty line in the middle of a mod-spec.")
                        {
                            LineRange = line
                        };
                    }

                    if (span.Length == 1 && span[0] == '-')
                    {
                        goto case ReaderState.ChangeModifyModSpecFinalizing;
                    }

                    kind = TryParseAttrvalSpec(span, out name, options, out stringValue, out bytesValue, out error);

                    if (kind is ValueKind.Invalid)
                    {
                        throw new LdifSyntaxException("A change-modify record contains an invalid attrval-spec.")
                        {
                            LineRange = line,
                            Detail = error
                        };
                    }

                    if (!string.Equals(modSpecName, name, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new LdifSyntaxException("A change-modify record contains an attrval-spec with a different attribute name than the mod-spec.")
                        {
                            LineRange = line
                        };
                    }

                    if (!StringMultisetComparer.OrdinalIgnoreCase.Equals(modSpecOptions, options))
                    {
                        throw new LdifSyntaxException("A change-modify record contains an attrval-spec with different options than the mod-spec.")
                        {
                            LineRange = line
                        };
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
                            throw new InvalidOperationException(CreateLdifErrorMessage("An attrval record was terminated without a dn value.", line));
                        }

                        if (attributes.Count == 0)
                        {
                            throw new LdifSyntaxException("An attrval record requires at least one attrval-spec entry.")
                            {
                                LineRange = line
                            };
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
                        throw new LdifSyntaxException("An attrval record contains an invalid attrval-spec.")
                        {
                            LineRange = line,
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
                        throw new LdifSyntaxException("A change-modify record contains a mod-spec that was terminated without an attribute name.")
                        {
                            LineRange = line
                        };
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

                            throw new InvalidOperationException(CreateLdifErrorMessage($"Unknown mod-spec type: \"{modSpecType}\".", line));
                    }

                    modSpecType = default;
                    modSpecName = null;
                    modSpecOptions.Clear();
                    attributes.Clear();

                    state = ReaderState.ChangeModifyModSpec;

                    break;

                default:

                    throw new InvalidOperationException(CreateLdifErrorMessage($"Unknown LDIF reader state: \"{state}\".", line));
            }

            if (eof)
            {
                break;
            }
        }

        if (IsRecordOpen(state))
        {
            throw new LdifSyntaxException("The LDIF input has ended with an open record.")
            {
                LineRange = line
            };
        }
    }
}