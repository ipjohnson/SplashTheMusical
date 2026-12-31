// Upstream grammar: packages/parser/src/language/pie/pie.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Pie;

internal enum PieTokenKind : byte
{
	Pie,
	ShowData,
	Colon,
	Number,
	AccDescr,
	AccTitle,
	Title,
	String,
	NewLine,
	End,
}

internal readonly struct PieToken(PieTokenKind kind, int start, int length)
{
	public PieTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>pie.langium</c> at mermaid 12.3.0. Its tokens are the grammar's keywords, longest
/// first, then the terminals the parser rules reach, in the grammar's order:
/// <code>
/// "showData" "pie" ":"
/// terminal NUMBER_PIE returns number: FLOAT_PIE | INT_PIE;
/// terminal FLOAT_PIE: /-?[0-9]+\.[0-9]+(?!\.)/;  terminal INT_PIE: /-?(0|[1-9][0-9]*)(?!\.)/;
/// ACC_DESCR ACC_TITLE TITLE STRING NEWLINE, and the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT
/// </code>
/// The other terminals are those of <c>common/common.langium</c>. Chevrotain takes the first token that matches, not
/// the longest. <c>PieTokenBuilder</c> lets <c>pie</c> and <c>showData</c> match only before space, <c>%%</c> or the
/// end. A character no token matches is a lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct PieLexer
{
	private readonly ReadOnlySpan<char> _source;

	private PieLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="PieTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<PieToken> tokens)
	{
		var lexer = new PieLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new PieToken(visible, at, length));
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

		tokens.Add(new PieToken(PieTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out PieTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		if ((length = Keyword(text, "showData")) > 0)
		{
			kind = PieTokenKind.ShowData;
			return true;
		}

		if ((length = Keyword(text, "pie")) > 0)
		{
			kind = PieTokenKind.Pie;
			return true;
		}

		if (text[0] == ':')
		{
			kind = PieTokenKind.Colon;
			length = 1;
			return true;
		}

		if ((length = Number(text)) > 0)
		{
			kind = PieTokenKind.Number;
			return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = PieTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = PieTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = PieTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = PieTokenKind.String;
			return true;
		}

		if (text[0] is '\n' or '\r')
		{
			kind = PieTokenKind.NewLine;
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

	private static int Indent(ReadOnlySpan<char> text)
	{
		var indent = 0;
		while (indent < text.Length && text[indent] is ' ' or '\t')
		{
			indent++;
		}

		return indent;
	}

	/// <summary>A keyword followed by <c>(?:(?=%%)|(?!\S))</c>.</summary>
	private static int Keyword(ReadOnlySpan<char> text, string keyword)
	{
		if (!text.StartsWith(keyword))
		{
			return 0;
		}

		var after = text[keyword.Length..];
		return after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%") ? keyword.Length : 0;
	}

	/// <summary>
	/// <c>NUMBER_PIE</c>, <c>FLOAT_PIE</c> then <c>INT_PIE</c>, with the regular expressions' backtracking: a match
	/// followed by <c>.</c> gives up digits until it is not.
	/// </summary>
	internal static int Number(ReadOnlySpan<char> text)
	{
		var start = text.Length > 0 && text[0] == '-' ? 1 : 0;
		var digits = Digits(text[start..]);
		if (digits == 0)
		{
			return 0;
		}

		var dot = start + digits;
		if (dot < text.Length && text[dot] == '.')
		{
			var fraction = Digits(text[(dot + 1)..]);
			for (var taken = fraction; taken > 0; taken--)
			{
				var end = dot + 1 + taken;
				if (end == text.Length || text[end] != '.')
				{
					return end;
				}
			}
		}

		if (text[start] == '0')
		{
			return start + 1 == text.Length || text[start + 1] != '.' ? start + 1 : 0;
		}

		for (var taken = digits; taken > 0; taken--)
		{
			var end = start + taken;
			if (end == text.Length || text[end] != '.')
			{
				return end;
			}
		}

		return 0;
	}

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
