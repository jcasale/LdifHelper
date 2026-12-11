namespace LdifHelper.Reading;

using static LdifHelper.Reading.LdifLineParser;

/// <summary>
/// Represents tests for the <see cref="LdifLineParser.TryDecodeBase64(ReadOnlySpan{char}, out byte[], out string)"/> method.
/// </summary>
[TestClass]
public sealed class TryDecodeBase64Tests
{
    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryDecodeBase64(ReadOnlySpan{char}, out byte[], out string)"/> with
    /// an empty value returns an empty array.
    /// </summary>
    [TestMethod]
    public void TryDecodeBase64_WithEmptyValue_ReturnsEmptyArray()
    {
        // Arrange, Act.
        var actual = TryDecodeBase64(string.Empty, out var bytes, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.IsNotNull(bytes);
        Assert.IsEmpty(bytes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryDecodeBase64(ReadOnlySpan{char}, out byte[], out string)"/> with
    /// an invalid value returns false.
    /// </summary>
    /// <param name="value">The Base64 text under test.</param>
    [TestMethod]
    [DataRow("A")]
    [DataRow("AQ")]
    [DataRow("AQI")]
    [DataRow("AQIDB")]
    [DataRow("AQ=")]
    [DataRow("====")]
    [DataRow("A===")]
    [DataRow("=AQI")]
    [DataRow("AQ==AQID")]
    [DataRow("AQI=AQID")]
    [DataRow("A=AA")]
    [DataRow("AQ=D")]
    [DataRow("-_-_")]
    [DataRow("AQ!D")]
    [DataRow("AQ\tD")]
    [DataRow("AQ D")]
    [DataRow(" AQID")]
    [DataRow("AQID ")]
    [DataRow("AQID\n")]
    [DataRow("AQÉD")]
    public void TryDecodeBase64_WithInvalidValue_ReturnsFalse(string value)
    {
        // Arrange, Act.
        var actual = TryDecodeBase64(value, out var bytes, out var error);

        // Assert.
        Assert.IsFalse(actual);
        Assert.IsNull(bytes);
        Assert.AreEqual("A value in Base64-encoded form is invalid.", error, StringComparer.Ordinal);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryDecodeBase64(ReadOnlySpan{char}, out byte[], out string)"/> with
    /// a long value returns the decoded bytes.
    /// </summary>
    [TestMethod]
    public void TryDecodeBase64_WithLongValue_ReturnsDecodedBytes()
    {
        // Arrange.
        var expected = new byte[10000];

        for (var i = 0; i < expected.Length; i++)
        {
            expected[i] = (byte)(i * 13);
        }

        // Act.
        var actual = TryDecodeBase64(Convert.ToBase64String(expected), out var bytes, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreSequenceEqual(expected, bytes);
    }

    /// <summary>
    /// Verifies that calling <see cref="LdifLineParser.TryDecodeBase64(ReadOnlySpan{char}, out byte[], out string)"/> with
    /// a valid value returns the decoded bytes.
    /// </summary>
    /// <param name="value">The Base64 text under test.</param>
    /// <param name="expected">The expected decoded bytes.</param>
    [TestMethod]
    [DataRow("AQID", new byte[] { 1, 2, 3 })]
    [DataRow("AQI=", new byte[] { 1, 2 })]
    [DataRow("AQ==", new byte[] { 1 })]
    [DataRow("AAAA", new byte[] { 0, 0, 0 })]
    [DataRow("////", new byte[] { 255, 255, 255 })]
    [DataRow("+/+/", new byte[] { 251, 255, 191 })]
    [DataRow("AQIDBAUG", new byte[] { 1, 2, 3, 4, 5, 6 })]
    [DataRow("AQIDBAU=", new byte[] { 1, 2, 3, 4, 5 })]
    [DataRow("AQIDBA==", new byte[] { 1, 2, 3, 4 })]
    public void TryDecodeBase64_WithValidValue_ReturnsDecodedBytes(string value, byte[] expected)
    {
        // Arrange, Act.
        var actual = TryDecodeBase64(value, out var bytes, out var error);

        // Assert.
        Assert.IsTrue(actual);
        Assert.IsNull(error);
        Assert.AreSequenceEqual(expected, bytes);
    }
}