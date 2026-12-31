// Upstream grammar: packages/mermaid/src/diagrams/xychart/parser/xychart.jison
using System.Text;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>The terminals of <c>xychart.jison</c>, named as the grammar names them.</summary>
internal enum XyChartTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/>, or at the end of an exclusive condition.</summary>
	End,

	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,

	/// <summary><c>EOF</c>, which the <c>&lt;&lt;EOF&gt;&gt;</c> rule returns once at the end of the input.</summary>
	Eof,

	/// <summary><c>NEWLINE</c>.</summary>
	Newline,

	/// <summary><c>SEMI</c>.</summary>
	Semi,

	/// <summary><c>XYCHART</c>: <c>xychart</c> or <c>xychart-beta</c>.</summary>
	XyChart,

	/// <summary><c>CHART_ORIENTATION</c>: <c>vertical</c> or <c>horizontal</c>.</summary>
	ChartOrientation,
	Title,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,
	XAxis,
	YAxis,
	Line,
	Bar,
	SquareBracesStart,
	SquareBracesEnd,
	ArrowDelimiter,

	/// <summary><c>NUMBER_WITH_DECIMAL</c>, which the lexer returns only in an axis's data and between a plot's brackets.</summary>
	Number,

	/// <summary>The text between double quotes, without them.</summary>
	Str,
	Comma,

	/// <summary><c>COLON</c>, which is no terminal of the grammar, so the parser fails on it.</summary>
	Colon,
	Alpha,
	Num,
	Plus,
	EqualsSign,
	Mult,
	Brkt,
	Underscore,
	Dot,
	Amp,
	Minus,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct XyChartToken(XyChartTokenKind kind, int start, int length)
{
	public XyChartTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);

	/// <summary>Whether the token is one of the grammar's <c>alphaNumToken</c>s.</summary>
	public bool IsAlphaNum => Kind is >= XyChartTokenKind.Alpha and <= XyChartTokenKind.Minus;
}

