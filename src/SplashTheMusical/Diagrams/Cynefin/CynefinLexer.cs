// Upstream grammar: packages/parser/src/language/cynefin/cynefin.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Cynefin;

internal enum CynefinTokenKind : byte
{
	CynefinBetaColon,
	CynefinBeta,
	Arrow,
	Colon,
	Domain,
	AccDescr,
	AccTitle,
	Title,
	String,
	NewLine,
	End,
}

internal readonly struct CynefinToken(CynefinTokenKind kind, int start, int length)
{
	public CynefinTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>cynefin.langium</c> at mermaid 12.3.0. Its tokens are the grammar's keywords, longest
/// first, then the terminals the parser rules reach, in the grammar's order:
/// <code>
/// "cynefin-beta:" "cynefin-beta" "-->" ":"
/// terminal DOMAIN_NAME returns string: 'complex' | 'complicated' | 'clear' | 'chaotic' | 'confusion';
/// ACC_DESCR ACC_TITLE TITLE STRING NEWLINE, and the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT
/// </code>
/// The other terminals are those of <c>common/common.langium</c>. Chevrotain takes the first token that matches, not
/// the longest, so <c>DOMAIN_NAME</c> matches the start of a longer word. <c>CynefinTokenBuilder</c> lets
/// <c>cynefin-beta</c> match only before space, <c>%%</c> or the end, and <c>cynefin-beta:</c> matches anywhere. A
/// character no token matches is a lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct CynefinLexer
{
	private const string Keyword = "cynefin-beta";

	private readonly ReadOnlySpan<char> _source;

	private CynefinLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="CynefinTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<CynefinToken> tokens)
	{
		var lexer = new CynefinLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new CynefinToken(visible, at, length));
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

		tokens.Add(new CynefinToken(CynefinTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>
	/// The length of the keyword <c>cynefin-beta</c> or <c>cynefin-beta:</c> at the start of <paramref name="text"/>,
	/// or 0 when neither token matches there.
	/// </summary>
	public static int KeywordLength(ReadOnlySpan<char> text)
	{
		if (!text.StartsWith(Keyword, StringComparison.Ordinal))
		{
			return 0;
		}

		var after = text[Keyword.Length..];
		if (!after.IsEmpty && after[0] == ':')
		{
			return Keyword.Length + 1;
		}

		return after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%") ? Keyword.Length : 0;
	}

	/// <summary>The domain a <c>DOMAIN_NAME</c> token names.</summary>
	public static CynefinDomain Domain(ReadOnlySpan<char> token) => token switch
	{
		"complex" => CynefinDomain.Complex,
		"complicated" => CynefinDomain.Complicated,
		"clear" => CynefinDomain.Clear,
		"chaotic" => CynefinDomain.Chaotic,
		_ => CynefinDomain.Confusion,
	};

	/// <summary>The name <c>DOMAIN_NAME</c> reads as <paramref name="domain"/>.</summary>
	public static string Name(CynefinDomain domain) => domain switch
	{
		CynefinDomain.Complex => "complex",
		CynefinDomain.Complicated => "complicated",
		CynefinDomain.Clear => "clear",
		CynefinDomain.Chaotic => "chaotic",
		CynefinDomain.Confusion => "confusion",
		_ => throw new ArgumentOutOfRangeException(nameof(domain), domain, "The domain is not one of the five Cynefin domains."),
	};

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out CynefinTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		if ((length = KeywordLength(text)) > 0)
		{
			kind = length > Keyword.Length ? CynefinTokenKind.CynefinBetaColon : CynefinTokenKind.CynefinBeta;
			return true;
		}

		if (text.StartsWith("-->"))
		{
			kind = CynefinTokenKind.Arrow;
			length = 3;
			return true;
		}

		if (text[0] == ':')
		{
			kind = CynefinTokenKind.Colon;
			length = 1;
			return true;
		}

		if ((length = DomainName(text)) > 0)
		{
			kind = CynefinTokenKind.Domain;
			return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = CynefinTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = CynefinTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = CynefinTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = CynefinTokenKind.String;
			return true;
		}

		if (text[0] is '\n' or '\r')
		{
			kind = CynefinTokenKind.NewLine;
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

	/// <summary><c>complex|complicated|clear|chaotic|confusion</c>, with no word boundary after it.</summary>
	private static int DomainName(ReadOnlySpan<char> text)
	{
		if (text[0] != 'c')
		{
			return 0;
		}

		foreach (var name in (ReadOnlySpan<string>)["complex", "complicated", "clear", "chaotic", "confusion"])
		{
			if (text.StartsWith(name, StringComparison.Ordinal))
			{
				return name.Length;
			}
		}

		return 0;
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
}
