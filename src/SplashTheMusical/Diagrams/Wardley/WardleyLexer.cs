// Upstream grammar: packages/parser/src/language/wardley/wardley.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Wardley;

internal enum WardleyTokenKind : byte
{
	OpenBracket,
	Comma,
	CloseBracket,
	At,
	Slash,
	OpenParen,
	CloseParen,
	Minus,
	OpenBrace,
	CloseBrace,
	Number,
	Arrow,
	LinkPort,
	LinkArrow,
	LinkLabel,
	Strategy,
	Wardley,
	Size,
	Evolution,
	Anchor,
	Component,
	Label,
	Inertia,
	Evolve,
	Pipeline,
	Note,
	Annotations,
	Annotation,
	Accelerator,
	Deaccelerator,
	Name,
	AccDescr,
	AccTitle,
	Title,
	Int,
	String,
	Id,
	NewLine,
	End,
}

internal readonly struct WardleyToken(WardleyTokenKind kind, int start, int length)
{
	public WardleyTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>wardley.langium</c> at mermaid 12.3.0, which has no token builder of its own. Its
/// tokens are the grammar's keywords, then the terminals the parser rules reach, in the grammar's order and then
/// <c>common.langium</c>'s:
/// <code>
/// "[" "," "]" "@" "/" "(" ")" "-" "{" "}"
/// terminal WARDLEY_NUMBER returns number: /[0-9]+\.[0-9]+/;
/// terminal ARROW: '->';
/// terminal LINK_PORT: '+&lt;&gt;' | '+&gt;' | '+&lt;';
/// terminal LINK_ARROW: '--&gt;' | '-.-&gt;' | '&gt;' | /\+'[^']*'&lt;&gt;/ | /\+'[^']*'&lt;/ | /\+'[^']*'&gt;/;
/// terminal LINK_LABEL: /;[^\n\r]+/;
/// terminal STRATEGY: 'build' | 'buy' | 'outsource' | 'market';
/// terminal KW_WARDLEY: 'wardley-beta'; and KW_SIZE to KW_DEACCELERATOR
/// terminal NAME_WITH_SPACES: /(?!title\s|accTitle|accDescr)[A-Za-z](?:[A-Za-z0-9_()&amp;]|-(?!&gt;))*(?:[ \t]+[A-Za-z(](?:[A-Za-z0-9_()&amp;]|-(?!&gt;))*)*/;
/// hidden terminal WS: /[ \t]+/;
/// ACC_DESCR ACC_TITLE TITLE INT STRING ID NEWLINE, and the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT
/// </code>
/// Chevrotain takes the first token that matches, not the longest, so <c>notebook</c> lexes as <c>KW_NOTE</c> and a
/// name, and <c>builder</c> as <c>STRATEGY</c> and a name. Only the keyword <c>-</c> has longer alternatives, the
/// terminals <c>ARROW</c>, <c>LINK_ARROW</c> and <c>YAML</c> that can start with it. A character no token matches is a
/// lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct WardleyLexer
{
	private readonly ReadOnlySpan<char> _source;

	private WardleyLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> that are not hidden, ending with <see cref="WardleyTokenKind.End"/>,
	/// and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, ref PooledList<WardleyToken> tokens)
	{
		var lexer = new WardleyLexer(source);
		string? error = null;
		var at = 0;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new WardleyToken(visible, at, length));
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

		tokens.Add(new WardleyToken(WardleyTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out WardleyTokenKind? kind, out int length)
	{
		var text = _source[at..];
		length = 1;
		kind = text[0] switch
		{
			'[' => WardleyTokenKind.OpenBracket,
			',' => WardleyTokenKind.Comma,
			']' => WardleyTokenKind.CloseBracket,
			'@' => WardleyTokenKind.At,
			'/' => WardleyTokenKind.Slash,
			'(' => WardleyTokenKind.OpenParen,
			')' => WardleyTokenKind.CloseParen,
			'{' => WardleyTokenKind.OpenBrace,
			'}' => WardleyTokenKind.CloseBrace,
			_ => null,
		};
		if (kind is not null)
		{
			return true;
		}

		if (text[0] == '-')
		{
			return Minus(text, out kind, out length);
		}

		if ((length = Number(text)) > 0)
		{
			kind = WardleyTokenKind.Number;
			return true;
		}

		if ((length = LinkPort(text)) > 0)
		{
			kind = WardleyTokenKind.LinkPort;
			return true;
		}

		if ((length = LinkArrow(text)) > 0)
		{
			kind = WardleyTokenKind.LinkArrow;
			return true;
		}

		if (text[0] == ';' && text.Length > 1 && text[1] is not ('\n' or '\r'))
		{
			var lineEnd = text.IndexOfAny('\n', '\r');
			length = lineEnd < 0 ? text.Length : lineEnd;
			kind = WardleyTokenKind.LinkLabel;
			return true;
		}

		if ((length = Strategy(text)) > 0)
		{
			kind = WardleyTokenKind.Strategy;
			return true;
		}

		if (Keyword(text, out var keyword) is var keywordLength and > 0)
		{
			kind = keyword;
			length = keywordLength;
			return true;
		}

		if ((length = Name(text)) > 0)
		{
			kind = WardleyTokenKind.Name;
			return true;
		}

		if (text[0] is ' ' or '\t')
		{
			length = 1;
			while (length < text.Length && text[length] is ' ' or '\t')
			{
				length++;
			}

			return true;
		}

		if ((length = CommonTerminals.AccDescr(text)) > 0)
		{
			kind = WardleyTokenKind.AccDescr;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(text)) > 0)
		{
			kind = WardleyTokenKind.AccTitle;
			return true;
		}

		if ((length = CommonTerminals.Title(text)) > 0)
		{
			kind = WardleyTokenKind.Title;
			return true;
		}

		if ((length = PacketLexer.Int(text)) > 0)
		{
			kind = WardleyTokenKind.Int;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = WardleyTokenKind.String;
			return true;
		}

		if ((length = Id(text)) > 0)
		{
			kind = WardleyTokenKind.Id;
			return true;
		}

		if (text[0] == '\n' || text.StartsWith("\r\n"))
		{
			kind = WardleyTokenKind.NewLine;
			length = text[0] == '\n' ? 1 : 2;
			return true;
		}

		return (length = CommonTerminals.Hidden(text)) > 0;
	}

	/// <summary>The keyword <c>-</c>, or the first of its longer alternatives <c>ARROW</c>, <c>LINK_ARROW</c> and <c>YAML</c> that matches more.</summary>
	private static bool Minus(ReadOnlySpan<char> text, out WardleyTokenKind? kind, out int length)
	{
		if (text.StartsWith("->"))
		{
			kind = WardleyTokenKind.Arrow;
			length = 2;
			return true;
		}

		if (text.StartsWith("-->") || text.StartsWith("-.->"))
		{
			kind = WardleyTokenKind.LinkArrow;
			length = text[1] == '-' ? 3 : 4;
			return true;
		}

		if (text.StartsWith("---") && CommonTerminals.Yaml(text) is var yaml and > 0)
		{
			kind = null;
			length = yaml;
			return true;
		}

		kind = WardleyTokenKind.Minus;
		length = 1;
		return true;
	}

	/// <summary><c>WARDLEY_NUMBER</c>: <c>[0-9]+\.[0-9]+</c>.</summary>
	internal static int Number(ReadOnlySpan<char> text)
	{
		var digits = 0;
		while (digits < text.Length && char.IsAsciiDigit(text[digits]))
		{
			digits++;
		}

		if (digits == 0 || digits + 1 >= text.Length || text[digits] != '.' || !char.IsAsciiDigit(text[digits + 1]))
		{
			return 0;
		}

		var end = digits + 2;
		while (end < text.Length && char.IsAsciiDigit(text[end]))
		{
			end++;
		}

		return end;
	}

	/// <summary><c>LINK_PORT</c>: <c>+&lt;&gt;</c>, <c>+&gt;</c> or <c>+&lt;</c>, in that order.</summary>
	private static int LinkPort(ReadOnlySpan<char> text) =>
		text.StartsWith("+<>") ? 3 : text.StartsWith("+>") || text.StartsWith("+<") ? 2 : 0;

	/// <summary>
	/// <c>LINK_ARROW</c> where it does not start with <c>-</c>: <c>&gt;</c>, or <c>+'</c>, a text without <c>'</c>, which may
	/// hold line breaks, <c>'</c> and <c>&lt;&gt;</c>, <c>&lt;</c> or <c>&gt;</c>.
	/// </summary>
	internal static int LinkArrow(ReadOnlySpan<char> text)
	{
		if (text[0] == '>')
		{
			return 1;
		}

		if (!text.StartsWith("+'"))
		{
			return 0;
		}

		var close = text[2..].IndexOf('\'');
		if (close < 0)
		{
			return 0;
		}

		var end = close + 3;
		return text[end..].StartsWith("<>") ? end + 2 : end < text.Length && text[end] is '<' or '>' ? end + 1 : 0;
	}

	/// <summary><c>STRATEGY</c>: <c>build</c>, <c>buy</c>, <c>outsource</c> or <c>market</c>, with no word boundary.</summary>
	internal static int Strategy(ReadOnlySpan<char> text)
	{
		foreach (var word in (ReadOnlySpan<string>)["build", "buy", "outsource", "market"])
		{
			if (text.StartsWith(word, StringComparison.Ordinal))
			{
				return word.Length;
			}
		}

		return 0;
	}

	/// <summary>The first of the terminals <c>KW_WARDLEY</c> to <c>KW_DEACCELERATOR</c> that matches, with no word boundary.</summary>
	internal static int Keyword(ReadOnlySpan<char> text, out WardleyTokenKind kind)
	{
		ReadOnlySpan<(string Word, WardleyTokenKind Kind)> keywords =
		[
			("wardley-beta", WardleyTokenKind.Wardley),
			("size", WardleyTokenKind.Size),
			("evolution", WardleyTokenKind.Evolution),
			("anchor", WardleyTokenKind.Anchor),
			("component", WardleyTokenKind.Component),
			("label", WardleyTokenKind.Label),
			("inertia", WardleyTokenKind.Inertia),
			("evolve", WardleyTokenKind.Evolve),
			("pipeline", WardleyTokenKind.Pipeline),
			("note", WardleyTokenKind.Note),
			("annotations", WardleyTokenKind.Annotations),
			("annotation", WardleyTokenKind.Annotation),
			("accelerator", WardleyTokenKind.Accelerator),
			("deaccelerator", WardleyTokenKind.Deaccelerator),
		];
		kind = default;
		if (text.IsEmpty || text[0] is not ('w' or 's' or 'e' or 'a' or 'c' or 'l' or 'i' or 'p' or 'n' or 'd'))
		{
			return 0;
		}

		foreach (var keyword in keywords)
		{
			var word = keyword.Word;
			var wordKind = keyword.Kind;
			if (text.StartsWith(word, StringComparison.Ordinal))
			{
				kind = wordKind;
				return word.Length;
			}
		}

		return 0;
	}

	/// <summary>
	/// <c>NAME_WITH_SPACES</c>: a letter, then letters, digits, <c>_()&amp;</c> and <c>-</c> not before <c>&gt;</c>, and
	/// more such words after spaces or tabs, each starting with a letter or <c>(</c>. It does not start at <c>title</c>
	/// before white space, <c>accTitle</c> or <c>accDescr</c>.
	/// </summary>
	internal static int Name(ReadOnlySpan<char> text)
	{
		if (!char.IsAsciiLetter(text[0])
			|| (text.StartsWith("title") && text.Length > 5 && PreambleParser.IsSpace(text[5]))
			|| text.StartsWith("accTitle")
			|| text.StartsWith("accDescr"))
		{
			return 0;
		}

		var end = Word(text, 1);
		while (true)
		{
			var next = end;
			while (next < text.Length && text[next] is ' ' or '\t')
			{
				next++;
			}

			if (next == end || next == text.Length || !(char.IsAsciiLetter(text[next]) || text[next] == '('))
			{
				return end;
			}

			end = Word(text, next + 1);
		}
	}

	/// <summary><c>(?:[A-Za-z0-9_()&amp;]|-(?!&gt;))*</c> from <paramref name="at"/>: where the run ends.</summary>
	private static int Word(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && (IsNameChar(text[at]) || (text[at] == '-' && (at + 1 == text.Length || text[at + 1] != '>'))))
		{
			at++;
		}

		return at;
	}

	internal static bool IsNameChar(char c) => char.IsAsciiLetterOrDigit(c) || c is '_' or '(' or ')' or '&';

	/// <summary><c>ID</c>: <c>[\w]([-\w]*\w)?</c>, a run of word characters and <c>-</c> that does not end with <c>-</c>.</summary>
	internal static int Id(ReadOnlySpan<char> text)
	{
		if (!IsWordChar(text[0]))
		{
			return 0;
		}

		var length = 1;
		for (var at = 1; at < text.Length && (IsWordChar(text[at]) || text[at] == '-'); at++)
		{
			if (text[at] != '-')
			{
				length = at + 1;
			}
		}

		return length;
	}

	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
