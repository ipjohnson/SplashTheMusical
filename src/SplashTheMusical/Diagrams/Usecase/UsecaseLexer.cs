// Upstream grammar: packages/mermaid/src/diagrams/usecase/parser/usecase.tokens.ts
// Upstream grammar: packages/mermaid/src/diagrams/usecase/parser/usecase.lexer.ts
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>The token types of <c>usecase.tokens.ts</c>.</summary>
internal enum UsecaseTokenKind : byte
{
	Eof,
	NewLine,
	MarkdownString,
	UnclosedMarkdownString,
	Comment,
	AccDescrBlock,
	AccTitleLine,
	AccDescrLine,
	JsonDeclarationStart,
	Usecase,
	Actor,
	SystemBoundary,
	End,
	Direction,
	Td,
	Tb,
	Bt,
	Lr,
	Rl,
	Note,
	For,
	Json,
	ClassDef,
	Class,
	Style,
	Include,
	Extend,
	True,
	False,
	Generalization,
	DependencyArrow,
	StereotypeStart,
	ClassSeparator,
	ForwardSolid,
	BackwardSolid,
	ForwardCircle,
	BackwardCircle,
	ForwardCross,
	BackwardCross,
	MarkerlessSolid,
	MetadataStart,
	At,
	LeftBrace,
	RightBrace,
	LeftBracket,
	RightBracket,
	LeftParen,
	RightParen,
	Comma,
	Colon,
	HashColor,
	PlainString,
	CssIdentifier,
	Identifier,
	Number,
	CssEscapedComma,
	Dash,
	Dot,
	Percent,
	CssPunctuation,
	LabelPunctuation,
	LabelSymbol,
	JsonObjectLiteral,
	UnclosedJsonObjectLiteral,
	StereotypeEnd,
	StereotypeText,
	UnclosedStereotypeText,
}

/// <summary>A token: its type and its range of the lexed text.</summary>
internal readonly struct UsecaseToken(UsecaseTokenKind kind, int start, int length)
{
	public UsecaseTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int End => Start + Length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);

	/// <summary>The <c>Word</c> category: every keyword and <c>IDENTIFIER</c>.</summary>
	public bool IsWord => Kind is >= UsecaseTokenKind.Usecase and <= UsecaseTokenKind.False or UsecaseTokenKind.Identifier;

	/// <summary>The <c>LABEL_TEXT</c> category, the tokens an unquoted label may hold.</summary>
	public bool IsLabelText => IsWord || Kind is UsecaseTokenKind.Number or UsecaseTokenKind.At or UsecaseTokenKind.Comma
		or UsecaseTokenKind.Colon or UsecaseTokenKind.HashColor or UsecaseTokenKind.CssIdentifier
		or UsecaseTokenKind.CssEscapedComma or UsecaseTokenKind.Dash or UsecaseTokenKind.Dot or UsecaseTokenKind.Percent
		or UsecaseTokenKind.CssPunctuation or UsecaseTokenKind.LabelPunctuation or UsecaseTokenKind.LabelSymbol;

	/// <summary><c>isLabelToken</c> of <c>usecase.parser.ts</c>: label text or a string.</summary>
	public bool IsLabel => IsLabelText || Kind is UsecaseTokenKind.PlainString or UsecaseTokenKind.MarkdownString;
}

