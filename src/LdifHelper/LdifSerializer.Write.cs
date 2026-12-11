namespace LdifHelper;

using System.Buffers;
using System.Buffers.Text;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Text;

using LdifHelper.Writing;

using static LdifHelper.Syntax.LdifConstants;

public static partial class LdifSerializer
{
    private const int StackBufferLength = 256;

    private static readonly SearchValues<char> LineBreakOrNull = SearchValues.Create('\r', '\n', '\0');

    /// <summary>
    /// Writes the LDIF representation of a record, ending with a single line terminator.
    /// </summary>
    /// <remarks>
    /// Separating records with an empty line is the responsibility of the caller.
    /// </remarks>
    /// <param name="writer">The writer to write the record to.</param>
    /// <param name="record">The record to write.</param>
    /// <exception cref="ArgumentNullException">Thrown when the record is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    internal static void WriteRecord(LdifWriter writer, LdifRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        switch (record)
        {
            case LdifAttrvalRecord attrvalRecord:

                WriteSpecLine(writer, KeywordDn, [], attrvalRecord.DistinguishedName, false);
                WriteAttributes(writer, attrvalRecord.Attributes);

                break;

            case LdifChangeAddRecord addRecord:

                WriteChangeHeader(writer, addRecord, ChangeTypeAdd);
                WriteAttributes(writer, addRecord.Attributes);

                break;

            case LdifChangeDeleteRecord deleteRecord:

                WriteChangeHeader(writer, deleteRecord, ChangeTypeDelete);

                break;

            case LdifChangeModDnRecord modDnRecord:

                WriteChangeHeader(writer, modDnRecord, ChangeTypeModDn);
                WriteSpecLine(writer, KeywordNewRdn, [], modDnRecord.NewRdn, false);

                writer.Write(PrefixDeleteOldRdn);
                writer.Write(modDnRecord.DeleteOldRdn ? " 1" : " 0");
                writer.EndLine();

                if (modDnRecord.NewSuperior is not null)
                {
                    WriteSpecLine(writer, KeywordNewSuperior, [], modDnRecord.NewSuperior, false);
                }

                break;

            case LdifChangeModifyRecord modifyRecord:

                WriteChangeHeader(writer, modifyRecord, ChangeTypeModify);

                foreach (var change in modifyRecord.Changes)
                {
                    var prefix = change switch
                    {
                        LdifModSpecAddEntry => PrefixModSpecAdd,
                        LdifModSpecDeleteEntry => PrefixModSpecDelete,
                        LdifModSpecReplaceEntry => PrefixModSpecReplace,
                        _ => throw new UnreachableException()
                    };

                    writer.Write(prefix);
                    writer.Write(' ');
                    WriteAttributeDescription(writer, change.Name, change.Options);
                    writer.EndLine();

                    WriteAttributes(writer, change.Attributes);

                    writer.Write('-');
                    writer.EndLine();
                }

                break;

            default:

                throw new UnreachableException();
        }
    }

    /// <summary>
    /// Ensures a record matches the kind of record that started the output, which the first record defines.
    /// </summary>
    /// <param name="expected">The kind defined by the preceding records, or <see cref="LdifRecordKind.None"/> when no record has been written.</param>
    /// <param name="record">The record about to be written.</param>
    /// <returns>The kind the output is restricted to.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the record is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the record is of a different kind than the preceding records.</exception>
    private static LdifRecordKind EnsureRecordKind(LdifRecordKind expected, LdifRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        var kind = record switch
        {
            LdifAttrvalRecord => LdifRecordKind.Attrval,
            LdifChangeRecord => LdifRecordKind.Change,
            _ => throw new UnreachableException()
        };

        if (expected == LdifRecordKind.None)
        {
            return kind;
        }

        if (kind != expected)
        {
            throw new InvalidOperationException(
                $"The record of type \"{record.GetType().FullName}\" is a {kind.ToString().ToLowerInvariant()} record but the output started with {expected.ToString().ToLowerInvariant()} records, and these cannot be mixed.");
        }

        return expected;
    }

    /// <summary>
    /// Determines whether a value that is written as is, such as a URL, is unsafe to write
    /// because it would corrupt the output or produce output that cannot be read back.
    /// </summary>
    /// <remarks>
    /// Unlike a plain value, a URL cannot be Base64-encoded as that would change its meaning from a reference into a literal.
    /// An empty value is also unsafe because the URL form requires a non-empty URL.
    /// The check is intentionally narrow so that any value accepted by the reader, including non-ASCII URLs, can be written.
    /// </remarks>
    /// <param name="value">The value to validate.</param>
    /// <returns><see langword="true"/> if the value is unsafe; otherwise, <see langword="false"/>.</returns>
    private static bool IsUnsafeForm(string value) =>
        value.Length == 0 ||
        value.AsSpan().ContainsAny(LineBreakOrNull) ||
        value.StartsWith(' ', StringComparison.Ordinal) ||
        value.EndsWith(' ', StringComparison.Ordinal);

    /// <summary>
    /// Writes an attribute description made of an attribute name and its options.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    private static void WriteAttributeDescription(LdifWriter writer, string name, IReadOnlyList<string> options)
    {
        writer.Write(name);

        foreach (var option in options)
        {
            writer.Write(';');
            writer.Write(option);
        }
    }

    /// <summary>
    /// Writes an attrval-spec line for each of the specified attributes.
    /// </summary>
    /// <param name="writer">The writer to write the lines to.</param>
    /// <param name="attributes">The attributes to write.</param>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    private static void WriteAttributes(LdifWriter writer, IReadOnlyList<LdifAttrvalSpec> attributes)
    {
        foreach (var attribute in attributes)
        {
            if (attribute.TryGetBytes(out var bytes))
            {
                WriteSpecLine(writer, attribute.Name, attribute.Options, bytes);
            }
            else if (attribute.TryGetString(out var text))
            {
                WriteSpecLine(writer, attribute.Name, attribute.Options, text, attribute.IsUrl);
            }
            else
            {
                throw new UnreachableException();
            }
        }
    }

    /// <summary>
    /// Writes the dn-spec, control lines and changetype line of a change record.
    /// </summary>
    /// <param name="writer">The writer to write the lines to.</param>
    /// <param name="record">The change record to write the header for.</param>
    /// <param name="changeType">The change type value.</param>
    private static void WriteChangeHeader(LdifWriter writer, LdifChangeRecord record, string changeType)
    {
        WriteSpecLine(writer, KeywordDn, [], record.DistinguishedName, false);

        foreach (var control in record.Controls)
        {
            writer.Write(PrefixControl);
            writer.Write(' ');
            writer.Write(control.Oid);

            if (control.IsCritical is { } isCritical)
            {
                writer.Write(isCritical ? " true" : " false");
            }

            if (control.TryGetBytes(out var bytes))
            {
                WriteValueSpec(writer, bytes);
            }
            else if (control.TryGetString(out var text))
            {
                WriteValueSpec(writer, text, control.IsUrl);
            }

            writer.EndLine();
        }

        writer.Write(PrefixChangeType);
        writer.Write(' ');
        writer.Write(changeType);
        writer.EndLine();
    }

    /// <summary>
    /// Writes the LDIF version header, ending with a single line terminator.
    /// </summary>
    /// <param name="writer">The writer to write the header to.</param>
    private static void WriteHeader(LdifWriter writer)
    {
        writer.Write(PrefixVersionSpec);
        writer.Write(" 1");
        writer.EndLine();
    }

    /// <summary>
    /// Writes a complete line made of a name, optional options and a text value.
    /// </summary>
    /// <param name="writer">The writer to write the line to.</param>
    /// <param name="name">The attribute name, or the name of the field such as <c>dn</c>.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="value">The value.</param>
    /// <param name="isUrl">A value indicating whether the value is in URL form.</param>
    /// <exception cref="ArgumentException">Thrown when the value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    private static void WriteSpecLine(LdifWriter writer, string name, IReadOnlyList<string> options, string value, bool isUrl)
    {
        WriteAttributeDescription(writer, name, options);
        WriteValueSpec(writer, value, isUrl);
        writer.EndLine();
    }

    /// <summary>
    /// Writes a complete line made of a name, optional options and a binary value.
    /// </summary>
    /// <param name="writer">The writer to write the line to.</param>
    /// <param name="name">The attribute name.</param>
    /// <param name="options">The attribute options.</param>
    /// <param name="value">The binary value.</param>
    /// <exception cref="InvalidOperationException">Thrown when the Base64 encoding of the value did not fit in the buffer sized for it.</exception>
    private static void WriteSpecLine(LdifWriter writer, string name, IReadOnlyList<string> options, IReadOnlyList<byte> value)
    {
        WriteAttributeDescription(writer, name, options);
        WriteValueSpec(writer, value);
        writer.EndLine();
    }

    /// <summary>
    /// Writes the value-spec, including the leading colon, of a line for a binary value.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="value">The binary value.</param>
    /// <exception cref="InvalidOperationException">Thrown when the Base64 encoding of the value did not fit in the buffer sized for it.</exception>
    private static void WriteValueSpec(LdifWriter writer, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
        {
            writer.Write("::");

            return;
        }

        var length = Base64.GetEncodedLength(value.Length);

        char[]? rented = null;
        var buffer = length <= StackBufferLength
            ? stackalloc char[length]
            : rented = ArrayPool<char>.Shared.Rent(length);

        try
        {
            if (!Convert.TryToBase64Chars(value, buffer, out var written))
            {
                throw new InvalidOperationException("The Base64 encoding of the value did not fit in the buffer.");
            }

            writer.Write(":: ");
            writer.Write(buffer[..written]);
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }
    }

    /// <summary>
    /// Writes the value-spec, including the leading colon, of a line for a binary value held by an <see cref="IReadOnlyList{T}"/>.
    /// </summary>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="value">The binary value.</param>
    private static void WriteValueSpec(LdifWriter writer, IReadOnlyList<byte> value)
    {
        // Only controls and attributes reach this overload, and their binary collections are immutable arrays.
        if (value is ImmutableArray<byte> array)
        {
            WriteValueSpec(writer, array.AsSpan());

            return;
        }

        // The value is some other implementation, so copy it to get a contiguous span (revisit this).
        var rented = ArrayPool<byte>.Shared.Rent(value.Count);

        try
        {
            if (value is ICollection<byte> collection)
            {
                collection.CopyTo(rented, 0);
            }
            else
            {
                for (var i = 0; i < value.Count; i++)
                {
                    rented[i] = value[i];
                }
            }

            WriteValueSpec(writer, rented.AsSpan(0, value.Count));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }

    /// <summary>
    /// Writes the value-spec, including the leading colon, of a line for a text value.
    /// </summary>
    /// <remarks>
    /// A value that is not in URL form and is not a SAFE-STRING is written Base64-encoded, and an empty value that is not in URL form is written as a bare colon.
    /// </remarks>
    /// <param name="writer">The writer to write to.</param>
    /// <param name="value">The value.</param>
    /// <param name="isUrl">A value indicating whether the value is in URL form.</param>
    /// <exception cref="ArgumentException">Thrown when the value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    private static void WriteValueSpec(LdifWriter writer, string value, bool isUrl)
    {
        if (isUrl)
        {
            if (IsUnsafeForm(value))
            {
                throw new ArgumentException("A URL value cannot be empty, contain CR, LF or NUL characters, or start or end with a space.", nameof(value));
            }

            writer.Write(":< ");
            writer.Write(value);
        }
        else if (value.Length == 0)
        {
            writer.Write(':');
        }
        else if (value.AsSpan().IsSafeString())
        {
            writer.Write(": ");
            writer.Write(value);
        }
        else
        {
            byte[] bytes;

            try
            {
                bytes = StrictUtf8.GetBytes(value);
            }
            catch (EncoderFallbackException e)
            {
                throw new ArgumentException("A value that is not a valid Unicode string cannot be encoded as UTF-8.", nameof(value), e);
            }

            writer.Write(":: ");
            writer.Write(Convert.ToBase64String(bytes));
        }
    }
}