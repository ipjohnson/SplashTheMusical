// Upstream grammar: packages/mermaid/src/diagrams/quadrant-chart/parser/quadrant.jison
using System.Text;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>The terminals of <c>quadrant.jison</c> that its lexer returns, named as the grammar names them.</summary>
internal enum QuadrantTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/>, or at the end of an exclusive condition.</summary>
	End,

	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,

	/// <summary><c>EOF</c>, which the <c>&lt;&lt;EOF&gt;&gt;</c> rule returns once at the end of the input.</summary>
	Eof,
	Newline,
	Semi,

	/// <summary><c>SPACE</c>: one character of <c>\s</c>.</summary>
	Space,

	/// <summary><c>QUADRANT</c>: <c>quadrantChart</c> with the spaces around it.</summary>
	Quadrant,
	Title,
	TitleValue,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,

	/// <summary><c>X-AXIS</c>, with the spaces around it.</summary>
	XAxis,

	/// <summary><c>Y-AXIS</c>, with the spaces around it.</summary>
	YAxis,

	/// <summary><c>AXIS-TEXT-DELIMITER</c>: <c>--&gt;</c> or a longer arrow, with the spaces around it.</summary>
	AxisTextDelimiter,

	/// <summary><c>QUADRANT_1</c> to <c>QUADRANT_4</c>, with the spaces around it. The token's value is the quadrant.</summary>
	QuadrantN,
	ClassDef,

	/// <summary>The text between double quotes, without them.</summary>
	Str,

	/// <summary>The text between <c>"`</c> and <c>`"</c>.</summary>
	MdStr,

	/// <summary><c>class_name</c>: the word after <c>:::</c>.</summary>
	ClassName,

	/// <summary><c>point_start</c>: <c>:</c> and <c>[</c> with the space around them.</summary>
	PointStart,
	PointX,
	PointY,
	Alpha,
	UnicodeText,
	Colon,
	Plus,
	Comma,
	EqualsSign,
	Mult,

	/// <summary><c>BRKT</c>: <c>#</c>.</summary>
	Brkt,
	Underscore,
	Dot,
	Amp,
	Minus,
	Num,
	Punctuation,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct QuadrantToken(QuadrantTokenKind kind, int start, int length, byte value = 0)
{
	public QuadrantTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public byte Value { get; } = value;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);

	/// <summary>The grammar's <c>alphaNumToken</c>, which starts a <c>text</c>.</summary>
	public bool IsAlphaNum => Kind is QuadrantTokenKind.Punctuation or QuadrantTokenKind.Amp or QuadrantTokenKind.Num
		or QuadrantTokenKind.Alpha or QuadrantTokenKind.Comma or QuadrantTokenKind.Plus or QuadrantTokenKind.EqualsSign
		or QuadrantTokenKind.Mult or QuadrantTokenKind.Dot or QuadrantTokenKind.Brkt or QuadrantTokenKind.Underscore
		or QuadrantTokenKind.UnicodeText;

	/// <summary>The grammar's <c>textNoTagsToken</c>, which continues a <c>text</c>: an <c>alphaNumToken</c>, <c>SPACE</c> or <c>MINUS</c>.</summary>
	public bool IsTextPart => IsAlphaNum || Kind is QuadrantTokenKind.Space or QuadrantTokenKind.Minus;

	/// <summary>The grammar's <c>styleComponent</c> that the lexer returns: <c>ALPHA</c>, <c>NUM</c>, <c>COLON</c>, <c>SPACE</c>, <c>BRKT</c> or <c>MINUS</c>.</summary>
	public bool IsStyleComponent => Kind is QuadrantTokenKind.Alpha or QuadrantTokenKind.Num or QuadrantTokenKind.Colon
		or QuadrantTokenKind.Space or QuadrantTokenKind.Brkt or QuadrantTokenKind.Minus;

	/// <summary>The grammar's <c>idStringToken</c> that the lexer returns, of a <c>classDef</c>'s name.</summary>
	public bool IsIdStringToken => Kind is QuadrantTokenKind.Alpha or QuadrantTokenKind.Num or QuadrantTokenKind.Minus
		or QuadrantTokenKind.Comma or QuadrantTokenKind.Colon or QuadrantTokenKind.Amp or QuadrantTokenKind.Brkt
		or QuadrantTokenKind.Mult or QuadrantTokenKind.UnicodeText;
}

