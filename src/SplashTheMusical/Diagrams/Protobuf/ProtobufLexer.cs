using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Protobuf;

internal enum ProtobufTokenKind : byte
{
	/// <summary>The end of the file. It is the kind of the default value, which stands before the first token.</summary>
	End,

	/// <summary>A name or a keyword. The language reserves no word, so the reader tells them apart by their place.</summary>
	Name,
	Integer,
	Float,
	String,

	/// <summary>Any other character.</summary>
	Symbol,
}

internal readonly struct ProtobufToken(ProtobufTokenKind kind, int start, int length, int line, int column, bool unterminated = false)
{
	public ProtobufTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>Whether the token is a string with no quote at its end, which runs to the end of its line.</summary>
	public bool Unterminated { get; } = unterminated;

	public int End => Start + Length;
}

/// <summary>
/// The lexer of the protobuf language: the tokens under Lexical Elements of the language specifications at
/// <c>https://protobuf.dev/reference/protobuf/edition-2024-spec/</c>, and the comments between them, which it ties to
/// the token before or after them. It gives one token at a time in one pass.
/// </summary>
/// <remarks>
/// A wrong token, such as a string with no end, still has the kind it was meant to have, and <see cref="Problem"/> says
/// what is wrong with it. The sign of a number is a token of its own. A name may start with <c>_</c> and a number may end
/// with <c>f</c>, which protobuf reads and the specification leaves out.
/// </remarks>
internal ref struct ProtobufLexer
{
	private readonly ReadOnlySpan<char> _source;
	private SourceCursor _cursor;

	// The comments on the line of the token before the current one.
	private int _afterStart;
	private int _afterEnd;
	private int _afterEndLine;

	// The last comment before the current token that is on no line of the token before it. Line comments on lines right
	// under each other are one comment.
	private int _aboveStart;
	private int _aboveEnd;
	private int _aboveEndLine;
	private bool _aboveIsLines;

	public ProtobufLexer(ReadOnlySpan<char> source, int start)
	{
		_source = source;
		_cursor = new SourceCursor(source);
		_cursor.Advance(start);
	}

	public ProtobufToken Current { get; private set; }

	/// <summary>The token before <see cref="Current"/>, on line 0 before the first one.</summary>
	public ProtobufToken Previous { get; private set; }

	/// <summary>What is wrong with <see cref="Current"/>, or <c>null</c>.</summary>
	public string? Problem { get; private set; }

	/// <summary>The line of what is wrong, which is in <see cref="Current"/> or is a comment before the end of the file.</summary>
	public int ProblemLine { get; private set; }

	public int ProblemColumn { get; private set; }

	public int ProblemLength { get; private set; }

	public readonly SourceCursor Cursor => _cursor;

	public readonly ReadOnlySpan<char> Text => _source.Slice(Current.Start, Current.Length);

	/// <summary>
	/// The text of the comment right above <see cref="Current"/> or before it on its line, or <c>null</c>. A blank line
	/// parts a comment from what is under it.
	/// </summary>
	public readonly string? CommentAbove() =>
		_aboveEnd > 0 && _aboveEndLine >= Current.Line - 1 ? CommentText(_source[_aboveStart.._aboveEnd]) : null;

	/// <summary>
	/// The text of the comment after <see cref="Previous"/> on its line, or <c>null</c>. A comment between two
	/// declarations of one line belongs to neither.
	/// </summary>
	public readonly string? CommentAfter() =>
		_afterEnd > 0 && (Current.Line != Previous.Line || Current.Kind == ProtobufTokenKind.End || Text is "}") ? CommentText(_source[_afterStart.._afterEnd]) : null;

	public void Next()
	{
		Previous = Current;
		Problem = null;
		_afterEnd = 0;
		_afterEndLine = Previous.Line;
		_aboveEnd = 0;
		var open = SkipSpaceAndComments();
		var start = _cursor.Position;
		var line = _cursor.Line;
		var column = _cursor.Column;
		ProblemLine = line;
		ProblemColumn = column;
		if (open)
		{
			Wrong("The comment has no '*/' at its end.", 0, 2);
			_cursor.Advance(_source.Length - start);
			Current = new ProtobufToken(ProtobufTokenKind.End, _source.Length, 0, _cursor.Line, _cursor.Column);
			return;
		}

		if (_cursor.IsAtEnd)
		{
			Current = new ProtobufToken(ProtobufTokenKind.End, start, 0, line, column);
			return;
		}

		var c = _cursor.Current;
		ProtobufTokenKind kind;
		var unterminated = false;
		if (char.IsAsciiDigit(c) || (c == '.' && char.IsAsciiDigit(_cursor.Peek(1))))
		{
			kind = Number();
		}
		else if (c == '_' || char.IsAsciiLetter(c) || (c >= '\u0080' && char.IsLetterOrDigit(c)))
		{
			kind = ProtobufTokenKind.Name;
			var name = _cursor.ReadIdentifier();
			if (name.Text(_source).IndexOfAnyExceptInRange('\0', '\u007F') >= 0)
			{
				Wrong("A name holds only the letters A to Z and a to z, digits and _.", 0, name.Length);
			}
		}
		else if (c is '"' or '\'')
		{
			kind = ProtobufTokenKind.String;
			unterminated = !String(c);
		}
		else
		{
			kind = ProtobufTokenKind.Symbol;
			_cursor.Advance(char.IsHighSurrogate(c) && char.IsLowSurrogate(_cursor.Peek(1)) ? 2 : 1);
		}

		Current = new ProtobufToken(kind, start, _cursor.Position - start, line, column, unterminated);
	}

	/// <summary>Sets <see cref="Problem"/>, unless the token has one, over the characters from <paramref name="offset"/> of it on.</summary>
	private void Wrong(string problem, int offset, int length)
	{
		if (Problem is null)
		{
			Problem = problem;
			ProblemColumn += offset;
			ProblemLength = length;
		}
	}

	/// <summary>Moves to the next token, or gives <c>true</c> at a block comment with no end.</summary>
	private bool SkipSpaceAndComments()
	{
		while (true)
		{
			_cursor.SkipWhitespaceAndLineBreaks();
			if (_cursor.Current is '\v' or '\f' || (_cursor.Current == '\uFEFF' && Previous.Line == 0))
			{
				_cursor.Advance(1);
				continue;
			}

			if (_cursor.Current != '/' || _cursor.Peek(1) is not ('/' or '*'))
			{
				return false;
			}

			var start = _cursor.Position;
			var line = _cursor.Line;
			var isLines = _cursor.Peek(1) == '/';
			if (isLines)
			{
				_cursor.ReadToEndOfLine(TokenKind.Comment);
			}
			else
			{
				var length = _source[(start + 2)..].IndexOf("*/");
				if (length < 0)
				{
					return true;
				}

				_cursor.Advance(length + 4);
			}

			if (line <= _afterEndLine)
			{
				_afterStart = _afterEnd == 0 ? start : _afterStart;
				_afterEnd = _cursor.Position;
				_afterEndLine = _cursor.Line;
				continue;
			}

			if (_aboveEnd == 0 || !isLines || !_aboveIsLines || line != _aboveEndLine + 1)
			{
				_aboveStart = start;
				_aboveIsLines = isLines;
			}

			_aboveEnd = _cursor.Position;
			_aboveEndLine = _cursor.Line;
		}
	}

	private ProtobufTokenKind Number()
	{
		var start = _cursor.Position;
		var hex = _cursor.Current == '0' && _cursor.Peek(1) is 'x' or 'X';
		var length = 0;
		while (true)
		{
			var c = _cursor.Peek(length);
			var signed = c is '+' or '-' && length > 0 && !hex && _cursor.Peek(length - 1) is 'e' or 'E';
			if (!signed && c != '.' && c != '_' && !char.IsAsciiLetterOrDigit(c))
			{
				break;
			}

			length++;
		}

		var text = _source.Slice(start, length);
		_cursor.Advance(length);
		if (hex)
		{
			if (length == 2 || !AreHexDigits(text[2..]))
			{
				Wrong("A number that starts with 0x holds only the digits 0 to 9 and A to F after it.", 0, length);
			}

			return ProtobufTokenKind.Integer;
		}

		if (Digits(text, 0) == length)
		{
			if (text[0] == '0' && text.IndexOfAny('8', '9') >= 0)
			{
				Wrong("A number that starts with 0 is octal, and holds only the digits 0 to 7.", 0, length);
			}

			return ProtobufTokenKind.Integer;
		}

		if (!IsFloat(text))
		{
			Wrong($"'{text}' is not a number.", 0, length);
		}

		return ProtobufTokenKind.Float;
	}

	private static bool AreHexDigits(ReadOnlySpan<char> text)
	{
		foreach (var c in text)
		{
			if (!char.IsAsciiHexDigit(c))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The offset after the digits at <paramref name="at"/>.</summary>
	private static int Digits(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && char.IsAsciiDigit(text[at]))
		{
			at++;
		}

		return at;
	}

	private static bool IsFloat(ReadOnlySpan<char> text)
	{
		var at = Digits(text, 0);
		if (at < text.Length && text[at] == '.')
		{
			at = Digits(text, at + 1);
		}

		if (at < text.Length && text[at] is 'e' or 'E')
		{
			at++;
			if (at < text.Length && text[at] is '+' or '-')
			{
				at++;
			}

			var end = Digits(text, at);
			if (end == at)
			{
				return false;
			}

			at = end;
		}

		return at == text.Length || (at == text.Length - 1 && text[at] is 'f' or 'F');
	}

	/// <summary>Reads a string that <paramref name="quote"/> starts and ends, or gives <c>false</c> at the end of its line.</summary>
	private bool String(char quote)
	{
		var start = _cursor.Position;
		var at = start + 1;
		while (at < _source.Length && _source[at] is not ('\r' or '\n'))
		{
			var c = _source[at];
			if (c == quote)
			{
				_cursor.Advance(at + 1 - start);
				return true;
			}

			at = c == '\\' ? Escape(at) : at + 1;
		}

		// What is wrong is the string, and not an escape in it.
		Problem = $"The string has no {quote} at its end.";
		ProblemColumn = _cursor.Column;
		ProblemLength = at - start;
		_cursor.Advance(at - start);
		return false;
	}

	/// <summary>The offset after the escape at <paramref name="at"/>.</summary>
	private int Escape(int at)
	{
		var c = at + 1 < _source.Length ? _source[at + 1] : '\n';
		if (c is '\r' or '\n')
		{
			return at + 1;
		}

		var digits = c switch
		{
			'x' or 'X' => 1,
			'u' => 4,
			'U' => 8,
			_ => 0,
		};
		if (digits == 0)
		{
			if (c is not ('a' or 'b' or 'f' or 'n' or 'r' or 't' or 'v' or '\\' or '\'' or '"' or '?' or (>= '0' and <= '7')))
			{
				Wrong($"A string has no escape '\\{c}'. Write '\\\\' for a backslash.", at - _cursor.Position, 2);
			}

			return at + 2;
		}

		var end = at + 2;
		while (end < at + 2 + digits && end < _source.Length && char.IsAsciiHexDigit(_source[end]))
		{
			end++;
		}

		var hex = _source[(at + 2)..end];
		if (hex.Length < digits)
		{
			Wrong(digits == 1 ? $"The escape '\\{c}' has a hexadecimal digit after it." : $"The escape '\\{c}' has {digits} hexadecimal digits after it.", at - _cursor.Position, end - at);
		}
		else if (digits == 8 && !(hex.StartsWith("000") || hex.StartsWith("0010")))
		{
			Wrong("The escape '\\U' gives a character of Unicode, which is at most 0010FFFF.", at - _cursor.Position, end - at);
		}

		return end;
	}

	/// <summary>
	/// The text of the comments of <paramref name="source"/>, which holds only comments and space: each line without the
	/// comment's marks and the space around it, and no blank line at the start, at the end or after another. It is
	/// <c>null</c> when nothing is left.
	/// </summary>
	private static string? CommentText(ReadOnlySpan<char> source)
	{
		var text = new StringBuilder(source.Length);
		var blank = false;
		var at = 0;
		while (at < source.Length)
		{
			if (source[at] != '/')
			{
				at++;
				continue;
			}

			var isLine = source[at + 1] == '/';
			var rest = source[(at + 2)..];
			var length = isLine ? rest.IndexOfAny('\r', '\n') : rest.IndexOf("*/");
			length = length < 0 ? rest.Length : length;
			at += length + (isLine ? 2 : 4);
			var content = isLine ? rest[..length].TrimStart('/') : rest[..length].TrimStart('*').TrimEnd('*');
			var first = true;
			while (true)
			{
				var end = content.IndexOfAny('\r', '\n');
				var line = (end < 0 ? content : content[..end]).Trim();
				if (!first && !line.IsEmpty && line[0] == '*')
				{
					line = line[1..].TrimStart();
				}

				if (line.IsEmpty)
				{
					blank = text.Length > 0;
				}
				else
				{
					text.Append(text.Length == 0 ? "" : blank ? "\n\n" : "\n").Append(line);
					blank = false;
				}

				if (end < 0)
				{
					break;
				}

				content = content[(end + (content[end..].StartsWith("\r\n") ? 2 : 1))..];
				first = false;
			}
		}

		return text.Length == 0 ? null : text.ToString();
	}
}
