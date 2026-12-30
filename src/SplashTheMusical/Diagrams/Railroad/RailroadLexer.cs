// Upstream grammar: packages/parser/src/language/railroad/railroad.langium
// Upstream grammar: packages/parser/src/language/railroad-ebnf/railroad-ebnf.langium
// Upstream grammar: packages/parser/src/language/railroad-abnf/railroad-abnf.langium
// Upstream grammar: packages/parser/src/language/railroad-peg/railroad-peg.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Railroad;

internal enum RailroadTokenKind : byte
{
	Header,
	Equals,
	DefinedAs,
	Semicolon,
	Comma,
	OpenParen,
	CloseParen,
	OpenBracket,
	CloseBracket,
	OpenBrace,
	CloseBrace,
	Bar,
	Question,
	Star,
	Plus,
	Minus,
	Slash,
	Arrow,
	Ampersand,
	Bang,
	Dot,
	Sequence,
	Choice,
	Optional,
	OneOrMore,
	ZeroOrMore,
	Terminal,
	Nonterminal,
	Special,
	Title,
	AccTitle,
	AccDescr,
	Id,
	String,
	SpecialSequence,
	NumVal,
	Repeat,
	ExactRepeat,
	End,
}

internal readonly struct RailroadToken(RailroadTokenKind kind, int start, int length)
{
	public RailroadTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexers langium builds for <c>railroad.langium</c>, <c>railroad-ebnf.langium</c>, <c>railroad-abnf.langium</c>
/// and <c>railroad-peg.langium</c> at mermaid 12.3.0. The hidden <c>/[\t \r\n]+/</c> comes first, then the keywords,
/// longest first, then the terminals in the grammar's order:
/// <code>
/// railroad-beta: "railroad-beta" "nonterminal" "zeroOrMore" "oneOrMore" "sequence" "optional" "terminal" "special"
///     "choice" "=" ";" "(" "," ")"
/// railroad-ebnf-beta: "railroad-ebnf-beta" "::=" "=" ";" "|" "," "(" ")" "[" "]" "{" "}" "?" "*" "+" "-"
/// railroad-abnf-beta: "railroad-abnf-beta" "=" ";" "/" "(" ")" "[" "]"
/// railroad-peg-beta: "railroad-peg-beta" "&lt;-" ";" "/" "&amp;" "!" "?" "*" "+" "(" ")" "."
/// TITLE ACC_TITLE ACC_DESCR ID STRING, EBNF_SPECIAL_SEQUENCE in EBNF, ABNF_NUMVAL ABNF_REPEAT ABNF_EXACT_REPEAT in
///     ABNF, and the hidden YAML DIRECTIVE SINGLE_LINE_COMMENT, BLOCK_COMMENT in the railroad notation and EBNF,
///     EBNF_ISO_COMMENT in EBNF, ABNF_COMMENT in ABNF and PEG_LINE_COMMENT in PEG
/// terminal ID: /[A-Z_a-z][\w-]*/;  terminal ABNF_RULENAME: /[A-Za-z][A-Za-z0-9-]*/;
/// terminal STRING: /"([^"\\]|\\.)*"|'([^'\\]|\\.)*'/;  terminal ABNF_STRING: /"[^"]*"/;
/// terminal EBNF_SPECIAL_SEQUENCE: /\?(?=[^?;]*[^?\s;][^?;]*\?)[^?;]*\?/;
/// terminal ABNF_NUMVAL: /%[xXdDbB][0-9A-Fa-f]+(?:-[0-9A-Fa-f]+|\.[0-9A-Fa-f]+)*/;
/// terminal ABNF_REPEAT: /[0-9]*\*[0-9]*/;  terminal ABNF_EXACT_REPEAT: /[0-9]+/;
/// hidden terminal BLOCK_COMMENT: /\/\*[\s\S]*?\*\//;
/// hidden terminal EBNF_ISO_COMMENT: /\(\*[\s\S]*?\*\)/;
/// hidden terminal ABNF_COMMENT: /;[^\n\r]*/;  hidden terminal PEG_LINE_COMMENT: /#[^\n\r]*/;
/// </code>
/// Chevrotain takes the first token that matches, not the longest, so <c>TITLE</c>, whose text after <c>title</c> may
/// be empty, matches the start of a name such as <c>titles</c>. A keyword that a terminal can start gets that terminal
/// as its longer alternative, which wins when it matches more: <c>ID</c> for the word keywords and the headers,
/// <c>EBNF_ISO_COMMENT</c> for <c>(</c>, <c>EBNF_SPECIAL_SEQUENCE</c> for <c>?</c>, <c>YAML</c> for <c>-</c>, and
/// <c>ABNF_COMMENT</c> for ABNF's <c>;</c>, so a <c>;</c> with more text on its line is a comment. The token builders
/// let the header match only before space, <c>%%</c> or the end. A character no token matches is a lexer error that
/// skips to the next place a token matches.
/// </summary>
internal ref struct RailroadLexer
{
	private readonly ReadOnlySpan<char> _source;
	private readonly RailroadNotation _notation;

	private RailroadLexer(ReadOnlySpan<char> source, RailroadNotation notation)
	{
		_source = source;
		_notation = notation;
	}

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> that are not hidden, ending with <see cref="RailroadTokenKind.End"/>,
	/// and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, RailroadNotation notation, ref PooledList<RailroadToken> tokens)
	{
		var lexer = new RailroadLexer(source, notation);
		string? error = null;
		var at = 0;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new RailroadToken(visible, at, length));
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

		tokens.Add(new RailroadToken(RailroadTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The header of <paramref name="notation"/>.</summary>
	public static string Header(RailroadNotation notation) => notation switch
	{
		RailroadNotation.Railroad => "railroad-beta",
		RailroadNotation.Ebnf => "railroad-ebnf-beta",
		RailroadNotation.Abnf => "railroad-abnf-beta",
		RailroadNotation.Peg => "railroad-peg-beta",
		_ => throw new ArgumentOutOfRangeException(nameof(notation), notation, "The notation is not one STM reads."),
	};

	/// <summary>
	/// The length of the name terminal of <paramref name="notation"/> at the start of <paramref name="text"/>, or 0:
	/// <c>[A-Z_a-z][\w-]*</c>, and in ABNF <c>[A-Za-z][A-Za-z0-9-]*</c>, which has no <c>_</c>.
	/// </summary>
	public static int IdLength(ReadOnlySpan<char> text, RailroadNotation notation = RailroadNotation.Railroad)
	{
		var underscore = notation != RailroadNotation.Abnf;
		if (text.IsEmpty || !(char.IsAsciiLetter(text[0]) || (underscore && text[0] == '_')))
		{
			return 0;
		}

		var length = 1;
		while (length < text.Length && (char.IsAsciiLetterOrDigit(text[length]) || text[length] == '-' || (underscore && text[length] == '_')))
		{
			length++;
		}

		return length;
	}

	/// <summary><c>ABNF_STRING</c>, <c>"[^"]*"</c>, at the start of <paramref name="text"/>: its length, or 0.</summary>
	public static int AbnfString(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] != '"')
		{
			return 0;
		}

		var close = text[1..].IndexOf('"');
		return close < 0 ? 0 : close + 2;
	}

	/// <summary>
	/// <c>ABNF_NUMVAL</c>, <c>%[xXdDbB][0-9A-Fa-f]+(?:-[0-9A-Fa-f]+|\.[0-9A-Fa-f]+)*</c>, at the start of
	/// <paramref name="text"/>: its length, or 0.
	/// </summary>
	public static int NumVal(ReadOnlySpan<char> text)
	{
		if (text.Length < 3 || text[0] != '%' || text[1] is not ('x' or 'X' or 'd' or 'D' or 'b' or 'B') || !char.IsAsciiHexDigit(text[2]))
		{
			return 0;
		}

		var length = 3;
		while (true)
		{
			while (length < text.Length && char.IsAsciiHexDigit(text[length]))
			{
				length++;
			}

			if (length + 1 < text.Length && text[length] is '-' or '.' && char.IsAsciiHexDigit(text[length + 1]))
			{
				length += 2;
				continue;
			}

			return length;
		}
	}

	/// <summary><c>ABNF_REPEAT</c>, <c>[0-9]*\*[0-9]*</c>, at the start of <paramref name="text"/>: its length, or 0.</summary>
	public static int Repeat(ReadOnlySpan<char> text)
	{
		var star = Digits(text);
		if (star == text.Length || text[star] != '*')
		{
			return 0;
		}

		return star + 1 + Digits(text[(star + 1)..]);
	}

	/// <summary>The length of the run of ASCII digits at the start of <paramref name="text"/>.</summary>
	public static int Digits(ReadOnlySpan<char> text)
	{
		var length = 0;
		while (length < text.Length && char.IsAsciiDigit(text[length]))
		{
			length++;
		}

		return length;
	}

	/// <summary>The word keyword of the railroad notation that <paramref name="word"/> is, or <c>null</c>.</summary>
	public static RailroadTokenKind? Keyword(ReadOnlySpan<char> word) => word switch
	{
		"sequence" => RailroadTokenKind.Sequence,
		"choice" => RailroadTokenKind.Choice,
		"optional" => RailroadTokenKind.Optional,
		"oneOrMore" => RailroadTokenKind.OneOrMore,
		"zeroOrMore" => RailroadTokenKind.ZeroOrMore,
		"terminal" => RailroadTokenKind.Terminal,
		"nonterminal" => RailroadTokenKind.Nonterminal,
		"special" => RailroadTokenKind.Special,
		_ => null,
	};

	/// <summary>
	/// <c>EBNF_SPECIAL_SEQUENCE</c> at the start of <paramref name="text"/>: a <c>?</c>, text without <c>?</c> or
	/// <c>;</c> that is not all white space, and a <c>?</c>. Returns its length, or 0.
	/// </summary>
	public static int SpecialSequence(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] != '?')
		{
			return 0;
		}

		var visible = false;
		for (var at = 1; at < text.Length; at++)
		{
			switch (text[at])
			{
				case ';':
					return 0;
				case '?':
					return visible ? at + 1 : 0;
				case var c when !PreambleParser.IsSpace(c):
					visible = true;
					break;
			}
		}

		return 0;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out RailroadTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		length = 0;
		while (length < text.Length && text[length] is '\t' or ' ' or '\r' or '\n')
		{
			length++;
		}

		if (length > 0)
		{
			return true;
		}

		var header = Header(_notation);
		if (text.StartsWith(header, StringComparison.Ordinal)
			&& (text.Length == header.Length || PreambleParser.IsSpace(text[header.Length]) || text[header.Length..].StartsWith("%%")))
		{
			kind = RailroadTokenKind.Header;
			length = header.Length;
			return true;
		}

		var keyword = _notation switch
		{
			RailroadNotation.Railroad => RailroadKeyword(text, out kind, out length),
			RailroadNotation.Ebnf => EbnfKeyword(text, out kind, out length),
			RailroadNotation.Abnf => AbnfKeyword(text, out kind, out length),
			_ => PegKeyword(text, out kind, out length),
		};
		if (keyword)
		{
			return true;
		}

		if ((length = CommonTerminals.Title(text)) > 0)
		{
			kind = RailroadTokenKind.Title;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(text)) > 0)
		{
			kind = RailroadTokenKind.AccTitle;
			return true;
		}

		if ((length = CommonTerminals.AccDescr(text)) > 0)
		{
			kind = RailroadTokenKind.AccDescr;
			return true;
		}

		if ((length = IdLength(text, _notation)) > 0)
		{
			kind = RailroadTokenKind.Id;
			return true;
		}

		if ((length = _notation == RailroadNotation.Abnf ? AbnfString(text) : CommonTerminals.String(text)) > 0)
		{
			kind = RailroadTokenKind.String;
			return true;
		}

		if (_notation == RailroadNotation.Abnf && AbnfTerminal(text, out kind, out length))
		{
			return true;
		}

		if ((length = CommonTerminals.Hidden(text)) > 0)
		{
			return true;
		}

		return _notation switch
		{
			RailroadNotation.Abnf => false,
			RailroadNotation.Peg => text[0] == '#' && (length = LineLength(text)) > 0,
			_ => (length = Comment(text, "/*", "*/")) > 0,
		};
	}

	/// <summary><c>ABNF_NUMVAL</c>, <c>ABNF_REPEAT</c> and <c>ABNF_EXACT_REPEAT</c>, in that order.</summary>
	private static bool AbnfTerminal(ReadOnlySpan<char> text, out RailroadTokenKind? kind, out int length)
	{
		if ((length = NumVal(text)) > 0)
		{
			kind = RailroadTokenKind.NumVal;
			return true;
		}

		if ((length = Repeat(text)) > 0)
		{
			kind = RailroadTokenKind.Repeat;
			return true;
		}

		length = Digits(text);
		kind = length > 0 ? RailroadTokenKind.ExactRepeat : null;
		return length > 0;
	}

	/// <summary>The length of the line at the start of <paramref name="text"/>, without its line break.</summary>
	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOfAny('\r', '\n');
		return end < 0 ? text.Length : end;
	}

	private static bool AbnfKeyword(ReadOnlySpan<char> text, out RailroadTokenKind? kind, out int length)
	{
		if (text[0] == ';')
		{
			// ABNF_COMMENT is the longer alternative of ";", so a ";" with text after it on its line is hidden.
			length = LineLength(text);
			kind = length == 1 ? RailroadTokenKind.Semicolon : null;
			return true;
		}

		length = 1;
		kind = text[0] switch
		{
			'=' => RailroadTokenKind.Equals,
			'/' => RailroadTokenKind.Slash,
			'(' => RailroadTokenKind.OpenParen,
			')' => RailroadTokenKind.CloseParen,
			'[' => RailroadTokenKind.OpenBracket,
			']' => RailroadTokenKind.CloseBracket,
			_ => null,
		};
		return kind is not null;
	}

	private static bool PegKeyword(ReadOnlySpan<char> text, out RailroadTokenKind? kind, out int length)
	{
		if (text.StartsWith("<-"))
		{
			kind = RailroadTokenKind.Arrow;
			length = 2;
			return true;
		}

		length = 1;
		kind = text[0] switch
		{
			';' => RailroadTokenKind.Semicolon,
			'/' => RailroadTokenKind.Slash,
			'&' => RailroadTokenKind.Ampersand,
			'!' => RailroadTokenKind.Bang,
			'?' => RailroadTokenKind.Question,
			'*' => RailroadTokenKind.Star,
			'+' => RailroadTokenKind.Plus,
			'(' => RailroadTokenKind.OpenParen,
			')' => RailroadTokenKind.CloseParen,
			'.' => RailroadTokenKind.Dot,
			_ => null,
		};
		return kind is not null;
	}

	private static bool RailroadKeyword(ReadOnlySpan<char> text, out RailroadTokenKind? kind, out int length)
	{
		kind = text[0] switch
		{
			'=' => RailroadTokenKind.Equals,
			';' => RailroadTokenKind.Semicolon,
			'(' => RailroadTokenKind.OpenParen,
			',' => RailroadTokenKind.Comma,
			')' => RailroadTokenKind.CloseParen,
			_ => null,
		};
		length = 1;
		if (kind is not null)
		{
			return true;
		}

		// A word keyword is a whole ID or the start of a longer one, which is its longer alternative.
		length = IdLength(text);
		kind = length > 0 ? Keyword(text[..length]) : null;
		return kind is not null;
	}

	private static bool EbnfKeyword(ReadOnlySpan<char> text, out RailroadTokenKind? kind, out int length)
	{
		length = 1;
		switch (text[0])
		{
			case ':' when text.StartsWith("::="):
				kind = RailroadTokenKind.DefinedAs;
				length = 3;
				return true;
			case '(' when (length = Comment(text, "(*", "*)")) > 0:
				kind = null;
				return true;
			case '?' when (length = SpecialSequence(text)) > 0:
				kind = RailroadTokenKind.SpecialSequence;
				return true;
			case '-' when text.StartsWith("---") && (length = CommonTerminals.Yaml(text)) > 0:
				kind = null;
				return true;
		}

		length = 1;
		kind = text[0] switch
		{
			'=' => RailroadTokenKind.Equals,
			';' => RailroadTokenKind.Semicolon,
			'|' => RailroadTokenKind.Bar,
			',' => RailroadTokenKind.Comma,
			'(' => RailroadTokenKind.OpenParen,
			')' => RailroadTokenKind.CloseParen,
			'[' => RailroadTokenKind.OpenBracket,
			']' => RailroadTokenKind.CloseBracket,
			'{' => RailroadTokenKind.OpenBrace,
			'}' => RailroadTokenKind.CloseBrace,
			'?' => RailroadTokenKind.Question,
			'*' => RailroadTokenKind.Star,
			'+' => RailroadTokenKind.Plus,
			'-' => RailroadTokenKind.Minus,
			_ => null,
		};
		return kind is not null;
	}

	/// <summary>A comment from <paramref name="open"/> to the first <paramref name="close"/> after it: its length, or 0.</summary>
	private static int Comment(ReadOnlySpan<char> text, string open, string close)
	{
		if (!text.StartsWith(open, StringComparison.Ordinal))
		{
			return 0;
		}

		var end = text[open.Length..].IndexOf(close, StringComparison.Ordinal);
		return end < 0 ? 0 : open.Length + end + close.Length;
	}
}
