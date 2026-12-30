// Upstream grammar: packages/mermaid/src/diagrams/venn/parser/venn.jison
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>The terminals of <c>venn.jison</c> that its lexer returns, named as the grammar names them.</summary>
internal enum VennTokenKind : byte
{
	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,

	/// <summary><c>EOF</c>, at the end of the input.</summary>
	Eof,
	Newline,

	/// <summary><c>TITLE</c>: <c>title</c>, one whitespace character and the text up to <c>#</c>, <c>;</c> or the line's end.</summary>
	Title,
	Venn,
	Set,
	Union,
	Text,

	/// <summary><c>INDENT_TEXT</c>: the indent before <c>text</c> on a line after a <c>set</c> or <c>union</c> statement.</summary>
	IndentText,
	Style,

	/// <summary><c>BRACKET_LABEL</c>: <c>["..."]</c> or <c>[...]</c>.</summary>
	BracketLabel,
	Numeric,
	HexColor,
	RgbaColor,
	RgbColor,
	Identifier,

	/// <summary><c>STRING</c>: the text between double quotes, with them.</summary>
	String,
	Comma,
	Colon,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct VennToken(VennTokenKind kind, int start, int length)
{
	public VennTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);

	/// <summary>The grammar's <c>valueToken</c>, a word of a style value.</summary>
	public bool IsValueToken => Kind is VennTokenKind.Identifier or VennTokenKind.Numeric or VennTokenKind.HexColor
		or VennTokenKind.RgbColor or VennTokenKind.RgbaColor;
}

