// Upstream grammar: packages/parser/src/language/architecture/architecture.langium
// Upstream grammar: packages/parser/src/language/architecture/arch.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Architecture;

internal enum ArchitectureTokenKind : byte
{
	ArchitectureBeta,
	Junction,
	Service,
	Column,
	Group,
	Align,
	Row,
	DoubleDash,
	In,
	Colon,
	Dash,
	Direction,
	ArrowGroup,
	ArrowInto,
	AccDescr,
	AccTitle,
	Title,
	String,
	Id,
	NewLine,
	Icon,
	ArchTitle,
	End,
}

internal readonly struct ArchitectureToken(ArchitectureTokenKind kind, int start, int length)
{
	public ArchitectureTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>architecture.langium</c> at mermaid 12.3.0. Its tokens are the grammar's keywords,
/// longest first, then the terminals the parser rules reach, in the grammar's order:
/// <code>
/// "architecture-beta" "junction" "service" "column" "group" "align" "row" "--" "in" ":" "-"
/// terminal ARROW_DIRECTION: 'L' | 'R' | 'T' | 'B';
/// terminal ARROW_GROUP: /\{group\}/;
/// terminal ARROW_INTO: /&lt;|&gt;/;
/// ACC_DESCR ACC_TITLE TITLE STRING ID NEWLINE, the hidden WHITESPACE YAML DIRECTIVE SINGLE_LINE_COMMENT, and
/// terminal ARCH_ICON: /\([\w-:]+\)/;
/// terminal ARCH_TITLE: /\[(?:"([^"\\]|\\.)*"|'([^'\\]|\\.)*'|[^\[\]\r\n]+)\]/;
/// </code>
/// The other terminals are those of <c>common/common.langium</c>, with <c>ID: /[\w]([-\w]*\w)?/</c>. Chevrotain takes
/// the first token that matches, not the longest, so <c>Backend</c> is <c>ARROW_DIRECTION</c> <c>B</c> and then
/// <c>ID</c> <c>ackend</c>. langium gives each keyword the terminals that partially match it as longer alternatives,
/// and chevrotain takes one that matches more than the keyword. A word keyword gives way to a longer <c>ID</c>, so
/// <c>inside</c> is an id, and <c>-</c> and <c>--</c> give way to the hidden <c>YAML</c>, so a <c>---</c> block
/// between statements is skipped. The token builder
/// restricts only the keyword <c>architecture</c>, which the grammar does not have. A character no token matches is a
/// lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct ArchitectureLexer
{
	private readonly ReadOnlySpan<char> _source;

	private ArchitectureLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="ArchitectureTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<ArchitectureToken> tokens)
	{
		var lexer = new ArchitectureLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new ArchitectureToken(visible, at, length));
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

		tokens.Add(new ArchitectureToken(ArchitectureTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at the start of <paramref name="text"/>, with a <c>null</c> kind for a hidden one.</summary>
	internal static bool Match(ReadOnlySpan<char> text, out ArchitectureTokenKind? kind, out int length) =>
		new ArchitectureLexer(text).Match(0, out kind, out length);

	private readonly bool Match(int at, out ArchitectureTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		length = 0;
		if (text.IsEmpty)
		{
			return false;
		}

		var id = Id(text);
		if (Keyword(text, id) is { } keyword)
		{
			if (keyword is ArchitectureTokenKind.DoubleDash or ArchitectureTokenKind.Dash && text.StartsWith("---"))
			{
				length = CommonTerminals.Hidden(text);
				if (length > 0)
				{
					return true;
				}
			}

			kind = keyword;
			length = keyword switch
			{
				ArchitectureTokenKind.DoubleDash => 2,
				ArchitectureTokenKind.Colon or ArchitectureTokenKind.Dash => 1,
				_ => id,
			};
			return true;
		}

		var first = text[0];
		if (first is 'L' or 'R' or 'T' or 'B')
		{
			kind = ArchitectureTokenKind.Direction;
			length = 1;
			return true;
		}

		if (text.StartsWith("{group}"))
		{
			kind = ArchitectureTokenKind.ArrowGroup;
			length = "{group}".Length;
			return true;
		}

		if (first is '<' or '>')
		{
			kind = ArchitectureTokenKind.ArrowInto;
			length = 1;
			return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = ArchitectureTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = ArchitectureTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = ArchitectureTokenKind.Title;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = ArchitectureTokenKind.String;
			return true;
		}

		if (id > 0)
		{
			kind = ArchitectureTokenKind.Id;
			length = id;
			return true;
		}

		if (first is '\n' or '\r')
		{
			kind = ArchitectureTokenKind.NewLine;
			length = text.StartsWith("\r\n") ? 2 : 1;
			return true;
		}

		if (indent > 0)
		{
			length = indent;
			return true;
		}

		if ((length = CommonTerminals.Hidden(text)) > 0)
		{
			return true;
		}

		if ((length = Icon(text)) > 0)
		{
			kind = ArchitectureTokenKind.Icon;
			return true;
		}

		if ((length = ArchTitle(text)) > 0)
		{
			kind = ArchitectureTokenKind.ArchTitle;
			return true;
		}

		return false;
	}

	/// <summary>
	/// The keyword at the start of <paramref name="text"/>, or <c>null</c>. A keyword of word characters gives way to an
	/// <c>ID</c> of <paramref name="id"/> characters when that is longer.
	/// </summary>
	private static ArchitectureTokenKind? Keyword(ReadOnlySpan<char> text, int id)
	{
		if (id > 0)
		{
			var word = text[..id];
			return word switch
			{
				"architecture-beta" => ArchitectureTokenKind.ArchitectureBeta,
				"junction" => ArchitectureTokenKind.Junction,
				"service" => ArchitectureTokenKind.Service,
				"column" => ArchitectureTokenKind.Column,
				"group" => ArchitectureTokenKind.Group,
				"align" => ArchitectureTokenKind.Align,
				"row" => ArchitectureTokenKind.Row,
				"in" => ArchitectureTokenKind.In,
				_ => null,
			};
		}

		return text[0] switch
		{
			'-' => text.StartsWith("--") ? ArchitectureTokenKind.DoubleDash : ArchitectureTokenKind.Dash,
			':' => ArchitectureTokenKind.Colon,
			_ => null,
		};
	}

	/// <summary><c>ID</c>: <c>[\w]([-\w]*\w)?</c>, the run of word characters and <c>-</c> without its trailing <c>-</c>.</summary>
	internal static int Id(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || !IsWord(text[0]))
		{
			return 0;
		}

		var end = 1;
		var last = 1;
		while (end < text.Length && (IsWord(text[end]) || text[end] == '-'))
		{
			end++;
			if (text[end - 1] != '-')
			{
				last = end;
			}
		}

		return last;
	}

	/// <summary><c>ARCH_ICON</c>: <c>\([\w-:]+\)</c>.</summary>
	internal static int Icon(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] != '(')
		{
			return 0;
		}

		var end = 1;
		while (end < text.Length && (IsWord(text[end]) || text[end] is '-' or ':'))
		{
			end++;
		}

		return end > 1 && end < text.Length && text[end] == ')' ? end + 1 : 0;
	}

	/// <summary>
	/// <c>ARCH_TITLE</c>: <c>\[(?:"([^"\\]|\\.)*"|'([^'\\]|\\.)*'|[^\[\]\r\n]+)\]</c>. A quoted title is followed by
	/// <c>]</c> or read as unquoted text, and an unquoted one runs to the first bracket or line end.
	/// </summary>
	internal static int ArchTitle(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] != '[')
		{
			return 0;
		}

		var quoted = CommonTerminals.String(text[1..]);
		if (quoted > 0 && 1 + quoted < text.Length && text[1 + quoted] == ']')
		{
			return quoted + 2;
		}

		var end = 1;
		while (end < text.Length && text[end] is not ('[' or ']' or '\r' or '\n'))
		{
			end++;
		}

		return end > 1 && end < text.Length && text[end] == ']' ? end + 1 : 0;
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

	/// <summary>JavaScript's <c>\w</c> without the <c>u</c> flag.</summary>
	private static bool IsWord(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
