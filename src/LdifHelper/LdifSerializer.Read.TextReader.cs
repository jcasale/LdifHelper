namespace LdifHelper;

public static partial class LdifSerializer
{
    /// <summary>
    /// Reads all the LDIF (LDAP Data Interchange Format) content using the default options and returns the records once the content has been parsed completely.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="reader"/>, which is not disposed.
    /// The content is read from the <paramref name="reader"/> in buffered chunks, so the reader may be advanced past the last record returned.
    /// </remarks>
    /// <param name="reader">The text reader that provides the LDIF content to parse.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation.
    /// The result contains a list of all the LDIF records parsed from the content, in the order they appear.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="reader"/> is <see langword="null"/>.</exception>
    /// <exception cref="LdifLineReaderException">Thrown when an error occurs reading the LDIF content or a logical line is malformed or too long.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static ValueTask<IReadOnlyList<LdifRecord>> DeserializeAsync(TextReader reader, CancellationToken cancellationToken = default)
        => DeserializeAsync(reader, new(), cancellationToken);

    /// <summary>
    /// Reads all the LDIF (LDAP Data Interchange Format) content and returns the records once the content has been parsed completely.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="reader"/>, which is not disposed.
    /// The content is read from the <paramref name="reader"/> in buffered chunks, so the reader may be advanced past the last record returned.
    /// </remarks>
    /// <param name="reader">The text reader that provides the LDIF content to parse.</param>
    /// <param name="options">The options that control how the content is read.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation.
    /// The result contains a list of all the LDIF records parsed from the content, in the order they appear.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="reader"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="LdifLineReaderException">Thrown when an error occurs reading the LDIF content or a logical line is malformed or too long.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static ValueTask<IReadOnlyList<LdifRecord>> DeserializeAsync(TextReader reader, LdifReaderOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(options);

        return DeserializeCoreAsync(reader, options, cancellationToken);
    }

    /// <summary>
    /// Reads LDIF (LDAP Data Interchange Format) content using the default options and returns the records as they are parsed.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="reader"/>, which is not disposed.
    /// The content is read from the <paramref name="reader"/> in buffered chunks, so the reader may be advanced past the last record returned.
    /// The content is parsed lazily, so the reader exceptions and syntax exceptions are thrown during enumeration instead of when this method is called.
    /// </remarks>
    /// <param name="reader">The text reader that provides the LDIF content to parse.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>An asynchronous sequence of LDIF records parsed from the content.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="reader"/> is <see langword="null"/>.</exception>
    /// <exception cref="LdifLineReaderException">Thrown when an error occurs reading the LDIF content or a logical line is malformed or too long.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static IAsyncEnumerable<LdifRecord> DeserializeAsyncEnumerable(TextReader reader, CancellationToken cancellationToken = default)
        => DeserializeAsyncEnumerable(reader, new(), cancellationToken);

    /// <summary>
    /// Reads LDIF (LDAP Data Interchange Format) content and returns the records as they are parsed.
    /// </summary>
    /// <remarks>
    /// The caller retains ownership of the <paramref name="reader"/>, which is not disposed.
    /// The content is read from the <paramref name="reader"/> in buffered chunks, so the reader may be advanced past the last record returned.
    /// The content is parsed lazily, so the reader exceptions and syntax exceptions are thrown during enumeration instead of when this method is called.
    /// </remarks>
    /// <param name="reader">The text reader that provides the LDIF content to parse.</param>
    /// <param name="options">The options that control how the content is read.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>An asynchronous sequence of LDIF records parsed from the content.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="reader"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="LdifLineReaderException">Thrown when an error occurs reading the LDIF content or a logical line is malformed or too long.</exception>
    /// <exception cref="LdifSyntaxException">Thrown when the LDIF content contains invalid syntax.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the <paramref name="cancellationToken"/> is canceled.</exception>
    public static IAsyncEnumerable<LdifRecord> DeserializeAsyncEnumerable(TextReader reader, LdifReaderOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(options);

        return ReadRecordsAsync(reader, options, cancellationToken);
    }

    /// <summary>
    /// Aggregates every record parsed from the reader.
    /// </summary>
    /// <param name="reader">The text reader that provides the LDIF content to parse, which has already been validated.</param>
    /// <param name="options">The options that control how the content is read.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous parsing operation.</param>
    /// <returns>
    /// A <see cref="ValueTask{TResult}"/> representing the asynchronous operation.
    /// The result contains a list of all the LDIF records parsed from the content.
    /// </returns>
    private static async ValueTask<IReadOnlyList<LdifRecord>> DeserializeCoreAsync(TextReader reader, LdifReaderOptions options, CancellationToken cancellationToken)
    {
        var records = new List<LdifRecord>();

        await foreach (var record in ReadRecordsAsync(reader, options, cancellationToken).ConfigureAwait(false))
        {
            records.Add(record);
        }

        return records;
    }
}