/// <summary>
/// The lexer of <c>venn.jison</c> at mermaid 12.3.0. The grammar is case-insensitive, and jison adds <c>\b</c> after
/// the keywords <c>venn-beta</c>, <c>set</c>, <c>union</c>, <c>text</c> and <c>style</c>. jison tries the rules of
/// the current start condition in the grammar's order and takes the first that matches. The start condition
/// <c>bol</c> is inclusive, so its rules come between the comment rules and the others:
/// <code>
/// \%\%(?!\{)[^\n]*                skip
/// [^\}]\%\%[^\n]*                 skip, with the character before the comment
/// &lt;bol&gt;[ \t]+(?=[\n\r])          skip a line of spaces
/// &lt;bol&gt;[ \t]+(?=text\b)          INDENT_TEXT in indent mode, else skip
/// &lt;bol&gt;[ \t]+                    skip
/// &lt;bol&gt;[^ \t\n\r]                indent mode off, begin INITIAL, unput
/// [\n\r]+                         begin bol, NEWLINE
/// \%\%[^\n]*  [ \t]+              skip
/// &lt;&lt;EOF&gt;&gt;                         EOF
/// "title"\s[^#\n;]+  "venn-beta"  "set"  "union"  "text"  "style"
/// \[\"[^\"]*\"\]  \[[^\]\"]+\]     BRACKET_LABEL
/// [+-]?(\d+(\.\d+)?|\.\d+)        NUMERIC
/// \#[0-9a-fA-F]{3,8}  rgba\(...\)  rgb\(...\)
/// [A-Za-z_][A-Za-z0-9\-_]*  \"[^\"]*\"  ","  ":"
/// </code>
/// After <c>INDENT_TEXT</c> the next <c>text</c> is skipped. The db's indent mode, which <c>set</c> and
/// <c>union</c> statements turn on, is <see cref="IndentMode"/>, so the parser takes one token at a time and turns it
/// on as such a statement ends, before the lexer reads the next line.
/// </summary>
internal ref struct VennLexer
{
	private readonly ReadOnlySpan<char> _text;
	private int _at;
	private bool _bol;
	private bool _consumeIndentText;

	public VennLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>The db's <c>indentMode</c>: on after a <c>set</c> or <c>union</c> statement, off at a line that does not start with <c>text</c>.</summary>
	public bool IndentMode { get; set; }

	public VennToken Next()
	{
		while (true)
		{
			var start = _at;
			if (start >= _text.Length)
			{
				return new VennToken(VennTokenKind.Eof, _text.Length, 0);
			}

			var rest = _text[start..];
			if (rest.StartsWith("%%") && (rest.Length == 2 || rest[2] != '{'))
			{
				_at += LineLength(rest);
				continue;
			}

			if (rest[0] != '}' && rest.Length >= 3 && rest[1] == '%' && rest[2] == '%')
			{
				_at += 1 + LineLength(rest[1..]);
				continue;
			}

			if (_bol)
			{
				var indent = SpacesAndTabs(rest);
				if (indent > 0)
				{
					var after = rest[indent..];
					_at += indent;
					if (!after.IsEmpty && after[0] is '\n' or '\r')
					{
						continue;
					}

					if (Keyword(after, "text") > 0 && IndentMode)
					{
						_consumeIndentText = true;
						_bol = false;
						return new VennToken(VennTokenKind.IndentText, start, indent);
					}

					continue;
				}

				if (rest[0] is not ('\n' or '\r'))
				{
					IndentMode = false;
					_bol = false;
					continue;
				}
			}

			if (rest[0] is '\n' or '\r')
			{
				var length = 1;
				while (length < rest.Length && rest[length] is '\n' or '\r')
				{
					length++;
				}

				_at += length;
				_bol = true;
				return new VennToken(VennTokenKind.Newline, start, length);
			}

			if (rest.StartsWith("%%"))
			{
				_at += LineLength(rest);
				continue;
			}

			if (rest[0] is ' ' or '\t')
			{
				_at += SpacesAndTabs(rest);
				continue;
			}

			var (kind, matched) = Match(rest);
			if (kind == VennTokenKind.Text && _consumeIndentText)
			{
				_consumeIndentText = false;
				_at += matched;
				continue;
			}

			_at += matched;
			return new VennToken(kind, start, matched);
		}
	}

	/// <summary>
	/// The token of the rules from <c>title</c> on that matches at the start of <paramref name="text"/>, or
	/// <see cref="VennTokenKind.Error"/> with length 0.
	/// </summary>
	internal static (VennTokenKind Kind, int Length) Match(ReadOnlySpan<char> text)
	{
		int length;
		if ((length = TitleLength(text)) > 0)
		{
			return (VennTokenKind.Title, length);
		}

		if ((length = Keyword(text, "venn-beta")) > 0)
		{
			return (VennTokenKind.Venn, length);
		}

		if ((length = Keyword(text, "set")) > 0)
		{
			return (VennTokenKind.Set, length);
		}

		if ((length = Keyword(text, "union")) > 0)
		{
			return (VennTokenKind.Union, length);
		}

		if ((length = Keyword(text, "text")) > 0)
		{
			return (VennTokenKind.Text, length);
		}

		if ((length = Keyword(text, "style")) > 0)
		{
			return (VennTokenKind.Style, length);
		}

		if ((length = BracketLabel(text)) > 0)
		{
			return (VennTokenKind.BracketLabel, length);
		}

		if ((length = Numeric(text)) > 0)
		{
			return (VennTokenKind.Numeric, length);
		}

		if ((length = HexColor(text)) > 0)
		{
			return (VennTokenKind.HexColor, length);
		}

		if ((length = Rgb(text, "rgba(", 4)) > 0)
		{
			return (VennTokenKind.RgbaColor, length);
		}

		if ((length = Rgb(text, "rgb(", 3)) > 0)
		{
			return (VennTokenKind.RgbColor, length);
		}

		if ((length = Identifier(text)) > 0)
		{
			return (VennTokenKind.Identifier, length);
		}

		if (text[0] == '"')
		{
			var close = text[1..].IndexOf('"');
			if (close >= 0)
			{
				return (VennTokenKind.String, close + 2);
			}
		}

		return text[0] switch
		{
			',' => (VennTokenKind.Comma, 1),
			':' => (VennTokenKind.Colon, 1),
			_ => (VennTokenKind.Error, 0),
		};
	}

	/// <summary><c>"title"\s[^#\n;]+</c>.</summary>
	private static int TitleLength(ReadOnlySpan<char> text)
	{
		if (!StartsWithIgnoreCase(text, "title") || text.Length < 7 || !PreambleParser.IsSpace(text[5]))
		{
			return 0;
		}

		var length = 6;
		while (length < text.Length && text[length] is not ('#' or '\n' or ';'))
		{
			length++;
		}

		return length > 6 ? length : 0;
	}

	/// <summary>A keyword followed by <c>\b</c>, in any case of its ASCII letters.</summary>
	internal static int Keyword(ReadOnlySpan<char> text, string keyword) =>
		StartsWithIgnoreCase(text, keyword) && (text.Length == keyword.Length || !IsWordChar(text[keyword.Length])) ? keyword.Length : 0;

	/// <summary><c>\[\"[^\"]*\"\]</c>, then <c>\[[^\]\"]+\]</c>.</summary>
	private static int BracketLabel(ReadOnlySpan<char> text)
	{
		if (text[0] != '[')
		{
			return 0;
		}

		if (text.Length > 1 && text[1] == '"')
		{
			var close = text[2..].IndexOf('"');
			if (close >= 0 && 3 + close < text.Length && text[3 + close] == ']')
			{
				return close + 4;
			}
		}

		var end = 1;
		while (end < text.Length && text[end] is not (']' or '"'))
		{
			end++;
		}

		return end > 1 && end < text.Length && text[end] == ']' ? end + 1 : 0;
	}

	/// <summary><c>[+-]?(\d+(\.\d+)?|\.\d+)</c>.</summary>
	internal static int Numeric(ReadOnlySpan<char> text)
	{
		var sign = text[0] is '+' or '-' ? 1 : 0;
		var digits = Digits(text[sign..]);
		if (digits > 0)
		{
			var end = sign + digits;
			if (end < text.Length && text[end] == '.')
			{
				var fraction = Digits(text[(end + 1)..]);
				if (fraction > 0)
				{
					end += 1 + fraction;
				}
			}

			return end;
		}

		if (sign < text.Length && text[sign] == '.')
		{
			var fraction = Digits(text[(sign + 1)..]);
			return fraction > 0 ? sign + 1 + fraction : 0;
		}

		return 0;
	}

	/// <summary><c>\#[0-9a-fA-F]{3,8}</c>.</summary>
	private static int HexColor(ReadOnlySpan<char> text)
	{
		if (text[0] != '#')
		{
			return 0;
		}

		var length = 1;
		while (length < text.Length && length < 9 && char.IsAsciiHexDigit(text[length]))
		{
			length++;
		}

		return length >= 4 ? length : 0;
	}

	/// <summary><c>rgba\(</c> or <c>rgb\(</c>, then <paramref name="count"/> numbers of <c>[0-9.]+</c> between commas, with <c>\s*</c> around each, and <c>\)</c>.</summary>
	private static int Rgb(ReadOnlySpan<char> text, string open, int count)
	{
		if (!StartsWithIgnoreCase(text, open))
		{
			return 0;
		}

		var at = open.Length;
		for (var i = 0; i < count; i++)
		{
			at = SkipSpace(text, at);
			var number = at;
			while (at < text.Length && (char.IsAsciiDigit(text[at]) || text[at] == '.'))
			{
				at++;
			}

			if (at == number)
			{
				return 0;
			}

			at = SkipSpace(text, at);
			var separator = i < count - 1 ? ',' : ')';
			if (at >= text.Length || text[at] != separator)
			{
				return 0;
			}

			at++;
		}

		return at;
	}

	/// <summary><c>[A-Za-z_][A-Za-z0-9\-_]*</c>.</summary>
	internal static int Identifier(ReadOnlySpan<char> text)
	{
		if (!char.IsAsciiLetter(text[0]) && text[0] != '_')
		{
			return 0;
		}

		var length = 1;
		while (length < text.Length && (IsWordChar(text[length]) || text[length] == '-'))
		{
			length++;
		}

		return length;
	}

	private static int SkipSpace(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		return at;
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

	private static int SpacesAndTabs(ReadOnlySpan<char> text)
	{
		var count = 0;
		while (count < text.Length && text[count] is ' ' or '\t')
		{
			count++;
		}

		return count;
	}

	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOf('\n');
		return end < 0 ? text.Length : end;
	}

	/// <summary>JavaScript's <c>\w</c>.</summary>
	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

	/// <summary>
	/// Whether <paramref name="text"/> starts with <paramref name="prefix"/>, comparing ASCII letters in either case, as
	/// a JavaScript regular expression with the <c>i</c> flag and without <c>u</c> does.
	/// </summary>
	private static bool StartsWithIgnoreCase(ReadOnlySpan<char> text, string prefix)
	{
		if (text.Length < prefix.Length)
		{
			return false;
		}

		for (var i = 0; i < prefix.Length; i++)
		{
			var c = text[i];
			var p = prefix[i];
			if (c != p && !(char.IsAsciiLetter(p) && (c | 0x20) == p))
			{
				return false;
			}
		}

		return true;
	}
}
