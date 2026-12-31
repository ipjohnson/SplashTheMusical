// Upstream grammar: packages/parser/src/language/packet/packet.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Packet;

internal enum PacketTokenKind : byte
{
	PacketBeta,
	Packet,
	Minus,
	Plus,
	Colon,
	AccDescr,
	AccTitle,
	Title,
	Int,
	String,
	NewLine,
	End,
}

internal readonly struct PacketToken(PacketTokenKind kind, int start, int length)
{
	public PacketTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>packet.langium</c> at mermaid 12.3.0. Its tokens are the grammar's keywords, longest
/// first, then the terminals the parser rules reach, in the grammar's order:
/// <code>
/// "packet-beta" "packet" "-" "+" ":"
/// ACC_DESCR ACC_TITLE TITLE
/// terminal INT returns number: /0|[1-9][0-9]*(?!\.)/;
/// STRING NEWLINE, and the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT
/// </code>
/// The other terminals are those of <c>common/common.langium</c>. Chevrotain takes the first token that matches, not
/// the longest. <c>PacketTokenBuilder</c> lets <c>packet</c> match only before space, <c>%%</c> or the end, and
/// <c>packet-beta</c> matches anywhere. A character no token matches is a lexer error that skips to the next place a
/// token matches.
/// </summary>
internal ref struct PacketLexer
{
	private readonly ReadOnlySpan<char> _source;

	private PacketLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="PacketTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<PacketToken> tokens)
	{
		var lexer = new PacketLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new PacketToken(visible, at, length));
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

		tokens.Add(new PacketToken(PacketTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out PacketTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		if (text.StartsWith("packet-beta"))
		{
			kind = PacketTokenKind.PacketBeta;
			length = "packet-beta".Length;
			return true;
		}

		if (text.StartsWith("packet"))
		{
			var after = text["packet".Length..];
			if (after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%"))
			{
				kind = PacketTokenKind.Packet;
				length = "packet".Length;
				return true;
			}
		}

		length = 1;
		switch (text[0])
		{
			case '-':
				kind = PacketTokenKind.Minus;
				return true;
			case '+':
				kind = PacketTokenKind.Plus;
				return true;
			case ':':
				kind = PacketTokenKind.Colon;
				return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = PacketTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = PacketTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = PacketTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = Int(text)) > 0)
		{
			kind = PacketTokenKind.Int;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = PacketTokenKind.String;
			return true;
		}

		if (text[0] is '\n' or '\r')
		{
			kind = PacketTokenKind.NewLine;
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

	/// <summary>
	/// <c>/0|[1-9][0-9]*(?!\.)/</c>. The lookahead belongs to the second alternative, so <c>0</c> matches before a
	/// <c>.</c>, and a run of digits gives up digits until no <c>.</c> follows.
	/// </summary>
	internal static int Int(ReadOnlySpan<char> text)
	{
		if (text[0] == '0')
		{
			return 1;
		}

		if (text[0] is < '1' or > '9')
		{
			return 0;
		}

		var digits = 1;
		while (digits < text.Length && char.IsAsciiDigit(text[digits]))
		{
			digits++;
		}

		for (var end = digits; end > 0; end--)
		{
			if (end == text.Length || text[end] != '.')
			{
				return end;
			}
		}

		return 0;
	}
}
