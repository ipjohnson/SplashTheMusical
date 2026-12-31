// Upstream grammar: packages/mermaid/src/diagrams/mindmap/parser/mindmap.jison
using System.Buffers;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>The terminals of <c>mindmap.jison</c>, named as the grammar names them.</summary>
internal enum MindmapTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/>, or at the end of an exclusive condition.</summary>
	End,

	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,

	/// <summary><c>EOF</c>, which the <c>&lt;&lt;EOF&gt;&gt;</c> rule returns once at the end of the input.</summary>
	Eof,
	Mindmap,

	/// <summary>A comment from space and <c>%%</c> to the end of the line, or space that ends in a line break.</summary>
	SpaceLine,
	Newline,

	/// <summary>Space before a statement. Its length is the statement's level.</summary>
	SpaceList,

	/// <summary>The text of <c>::icon(…)</c>, without the parentheses.</summary>
	Icon,

	/// <summary>The rest of the line after <c>:::</c>.</summary>
	Class,

	/// <summary>An opening bracket. <see cref="MindmapToken.Value"/> is its <see cref="MindmapBracket"/>.</summary>
	NodeStart,
	NodeDescription,

	/// <summary>A closing bracket. <see cref="MindmapToken.Value"/> is 1 for <c>)</c> and 0 for the others.</summary>
	NodeEnd,
	NodeId,
}

/// <summary>The opening brackets of <c>NODE_DSTART</c>, in the order the grammar's rules try them.</summary>
internal enum MindmapBracket : byte
{
	/// <summary><c>-)</c>.</summary>
	MinusClose,

	/// <summary><c>(-</c>.</summary>
	OpenMinus,

	/// <summary><c>))</c>.</summary>
	DoubleClose,

	/// <summary><c>)</c>.</summary>
	Close,

	/// <summary><c>((</c>.</summary>
	DoubleOpen,

	/// <summary><c>{{</c>.</summary>
	Braces,

	/// <summary><c>(</c>.</summary>
	Open,

