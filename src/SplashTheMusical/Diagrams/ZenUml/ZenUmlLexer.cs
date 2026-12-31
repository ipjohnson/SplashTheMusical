// Upstream grammar: packages/mermaid-zenuml/src/parser.ts
using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>The tokens of <c>sequenceLexer.g4</c>.</summary>
internal enum ZenUmlTokenKind : byte
{
	EndOfFile,

	// Hidden: WS and CR on the HIDDEN channel, the modifiers on MODIFIER_CHANNEL, COMMENT on COMMENT_CHANNEL.
	Space,
	LineBreak,
	Modifier,
	Comment,

	Title,
	TitleContent,
	TitleEnd,
	Colon,
	EventPayload,
	EventEnd,
	StereotypeOpen,
	StereotypeClose,
	ReturnArrow,
	Arrow,
	Color,
	LeftBracket,
	RightBracket,
	Or,
	And,
	Equal,
	NotEqual,
	Greater,
	Less,
	GreaterEqual,
	LessEqual,
	Plus,
	Minus,
	Multiply,
	Divide,
	Modulo,
	Power,
	Not,
	Semicolon,
	Comma,
	Assign,
	OpenParen,
	CloseParen,
	OpenBrace,
	CloseBrace,
	True,
	False,
	Nil,
	If,
	Else,
	While,
	Return,
	New,
	Par,
	Group,
	Opt,
	Critical,
	Section,
	Ref,
	As,
	Try,
	Catch,
	Finally,
	In,
	Starter,
	AnnotationReturn,
	Annotation,
	Dot,
	Id,
	Int,
	Float,
	Money,
	NumberUnit,
	DigitLeadingName,
	ClosedString,
	UnclosedString,
	Other,
	Divider,
}

/// <summary>A token: its kind and its span in the text the lexer read.</summary>
internal readonly struct ZenUmlToken(ZenUmlTokenKind kind, int start, int length)
{
	public ZenUmlTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int End => Start + Length;

	/// <summary>Whether the parser sees the token: it is on the default channel.</summary>
	public bool IsVisible => Kind is not (ZenUmlTokenKind.Space or ZenUmlTokenKind.LineBreak or ZenUmlTokenKind.Modifier or ZenUmlTokenKind.Comment);
}