/// <summary>
/// The lexer of <c>usecase.tokens.ts</c> at mermaid 12.3.0, a chevrotain lexer with three modes. At each place it
/// tries the patterns of the mode in the order the file lists them and takes the first that matches, not the longest.
/// A keyword gives way to <c>IDENTIFIER</c> when <c>\w+</c> matches more, and <c>IDENTIFIER</c> to <c>NUMBER</c> when
/// the number is longer, which is chevrotain's <c>longer_alt</c>. Spaces and tabs are skipped in the default mode only.
/// <c>json id @</c> before a <c>{</c> enters the <c>jsonBody</c> mode, which reads the balanced object, and <c>&lt;&lt;</c>
/// enters the <c>stereotype</c> mode, which reads to <c>&gt;&gt;</c> on the same line.
/// </summary>
internal ref struct UsecaseLexer
{
	private enum Mode : byte
	{
		Default,
		JsonBody,
		Stereotype,
	}

	private readonly ReadOnlySpan<char> _text;
	private int _at;

	private UsecaseLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with an <see cref="UsecaseTokenKind.Eof"/>
	/// token. Returns the offset of the first character no pattern matches, or -1.
	/// </summary>
	public static int Lex(ReadOnlySpan<char> text, ref PooledList<UsecaseToken> tokens)
	{
		var lexer = new UsecaseLexer(text);
		var mode = Mode.Default;
		// The modes push and pop, but a mode is only entered from the default mode and leaves at its next token.
		while (lexer._at < text.Length)
		{
			if (mode == Mode.Default && text[lexer._at] is ' ' or '\t')
			{
				lexer._at++;
				continue;
			}

			var token = mode switch
			{
				Mode.JsonBody => lexer.JsonBody(),
				Mode.Stereotype => lexer.Stereotype(),
				_ => lexer.Default(),
			};
			if (token.Length == 0)
			{
				return lexer._at;
			}

			tokens.Add(token);
			lexer._at = token.End;
			mode = token.Kind switch
			{
				UsecaseTokenKind.JsonDeclarationStart => Mode.JsonBody,
				UsecaseTokenKind.StereotypeStart => Mode.Stereotype,
				UsecaseTokenKind.JsonObjectLiteral or UsecaseTokenKind.UnclosedJsonObjectLiteral or UsecaseTokenKind.StereotypeEnd
					or UsecaseTokenKind.UnclosedStereotypeText => Mode.Default,
				_ => mode,
			};
		}

		tokens.Add(new UsecaseToken(UsecaseTokenKind.Eof, text.Length, 0));
		return -1;
	}

	/// <summary>JavaScript's <c>\w</c>.</summary>
	public static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

	private readonly UsecaseToken Token(UsecaseTokenKind kind, int length) => new(kind, _at, length);

	private readonly UsecaseToken Default()
	{
		var rest = _text[_at..];
		var c = rest[0];
		if (c == '"' && rest.Length > 1 && rest[1] == '`')
		{
			// MARKDOWN_STRING looks for "`" up to the second-to-last character, and UNCLOSED_MARKDOWN_STRING takes the rest.
			for (var i = 2; i < rest.Length - 1; i++)
			{
				if (rest[i] == '`' && rest[i + 1] == '"')
				{
					return Token(UsecaseTokenKind.MarkdownString, i + 2);
				}
			}

			return Token(UsecaseTokenKind.UnclosedMarkdownString, rest.Length);
		}

		if (c == '%' && rest.Length > 1 && rest[1] == '%' && IsIndentedLineStart())
		{
			var end = rest.IndexOfAny('\n', '\r');
			return Token(UsecaseTokenKind.Comment, end < 0 ? rest.Length : end);
		}

		if (c == '\n')
		{
			return Token(UsecaseTokenKind.NewLine, 1);
		}

		if (c == '\r')
		{
			return Token(UsecaseTokenKind.NewLine, rest.Length > 1 && rest[1] == '\n' ? 2 : 1);
		}

		if (c == 'a' && IsIndentedLineStart() && Accessibility(rest) is { Length: > 0 } accessibility)
		{
			return accessibility;
		}

		if (c == 'j' && JsonDeclaration(rest) is var json and > 0)
		{
			return Token(UsecaseTokenKind.JsonDeclarationStart, json);
		}

		if (Keyword(rest) is var (keyword, keywordLength))
		{
			var word = WordLength(rest);
			return word > keywordLength ? Token(UsecaseTokenKind.Identifier, word) : Token(keyword, keywordLength);
		}

		if (Operator(rest) is { Length: > 0 } op)
		{
			return op;
		}

		if (c == '#' && rest.Length > 1 && char.IsAsciiHexDigit(rest[1]))
		{
			var end = 2;
			while (end < rest.Length && char.IsAsciiHexDigit(rest[end]))
			{
				end++;
			}

			return Token(UsecaseTokenKind.HashColor, end);
		}

		if (c is '"' or '\'')
		{
			var close = rest[1..].IndexOfAny(c, '\n', '\r');
			return close >= 0 && rest[close + 1] == c ? Token(UsecaseTokenKind.PlainString, close + 2) : default;
		}

		if (CssIdentifierLength(rest) is var css and > 0)
		{
			return Token(UsecaseTokenKind.CssIdentifier, css);
		}

		if (IsWordChar(c))
		{
			var word = WordLength(rest);
			var number = NumberLength(rest);
			return number > word ? Token(UsecaseTokenKind.Number, number) : Token(UsecaseTokenKind.Identifier, word);
		}

		if (NumberLength(rest) is var numberLength and > 0)
		{
			return Token(UsecaseTokenKind.Number, numberLength);
		}

		return c switch
		{
			'\\' when rest.Length > 1 && rest[1] == ',' => Token(UsecaseTokenKind.CssEscapedComma, 2),
			'-' => Token(UsecaseTokenKind.Dash, 1),
			'.' => Token(UsecaseTokenKind.Dot, 1),
			'%' => Token(UsecaseTokenKind.Percent, 1),
			'!' or '#' or '$' or '&' or '*' or '+' or '/' or '=' or '?' or '^' or '_' or '|' or '~' => Token(UsecaseTokenKind.CssPunctuation, 1),
			';' or '<' or '>' or '\\' or '`' => Token(UsecaseTokenKind.LabelPunctuation, 1),
			_ when IsLabelSymbol(c) => Token(UsecaseTokenKind.LabelSymbol, SymbolLength(rest)),
			_ => default,
		};
	}

	/// <summary>
	/// <c>isIndentedLineStart</c>: only spaces and tabs between the place and the start of its line.
	/// </summary>
	private readonly bool IsIndentedLineStart()
	{
		for (var i = _at - 1; i >= 0; i--)
		{
			var c = _text[i];
			if (c is '\n' or '\r')
			{
				return true;
			}

			if (c is not ' ' and not '\t')
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><c>ACC_DESCR_BLOCK</c>, <c>ACC_TITLE_LINE</c> and <c>ACC_DESCR_LINE</c>, at the start of a line.</summary>
	private readonly UsecaseToken Accessibility(ReadOnlySpan<char> rest)
	{
		var isTitle = rest.StartsWith("accTitle", StringComparison.Ordinal);
		if (!isTitle && !rest.StartsWith("accDescr", StringComparison.Ordinal))
		{
			return default;
		}

		var at = "accTitle".Length;
		while (at < rest.Length && rest[at] is ' ' or '\t')
		{
			at++;
		}

		if (!isTitle && at < rest.Length && rest[at] == '{')
		{
			var close = rest[(at + 1)..].IndexOf('}');
			if (close >= 0)
			{
				return Token(UsecaseTokenKind.AccDescrBlock, at + 1 + close + 1);
			}
		}

		if (at < rest.Length && rest[at] == ':')
		{
			var end = rest.IndexOfAny('\n', '\r');
			return Token(isTitle ? UsecaseTokenKind.AccTitleLine : UsecaseTokenKind.AccDescrLine, end < 0 ? rest.Length : end);
		}

		return default;
	}

	/// <summary><c>/json[\t ]+\w+[\t ]*@[\t ]*(?={)/</c>: the length, or 0.</summary>
	private static int JsonDeclaration(ReadOnlySpan<char> rest)
	{
		if (!rest.StartsWith("json", StringComparison.Ordinal))
		{
			return 0;
		}

		var at = 4;
		var spaces = Spaces(rest, at);
		if (spaces == at)
		{
			return 0;
		}

		at = spaces;
		var word = at;
		while (at < rest.Length && IsWordChar(rest[at]))
		{
			at++;
		}

		if (at == word)
		{
			return 0;
		}

		at = Spaces(rest, at);
		if (at >= rest.Length || rest[at] != '@')
		{
			return 0;
		}

		at = Spaces(rest, at + 1);
		return at < rest.Length && rest[at] == '{' ? at : 0;
	}

	private static int Spaces(ReadOnlySpan<char> rest, int at)
	{
		while (at < rest.Length && rest[at] is ' ' or '\t')
		{
			at++;
		}

		return at;
	}

	/// <summary>The first keyword of <c>usecase.tokens.ts</c>'s order that starts <paramref name="rest"/>.</summary>
	private static (UsecaseTokenKind Kind, int Length)? Keyword(ReadOnlySpan<char> rest)
	{
		ReadOnlySpan<(string Text, UsecaseTokenKind Kind)> keywords =
		[
			("usecase-beta", UsecaseTokenKind.Usecase),
			("actor", UsecaseTokenKind.Actor),
			("systemBoundary", UsecaseTokenKind.SystemBoundary),
			("end", UsecaseTokenKind.End),
			("direction", UsecaseTokenKind.Direction),
			("TD", UsecaseTokenKind.Td),
			("TB", UsecaseTokenKind.Tb),
			("BT", UsecaseTokenKind.Bt),
			("LR", UsecaseTokenKind.Lr),
			("RL", UsecaseTokenKind.Rl),
			("note", UsecaseTokenKind.Note),
			("for", UsecaseTokenKind.For),
			("json", UsecaseTokenKind.Json),
			("classDef", UsecaseTokenKind.ClassDef),
			("class", UsecaseTokenKind.Class),
			("style", UsecaseTokenKind.Style),
		];
		foreach (var keyword in keywords)
		{
			if (rest.StartsWith(keyword.Text, StringComparison.Ordinal))
			{
				return (keyword.Kind, keyword.Text.Length);
			}
		}

		if (rest.StartsWith("include", StringComparison.OrdinalIgnoreCase))
		{
			return (UsecaseTokenKind.Include, "include".Length);
		}

		if (rest.StartsWith("extend", StringComparison.OrdinalIgnoreCase))
		{
			return (UsecaseTokenKind.Extend, "extend".Length);
		}

		if (rest.StartsWith("true", StringComparison.Ordinal))
		{
			return (UsecaseTokenKind.True, "true".Length);
		}

		if (rest.StartsWith("false", StringComparison.Ordinal))
		{
			return (UsecaseTokenKind.False, "false".Length);
		}

		return null;
	}

	/// <summary>The operators and delimiters, from <c>GENERALIZATION</c> to <c>COLON</c>, in their order.</summary>
	private readonly UsecaseToken Operator(ReadOnlySpan<char> rest)
	{
		var dashes = Dashes(rest, 0);
		if (rest.StartsWith("--|>", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.Generalization, 4);
		}

		if (rest.StartsWith("..>", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.DependencyArrow, 3);
		}

		if (rest.StartsWith("<<", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.StereotypeStart, 2);
		}

		if (rest.StartsWith(":::", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.ClassSeparator, 3);
		}

		if (dashes >= 2 && dashes < rest.Length && rest[dashes] == '>')
		{
			return Token(UsecaseTokenKind.ForwardSolid, dashes + 1);
		}

		if (rest[0] == '<' && Dashes(rest, 1) - 1 >= 2)
		{
			return Token(UsecaseTokenKind.BackwardSolid, Dashes(rest, 1));
		}

		if (rest.StartsWith("--o", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.ForwardCircle, 3);
		}

		if (rest.StartsWith("o--", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.BackwardCircle, 3);
		}

		if (rest.StartsWith("--x", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.ForwardCross, 3);
		}

		if (rest.StartsWith("x--", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.BackwardCross, 3);
		}

		if (dashes >= 2)
		{
			return Token(UsecaseTokenKind.MarkerlessSolid, dashes);
		}

		return rest[0] switch
		{
			'@' => rest.Length > 1 && rest[1] == '{' ? Token(UsecaseTokenKind.MetadataStart, 2) : Token(UsecaseTokenKind.At, 1),
			'{' => Token(UsecaseTokenKind.LeftBrace, 1),
			'}' => Token(UsecaseTokenKind.RightBrace, 1),
			'[' => Token(UsecaseTokenKind.LeftBracket, 1),
			']' => Token(UsecaseTokenKind.RightBracket, 1),
			'(' => Token(UsecaseTokenKind.LeftParen, 1),
			')' => Token(UsecaseTokenKind.RightParen, 1),
			',' => Token(UsecaseTokenKind.Comma, 1),
			':' => Token(UsecaseTokenKind.Colon, 1),
			_ => default,
		};
	}

	/// <summary>The end of the run of <c>-</c> from <paramref name="at"/>.</summary>
	private static int Dashes(ReadOnlySpan<char> rest, int at)
	{
		while (at < rest.Length && rest[at] == '-')
		{
			at++;
		}

		return at;
	}

	/// <summary><c>/[A-Z_a-z]\w*(?:-\w+)+/</c>: the length, or 0. Its <c>--</c> form never matches, because <c>MARKERLESS_SOLID</c> comes first.</summary>
	private static int CssIdentifierLength(ReadOnlySpan<char> rest)
	{
		if (!char.IsAsciiLetter(rest[0]) && rest[0] != '_')
		{
			return 0;
		}

		var at = WordLength(rest);
		var groups = 0;
		while (at + 1 < rest.Length && rest[at] == '-' && IsWordChar(rest[at + 1]))
		{
			at += 1 + WordLength(rest[(at + 1)..]);
			groups++;
		}

		return groups > 0 ? at : 0;
	}

	private static int WordLength(ReadOnlySpan<char> rest)
	{
		var at = 0;
		while (at < rest.Length && IsWordChar(rest[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary><c>/(?:\d+\.\d+|\d+|\.\d+)(?:[A-Za-z]+)?/</c>: the length, or 0.</summary>
	private static int NumberLength(ReadOnlySpan<char> rest)
	{
		var at = 0;
		while (at < rest.Length && char.IsAsciiDigit(rest[at]))
		{
			at++;
		}

		if (at + 1 < rest.Length && rest[at] == '.' && char.IsAsciiDigit(rest[at + 1]))
		{
			at += 2;
			while (at < rest.Length && char.IsAsciiDigit(rest[at]))
			{
				at++;
			}
		}

		if (at == 0)
		{
			return 0;
		}

		while (at < rest.Length && char.IsAsciiLetter(rest[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary><c>/[^\t\n\r !-~]/</c>.</summary>
	private static bool IsLabelSymbol(char c) => c is not '\t' and not '\n' and not '\r' and (< ' ' or > '~');

	private static int SymbolLength(ReadOnlySpan<char> rest)
	{
		var at = 0;
		while (at < rest.Length && IsLabelSymbol(rest[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary>
	/// <c>JSON_OBJECT_LITERAL</c>, the braces balanced outside strings, or <c>UNCLOSED_JSON_OBJECT_LITERAL</c>, the rest of
	/// the text. The declaration's lookahead puts a <c>{</c> here.
	/// </summary>
	private readonly UsecaseToken JsonBody()
	{
		var rest = _text[_at..];
		var depth = 0;
		var quoted = false;
		var escaped = false;
		for (var i = 0; i < rest.Length; i++)
		{
			var c = rest[i];
			if (quoted)
			{
				if (escaped)
				{
					escaped = false;
				}
				else if (c == '\\')
				{
					escaped = true;
				}
				else if (c == '"')
				{
					quoted = false;
				}

				continue;
			}

			if (c == '"')
			{
				quoted = true;
			}
			else if (c == '{')
			{
				depth++;
			}
			else if (c == '}' && --depth == 0)
			{
				return Token(UsecaseTokenKind.JsonObjectLiteral, i + 1);
			}
		}

		return Token(UsecaseTokenKind.UnclosedJsonObjectLiteral, rest.Length);
	}

	/// <summary>
	/// <c>STEREOTYPE_END</c>; <c>STEREOTYPE_TEXT</c>, the text up to the next <c>&gt;&gt;</c> of the line when it is not
	/// blank; or <c>UNCLOSED_STEREOTYPE_TEXT</c>, the rest of the line. A line break here matches nothing.
	/// </summary>
	private readonly UsecaseToken Stereotype()
	{
		var rest = _text[_at..];
		if (rest.StartsWith(">>", StringComparison.Ordinal))
		{
			return Token(UsecaseTokenKind.StereotypeEnd, 2);
		}

		var end = rest.IndexOf(">>", StringComparison.Ordinal);
		if (end >= 0 && rest[..end].IndexOfAny('\n', '\r') < 0 && !IsBlank(rest[..end]))
		{
			return Token(UsecaseTokenKind.StereotypeText, end);
		}

		var lineEnd = rest.IndexOfAny('\n', '\r');
		var length = lineEnd < 0 ? rest.Length : lineEnd;
		return length > 0 ? Token(UsecaseTokenKind.UnclosedStereotypeText, length) : default;
	}

	private static bool IsBlank(ReadOnlySpan<char> text)
	{
		foreach (var c in text)
		{
			if (!PreambleParser.IsSpace(c))
			{
				return false;
			}
		}

		return true;
	}
}