/// <summary>
/// The lexer of <c>quadrant.jison</c> at mermaid 12.3.0. The grammar is case-insensitive. jison tries the rules of
/// the current start condition in the order the grammar lists them, takes the first that matches, and adds <c>\b</c>
/// after a rule whose pattern ends in a letter, which here are <c>title</c> and <c>classDef</c>. Each start condition
/// is a method that checks its rules in that order. Every condition but the initial one is exclusive, so only the
/// initial one has the <c>&lt;&lt;EOF&gt;&gt;</c> rule. As jison does, the lexer marks itself done when it starts on
/// the end of the input, still tries the rules there, so a rule such as <c>&lt;string&gt;[^"]*</c> matches the empty
/// rest, and returns <c>$end</c> from then on.
/// </summary>
/// <remarks>
/// <para>The initial condition's rules, in order:</para>
/// <code>
/// \%\%(?!\{)[^\n]*                     skip
/// [^\}]\%\%[^\n]*                      skip, with the character before the comment
/// [\n\r]+                              NEWLINE
/// \%\%[^\n]*                           skip
/// title                                begin title, title             (title: [^\n]* popState, title_value)
/// accTitle\s*":"\s*                    begin acc_title, acc_title     (acc_title: [^\n]* popState, acc_title_value)
/// accDescr\s*":"\s*                    begin acc_descr, acc_descr     (acc_descr: [^\n]* popState, acc_descr_value)
/// accDescr\s*"{"\s*                    begin acc_descr_multiline      ([\}] popState; [^\}]* acc_descr_multiline_value)
/// " "*"x-axis"" "*                     X-AXIS, and Y-AXIS, AXIS-TEXT-DELIMITER and QUADRANT_1 to QUADRANT_4 alike
/// "classDef"                           CLASSDEF
/// ["][`]                               begin md_string                ([^`"]+ MD_STR; [`]["] popState)
/// ["]                                  begin string                   (["] popState; [^"]* STR)
/// \:\:\:                               begin class_name               (^\w+ popState, class_name)
/// \s*\:\s*\[\s*                        begin point_start, point_start
///                                      (point_start: (1)|(0(.\d+)?) begin point_x, point_x; \s*\]" "* popState)
///                                      (point_x: \s*\,\s* popState, begin point_y)
///                                      (point_y: (1)|(0(.\d+)?) popState, point_y)
/// " "*"quadrantChart"" "*              QUADRANT
/// [A-Za-z]+  [^\x00-\x7F]+  ":"  \+  ","  "="  "*"  \#  [\_]  "."  "&amp;"  \-  [0-9]+  \s  ";"
/// [!"#$%&amp;'*+,-.`?\\_/]                 PUNCTUATION
/// &lt;&lt;EOF&gt;&gt;                              EOF
/// </code>
/// <para>
/// The title rules' <c>(?!\n|;|#)*</c> compiles to a lookahead that may repeat no times, so a title runs to the end of
/// its line, <c>;</c> and <c>#</c> too. Only ASCII letters match a keyword case-insensitively: a regular expression
/// without the <c>u</c> flag folds no other character to ASCII. <c>.</c> is any character but a line end, and
/// <c>\s</c> and <c>trim</c> are JavaScript's.
/// </para>
/// </remarks>
internal ref struct QuadrantLexer
{
	private const byte Initial = 0;
	private const byte TitleCondition = 1;
	private const byte AccTitleCondition = 2;
	private const byte AccDescrCondition = 3;
	private const byte AccDescrMultiline = 4;
	private const byte MarkdownString = 5;
	private const byte StringCondition = 6;
	private const byte ClassNameCondition = 7;
	private const byte PointStartCondition = 8;
	private const byte PointXCondition = 9;
	private const byte PointYCondition = 10;

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private bool _done;

	private QuadrantLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(4);
		_conditions.Add(Initial);
	}

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="QuadrantTokenKind.End"/>,
	/// or ends them with an <see cref="QuadrantTokenKind.Error"/> token and <see cref="QuadrantTokenKind.End"/> where
	/// lexing stops.
	/// </summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<QuadrantToken> tokens)
	{
		var lexer = new QuadrantLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind is QuadrantTokenKind.End or QuadrantTokenKind.Error)
				{
					if (token.Kind == QuadrantTokenKind.Error)
					{
						tokens.Add(new QuadrantToken(QuadrantTokenKind.End, text.Length, 0));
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

	/// <summary>
	/// Whether <paramref name="text"/>, lexed on its own in the initial condition, is a run of tokens with no gap that
	/// <paramref name="accepts"/> each accepts, and the first of them <paramref name="first"/> accepts.
	/// </summary>
	public static bool IsRunOf(ReadOnlySpan<char> text, Func<QuadrantToken, bool> first, Func<QuadrantToken, bool> accepts)
	{
		var tokens = new PooledList<QuadrantToken>(16);
		try
		{
			Lex(text, ref tokens);
			var all = tokens.AsSpan();
			if (all.Length < 3 || all[^2].Kind != QuadrantTokenKind.Eof || !first(all[0]))
			{
				return false;
			}

			var at = 0;
			foreach (var token in all[..^2])
			{
				if (token.Start != at || !accepts(token))
				{
					return false;
				}

				at += token.Length;
			}

			return at == text.Length;
		}
		finally
		{
			tokens.Dispose();
		}
	}

	/// <summary>The length of what <c>(1)|(0(.\d+)?)</c> matches at the start of <paramref name="text"/>, or 0.</summary>
	public static int Coordinate(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return 0;
		}

		if (text[0] == '1')
		{
			return 1;
		}

		if (text[0] != '0')
		{
			return 0;
		}

		if (text.Length < 3 || IsLineEnd(text[1]) || !char.IsAsciiDigit(text[2]))
		{
			return 1;
		}

		return 2 + Digits(text[2..]);
	}

	/// <summary>
	/// The length of the run of ASCII digits at the start of <paramref name="text"/>. A loop, because
	/// <c>IndexOfAnyExceptInRange</c> allocates on the parse path.
	/// </summary>
	public static int Digits(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && char.IsAsciiDigit(text[end]))
		{
			end++;
		}

		return end;
	}

	private readonly byte Condition => _conditions[_conditions.Count - 1];

	private readonly ReadOnlySpan<char> Rest => _text[_at..];

	private QuadrantToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new QuadrantToken(QuadrantTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var start = _at;
			var matched = Condition switch
			{
				Initial => InitialRules(out var token, out var value) ? Token(token, start, value) : Fail(),
				TitleCondition => Line(QuadrantTokenKind.TitleValue),
				AccTitleCondition => Line(QuadrantTokenKind.AccTitleValue),
				AccDescrCondition => Line(QuadrantTokenKind.AccDescrValue),
				AccDescrMultiline => MultilineRules(),
				MarkdownString => MarkdownRules(),
				StringCondition => StringRules(),
				ClassNameCondition => ClassNameRules(),
				PointStartCondition => PointStartRules(),
				PointXCondition => PointXRules(),
				_ => PointYRules(),
			};

			switch (matched.Kind)
			{
				case Match.Token:
					return matched.Value;
				case Match.Skip:
					continue;
				default:
					return _at >= _text.Length
						? new QuadrantToken(QuadrantTokenKind.End, _text.Length, 0)
						: new QuadrantToken(QuadrantTokenKind.Error, _at, 0);
			}
		}
	}

	private enum Match : byte
	{
		None,
		Skip,
		Token,
	}

	private readonly struct Result(Match kind, QuadrantToken value)
	{
		public Match Kind { get; } = kind;

		public QuadrantToken Value { get; } = value;
	}

	private static Result Fail() => new(Match.None, default);

	private static Result Skip() => new(Match.Skip, default);

	private readonly Result Token(QuadrantTokenKind kind, int start, byte value = 0) =>
		kind == QuadrantTokenKind.End ? Skip() : new Result(Match.Token, new QuadrantToken(kind, start, _at - start, value));

	/// <summary>
	/// The initial condition's rules at the cursor. A rule that returns no token gives
	/// <see cref="QuadrantTokenKind.End"/>, which <see cref="Token"/> turns into a skip.
	/// </summary>
	private bool InitialRules(out QuadrantTokenKind kind, out byte value)
	{
		value = 0;
		kind = QuadrantTokenKind.End;
		var rest = Rest;
		if (rest.StartsWith("%%") && (rest.Length == 2 || rest[2] != '{'))
		{
			_at += LineLength(rest);
			return true;
		}

		if (rest.Length >= 3 && rest[0] != '}' && rest[1] == '%' && rest[2] == '%')
		{
			_at += 3 + LineLength(rest[3..]);
			return true;
		}

		if (rest.Length > 0 && rest[0] is '\n' or '\r')
		{
			var end = 1;
			while (end < rest.Length && rest[end] is '\n' or '\r')
			{
				end++;
			}

			_at += end;
			kind = QuadrantTokenKind.Newline;
			return true;
		}

		if (rest.StartsWith("%%"))
		{
			_at += LineLength(rest);
			return true;
		}

		if (Keyword(rest, "title") && (rest.Length == 5 || !StateLexer.IsWordChar(rest[5])))
		{
			_at += 5;
			Begin(TitleCondition);
			kind = QuadrantTokenKind.Title;
			return true;
		}

		if (AccessibilityRule(rest, "accTitle", ':') is > 0 and var titleLength)
		{
			_at += titleLength;
			Begin(AccTitleCondition);
			kind = QuadrantTokenKind.AccTitle;
			return true;
		}

		if (AccessibilityRule(rest, "accDescr", ':') is > 0 and var descriptionLength)
		{
			_at += descriptionLength;
			Begin(AccDescrCondition);
			kind = QuadrantTokenKind.AccDescr;
			return true;
		}

		if (AccessibilityRule(rest, "accDescr", '{') is > 0 and var multilineLength)
		{
			_at += multilineLength;
			Begin(AccDescrMultiline);
			return true;
		}

		var spaces = rest.IndexOfAnyExcept(' ');
		var word = spaces < 0 ? [] : rest[spaces..];
		if (SpacedKeyword(word, "x-axis", spaces, QuadrantTokenKind.XAxis, out kind)
			|| SpacedKeyword(word, "y-axis", spaces, QuadrantTokenKind.YAxis, out kind))
		{
			return true;
		}

		if (word.Length >= 3 && word[0] == '-' && word[1] == '-')
		{
			var dashes = word.IndexOfAnyExcept('-');
			if (dashes > 0 && word[dashes] == '>')
			{
				_at += spaces + dashes + 1;
				SkipSpaces();
				kind = QuadrantTokenKind.AxisTextDelimiter;
				return true;
			}
		}

		if (word.Length >= 10 && Keyword(word, "quadrant-") && word[9] is >= '1' and <= '4')
		{
			value = (byte)(word[9] - '0');
			_at += spaces + 10;
			SkipSpaces();
			kind = QuadrantTokenKind.QuadrantN;
			return true;
		}

		if (Keyword(rest, "classDef") && (rest.Length == 8 || !StateLexer.IsWordChar(rest[8])))
		{
			_at += 8;
			kind = QuadrantTokenKind.ClassDef;
			return true;
		}

		if (rest.StartsWith("\"`"))
		{
			_at += 2;
			Begin(MarkdownString);
			return true;
		}

		if (rest.StartsWith('"'))
		{
			_at++;
			Begin(StringCondition);
			return true;
		}

		if (rest.StartsWith(":::"))
		{
			_at += 3;
			Begin(ClassNameCondition);
			return true;
		}

		var colon = JsSpaces(rest);
		if (colon < rest.Length && rest[colon] == ':')
		{
			var bracket = colon + 1 + JsSpaces(rest[(colon + 1)..]);
			if (bracket < rest.Length && rest[bracket] == '[')
			{
				_at += bracket + 1 + JsSpaces(rest[(bracket + 1)..]);
				Begin(PointStartCondition);
				kind = QuadrantTokenKind.PointStart;
				return true;
			}
		}

		if (SpacedKeyword(word, "quadrantChart", spaces, QuadrantTokenKind.Quadrant, out kind))
		{
			return true;
		}

		if (rest.IsEmpty)
		{
			kind = QuadrantTokenKind.Eof;
			return true;
		}

		var c = rest[0];
		if (char.IsAsciiLetter(c))
		{
			_at += Letters(rest);
			kind = QuadrantTokenKind.Alpha;
			return true;
		}

		if (c > '\u007f')
		{
			var end = 1;
			while (end < rest.Length && rest[end] > '\u007f')
			{
				end++;
			}

			_at += end;
			kind = QuadrantTokenKind.UnicodeText;
			return true;
		}

		if (char.IsAsciiDigit(c))
		{
			_at += Digits(rest);
			kind = QuadrantTokenKind.Num;
			return true;
		}

		kind = c switch
		{
			':' => QuadrantTokenKind.Colon,
			'+' => QuadrantTokenKind.Plus,
			',' => QuadrantTokenKind.Comma,
			'=' => QuadrantTokenKind.EqualsSign,
			'*' => QuadrantTokenKind.Mult,
			'#' => QuadrantTokenKind.Brkt,
			'_' => QuadrantTokenKind.Underscore,
			'.' => QuadrantTokenKind.Dot,
			'&' => QuadrantTokenKind.Amp,
			'-' => QuadrantTokenKind.Minus,
			';' => QuadrantTokenKind.Semi,
			'!' or '$' or '%' or '\'' or '`' or '?' or '\\' or '/' => QuadrantTokenKind.Punctuation,
			_ when StateLexer.IsSpace(c) => QuadrantTokenKind.Space,
			_ => QuadrantTokenKind.Error,
		};

		if (kind == QuadrantTokenKind.Error)
		{
			kind = QuadrantTokenKind.End;
			return false;
		}

		_at++;
		return true;
	}

	/// <summary><c>[^\n]*</c>, then <c>popState</c>, in the title and single-line accessibility conditions.</summary>
	private Result Line(QuadrantTokenKind kind)
	{
		var start = _at;
		_at += LineLength(Rest);
		Pop();
		return Token(kind, start);
	}

	private Result MultilineRules()
	{
		var rest = Rest;
		if (rest.StartsWith('}'))
		{
			_at++;
			Pop();
			return Skip();
		}

		var start = _at;
		var end = rest.IndexOf('}');
		_at += end < 0 ? rest.Length : end;
		return Token(QuadrantTokenKind.AccDescrMultilineValue, start);
	}

	private Result MarkdownRules()
	{
		var rest = Rest;
		var end = rest.IndexOfAny('`', '"');
		if (end != 0 && rest.Length > 0)
		{
			var start = _at;
			_at += end < 0 ? rest.Length : end;
			return Token(QuadrantTokenKind.MdStr, start);
		}

		if (rest.StartsWith("`\""))
		{
			_at += 2;
			Pop();
			return Skip();
		}

		return Fail();
	}

	private Result StringRules()
	{
		var rest = Rest;
		if (rest.StartsWith('"'))
		{
			_at++;
			Pop();
			return Skip();
		}

		var start = _at;
		var end = rest.IndexOf('"');
		_at += end < 0 ? rest.Length : end;
		return Token(QuadrantTokenKind.Str, start);
	}

	private Result ClassNameRules()
	{
		var rest = Rest;
		var end = 0;
		while (end < rest.Length && StateLexer.IsWordChar(rest[end]))
		{
			end++;
		}

		if (end == 0)
		{
			return Fail();
		}

		var start = _at;
		_at += end;
		Pop();
		return Token(QuadrantTokenKind.ClassName, start);
	}

	private Result PointStartRules()
	{
		var rest = Rest;
		var number = Coordinate(rest);
		if (number > 0)
		{
			var start = _at;
			_at += number;
			Begin(PointXCondition);
			return Token(QuadrantTokenKind.PointX, start);
		}

		var bracket = JsSpaces(rest);
		if (bracket < rest.Length && rest[bracket] == ']')
		{
			_at += bracket + 1;
			SkipSpaces();
			Pop();
			return Skip();
		}

		return Fail();
	}

	private Result PointXRules()
	{
		var rest = Rest;
		var comma = JsSpaces(rest);
		if (comma < rest.Length && rest[comma] == ',')
		{
			_at += comma + 1 + JsSpaces(rest[(comma + 1)..]);
			Pop();
			Begin(PointYCondition);
			return Skip();
		}

		return Fail();
	}

	private Result PointYRules()
	{
		var number = Coordinate(Rest);
		if (number == 0)
		{
			return Fail();
		}

		var start = _at;
		_at += number;
		Pop();
		return Token(QuadrantTokenKind.PointY, start);
	}

	/// <summary>
	/// <c>" "*word" "*</c> when <paramref name="word"/>, the text after <paramref name="spaces"/> spaces, starts with
	/// <paramref name="keyword"/>.
	/// </summary>
	private bool SpacedKeyword(ReadOnlySpan<char> word, string keyword, int spaces, QuadrantTokenKind token, out QuadrantTokenKind kind)
	{
		kind = QuadrantTokenKind.End;
		if (!Keyword(word, keyword))
		{
			return false;
		}

		_at += spaces + keyword.Length;
		SkipSpaces();
		kind = token;
		return true;
	}

	/// <summary>The length of <c>name\s*(mark)\s*</c> at the start of <paramref name="rest"/>, or 0.</summary>
	private static int AccessibilityRule(ReadOnlySpan<char> rest, string name, char mark)
	{
		if (!Keyword(rest, name))
		{
			return 0;
		}

		var at = name.Length + JsSpaces(rest[name.Length..]);
		if (at >= rest.Length || rest[at] != mark)
		{
			return 0;
		}

		return at + 1 + JsSpaces(rest[(at + 1)..]);
	}

	/// <summary>Whether <paramref name="text"/> starts with <paramref name="keyword"/>, ASCII letters in any case.</summary>
	private static bool Keyword(ReadOnlySpan<char> text, string keyword) =>
		text.Length >= keyword.Length && Ascii.EqualsIgnoreCase(text[..keyword.Length], keyword);

	private static int Letters(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && char.IsAsciiLetter(text[end]))
		{
			end++;
		}

		return end;
	}

	/// <summary>The length of the run of <c>\s</c> at the start of <paramref name="text"/>.</summary>
	private static int JsSpaces(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && StateLexer.IsSpace(text[end]))
		{
			end++;
		}

		return end;
	}

	/// <summary>The length of <c>[^\n]*</c> at the start of <paramref name="text"/>.</summary>
	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOf('\n');
		return end < 0 ? text.Length : end;
	}

	/// <summary>What <c>.</c> does not match.</summary>
	private static bool IsLineEnd(char c) => c is '\n' or '\r' or (char)0x2028 or (char)0x2029;

	private void SkipSpaces()
	{
		while (_at < _text.Length && _text[_at] == ' ')
		{
			_at++;
		}
	}

	private void Begin(byte condition) => _conditions.Add(condition);

	private void Pop()
	{
		if (_conditions.Count > 1)
		{
			_conditions.Truncate(_conditions.Count - 1);
		}
	}
}
