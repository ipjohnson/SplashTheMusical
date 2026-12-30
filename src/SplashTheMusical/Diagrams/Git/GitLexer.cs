// Upstream grammar: packages/parser/src/language/gitGraph/gitGraph.langium
// Upstream grammar: packages/parser/src/language/gitGraph/reference.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Git;

internal enum GitTokenKind : byte
{
	CherryPick,
	GitGraphColon,
	Checkout,
	GitGraph,
	Highlight,
	Reverse,
	Parent,
	Commit,
	Branch,
	Switch,
	Normal,
	Order,
	Merge,
	Type,
	Msg,
	Tag,
	Id,
	LR,
	TB,
	BT,
	Colon,
	AccDescr,
	AccTitle,
	Title,
	Int,
	String,
	NewLine,
	Reference,
	End,
}

internal readonly struct GitToken(GitTokenKind kind, int start, int length)
{
	public GitTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>gitGraph.langium</c> at mermaid 12.3.0. <c>WHITESPACE</c> comes first, then the
/// grammar's keywords, longest first, then the terminals the parser rules reach, in the order of the generated grammar,
/// which puts the imported <c>REFERENCE</c> last:
/// <code>
/// "cherry-pick" "gitGraph:" "checkout" "gitGraph" "HIGHLIGHT" "REVERSE" "parent:" "commit" "branch" "switch" "NORMAL"
/// "order:" "merge" "type:" "msg:" "tag:" "id:" "LR" "TB" "BT" ":"
/// ACC_DESCR ACC_TITLE TITLE INT STRING NEWLINE, the hidden YAML DIRECTIVE SINGLE_LINE_COMMENT, and
/// terminal REFERENCE returns string: /\w([-\./\w]*[-\w])?/;
/// </code>
/// Chevrotain takes the first token that matches, not the longest, except that a keyword a <c>REFERENCE</c> could
/// start, such as <c>commit</c>, gives way to a longer <c>REFERENCE</c>, such as <c>commits</c>.
/// <c>GitGraphTokenBuilder</c> lets <c>gitGraph</c> match only before space, <c>%%</c> or the end. A character no
/// token matches is a lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct GitLexer
{
	private const int KeywordCount = 21;

	/// <summary>The keyword tokens in the order Chevrotain tries them.</summary>
	private static (string Text, GitTokenKind Kind) Keyword(int index) => index switch
	{
		0 => ("cherry-pick", GitTokenKind.CherryPick),
		1 => ("gitGraph:", GitTokenKind.GitGraphColon),
		2 => ("checkout", GitTokenKind.Checkout),
		3 => ("gitGraph", GitTokenKind.GitGraph),
		4 => ("HIGHLIGHT", GitTokenKind.Highlight),
		5 => ("REVERSE", GitTokenKind.Reverse),
		6 => ("parent:", GitTokenKind.Parent),
		7 => ("commit", GitTokenKind.Commit),
		8 => ("branch", GitTokenKind.Branch),
		9 => ("switch", GitTokenKind.Switch),
		10 => ("NORMAL", GitTokenKind.Normal),
		11 => ("order:", GitTokenKind.Order),
		12 => ("merge", GitTokenKind.Merge),
		13 => ("type:", GitTokenKind.Type),
		14 => ("msg:", GitTokenKind.Msg),
		15 => ("tag:", GitTokenKind.Tag),
		16 => ("id:", GitTokenKind.Id),
		17 => ("LR", GitTokenKind.LR),
		18 => ("TB", GitTokenKind.TB),
		19 => ("BT", GitTokenKind.BT),
		20 => (":", GitTokenKind.Colon),
		_ => throw new ArgumentOutOfRangeException(nameof(index)),
	};

	private readonly ReadOnlySpan<char> _source;

	private GitLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> from <paramref name="start"/> that are not hidden, ending with
	/// <see cref="GitTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, int start, ref PooledList<GitToken> tokens)
	{
		var lexer = new GitLexer(source);
		string? error = null;
		var at = start;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new GitToken(visible, at, length));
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

		tokens.Add(new GitToken(GitTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>Whether <paramref name="text"/> lexes as one <c>REFERENCE</c>, which the writer then leaves unquoted.</summary>
	public static bool IsReference(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return false;
		}

		var lexer = new GitLexer(text);
		return lexer.Match(0, out var kind, out var length) && kind == GitTokenKind.Reference && length == text.Length;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out GitTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		length = 0;
		while (length < text.Length && text[length] is ' ' or '\t')
		{
			length++;
		}

		if (length > 0)
		{
			return true;
		}

		for (var index = 0; index < KeywordCount; index++)
		{
			var (keyword, keywordKind) = Keyword(index);
			if (!text.StartsWith(keyword, StringComparison.Ordinal))
			{
				continue;
			}

			if (keywordKind == GitTokenKind.GitGraph)
			{
				var after = text[keyword.Length..];
				if (!after.IsEmpty && !PreambleParser.IsSpace(after[0]) && !after.StartsWith("%%"))
				{
					continue;
				}
			}

			length = keyword.Length;
			kind = keywordKind;
			if (Reference(text) > length)
			{
				length = Reference(text);
				kind = GitTokenKind.Reference;
			}

			return true;
		}

		if ((length = CommonTerminals.AccDescr(text)) > 0)
		{
			kind = GitTokenKind.AccDescr;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(text)) > 0)
		{
			kind = GitTokenKind.AccTitle;
			return true;
		}

		if ((length = CommonTerminals.Title(text)) > 0)
		{
			kind = GitTokenKind.Title;
			return true;
		}

		if ((length = PacketLexer.Int(text)) > 0)
		{
			kind = GitTokenKind.Int;
			return true;
		}

		if ((length = CommonTerminals.String(text)) > 0)
		{
			kind = GitTokenKind.String;
			return true;
		}

		if (text[0] is '\n' or '\r')
		{
			kind = GitTokenKind.NewLine;
			length = text.StartsWith("\r\n") ? 2 : 1;
			return true;
		}

		if ((length = CommonTerminals.Hidden(text)) > 0)
		{
			return true;
		}

		if ((length = Reference(text)) > 0)
		{
			kind = GitTokenKind.Reference;
			return true;
		}

		return false;
	}

	/// <summary>
	/// <c>/\w([-\./\w]*[-\w])?/</c>: a word character, then the longest run of word characters, <c>-</c>, <c>.</c> and
	/// <c>/</c> that does not end in <c>.</c> or <c>/</c>.
	/// </summary>
	private static int Reference(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || !IsWord(text[0]))
		{
			return 0;
		}

		var length = 1;
		for (var at = 1; at < text.Length && (IsWord(text[at]) || text[at] is '-' or '.' or '/'); at++)
		{
			if (text[at] is not ('.' or '/'))
			{
				length = at + 1;
			}
		}

		return length;
	}

	private static bool IsWord(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
