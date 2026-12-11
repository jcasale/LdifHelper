namespace LdifHelper.Writing;

using System.Buffers;
using System.Diagnostics;

/// <summary>
/// Represents a writer that appends LDIF lines to an <see cref="ArrayBufferWriter{T}"/>, optionally folding lines longer than a maximum number of characters.
/// </summary>
internal sealed class LdifWriter
{
    private readonly ArrayBufferWriter<char> _buffer;
    private readonly bool _fold;
    private readonly int _maxLineLength;
    private readonly string _newLine;

    private int _column;

    /// <summary>
    /// Initializes a new instance of the <see cref="LdifWriter"/> class.
    /// </summary>
    /// <param name="buffer">The <see cref="ArrayBufferWriter{T}"/> instance to write the data to.</param>
    /// <param name="fold">A value indicating whether lines longer than <paramref name="maxLineLength"/> characters are folded.</param>
    /// <param name="maxLineLength">The maximum number of characters in a line, including the leading space of a continuation line, when folding is enabled.</param>
    /// <param name="newLineKind">The kind of line terminator written between lines.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the <paramref name="maxLineLength"/> is less than <c>3</c>, the smallest length that can hold a leading space and a surrogate pair, whether folding is enabled, or when <paramref name="newLineKind"/> is not a defined <see cref="LdifWriterNewLineKind"/> member.</exception>
    public LdifWriter(ArrayBufferWriter<char> buffer, bool fold, int maxLineLength, LdifWriterNewLineKind newLineKind)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLineLength, 3);

        _buffer = buffer;
        _fold = fold;
        _maxLineLength = maxLineLength;
        _newLine = newLineKind switch
        {
            LdifWriterNewLineKind.Windows => "\r\n",
            LdifWriterNewLineKind.Unix => "\n",
            _ => throw new ArgumentOutOfRangeException(nameof(newLineKind), newLineKind, "The value must be a defined newline kind.")
        };
    }

    /// <summary>
    /// Terminates the current line.
    /// </summary>
    public void EndLine()
    {
        _buffer.Write(_newLine);
        _column = 0;
    }

    /// <summary>
    /// Appends the specified character to the current line, folding the line as required.
    /// </summary>
    /// <param name="value">The character to append.</param>
    public void Write(char value)
    {
        if (_fold)
        {
            Debug.Assert(_column <= _maxLineLength, "The column must never exceed the maximum line length.");

            if (_column == _maxLineLength)
            {
                Fold();
            }
        }

        _buffer.GetSpan(1)[0] = value;
        _buffer.Advance(1);
        _column++;
    }

    /// <summary>
    /// Appends the specified value to the current line, folding the line as required.
    /// </summary>
    /// <param name="value">The value to append.</param>
    public void Write(ReadOnlySpan<char> value)
    {
        if (!_fold)
        {
            _buffer.Write(value);
            _column += value.Length;

            return;
        }

        Debug.Assert(_column <= _maxLineLength, "The column must never exceed the maximum line length.");

        while (!value.IsEmpty)
        {
            // Fold only when more content follows, so a line never ends with a continuation line holding no content.
            if (_column == _maxLineLength)
            {
                Fold();
            }

            var count = GetSafeSplitLength(value, _maxLineLength - _column);

            // A surrogate pair that does not fit in the remaining columns moves to the next line.
            if (count == 0)
            {
                Fold();

                continue;
            }

            _buffer.Write(value[..count]);
            _column += count;
            Debug.Assert(_column <= _maxLineLength, "The column must not be advanced beyond the maximum line length.");
            value = value[count..];
        }
    }

    /// <summary>
    /// Determines how many characters of a value can be written without separating the two halves of a surrogate pair.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="maxLength">The maximum number of characters that fit on the current line.</param>
    /// <returns>The number of characters to write, which is one less than the maximum when the split would fall inside a surrogate pair, and can therefore be zero.</returns>
    private static int GetSafeSplitLength(ReadOnlySpan<char> value, int maxLength)
    {
        var length = Math.Min(value.Length, maxLength);

        if (length > 0 &&
            length < value.Length &&
            char.IsHighSurrogate(value[length - 1]) &&
            char.IsLowSurrogate(value[length]))
        {
            length--;
        }

        return length;
    }

    /// <summary>
    /// Inserts a line break and a single space into the output buffer to continue a folded line.
    /// </summary>
    private void Fold()
    {
        _buffer.Write(_newLine);
        _buffer.Write(" ");
        _column = 1;
    }
}