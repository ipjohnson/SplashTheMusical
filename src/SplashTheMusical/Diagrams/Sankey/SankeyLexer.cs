// Upstream grammar: packages/mermaid/src/diagrams/sankey/parser/sankey.jison
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>The terminals of <c>sankey.jison</c>, named as the grammar names them.</summary>
internal enum SankeyTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/> or at the end of a quoted field.</summary>
	End,

	/// <summary>
	/// Where the lexer would return the same empty match again without moving, at a character no rule takes, such as a
	/// tab or a letter outside ASCII. No grammar rule accepts it.
	/// </summary>
	Error,

	/// <summary><c>SANKEY</c>: <c>sankey</c> or <c>sankey-beta</c>, in any case.</summary>
	Sankey,

	/// <summary><c>EOF</c>, which the rule <c>&lt;csv&gt;$</c> returns at the end of the input.</summary>
	Eof,

	/// <summary><c>NEWLINE</c>: <c>\r\n</c> or <c>\n</c>.</summary>
	Newline,

	/// <summary><c>COMMA</c>.</summary>
	Comma,

	/// <summary><c>DQUOTE</c>, which opens or closes a quoted field.</summary>
	DQuote,

	/// <summary><c>ESCAPED_TEXT</c>: the text between a quoted field's quotes, which may be empty.</summary>
	EscapedText,

	/// <summary><c>NON_ESCAPED_TEXT</c>: the text of a field without quotes, which may be empty.</summary>
	NonEscapedText,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct SankeyToken(SankeyTokenKind kind, int start, int length)
{
	public SankeyTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>sankey.jison</c> at mermaid 12.3.0, with <c>%options case-insensitive</c>:
/// <code>
/// &lt;INITIAL&gt;"sankey-beta"                         { this.pushState('csv'); return 'SANKEY'; }
/// &lt;INITIAL&gt;"sankey"                              { this.pushState('csv'); return 'SANKEY'; }
/// &lt;INITIAL,csv&gt;&lt;&lt;EOF&gt;&gt;                           { return 'EOF' }
/// &lt;INITIAL,csv&gt;({CRLF}|{LF})                     { return 'NEWLINE' }
/// &lt;INITIAL,csv&gt;{COMMA}                           { return 'COMMA' }
/// &lt;INITIAL,csv&gt;{DQUOTE}                          { this.pushState('escaped_text'); return 'DQUOTE'; }
/// &lt;INITIAL,csv&gt;{TEXTDATA}*                       { return 'NON_ESCAPED_TEXT' }
/// &lt;INITIAL,csv,escaped_text&gt;{DQUOTE}(?!{DQUOTE}) {this.popState('escaped_text'); return 'DQUOTE'; }
/// &lt;INITIAL,csv,escaped_text&gt;({TEXTDATA}|{COMMA}|{CR}|{LF}|{DQUOTE}{DQUOTE})* { return 'ESCAPED_TEXT'; }
/// </code>
/// <c>TEXTDATA</c> is printable ASCII but <c>"</c> and <c>,</c>. jison adds <c>\b</c> after the two keywords, so
/// <c>sankeyx</c> is no header. In <c>csv</c> the rule <c>{TEXTDATA}*</c> always matches, so the two rules after it
/// never do. Only the header rules start the input, because any other token there fails the parse. A
/// field rule matches the empty text before a character no rule takes, and jison would return that empty match without
/// end, so the lexer returns it once and then <see cref="SankeyTokenKind.Error"/>, which fails the parse as the
/// repeated match does.
/// </summary>
internal ref struct SankeyLexer
{
	private readonly ReadOnlySpan<char> _text;
	private int _at;

	private SankeyLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>Adds the tokens of <paramref name="text"/> to <paramref name="tokens"/>, ending with <see cref="SankeyTokenKind.End"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<SankeyToken> tokens)
	{
		var lexer = new SankeyLexer(text);
		if (!lexer.Header(ref tokens))
		{
			tokens.Add(new SankeyToken(SankeyTokenKind.Error, 0, 0));
			tokens.Add(new SankeyToken(SankeyTokenKind.End, 0, 0));
			return;
		}

		lexer.Csv(ref tokens);
	}

	private bool Header(ref PooledList<SankeyToken> tokens)
	{
		var length = Keyword("sankey-beta") ? "sankey-beta".Length : Keyword("sankey") ? "sankey".Length : 0;
		if (length == 0)
		{
			return false;
		}

		tokens.Add(new SankeyToken(SankeyTokenKind.Sankey, 0, length));
		_at = length;
		return true;
	}

	private readonly bool Keyword(string keyword) =>
		_text.Length >= keyword.Length
		&& System.Text.Ascii.EqualsIgnoreCase(_text[..keyword.Length], keyword)
		&& (_text.Length == keyword.Length || !IsWordChar(_text[keyword.Length]));

	private void Csv(ref PooledList<SankeyToken> tokens)
	{
		while (true)
		{
			if (_at == _text.Length)
			{
				Add(ref tokens, SankeyTokenKind.Eof, 0);
				Add(ref tokens, SankeyTokenKind.End, 0);
				return;
			}

			var c = _text[_at];
			if (c == '\n')
			{
				Add(ref tokens, SankeyTokenKind.Newline, 1);
			}
			else if (c == '\r' && _at + 1 < _text.Length && _text[_at + 1] == '\n')
			{
				Add(ref tokens, SankeyTokenKind.Newline, 2);
			}
			else if (c == ',')
			{
				Add(ref tokens, SankeyTokenKind.Comma, 1);
			}
			else if (c == '"')
			{
				Add(ref tokens, SankeyTokenKind.DQuote, 1);
				if (!Escaped(ref tokens))
				{
					return;
				}
			}
			else
			{
				var end = _at;
				while (end < _text.Length && IsTextData(_text[end]))
				{
					end++;
				}

				var length = end - _at;
				Add(ref tokens, SankeyTokenKind.NonEscapedText, length);
				if (length == 0)
				{
					Add(ref tokens, SankeyTokenKind.Error, 0);
					Add(ref tokens, SankeyTokenKind.End, 0);
					return;
				}
			}
		}
	}

	/// <summary>The condition <c>escaped_text</c>, up to its closing quote. False when the tokens have ended.</summary>
	private bool Escaped(ref PooledList<SankeyToken> tokens)
	{
		while (true)
		{
			if (_at == _text.Length)
			{
				// jison's lexer is done at the end of the input, so it returns the empty ESCAPED_TEXT once and then $end.
				Add(ref tokens, SankeyTokenKind.EscapedText, 0);
				Add(ref tokens, SankeyTokenKind.End, 0);
				return false;
			}

			if (_text[_at] == '"' && (_at + 1 == _text.Length || _text[_at + 1] != '"'))
			{
				Add(ref tokens, SankeyTokenKind.DQuote, 1);
				return true;
			}

			var end = _at;
			while (end < _text.Length)
			{
				var c = _text[end];
				if (IsTextData(c) || c is ',' or '\r' or '\n')
				{
					end++;
				}
				else if (c == '"' && end + 1 < _text.Length && _text[end + 1] == '"')
				{
					end += 2;
				}
				else
				{
					break;
				}
			}

			var length = end - _at;
			Add(ref tokens, SankeyTokenKind.EscapedText, length);
			if (length == 0)
			{
				Add(ref tokens, SankeyTokenKind.Error, 0);
				Add(ref tokens, SankeyTokenKind.End, 0);
				return false;
			}
		}
	}

	private void Add(ref PooledList<SankeyToken> tokens, SankeyTokenKind kind, int length)
	{
		tokens.Add(new SankeyToken(kind, _at, length));
		_at += length;
	}

	/// <summary><c>TEXTDATA</c>: <c>[ -!#-+--~]</c>.</summary>
	internal static bool IsTextData(char c) => c is >= ' ' and <= '~' and not '"' and not ',';

	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
