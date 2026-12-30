// Upstream grammar: packages/parser/src/language/treemap/treemap.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Treemap;

internal enum TreemapTokenKind : byte
{
	AccDescr,
	AccTitle,
	Title,
	Keyword,
	ClassDef,
	StyleSeparator,
	Separator,
	Comma,
	Indentation,
	Id,
	Number,
	String,
	End,
}

internal readonly struct TreemapToken(TreemapTokenKind kind, int start, int length)
{
	public TreemapTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>treemap.langium</c> at mermaid 12.3.0. The grammar has no keywords, so its tokens
/// are the terminals the parser rules reach, in the grammar's order:
/// <code>
/// ACC_DESCR ACC_TITLE TITLE
/// terminal TREEMAP_KEYWORD: 'treemap-beta' | 'treemap';
/// terminal CLASS_DEF: /classDef\s+([a-zA-Z_][a-zA-Z0-9_]+)(?:\s+([^;\r\n]*))?(?:;)?/;
/// terminal STYLE_SEPARATOR: ':::';  terminal SEPARATOR: ':';  terminal COMMA: ',';
/// terminal INDENTATION: /[ \t]{1,}/;
/// hidden terminal WS: /[ \t]+/;  hidden terminal ML_COMMENT: /\%\%[^\n]*/;  hidden terminal NL: /\r?\n/;
/// terminal ID2: /[a-zA-Z_][a-zA-Z0-9_]*/;  terminal NUMBER2: /[0-9_\.\,]+/;  terminal STRING2: /"[^"]*"|'[^']*'/;
/// </code>
/// <c>ACC_DESCR</c>, <c>ACC_TITLE</c> and <c>TITLE</c> are those of <c>common/common.langium</c>, which take the
/// space before them. Chevrotain takes the first token that matches, not the longest, so <c>WS</c> never matches:
/// every run of spaces and tabs is an <c>INDENTATION</c>, also between the tokens of a row and at a line's end.
/// <c>TREEMAP_KEYWORD</c> and <c>TITLE</c> need no space after them. A character no token matches is a lexer error that
/// skips to the next place a token matches.
/// </summary>
internal ref struct TreemapLexer
{
	private readonly ReadOnlySpan<char> _source;

	private TreemapLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> that are not hidden, ending with <see cref="TreemapTokenKind.End"/>,
	/// and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, ref PooledList<TreemapToken> tokens)
	{
		var lexer = new TreemapLexer(source);
		string? error = null;
		var at = 0;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new TreemapToken(visible, at, length));
				}

				at += length;
				continue;
			}

			var skipped = at + 1;
			while (skipped < source.Length && !lexer.Match(skipped, out _, out _))
			{
				skipped++;
			}

			if (error is null)
			{
				var (line, column) = TextPosition.Of(source, at);
				error = string.Create(
					CultureInfo.InvariantCulture,
					$"Lexer error on line {line}, column {column}: unexpected character: ->{source[at]}<- at offset: {at}, skipped {skipped - at} characters.");
			}

			at = skipped;
		}

		tokens.Add(new TreemapToken(TreemapTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out TreemapTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = TreemapTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = TreemapTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = TreemapTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = Keyword(text)) > 0)
		{
			kind = TreemapTokenKind.Keyword;
			return true;
		}

		if ((length = ClassDef(text, out _, out _)) > 0)
		{
			kind = TreemapTokenKind.ClassDef;
			return true;
		}

		if (text.StartsWith(":::"))
		{
			kind = TreemapTokenKind.StyleSeparator;
			length = 3;
			return true;
		}

		if (text[0] is ':' or ',')
		{
			kind = text[0] == ':' ? TreemapTokenKind.Separator : TreemapTokenKind.Comma;
			length = 1;
			return true;
		}

		if (indent > 0)
		{
			kind = TreemapTokenKind.Indentation;
			length = indent;
			return true;
		}

		if (text.StartsWith("%%"))
		{
			var lineEnd = text.IndexOf('\n');
			length = lineEnd < 0 ? text.Length : lineEnd;
			return true;
		}

		if (text[0] == '\n' || text.StartsWith("\r\n"))
		{
			length = text[0] == '\n' ? 1 : 2;
			return true;
		}

		if ((length = Id(text)) > 0)
		{
			kind = TreemapTokenKind.Id;
			return true;
		}

		if ((length = Number(text)) > 0)
		{
			kind = TreemapTokenKind.Number;
			return true;
		}

		if ((length = String(text)) > 0)
		{
			kind = TreemapTokenKind.String;
			return true;
		}

		return false;
	}

	private static int Indent(ReadOnlySpan<char> text)
	{
		var indent = 0;
		while (indent < text.Length && text[indent] is ' ' or '\t')
		{
			indent++;
		}

		return indent;
	}

	/// <summary><c>treemap-beta|treemap</c>.</summary>
	internal static int Keyword(ReadOnlySpan<char> text) =>
		text.StartsWith("treemap-beta") ? "treemap-beta".Length : text.StartsWith("treemap") ? "treemap".Length : 0;

	/// <summary>
	/// <c>CLASS_DEF</c>, with the class name and the styles its value converter reads: the name is the first group, and
	/// the styles the second, empty when the group does not match. <c>\s</c> crosses line breaks, so the styles of a
	/// class with no styles on its line are the next line's text.
	/// </summary>
	internal static int ClassDef(ReadOnlySpan<char> text, out Range name, out Range styles)
	{
		const string Name = "classDef";
		name = default;
		styles = default;
		if (!text.StartsWith(Name))
		{
			return 0;
		}

		var at = Name.Length;
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		if (at == Name.Length || at == text.Length || !IsIdStart(text[at]))
		{
			return 0;
		}

		var nameStart = at;
		at++;
		while (at < text.Length && IsIdPart(text[at]))
		{
			at++;
		}

		if (at - nameStart < 2)
		{
			return 0;
		}

		name = nameStart..at;
		styles = at..at;
		var space = at;
		while (space < text.Length && PreambleParser.IsSpace(text[space]))
		{
			space++;
		}

		if (space > at)
		{
			var end = space;
			while (end < text.Length && text[end] is not (';' or '\r' or '\n'))
			{
				end++;
			}

			styles = space..end;
			at = end;
		}

		return at < text.Length && text[at] == ';' ? at + 1 : at;
	}

	/// <summary><c>ID2</c>.</summary>
	internal static int Id(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || !IsIdStart(text[0]))
		{
			return 0;
		}

		var length = 1;
		while (length < text.Length && IsIdPart(text[length]))
		{
			length++;
		}

		return length;
	}

	/// <summary><c>NUMBER2</c>.</summary>
	private static int Number(ReadOnlySpan<char> text)
	{
		var length = 0;
		while (length < text.Length && (char.IsAsciiDigit(text[length]) || text[length] is '_' or '.' or ','))
		{
			length++;
		}

		return length;
	}

	/// <summary><c>STRING2</c>, which has no escapes and may hold line breaks.</summary>
	private static int String(ReadOnlySpan<char> text)
	{
		if (text[0] is not ('"' or '\''))
		{
			return 0;
		}

		var close = text[1..].IndexOf(text[0]);
		return close < 0 ? 0 : close + 2;
	}

	private static bool IsIdStart(char c) => char.IsAsciiLetter(c) || c == '_';

	private static bool IsIdPart(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