/// <summary>
/// The lexer of <c>xychart.jison</c> at mermaid 12.3.0, with <c>%options case-insensitive</c>. jison tries the rules
/// of the current start condition in the order the grammar lists them, takes the first that matches, and adds
/// <c>\b</c> after a rule whose pattern ends in a letter, such as <c>"title"</c> and <c>"x-axis"</c>, but not after
/// <c>(?:"vertical"|"horizontal")</c>. The conditions <c>axis_data</c>, <c>axis_band_data</c>, <c>data</c> and
/// <c>data_inner</c> are inclusive, so each adds its own rules to the initial ones in the grammar's order. The others are
/// exclusive and have no <c>&lt;&lt;EOF&gt;&gt;</c> rule. As jison does, a rule that matches the empty rest of the input,
/// such as <c>&lt;string&gt;[^"]*</c>, returns its token once more before <c>$end</c>.
/// </summary>
/// <remarks>
/// jison reads <c>(?:"`)</c> as the start of a string that runs to the next <c>"</c>, so the markdown string rules
/// collapse into one rule that matches <see cref="MarkdownRule"/> and pops the condition. No rule pushes
/// <c>md_string</c>, and the lexer never returns <c>MD_STR</c>. The <c>;</c> and <c>#</c> of
/// <c>&lt;acc_title&gt;(?!\n|;|#)*[^\n]*</c> are lost the same way, so an accessibility value runs to the end of the
/// line. <c>[^\}]\%\%[^\n]*</c> skips the character before a comment, and <c>\s+</c> skips a line break after a space,
/// so a statement keeps the condition it pushed until a line break that follows no space.
/// </remarks>
internal ref struct XyChartLexer
{
	private const byte Initial = 0;
	private const byte AxisData = 1;
	private const byte AxisBandData = 2;
	private const byte Data = 3;
	private const byte DataInner = 4;
	private const byte StringCondition = 5;
	private const byte AccTitleCondition = 6;
	private const byte AccDescrCondition = 7;
	private const byte AccDescrMultiline = 8;

	/// <summary>The text the collapsed markdown string rule matches, in any case.</summary>
	internal const string MarkdownRule =
		"`)                                    { this.pushState(md_string); }\n<md_string>(?:(?!`\").)+                  { return MD_STR; }\n<md_string>(?:`";

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private int _tokenStart;
	private bool _done;

	private XyChartLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(8);
		_conditions.Add(Initial);
	}

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="XyChartTokenKind.End"/>, or
	/// ends them with an <see cref="XyChartTokenKind.Error"/> token and <see cref="XyChartTokenKind.End"/> where lexing
	/// stops.
	/// </summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<XyChartToken> tokens)
	{
		var lexer = new XyChartLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind is XyChartTokenKind.End or XyChartTokenKind.Error)
				{
					if (token.Kind != XyChartTokenKind.End)
					{
						tokens.Add(new XyChartToken(XyChartTokenKind.End, text.Length, 0));
					}

					return;
				}
			}
		}
		finally
		{
			lexer._conditions.Dispose();
		}
	}

	private readonly byte Condition => _conditions[_conditions.Count - 1];

	private void Push(byte condition) => _conditions.Add(condition);

	/// <summary>jison's <c>popState</c>, which keeps the initial condition.</summary>
	private void Pop()
	{
		if (_conditions.Count > 1)
		{
			_conditions.Truncate(_conditions.Count - 1);
		}
	}

	private XyChartToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new XyChartToken(XyChartTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var start = _at;
			var kind = Condition switch
			{
				StringCondition => StringRules(),
				AccTitleCondition or AccDescrCondition => AccessibilityValue(),
				AccDescrMultiline => MultilineRules(),
				_ => InclusiveRules(),
			};
			if (kind is { } found)
			{
				return found == XyChartTokenKind.Error
					? new XyChartToken(found, start, 0)
					: new XyChartToken(found, _tokenStart, _at - _tokenStart);
			}
		}
	}

	/// <summary><c>&lt;string&gt;["]</c> and <c>&lt;string&gt;[^"]*</c>.</summary>
	private XyChartTokenKind? StringRules()
	{
		if (_at < _text.Length && _text[_at] == '"')
		{
			_at++;
			Pop();
			return null;
		}

		_tokenStart = _at;
		var end = _text[_at..].IndexOf('"');
		_at = end < 0 ? _text.Length : _at + end;
		return XyChartTokenKind.Str;
	}

	/// <summary><c>&lt;acc_title&gt;(?!\n||)*[^\n]*</c> and the same rule of <c>acc_descr</c>.</summary>
	private XyChartTokenKind? AccessibilityValue()
	{
		var kind = Condition == AccTitleCondition ? XyChartTokenKind.AccTitleValue : XyChartTokenKind.AccDescrValue;
		_tokenStart = _at;
		var end = _text[_at..].IndexOf('\n');
		_at = end < 0 ? _text.Length : _at + end;
		Pop();
		return kind;
	}

	/// <summary><c>&lt;acc_descr_multiline&gt;"}"</c> and <c>&lt;acc_descr_multiline&gt;[^\}]*</c>.</summary>
	private XyChartTokenKind? MultilineRules()
	{
		if (_at < _text.Length && _text[_at] == '}')
		{
			_at++;
			Pop();
			return null;
		}

		_tokenStart = _at;
		var end = _text[_at..].IndexOf('}');
		_at = end < 0 ? _text.Length : _at + end;
		return XyChartTokenKind.AccDescrMultilineValue;
	}

	/// <summary>The rules of the initial condition, with those of the inclusive condition on top, in the grammar's order.</summary>
	private XyChartTokenKind? InclusiveRules()
	{
		var condition = Condition;
		var rest = _text[_at..];
		_tokenStart = _at;
		if (rest.IsEmpty)
		{
			return XyChartTokenKind.Eof;
		}

		var c = rest[0];
		if (c == '%' && rest.Length > 1 && rest[1] == '%')
		{
			// \%\%(?!\{)[^\n]* and \%\%[^\n]*, which differ only in what follows.
			_at += LineLength(rest);
			return null;
		}

		if (c != '}' && rest.Length > 2 && rest[1] == '%' && rest[2] == '%')
		{
			_at += 1 + LineLength(rest[1..]);
			return null;
		}

		if (c == '\n' || (c == '\r' && rest.Length > 1 && rest[1] == '\n'))
		{
			if (condition is AxisData or Data)
			{
				_at += c == '\r' ? 2 : 1;
				Pop();
				return XyChartTokenKind.Newline;
			}
		}

		if (c is '\n' or '\r')
		{
			var end = 1;
			while (end < rest.Length && rest[end] is '\n' or '\r')
			{
				end++;
			}

			_at += end;
			return XyChartTokenKind.Newline;
		}

		if (Keyword(rest, "title"))
		{
			return Token(5, XyChartTokenKind.Title);
		}

		if (StartsWith(rest, "accTitle") && AccessibilityStart(rest, ':') is > 0 and var titleLength)
		{
			Push(AccTitleCondition);
			return Token(titleLength, XyChartTokenKind.AccTitle);
		}

		if (StartsWith(rest, "accDescr"))
		{
			if (AccessibilityStart(rest, ':') is > 0 and var descrLength)
			{
				Push(AccDescrCondition);
				return Token(descrLength, XyChartTokenKind.AccDescr);
			}

			if (AccessibilityStart(rest, '{') is > 0 and var blockLength)
			{
				_at += blockLength;
				Push(AccDescrMultiline);
				return null;
			}
		}

		if (Keyword(rest, "xychart-beta"))
		{
			return Token(12, XyChartTokenKind.XyChart);
		}

		if (Keyword(rest, "xychart"))
		{
			return Token(7, XyChartTokenKind.XyChart);
		}

		if (StartsWith(rest, "vertical"))
		{
			return Token(8, XyChartTokenKind.ChartOrientation);
		}

		if (StartsWith(rest, "horizontal"))
		{
			return Token(10, XyChartTokenKind.ChartOrientation);
		}

		if (Keyword(rest, "x-axis"))
		{
			Push(AxisData);
			return Token(6, XyChartTokenKind.XAxis);
		}

		if (Keyword(rest, "y-axis"))
		{
			Push(AxisData);
			return Token(6, XyChartTokenKind.YAxis);
		}

		if (condition == AxisData)
		{
			if (c == '[')
			{
				Push(AxisBandData);
				return Token(1, XyChartTokenKind.SquareBracesStart);
			}

			if (rest.StartsWith("-->", StringComparison.Ordinal))
			{
				return Token(3, XyChartTokenKind.ArrowDelimiter);
			}
		}

		if (Keyword(rest, "line"))
		{
			Push(Data);
			return Token(4, XyChartTokenKind.Line);
		}

		if (Keyword(rest, "bar"))
		{
			Push(Data);
			return Token(3, XyChartTokenKind.Bar);
		}

		if (condition == Data && c == '[')
		{
			Push(DataInner);
			return Token(1, XyChartTokenKind.SquareBracesStart);
		}

		if (condition is AxisData or DataInner && NumberLength(rest) is > 0 and var number)
		{
			return Token(number, XyChartTokenKind.Number);
		}

		if (condition is DataInner or AxisBandData && c == ']')
		{
			Pop();
			return Token(1, XyChartTokenKind.SquareBracesEnd);
		}

		if (StartsWith(rest, MarkdownRule))
		{
			_at += MarkdownRule.Length;
			Pop();
			return null;
		}

		if (c == '"')
		{
			_at++;
			Push(StringCondition);
			return null;
		}

		switch (c)
		{
			case '[':
				return Token(1, XyChartTokenKind.SquareBracesStart);
			case ']':
				return Token(1, XyChartTokenKind.SquareBracesEnd);
		}

		if (char.IsAsciiLetter(c))
		{
			var end = 1;
			while (end < rest.Length && char.IsAsciiLetter(rest[end]))
			{
				end++;
			}

			return Token(end, XyChartTokenKind.Alpha);
		}

		switch (c)
		{
			case ':':
				return Token(1, XyChartTokenKind.Colon);
			case '+':
				return Token(1, XyChartTokenKind.Plus);
			case ',':
				return Token(1, XyChartTokenKind.Comma);
			case '=':
				return Token(1, XyChartTokenKind.EqualsSign);
			case '*':
				return Token(1, XyChartTokenKind.Mult);
			case '#':
				return Token(1, XyChartTokenKind.Brkt);
			case '_':
				return Token(1, XyChartTokenKind.Underscore);
			case '.':
				return Token(1, XyChartTokenKind.Dot);
			case '&':
				return Token(1, XyChartTokenKind.Amp);
			case '-':
				return Token(1, XyChartTokenKind.Minus);
		}

		if (char.IsAsciiDigit(c))
		{
			return Token(DigitsLength(rest, 0), XyChartTokenKind.Num);
		}

		if (StateLexer.IsSpace(c))
		{
			var end = 1;
			while (end < rest.Length && StateLexer.IsSpace(rest[end]))
			{
				end++;
			}

			_at += end;
			return null;
		}

		return c == ';' ? Token(1, XyChartTokenKind.Semi) : XyChartTokenKind.Error;
	}

	private XyChartTokenKind Token(int length, XyChartTokenKind kind)
	{
		_at += length;
		return kind;
	}

	/// <summary>The length of <c>[^\n]*</c> at the start of <paramref name="text"/>.</summary>
	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOf('\n');
		return end < 0 ? text.Length : end;
	}

	private static bool StartsWith(ReadOnlySpan<char> text, string word) =>
		text.Length >= word.Length && Ascii.EqualsIgnoreCase(text[..word.Length], word);

	/// <summary>Whether <paramref name="text"/> starts with <paramref name="word"/> in any case, and <c>\b</c> follows it.</summary>
	private static bool Keyword(ReadOnlySpan<char> text, string word) =>
		StartsWith(text, word) && (text.Length == word.Length || !StateLexer.IsWordChar(text[word.Length]));

	/// <summary>
	/// The length of <c>\s*</c>, <paramref name="mark"/> and <c>\s*</c> after the 8 letters of <c>accTitle</c> or
	/// <c>accDescr</c> at the start of <paramref name="text"/>, or 0 where it does not match.
	/// </summary>
	private static int AccessibilityStart(ReadOnlySpan<char> text, char mark)
	{
		if (text.Length < 8)
		{
			return 0;
		}

		var at = SpaceEnd(text, 8);
		if (at >= text.Length || text[at] != mark)
		{
			return 0;
		}

		return SpaceEnd(text, at + 1);
	}

	private static int SpaceEnd(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && StateLexer.IsSpace(text[at]))
		{
			at++;
		}

		return at;
	}

	private static int DigitsLength(ReadOnlySpan<char> text, int at)
	{
		var end = at;
		while (end < text.Length && char.IsAsciiDigit(text[end]))
		{
			end++;
		}

		return end - at;
	}

	/// <summary>The length of <c>[+-]?(?:\d+(?:\.\d+)?|\.\d+)</c> at the start of <paramref name="text"/>, or 0.</summary>
	internal static int NumberLength(ReadOnlySpan<char> text)
	{
		var at = text.Length > 0 && text[0] is '+' or '-' ? 1 : 0;
		var digits = DigitsLength(text, at);
		if (digits > 0)
		{
			at += digits;
			if (at + 1 < text.Length && text[at] == '.' && char.IsAsciiDigit(text[at + 1]))
			{
				at += 1 + DigitsLength(text, at + 1);
			}

			return at;
		}

		if (at + 1 < text.Length && text[at] == '.' && char.IsAsciiDigit(text[at + 1]))
		{
			return at + 1 + DigitsLength(text, at + 1);
		}

		return 0;
	}
}
