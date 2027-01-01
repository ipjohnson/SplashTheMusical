using System.Buffers;
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.GraphQL;

internal enum GraphQLTokenKind : byte
{
	End,
	Name,

	/// <summary>An integer or a float.</summary>
	Number,
	String,

	/// <summary>A string in three quotes.</summary>
	BlockString,

	/// <summary>One character of <c>! $ &amp; ( ) : = @ [ ] { | }</c>, or <c>...</c>.</summary>
	Punctuator,

	/// <summary>Text that is no token of GraphQL, over the characters at fault, with the problem in <see cref="GraphQLToken.Problem"/>.</summary>
	Invalid,
}

/// <summary>A token: its kind, its text in the source with a string's quotes, and its 1-based place.</summary>
internal readonly struct GraphQLToken(GraphQLTokenKind kind, int start, int length, int line, int column, string? problem = null)
{
	public GraphQLTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int Line { get; } = line;

	public int Column { get; } = column;

	public string? Problem { get; } = problem;

	public bool IsString => Kind is GraphQLTokenKind.String or GraphQLTokenKind.BlockString;
}

/// <summary>
/// The lexer of the GraphQL specification of September 2026, section 2.1. Space, line breaks, commas, comments and byte
/// order marks separate tokens and are not tokens. A name may be any word, so the reader knows a keyword by its place.
/// </summary>
/// <remarks>Text that is no token does not stop the lexer. An unpaired surrogate in a comment is not looked for.</remarks>
internal ref struct GraphQLLexer
{
	private static readonly SearchValues<char> Ignored = SearchValues.Create(" \t\r\n,\uFEFF");
	private static readonly SearchValues<char> NameCharacters =
		SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_");

	private SourceCursor _cursor;

	private GraphQLLexer(ReadOnlySpan<char> source) => _cursor = new SourceCursor(source);

	/// <summary>Adds the tokens of <paramref name="source"/> from <paramref name="start"/> on, ending with <see cref="GraphQLTokenKind.End"/>.</summary>
	/// <exception cref="MermaidResourceLimitException">The source is longer, or has more or longer lines, than the limits allow.</exception>
	public static void Lex(ReadOnlySpan<char> source, int start, DiagramParseContext context, ref PooledList<GraphQLToken> tokens)
	{
		var guard = ResourceGuard.Start(source, context);
		var lexer = new GraphQLLexer(source);
		lexer._cursor.Advance(start);
		var line = 0;
		while (true)
		{
			var token = lexer.Next();
			tokens.Add(token);
			var isEnd = token.Kind == GraphQLTokenKind.End;
			if (line > 0 && (isEnd || token.Line != line))
			{
				guard.Statement(lexer._cursor);
			}

			if (isEnd)
			{
				return;
			}

			line = token.Line;
		}
	}

	private GraphQLToken Next()
	{
		SkipIgnored();
		if (_cursor.IsAtEnd)
		{
			return Take(GraphQLTokenKind.End, 0);
		}

		var rest = _cursor.Remaining;
		var c = rest[0];
		if (c == '"')
		{
			return rest.StartsWith("\"\"\"", StringComparison.Ordinal) ? ReadBlockString() : ReadString();
		}

		if (c is '-' or (>= '0' and <= '9'))
		{
			return ReadNumber();
		}

		if (NameCharacters.Contains(c))
		{
			var length = rest.IndexOfAnyExcept(NameCharacters);
			return Take(GraphQLTokenKind.Name, length < 0 ? rest.Length : length);
		}

		if (c is '!' or '$' or '&' or '(' or ')' or ':' or '=' or '@' or '[' or ']' or '{' or '|' or '}')
		{
			return Take(GraphQLTokenKind.Punctuator, 1);
		}

		if (rest.StartsWith("...", StringComparison.Ordinal))
		{
			return Take(GraphQLTokenKind.Punctuator, 3);
		}

		var size = char.IsHighSurrogate(c) && rest.Length > 1 && char.IsLowSurrogate(rest[1]) ? 2 : 1;
		var shown = char.IsControl(c) || (size == 1 && char.IsSurrogate(c))
			? "U+" + ((int)c).ToString("X4", CultureInfo.InvariantCulture)
			: $"'{rest[..size]}'";
		return Take(GraphQLTokenKind.Invalid, size, $"No token of GraphQL starts with {shown}.");
	}

	private void SkipIgnored()
	{
		while (!_cursor.IsAtEnd)
		{
			if (_cursor.Current == '#')
			{
				_ = _cursor.ReadToEndOfLine(TokenKind.Comment);
				continue;
			}

			var length = _cursor.Remaining.IndexOfAnyExcept(Ignored);
			if (length == 0)
			{
				return;
			}

			_cursor.Advance(length < 0 ? _cursor.Remaining.Length : length);
		}
	}

	/// <summary>
	/// Reads the letters, digits, dots and signs a number could go on with as one token, because GraphQL allows none of
	/// them after a number.
	/// </summary>
	private GraphQLToken ReadNumber()
	{
		var rest = _cursor.Remaining;
		var length = 1;
		while (length < rest.Length
			&& (NameCharacters.Contains(rest[length]) || rest[length] == '.' || (rest[length] is '+' or '-' && rest[length - 1] is 'e' or 'E')))
		{
			length++;
		}

		return IsNumber(rest[..length])
			? Take(GraphQLTokenKind.Number, length)
			: Take(GraphQLTokenKind.Invalid, length, $"'{rest[..length]}' is not a number of GraphQL.");
	}

	private static bool IsNumber(ReadOnlySpan<char> text)
	{
		var at = text[0] == '-' ? 1 : 0;
		var digits = Digits(text, at);
		if (digits == 0 || (digits > 1 && text[at] == '0'))
		{
			return false;
		}

		at += digits;
		if (at < text.Length && text[at] == '.')
		{
			digits = Digits(text, at + 1);
			if (digits == 0)
			{
				return false;
			}

			at += digits + 1;
		}

		if (at < text.Length && text[at] is 'e' or 'E')
		{
			at++;
			if (at < text.Length && text[at] is '+' or '-')
			{
				at++;
			}

			digits = Digits(text, at);
			if (digits == 0)
			{
				return false;
			}

			at += digits;
		}

		return at == text.Length;
	}

	private static int Digits(ReadOnlySpan<char> text, int from)
	{
		var at = from;
		while (at < text.Length && text[at] is >= '0' and <= '9')
		{
			at++;
		}

		return at - from;
	}

	/// <summary>Reads a string to its closing quote, or to the end of the line when it has none.</summary>
	private GraphQLToken ReadString()
	{
		var rest = _cursor.Remaining;
		var wrong = -1;
		var at = 1;
		while (at < rest.Length && rest[at] is not ('"' or '\r' or '\n'))
		{
			if (rest[at] != '\\')
			{
				at++;
				continue;
			}

			var escape = GraphQLStrings.EscapeLength(rest[at..], out _);
			if (escape == 0)
			{
				wrong = wrong < 0 ? at : wrong;
				escape = at + 1 < rest.Length && rest[at + 1] is not ('\r' or '\n') ? 2 : 1;
			}

			at += escape;
		}

		if (at == rest.Length || rest[at] != '"')
		{
			return Take(GraphQLTokenKind.Invalid, at, "The string has no closing quote on its line.");
		}

		if (wrong >= 0)
		{
			var problem = rest[wrong + 1] == 'u'
				? "'\\u' starts an escape sequence, which is four hex digits, or hex digits in braces, that give a Unicode character."
				: $"'{rest.Slice(wrong, 2)}' is not an escape sequence of GraphQL.";
			return TakeWrong(at + 1, wrong, 2, problem);
		}

		return TakeString(GraphQLTokenKind.String, at + 1);
	}

	/// <summary>Reads a string in three quotes to the next three, which a backslash before them makes part of the string.</summary>
	private GraphQLToken ReadBlockString()
	{
		var rest = _cursor.Remaining;
		var at = 3;
		while (true)
		{
			var close = rest[at..].IndexOf("\"\"\"", StringComparison.Ordinal);
			if (close < 0)
			{
				return TakeWrong(rest.Length, 0, 3, "The block string has no closing \"\"\".");
			}

			at += close + 3;
			if (rest[at - 4] != '\\')
			{
				return TakeString(GraphQLTokenKind.BlockString, at);
			}
		}
	}

	private GraphQLToken TakeString(GraphQLTokenKind kind, int length)
	{
		var unpaired = GraphQLStrings.UnpairedSurrogate(_cursor.Remaining[..length]);
		return unpaired < 0
			? Take(kind, length)
			: TakeWrong(length, unpaired, 1, "The string holds half of a surrogate pair, which is not a Unicode character.");
	}

	private GraphQLToken Take(GraphQLTokenKind kind, int length, string? problem = null)
	{
		var token = new GraphQLToken(kind, _cursor.Position, length, _cursor.Line, _cursor.Column, problem);
		_cursor.Advance(length);
		return token;
	}

	/// <summary>Reads <paramref name="length"/> characters, of which the <paramref name="wrongLength"/> at <paramref name="wrong"/> are at fault.</summary>
	private GraphQLToken TakeWrong(int length, int wrong, int wrongLength, string problem)
	{
		_cursor.Advance(wrong);
		var token = new GraphQLToken(GraphQLTokenKind.Invalid, _cursor.Position, wrongLength, _cursor.Line, _cursor.Column, problem);
		_cursor.Advance(length - wrong);
		return token;
	}
}
