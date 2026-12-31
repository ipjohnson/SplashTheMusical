// Upstream grammar: packages/mermaid/src/diagrams/agentflow/parser/agentflow.jison
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>The terminals of <c>agentflow.jison</c>, named as the grammar names them.</summary>
internal enum AgentflowTokenKind : byte
{
	/// <summary>The end of the input, jison's <c>$end</c>.</summary>
	End,

	/// <summary>Where no lexer rule matches. No grammar rule accepts it.</summary>
	Error,
	Eof,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,

	/// <summary>The <c>@{</c> that starts a <c>@{ }</c> block, a <c>SHAPE_DATA</c> with empty text.</summary>
	ShapeDataStart,

	/// <summary>A piece of a <c>@{ }</c> block.</summary>
	ShapeData,

	/// <summary>A piece of a quoted string in a <c>@{ }</c> block, where <c>\n\s*</c> reads as <c>&lt;br/&gt;</c>.</summary>
	ShapeDataString,
	CallbackName,
	CallbackArgs,
	MdStr,
	Str,
	Style,
	Default,
	LinkStyle,
	Interpolate,
	ClassDef,
	Class,
	Href,
	Click,
	Graph,
	Flow,
	Connector,
	Global,
	EndKeyword,
	LinkTarget,
	NoDir,
	Dir,
	DirectionTb,
	DirectionBt,
	DirectionRl,
	DirectionLr,
	DirectionTd,
	LinkId,
	Num,
	Brkt,
	StyleSeparator,
	Colon,
	Amp,
	Semi,
	Comma,
	Mult,
	Link,
	StartLink,
	EdgeText,
	EllipseStart,
	EllipseEnd,
	Text,
	StadiumStart,
	StadiumEnd,
	SubroutineStart,
	SubroutineEnd,
	VertexWithPropsStart,
	TagEnd,
	CylinderStart,
	CylinderEnd,
	DoubleCircleStart,
	DoubleCircleEnd,
	TrapStart,
	TrapEnd,
	InvTrapStart,
	InvTrapEnd,
	TagStart,
	Up,
	Sep,
	Down,
	Comment,
	NodeString,
	Minus,
	UnicodeText,
	Pipe,
	Ps,
	Pe,
	Sqs,
	Sqe,
	DiamondStart,
	DiamondStop,
	NewLine,
	Space,
}

internal readonly struct AgentflowToken(AgentflowTokenKind kind, int start, int length)
{
	public AgentflowTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public int End => Start + Length;
}

