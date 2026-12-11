namespace LdifHelper;

using System.Buffers;

using LdifHelper.Writing;

public static partial class LdifSerializer
{
    private const int InitialCapacity = 256;

    /// <summary>
    /// Writes a single record as LDIF (LDAP Data Interchange Format) content using the default options.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="record">The record to write.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/> or <paramref name="record"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsync(TextWriter writer, LdifRecord record, CancellationToken cancellationToken = default)
        => SerializeAsync(writer, record, new(), cancellationToken);

    /// <summary>
    /// Writes a single record as LDIF (LDAP Data Interchange Format) content.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="record">The record to write.</param>
    /// <param name="options">The options that control how the content is written.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/>, <paramref name="record"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsync(TextWriter writer, LdifRecord record, LdifWriterOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(options);

        return SerializeCoreAsync(writer, [record], options, cancellationToken);
    }

    /// <summary>
    /// Writes a sequence of records as LDIF (LDAP Data Interchange Format) content using the default options, terminating the header and each record with a single empty line.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// Each record is written to the <paramref name="writer"/> as it is produced, so the records preceding a record that cannot be written may already have been written.
    /// The first record determines the output type: all subsequent records must be of the same type, either attrval or change.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The records to write.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/> or <paramref name="records"/> is <see langword="null"/>, or a record in the sequence is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="InvalidOperationException">Thrown when attrval records and change records are mixed.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsync(TextWriter writer, IEnumerable<LdifRecord> records, CancellationToken cancellationToken = default)
        => SerializeAsync(writer, records, new(), cancellationToken);

    /// <summary>
    /// Writes a sequence of records as LDIF (LDAP Data Interchange Format) content, terminating the header and each record with a single empty line.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// Each record is written to the <paramref name="writer"/> as it is produced, so the records preceding a record that cannot be written may already have been written.
    /// The first record determines the output type: all subsequent records must be of the same type, either attrval or change.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The records to write.</param>
    /// <param name="options">The options that control how the content is written.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/>, <paramref name="records"/> or <paramref name="options"/> is <see langword="null"/>, or a record in the sequence is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="InvalidOperationException">Thrown when attrval records and change records are mixed.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsync(TextWriter writer, IEnumerable<LdifRecord> records, LdifWriterOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(options);

        return SerializeCoreAsync(writer, records, options, cancellationToken);
    }

    /// <summary>
    /// Writes an asynchronous sequence of records as LDIF (LDAP Data Interchange Format) content using the default options, terminating the header and each record with a single empty line.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// Each record is written as it is produced, so the sequence is never buffered and the records preceding a record that cannot be written may already have been written.
    /// The first record determines the output type: all subsequent records must be of the same type, either attrval or change.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The asynchronous sequence of records to write.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/> or <paramref name="records"/> is <see langword="null"/>, or a record in the sequence is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="InvalidOperationException">Thrown when attrval records and change records are mixed.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsyncEnumerable(TextWriter writer, IAsyncEnumerable<LdifRecord> records, CancellationToken cancellationToken = default)
        => SerializeAsyncEnumerable(writer, records, new(), cancellationToken);

    /// <summary>
    /// Writes an asynchronous sequence of records as LDIF (LDAP Data Interchange Format) content, terminating the header and each record with a single empty line.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="writer"/>, which is neither flushed nor disposed.
    /// Each record is written as it is produced, so the sequence is never buffered and the records preceding a record that cannot be written may already have been written.
    /// The first record determines the output type: all subsequent records must be of the same type, either attrval or change.
    /// </remarks>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The asynchronous sequence of records to write.</param>
    /// <param name="options">The options that control how the content is written.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="writer"/>, <paramref name="records"/> or <paramref name="options"/> is <see langword="null"/>, or a record in the sequence is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when a value cannot be written safely, or cannot be encoded as valid UTF-8.</exception>
    /// <exception cref="InvalidOperationException">Thrown when attrval records and change records are mixed.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static Task SerializeAsyncEnumerable(TextWriter writer, IAsyncEnumerable<LdifRecord> records, LdifWriterOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(options);

        return SerializeAsyncEnumerableCoreAsync(writer, records, options, cancellationToken);
    }

    /// <summary>
    /// Writes the buffered content to the text writer and empties the buffer.
    /// </summary>
    /// <param name="writer">The text writer to write the buffered content to.</param>
    /// <param name="buffer">The buffer holding the content to write.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    private static async Task FlushAsync(TextWriter writer, ArrayBufferWriter<char> buffer, CancellationToken cancellationToken)
    {
        await writer.WriteAsync(buffer.WrittenMemory, cancellationToken).ConfigureAwait(false);
        buffer.ResetWrittenCount();
    }

    /// <summary>
    /// Writes an asynchronous sequence of records, reusing a single buffer for every record and flushing it after each record.
    /// </summary>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The asynchronous sequence of records to write.</param>
    /// <param name="options">The options that control how the content is written.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    private static async Task SerializeAsyncEnumerableCoreAsync(TextWriter writer, IAsyncEnumerable<LdifRecord> records, LdifWriterOptions options, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var buffer = new ArrayBufferWriter<char>(InitialCapacity);
        var ldifWriter = new LdifWriter(buffer, options.FoldLines, options.MaximumLineLength, options.NewLineKind);

        if (options.IncludeHeader)
        {
            // Buffer the header without flushing. Writing the first record will flush the header,
            // while an empty record sequence will leave the output empty rather than invalid.
            WriteHeader(ldifWriter);
            ldifWriter.EndLine();
        }

        var kind = LdifRecordKind.None;

        await foreach (var record in records.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            cancellationToken.ThrowIfCancellationRequested();

            kind = EnsureRecordKind(kind, record);
            WriteRecord(ldifWriter, record);
            ldifWriter.EndLine();
            await FlushAsync(writer, buffer, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Writes a sequence of records, reusing a single buffer for every record and flushing it after each record.
    /// </summary>
    /// <param name="writer">The text writer to write the LDIF content to.</param>
    /// <param name="records">The records to write.</param>
    /// <param name="options">The options that control how the content is written.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous write operation.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous write operation.</returns>
    private static async Task SerializeCoreAsync(TextWriter writer, IEnumerable<LdifRecord> records, LdifWriterOptions options, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var buffer = new ArrayBufferWriter<char>(InitialCapacity);
        var ldifWriter = new LdifWriter(buffer, options.FoldLines, options.MaximumLineLength, options.NewLineKind);

        if (options.IncludeHeader)
        {
            // Buffer the header without flushing. Writing the first record will flush the header,
            // while an empty record sequence will leave the output empty rather than invalid.
            WriteHeader(ldifWriter);
            ldifWriter.EndLine();
        }

        var kind = LdifRecordKind.None;

        foreach (var record in records)
        {
            cancellationToken.ThrowIfCancellationRequested();

            kind = EnsureRecordKind(kind, record);
            WriteRecord(ldifWriter, record);
            ldifWriter.EndLine();
            await FlushAsync(writer, buffer, cancellationToken).ConfigureAwait(false);
        }
    }
}