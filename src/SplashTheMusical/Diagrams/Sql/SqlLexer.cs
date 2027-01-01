using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Sql;

internal enum SqlTokenKind : byte
{
	/// <summary>The end of the file. It is the kind of the default value, which stands before the first token.</summary>
	End,

	/// <summary>A name without quotes, a keyword or a variable.</summary>
	Word,

	/// <summary>A name in <c>"</c>, <c>`</c> or brackets. MySQL reads one in <c>"</c> as a string.</summary>
	QuotedName,

	/// <summary>A string in <c>'</c> with the letter before it, such as <c>N'a'</c>, or in PostgreSQL's dollar quotes.</summary>
	String,
	Number,

	/// <summary>Any other character.</summary>
	Symbol,

	/// <summary>A <c>;</c>, which ends a statement and not the body of a routine.</summary>
	Semicolon,

	/// <summary>What ends a routine's body too: a line <c>GO</c>, the delimiter of MySQL's <c>DELIMITER</c>, or that command.</summary>
	Batch,
}

internal readonly struct SqlToken(SqlTokenKind kind, int start, int length, int line, int column, bool isFirstOnLine)
{
	public SqlTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>Whether only space and comments stand before the token on its line.</summary>
	public bool IsFirstOnLine { get; } = isFirstOnLine;

	public int End => Start + Length;
}

