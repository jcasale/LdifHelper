namespace Common.Utilities;

using LdifHelper;

/// <summary>
/// Represents helper utilities for converting between LDIF content and records in tests.
/// </summary>
public static class LdifSerializerHelpers
{
    /// <summary>
    /// Deserializes the specified content.
    /// </summary>
    /// <param name="content">The LDIF content to deserialize.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains the records read from the content.
    /// </returns>
    public static async Task<IReadOnlyList<LdifRecord>> DeserializeAsync(string content, CancellationToken cancellationToken)
    {
        using var reader = new StringReader(content);

        return await LdifSerializer.DeserializeAsyncEnumerable(reader, cancellationToken).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Serializes a record without the version header.
    /// </summary>
    /// <param name="record">The record to serialize.</param>
    /// <param name="newLineKind">The kind of line terminator to write.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A <see cref="Task{TResult}"/> representing the asynchronous operation.
    /// The result contains a string representing the serialized content.
    /// </returns>
    public static async Task<string> SerializeRecordAsync(LdifRecord record, NewLineKind newLineKind, CancellationToken cancellationToken)
    {
        await using var writer = new StringWriter();

        await LdifSerializer.SerializeAsync(writer, record, new() { IncludeHeader = false, NewLineKind = newLineKind }, cancellationToken);

        return writer.ToString();
    }
}