/// <summary>
/// The lexer of <c>sequenceLexer.g4</c> in <c>@zenuml/core</c> 3.50.1, the parser <c>@mermaid-js/mermaid-zenuml</c>
/// 1.0.1 hands the text after <c>zenuml</c> to. ANTLR takes the longest match of every rule and, of matches of the same
/// length, the rule the grammar lists first, so a keyword followed by a letter is an <c>ID</c>. The default mode has
/// these rules, in the grammar's order:
/// <code>
/// WS: [ \t]+ -> HIDDEN; CONSTANT: 'const', READONLY, STATIC, AWAIT: 'await' -> MODIFIER_CHANNEL
/// TITLE: 'title' {isTitle()}? -> pushMode(TITLE_MODE); COL: ':' -> pushMode(EVENT)
/// SOPEN: '&lt;&lt;'; SCLOSE: '&gt;&gt;'; RETURN_ARROW: '--&gt;'; ARROW: '-&gt;'; COLOR: '#' HEX+; LBRACKET; RBRACKET
/// OR AND EQ NEQ GT LT GTEQ LTEQ PLUS MINUS MULT DIV MOD POW NOT SCOL COMMA ASSIGN OPAR CPAR OBRACE CBRACE
/// TRUE FALSE NIL IF ELSE WHILE RETURN NEW PAR GROUP OPT CRITICAL SECTION REF AS TRY CATCH FINALLY IN
/// STARTER_LXR: '@Starter' | '@starter'; ANNOTATION_RET: '@Return' | '@return' | '@Reply' | '@reply'
/// ANNOTATION: '@' [a-zA-Z_0-9]*; DOT: '.'; ID: [\p{L}_] [\p{L}\p{Nd}_]*; INT: DIGIT+
/// FLOAT: DIGIT+ '.' DIGIT* | '.' DIGIT+ {!isNameStartAhead()}?; MONEY: '$' (INT | FLOAT)
/// NUMBER_UNIT: (DIGIT+ '.' DIGIT* | '.' DIGIT+ | DIGIT+) KNOWN_UNIT; DIGIT_LEADING_NAME: DIGIT+ [\p{L}] [\p{L}\p{Nd}_]*
/// CSTRING: '"' ('""' | ~["\r\n])* '"'; USTRING: '"' ('""' | ~["\r\n])*; CR: [\r\n] -> HIDDEN
/// COMMENT: '//' ~[\r\n]* -> COMMENT_CHANNEL; OTHER: .; DIVIDER: HWS* '==' ~[\r\n]* {column == 0}?
/// </code>
/// The <c>EVENT</c> mode reads <c>EVENT_PAYLOAD_LXR: ~[\r\n]+</c> and <c>EVENT_END: [\r\n] -> popMode</c>, and the
/// <c>TITLE_MODE</c> reads <c>TITLE_CONTENT</c> and <c>TITLE_END</c> the same way. The input is read in UTF-16 code
/// units, as the ANTLR runtime reads a string.
/// </summary>
internal ref struct ZenUmlLexer
{
	private static readonly string[] Units = BuildUnits();

	private static string[] BuildUnits() =>
	[
		"milliseconds", "millisecond", "ms", "seconds", "second", "secs", "sec", "s", "minutes", "minute", "mins", "min",
		"hours", "hour", "hrs", "hr", "h", "days", "day", "d", "weeks", "week", "w",
		"KiB", "MiB", "GiB", "TiB", "KB", "MB", "GB", "TB", "kb", "mb", "gb", "tb", "B",
		"rem", "em", "px", "mm", "cm", "km", "m", "mg", "kg", "g",
	];

	private readonly ReadOnlySpan<char> _text;
	private int _at;
	private int _lineStart;

	private ZenUmlLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>Adds every token of <paramref name="text"/>, hidden ones too, then <see cref="ZenUmlTokenKind.EndOfFile"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<ZenUmlToken> tokens)
	{
		var lexer = new ZenUmlLexer(text);
		lexer.Run(ref tokens);
	}

	/// <summary>
	/// Whether <paramref name="text"/>, as the whole input after a space, is one <c>ID</c> or <c>DIGIT_LEADING_NAME</c>
	/// token, so a name can be written without quotes.
	/// </summary>
	public static bool IsBareName(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return false;
		}

		var lexer = new ZenUmlLexer(text) { _lineStart = -1 };
		var token = lexer.Next();
		return token.Length == text.Length && token.Kind is ZenUmlTokenKind.Id or ZenUmlTokenKind.DigitLeadingName;
	}

	private void Run(ref PooledList<ZenUmlToken> tokens)
	{
		while (_at < _text.Length)
		{
			var token = Next();
			tokens.Add(token);
			_at = token.End;
			if (token.Kind == ZenUmlTokenKind.Colon)
			{
				RestOfLine(ref tokens, ZenUmlTokenKind.EventPayload, ZenUmlTokenKind.EventEnd);
			}
			else if (token.Kind == ZenUmlTokenKind.Title)
			{
				RestOfLine(ref tokens, ZenUmlTokenKind.TitleContent, ZenUmlTokenKind.TitleEnd);
			}
			else if (token.Kind == ZenUmlTokenKind.LineBreak)
			{
				_lineStart = _at;
			}
		}

		tokens.Add(new ZenUmlToken(ZenUmlTokenKind.EndOfFile, _text.Length, 0));
	}

	/// <summary>The <c>EVENT</c> and <c>TITLE_MODE</c> modes: the rest of the line, then the line break that pops the mode.</summary>
	private void RestOfLine(ref PooledList<ZenUmlToken> tokens, ZenUmlTokenKind content, ZenUmlTokenKind end)
	{
		var stop = _at + LineLength(_text[_at..]);
		if (stop > _at)
		{
			tokens.Add(new ZenUmlToken(content, _at, stop - _at));
			_at = stop;
		}

		if (_at < _text.Length)
		{
			tokens.Add(new ZenUmlToken(end, _at, 1));
			_at++;
			_lineStart = _at;
		}
	}

	/// <summary>
	/// The token at <see cref="_at"/>. Each candidate replaces the best so far only when it is longer, and candidates are
	/// offered in the grammar's order, so a match of the same length keeps the rule listed first.
	/// </summary>
	private readonly ZenUmlToken Next()
	{
		var rest = _text[_at..];
		var c = rest[0];
		var best = new ZenUmlToken(ZenUmlTokenKind.Other, _at, 0);
		switch (c)
		{
			case ' ' or '\t':
				Offer(ref best, ZenUmlTokenKind.Space, Spaces(rest));
				break;
			case '\r' or '\n':
				return new ZenUmlToken(ZenUmlTokenKind.LineBreak, _at, 1);
			case ':':
				return new ZenUmlToken(ZenUmlTokenKind.Colon, _at, 1);
			case '<':
				Offer(ref best, ZenUmlTokenKind.StereotypeOpen, rest.StartsWith("<<") ? 2 : 0);
				Offer(ref best, ZenUmlTokenKind.Less, 1);
				Offer(ref best, ZenUmlTokenKind.LessEqual, rest.StartsWith("<=") ? 2 : 0);
				break;
			case '>':
				Offer(ref best, ZenUmlTokenKind.StereotypeClose, rest.StartsWith(">>") ? 2 : 0);
				Offer(ref best, ZenUmlTokenKind.Greater, 1);
				Offer(ref best, ZenUmlTokenKind.GreaterEqual, rest.StartsWith(">=") ? 2 : 0);
				break;
			case '-':
				Offer(ref best, ZenUmlTokenKind.ReturnArrow, rest.StartsWith("-->") ? 3 : 0);
				Offer(ref best, ZenUmlTokenKind.Arrow, rest.StartsWith("->") ? 2 : 0);
				Offer(ref best, ZenUmlTokenKind.Minus, 1);
				break;
			case '#':
				var hex = HexDigits(rest[1..]);
				Offer(ref best, ZenUmlTokenKind.Color, hex > 0 ? hex + 1 : 0);
				break;
			case '[':
				Offer(ref best, ZenUmlTokenKind.LeftBracket, 1);
				break;
			case ']':
				Offer(ref best, ZenUmlTokenKind.RightBracket, 1);
				break;
			case '|':
				Offer(ref best, ZenUmlTokenKind.Or, rest.StartsWith("||") ? 2 : 0);
				break;
			case '&':
				Offer(ref best, ZenUmlTokenKind.And, rest.StartsWith("&&") ? 2 : 0);
				break;
			case '=':
				Offer(ref best, ZenUmlTokenKind.Equal, rest.StartsWith("==") ? 2 : 0);
				Offer(ref best, ZenUmlTokenKind.Assign, 1);
				break;
			case '!':
				Offer(ref best, ZenUmlTokenKind.NotEqual, rest.StartsWith("!=") ? 2 : 0);
				Offer(ref best, ZenUmlTokenKind.Not, 1);
				break;
			case '+':
				Offer(ref best, ZenUmlTokenKind.Plus, 1);
				break;
			case '*':
				Offer(ref best, ZenUmlTokenKind.Multiply, 1);
				break;
			case '/':
				Offer(ref best, ZenUmlTokenKind.Divide, 1);
				Offer(ref best, ZenUmlTokenKind.Comment, rest.StartsWith("//") ? LineLength(rest) : 0);
				break;
			case '%':
				Offer(ref best, ZenUmlTokenKind.Modulo, 1);
				break;
			case '^':
				Offer(ref best, ZenUmlTokenKind.Power, 1);
				break;
			case ';':
				Offer(ref best, ZenUmlTokenKind.Semicolon, 1);
				break;
			case ',':
				Offer(ref best, ZenUmlTokenKind.Comma, 1);
				break;
			case '(':
				Offer(ref best, ZenUmlTokenKind.OpenParen, 1);
				break;
			case ')':
				Offer(ref best, ZenUmlTokenKind.CloseParen, 1);
				break;
			case '{':
				Offer(ref best, ZenUmlTokenKind.OpenBrace, 1);
				break;
			case '}':
				Offer(ref best, ZenUmlTokenKind.CloseBrace, 1);
				break;
			case '@':
				var annotation = 1 + AnnotationChars(rest[1..]);
				Offer(ref best, AnnotationKind(rest[..annotation]), annotation);
				break;
			case '.':
				Offer(ref best, ZenUmlTokenKind.Dot, 1);
				Number(rest, 0, ref best);
				break;
			case '"':
				String(rest, ref best);
				break;
			case '$':
				var money = Money(rest[1..]);
				Offer(ref best, ZenUmlTokenKind.Money, money > 0 ? money + 1 : 0);
				break;
			default:
				if (char.IsAsciiDigit(c))
				{
					Number(rest, Digits(rest), ref best);
				}
				else if (IsNameStart(c))
				{
					var length = 1 + NameParts(rest[1..]);
					Offer(ref best, Word(rest[..length]), length);
				}

				break;
		}

		Offer(ref best, ZenUmlTokenKind.Other, 1);
		if (_at == _lineStart)
		{
			Offer(ref best, ZenUmlTokenKind.Divider, Divider(rest));
		}

		return best;
	}

	private static void Offer(ref ZenUmlToken best, ZenUmlTokenKind kind, int length)
	{
		if (length > best.Length)
		{
			best = new ZenUmlToken(kind, best.Start, length);
		}
	}

	/// <summary>The kind of a word: a modifier, <c>title</c> where <c>isTitle</c> holds, a keyword, or <c>ID</c>.</summary>
	private readonly ZenUmlTokenKind Word(ReadOnlySpan<char> word) => word switch
	{
		"const" or "readonly" or "static" or "await" => ZenUmlTokenKind.Modifier,
		"title" when IsTitle() => ZenUmlTokenKind.Title,
		"true" => ZenUmlTokenKind.True,
		"false" => ZenUmlTokenKind.False,
		"nil" or "null" => ZenUmlTokenKind.Nil,
		"if" => ZenUmlTokenKind.If,
		"else" => ZenUmlTokenKind.Else,
		"while" or "for" or "foreach" or "forEach" or "loop" => ZenUmlTokenKind.While,
		"return" => ZenUmlTokenKind.Return,
		"new" => ZenUmlTokenKind.New,
		"par" => ZenUmlTokenKind.Par,
		"group" => ZenUmlTokenKind.Group,
		"opt" => ZenUmlTokenKind.Opt,
		"critical" => ZenUmlTokenKind.Critical,
		"section" or "frame" => ZenUmlTokenKind.Section,
		"ref" => ZenUmlTokenKind.Ref,
		"as" => ZenUmlTokenKind.As,
		"try" => ZenUmlTokenKind.Try,
		"catch" => ZenUmlTokenKind.Catch,
		"finally" => ZenUmlTokenKind.Finally,
		"in" => ZenUmlTokenKind.In,
		_ => ZenUmlTokenKind.Id,
	};

	/// <summary>
	/// <c>isTitle</c>: the text before <c>title</c> is space once its <c>//</c> comments are taken out, and the first
	/// character after the spaces and tabs that follow it is not <c>.</c>, <c>=</c> or <c>(</c>.
	/// </summary>
	private readonly bool IsTitle()
	{
		var at = 0;
		while (at < _at)
		{
			if (_text[at..].StartsWith("//"))
			{
				var end = _text[at.._at].IndexOf('\n');
				if (end < 0)
				{
					return false;
				}

				at += end + 1;
			}
			else if (PreambleParser.IsSpace(_text[at]))
			{
				at++;
			}
			else
			{
				return false;
			}
		}

		var next = _at + "title".Length;
		while (next < _text.Length && _text[next] is ' ' or '\t')
		{
			next++;
		}

		return next >= _text.Length || _text[next] is not ('.' or '=' or '(');
	}

	private static ZenUmlTokenKind AnnotationKind(ReadOnlySpan<char> text) => text switch
	{
		"@Starter" or "@starter" => ZenUmlTokenKind.Starter,
		"@Return" or "@return" or "@Reply" or "@reply" => ZenUmlTokenKind.AnnotationReturn,
		_ => ZenUmlTokenKind.Annotation,
	};

	/// <summary>
	/// <c>INT</c>, <c>FLOAT</c>, <c>NUMBER_UNIT</c> and <c>DIGIT_LEADING_NAME</c> at the first of <paramref name="digits"/>
	/// digits, or <c>FLOAT</c> and <c>NUMBER_UNIT</c> at a <c>.</c> when <paramref name="digits"/> is 0.
	/// </summary>
	private static void Number(ReadOnlySpan<char> rest, int digits, ref ZenUmlToken best)
	{
		if (digits > 0)
		{
			Offer(ref best, ZenUmlTokenKind.Int, digits);
			var fraction = digits < rest.Length && rest[digits] == '.' ? digits + 1 + Digits(rest[(digits + 1)..]) : 0;
			Offer(ref best, ZenUmlTokenKind.Float, fraction);
			Unit(rest, digits, ref best);
			if (fraction > 0)
			{
				Unit(rest, fraction, ref best);
			}

			if (digits < rest.Length && IsLetter(rest[digits]))
			{
				Offer(ref best, ZenUmlTokenKind.DigitLeadingName, digits + 1 + NameParts(rest[(digits + 1)..]));
			}

			return;
		}

		var after = 1 + Digits(rest[1..]);
		if (after > 1)
		{
			Offer(ref best, ZenUmlTokenKind.Float, PredicatedFraction(rest, after));
			Unit(rest, after, ref best);
		}
	}

	/// <summary>
	/// The end of <c>'.' DIGIT+ {!isNameStartAhead()}?</c>, whose predicate is checked after each digit, so it is the
	/// longest run of digits that no letter or <c>_</c> follows, or 0.
	/// </summary>
	private static int PredicatedFraction(ReadOnlySpan<char> rest, int after)
	{
		for (var end = after; end > 1; end--)
		{
			if (end >= rest.Length || !IsNameStart(rest[end]))
			{
				return end;
			}
		}

		return 0;
	}

	/// <summary><c>KNOWN_UNIT</c> after a number of <paramref name="at"/> characters.</summary>
	private static void Unit(ReadOnlySpan<char> rest, int at, ref ZenUmlToken best)
	{
		foreach (var unit in Units)
		{
			if (rest[at..].StartsWith(unit, StringComparison.Ordinal))
			{
				Offer(ref best, ZenUmlTokenKind.NumberUnit, at + unit.Length);
			}
		}
	}

	/// <summary>The length of <c>INT | FLOAT</c> after <c>$</c>, or 0.</summary>
	private static int Money(ReadOnlySpan<char> rest)
	{
		var digits = Digits(rest);
		if (digits > 0)
		{
			return digits < rest.Length && rest[digits] == '.' ? digits + 1 + Digits(rest[(digits + 1)..]) : digits;
		}

		return rest.Length > 1 && rest[0] == '.' ? PredicatedFraction(rest, 1 + Digits(rest[1..])) : 0;
	}

	/// <summary>
	/// <c>CSTRING</c> and <c>USTRING</c>. <c>""</c> is one character of either, so the string runs on over pairs of
	/// quotes, and each quote it meets could close a <c>CSTRING</c>. The longer match wins, and <c>CSTRING</c> a tie.
	/// </summary>
	private static void String(ReadOnlySpan<char> rest, ref ZenUmlToken best)
	{
		var closed = 0;
		var at = 1;
		while (at < rest.Length && rest[at] is not ('\r' or '\n'))
		{
			if (rest[at] == '"')
			{
				closed = at + 1;
				if (at + 1 < rest.Length && rest[at + 1] == '"')
				{
					at += 2;
					continue;
				}

				break;
			}

			at++;
		}

		Offer(ref best, ZenUmlTokenKind.ClosedString, closed);
		Offer(ref best, ZenUmlTokenKind.UnclosedString, at);
	}

	/// <summary>The length of <c>DIVIDER</c> at the start of a line, or 0.</summary>
	private static int Divider(ReadOnlySpan<char> rest)
	{
		var space = Spaces(rest);
		return rest[space..].StartsWith("==") ? space + LineLength(rest[space..]) : 0;
	}

	private static int LineLength(ReadOnlySpan<char> rest)
	{
		var end = rest.IndexOfAny('\r', '\n');
		return end < 0 ? rest.Length : end;
	}

	private static int Spaces(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && text[at] is ' ' or '\t')
		{
			at++;
		}

		return at;
	}

	private static int Digits(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && char.IsAsciiDigit(text[at]))
		{
			at++;
		}

		return at;
	}

	private static int HexDigits(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && char.IsAsciiHexDigit(text[at]))
		{
			at++;
		}

		return at;
	}

	private static int AnnotationChars(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && (char.IsAsciiLetterOrDigit(text[at]) || text[at] == '_'))
		{
			at++;
		}

		return at;
	}

	private static int NameParts(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && IsNamePart(text[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary><c>\p{L}</c>.</summary>
	private static bool IsLetter(char c) => char.GetUnicodeCategory(c) is UnicodeCategory.UppercaseLetter
		or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter or UnicodeCategory.ModifierLetter
		or UnicodeCategory.OtherLetter;

	/// <summary><c>[\p{L}_]</c>.</summary>
	internal static bool IsNameStart(char c) => c == '_' || IsLetter(c);

	/// <summary><c>[\p{L}\p{Nd}_]</c>.</summary>
	internal static bool IsNamePart(char c) => IsNameStart(c) || char.GetUnicodeCategory(c) == UnicodeCategory.DecimalDigitNumber;
}
