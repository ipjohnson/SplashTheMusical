// Upstream grammar: packages/mermaid-zenuml/src/parser.ts
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.ZenUml.ZenUmlTokenKind;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The parser of <c>sequenceParser.g4</c> in <c>@zenuml/core</c> 3.50.1. The parser of
/// <c>packages/mermaid-zenuml/src/parser.ts</c> is empty, so mermaid.js accepts a ZenUML source unless the renderer
/// throws, and <c>@zenuml/core</c>'s ANTLR parser recovers from what its grammar does not match. This parser refuses
/// only a sender, receiver or starter of <c>""</c>, on which <c>Participants.Add</c> throws. It reads the tokens of
/// <see cref="ZenUmlLexer"/> on the default channel by recursive descent over:
/// <code>
/// prog: title? EOF | title? head EOF | title? head? block EOF
/// title: TITLE TITLE_CONTENT? TITLE_END?
/// head: (group | participant)+ | (group | participant)* starterExp
/// group: GROUP name? (OBRACE participant* CBRACE?)?
/// starterExp: STARTER_LXR (OPAR starter? CPAR)? | ANNOTATION
/// participant: participantType? stereotype? emoji? name width? label? COLOR? | stereotype | participantType
/// stereotype: SOPEN name SCLOSE | SOPEN name GT? | (LT | SOPEN) (GT | SCLOSE)?
/// label: AS name?; emoji: LBRACKET name RBRACKET; name: ID | DIGIT_LEADING_NAME | CSTRING | USTRING
/// stat: alt | par | opt | critical | section | ref | loop | creation | message | asyncMessage EVENT_END? | ret
///     | divider | tcf
/// par, opt, critical: KEYWORD parExpr? braceBlock | KEYWORD
/// section: SECTION (OPAR atom? CPAR)? braceBlock | braceBlock | SECTION
/// creation: creationBody (SCOL | braceBlock)?; creationBody: assignment? NEW (construct (OPAR parameters? CPAR)?)?
/// ref: REF OPAR name (COMMA name*)* CPAR SCOL?
/// message: messageBody (SCOL | braceBlock)?
/// messageBody: assignment (fromTo func? | func)? | fromTo func? | func; fromTo: (from ARROW)? to DOT
/// func: signature (DOT signature)*; signature: methodName invocation?; invocation: OPAR parameters? CPAR
/// assignment: type? assignee ASSIGN
/// asyncMessage: (from ARROW)? to COL content? | from (MINUS | ARROW) to?
/// ret: RETURN expr? SCOL? | ANNOTATION_RET asyncMessage EVENT_END? | returnAsyncMessage EVENT_END?
/// returnAsyncMessage: from RETURN_ARROW to COL content? | from RETURN_ARROW to?
/// tcf: TRY braceBlock (CATCH invocation? braceBlock)* (FINALLY braceBlock)?
/// alt: IF parExpr braceBlock? (ELSE IF parExpr braceBlock?)* (ELSE braceBlock?)?
/// loop: WHILE parExpr? braceBlock?; parExpr: OPAR condition? CPAR?; braceBlock: OBRACE block? CBRACE
/// </code>
/// ANTLR's adaptive prediction takes the first alternative that can parse the rest of the input. The parser decides
/// on a few tokens of lookahead instead: a name in the head is a participant unless the token after it can only
/// continue a statement, and an <c>assignment</c> is <c>type? assignee =</c>. A parameter list, a condition and an
/// expression are read only to find where they end, and kept as written. A token no statement starts with is skipped,
/// as ANTLR's single token deletion skips it. Before the decision of <c>prog</c>, ANTLR's <c>sync</c> deletes a first
/// token <c>prog</c> cannot start with when the second can, and otherwise <c>prog</c>'s recovery consumes the whole
/// input, as it does when the decision's prediction fails. The document is then empty.
/// <para>
/// A <c>{</c> that is never closed ends the input inside a <c>braceBlock</c>, where every alternative needs a
/// <c>}</c>. An optional <c>braceBlock</c> whose <c>{</c> is never closed fails in both alternatives at the end, and
/// ANTLR takes the one that leaves the rule, so the <c>{</c> starts a <c>section</c>. Inside such a block, a decision
/// whose alternatives stay open to the end fails with no alternative: <c>messageBody</c> for <c>to . func</c>, the
/// <c>(fromTo func? | func)?</c> after an assignment, <c>stat</c> for <c>from -&gt; to .</c> and <c>else if</c>.
/// <see cref="Recover"/> then follows ANTLR's <c>DefaultErrorStrategy.recover</c>. The shapes come from
/// <c>@zenuml/core</c>'s parser trees, since the parser does not run ANTLR's prediction.
/// </para>
/// </summary>
internal ref struct ZenUmlParser
{
	/// <summary>The words of every type, with a <c>@note</c> above a participant, a group and a statement.</summary>
	public static AnnotationWords Words { get; } = new("A ZenUML diagram", ["a statement"], []);

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<ZenUmlToken> _all;
	private PooledInts _visible;
	private readonly ZenUmlDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private int _depth;
	private ZenUmlToken? _emptyName;

	/// <summary>The positions in <see cref="_visible"/> of the <c>{</c> tokens that no <c>}</c> closes, in order.</summary>
	private PooledInts _unclosed;

	/// <summary>ANTLR's <c>lastErrorIndex</c> and <c>lastErrorStates</c>, which a matched token clears.</summary>
	private int _errorAt;
	private Decision _errorDecisions;

	private PooledStringTable _names;
	private PooledChars _scratch;
	private PooledList<ZenUmlStatement> _statements;
	private PooledList<ZenUmlBranch> _branches;
	private PooledList<ZenUmlParticipant> _participants;
	private PooledList<ZenUmlDeclaration> _declarations;
	private AnnotationReader _annotations;

	// What the keyword and the space before it take of the prepared text, whose offsets the annotations are found by.
	private readonly int _textStart;

	// The annotations above a token that the recovery skips, which the next statement gets.
	private IReadOnlyList<MermaidAnnotation> _skipped;

	/// <param name="source">The whole source.</param>
	/// <param name="prepared">What <see cref="FlowchartText.Prepare"/> made of it, which ends with <paramref name="text"/>.</param>
	private ZenUmlParser(ReadOnlySpan<char> source, ReadOnlySpan<char> prepared, ReadOnlySpan<char> text, ReadOnlySpan<ZenUmlToken> all, DiagramParseContext context, ZenUmlDocument document)
	{
		_text = text;
		_all = all;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_visible = new PooledInts(all.Length);
		_unclosed = new PooledInts(4);
		_errorAt = -1;
		_annotations = new AnnotationReader(source, prepared, context, Words);
		_textStart = prepared.Length - text.Length;
		_skipped = [];
		for (var i = 0; i < all.Length; i++)
		{
			if (all[i].IsVisible)
			{
				if (all[i].Kind == Kind.OpenBrace)
				{
					_unclosed.Add(_visible.Count);
				}
				else if (all[i].Kind == Kind.CloseBrace && _unclosed.Count > 0)
				{
					_unclosed.Truncate(_unclosed.Count - 1);
				}

				_visible.Add(i);
			}
		}
	}

	/// <summary>The document, or <c>null</c> with an error where a sender, receiver or starter is <c>""</c>.</summary>
	public static ZenUmlDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<ZenUmlToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var zen = AfterKeyword(text.AsSpan());
			ZenUmlLexer.Lex(zen, ref tokens);
			var document = new ZenUmlDocument();
			var parser = new ZenUmlParser(source, text.AsSpan(), zen, tokens.AsSpan(), context, document);
			try
			{
				parser._annotations.ReadPreamble();
				parser.ParseProg();
				if (parser._emptyName is { } empty)
				{
					var at = text.AsSpan().Length - zen.Length + empty.Start;
					var (line, column) = TextPosition.Of(text.AsSpan(), at);
					var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
					context.AddError("Participant name is required", line + bodyLine - 1, column, DiagramParseContext.TokenLength(text.AsSpan(), at, empty.Length));
					return null;
				}

				parser._annotations.Finish(document);
				foreach (var annotation in parser._skipped)
				{
					AnnotationReader.RefuseWord(context, annotation, $"'@{annotation.Word}' has no statement under it.");
				}
			}
			finally
			{
				parser.Dispose();
			}

			return document;
		}
		finally
		{
			text.Dispose();
			tokens.Dispose();
		}
	}

	/// <summary>The text the renderer parses: <c>text.replace(/^\s*zenuml/, "")</c>.</summary>
	private static ReadOnlySpan<char> AfterKeyword(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		return text[at..].StartsWith("zenuml", StringComparison.Ordinal) ? text[(at + "zenuml".Length)..] : text;
	}

	private void Dispose()
	{
		_visible.Dispose();
		_unclosed.Dispose();
		_names.Dispose();
		_scratch.Dispose();
		_statements.Dispose();
		_branches.Dispose();
		_participants.Dispose();
		_declarations.Dispose();
		_annotations.Dispose();
	}

	/// <summary>The annotations above the next token.</summary>
	private IReadOnlyList<MermaidAnnotation> Above(int place) => _annotations.Above(_textStart + TokenAt(0).Start, place);

	/// <summary><paramref name="above"/>, and the annotations on lines inside the statement up to the last token that was taken.</summary>
	private IReadOnlyList<MermaidAnnotation> Through(IReadOnlyList<MermaidAnnotation> above) =>
		_at > 0 ? _annotations.Through(above, _textStart + _all[_visible[_at - 1]].Start, AnnotationWords.FirstStatement) : above;

	private readonly ZenUmlToken TokenAt(int offset) => _all[_visible[Math.Min(_at + offset, _visible.Count - 1)]];

	private readonly Kind Peek => TokenAt(0).Kind;

	private readonly Kind PeekAt(int offset) => TokenAt(offset).Kind;

	private ZenUmlToken Take()
	{
		var token = TokenAt(0);
		if (token.Kind is Kind.CloseBrace or Kind.Else or Kind.Catch or Kind.Finally)
		{
			_annotations.End(_textStart + token.Start);
		}

		if (token.Kind != Kind.EndOfFile)
		{
			_at++;
		}

		return token;
	}

	private void ParseProg()
	{
		if (!StartsProg(Peek))
		{
			if (!StartsProg(PeekAt(1)))
			{
				return;
			}

			Take();
		}

		if (!Predicts())
		{
			return;
		}

		if (Peek == Kind.Title)
		{
			_ = Above(AnnotationWords.Setting);
			Take();
			_document.DiagramTitle = Peek == Kind.TitleContent ? Raw(ZenUmlText.Trim(Slice(Take()))) : "";
			if (Peek == Kind.TitleEnd)
			{
				Take();
			}
		}

		ParseHead();
		while (Peek != Kind.EndOfFile)
		{
			if (ParseStatement() is { } statement)
			{
				_statements.Add(statement);
			}
		}

		_document.Declarations.AddRange(_declarations.AsSpan());
		_document.Statements.AddRange(_statements.AsSpan());
	}

	/// <summary>
	/// Whether the adaptive prediction of <c>prog</c> picks an alternative. Alternatives 2 and 3 stay open while the
	/// tokens after the title can be a <c>head</c>, so prediction ends at the first token no <c>head</c> holds. That
	/// token picks alternative 3 when it starts a <c>stat</c> after a whole head, or continues a statement that the
	/// name before it starts, and ends the input when the head is whole. Otherwise prediction fails, and the recovery
	/// of <c>prog</c> consumes the input, title included.
	/// </summary>
	private readonly bool Predicts()
	{
		var at = 0;
		if (PeekAt(at) == Kind.Title)
		{
			at++;
			if (PeekAt(at) == Kind.TitleContent)
			{
				at++;
			}

			if (PeekAt(at) == Kind.TitleEnd)
			{
				at++;
			}
		}

		var states = HeadState.Boundary;
		var inGroup = false;
		var nameStarts = false;
		while (HeadStep(states, PeekAt(at), ref inGroup) is not HeadState.None and var next)
		{
			nameStarts = IsName(PeekAt(at)) && (states & ~(HeadState.EmojiOpen | HeadState.StarterOpen)) != 0;
			states = next;
			at++;
		}

		var kind = PeekAt(at);
		var whole = (states & ~HeadState.Incomplete) != 0;
		if (kind == Kind.EndOfFile || StartsStatement(kind))
		{
			return whole;
		}

		return nameStarts && kind is Kind.Dot or Kind.OpenParen or Kind.Assign or Kind.Comma or Kind.Arrow or Kind.Minus
			or Kind.Colon or Kind.ReturnArrow or Kind.Semicolon;
	}

	/// <summary>
	/// The states of a <c>head</c> after <paramref name="kind"/>, from any of <paramref name="states"/>, or
	/// <see cref="HeadState.None"/> when no <c>head</c> holds it there.
	/// </summary>
	private static HeadState HeadStep(HeadState states, Kind kind, ref bool inGroup)
	{
		var next = HeadState.None;
		if ((states & HeadState.Name) != 0)
		{
			next |= kind switch
			{
				Kind.Int => HeadState.Width,
				Kind.As => HeadState.As,
				_ => HeadState.None,
			};
		}

		if ((states & HeadState.Width) != 0 && kind == Kind.As)
		{
			next |= HeadState.As;
		}

		if ((states & (HeadState.Name | HeadState.Width | HeadState.As | HeadState.Label)) != 0 && kind == Kind.Color)
		{
			next |= HeadState.Boundary;
		}

		if ((states & HeadState.As) != 0 && IsName(kind))
		{
			next |= HeadState.Label;
		}

		if ((states & HeadState.StereotypeOpen) != 0 && IsName(kind))
		{
			next |= HeadState.StereotypeName;
		}

		if ((states & (HeadState.StereotypeOpen | HeadState.StereotypeName | HeadState.Less)) != 0 && kind is Kind.Greater or Kind.StereotypeClose)
		{
			next |= HeadState.Boundary;
		}

		if ((states & HeadState.EmojiOpen) != 0 && IsName(kind))
		{
			next |= HeadState.EmojiName;
		}

		if ((states & HeadState.EmojiName) != 0 && kind == Kind.RightBracket)
		{
			next |= HeadState.EmojiClose;
		}

		if ((states & HeadState.EmojiClose) != 0 && IsName(kind))
		{
			next |= HeadState.Name;
		}

		if ((states & HeadState.Group) != 0 && IsName(kind))
		{
			next |= HeadState.GroupName;
		}

		var opensGroup = (states & (HeadState.Group | HeadState.GroupName)) != 0 && kind == Kind.OpenBrace;
		var closesGroup = inGroup && (states & ~HeadState.Incomplete & ~HeadState.Starter & ~HeadState.Ended) != 0 && kind == Kind.CloseBrace;
		if (opensGroup || closesGroup)
		{
			next |= HeadState.Boundary;
		}

		if ((states & HeadState.Starter) != 0 && kind == Kind.OpenParen)
		{
			next |= HeadState.StarterOpen;
		}

		if ((states & HeadState.StarterOpen) != 0 && IsName(kind))
		{
			next |= HeadState.StarterName;
		}

		if ((states & (HeadState.StarterOpen | HeadState.StarterName)) != 0 && kind == Kind.CloseParen)
		{
			next |= HeadState.Ended;
		}

		// Every state that ends a participant or a group can start the next one.
		if ((states & HeadState.Boundaries) != 0)
		{
			next |= kind switch
			{
				Kind.Group => HeadState.Group,
				Kind.Starter => HeadState.Starter,
				Kind.Annotation => HeadState.Boundary,
				Kind.StereotypeOpen => HeadState.StereotypeOpen,
				Kind.Less => HeadState.Less,
				Kind.LeftBracket => HeadState.EmojiOpen,
				_ when IsName(kind) => HeadState.Name,
				_ => HeadState.None,
			};
		}

		if (opensGroup)
		{
			inGroup = true;
		}
		else if (closesGroup || kind is Kind.Group or Kind.Starter)
		{
			inGroup = false;
		}

		return next;
	}

	/// <summary>The places in a <c>head</c> the parse of <see cref="Predicts"/> can be at, as a set.</summary>
	[Flags]
	private enum HeadState
	{
		None = 0,
		Boundary = 1 << 0,
		Name = 1 << 1,
		Width = 1 << 2,
		As = 1 << 3,
		Label = 1 << 4,
		StereotypeOpen = 1 << 5,
		StereotypeName = 1 << 6,
		Less = 1 << 7,
		EmojiOpen = 1 << 8,
		EmojiName = 1 << 9,
		EmojiClose = 1 << 10,
		Group = 1 << 11,
		GroupName = 1 << 12,
		Starter = 1 << 13,
		StarterOpen = 1 << 14,
		StarterName = 1 << 15,
		Ended = 1 << 16,

		/// <summary>The states inside an emoji or the parentheses of a starter, where the <c>head</c> cannot end.</summary>
		Incomplete = EmojiOpen | EmojiName | EmojiClose | StarterOpen | StarterName,

		/// <summary>The states after which a participant, a group or a starter may begin.</summary>
		Boundaries = Boundary | Name | Width | As | Label | StereotypeOpen | StereotypeName | Less | Group | GroupName,
	}

	/// <summary>The tokens <c>stat</c> starts with.</summary>
	private static bool StartsStatement(Kind kind) => kind is Kind.LeftBracket or Kind.OpenBrace or Kind.True or Kind.False
		or Kind.Nil or Kind.If or Kind.While or Kind.Return or Kind.New or Kind.Par or Kind.Opt or Kind.Critical
		or Kind.Section or Kind.Ref or Kind.Try or Kind.AnnotationReturn or Kind.Int or Kind.Float or Kind.Money
		or Kind.NumberUnit or Kind.Divider
		|| IsName(kind);

	/// <summary>The tokens <c>prog</c> starts with, which the <c>sync</c> before its decision checks the first token against.</summary>
	private static bool StartsProg(Kind kind) => kind is Kind.EndOfFile or Kind.Title or Kind.StereotypeOpen or Kind.Less
		or Kind.Group or Kind.Starter or Kind.Annotation
		|| StartsStatement(kind);

	private void ParseHead()
	{
		while (true)
		{
			if (Peek == Kind.Group)
			{
				_declarations.Add(ParseGroup());
			}
			else if (Peek == Kind.Starter)
			{
				var above = Above(AnnotationWords.FirstStatement);
				Take();
				string? name = null;
				if (Peek == Kind.OpenParen)
				{
					Take();
					if (IsName(Peek))
					{
						name = Participant(Take());
					}

					if (Peek == Kind.CloseParen)
					{
						Take();
					}
				}

				var starter = new ZenUmlStarter { Name = name, Annotations = Through(above) };
				_document.Starter = starter;
				return;
			}
			else if (ParticipantLength(inGroup: false) is > 0 and var length)
			{
				_declarations.Add(ParseParticipant(length));
			}
			else
			{
				return;
			}
		}
	}

	private ZenUmlGroup ParseGroup()
	{
		var above = Above(AnnotationWords.FirstStatement);
		Take();
		string? name = null;
		if (IsName(Peek) && (PeekAt(1) == Kind.OpenBrace || FollowsParticipant(PeekAt(1))))
		{
			name = Name(Take());
		}

		if (Peek != Kind.OpenBrace)
		{
			return new ZenUmlGroup { Name = name, Annotations = Through(above) };
		}

		above = Through(above);
		Take();
		var mark = _participants.Count;
		while (ParticipantLength(inGroup: true) is > 0 and var length)
		{
			_participants.Add(ParseParticipant(length));
		}

		if (Peek == Kind.CloseBrace)
		{
			Take();
		}

		var participants = ListFrom(ref _participants, mark);
		return new ZenUmlGroup { Name = name, Participants = participants, Annotations = above };
	}

	/// <summary>
	/// The number of tokens of the participant at the next token, or 0 when none starts there. Outside a group, a
	/// reading counts only when the token after it can follow a participant, and the longest such reading wins, as
	/// ANTLR's prediction takes the head before the block. When the name cannot be part of one, a participant type or a
	/// stereotype alone is the participant.
	/// </summary>
	private readonly int ParticipantLength(bool inGroup)
	{
		var at = 0;
		var typeOnly = 0;
		if (PeekAt(at) == Kind.Annotation)
		{
			at++;
			typeOnly = at;
		}

		var stereotypeOnly = 0;
		if (PeekAt(at) == Kind.StereotypeOpen)
		{
			at++;
			if (IsName(PeekAt(at)))
			{
				at++;
			}

			if (PeekAt(at) is Kind.StereotypeClose or Kind.Greater)
			{
				at++;
			}

			stereotypeOnly = at;
		}
		else if (PeekAt(at) == Kind.Less)
		{
			at++;
			if (PeekAt(at) is Kind.StereotypeClose or Kind.Greater)
			{
				at++;
			}

			stereotypeOnly = at;
		}

		var emoji = 0;
		if (PeekAt(at) == Kind.LeftBracket && IsName(PeekAt(at + 1)) && PeekAt(at + 2) == Kind.RightBracket)
		{
			emoji = 3;
		}

		if (IsName(PeekAt(at + emoji)))
		{
			var end = at + emoji + 1;
			Span<int> ends = stackalloc int[5];
			var count = 0;
			ends[count++] = end;
			if (PeekAt(end) == Kind.Int)
			{
				ends[count++] = ++end;
			}

			if (PeekAt(end) == Kind.As)
			{
				ends[count++] = ++end;
				if (IsName(PeekAt(end)))
				{
					ends[count++] = ++end;
				}
			}

			if (PeekAt(end) == Kind.Color)
			{
				ends[count++] = ++end;
			}

			for (var i = count - 1; i >= 0; i--)
			{
				if (inGroup || FollowsParticipant(PeekAt(ends[i])))
				{
					return ends[i];
				}
			}
		}

		if (emoji > 0)
		{
			return 0;
		}

		return typeOnly > 0 ? typeOnly : stereotypeOnly;
	}

	/// <summary>Whether a token can come after a participant: the start of a head part, of a statement, or the end.</summary>
	private static bool FollowsParticipant(Kind kind) => kind is Kind.EndOfFile or Kind.Group or Kind.Starter
		or Kind.Annotation or Kind.StereotypeOpen or Kind.Less or Kind.LeftBracket or Kind.If or Kind.Par or Kind.Opt
		or Kind.Critical or Kind.Section or Kind.OpenBrace or Kind.Ref or Kind.While or Kind.New or Kind.Return
		or Kind.AnnotationReturn or Kind.Divider or Kind.Try
		|| IsName(kind);

	/// <summary>The participant over the next <paramref name="length"/> tokens, which <see cref="ParticipantLength"/> gave.</summary>
	private ZenUmlParticipant ParseParticipant(int length)
	{
		var above = Above(AnnotationWords.FirstStatement);
		var end = _at + length;
		string? type = null;
		if (Peek == Kind.Annotation)
		{
			var annotation = Slice(Take());
			type = Intern(annotation[1..]);
		}

		string? stereotype = null;
		if (_at < end && Peek is Kind.StereotypeOpen or Kind.Less)
		{
			Take();
			stereotype = _at < end && IsName(Peek) ? Name(Take()) : "";
			if (_at < end && Peek is Kind.StereotypeClose or Kind.Greater)
			{
				Take();
			}
		}

		string? emoji = null;
		if (_at < end && Peek == Kind.LeftBracket)
		{
			Take();
			emoji = Name(Take());
			Take();
		}

		string? name = null;
		string? width = null;
		string? label = null;
		string? color = null;
		if (_at < end)
		{
			name = Name(Take());
			if (_at < end && Peek == Kind.Int)
			{
				width = Raw(Slice(Take()));
			}

			if (_at < end && Peek == Kind.As)
			{
				Take();
				if (_at < end && IsName(Peek))
				{
					label = Name(Take());
				}
			}

			if (_at < end && Peek == Kind.Color)
			{
				color = Raw(Slice(Take()));
			}
		}

		return new ZenUmlParticipant(name) { Type = type, Stereotype = stereotype, Emoji = emoji, Width = width, Label = label, Color = color, Annotations = Through(above) };
	}

	/// <summary>Parses one statement, and keeps the annotations above it and inside it with it.</summary>
	private ZenUmlStatement? ParseStatement()
	{
		var above = AnnotationReader.Join(_skipped, Above(AnnotationWords.FirstStatement));
		_skipped = [];
		var statement = ParseStatementAlone();
		above = Through(above);
		if (above.Count == 0)
		{
			return statement;
		}

		if (statement is null)
		{
			_skipped = above;
			return null;
		}

		statement.Annotations = above;
		return statement;
	}

	private ZenUmlStatement? ParseStatementAlone()
	{
		var start = TokenAt(0);
		_cursor.Advance(Math.Min(start.Start, _text.Length) - _cursor.Position);
		_guard.Statement(_cursor);
		var comment = Comment();
		if (_depth > 0 && FailsAtEnd() is not Decision.None and var decision)
		{
			Recover(decision);
			if (decision == Decision.Stat)
			{
				return null;
			}

			return new ZenUmlMessage { Comment = comment };
		}

		_errorAt = -1;
		_errorDecisions = Decision.None;
		switch (Peek)
		{
			case Kind.If:
				return ParseAlt(comment);
			case Kind.Par or Kind.Opt or Kind.Critical or Kind.While:
				var taken = Take().Kind;
				var kind = taken switch
				{
					Kind.Par => ZenUmlFragmentKind.Par,
					Kind.Opt => ZenUmlFragmentKind.Opt,
					Kind.Critical => ZenUmlFragmentKind.Critical,
					_ => ZenUmlFragmentKind.Loop,
				};
				var parenthesized = Peek == Kind.OpenParen;
				var condition = parenthesized ? ParExpr() : null;

				// par, opt and critical need their block after a parExpr. A loop's block is optional either way.
				var statements = parenthesized && kind != ZenUmlFragmentKind.Loop ? BlockIfAny() : OptionalBlock();
				return new ZenUmlFragment(kind) { Comment = comment, Condition = condition, Statements = statements };
			case Kind.Section:
				Take();
				string? atom = null;
				var hasAtom = Peek == Kind.OpenParen;
				if (hasAtom)
				{
					Take();
					if (IsAtom(Peek))
					{
						atom = Raw(Slice(Take()));
					}

					if (Peek == Kind.CloseParen)
					{
						Take();
					}
				}

				return new ZenUmlFragment(ZenUmlFragmentKind.Section) { Comment = comment, Condition = atom, Statements = hasAtom ? BlockIfAny() : OptionalBlock() };
			case Kind.OpenBrace:
				return new ZenUmlFragment(ZenUmlFragmentKind.Section) { Comment = comment, Statements = Block() };
			case Kind.Ref:
				return ParseRef(comment);
			case Kind.Try:
				return ParseTry(comment);
			case Kind.Return:
				Take();
				var expression = ExpressionEnd(0) is > 0 and var end ? RawTokens(end) : null;
				if (Peek == Kind.Semicolon)
				{
					Take();
				}

				return new ZenUmlReturn { Comment = comment, Expression = expression };
			case Kind.AnnotationReturn:
				Take();
				var asyncReply = ParseAsync(comment, reply: true);
				if (asyncReply is not null)
				{
					return asyncReply;
				}

				return new ZenUmlReturn { Comment = comment };
			case Kind.Divider:
				var divider = Slice(Take());
				var equals = divider.IndexOf("==", StringComparison.Ordinal);
				return new ZenUmlDivider(Raw(divider[equals..])) { Comment = comment };
			case Kind.New when PeekAt(1) != Kind.Assign:
				return ParseCreation(comment, null);
			default:
				return ParseNameLed(comment);
		}
	}

	/// <summary>
	/// The <c>//</c> comments between the next token and the token on the default channel before it, as
	/// <c>getComment</c> reads them with <c>getHiddenTokensToLeft</c>.
	/// </summary>
	private string? Comment()
	{
		var index = _visible[Math.Min(_at, _visible.Count - 1)];
		var first = index;
		while (first > 0 && !_all[first - 1].IsVisible)
		{
			first--;
		}

		_scratch.Truncate(0);
		var found = false;
		for (var i = first; i < index; i++)
		{
			if (_all[i].Kind == Kind.Comment)
			{
				if (found)
				{
					_scratch.Add('\n');
				}

				_scratch.AddRange(Slice(_all[i])[2..]);
				found = true;
			}
		}

		return found ? Raw(_scratch.AsSpan()) : null;
	}

	private ZenUmlAlt ParseAlt(string? comment)
	{
		Take();
		var condition = Peek == Kind.OpenParen ? ParExpr() : null;
		var statements = OptionalBlock();
		var mark = _branches.Count;
		while (Peek == Kind.Else && PeekAt(1) == Kind.If)
		{
			if (ElseIfFails())
			{
				// alt's recovery consumes `else`, which cannot follow a stat, and stops at `if`.
				Take();
				break;
			}

			Take();
			Take();
			var elseIfCondition = Peek == Kind.OpenParen ? ParExpr() : null;
			_branches.Add(new ZenUmlBranch { Condition = elseIfCondition, Statements = OptionalBlock() });
		}

		ZenUmlBranch? otherwise = null;
		if (Peek == Kind.Else)
		{
			Take();
			otherwise = new ZenUmlBranch { Statements = OptionalBlock() };
		}

		return new ZenUmlAlt { Comment = comment, Condition = condition, Statements = statements, ElseIfs = ListFrom(ref _branches, mark), Else = otherwise };
	}

	private ZenUmlTry ParseTry(string? comment)
	{
		Take();
		var statements = BlockIfAny() ?? [];
		var mark = _branches.Count;
		while (Peek == Kind.Catch)
		{
			Take();
			var parameters = Peek == Kind.OpenParen ? Invocation() : null;
			_branches.Add(new ZenUmlBranch { Condition = parameters, Statements = BlockIfAny() ?? [] });
		}

		List<ZenUmlStatement>? @finally = null;
		if (Peek == Kind.Finally)
		{
			Take();
			@finally = BlockIfAny() ?? [];
		}

		return new ZenUmlTry { Comment = comment, Statements = statements, Catches = ListFrom(ref _branches, mark), Finally = @finally };
	}

	private ZenUmlStatement? ParseRef(string? comment)
	{
		Take();
		if (Peek != Kind.OpenParen)
		{
			return null;
		}

		var text = Invocation();
		if (Peek == Kind.Semicolon)
		{
			Take();
		}

		if (string.IsNullOrEmpty(text))
		{
			return null;
		}

		return new ZenUmlRef(text) { Comment = comment };
	}

	/// <summary><c>creation</c> from <c>NEW</c>, after the assignment the caller read.</summary>
	private ZenUmlCreation ParseCreation(string? comment, ZenUmlAssignment? assignment)
	{
		Take();
		string? constructor = null;
		string? parameters = null;
		if (IsName(Peek))
		{
			constructor = Name(Take());
			if (Peek == Kind.OpenParen)
			{
				parameters = Invocation() ?? "";
			}
		}

		return new ZenUmlCreation { Comment = comment, Assignment = assignment, Constructor = constructor, Parameters = parameters, Statements = Terminator() };
	}

	/// <summary>A message, a creation, an async message or a return message, which start with a name or an assignment.</summary>
	private ZenUmlStatement? ParseNameLed(string? comment)
	{
		if (Assignment() is { } assignment)
		{
			if (Peek == Kind.New)
			{
				return ParseCreation(comment, assignment);
			}

			if (_depth > 0 && AfterAssignmentEnd() is > 0 and var rest && PeekAt(rest) == Kind.EndOfFile)
			{
				Recover(Decision.AssignedBody);
				return new ZenUmlMessage { Comment = comment, Assignment = assignment };
			}

			string? from = null, fromEmoji = null, to = null, toEmoji = null, signature = null;
			var first = Endpoint(0);
			if (first > 0 && PeekAt(first) == Kind.Dot)
			{
				(to, toEmoji) = TakeEndpoint(first);
				Take();
				signature = Func();
			}
			else if (first > 0 && PeekAt(first) == Kind.Arrow && Endpoint(first + 1) is > 0 and var second && PeekAt(first + 1 + second) == Kind.Dot)
			{
				(from, fromEmoji) = TakeEndpoint(first);
				Take();
				(to, toEmoji) = TakeEndpoint(second);
				Take();
				signature = Func();
			}
			else if (first > 0 && PeekAt(first) is not (Kind.Arrow or Kind.Minus or Kind.Colon or Kind.ReturnArrow))
			{
				signature = Func();
			}

			return new ZenUmlMessage { Comment = comment, Assignment = assignment, From = from, FromEmoji = fromEmoji, To = to, ToEmoji = toEmoji, Signature = signature, Statements = Terminator() };
		}

		var length = Endpoint(0);
		if (length == 0)
		{
			Take();
			return null;
		}

		switch (PeekAt(length))
		{
			case Kind.Dot:
				var (to, toEmoji) = TakeEndpoint(length);
				Take();
				return new ZenUmlMessage { Comment = comment, To = to, ToEmoji = toEmoji, Signature = Func(), Statements = Terminator() };
			case Kind.Arrow when Endpoint(length + 1) is > 0 and var second && PeekAt(length + 1 + second) == Kind.Dot:
				var (from, fromEmoji) = TakeEndpoint(length);
				Take();
				var (receiver, receiverEmoji) = TakeEndpoint(second);
				Take();

				// Inside an unclosed block, ANTLR leaves out a func that reaches the end, and reads it as the next stat.
				var omitted = _depth > 0 && length == 1 && second == 1 && FuncEnd(0) is > 0 and var end && PeekAt(end) == Kind.EndOfFile;
				return new ZenUmlMessage { Comment = comment, From = from, FromEmoji = fromEmoji, To = receiver, ToEmoji = receiverEmoji, Signature = omitted ? null : Func(), Statements = Terminator() };
			case Kind.Arrow or Kind.Minus or Kind.Colon:
				return ParseAsync(comment, reply: false);
			case Kind.ReturnArrow:
				var (sender, senderEmoji) = TakeEndpoint(length);
				Take();
				string? target = null, targetEmoji = null;
				if (Endpoint(0) is > 0 and var targetLength)
				{
					(target, targetEmoji) = TakeEndpoint(targetLength);
				}

				var content = Content();
				if (sender.Length == 0)
				{
					return null;
				}

				return new ZenUmlReturnMessage(sender) { Comment = comment, FromEmoji = senderEmoji, To = target, ToEmoji = targetEmoji, Content = content };
			default:
				return new ZenUmlMessage { Comment = comment, Signature = Func(), Statements = Terminator() };
		}
	}

	/// <summary><c>asyncMessage EVENT_END?</c>, or <c>null</c> when the next tokens are not one.</summary>
	private ZenUmlAsyncMessage? ParseAsync(string? comment, bool reply)
	{
		var length = Endpoint(0);
		if (length == 0)
		{
			return null;
		}

		string? from = null, fromEmoji = null, to, toEmoji;
		if (PeekAt(length) == Kind.Colon)
		{
			(to, toEmoji) = TakeEndpoint(length);
		}
		else if (PeekAt(length) is Kind.Arrow or Kind.Minus)
		{
			(from, fromEmoji) = TakeEndpoint(length);
			var arrow = Take().Kind;
			if (Endpoint(0) is > 0 and var second)
			{
				(to, toEmoji) = TakeEndpoint(second);
			}
			else
			{
				to = null;
				toEmoji = null;
			}

			if (arrow == Kind.Minus || to is null || Peek != Kind.Colon)
			{
				return new ZenUmlAsyncMessage { Comment = comment, From = from, FromEmoji = fromEmoji, To = to, ToEmoji = toEmoji, Reply = reply };
			}
		}
		else
		{
			return null;
		}

		return new ZenUmlAsyncMessage { Comment = comment, From = from, FromEmoji = fromEmoji, To = to, ToEmoji = toEmoji, Content = Content(), Reply = reply };
	}

	/// <summary><c>COL content? EVENT_END?</c>: the payload as written, <c>""</c> without one, or <c>null</c> without a colon.</summary>
	private string? Content()
	{
		if (Peek != Kind.Colon)
		{
			return null;
		}

		Take();
		var content = Peek == Kind.EventPayload ? Raw(Slice(Take())) : "";
		if (Peek == Kind.EventEnd)
		{
			Take();
		}

		return content;
	}

	/// <summary><c>type? assignee =</c> at the next tokens, taken, or <c>null</c>.</summary>
	private ZenUmlAssignment? Assignment()
	{
		var typed = IsName(Peek) ? 1 : 0;
		for (var offset = typed; offset >= 0; offset--)
		{
			var assignee = AssigneeLength(offset);
			if (assignee > 0 && PeekAt(offset + assignee) == Kind.Assign)
			{
				var type = offset == 1 ? Raw(Slice(Take())) : null;
				var text = RawTokens(assignee);
				Take();
				return new ZenUmlAssignment(text) { Type = type };
			}
		}

		return null;
	}

	/// <summary>The number of tokens of <c>assignee</c> at <paramref name="offset"/>, or 0.</summary>
	private readonly int AssigneeLength(int offset)
	{
		var kind = PeekAt(offset);
		if (kind is Kind.Id or Kind.DigitLeadingName && PeekAt(offset + 1) == Kind.Comma)
		{
			var length = 1;
			while (PeekAt(offset + length) == Kind.Comma && PeekAt(offset + length + 1) is Kind.Id or Kind.DigitLeadingName)
			{
				length += 2;
			}

			return length;
		}

		return IsAtom(kind) || kind == Kind.New ? 1 : 0;
	}

	/// <summary>The number of tokens of <c>emoji? name</c> at <paramref name="offset"/>, or 0.</summary>
	private readonly int Endpoint(int offset)
	{
		if (PeekAt(offset) == Kind.LeftBracket && IsName(PeekAt(offset + 1)) && PeekAt(offset + 2) == Kind.RightBracket && IsName(PeekAt(offset + 3)))
		{
			return 4;
		}

		return IsName(PeekAt(offset)) ? 1 : 0;
	}

	private (string Name, string? Emoji) TakeEndpoint(int length)
	{
		string? emoji = null;
		if (length == 4)
		{
			Take();
			emoji = Name(Take());
			Take();
		}

		return (Participant(Take()), emoji);
	}

	/// <summary>
	/// A sender, receiver or starter. <c>Participants.Add</c> throws on an empty name, so the renderer fails on
	/// <c>""</c> there, and mermaid.js refuses the diagram.
	/// </summary>
	private string Participant(ZenUmlToken token)
	{
		var name = Name(token);
		if (name.Length == 0 && _emptyName is null)
		{
			_emptyName = token;
		}

		return name;
	}

	/// <summary><c>func</c>, as written, or <c>null</c> when no method name is next.</summary>
	private string? Func()
	{
		if (Endpoint(0) == 0)
		{
			return null;
		}

		var start = _at;
		Signature();
		while (Peek == Kind.Dot && Endpoint(1) > 0)
		{
			Take();
			Signature();
		}

		return RawFrom(start);
	}

	private void Signature()
	{
		var length = Endpoint(0);
		for (var i = 0; i < length; i++)
		{
			Take();
		}

		if (Peek == Kind.OpenParen)
		{
			_at = Balanced(0) + _at;
		}
	}

	/// <summary><c>(SCOL | braceBlock)?</c> after a message or a creation: the block's statements, or <c>null</c>.</summary>
	private List<ZenUmlStatement>? Terminator()
	{
		if (Peek == Kind.Semicolon)
		{
			Take();
			return null;
		}

		return OptionalBlock();
	}

	/// <summary>
	/// An optional <c>braceBlock</c>, or <c>null</c> when the next token is not <c>{</c> or is a <c>{</c> that is
	/// never closed, which starts the next stat.
	/// </summary>
	private List<ZenUmlStatement>? OptionalBlock() => Peek == Kind.OpenBrace && !Unclosed(0) ? Block() : null;

	/// <summary>A <c>braceBlock</c> the grammar needs here, or <c>null</c> when the next token is not <c>{</c>.</summary>
	private List<ZenUmlStatement>? BlockIfAny() => Peek == Kind.OpenBrace ? Block() : null;

	private readonly bool Unclosed(int offset) => _unclosed.AsSpan().BinarySearch(_at + offset) >= 0;

	/// <summary>The decisions whose prediction fails at the end of an unclosed block, in ANTLR's <c>lastErrorStates</c>.</summary>
	[Flags]
	private enum Decision
	{
		None = 0,
		Stat = 1 << 0,
		MessageBody = 1 << 1,
		AssignedBody = 1 << 2,
	}

	/// <summary>
	/// The decision whose prediction fails at the end of an unclosed block for the stat at the next token, or
	/// <see cref="Decision.None"/>. <c>messageBody</c> fails for <c>to . func</c>, which is also a <c>func</c>, when the
	/// func reaches the end. <c>stat</c> fails for <c>from -&gt; to .</c> and <c>from -&gt; to . name</c>, which are also
	/// <c>from -&gt;</c> before another stat, when they reach the end.
	/// </summary>
	private readonly Decision FailsAtEnd()
	{
		if (Endpoint(0) != 1)
		{
			return Decision.None;
		}

		if (PeekAt(1) == Kind.Dot)
		{
			return FuncEnd(2) is > 2 and var end && PeekAt(end) == Kind.EndOfFile ? Decision.MessageBody : Decision.None;
		}

		if (PeekAt(1) == Kind.Arrow && Endpoint(2) == 1 && PeekAt(3) == Kind.Dot)
		{
			return PeekAt(4) == Kind.EndOfFile || (Endpoint(4) == 1 && PeekAt(5) == Kind.EndOfFile) ? Decision.Stat : Decision.None;
		}

		return Decision.None;
	}

	/// <summary>
	/// The offset after the message the tokens after an assignment start, as <see cref="ParseNameLed"/> reads it, or 0
	/// when they start none.
	/// </summary>
	private readonly int AfterAssignmentEnd()
	{
		var first = Endpoint(0);
		if (first == 0)
		{
			return 0;
		}

		if (PeekAt(first) == Kind.Dot)
		{
			return FuncEnd(first + 1);
		}

		if (PeekAt(first) == Kind.Arrow && Endpoint(first + 1) is > 0 and var second && PeekAt(first + 1 + second) == Kind.Dot)
		{
			return FuncEnd(first + 2 + second);
		}

		return PeekAt(first) is Kind.Arrow or Kind.Minus or Kind.Colon or Kind.ReturnArrow ? 0 : FuncEnd(0);
	}

	/// <summary>
	/// The offset after the <c>func</c> at <paramref name="offset"/> as <see cref="Func"/> reads it,
	/// <paramref name="offset"/> when there is none, or -1 when a parenthesis in it is never closed.
	/// </summary>
	private readonly int FuncEnd(int offset)
	{
		var at = offset;
		while (Endpoint(at) is > 0 and var name)
		{
			at += name;
			if (PeekAt(at) == Kind.OpenParen)
			{
				at = Balanced(at, out var closed);
				if (!closed)
				{
					return -1;
				}
			}

			if (PeekAt(at) != Kind.Dot || Endpoint(at + 1) == 0)
			{
				break;
			}

			at++;
		}

		return at;
	}

	/// <summary>
	/// Whether the prediction of <c>else if</c> at the next token fails: its <c>{</c> is never closed, or its condition
	/// reaches the end of an unclosed block. Both it and an <c>else</c> before an <c>if</c> stat stay open to the end.
	/// </summary>
	private readonly bool ElseIfFails()
	{
		if (PeekAt(2) != Kind.OpenParen)
		{
			return false;
		}

		var end = Balanced(2);
		return PeekAt(end) == Kind.OpenBrace ? Unclosed(end) : _depth > 0 && PeekAt(end) == Kind.EndOfFile;
	}

	/// <summary>
	/// ANTLR's <c>DefaultErrorStrategy.recover</c> after <paramref name="decision"/> fails at the next token. A second
	/// failure of the same decision at the same token consumes that token first. Then it consumes the tokens up to one
	/// that can follow a stat in a block: one a stat starts with, <c>}</c> or the end.
	/// </summary>
	private void Recover(Decision decision)
	{
		if (_errorAt == _at && (_errorDecisions & decision) != 0)
		{
			Take();
		}

		_errorAt = _at;
		_errorDecisions |= decision;
		while (!StartsStatement(Peek) && Peek is not (Kind.CloseBrace or Kind.EndOfFile))
		{
			Take();
		}
	}

	/// <summary><c>braceBlock</c>: the statements up to the closing brace, which may be missing at the end.</summary>
	private List<ZenUmlStatement> Block()
	{
		Take();
		_depth++;
		_guard.Depth(_depth, _cursor);
		var mark = _statements.Count;
		while (Peek is not (Kind.CloseBrace or Kind.EndOfFile))
		{
			if (ParseStatement() is { } statement)
			{
				_statements.Add(statement);
			}
		}

		if (Peek == Kind.CloseBrace)
		{
			Take();
		}

		_depth--;
		return ListFrom(ref _statements, mark);
	}

	/// <summary><c>parExpr</c>: the condition between the parentheses as written, or <c>null</c> when there is none.</summary>
	private string? ParExpr()
	{
		var length = Balanced(0, out var closed);
		var inner = closed ? length - 2 : length - 1;
		Take();
		var condition = inner > 0 ? RawTokens(inner) : null;
		if (closed)
		{
			Take();
		}

		return condition;
	}

	/// <summary>The text between the parentheses at the next token as written, <c>""</c> when they are empty.</summary>
	private string? Invocation() => ParExpr() ?? "";

	/// <summary>
	/// The offset after the parenthesis that closes the one at <paramref name="offset"/>, or of the first token that
	/// cannot be inside parentheses, such as a brace or a colon, when none closes it.
	/// </summary>
	private readonly int Balanced(int offset) => Balanced(offset, out _);

	private readonly int Balanced(int offset, out bool closed)
	{
		var depth = 0;
		var at = offset;
		closed = false;
		while (true)
		{
			var kind = PeekAt(at);
			if (kind is Kind.EndOfFile or Kind.OpenBrace or Kind.CloseBrace or Kind.Colon or Kind.Divider)
			{
				return at;
			}

			at++;
			if (kind == Kind.OpenParen)
			{
				depth++;
			}
			else if (kind == Kind.CloseParen && --depth == 0)
			{
				closed = true;
				return at;
			}
		}
	}

	/// <summary>
	/// The offset after the <c>expr</c> at <paramref name="offset"/>, or 0 when there is none, or when the token after
	/// it can only continue a statement, so that ANTLR would leave <c>expr?</c> out.
	/// </summary>
	private readonly int ExpressionEnd(int offset)
	{
		var at = offset;
		while (true)
		{
			while (PeekAt(at) is Kind.Minus or Kind.Not)
			{
				at++;
			}

			var kind = PeekAt(at);
			if (kind == Kind.OpenParen)
			{
				at = Balanced(at);
			}
			else if (kind == Kind.New)
			{
				at++;
				if (IsName(PeekAt(at)))
				{
					at++;
					if (PeekAt(at) == Kind.OpenParen)
					{
						at = Balanced(at);
					}
				}
			}
			else if (AssigneeLength(at) is > 0 and var assignee && PeekAt(at + assignee) == Kind.Assign)
			{
				// Not `type assignee =`: `return x` followed by the statement `a = …` parses too, and ANTLR resolves
				// the ambiguity to the atom.
				at += assignee + 1;
				continue;
			}
			else if (Endpoint(at) is > 0 and var name)
			{
				at += name;
				while (true)
				{
					if (PeekAt(at) == Kind.OpenParen)
					{
						at = Balanced(at);
					}
					else if (PeekAt(at) == Kind.Dot && Endpoint(at + 1) is > 0 and var next)
					{
						at += 1 + next;
					}
					else
					{
						break;
					}
				}
			}
			else if (IsAtom(kind))
			{
				at++;
			}
			else
			{
				return 0;
			}

			if (PeekAt(at) is Kind.Multiply or Kind.Divide or Kind.Modulo or Kind.Plus or Kind.Minus or Kind.LessEqual
				or Kind.GreaterEqual or Kind.Less or Kind.Greater or Kind.Equal or Kind.NotEqual or Kind.And or Kind.Or)
			{
				at++;
				continue;
			}

			return PeekAt(at) is Kind.Arrow or Kind.Colon or Kind.ReturnArrow or Kind.Dot ? 0 : at;
		}
	}

	private static bool IsName(Kind kind) => kind is Kind.Id or Kind.DigitLeadingName or Kind.ClosedString or Kind.UnclosedString;

	private static bool IsAtom(Kind kind) => kind is Kind.Int or Kind.Float or Kind.NumberUnit or Kind.Money or Kind.True
		or Kind.False or Kind.Id or Kind.DigitLeadingName or Kind.ClosedString or Kind.UnclosedString or Kind.Nil;

	private readonly ReadOnlySpan<char> Slice(ZenUmlToken token) => _text.Slice(token.Start, token.Length);

	/// <summary>The text of the next <paramref name="count"/> tokens, from the first's start to the last's end, taken.</summary>
	private string RawTokens(int count)
	{
		var start = _at;
		_at += count;
		return RawFrom(start);
	}

	/// <summary>The text from the token at <paramref name="start"/> to the end of the token before the next.</summary>
	private readonly string RawFrom(int start)
	{
		var first = _all[_visible[start]].Start;
		var last = _all[_visible[_at - 1]].End;
		return Raw(_text[first..last]);
	}

	/// <summary>A name as <c>getFormattedText</c> gives it, interned.</summary>
	private string Name(ZenUmlToken token)
	{
		var text = Slice(token);
		if (token.Kind is Kind.Id or Kind.DigitLeadingName)
		{
			return Intern(text);
		}

		var formatted = new PooledChars(text.Length);
		try
		{
			ZenUmlText.Format(text, ref formatted);
			return Intern(formatted.AsSpan());
		}
		finally
		{
			formatted.Dispose();
		}
	}

	private string Intern(ReadOnlySpan<char> text)
	{
		if (FlowchartText.HasPlaceholder(text))
		{
			var restored = new PooledChars(text.Length);
			try
			{
				FlowchartText.Restore(text, ref restored);
				return _names[_names.GetOrAdd(restored.AsSpan())];
			}
			finally
			{
				restored.Dispose();
			}
		}

		return _names[_names.GetOrAdd(text)];
	}

	/// <summary>Text of the source as a string, with <c>encodeEntities</c>'s placeholders turned back into the source's text.</summary>
	private static string Raw(ReadOnlySpan<char> text)
	{
		if (!FlowchartText.HasPlaceholder(text))
		{
			return text.ToString();
		}

		var restored = new PooledChars(text.Length);
		try
		{
			FlowchartText.Restore(text, ref restored);
			return restored.AsSpan().ToString();
		}
		finally
		{
			restored.Dispose();
		}
	}

	private static List<T> ListFrom<T>(ref PooledList<T> stack, int mark)
	{
		var items = stack.AsSpan()[mark..];
		var list = new List<T>(items.Length);
		list.AddRange(items);
		stack.Truncate(mark);
		return list;
	}
}
