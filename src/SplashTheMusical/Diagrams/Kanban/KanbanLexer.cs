// Upstream grammar: packages/mermaid/src/diagrams/kanban/parser/kanban.jison
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>The terminals of <c>kanban.jison</c> that its lexer returns, named as the grammar names them.</summary>
internal enum KanbanTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/>, or at the end of the input in a condition other than the initial one.</summary>
	End,

	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,

	/// <summary><c>EOF</c>, which the rule <c>$</c> returns once at the end of the input.</summary>
	Eof,

	/// <summary><c>SPACELINE</c>: a comment to the end of its line with the space before it, or space up to its last line break.</summary>
	SpaceLine,

	/// <summary><c>NL</c>: a run of line breaks.</summary>
	Newline,
	Kanban,

	/// <summary><c>SPACELIST</c>: a run of space before a node, whose length is the node's level.</summary>
	SpaceList,

	/// <summary><c>ICON</c>: the text between <c>::icon(</c> and <c>)</c>.</summary>
	Icon,

	/// <summary><c>CLASS</c>: the text after <c>:::</c> to the end of the line.</summary>
	Class,

	/// <summary><c>NODE_DSTART</c>: the delimiter before a node's text.</summary>
	NodeStart,

	/// <summary><c>NODE_DESCR</c>: a node's text, without the quotes of a string.</summary>
	NodeDescription,

	/// <summary><c>NODE_DEND</c>: the delimiter after a node's text.</summary>
	NodeEnd,
	NodeId,

	/// <summary>The <c>SHAPE_DATA</c> of <c>@{</c>, whose text is empty.</summary>
	ShapeDataStart,

	/// <summary>A <c>SHAPE_DATA</c> outside a string, or the <c>"</c> around one.</summary>
	ShapeData,

	/// <summary>A <c>SHAPE_DATA</c> inside a string, whose line breaks the rule turns into <c>&lt;br/&gt;</c>.</summary>
	ShapeDataString,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct KanbanToken(KanbanTokenKind kind, int start, int length)
{
	public KanbanTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>kanban.jison</c> at mermaid 12.3.0. The grammar is case-insensitive. jison tries the rules of the
/// current start condition in the order the grammar lists them, takes the first that matches, and adds <c>\b</c> after
/// <c>kanban</c>. Each start condition is a method that checks its rules in that order. Every condition but the initial
/// one is exclusive, so only the initial one has the rule <c>$</c>. jison returns <c>$end</c> when no rule matches the
/// empty rest of the input, which happens at the end of the input in every other condition.
/// </summary>
/// <remarks>
/// <para>The initial condition's rules, in order:</para>
/// <code>
/// @\{                         pushState shapeData, SHAPE_DATA with empty text
/// \s*%%.*                     SPACELINE
/// kanban                      KANBAN
/// :::                         begin CLASS                 (CLASS: .+ popState CLASS; \n popState)
/// ::icon\(                    begin ICON                  (ICON: [^\)]+ ICON; \) popState)
/// [\s]+[\n]                   SPACELINE
/// [\n]+                       NL
/// -\) \(- \)\) \) \(\( \{\{ \( \[    begin NODE, NODE_DSTART
/// [\s]+                       SPACELIST
/// [^\(\[\n\)\{\}@]+           NODE_ID
/// $                           EOF
/// </code>
/// <para>The other conditions:</para>
/// <code>
/// shapeData:    ["] pushState shapeDataStr, SHAPE_DATA; [^}^"]+ SHAPE_DATA; \} popState
/// shapeDataStr: ["] popState, SHAPE_DATA; [^\"]+ SHAPE_DATA with /\n\s*/g replaced by &lt;br/&gt;
/// NODE:         ["][`] begin NSTR2; ["] begin NSTR; [\)]\) [\)] [\]] \}\} \(- -\) \(\( \( popState, NODE_DEND;
///               [^\)\]\(\}]+ NODE_DESCR; .+(?!\(\() NODE_DESCR
/// NSTR2:        [^`"]+ NODE_DESCR; [`]["] popState
/// NSTR:         [^"]+ NODE_DESCR; ["] popState
/// </code>
/// </remarks>
internal ref struct KanbanLexer
{
	private const char LineSeparator = (char)0x2028;
	private const char ParagraphSeparator = (char)0x2029;

	private enum State : byte
	{
		Initial,
		Node,
		String,
		MarkdownString,
		Class,
		Icon,
		ShapeData,
		ShapeDataString,
	}

	private readonly ReadOnlySpan<char> _text;
	private int _position;
	private State _state;

	private KanbanLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>Adds the tokens of <paramref name="text"/> to <paramref name="tokens"/>, ending with <see cref="KanbanTokenKind.End"/> or <see cref="KanbanTokenKind.Error"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<KanbanToken> tokens)
	{
		var lexer = new KanbanLexer(text);
		while (true)
		{
			var token = lexer.Next();
			if (token is not { } found)
			{
				continue;
			}

			tokens.Add(found);
			if (found.Kind is KanbanTokenKind.End or KanbanTokenKind.Error)
			{
				return;
			}

			if (found.Kind == KanbanTokenKind.Eof)
			{
				tokens.Add(new KanbanToken(KanbanTokenKind.End, text.Length, 0));
				return;
			}
		}
	}

	/// <summary>What JavaScript's <c>.</c> does not match.</summary>
	internal static bool IsLineTerminator(char c) => c is '\n' or '\r' or LineSeparator or ParagraphSeparator;

	/// <summary>The next token, or <c>null</c> when a rule matched that returns none.</summary>
	private KanbanToken? Next() => _state switch
	{
		State.Initial => Initial(),
		State.Node => Node(),
		State.String => String(),
		State.MarkdownString => MarkdownString(),
		State.Class => Class(),
		State.Icon => Icon(),
		State.ShapeData => ShapeData(),
		_ => ShapeDataString(),
	};

	private KanbanToken? Initial()
	{
		var p = _position;
		if (p >= _text.Length)
		{
			return Token(KanbanTokenKind.Eof, 0);
		}

		var rest = _text[p..];
		if (rest.StartsWith("@{"))
		{
			_state = State.ShapeData;
			return Token(KanbanTokenKind.ShapeDataStart, 2);
		}

		var space = SpaceRun(rest);
		if (rest[space..].StartsWith("%%"))
		{
			return Token(KanbanTokenKind.SpaceLine, space + 2 + LineLength(rest[(space + 2)..]));
		}

		if (rest.StartsWith("kanban", StringComparison.OrdinalIgnoreCase) && (rest.Length == 6 || !FlowchartText.IsWordChar(rest[6])))
		{
			return Token(KanbanTokenKind.Kanban, 6);
		}

		if (rest.StartsWith(":::"))
		{
			_position += 3;
			_state = State.Class;
			return null;
		}

		if (rest.StartsWith("::icon(", StringComparison.OrdinalIgnoreCase))
		{
			_position += 7;
			_state = State.Icon;
			return null;
		}

		// [\s]+[\n]: the run of space up to its last line break, after at least one space character.
		if (space > 1 && rest[1..space].LastIndexOf('\n') is var lastBreak and >= 0)
		{
			return Token(KanbanTokenKind.SpaceLine, lastBreak + 2);
		}

		if (rest[0] == '\n')
		{
			var end = 1;
			while (end < rest.Length && rest[end] == '\n')
			{
				end++;
			}

			return Token(KanbanTokenKind.Newline, end);
		}

		var start = rest switch
		{
			['-', ')', ..] or ['(', '-', ..] or [')', ')', ..] or ['(', '(', ..] or ['{', '{', ..] => 2,
			[')', ..] or ['(', ..] or ['[', ..] => 1,
			_ => 0,
		};
		if (start > 0)
		{
			_state = State.Node;
			return Token(KanbanTokenKind.NodeStart, start);
		}

		if (space > 0)
		{
			return Token(KanbanTokenKind.SpaceList, space);
		}

		var id = rest.IndexOfAny("([\n){}@");
		return id == 0 ? Token(KanbanTokenKind.Error, 0) : Token(KanbanTokenKind.NodeId, id < 0 ? rest.Length : id);
	}

	private KanbanToken? Node()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		if (rest.StartsWith("\"`"))
		{
			_position += 2;
			_state = State.MarkdownString;
			return null;
		}

		if (rest[0] == '"')
		{
			_position++;
			_state = State.String;
			return null;
		}

		var end = rest switch
		{
			[')', ')', ..] or ['}', '}', ..] or ['(', '-', ..] or ['-', ')', ..] or ['(', '(', ..] => 2,
			[')', ..] or [']', ..] or ['(', ..] => 1,
			_ => 0,
		};
		if (end > 0)
		{
			_state = State.Initial;
			return Token(KanbanTokenKind.NodeEnd, end);
		}

		var text = rest.IndexOfAny(")](}");
		if (text != 0)
		{
			return Token(KanbanTokenKind.NodeDescription, text < 0 ? rest.Length : text);
		}

		// .+(?!\(\()  The run to the end of the line is never followed by ((.
		var line = LineLength(rest);
		return Token(line > 0 ? KanbanTokenKind.NodeDescription : KanbanTokenKind.Error, line);
	}

	private KanbanToken? String()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		if (rest[0] == '"')
		{
			_position++;
			_state = State.Node;
			return null;
		}

		var end = rest.IndexOf('"');
		return Token(KanbanTokenKind.NodeDescription, end < 0 ? rest.Length : end);
	}

	private KanbanToken? MarkdownString()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		var end = rest.IndexOfAny("`\"");
		if (end != 0)
		{
			return Token(KanbanTokenKind.NodeDescription, end < 0 ? rest.Length : end);
		}

		if (rest.StartsWith("`\""))
		{
			_position += 2;
			_state = State.Node;
			return null;
		}

		return Token(KanbanTokenKind.Error, 0);
	}

	private KanbanToken? Class()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		var line = LineLength(rest);
		if (line > 0)
		{
			_state = State.Initial;
			return Token(KanbanTokenKind.Class, line);
		}

		if (rest[0] == '\n')
		{
			_position++;
			_state = State.Initial;
			return null;
		}

		return Token(KanbanTokenKind.Error, 0);
	}

	private KanbanToken? Icon()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		if (rest[0] == ')')
		{
			_position++;
			_state = State.Initial;
			return null;
		}

		var end = rest.IndexOf(')');
		return Token(KanbanTokenKind.Icon, end < 0 ? rest.Length : end);
	}

	private KanbanToken? ShapeData()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		if (rest[0] == '"')
		{
			_state = State.ShapeDataString;
			return Token(KanbanTokenKind.ShapeData, 1);
		}

		if (rest[0] == '}')
		{
			_position++;
			_state = State.Initial;
			return null;
		}

		var end = rest.IndexOfAny("}^\"");
		return end == 0 ? Token(KanbanTokenKind.Error, 0) : Token(KanbanTokenKind.ShapeData, end < 0 ? rest.Length : end);
	}

	private KanbanToken? ShapeDataString()
	{
		var rest = _text[_position..];
		if (rest.IsEmpty)
		{
			return Token(KanbanTokenKind.End, 0);
		}

		if (rest[0] == '"')
		{
			_state = State.ShapeData;
			return Token(KanbanTokenKind.ShapeData, 1);
		}

		var end = rest.IndexOf('"');
		return Token(KanbanTokenKind.ShapeDataString, end < 0 ? rest.Length : end);
	}

	private KanbanToken Token(KanbanTokenKind kind, int length)
	{
		var token = new KanbanToken(kind, _position, length);
		_position += length;
		return token;
	}

	/// <summary>The length of the run of JavaScript's <c>\s</c> at the start of <paramref name="text"/>.</summary>
	private static int SpaceRun(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && PreambleParser.IsSpace(text[end]))
		{
			end++;
		}

		return end;
	}

	/// <summary>The length of what <c>.*</c> matches at the start of <paramref name="text"/>.</summary>
	private static int LineLength(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && !IsLineTerminator(text[end]))
		{
			end++;
		}

		return end;
	}
}
