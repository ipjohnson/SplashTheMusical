// Upstream grammar: packages/parser/src/language/wardley/wardley.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Wardley.WardleyTokenKind;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// The parser of <c>packages/parser/src/language/wardley/wardley.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="WardleyLexer"/>:
/// <code>
/// entry Wardley: NEWLINE* KW_WARDLEY (NEWLINE | TitleAndAccessibilities | Statement)*;
/// Size: KW_SIZE '[' width=INT ',' height=INT ']' EOL;
/// Evolution: KW_EVOLUTION stages+=EvolutionStage (ARROW stages+=EvolutionStage)+ EOL;
/// EvolutionStage: name=(ID | STRING | NAME_WITH_SPACES) ('@' boundary=WARDLEY_NUMBER)? ('/' secondName=(ID | STRING | NAME_WITH_SPACES))?;
/// Anchor: KW_ANCHOR name=(STRING | ID | NAME_WITH_SPACES) '[' visibility=WARDLEY_NUMBER ',' evolution=WARDLEY_NUMBER ']' EOL;
/// Component: KW_COMPONENT name=(...) '[' visibility=WARDLEY_NUMBER ',' evolution=WARDLEY_NUMBER ']'
///     label=Label? decorator=Decorator? (inertia?=KW_INERTIA | '(' inertia?=KW_INERTIA ')')? EOL;
/// Label: KW_LABEL '[' negX?='-'? offsetX=INT ',' negY?='-'? offsetY=INT ']';
/// Decorator: '(' strategy=STRATEGY ')';
/// Link: from=(...) fromPort=LINK_PORT? arrow=(LINK_ARROW | ARROW)? to=(...) toPort=LINK_PORT? linkLabel=LINK_LABEL? EOL;
/// Evolve: KW_EVOLVE component=(...) target=WARDLEY_NUMBER EOL;
/// Pipeline: KW_PIPELINE parent=(...) '{' NEWLINE+ components+=PipelineComponent+ '}' EOL;
/// PipelineComponent: KW_COMPONENT name=(...) '[' evolution=WARDLEY_NUMBER ']' label=Label? EOL;
/// Note: KW_NOTE text=STRING '[' visibility=WARDLEY_NUMBER ',' evolution=WARDLEY_NUMBER ']' EOL;
/// Annotations: KW_ANNOTATIONS '[' x=CoordinateValue ',' y=CoordinateValue ']' EOL;
/// Annotation: KW_ANNOTATION number=INT ',' '[' x=CoordinateValue ',' y=CoordinateValue ']' text=STRING EOL;
/// CoordinateValue returns number: WARDLEY_NUMBER | INT;
/// Accelerator: KW_ACCELERATOR name=(...) '[' x=WARDLEY_NUMBER ',' y=WARDLEY_NUMBER ']' EOL;
/// Deaccelerator: KW_DEACCELERATOR name=(...) '[' x=WARDLEY_NUMBER ',' y=WARDLEY_NUMBER ']' EOL;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated single assignment, <c>size</c>, <c>evolution</c> and <c>title</c>, keeps the last value. The text is
/// prepared as mermaid.js prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, and the whole of it is
/// lexed first. mermaid.js refuses the parse on any lexer or parser error, and <c>populateDb</c> in
/// <c>wardleyParser.ts</c> refuses what <see cref="PopulateError"/> names.
/// </summary>
internal ref struct WardleyParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<WardleyToken> _tokens;
	private readonly WardleyDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private int _elements;
	private string? _error;
	private int _errorAt;

	private PooledChars _value;
	private PooledChars _restored;

	private WardleyParser(ReadOnlySpan<char> text, ReadOnlySpan<WardleyToken> tokens, DiagramParseContext context, WardleyDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	public static WardleyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<WardleyToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = WardleyLexer.Lex(text.AsSpan(), ref tokens);
			var document = new WardleyDocument();
			var parser = new WardleyParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParseWardley();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}
			}
			finally
			{
				parser.Dispose();
			}

			if (PopulateError(document) is { } error)
			{
				var (line, _) = TextPosition.Of(source, context.BodyStart);
				context.AddError(error, line, 1);
				return null;
			}

			return document;
		}
		finally
		{
			text.Dispose();
			tokens.Dispose();
		}
	}

	/// <summary>
	/// What <c>populateDb</c> throws first, or <c>null</c>: a position whose <c>toPercent</c> is outside 0 to 100, in the
	/// order the function reads them, or a pipeline whose parent is no node's id. An <c>evolve</c> target is read only
	/// when its name is a node's id, and only the first <c>annotations</c> position is read.
	/// </summary>
	internal static string? PopulateError(WardleyDocument document)
	{
		foreach (var anchor in document.Anchors)
		{
			if (CoordinatesError(anchor.Visibility, anchor.Evolution, Subject.Anchor, anchor.Name) is { } error)
			{
				return error;
			}
		}

		foreach (var component in document.Components)
		{
			if (CoordinatesError(component.Visibility, component.Evolution, Subject.Component, component.Name) is { } error)
			{
				return error;
			}
		}

		foreach (var note in document.Notes)
		{
			if (CoordinatesError(note.Visibility, note.Evolution, Subject.Note, note.Text) is { } error)
			{
				return error;
			}
		}

		var ids = new PooledStringTable();
		try
		{
			foreach (var anchor in document.Anchors)
			{
				_ = ids.GetOrAdd(anchor.Name);
			}

			foreach (var component in document.Components)
			{
				_ = ids.GetOrAdd(component.Name);
			}

			var pipelines = document.Pipelines;
			for (var i = 0; i < pipelines.Count; i++)
			{
				var pipeline = pipelines[i];
				if (!IsNode(ref ids, pipelines, i, pipeline.Parent))
				{
					return $"Pipeline \"{pipeline.Parent}\" must reference an existing component with coordinates.";
				}

				foreach (var component in pipeline.Components)
				{
					if (!InRange(component.Evolution))
					{
						return Message(Subject.PipelineComponent, component.Name, 0, " evolution", component.Evolution);
					}
				}
			}

			foreach (var evolve in document.Evolves)
			{
				if (!InRange(evolve.Target) && IsNode(ref ids, pipelines, pipelines.Count, evolve.Component))
				{
					return Message(Subject.Evolve, evolve.Component, 0, "", evolve.Target);
				}
			}
		}
		finally
		{
			ids.Dispose();
		}

		if (document.AnnotationsBox is { } box && CoordinatesError(box.Visibility, box.Evolution, Subject.AnnotationsBox, "") is { } boxError)
		{
			return boxError;
		}

		foreach (var annotation in document.Annotations)
		{
			if (CoordinatesError(annotation.Visibility, annotation.Evolution, Subject.Annotation, "", annotation.Number) is { } error)
			{
				return error;
			}
		}

		foreach (var accelerator in document.Accelerators)
		{
			if (CoordinatesError(accelerator.Visibility, accelerator.Evolution, Subject.Accelerator, accelerator.Name) is { } error)
			{
				return error;
			}
		}

		foreach (var deaccelerator in document.Deaccelerators)
		{
			if (CoordinatesError(deaccelerator.Visibility, deaccelerator.Evolution, Subject.Deaccelerator, deaccelerator.Name) is { } error)
			{
				return error;
			}
		}

		return null;
	}

	/// <summary>
	/// Whether <paramref name="id"/> is a node's id when the first <paramref name="pipelineCount"/> pipelines have
	/// added theirs: an anchor's or a component's name, or <c>parent_name</c> of a pipeline component.
	/// </summary>
	private static bool IsNode(ref PooledStringTable ids, List<WardleyPipeline> pipelines, int pipelineCount, string id)
	{
		if (ids.TryGetIndex(id, out _))
		{
			return true;
		}

		for (var i = 0; i < pipelineCount; i++)
		{
			var parent = pipelines[i].Parent;
			if (id.Length > parent.Length && id.StartsWith(parent, StringComparison.Ordinal) && id[parent.Length] == '_')
			{
				var name = id.AsSpan(parent.Length + 1);
				foreach (var component in pipelines[i].Components)
				{
					if (name.SequenceEqual(component.Name))
					{
						return true;
					}
				}
			}
		}

		return false;
	}

	/// <summary>The <c>context</c> argument of <c>toPercent</c>, which starts its message.</summary>
	private enum Subject
	{
		Anchor,
		Component,
		Note,
		PipelineComponent,
		Evolve,
		AnnotationsBox,
		Annotation,
		Accelerator,
		Deaccelerator,
	}

	/// <summary><c>toCoordinates</c>, which reads the evolution first.</summary>
	private static string? CoordinatesError(double visibility, double evolution, Subject subject, string name, double number = 0) =>
		!InRange(evolution) ? Message(subject, name, number, " evolution", evolution)
		: !InRange(visibility) ? Message(subject, name, number, " visibility", visibility)
		: null;

	/// <summary><c>toPercent</c>'s check: a value of 1 or less times 100, or the value, must be 0 to 100.</summary>
	private static bool InRange(double value) => (value <= 1 ? value * 100 : value) is not (< 0 or > 100);

	/// <summary>What <c>toPercent</c> throws, made only when it throws so that a parse allocates no message.</summary>
	private static string Message(Subject subject, string name, double number, string field, double value)
	{
		var context = subject switch
		{
			Subject.Anchor => $"Anchor \"{name}\"",
			Subject.Component => $"Component \"{name}\"",
			Subject.Note => $"Note \"{name}\"",
			Subject.PipelineComponent => $"Pipeline component \"{name}\"",
			Subject.Evolve => $"Evolve target for \"{name}\"",
			Subject.AnnotationsBox => "Annotations box",
			Subject.Annotation => $"Annotation {JsNumber.ToString(number)}",
			Subject.Accelerator => $"Accelerator \"{name}\"",
			_ => $"Deaccelerator \"{name}\"",
		};
		return $"{context}{field} must be between 0-1 (decimal) or 0-100 (percentage). Received: {JsNumber.ToString(value)}";
	}

	private void Dispose()
	{
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly WardleyToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private readonly Kind PeekAt(int ahead) => _tokens[Math.Min(_at + ahead, _tokens.Length - 1)].Kind;

	private WardleyToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseWardley()
	{
		SkipNewLines();
		if (Peek != Kind.Wardley)
		{
			return Fail("Expecting token of type 'KW_WARDLEY' but found");
		}

		_ = Take();
		while (true)
		{
			var parsed = Peek switch
			{
				Kind.NewLine => Skip(),
				Kind.AccDescr or Kind.AccTitle or Kind.Title => ParseTitleOrAccessibility(),
				Kind.Size => ParseSize(),
				Kind.Evolution => ParseEvolution(),
				Kind.Anchor => ParseAnchor(),
				Kind.Component => ParseComponent(),
				Kind.String or Kind.Id or Kind.Name => ParseLink(),
				Kind.Evolve => ParseEvolve(),
				Kind.Pipeline => ParsePipeline(),
				Kind.Note => ParseNote(),
				Kind.Annotations => ParseAnnotations(),
				Kind.Annotation => ParseAnnotation(),
				Kind.Accelerator or Kind.Deaccelerator => ParseAccelerator(),
				Kind.End => (bool?)null,
				_ => Fail("Expecting token of type 'EOF' but found"),
			};
			if (parsed is not { } ok)
			{
				return true;
			}

			if (!ok)
			{
				return false;
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	private bool Skip()
	{
		_ = Take();
		return true;
	}

	private bool ParseTitleOrAccessibility()
	{
		var token = Take();
		var text = _text.Slice(token.Start, token.Length);
		_value.Truncate(0);
		switch (token.Kind)
		{
			case Kind.AccDescr:
				CommonTerminals.AccDescrValue(text, ref _value);
				_document.AccessibilityDescription = Store();
				break;
			case Kind.AccTitle:
				CommonTerminals.AccTitleValue(text, ref _value);
				_document.AccessibilityTitle = Store();
				break;
			default:
				CommonTerminals.TitleValue(text, ref _value);
				_document.DiagramTitle = Store();
				break;
		}

		return ParseEndOfLine();
	}

	private bool ParseSize()
	{
		_ = Take();
		if (!Expect(Kind.OpenBracket, "'['") || !Expect(Kind.Int, "'INT'"))
		{
			return false;
		}

		var width = Int(_tokens[_at - 1]);
		if (!Expect(Kind.Comma, "','") || !Expect(Kind.Int, "'INT'"))
		{
			return false;
		}

		var height = Int(_tokens[_at - 1]);
		if (!Expect(Kind.CloseBracket, "']'") || !ParseEndOfLine())
		{
			return false;
		}

		_document.Size = new WardleySize(width, height);
		return true;
	}

	private bool ParseEvolution()
	{
		_ = Take();
		var stages = _document.Stages;
		stages.Clear();
		if (!ParseStage(stages))
		{
			return false;
		}

		if (Peek != Kind.Arrow)
		{
			return Fail("Expecting token of type 'ARROW' but found");
		}

		while (Peek == Kind.Arrow)
		{
			_ = Take();
			if (!ParseStage(stages))
			{
				return false;
			}
		}

		if (!ParseEndOfLine())
		{
			return false;
		}

		Counted(stages.Count);
		return true;
	}

	private bool ParseStage(List<WardleyStage> stages)
	{
		if (!NameValue())
		{
			return false;
		}

		var stage = new WardleyStage(Store());
		stages.Add(stage);
		if (Peek == Kind.At)
		{
			_ = Take();
			if (!Expect(Kind.Number, "'WARDLEY_NUMBER'"))
			{
				return false;
			}

			stage.Boundary = Decimal(_tokens[_at - 1]);
		}

		if (Peek != Kind.Slash)
		{
			return true;
		}

		_ = Take();
		if (!NameValue())
		{
			return false;
		}

		stage.SecondName = Store();
		return true;
	}

	private bool ParseAnchor()
	{
		_ = Take();
		if (!NameValue())
		{
			return false;
		}

		var name = Store();
		if (!ParsePosition(out var position) || !ParseEndOfLine())
		{
			return false;
		}

		_document.Anchors.Add(new WardleyAnchor(name, position.Visibility, position.Evolution));
		Counted(1);
		return true;
	}

	private bool ParseComponent()
	{
		_ = Take();
		if (!NameValue())
		{
			return false;
		}

		var name = Store();
		if (!ParsePosition(out var position))
		{
			return false;
		}

		var component = new WardleyComponent(name, position.Visibility, position.Evolution);
		if (Peek == Kind.Label)
		{
			if (ParseLabel() is not { } label)
			{
				return false;
			}

			component.Label = label;
		}

		if (Peek == Kind.OpenParen && PeekAt(1) == Kind.Strategy)
		{
			_ = Take();
			component.Strategy = Strategy(Take());
			if (!Expect(Kind.CloseParen, "')'"))
			{
				return false;
			}
		}

		if (Peek == Kind.Inertia)
		{
			_ = Take();
			component.Inertia = true;
		}
		else if (Peek == Kind.OpenParen && PeekAt(1) == Kind.Inertia)
		{
			_ = Take();
			_ = Take();
			component.Inertia = true;
			if (!Expect(Kind.CloseParen, "')'"))
			{
				return false;
			}
		}

		if (!ParseEndOfLine())
		{
			return false;
		}

		_document.Components.Add(component);
		Counted(1);
		return true;
	}

	/// <summary><c>Label: KW_LABEL '[' negX?='-'? offsetX=INT ',' negY?='-'? offsetY=INT ']'</c>.</summary>
	private WardleyOffset? ParseLabel()
	{
		_ = Take();
		if (!Expect(Kind.OpenBracket, "'['") || SignedInt() is not { } x || !Expect(Kind.Comma, "','") || SignedInt() is not { } y || !Expect(Kind.CloseBracket, "']'"))
		{
			return null;
		}

		return new WardleyOffset(x, y);
	}

	/// <summary>An optional <c>-</c> and an <c>INT</c>, as <c>populateDb</c> reads them: <c>-1 * offset</c>, so <c>-0</c> is -0.</summary>
	private double? SignedInt()
	{
		var negative = false;
		if (Peek == Kind.Minus)
		{
			_ = Take();
			negative = true;
		}

		if (!Expect(Kind.Int, "'INT'"))
		{
			return null;
		}

		var value = Int(_tokens[_at - 1]);
		return negative ? -1 * value : value;
	}

	private bool ParseLink()
	{
		_ = NameValue();
		var link = new WardleyLink(Store(), "");
		if (Peek == Kind.LinkPort)
		{
			link.FromPort = Port(Take());
		}

		if (Peek is Kind.LinkArrow or Kind.Arrow)
		{
			SetArrow(link, Take());
		}

		if (!NameValue())
		{
			return false;
		}

		link.To = Store();
		if (Peek == Kind.LinkPort)
		{
			link.ToPort = Port(Take());
		}

		if (Peek == Kind.LinkLabel)
		{
			var token = Take();
			_value.Truncate(0);
			_value.AddRange(Trim(_text.Slice(token.Start + 1, token.Length - 1)));
			link.Label = Store();
		}

		if (!ParseEndOfLine())
		{
			return false;
		}

		_document.Links.Add(link);
		Counted(1);
		return true;
	}

	private void SetArrow(WardleyLink link, WardleyToken token)
	{
		var text = _text.Slice(token.Start, token.Length);
		switch (text)
		{
			case "->":
				link.Arrow = WardleyArrow.Plain;
				return;
			case "-->":
				link.Arrow = WardleyArrow.Solid;
				return;
			case "-.->":
				link.Arrow = WardleyArrow.Dashed;
				return;
			case ">":
				link.Arrow = WardleyArrow.Head;
				return;
		}

		var close = text.LastIndexOf('\'');
		_value.Truncate(0);
		_value.AddRange(text[2..close]);
		link.Arrow = WardleyArrow.Flow;
		link.ArrowLabel = Store();
		var flow = text[(close + 1)..];
		link.ArrowFlow = flow switch
		{
			"<>" => WardleyFlow.Both,
			"<" => WardleyFlow.Backward,
			_ => WardleyFlow.Forward,
		};
	}

	private readonly WardleyFlow Port(WardleyToken token)
	{
		var port = _text.Slice(token.Start, token.Length);
		return port switch
		{
			"+<>" => WardleyFlow.Both,
			"+<" => WardleyFlow.Backward,
			_ => WardleyFlow.Forward,
		};
	}

	private bool ParseEvolve()
	{
		_ = Take();
		if (!NameValue())
		{
			return false;
		}

		var name = Store();
		if (!Expect(Kind.Number, "'WARDLEY_NUMBER'"))
		{
			return false;
		}

		var target = Decimal(_tokens[_at - 1]);
		if (!ParseEndOfLine())
		{
			return false;
		}

		_document.Evolves.Add(new WardleyEvolve(name, target));
		Counted(1);
		return true;
	}

	private bool ParsePipeline()
	{
		_ = Take();
		if (!NameValue())
		{
			return false;
		}

		var pipeline = new WardleyPipeline(Store());
		if (!Expect(Kind.OpenBrace, "'{'") || !Expect(Kind.NewLine, "'NEWLINE'"))
		{
			return false;
		}

		SkipNewLines();
		do
		{
			if (!Expect(Kind.Component, "'KW_COMPONENT'") || !NameValue())
			{
				return false;
			}

			var name = Store();
			if (!Expect(Kind.OpenBracket, "'['") || !Expect(Kind.Number, "'WARDLEY_NUMBER'"))
			{
				return false;
			}

			var component = new WardleyPipelineComponent(name, Decimal(_tokens[_at - 1]));
			if (!Expect(Kind.CloseBracket, "']'"))
			{
				return false;
			}

			if (Peek == Kind.Label)
			{
				if (ParseLabel() is not { } label)
				{
					return false;
				}

				component.Label = label;
			}

			if (!ParseEndOfLine())
			{
				return false;
			}

			pipeline.Components.Add(component);
			Counted(1);
		}
		while (Peek == Kind.Component);

		if (!Expect(Kind.CloseBrace, "'}'") || !ParseEndOfLine())
		{
			return false;
		}

		_document.Pipelines.Add(pipeline);
		Counted(1);
		return true;
	}

	private bool ParseNote()
	{
		_ = Take();
		if (!Expect(Kind.String, "'STRING'"))
		{
			return false;
		}

		var text = StringValue(_tokens[_at - 1]);
		if (!ParsePosition(out var position) || !ParseEndOfLine())
		{
			return false;
		}

		_document.Notes.Add(new WardleyNote(text, position.Visibility, position.Evolution));
		Counted(1);
		return true;
	}

	private bool ParseAnnotations()
	{
		_ = Take();
		if (!Expect(Kind.OpenBracket, "'['") || Coordinate() is not { } x || !Expect(Kind.Comma, "','") || Coordinate() is not { } y || !Expect(Kind.CloseBracket, "']'") || !ParseEndOfLine())
		{
			return false;
		}

		_document.AnnotationsBox ??= new WardleyPosition(x, y);
		return true;
	}

	private bool ParseAnnotation()
	{
		_ = Take();
		if (!Expect(Kind.Int, "'INT'"))
		{
			return false;
		}

		var number = Int(_tokens[_at - 1]);
		if (!Expect(Kind.Comma, "','") || !Expect(Kind.OpenBracket, "'['") || Coordinate() is not { } x || !Expect(Kind.Comma, "','") || Coordinate() is not { } y || !Expect(Kind.CloseBracket, "']'") || !Expect(Kind.String, "'STRING'"))
		{
			return false;
		}

		var text = StringValue(_tokens[_at - 1]);
		if (!ParseEndOfLine())
		{
			return false;
		}

		_document.Annotations.Add(new WardleyAnnotation(number, x, y, text));
		Counted(1);
		return true;
	}

	/// <summary><c>CoordinateValue: WARDLEY_NUMBER | INT</c>.</summary>
	private double? Coordinate()
	{
		if (Peek == Kind.Number)
		{
			return Decimal(Take());
		}

		if (Peek == Kind.Int)
		{
			return Int(Take());
		}

		_ = Fail("Expecting: one of these possible Token sequences:\n  1. [WARDLEY_NUMBER]\n  2. [INT]\nbut found:");
		return null;
	}

	private bool ParseAccelerator()
	{
		var deaccelerator = Take().Kind == Kind.Deaccelerator;
		if (!NameValue())
		{
			return false;
		}

		var name = Store();
		if (!ParsePosition(out var position) || !ParseEndOfLine())
		{
			return false;
		}

		(deaccelerator ? _document.Deaccelerators : _document.Accelerators).Add(new WardleyAccelerator(name, position.Visibility, position.Evolution));
		Counted(1);
		return true;
	}

	/// <summary><c>'[' WARDLEY_NUMBER ',' WARDLEY_NUMBER ']'</c>.</summary>
	private bool ParsePosition(out WardleyPosition position)
	{
		position = default;
		if (!Expect(Kind.OpenBracket, "'['") || !Expect(Kind.Number, "'WARDLEY_NUMBER'"))
		{
			return false;
		}

		var visibility = Decimal(_tokens[_at - 1]);
		if (!Expect(Kind.Comma, "','") || !Expect(Kind.Number, "'WARDLEY_NUMBER'"))
		{
			return false;
		}

		var evolution = Decimal(_tokens[_at - 1]);
		if (!Expect(Kind.CloseBracket, "']'"))
		{
			return false;
		}

		position = new WardleyPosition(visibility, evolution);
		return true;
	}

	/// <summary>
	/// <c>(STRING | ID | NAME_WITH_SPACES)</c>: takes the token and writes its value to <see cref="_value"/>, the text
	/// between the quotes with its escapes read for a <c>STRING</c>, and the token's text for the others.
	/// </summary>
	private bool NameValue()
	{
		if (Peek is not (Kind.String or Kind.Id or Kind.Name))
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [STRING]\n  2. [ID]\n  3. [NAME_WITH_SPACES]\nbut found:");
		}

		var token = Take();
		var text = _text.Slice(token.Start, token.Length);
		_value.Truncate(0);
		if (token.Kind == Kind.String)
		{
			CommonTerminals.StringValue(text, ref _value);
		}
		else
		{
			_value.AddRange(text);
		}

		return true;
	}

	private string StringValue(WardleyToken token)
	{
		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(token.Start, token.Length), ref _value);
		return Store();
	}

	private readonly WardleyStrategy Strategy(WardleyToken token) =>
		_text[token.Start] switch
		{
			'o' => WardleyStrategy.Outsource,
			'm' => WardleyStrategy.Market,
			_ => token.Length == "buy".Length ? WardleyStrategy.Buy : WardleyStrategy.Build,
		};

	/// <summary>langium's <c>convertInt</c>, <c>parseInt</c>, which reads a long run of digits as the nearest double.</summary>
	private readonly double Int(WardleyToken token) =>
		double.Parse(_text.Slice(token.Start, token.Length), NumberStyles.None, CultureInfo.InvariantCulture);

	/// <summary>langium's <c>convertNumber</c> of <c>WARDLEY_NUMBER</c>, <c>Number</c>.</summary>
	private readonly double Decimal(WardleyToken token) =>
		double.Parse(_text.Slice(token.Start, token.Length), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

	/// <summary>JavaScript's <c>trim</c>.</summary>
	private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		var end = text.Length;
		while (start < end && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}

	private void Counted(int count)
	{
		_elements += count;
		_guard.Elements(_elements, _cursor);
	}

	private bool Expect(Kind kind, string name)
	{
		if (Peek != kind)
		{
			return Fail($"Expecting token of type {name} but found");
		}

		_ = Take();
		return true;
	}

	/// <summary><c>EOL: NEWLINE+ | EOF</c>.</summary>
	private bool ParseEndOfLine()
	{
		if (Peek == Kind.End)
		{
			return true;
		}

		if (Peek != Kind.NewLine)
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [NEWLINE]\n  2. [EOF]\nbut found:");
		}

		SkipNewLines();
		return true;
	}

	private void SkipNewLines()
	{
		while (Peek == Kind.NewLine)
		{
			_ = Take();
		}
	}

	/// <summary><see cref="_value"/> as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store()
	{
		var value = _value.AsSpan();
		if (!FlowchartText.HasPlaceholder(value))
		{
			return value.ToString();
		}

		_restored.Truncate(0);
		FlowchartText.Restore(value, ref _restored);
		return _restored.AsSpan().ToString();
	}

	private bool Fail(string message)
	{
		if (_error is null)
		{
			_error = message;
			_errorAt = _at;
		}

		return false;
	}

	/// <summary>Adds the errors as langium's <c>MermaidParseError</c> writes them.</summary>
	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context, string? lexerError)
	{
		string? parserError = null;
		if (_error is not null)
		{
			var token = _tokens[_errorAt];
			var (line, column) = TextPosition.Of(_text, token.Start);
			var image = token.Kind == Kind.End ? "EOF" : _text.Slice(token.Start, token.Length).ToString();
			parserError = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}, column {column}: {_error} `{image}`.");
		}

		var refused = _error is null ? default : _tokens[_errorAt];
		LangiumError.Add(context, $"Parsing failed: {lexerError} {parserError}".Trim(), source, _text, lexerError, _error is null ? -1 : refused.Start, refused.Length);
	}
}