	/// <summary><c>[</c>.</summary>
	Square,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct MindmapToken(MindmapTokenKind kind, int start, int length, byte value = 0)
{
	public MindmapTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public byte Value { get; } = value;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>mindmap.jison</c> at mermaid 12.3.0. jison tries the rules of the current start condition in the
/// order the grammar lists them, takes the first that matches, and adds <c>\b</c> after a rule that ends in a letter.
/// The grammar is <c>case-insensitive</c>. Each start condition is a method here that checks its rules in that order.
/// Every condition but the first is exclusive, so only the first has the <c>&lt;&lt;EOF&gt;&gt;</c> rule, and the end
/// of the input in another gives <c>$end</c>. The rules of the initial condition:
/// <code>
/// \s*\%\%.*  "mindmap"  ":::"  "::icon("  [\s]+[\n]  [\n]+  "-)"  "(-"  "))"  ")"  "(("  "{{"  "("  "["
/// [\s]+  [^\(\[\n\)\{\}]+  &lt;&lt;EOF&gt;&gt;
/// </code>
/// and of <c>NODE</c>, after a <c>NODE_DSTART</c>:
/// <code>
/// ["][`]  ["]  [\)]\)  [\)]  [\]]  "}}"  "(-"  "-)"  "(("  "("  [^\)\]\(\}]+  .+(?!\(\()
/// </code>
/// </summary>
internal ref struct MindmapLexer
{
	private const byte Initial = 0;
	private const byte NodeCondition = 1;
	private const byte StringCondition = 2;
	private const byte MarkdownCondition = 3;
	private const byte IconCondition = 4;
	private const byte ClassCondition = 5;

	/// <summary>What <c>.</c> does not match.</summary>
	private static readonly SearchValues<char> LineEnds = SearchValues.Create(['\n', '\r', (char)0x2028, (char)0x2029]);

	/// <summary>What ends <c>[^\(\[\n\)\{\}]+</c>.</summary>
	private static readonly SearchValues<char> IdEnds = SearchValues.Create("([\n){}");

	/// <summary>What ends <c>[^\)\]\(\}]+</c>.</summary>
	private static readonly SearchValues<char> DescriptionEnds = SearchValues.Create(")](}");

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private bool _done;

	private MindmapLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(4);
		_conditions.Add(Initial);
	}

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="MindmapTokenKind.End"/>, or
	/// ends them with an <see cref="MindmapTokenKind.Error"/> token and <see cref="MindmapTokenKind.End"/> where lexing
	/// stops.
	/// </summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<MindmapToken> tokens)
	{
		var lexer = new MindmapLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind is MindmapTokenKind.End or MindmapTokenKind.Error)
				{
					if (token.Kind != MindmapTokenKind.End)
					{
						tokens.Add(new MindmapToken(MindmapTokenKind.End, text.Length, 0));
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
	/// The length of the run at the start of <paramref name="text"/> that <c>[^\(\[\n\)\{\}]+</c>, the rule of
	/// <c>NODE_ID</c>, matches.
	/// </summary>
	public static int IdLength(ReadOnlySpan<char> text)
	{
		var end = text.IndexOfAny(IdEnds);
		return end < 0 ? text.Length : end;
	}

	/// <summary>
	/// Whether <paramref name="text"/> is one <c>NODE_DESCR</c> of <c>[^\)\]\(\}]+</c> after an opening bracket, which
	/// <c>NODE</c>'s rules for <c>"</c> do not take first.
	/// </summary>
	public static bool IsBareDescription(ReadOnlySpan<char> text) =>
		!text.IsEmpty && text[0] != '"' && !text.ContainsAny(DescriptionEnds);

	/// <summary>
	/// The rule of the initial condition that matches at the start of <paramref name="text"/> before
	/// <c>NODE_ID</c>, or <see cref="MindmapTokenKind.End"/> when none does. <c>:::</c> and <c>::icon(</c> give
	/// <see cref="MindmapTokenKind.Class"/> and <see cref="MindmapTokenKind.Icon"/>.
	/// </summary>
	public static MindmapTokenKind RuleBeforeId(ReadOnlySpan<char> text)
	{
		if (CommentLength(text) > 0)
		{
			return MindmapTokenKind.SpaceLine;
		}

		if (IsKeyword(text))
		{
			return MindmapTokenKind.Mindmap;
		}

		if (text.StartsWith(":::"))
		{
			return MindmapTokenKind.Class;
		}

		if (StartsWith(text, "::icon("))
		{
			return MindmapTokenKind.Icon;
		}

		if (text.Length > 0 && PreambleParser.IsSpace(text[0]))
		{
			return MindmapTokenKind.SpaceList;
		}

		return StartBracket(text, out _) > 0 ? MindmapTokenKind.NodeStart : MindmapTokenKind.End;
	}

	/// <summary>The length of the opening bracket at the start of <paramref name="text"/>, in the order of the grammar's rules, or 0.</summary>
	public static int StartBracket(ReadOnlySpan<char> text, out MindmapBracket bracket)
	{
		bracket = default;
		if (text.IsEmpty)
		{
			return 0;
		}

		var next = text.Length > 1 ? text[1] : '\0';
		switch (text[0])
		{
			case '-' when next == ')':
				bracket = MindmapBracket.MinusClose;
				return 2;
			case '(' when next == '-':
				bracket = MindmapBracket.OpenMinus;
				return 2;
			case ')' when next == ')':
				bracket = MindmapBracket.DoubleClose;
				return 2;
			case ')':
				bracket = MindmapBracket.Close;
				return 1;
			case '(' when next == '(':
				bracket = MindmapBracket.DoubleOpen;
				return 2;
			case '{' when next == '{':
				bracket = MindmapBracket.Braces;
				return 2;
			case '(':
				bracket = MindmapBracket.Open;
				return 1;
			case '[':
				bracket = MindmapBracket.Square;
				return 1;
			default:
				return 0;
		}
	}

	private readonly byte Condition => _conditions[_conditions.Count - 1];

	private void Push(byte condition) => _conditions.Add(condition);

	// jison's popState leaves the first condition in place.
	private void Pop()
	{
		if (_conditions.Count > 1)
		{
			_conditions.Truncate(_conditions.Count - 1);
		}
	}

	/// <summary>
	/// jison's <c>next</c> and <c>lex</c>: rules whose action returns no token are skipped. At the end of the input the
	/// rules are tried once more, so <c>&lt;&lt;EOF&gt;&gt;</c> fires once, and then the input is over.
	/// </summary>
	private MindmapToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new MindmapToken(MindmapTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var token = Rule(out var matched);
			if (!matched)
			{
				return _at >= _text.Length
					? new MindmapToken(MindmapTokenKind.End, _text.Length, 0)
					: new MindmapToken(MindmapTokenKind.Error, _at, 0);
			}

			if (token.Kind is not MindmapTokenKind.End)
			{
				return token;
			}
		}
	}

	/// <summary>
	/// The first rule of the current condition that matches at the cursor. A rule that returns no token gives
	/// <see cref="MindmapTokenKind.End"/> with <paramref name="matched"/> set. Every rule but <c>&lt;&lt;EOF&gt;&gt;</c>
	/// matches at least one character.
	/// </summary>
	private MindmapToken Rule(out bool matched)
	{
		matched = true;
		var rest = _text[_at..];
		switch (Condition)
		{
			case Initial:
				return InitialRule(rest, out matched);
			case NodeCondition:
				return NodeRule(rest, out matched);
			case StringCondition:
				if (!rest.IsEmpty)
				{
					if (rest[0] == '"')
					{
						Pop();
						return Skip(1);
					}

					return Token(MindmapTokenKind.NodeDescription, NotAny(rest, '"'));
				}

				break;
			case MarkdownCondition:
				if (!rest.IsEmpty)
				{
					if (rest[0] is not ('`' or '"'))
					{
						return Token(MindmapTokenKind.NodeDescription, rest.IndexOfAny('`', '"') is >= 0 and var end ? end : rest.Length);
					}

					if (rest.StartsWith("`\""))
					{
						Pop();
						return Skip(2);
					}
				}

				break;
			case IconCondition:
				if (!rest.IsEmpty)
				{
					if (rest[0] == ')')
					{
						Pop();
						return Skip(1);
					}

					return Token(MindmapTokenKind.Icon, NotAny(rest, ')'));
				}

				break;
			case ClassCondition:
				if (!rest.IsEmpty)
				{
					if (rest.IndexOfAny(LineEnds) is not 0 and var lineEnd)
					{
						Pop();
						return Token(MindmapTokenKind.Class, lineEnd < 0 ? rest.Length : lineEnd);
					}

					if (rest[0] == '\n')
					{
						Pop();
						return Skip(1);
					}
				}

				break;
		}

		matched = false;
		return default;
	}

	private MindmapToken InitialRule(ReadOnlySpan<char> rest, out bool matched)
	{
		matched = true;
		if (rest.IsEmpty)
		{
			return Token(MindmapTokenKind.Eof, 0);
		}

		if (CommentLength(rest) is > 0 and var comment)
		{
			return Token(MindmapTokenKind.SpaceLine, comment);
		}

		if (IsKeyword(rest))
		{
			return Token(MindmapTokenKind.Mindmap, 7);
		}

		if (rest.StartsWith(":::"))
		{
			Push(ClassCondition);
			return Skip(3);
		}

		if (StartsWith(rest, "::icon("))
		{
			Push(IconCondition);
			return Skip(7);
		}

		var space = Spaces(rest);
		if (space > 1 && rest[1..space].LastIndexOf('\n') is >= 0 and var lineBreak)
		{
			return Token(MindmapTokenKind.SpaceLine, lineBreak + 2);
		}

		if (rest[0] == '\n')
		{
			return Token(MindmapTokenKind.Newline, rest.IndexOfAnyExcept('\n') is >= 0 and var newlines ? newlines : rest.Length);
		}

		if (StartBracket(rest, out var bracket) is > 0 and var start)
		{
			Push(NodeCondition);
			return Token(MindmapTokenKind.NodeStart, start, (byte)bracket);
		}

		if (space > 0)
		{
			return Token(MindmapTokenKind.SpaceList, space);
		}

		if (IdLength(rest) is > 0 and var id)
		{
			return Token(MindmapTokenKind.NodeId, id);
		}

		matched = false;
		return default;
	}

	private MindmapToken NodeRule(ReadOnlySpan<char> rest, out bool matched)
	{
		matched = true;
		if (rest.IsEmpty)
		{
			matched = false;
			return default;
		}

		var next = rest.Length > 1 ? rest[1] : '\0';
		switch (rest[0])
		{
			case '"' when next == '`':
				Push(MarkdownCondition);
				return Skip(2);
			case '"':
				Push(StringCondition);
				return Skip(1);
			case ')':
				Pop();
				return next == ')' ? Token(MindmapTokenKind.NodeEnd, 2) : Token(MindmapTokenKind.NodeEnd, 1, 1);
			case ']':
				Pop();
				return Token(MindmapTokenKind.NodeEnd, 1);
			case '}' when next == '}':
				Pop();
				return Token(MindmapTokenKind.NodeEnd, 2);
			case '(':
				Pop();
				return Token(MindmapTokenKind.NodeEnd, next is '-' or '(' ? 2 : 1);
			case '-' when next == ')':
				Pop();
				return Token(MindmapTokenKind.NodeEnd, 2);
			case '}':
				// .+(?!\(\() runs to the end of the line, where no (( can follow.
				return Token(MindmapTokenKind.NodeDescription, rest.IndexOfAny(LineEnds) is >= 0 and var end ? end : rest.Length);
			default:
				return Token(MindmapTokenKind.NodeDescription, rest.IndexOfAny(DescriptionEnds) is >= 0 and var descriptionEnd ? descriptionEnd : rest.Length);
		}
	}

	/// <summary><c>\s*\%\%.*</c>: space, which may cross lines, <c>%%</c> and the rest of the line. Returns the length, or 0.</summary>
	private static int CommentLength(ReadOnlySpan<char> rest)
	{
		var space = Spaces(rest);
		if (!rest[space..].StartsWith("%%"))
		{
			return 0;
		}

		var line = rest[(space + 2)..];
		return space + 2 + (line.IndexOfAny(LineEnds) is >= 0 and var end ? end : line.Length);
	}

	/// <summary><c>mindmap</c> in either case, with the <c>\b</c> jison adds after it.</summary>
	private static bool IsKeyword(ReadOnlySpan<char> rest) =>
		StartsWith(rest, "mindmap") && (rest.Length == 7 || !FlowchartText.IsWordChar(rest[7]));

	private MindmapToken Token(MindmapTokenKind kind, int length, byte value = 0)
	{
		var token = new MindmapToken(kind, _at, length, value);
		_at += length;
		return token;
	}

	private MindmapToken Skip(int length)
	{
		_at += length;
		return default;
	}

	/// <summary>
	/// Whether <paramref name="rest"/> starts with <paramref name="text"/>, its letters in either case. JavaScript's
	/// <c>i</c> flag matches no other letter with an ASCII one.
	/// </summary>
	private static bool StartsWith(ReadOnlySpan<char> rest, string text)
	{
		if (rest.Length < text.Length)
		{
			return false;
		}

		for (var i = 0; i < text.Length; i++)
		{
			var c = rest[i];
			var want = text[i];
			if (c != want && !(char.IsAsciiLetter(want) && char.IsAsciiLetter(c) && (c | 0x20) == (want | 0x20)))
			{
				return false;
			}
		}

		return true;
	}

	private static int NotAny(ReadOnlySpan<char> rest, char stop)
	{
		var at = rest.IndexOf(stop);
		return at < 0 ? rest.Length : at;
	}

	private static int Spaces(ReadOnlySpan<char> rest)
	{
		var at = 0;
		while (at < rest.Length && PreambleParser.IsSpace(rest[at]))
		{
			at++;
		}

		return at;
	}
}
