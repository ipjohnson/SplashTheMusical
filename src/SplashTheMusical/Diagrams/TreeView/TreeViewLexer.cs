// Upstream grammar: packages/parser/src/language/treeView/treeView.langium
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.TreeView;

internal enum TreeViewTokenKind : byte
{
	Keyword,
	AccDescr,
	AccTitle,
	Title,
	ClassAnnotation,
	IconAnnotation,
	DescAnnotation,
	Indentation,
	QuotedName,
	BareName,
	End,
}

internal readonly struct TreeViewToken(TreeViewTokenKind kind, int start, int length)
{
	public TreeViewTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>treeView.langium</c> at mermaid 12.3.0. Its tokens are the keyword, then the
/// terminals in the grammar's order:
/// <code>
/// "treeView-beta"
/// ACC_DESCR ACC_TITLE TITLE, as common.langium has them
/// terminal CLASS_ANNOTATION: /[ \t]+:::[ \t]*[A-Za-z_][\w-]*/;
/// terminal ICON_ANNOTATION: /[ \t]+icon\([\w-]*(?::[\w-]+)?\)/;
/// terminal DESC_ANNOTATION: /[ \t]+##[^\n\r]*/;
/// terminal INDENTATION: /[ \t]{1,}/;
/// terminal QUOTED_NAME: /"[^"]*"|'[^']*'/;
/// hidden terminal WS: /[ \t]+/;  hidden terminal ML_COMMENT: /\%\%[^\n]*/;  hidden terminal NL: /\r?\n/;
/// terminal BARE_NAME: /(?!:::|icon\(|##)[^ \t\n\r"'](?:(?![ \t]+:::[ \t]*[A-Za-z_]|[ \t]+icon\(|[ \t]+##)[^\n\r])*/;
/// </code>
/// Chevrotain takes the first token that matches, not the longest, so <c>WS</c> never matches: every run of spaces and
/// tabs that no annotation starts is an <c>INDENTATION</c>, also at a line's end. <c>TreeViewTokenBuilder</c> lets the
/// keyword match only before space, <c>%%</c> or the end, and langium gives it <c>BARE_NAME</c> as its longer
/// alternative, which wins when it matches more, as on a keyword line with space after the keyword. A character no
/// token matches is a lexer error that skips to the next place a token matches.
/// </summary>
internal ref struct TreeViewLexer
{
	private const string Keyword = "treeView-beta";

	private readonly ReadOnlySpan<char> _source;

	private TreeViewLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> that are not hidden, ending with <see cref="TreeViewTokenKind.End"/>,
	/// and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, ref PooledList<TreeViewToken> tokens)
	{
		var lexer = new TreeViewLexer(source);
		string? error = null;
		var at = 0;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new TreeViewToken(visible, at, length));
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

		tokens.Add(new TreeViewToken(TreeViewTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private readonly bool Match(int at, out TreeViewTokenKind? kind, out int length)
	{
		var text = _source[at..];
		kind = null;
		if ((length = KeywordLength(text)) > 0)
		{
			var bare = BareName(text);
			kind = bare > length ? TreeViewTokenKind.BareName : TreeViewTokenKind.Keyword;
			length = Math.Max(bare, length);
			return true;
		}

		var indent = Indent(text);
		var statement = text[indent..];
		if ((length = CommonTerminals.AccDescr(statement)) > 0)
		{
			kind = TreeViewTokenKind.AccDescr;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.AccTitle(statement)) > 0)
		{
			kind = TreeViewTokenKind.AccTitle;
			length += indent;
			return true;
		}

		if ((length = CommonTerminals.Title(statement)) > 0)
		{
			kind = TreeViewTokenKind.Title;
			length += indent;
			return true;
		}

		if (indent > 0)
		{
			if ((length = ClassAnnotation(statement)) > 0)
			{
				kind = TreeViewTokenKind.ClassAnnotation;
			}
			else if ((length = IconAnnotation(statement)) > 0)
			{
				kind = TreeViewTokenKind.IconAnnotation;
			}
			else if (statement.StartsWith("##"))
			{
				kind = TreeViewTokenKind.DescAnnotation;
				length = LineLength(statement);
			}
			else
			{
				kind = TreeViewTokenKind.Indentation;
				length = 0;
			}

			length += indent;
			return true;
		}

		if ((length = QuotedName(text)) > 0)
		{
			kind = TreeViewTokenKind.QuotedName;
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

		if ((length = BareName(text)) > 0)
		{
			kind = TreeViewTokenKind.BareName;
			return true;
		}

		return false;
	}

	/// <summary>The keyword followed by <c>(?:(?=%%)|(?!\S))</c>.</summary>
	private static int KeywordLength(ReadOnlySpan<char> text)
	{
		if (!text.StartsWith(Keyword))
		{
			return 0;
		}

		var after = text[Keyword.Length..];
		return after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%") ? Keyword.Length : 0;
	}

	internal static int Indent(ReadOnlySpan<char> text)
	{
		var indent = 0;
		while (indent < text.Length && text[indent] is ' ' or '\t')
		{
			indent++;
		}

		return indent;
	}

	/// <summary><c>:::[ \t]*[A-Za-z_][\w-]*</c>, the part of <c>CLASS_ANNOTATION</c> after its space.</summary>
	internal static int ClassAnnotation(ReadOnlySpan<char> text)
	{
		if (!text.StartsWith(":::"))
		{
			return 0;
		}

		var at = 3 + Indent(text[3..]);
		if (at == text.Length || !(char.IsAsciiLetter(text[at]) || text[at] == '_'))
		{
			return 0;
		}

		return at + 1 + NameLength(text[(at + 1)..]);
	}

	/// <summary><c>icon\([\w-]*(?::[\w-]+)?\)</c>, the part of <c>ICON_ANNOTATION</c> after its space.</summary>
	internal static int IconAnnotation(ReadOnlySpan<char> text)
	{
		if (!text.StartsWith("icon("))
		{
			return 0;
		}

		var at = 5 + NameLength(text[5..]);
		if (at < text.Length && text[at] == ':')
		{
			var pack = NameLength(text[(at + 1)..]);
			if (pack > 0)
			{
				at += 1 + pack;
			}
		}

		return at < text.Length && text[at] == ')' ? at + 1 : 0;
	}

	/// <summary><c>QUOTED_NAME</c>, which has no escapes and may hold line breaks.</summary>
	internal static int QuotedName(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] is not ('"' or '\''))
		{
			return 0;
		}

		var close = text[1..].IndexOf(text[0]);
		return close < 0 ? 0 : close + 2;
	}

	/// <summary>
	/// <c>BARE_NAME</c>: it starts with no space, quote or line break, and with no <c>:::</c>, <c>icon(</c> or <c>##</c>,
	/// and ends at a line break or before the space of an annotation.
	/// </summary>
	internal static int BareName(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || text[0] is ' ' or '\t' or '\n' or '\r' or '"' or '\'' || StartsAnnotation(text))
		{
			return 0;
		}

		var at = 1;
		while (at < text.Length && text[at] is not ('\n' or '\r'))
		{
			if (text[at] is ' ' or '\t')
			{
				var run = at + Indent(text[at..]);
				if (StartsAnnotation(text[run..]) && (text[run] != ':' || ClassAnnotation(text[run..]) > 0))
				{
					break;
				}

				at = run;
				continue;
			}

			at++;
		}

		return at;
	}

	/// <summary><c>:::</c>, <c>icon(</c> or <c>##</c>.</summary>
	private static bool StartsAnnotation(ReadOnlySpan<char> text) =>
		text.StartsWith(":::") || text.StartsWith("icon(") || text.StartsWith("##");

	/// <summary><c>[\w-]*</c>.</summary>
	private static int NameLength(ReadOnlySpan<char> text)
	{
		var length = 0;
		while (length < text.Length && (char.IsAsciiLetterOrDigit(text[length]) || text[length] is '_' or '-'))
		{
			length++;
		}

		return length;
	}

	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOfAny('\n', '\r');
		return end < 0 ? text.Length : end;
	}
}