/// <summary>
/// The lexer of <c>agentflow.jison</c>, which is <c>flow.jison</c>'s with these changes: the keywords
/// <c>agentflow-beta</c>, <c>flow</c>, <c>connector</c>, <c>global</c> and <c>end</c>; only the links <c>--&gt;</c>,
/// <c>--x</c>, <c>-.-</c> and <c>-- text --&gt;</c>; <c>%%</c> comments as a <c>COMMENT</c> token and inside labels;
/// and <c>\s</c>, one character, as <c>SPACE</c>. jison tries the rules of the current start condition in the order
/// the grammar lists them and takes the first that matches. The states are exclusive: a rule without a condition
/// applies only in <c>INITIAL</c>, and a <c>&lt;*&gt;</c> rule applies in every state.
/// </summary>
/// <remarks>The tokens do not depend on the parser, so the whole input is lexed before parsing starts.</remarks>
internal ref struct AgentflowLexer
{
	private enum State : byte
	{
		Initial,
		String,
		MdString,
		AccTitle,
		AccDescr,
		AccDescrMultiline,
		Dir,
		Text,
		EllipseText,
		TrapText,
		EdgeText,
		Click,
		CallbackName,
		CallbackArgs,
		ShapeData,
		ShapeDataString,
	}

	private readonly ReadOnlySpan<char> _text;
	private PooledList<State> _states;
	private int _position;
	private bool _firstGraph;
	private bool _done;

	// The line the direction rules last looked at, and where "direction" last starts on it, or -1.
	private int _directionLineEnd;
	private int _lastDirection;

	private AgentflowLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_states = new PooledList<State>(8);
		_states.Add(State.Initial);
		_firstGraph = true;
		_directionLineEnd = -1;
	}

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, which ends with <see cref="AgentflowTokenKind.End"/>.
	/// Returns the offset of the first character no rule matches, or -1.
	/// </summary>
	public static int Lex(ReadOnlySpan<char> text, ref PooledList<AgentflowToken> tokens)
	{
		var lexer = new AgentflowLexer(text);
		try
		{
			while (true)
			{
				if (!lexer.Next(out var token))
				{
					return lexer._position;
				}

				tokens.Add(token);
				if (token.Kind == AgentflowTokenKind.End)
				{
					return -1;
				}
			}
		}
		finally
		{
			lexer._states.Dispose();
		}
	}

	private readonly State Current => _states[_states.Count - 1];

	private readonly ReadOnlySpan<char> Rest => _text[_position..];

	private bool Next(out AgentflowToken token)
	{
		while (true)
		{
			if (_done)
			{
				token = new AgentflowToken(AgentflowTokenKind.End, _text.Length, 0);
				return true;
			}

			if (_position >= _text.Length)
			{
				_done = true;
			}

			var start = _position;
			var matched = Current switch
			{
				State.Initial => MatchInitial(out token),
				State.String => MatchString(out token),
				State.MdString => MatchMdString(out token),
				State.AccTitle => MatchLineValue(AgentflowTokenKind.AccTitleValue, out token),
				State.AccDescr => MatchLineValue(AgentflowTokenKind.AccDescrValue, out token),
				State.AccDescrMultiline => MatchAccDescrMultiline(out token),
				State.Dir => MatchDir(out token),
				State.Text => MatchText(out token),
				State.EllipseText => MatchEllipseText(out token),
				State.TrapText => MatchTrapText(out token),
				State.EdgeText => MatchEdgeText(out token),
				State.Click => MatchClick(out token),
				State.CallbackName => MatchCallbackName(out token),
				State.CallbackArgs => MatchCallbackArgs(out token),
				State.ShapeData => MatchShapeData(out token),
				_ => MatchShapeDataString(out token),
			};

			if (!matched)
			{
				if (start >= _text.Length)
				{
					token = new AgentflowToken(AgentflowTokenKind.End, _text.Length, 0);
					return true;
				}

				token = default;
				return false;
			}

			if (token.Kind != AgentflowTokenKind.End)
			{
				return true;
			}
		}
	}

	// A match that changes the state and returns no token reports End, which Next does not return.
	private readonly bool NoToken(out AgentflowToken token)
	{
		token = new AgentflowToken(AgentflowTokenKind.End, _position, 0);
		return true;
	}

	private bool Emit(AgentflowTokenKind kind, int length, out AgentflowToken token)
	{
		token = new AgentflowToken(kind, _position, length);
		_position += length;
		return true;
	}

	private void Push(State state) => _states.Add(state);

	private void Pop()
	{
		if (_states.Count > 1)
		{
			_states.Truncate(_states.Count - 1);
		}
	}

	private bool MatchInitial(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			return Emit(AgentflowTokenKind.Eof, 0, out token);
		}

		int length;
		if ((length = AccStatement(rest, "accTitle", ':')) > 0)
		{
			Push(State.AccTitle);
			return Emit(AgentflowTokenKind.AccTitle, length, out token);
		}

		if ((length = AccStatement(rest, "accDescr", ':')) > 0)
		{
			Push(State.AccDescr);
			return Emit(AgentflowTokenKind.AccDescr, length, out token);
		}

		if ((length = AccStatement(rest, "accDescr", '{')) > 0)
		{
			_position += length;
			Push(State.AccDescrMultiline);
			return NoToken(out token);
		}

		if (rest.StartsWith("@{"))
		{
			Push(State.ShapeData);
			return Emit(AgentflowTokenKind.ShapeDataStart, 2, out token);
		}

		if (rest.StartsWith("call") && (length = SpaceRun(rest, 4)) > 4)
		{
			_position += length;
			Push(State.CallbackName);
			return NoToken(out token);
		}

		if (MatchQuote(rest, out token))
		{
			return true;
		}

		var keyword = rest[0] switch
		{
			's' when Keyword(rest, "style") => AgentflowTokenKind.Style,
			'd' when Keyword(rest, "default") => AgentflowTokenKind.Default,
			'l' when Keyword(rest, "linkStyle") => AgentflowTokenKind.LinkStyle,
			'i' when Keyword(rest, "interpolate") => AgentflowTokenKind.Interpolate,
			'c' when Keyword(rest, "classDef") => AgentflowTokenKind.ClassDef,
			'c' when Keyword(rest, "class") => AgentflowTokenKind.Class,
			_ => AgentflowTokenKind.End,
		};
		if (keyword != AgentflowTokenKind.End)
		{
			return Emit(keyword, KeywordLength(keyword), out token);
		}

		if (rest.StartsWith("href") && rest.Length > 4 && PreambleParser.IsSpace(rest[4]))
		{
			return Emit(AgentflowTokenKind.Href, 5, out token);
		}

		if (rest.StartsWith("click") && (length = SpaceRun(rest, 5)) > 5)
		{
			_position += length;
			Push(State.Click);
			return NoToken(out token);
		}

		if (Keyword(rest, "agentflow-beta"))
		{
			if (_firstGraph)
			{
				_firstGraph = false;
				Push(State.Dir);
			}

			return Emit(AgentflowTokenKind.Graph, "agentflow-beta".Length, out token);
		}

		if (Keyword(rest, "flow"))
		{
			return Emit(AgentflowTokenKind.Flow, "flow".Length, out token);
		}

		if (Keyword(rest, "connector"))
		{
			return Emit(AgentflowTokenKind.Connector, "connector".Length, out token);
		}

		if (Keyword(rest, "global"))
		{
			return Emit(AgentflowTokenKind.Global, HorizontalSpaceRun(rest, "global".Length), out token);
		}

		if (Keyword(rest, "end"))
		{
			return Emit(AgentflowTokenKind.EndKeyword, HorizontalSpaceRun(rest, "end".Length), out token);
		}

		foreach (var target in (ReadOnlySpan<string>)["_self", "_blank", "_parent", "_top"])
		{
			if (Keyword(rest, target))
			{
				return Emit(AgentflowTokenKind.LinkTarget, target.Length, out token);
			}
		}

		if (MatchDirection(out var directionKind, out length))
		{
			return Emit(directionKind, length, out token);
		}

		if ((length = LinkId(rest)) > 0)
		{
			return Emit(AgentflowTokenKind.LinkId, length, out token);
		}

		if (char.IsAsciiDigit(rest[0]))
		{
			length = rest.IndexOfAnyExceptInRange('0', '9');
			return Emit(AgentflowTokenKind.Num, length < 0 ? rest.Length : length, out token);
		}

		switch (rest[0])
		{
			case '#':
				return Emit(AgentflowTokenKind.Brkt, 1, out token);
			case ':':
				return Emit(rest.StartsWith(":::") ? AgentflowTokenKind.StyleSeparator : AgentflowTokenKind.Colon, rest.StartsWith(":::") ? 3 : 1, out token);
			case '&':
				return Emit(AgentflowTokenKind.Amp, 1, out token);
			case ';':
				return Emit(AgentflowTokenKind.Semi, 1, out token);
			case ',':
				return Emit(AgentflowTokenKind.Comma, 1, out token);
			case '*':
				return Emit(AgentflowTokenKind.Mult, 1, out token);
		}

		if ((length = Link(rest)) > 0)
		{
			return Emit(AgentflowTokenKind.Link, length, out token);
		}

		if ((length = StartLink(rest)) > 0)
		{
			Push(State.EdgeText);
			return Emit(AgentflowTokenKind.StartLink, length, out token);
		}

		if ((length = DottedLink(rest)) > 0)
		{
			return Emit(AgentflowTokenKind.Link, length, out token);
		}

		if (rest.StartsWith("(-"))
		{
			Push(State.EllipseText);
			return Emit(AgentflowTokenKind.EllipseStart, 2, out token);
		}

		if (rest.StartsWith("(["))
		{
			return PushText(AgentflowTokenKind.StadiumStart, 2, out token);
		}

		if (rest.StartsWith("[["))
		{
			return PushText(AgentflowTokenKind.SubroutineStart, 2, out token);
		}

		if (rest.StartsWith("[|"))
		{
			return Emit(AgentflowTokenKind.VertexWithPropsStart, 2, out token);
		}

		if (rest[0] == '>')
		{
			return PushText(AgentflowTokenKind.TagEnd, 1, out token);
		}

		if (MatchOpeningBrackets(rest, out token))
		{
			return true;
		}

		switch (rest[0])
		{
			case '<':
				return Emit(AgentflowTokenKind.TagStart, 1, out token);
			case '^':
				return Emit(AgentflowTokenKind.Up, 1, out token);
			case '\\' when rest.Length > 1 && rest[1] == '|':
				return Emit(AgentflowTokenKind.Sep, 2, out token);
			case 'v' when Keyword(rest, "v"):
				return Emit(AgentflowTokenKind.Down, 1, out token);
		}

		if ((length = Comment(rest, leadingSpace: true)) > 0)
		{
			return Emit(AgentflowTokenKind.Comment, length, out token);
		}

		if ((length = NodeString(rest)) > 0)
		{
			return Emit(AgentflowTokenKind.NodeString, length, out token);
		}

		if (rest[0] == '-')
		{
			return Emit(AgentflowTokenKind.Minus, 1, out token);
		}

		if (FlowchartLexer.IsUnicodeText(rest[0]))
		{
			return Emit(AgentflowTokenKind.UnicodeText, 1, out token);
		}

		switch (rest[0])
		{
			case '|':
				return PushText(AgentflowTokenKind.Pipe, 1, out token);
			case '(':
				return PushText(AgentflowTokenKind.Ps, 1, out token);
			case '[':
				return PushText(AgentflowTokenKind.Sqs, 1, out token);
			case '{':
				return PushText(AgentflowTokenKind.DiamondStart, 1, out token);
			case '\n':
				return Emit(AgentflowTokenKind.NewLine, NewLineRun(rest), out token);
		}

		if (PreambleParser.IsSpace(rest[0]))
		{
			return Emit(AgentflowTokenKind.Space, 1, out token);
		}

		token = default;
		return false;
	}

	/// <summary>The <c>&lt;*&gt;</c> rules for a quote: <c>"`</c> starts a Markdown string and <c>"</c> a string.</summary>
	private bool MatchQuote(ReadOnlySpan<char> rest, out AgentflowToken token)
	{
		if (!rest.IsEmpty && rest[0] == '"')
		{
			_position += rest.Length > 1 && rest[1] == '`' ? 2 : 1;
			Push(rest.Length > 1 && rest[1] == '`' ? State.MdString : State.String);
			return NoToken(out token);
		}

		token = default;
		return false;
	}

	/// <summary>The <c>&lt;*&gt;</c> rules that open a bracket shape, in the grammar's order, except <c>|</c>, <c>(</c>, <c>[</c> and <c>{</c>.</summary>
	private bool MatchOpeningBrackets(ReadOnlySpan<char> rest, out AgentflowToken token)
	{
		if (rest.StartsWith("[("))
		{
			return PushText(AgentflowTokenKind.CylinderStart, 2, out token);
		}

		if (rest.StartsWith("((("))
		{
			return PushText(AgentflowTokenKind.DoubleCircleStart, 3, out token);
		}

		if (rest.StartsWith("[/"))
		{
			Push(State.TrapText);
			return Emit(AgentflowTokenKind.TrapStart, 2, out token);
		}

		if (rest.StartsWith("[\\"))
		{
			Push(State.TrapText);
			return Emit(AgentflowTokenKind.InvTrapStart, 2, out token);
		}

		token = default;
		return false;
	}

	/// <summary>
	/// The <c>&lt;*&gt;</c> rules from <c>(-</c> to <c>(((</c>, with the <c>text</c> state's closing rules between them
	/// when <paramref name="text"/> is true.
	/// </summary>
	private bool MatchSharedRules(ReadOnlySpan<char> rest, bool text, out AgentflowToken token)
	{
		if (rest.StartsWith("(-"))
		{
			Push(State.EllipseText);
			return Emit(AgentflowTokenKind.EllipseStart, 2, out token);
		}

		if (text && rest.StartsWith("])"))
		{
			Pop();
			return Emit(AgentflowTokenKind.StadiumEnd, 2, out token);
		}

		if (rest.StartsWith("(["))
		{
			return PushText(AgentflowTokenKind.StadiumStart, 2, out token);
		}

		if (text && rest.StartsWith("]]"))
		{
			Pop();
			return Emit(AgentflowTokenKind.SubroutineEnd, 2, out token);
		}

		if (rest.StartsWith("[["))
		{
			return PushText(AgentflowTokenKind.SubroutineStart, 2, out token);
		}

		if (text && rest.StartsWith(")]"))
		{
			Pop();
			return Emit(AgentflowTokenKind.CylinderEnd, 2, out token);
		}

		if (rest.StartsWith("[("))
		{
			return PushText(AgentflowTokenKind.CylinderStart, 2, out token);
		}

		if (text && rest.StartsWith(")))"))
		{
			Pop();
			return Emit(AgentflowTokenKind.DoubleCircleEnd, 3, out token);
		}

		if (rest.StartsWith("((("))
		{
			return PushText(AgentflowTokenKind.DoubleCircleStart, 3, out token);
		}

		token = default;
		return false;
	}

	/// <summary>The <c>&lt;*&gt;</c> rules after the trapezoid ones: <c>[/</c>, <c>[\</c>, then <c>|</c>, <c>(</c>, <c>[</c> and <c>{</c> with the <c>text</c> state's closing rules between them.</summary>
	private bool MatchLastSharedRules(ReadOnlySpan<char> rest, bool text, out AgentflowToken token)
	{
		if (rest.StartsWith("[/"))
		{
			Push(State.TrapText);
			return Emit(AgentflowTokenKind.TrapStart, 2, out token);
		}

		if (rest.StartsWith("[\\"))
		{
			Push(State.TrapText);
			return Emit(AgentflowTokenKind.InvTrapStart, 2, out token);
		}

		switch (rest[0])
		{
			case '|' when text:
				Pop();
				return Emit(AgentflowTokenKind.Pipe, 1, out token);
			case '|':
				return PushText(AgentflowTokenKind.Pipe, 1, out token);
			case ')' when text:
				Pop();
				return Emit(AgentflowTokenKind.Pe, 1, out token);
			case '(':
				return PushText(AgentflowTokenKind.Ps, 1, out token);
			case ']' when text:
				Pop();
				return Emit(AgentflowTokenKind.Sqe, 1, out token);
			case '[':
				return PushText(AgentflowTokenKind.Sqs, 1, out token);
			case '}' when text:
				Pop();
				return Emit(AgentflowTokenKind.DiamondStop, 1, out token);
			case '{':
				return PushText(AgentflowTokenKind.DiamondStart, 1, out token);
		}

		token = default;
		return false;
	}

	private bool PushText(AgentflowTokenKind kind, int length, out AgentflowToken token)
	{
		Push(State.Text);
		return Emit(kind, length, out token);
	}

	private bool MatchString(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (rest[0] != '"')
		{
			var length = rest.IndexOf('"');
			return Emit(AgentflowTokenKind.Str, length < 0 ? rest.Length : length, out token);
		}

		if (rest.Length > 1 && rest[1] == '`')
		{
			_position += 2;
			Push(State.MdString);
			return NoToken(out token);
		}

		_position++;
		Pop();
		return NoToken(out token);
	}

	private bool MatchMdString(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		var length = rest.IndexOfAny('`', '"');
		if (length != 0)
		{
			return Emit(AgentflowTokenKind.MdStr, length < 0 ? rest.Length : length, out token);
		}

		if (rest.StartsWith("`\""))
		{
			_position += 2;
			Pop();
			return NoToken(out token);
		}

		if (MatchQuote(rest, out token))
		{
			return true;
		}

		token = default;
		return false;
	}

	private bool MatchLineValue(AgentflowTokenKind kind, out AgentflowToken token)
	{
		var length = Rest.IndexOf('\n');
		Pop();
		return Emit(kind, length < 0 ? Rest.Length : length, out token);
	}

	private bool MatchAccDescrMultiline(out AgentflowToken token)
	{
		var rest = Rest;
		if (!rest.IsEmpty && rest[0] == '}')
		{
			_position++;
			Pop();
			return NoToken(out token);
		}

		var length = rest.IndexOf('}');
		return Emit(AgentflowTokenKind.AccDescrMultilineValue, length < 0 ? rest.Length : length, out token);
	}

	/// <summary><c>&lt;dir&gt;</c>: <c>(\r?\n)*\s*\n</c> is <c>NODIR</c>, and a direction after optional space is <c>DIR</c>.</summary>
	private bool MatchDir(out AgentflowToken token)
	{
		var rest = Rest;
		var space = 0;
		var lastBreak = -1;
		while (space < rest.Length && PreambleParser.IsSpace(rest[space]))
		{
			if (rest[space] == '\n')
			{
				lastBreak = space;
			}

			space++;
		}

		if (lastBreak >= 0)
		{
			Pop();
			return Emit(AgentflowTokenKind.NoDir, lastBreak + 1, out token);
		}

		var direction = rest[space..];
		var length = direction switch
		{
			_ when Keyword(direction, "LR") || Keyword(direction, "RL") || Keyword(direction, "TB") || Keyword(direction, "BT") || Keyword(direction, "TD") || Keyword(direction, "BR") => 2,
			['<' or '>' or '^', ..] => 1,
			_ when Keyword(direction, "v") => 1,
			_ => 0,
		};
		if (length > 0)
		{
			Pop();
			return Emit(AgentflowTokenKind.Dir, space + length, out token);
		}

		token = default;
		return false;
	}

	/// <summary><c>&lt;text&gt;</c>: the shared rules, a <c>%%</c> comment, then <c>(?:[^\[\]\(\)\{\}\|\"%]+|%(?!%))+</c>.</summary>
	private bool MatchText(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (MatchQuote(rest, out token) || MatchSharedRules(rest, text: true, out token) || MatchLastSharedRules(rest, text: true, out token))
		{
			return true;
		}

		if (SkipComment(rest))
		{
			return NoToken(out token);
		}

		var length = TextRun(rest, TextStops);
		if (length == 0)
		{
			return false;
		}

		return Emit(AgentflowTokenKind.Text, length, out token);
	}

	/// <summary><c>&lt;ellipseText&gt;</c>: a comment, <c>[-/\)][\)]</c> ends the shape, and any one character but a bracket is <c>TEXT</c>.</summary>
	private bool MatchEllipseText(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (MatchQuote(rest, out token))
		{
			return true;
		}

		if (SkipComment(rest))
		{
			return NoToken(out token);
		}

		if (rest.Length > 1 && rest[0] is '-' or '/' or ')' && rest[1] == ')')
		{
			Pop();
			return Emit(AgentflowTokenKind.EllipseEnd, 2, out token);
		}

		if (rest[0] is not '(' and not ')' and not '[' and not ']' and not '{' and not '}')
		{
			return Emit(AgentflowTokenKind.Text, 1, out token);
		}

		return MatchSharedRules(rest, text: false, out token) || MatchLastSharedRules(rest, text: false, out token);
	}

	/// <summary><c>&lt;trapText&gt;</c>: a comment, the two ends, and <c>TEXT</c> without slashes before <c>]</c> or <c>%%</c>.</summary>
	private bool MatchTrapText(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (MatchQuote(rest, out token) || MatchSharedRules(rest, text: false, out token))
		{
			return true;
		}

		if (SkipComment(rest))
		{
			return NoToken(out token);
		}

		if (rest.Length > 1 && rest[0] is '\\' or '(' or '?' or '=' or ']' or ')' && rest[1] == ']')
		{
			Pop();
			return Emit(AgentflowTokenKind.TrapEnd, 2, out token);
		}

		if (rest.StartsWith("/]"))
		{
			Pop();
			return Emit(AgentflowTokenKind.InvTrapEnd, 2, out token);
		}

		if (rest[0] is '/' or '\\')
		{
			return Emit(AgentflowTokenKind.Text, 1, out token);
		}

		var run = TextRun(rest, TrapTextStops);
		if (run != 0)
		{
			return Emit(AgentflowTokenKind.Text, run, out token);
		}

		return MatchLastSharedRules(rest, text: false, out token);
	}

	/// <summary>
	/// <c>&lt;edgeText&gt;</c>: <c>\s*\-\-+[x&gt;]\s*</c> ends it, and every other character but <c>-</c> before
	/// <c>-</c> is <c>EDGE_TEXT</c>. Consecutive characters make one token, which the grammar would concatenate.
	/// </summary>
	private bool MatchEdgeText(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (MatchQuote(rest, out token))
		{
			return true;
		}

		var link = Link(rest);
		if (link > 0)
		{
			Pop();
			return Emit(AgentflowTokenKind.Link, link, out token);
		}

		var end = 0;
		while (end < rest.Length && rest[end] != '"' && (end == 0 || Link(rest[end..]) == 0))
		{
			if (rest[end] == '-' && end + 1 < rest.Length && rest[end + 1] == '-')
			{
				break;
			}

			end++;
		}

		if (end == 0)
		{
			token = default;
			return false;
		}

		return Emit(AgentflowTokenKind.EdgeText, end, out token);
	}

	private bool MatchClick(out AgentflowToken token)
	{
		var rest = Rest;
		if (!rest.IsEmpty && PreambleParser.IsSpace(rest[0]))
		{
			_position++;
			Pop();
			return NoToken(out token);
		}

		var length = 0;
		while (length < rest.Length && !PreambleParser.IsSpace(rest[length]))
		{
			length++;
		}

		return Emit(AgentflowTokenKind.Click, length, out token);
	}

	private bool MatchCallbackName(out AgentflowToken token)
	{
		var rest = Rest;
		if (!rest.IsEmpty && rest[0] == '(')
		{
			var close = 1;
			while (close < rest.Length && PreambleParser.IsSpace(rest[close]))
			{
				close++;
			}

			Pop();
			if (close < rest.Length && rest[close] == ')')
			{
				_position += close + 1;
				return NoToken(out token);
			}

			_position++;
			Push(State.CallbackArgs);
			return NoToken(out token);
		}

		var length = rest.IndexOf('(');
		return Emit(AgentflowTokenKind.CallbackName, length < 0 ? rest.Length : length, out token);
	}

	private bool MatchCallbackArgs(out AgentflowToken token)
	{
		var rest = Rest;
		if (!rest.IsEmpty && rest[0] == ')')
		{
			_position++;
			Pop();
			return NoToken(out token);
		}

		var length = rest.IndexOf(')');
		return Emit(AgentflowTokenKind.CallbackArgs, length < 0 ? rest.Length : length, out token);
	}

	/// <summary><c>&lt;shapeData&gt;</c>: <c>"</c> starts a string, <c>[^}^"]+</c> is data and <c>}</c> ends the block. <c>^</c> matches no rule.</summary>
	private bool MatchShapeData(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		switch (rest[0])
		{
			case '"':
				Push(State.ShapeDataString);
				return Emit(AgentflowTokenKind.ShapeData, 1, out token);
			case '}':
				_position++;
				Pop();
				return NoToken(out token);
			case '^':
				token = default;
				return false;
		}

		var length = rest.IndexOfAny('}', '^', '"');
		return Emit(AgentflowTokenKind.ShapeData, length < 0 ? rest.Length : length, out token);
	}

	private bool MatchShapeDataString(out AgentflowToken token)
	{
		var rest = Rest;
		if (rest.IsEmpty)
		{
			token = default;
			return false;
		}

		if (rest[0] == '"')
		{
			Pop();
			return Emit(AgentflowTokenKind.ShapeData, 1, out token);
		}

		var length = rest.IndexOf('"');
		return Emit(AgentflowTokenKind.ShapeDataString, length < 0 ? rest.Length : length, out token);
	}

	/// <summary>
	/// <c>.*direction\s+XX[^\n]*</c> for <c>TB</c>, <c>BT</c>, <c>RL</c>, <c>LR</c> and <c>TD</c>, in that order. The rule
	/// matches from the token's start when <c>direction</c> occurs anywhere later on its line.
	/// </summary>
	private bool MatchDirection(out AgentflowTokenKind kind, out int length)
	{
		kind = AgentflowTokenKind.End;
		length = 0;
		if (_position > _directionLineEnd)
		{
			var lineEnd = Rest.IndexOfAny(LineTerminators);
			_directionLineEnd = lineEnd < 0 ? _text.Length : _position + lineEnd;
			var last = _text[_position.._directionLineEnd].LastIndexOf("direction");
			_lastDirection = last < 0 ? -1 : _position + last;
		}

		if (_lastDirection < _position)
		{
			return false;
		}

		ReadOnlySpan<AgentflowTokenKind> kinds = [AgentflowTokenKind.DirectionTb, AgentflowTokenKind.DirectionBt, AgentflowTokenKind.DirectionRl, AgentflowTokenKind.DirectionLr, AgentflowTokenKind.DirectionTd];
		ReadOnlySpan<string> names = ["TB", "BT", "RL", "LR", "TD"];
		var line = _text[_position.._directionLineEnd];
		for (var rule = 0; rule < kinds.Length; rule++)
		{
			for (var at = line.LastIndexOf("direction"); at >= 0; at = line[..at].LastIndexOf("direction"))
			{
				var after = _position + at + "direction".Length;
				var space = after;
				while (space < _text.Length && PreambleParser.IsSpace(_text[space]))
				{
					space++;
				}

				if (space > after && _text[space..].StartsWith(names[rule]))
				{
					var end = _text[space..].IndexOf('\n');
					kind = kinds[rule];
					length = (end < 0 ? _text.Length : space + end) - _position;
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>A <c>"%%"(?!\{)[^\n]*</c> comment inside a label, which the lexer skips.</summary>
	private bool SkipComment(ReadOnlySpan<char> rest)
	{
		var length = Comment(rest, leadingSpace: false);
		if (length == 0)
		{
			return false;
		}

		_position += length;
		return true;
	}

	/// <summary><c>[ \t]*"%%"(?!\{)[^\n]*</c>, or the same without the leading space. 0 when it does not match.</summary>
	private static int Comment(ReadOnlySpan<char> rest, bool leadingSpace)
	{
		var at = leadingSpace ? HorizontalSpaceRun(rest, 0) : 0;
		if (!rest[at..].StartsWith("%%") || (at + 2 < rest.Length && rest[at + 2] == '{'))
		{
			return 0;
		}

		var end = rest[at..].IndexOf('\n');
		return end < 0 ? rest.Length : at + end;
	}

	/// <summary>A run of characters outside <paramref name="stops"/> and <c>%</c>, with a <c>%</c> not before another.</summary>
	private static int TextRun(ReadOnlySpan<char> rest, ReadOnlySpan<char> stops)
	{
		var length = 0;
		while (length < rest.Length)
		{
			var c = rest[length];
			if (c == '%')
			{
				if (length + 1 < rest.Length && rest[length + 1] == '%')
				{
					break;
				}
			}
			else if (stops.Contains(c))
			{
				break;
			}

			length++;
		}

		return length;
	}

	private static int AccStatement(ReadOnlySpan<char> rest, string name, char mark)
	{
		if (!rest.StartsWith(name))
		{
			return 0;
		}

		var at = SpaceRun(rest, name.Length);
		return at < rest.Length && rest[at] == mark ? SpaceRun(rest, at + 1) : 0;
	}

	private static int SpaceRun(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary>The offset after the run of <c>[ \t]</c> from <paramref name="at"/>.</summary>
	private static int HorizontalSpaceRun(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && text[at] is ' ' or '\t')
		{
			at++;
		}

		return at;
	}

	/// <summary>A keyword followed by <c>\b</c>.</summary>
	private static bool Keyword(ReadOnlySpan<char> rest, string keyword) =>
		rest.StartsWith(keyword)
		&& (rest.Length == keyword.Length || !FlowchartText.IsWordChar(rest[keyword.Length]) || !FlowchartText.IsWordChar(keyword[^1]));

	private static int KeywordLength(AgentflowTokenKind kind) => kind switch
	{
		AgentflowTokenKind.Style => "style".Length,
		AgentflowTokenKind.Default => "default".Length,
		AgentflowTokenKind.LinkStyle => "linkStyle".Length,
		AgentflowTokenKind.Interpolate => "interpolate".Length,
		AgentflowTokenKind.ClassDef => "classDef".Length,
		_ => "class".Length,
	};

	/// <summary><c>[^\s\"]+\@(?=[^\{\"])</c>: the longest run that ends with an <c>@</c> before a character other than <c>{</c> and <c>"</c>.</summary>
	private static int LinkId(ReadOnlySpan<char> rest)
	{
		var run = 0;
		while (run < rest.Length && !PreambleParser.IsSpace(rest[run]) && rest[run] != '"')
		{
			run++;
		}

		for (var at = run - 1; at >= 1; at--)
		{
			if (rest[at] == '@' && at + 1 < rest.Length && rest[at + 1] is not '{' and not '"')
			{
				return at + 1;
			}
		}

		return 0;
	}

	/// <summary><c>\s*\-\-+[x&gt;]\s*</c>.</summary>
	private static int Link(ReadOnlySpan<char> rest)
	{
		var at = SpaceRun(rest, 0);
		var end = at;
		while (end < rest.Length && rest[end] == '-')
		{
			end++;
		}

		return end - at >= 2 && end < rest.Length && rest[end] is 'x' or '>' ? SpaceRun(rest, end + 1) : 0;
	}

	/// <summary><c>\s*\-\-\s*</c>.</summary>
	private static int StartLink(ReadOnlySpan<char> rest)
	{
		var at = SpaceRun(rest, 0);
		return at + 1 < rest.Length && rest[at] == '-' && rest[at + 1] == '-' ? SpaceRun(rest, at + 2) : 0;
	}

	/// <summary><c>\s*\-\.+\-\s*</c>.</summary>
	private static int DottedLink(ReadOnlySpan<char> rest)
	{
		var at = SpaceRun(rest, 0);
		if (at >= rest.Length || rest[at] != '-')
		{
			return 0;
		}

		var end = at + 1;
		while (end < rest.Length && rest[end] == '.')
		{
			end++;
		}

		return end > at + 1 && end < rest.Length && rest[end] == '-' ? SpaceRun(rest, end + 1) : 0;
	}

	/// <summary><c>([A-Za-z0-9!"\#$%&amp;'*+\.`?\\_\/]|\-(?=[^\&gt;\-\.])|=(?!=))+</c>.</summary>
	private static int NodeString(ReadOnlySpan<char> rest)
	{
		var length = 0;
		while (length < rest.Length)
		{
			var c = rest[length];
			if (char.IsAsciiLetterOrDigit(c) || NodeStringChars.Contains(c))
			{
				length++;
			}
			else if (c == '-' && length + 1 < rest.Length && rest[length + 1] is not '>' and not '-' and not '.')
			{
				length++;
			}
			else if (c == '=' && (length + 1 >= rest.Length || rest[length + 1] != '='))
			{
				length++;
			}
			else
			{
				break;
			}
		}

		return length;
	}

	private static int NewLineRun(ReadOnlySpan<char> rest)
	{
		var length = rest.IndexOfAnyExcept('\n');
		return length < 0 ? rest.Length : length;
	}

	private static ReadOnlySpan<char> NodeStringChars => "!\"#$%&'*+.`?\\_/";

	private static ReadOnlySpan<char> TextStops => "[](){}|\"";

	private static ReadOnlySpan<char> TrapTextStops => "\\[](){}/";

	private static ReadOnlySpan<char> LineTerminators => "\n\r\u2028\u2029";
}