/// <summary>
/// The lexer of SQL in the forms of PostgreSQL, MySQL, SQLite and SQL Server. It gives one token at a time in one pass,
/// so that a <c>;</c> inside a string, a name or a comment ends nothing.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>A backslash in a string is an escape in MySQL and in PostgreSQL's <c>E'a'</c>, and a character elsewhere. A
/// <c>#</c> starts a comment in MySQL, and elsewhere only as the first character of a line with no name after it. The words
/// of the file say whether it is MySQL's, as <see cref="IsMySqlSource"/> has it.</item>
/// <item>A comment in a comment is read in PostgreSQL and SQL Server, and not in MySQL and SQLite. The lexer reads one
/// until a comment has no end that way.</item>
/// <item>MySQL runs what is in <c>/*! */</c>. It is a comment here, because in a dump it holds options and no column.</item>
/// <item>A <c>[</c> right after a name or a <c>)</c> is PostgreSQL's array, and elsewhere it starts a name.</item>
/// <item>A line of <c>psql</c>, <c>sqlite3</c> or <c>sqlcmd</c> that starts with <c>\</c>, <c>.</c> or <c>:</c> between two
/// statements is a comment.</item>
/// </list>
/// </remarks>
internal ref struct SqlLexer
{
	private readonly ReadOnlySpan<char> _source;
	private SourceCursor _cursor;
	private bool _isMySql;

	// The delimiter of MySQL's command DELIMITER, or null while it is ';'.
	private string? _delimiter;

	// The line the token before the current one ends on, or 0 before the first token.
	private int _lastLine;

	// Whether a comment holds other comments.
	private bool _nests = true;

	// Whether a line GO ends a batch. In a dump of PostgreSQL it is a column of that name in a view.
	private readonly bool _hasGoLines;

	// Whether the statement is a COPY, and whether its rows follow it.
	private bool _isCopy;
	private bool _hasRows;

	// Whether no line \. follows, which ends the rows of a COPY.
	private bool _noEndOfRows;

	// The end of a line that has no ']' after the last '[' read on it.
	private int _noBracketBefore;

	public SqlLexer(ReadOnlySpan<char> source, int start)
	{
		_source = source;
		_cursor = new SourceCursor(source);
		_cursor.Advance(start);
		_isMySql = IsMySqlSource(source[start..]);
		_hasGoLines = source.IndexOf("PostgreSQL database dump") < 0;
	}

	public SqlToken Current { get; private set; }

	/// <summary>What <see cref="Current"/> should end with and does not, such as <c>'</c>, or <c>null</c>.</summary>
	public string? MissingEnd { get; private set; }

	public readonly SourceCursor Cursor => _cursor;

	public readonly ReadOnlySpan<char> Text => _source.Slice(Current.Start, Current.Length);

	/// <summary>Whether MySQL's <c>DELIMITER</c> set something else than <c>;</c>.</summary>
	public readonly bool HasDelimiter => _delimiter is not null;

	/// <summary>Whether <see cref="Current"/> is SQL Server's line <c>GO</c>.</summary>
	public readonly bool IsGo => Current.Kind == SqlTokenKind.Batch && Text.StartsWith("GO", StringComparison.OrdinalIgnoreCase);

	/// <summary>
	/// Whether the first of the words that only one of the dialects has is MySQL's. A dump has one in its first lines. A
	/// name in backticks counts only without such a word, because SQLite reads one too.
	/// </summary>
	private static bool IsMySqlSource(ReadOnlySpan<char> source)
	{
		var rest = source;
		var isMySql = First(ref rest, "/*!") | First(ref rest, "AUTO_INCREMENT") | First(ref rest, "ENGINE=") | First(ref rest, "ENGINE =");
		if (First(ref rest, "PostgreSQL") | First(ref rest, "PRAGMA ") | First(ref rest, "AUTOINCREMENT") | First(ref rest, "[dbo]") | First(ref rest, "IDENTITY(1") | First(ref rest, "IDENTITY (1") | First(ref rest, "::"))
		{
			return false;
		}

		return isMySql || First(ref rest, "TABLE `") || First(ref rest, "EXISTS `") || First(ref rest, "INTO `");
	}

	/// <summary>
	/// Cuts <paramref name="source"/> at the first <paramref name="word"/> that is no part of a longer name, and gives
	/// whether it has one.
	/// </summary>
	private static bool First(ref ReadOnlySpan<char> source, string word)
	{
		var at = 0;
		while (true)
		{
			var found = source[at..].IndexOf(word, StringComparison.OrdinalIgnoreCase);
			if (found < 0)
			{
				return false;
			}

			at += found;
			var end = at + word.Length;
			if ((at == 0 || !IsWordPart(word[0]) || !IsWordPart(source[at - 1])) && (end == source.Length || !IsWordPart(word[^1]) || !IsWordPart(source[end])))
			{
				source = source[..at];
				return true;
			}

			at = end;
		}
	}

	public void Next()
	{
		_lastLine = Current.Line == 0 ? 0 : _cursor.Line;
		var isAfterEnd = Current.Kind is SqlTokenKind.End or SqlTokenKind.Semicolon or SqlTokenKind.Batch;
		MissingEnd = null;
		var isClosed = SkipSpaceAndComments(isAfterEnd);
		var start = _cursor.Position;
		var line = _cursor.Line;
		var column = _cursor.Column;
		var isFirst = line > _lastLine;
		SqlTokenKind kind;
		if (!isClosed)
		{
			MissingEnd = "*/";
			kind = SqlTokenKind.End;
			_cursor.Advance(_source.Length - start);
		}
		else if (_cursor.IsAtEnd)
		{
			kind = SqlTokenKind.End;
		}
		else if (AtDelimiter(start))
		{
			kind = SqlTokenKind.Batch;
			_cursor.Advance(_delimiter!.Length);
		}
		else if (isFirst && ((_hasGoLines && IsGoLine()) || (isAfterEnd || _delimiter is not null) && IsDelimiterCommand()))
		{
			kind = SqlTokenKind.Batch;
			_cursor.ReadToEndOfLine(TokenKind.Comment);
		}
		else
		{
			kind = Token(_cursor.Current);
		}

		var length = kind == SqlTokenKind.End ? 0 : _cursor.Position - start;
		Current = new SqlToken(kind, start, length, line, column, isFirst);
		if (isAfterEnd)
		{
			_isCopy = IsWord("COPY");
			_hasRows = false;
		}
		else if (_isCopy)
		{
			_hasRows |= IsWord("STDIN");
			if (_hasRows && kind == SqlTokenKind.Semicolon)
			{
				SkipCopyRows();
			}
		}
	}

	private readonly bool IsWord(string word) => Current.Kind == SqlTokenKind.Word && Text.Equals(word, StringComparison.OrdinalIgnoreCase);

	/// <summary>
	/// Moves past the rows of PostgreSQL's <c>COPY</c> from <c>stdin</c>, which <c>pg_dump</c> writes for a table's data. They
	/// follow the line of its <c>;</c> to a line <c>\.</c>. It stays where it is when there is no such line.
	/// </summary>
	private void SkipCopyRows()
	{
		var at = _cursor.Position;
		while (!_noEndOfRows)
		{
			var found = _source[at..].IndexOf("\n\\.");
			if (found < 0)
			{
				_noEndOfRows = true;
				return;
			}

			at += found + 3;
			if (at == _source.Length || _source[at] is '\r' or '\n')
			{
				_cursor.Advance(at - _cursor.Position);
				return;
			}
		}
	}

	/// <summary>The text of a name or a string without its quotes and with its escapes replaced.</summary>
	public readonly string Value()
	{
		var text = Text;
		if (MissingEnd is not null || Current.Kind is not (SqlTokenKind.QuotedName or SqlTokenKind.String))
		{
			return text.ToString();
		}

		if (text[0] == '$')
		{
			var tag = text[1..].IndexOf('$') + 2;
			return text[tag..^tag].ToString();
		}

		var isPostgreSql = text[0] is 'E' or 'e';
		var escapes = isPostgreSql || (_isMySql && text[0] is not ('`' or '['));
		text = char.IsAsciiLetter(text[0]) ? text[1..] : text;

		var quote = text[0] == '[' ? ']' : text[0];
		text = text[1..^1];
		var value = new StringBuilder(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (c == '\\' && escapes && i + 1 < text.Length)
			{
				i++;
				var digits = text[i] switch { 'u' => 4, 'U' => 8, _ => 0 };
				if (digits > 0 && isPostgreSql && Hex(text[(i + 1)..], digits) is var code and >= 0)
				{
					value.Append(char.ConvertFromUtf32(code));
					i += digits;
					continue;
				}

				c = text[i] switch { 'n' => '\n', 'r' => '\r', 't' => '\t', _ => text[i] };
			}
			else if (c == quote)
			{
				i++;
			}

			value.Append(c);
		}

		return value.ToString();
	}

	/// <summary>The character whose code is the <paramref name="count"/> hexadecimal digits at the start of <paramref name="text"/>, or -1.</summary>
	private static int Hex(ReadOnlySpan<char> text, int count)
	{
		if (text.Length < count)
		{
			return -1;
		}

		var code = 0;
		foreach (var c in text[..count])
		{
			if (!char.IsAsciiHexDigit(c) || code > 0x10FFFF)
			{
				return -1;
			}

			code = (code * 16) + (c <= '9' ? c - '0' : (c | 0x20) - 'a' + 10);
		}

		return code > 0x10FFFF || code is >= 0xD800 and <= 0xDFFF ? -1 : code;
	}

	/// <summary>Moves to the next token, or gives <c>false</c> at a comment with no end.</summary>
	private bool SkipSpaceAndComments(bool isAfterEnd)
	{
		while (true)
		{
			_cursor.SkipWhitespaceAndLineBreaks();
			var c = _cursor.Current;
			var next = _cursor.Peek(1);
			var isFirst = _cursor.Line > _lastLine;
			if (_cursor.IsAtEnd || AtDelimiter(_cursor.Position))
			{
				return true;
			}

			if (char.IsWhiteSpace(c) || c == '\uFEFF')
			{
				_cursor.Advance(1);
			}
			else if ((c == '-' && next == '-')
				|| (c == '#' && (_isMySql || (isFirst && !IsWordStart(next) && next != '#')))
				|| (c is '\\' or '.' or ':' && isAfterEnd && isFirst && !char.IsAsciiDigit(next)))
			{
				_cursor.ReadToEndOfLine(TokenKind.Comment);
			}
			else if (c == '/' && next == '*')
			{
				var end = CommentEnd(_cursor.Position);
				if (end < 0)
				{
					return false;
				}

				_cursor.Advance(end - _cursor.Position);
			}
			else
			{
				return true;
			}
		}
	}

	/// <summary>The offset after the comment at <paramref name="start"/>, or -1 when it has no end.</summary>
	private int CommentEnd(int start)
	{
		var first = _source[(start + 2)..].IndexOf("*/");
		if (first < 0)
		{
			return -1;
		}

		first += start + 4;
		if (!_nests || (_isMySql && _source[start + 2] != '!'))
		{
			return first;
		}

		var depth = 1;
		var at = start + 2;
		while (true)
		{
			var found = _source[at..].IndexOf('/');
			if (found < 0)
			{
				_nests = false;
				return first;
			}

			at += found;
			if (_source[at - 1] == '*' && at > start + 2)
			{
				depth--;
				at++;
				if (depth == 0)
				{
					return at;
				}
			}
			else if (at + 1 < _source.Length && _source[at + 1] == '*')
			{
				depth++;
				at += 2;
			}
			else
			{
				at++;
			}
		}
	}

	private readonly bool AtDelimiter(int at) => _delimiter is not null && _source[at..].StartsWith(_delimiter);

	/// <summary>Whether the cursor is at a line that holds only <c>GO</c> and a count.</summary>
	private readonly bool IsGoLine()
	{
		if (_cursor.Current is not ('G' or 'g') || _cursor.Peek(1) is not ('O' or 'o'))
		{
			return false;
		}

		var at = 2;
		while (_cursor.Peek(at) is ' ' or '\t' || (at > 2 && char.IsAsciiDigit(_cursor.Peek(at))))
		{
			at++;
		}

		return _cursor.Position + at == _source.Length || _cursor.Peek(at) is '\r' or '\n' || (_cursor.Peek(at) == '-' && _cursor.Peek(at + 1) == '-');
	}

	/// <summary>Reads the delimiter of MySQL's command <c>DELIMITER</c>, when the cursor is at one.</summary>
	private bool IsDelimiterCommand()
	{
		const string Command = "DELIMITER";
		var rest = _cursor.Remaining;
		if (!rest.StartsWith(Command, StringComparison.OrdinalIgnoreCase) || _cursor.Peek(Command.Length) is not (' ' or '\t'))
		{
			return false;
		}

		var end = rest.IndexOfAny('\r', '\n');
		var text = rest[Command.Length..(end < 0 ? rest.Length : end)].Trim();
		var space = text.IndexOfAny(' ', '\t');
		text = space < 0 ? text : text[..space];
		if (text.IsEmpty)
		{
			return false;
		}

		_delimiter = text is ";" ? null : text.ToString();
		_isMySql = true;
		return true;
	}

	private SqlTokenKind Token(char c)
	{
		var start = _cursor.Position;
		var next = _cursor.Peek(1);
		if (c == ';')
		{
			_cursor.Advance(1);
			return SqlTokenKind.Semicolon;
		}

		if (next == '\'' && c is 'N' or 'n' or 'E' or 'e' or 'B' or 'b' or 'X' or 'x')
		{
			return Quoted(SqlTokenKind.String, start + 1, _isMySql || c is 'E' or 'e');
		}

		if (c == '\'')
		{
			return Quoted(SqlTokenKind.String, start, _isMySql);
		}

		if (c is '"' or '`')
		{
			return Quoted(SqlTokenKind.QuotedName, start, _isMySql && c == '"');
		}

		if (c == '[' && BracketEnd(start) is var bracket and > 0)
		{
			_cursor.Advance(bracket - start);
			return SqlTokenKind.QuotedName;
		}

		if (c == '$' && _delimiter is null && DollarQuoted(start))
		{
			return SqlTokenKind.String;
		}

		if (char.IsAsciiDigit(c) || (c == '.' && char.IsAsciiDigit(next)))
		{
			_cursor.Advance(NumberLength());
			return SqlTokenKind.Number;
		}

		if (IsWordStart(c) || (c is '@' or '#' && (IsWordStart(next) || next == c)))
		{
			_cursor.Advance(WordLength());
			return SqlTokenKind.Word;
		}

		_cursor.Advance(1);
		return SqlTokenKind.Symbol;
	}

	private static bool IsWordStart(char c) => c == '_' || char.IsAsciiLetter(c) || (c >= '\u0080' && !char.IsWhiteSpace(c) && c != '\uFEFF');

	private static bool IsWordPart(char c) => c is '$' or '@' || char.IsAsciiDigit(c) || IsWordStart(c);

	/// <summary>The length of the word at the cursor, which the delimiter of MySQL ends, as in <c>END$$</c>.</summary>
	private readonly int WordLength()
	{
		var length = 1;
		while (IsWordPart(_cursor.Peek(length)) || (_cursor.Peek(length) == '#' && !_isMySql))
		{
			length++;
		}

		if (_delimiter is not null && !IsWordStart(_delimiter[0]))
		{
			var end = _cursor.Remaining[..Math.Min(length + _delimiter.Length, _cursor.Remaining.Length)].IndexOf(_delimiter);
			length = end > 0 && end < length ? end : length;
		}

		return length;
	}

	private readonly int NumberLength()
	{
		var length = 1;
		while (true)
		{
			var c = _cursor.Peek(length);
			var isSign = c is '+' or '-' && _cursor.Peek(length - 1) is 'e' or 'E' && _cursor.Peek(1) is not ('x' or 'X');
			if (!isSign && c is not ('.' or '_') && !char.IsAsciiLetterOrDigit(c))
			{
				return length;
			}

			length++;
		}
	}

	/// <summary>
	/// Reads what the quote at <paramref name="open"/> starts, to the same quote, where two of them stand for one. Without
	/// that quote it reads to the end of the line.
	/// </summary>
	private SqlTokenKind Quoted(SqlTokenKind kind, int open, bool escapes)
	{
		var quote = _source[open];
		var at = open + 1;
		while (true)
		{
			var found = escapes ? _source[at..].IndexOfAny(quote, '\\') : _source[at..].IndexOf(quote);
			if (found < 0)
			{
				MissingEnd = quote.ToString();
				_cursor.ReadToEndOfLine(TokenKind.String);
				return kind;
			}

			at += found + 1;
			if (at < _source.Length && (_source[at - 1] == '\\' || _source[at] == quote))
			{
				at++;
			}
			else if (_source[at - 1] == quote)
			{
				_cursor.Advance(at - _cursor.Position);
				return kind;
			}
		}
	}

	/// <summary>The offset after the name in brackets at <paramref name="start"/>, or -1 when the <c>[</c> starts none.</summary>
	private int BracketEnd(int start)
	{
		var before = _source[start - 1];
		if (start < _noBracketBefore || before is ']' or ')' or '"' or '\'' || IsWordPart(before))
		{
			return -1;
		}

		var at = start + 1;
		if (at < _source.Length && _source[at] == ']')
		{
			return -1;
		}

		while (true)
		{
			var found = _source[at..].IndexOfAny(']', '\r', '\n');
			if (found < 0 || _source[at + found] != ']')
			{
				_noBracketBefore = found < 0 ? _source.Length : at + found;
				return -1;
			}

			at += found + 1;
			if (at == _source.Length || _source[at] != ']')
			{
				return at;
			}

			at++;
		}
	}

	/// <summary>
	/// Reads PostgreSQL's string in dollar quotes, such as <c>$$a$$</c> or <c>$tag$a$tag$</c>, or gives <c>false</c> when the
	/// <c>$</c> starts none. Without its end it is the rest of the file.
	/// </summary>
	private bool DollarQuoted(int start)
	{
		var at = start + 1;
		while (at < _source.Length && _source[at] != '$' && IsWordPart(_source[at]) && !(at == start + 1 && char.IsAsciiDigit(_source[at])))
		{
			at++;
		}

		if (at >= _source.Length || _source[at] != '$' || (_isMySql && at > start + 1))
		{
			return false;
		}

		var tag = _source[start..(at + 1)];
		var end = _source[(at + 1)..].IndexOf(tag);
		if (end < 0)
		{
			MissingEnd = tag.ToString();
		}

		_cursor.Advance(end < 0 ? _source.Length - start : end + (2 * tag.Length));
		return true;
	}
}
