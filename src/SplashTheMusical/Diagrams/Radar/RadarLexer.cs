// Upstream grammar: packages/parser/src/language/radar/radar.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Radar;

internal enum RadarTokenKind : byte
{
	RadarBetaColon,
	RadarBeta,
	ShowLegend,
	Graticule,
	Curve,
	Ticks,
	Axis,
	Max,
	Min,
	Colon,
	Comma,
	LeftBracket,
	RightBracket,
	LeftBrace,
	RightBrace,
	GraticuleValue,
	Boolean,
	AccDescr,
	AccTitle,
	Title,
	Number,
	String,
	Id,
	NewLine,
	End,
}

internal readonly struct RadarToken(RadarTokenKind kind, int start, int length)
{
	public RadarTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>radar.langium</c> at mermaid 12.3.0. Its tokens are the grammar's keywords, longest
/// first, then the terminals the parser rules reach, in the grammar's order:
/// <code>
/// "radar-beta:" "radar-beta" "showLegend" "graticule" "curve" "ticks" "axis" "max" "min" ":" "," "[" "]" "{" "}"
/// terminal GRATICULE returns string: 'circle' | 'polygon';
/// BOOLEAN ACC_DESCR ACC_TITLE TITLE NUMBER STRING ID NEWLINE, and the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT
/// </code>
/// The other terminals are those of <c>common/common.langium</c>, where <c>NUMBER</c> is <c>FLOAT | INT</c> and
/// <c>ID</c> is <c>/[\w]([-\w]*\w)?/</c>. Chevrotain takes the first token that matches, not the longest, except that a
/// keyword that is the start of an <c>ID</c> gives way to a longer <c>ID</c>, langium's <c>LONGER_ALT</c>.
/// <c>RadarTokenBuilder</c> lets <c>radar-beta</c> match only before space, <c>%%</c> or the end. A character no token
/// matches is a lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct RadarLexer
{
	private readonly ReadOnlySpan<char> _source;

	private RadarLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="RadarTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<RadarToken> tokens)
	{
		var lexer = new RadarLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new RadarToken(visible, at, length));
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

		tokens.Add(new RadarToken(RadarTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>Whether the token at <paramref name="at"/> of <paramref name="source"/> is an <c>ID</c> of <paramref name="length"/> characters.</summary>
	public static bool IsId(ReadOnlySpan<char> source, int at, int length) =>
		new RadarLexer(source).Match(at, out var kind, out var matched) && kind == RadarTokenKind.Id && matched == length;

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out RadarTokenKind? kind, out int length)
	{
		var text = _source[at..];
		if (Keyword(text, out var keyword, out length))
		{
			var id = Id(text);
			kind = id > length ? RadarTokenKind.Id : keyword;
			length = Math.Max(id, length);
			return true;
		}

		kind = null;
		if ((length = Either(text, "circle", "polygon")) > 0)
		{
			kind = RadarTokenKind.GraticuleValue;
			return true;
		}

		if ((length = Either(text, "true", "false")) > 0)
		{
			kind = RadarTokenKind.Boolean;
			return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = RadarTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = RadarTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = RadarTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = Number(text)) > 0)
		{
			kind = RadarTokenKind.Number;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = RadarTokenKind.String;
			return true;
		}

		if ((length = Id(text)) > 0)
		{
			kind = RadarTokenKind.Id;
			return true;
		}

		if (text[0] is '\n' or '\r')
		{
			kind = RadarTokenKind.NewLine;
			length = text.StartsWith("\r\n") ? 2 : 1;
			return true;
		}

		if (indent > 0)
		{
			length = indent;
			return true;
		}

		return (length = CommonTerminals.Hidden(text)) > 0;
	}

	/// <summary>The keywords, longest first. Each keyword that the grammar's <c>ID</c> can start with has it as a longer alternative.</summary>
	private static bool Keyword(ReadOnlySpan<char> text, out RadarTokenKind kind, out int length)
	{
		kind = text[0] switch
		{
			'r' when text.StartsWith("radar-beta:") => RadarTokenKind.RadarBetaColon,
			'r' when text.StartsWith("radar-beta") && AtSpaceOrComment(text["radar-beta".Length..]) => RadarTokenKind.RadarBeta,
			's' when text.StartsWith("showLegend") => RadarTokenKind.ShowLegend,
			'g' when text.StartsWith("graticule") => RadarTokenKind.Graticule,
			'c' when text.StartsWith("curve") => RadarTokenKind.Curve,
			't' when text.StartsWith("ticks") => RadarTokenKind.Ticks,
			'a' when text.StartsWith("axis") => RadarTokenKind.Axis,
			'm' when text.StartsWith("max") => RadarTokenKind.Max,
			'm' when text.StartsWith("min") => RadarTokenKind.Min,
			':' => RadarTokenKind.Colon,
			',' => RadarTokenKind.Comma,
			'[' => RadarTokenKind.LeftBracket,
			']' => RadarTokenKind.RightBracket,
			'{' => RadarTokenKind.LeftBrace,
			'}' => RadarTokenKind.RightBrace,
			_ => RadarTokenKind.End,
		};
		length = kind switch
		{
			RadarTokenKind.End => 0,
			RadarTokenKind.RadarBetaColon => "radar-beta:".Length,
			RadarTokenKind.RadarBeta => "radar-beta".Length,
			RadarTokenKind.ShowLegend => "showLegend".Length,
			RadarTokenKind.Graticule => "graticule".Length,
			RadarTokenKind.Curve or RadarTokenKind.Ticks => 5,
			RadarTokenKind.Axis => 4,
			RadarTokenKind.Max or RadarTokenKind.Min => 3,
			_ => 1,
		};
		return length > 0;
	}

	/// <summary><c>(?:(?=%%)|(?!\S))</c>.</summary>
	private static bool AtSpaceOrComment(ReadOnlySpan<char> after) =>
		after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%");

	private static int Either(ReadOnlySpan<char> text, string first, string second) =>
		text.StartsWith(first) ? first.Length : text.StartsWith(second) ? second.Length : 0;

	private static int Indent(ReadOnlySpan<char> text)
	{
		var indent = 0;
		while (indent < text.Length && text[indent] is ' ' or '\t')
		{
			indent++;
		}

		return indent;
	}

	/// <summary>
	/// <c>NUMBER</c>: <c>/[0-9]+\.[0-9]+(?!\.)/</c>, then <c>/0|[1-9][0-9]*(?!\.)/</c>, with the regular expressions'
	/// backtracking: a match followed by <c>.</c> gives up digits until it is not. A <c>0</c> matches before anything.
	/// </summary>
	internal static int Number(ReadOnlySpan<char> text)
	{
		var digits = Digits(text);
		if (digits == 0)
		{
			return 0;
		}

		if (digits < text.Length && text[digits] == '.')
		{
			var fraction = Digits(text[(digits + 1)..]);
			for (var taken = fraction; taken > 0; taken--)
			{
				var end = digits + 1 + taken;
				if (end == text.Length || text[end] != '.')
				{
					return end;
				}
			}
		}

		if (text[0] == '0')
		{
			return 1;
		}

		for (var taken = digits; taken > 0; taken--)
		{
			if (taken == text.Length || text[taken] != '.')
			{
				return taken;
			}
		}

		return 0;
	}

	/// <summary><c>ID</c>: <c>/[\w]([-\w]*\w)?/</c>, the longest run of word characters and dashes that ends in a word character.</summary>
	internal static int Id(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || !IsWord(text[0]))
		{
			return 0;
		}

		var length = 1;
		for (var at = 1; at < text.Length && (IsWord(text[at]) || text[at] == '-'); at++)
		{
			if (IsWord(text[at]))
			{
				length = at + 1;
			}
		}

		return length;
	}

	private static bool IsWord(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

	private static int Digits(ReadOnlySpan<char> text)
	{
		var count = 0;
		while (count < text.Length && char.IsAsciiDigit(text[count]))
		{
			count++;
		}

		return count;
	}
}
