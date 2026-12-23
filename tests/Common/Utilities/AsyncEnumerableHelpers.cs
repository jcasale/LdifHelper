namespace Common.Utilities;

using LdifHelper;

/// <summary>
/// Represents helper utilities for creating asynchronous sequences in tests.
/// </summary>
public static class AsyncEnumerableHelpers
{
    /// <summary>
    /// Creates an asynchronous sequence of the specified records.
    /// </summary>
    /// <remarks>
    /// The sequence yields to the scheduler before each record, so the enumeration does not complete synchronously.
    /// </remarks>
    /// <param name="records">The records to return.</param>
    /// <returns>An asynchronous sequence of the records.</returns>
    public static async IAsyncEnumerable<LdifRecord> ToAsyncEnumerable(params LdifRecord[] records)
    {
        foreach (var record in records)
        {
            await Task.Yield();

            yield return record;
        }
    }
}