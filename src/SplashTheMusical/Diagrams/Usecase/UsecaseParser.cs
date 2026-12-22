// Upstream grammar: packages/mermaid/src/diagrams/usecase/parser/usecase.parser.ts
// Upstream grammar: packages/mermaid/src/diagrams/usecase/parser/usecase.visitor.ts
// Upstream grammar: packages/mermaid/src/diagrams/usecase/parser/usecase.chevrotain.ts
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Usecase.UsecaseTokenKind;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The parser of <c>usecase.parser.ts</c> at mermaid 12.3.0, a chevrotain <c>CstParser</c>, with the model the visitor
/// of <c>usecase.visitor.ts</c> builds. Its rules, with <c>[]</c> for an option and <c>*</c> and <c>+</c> for repetition:
/// <code>
/// start: USECASE lineEnd line*
/// line: blankLine | commentLine | statement
/// statement: accTitleStatement | accDescrStatement | directionStatement | actorStatement | systemBoundaryStatement
///     | noteStatement | jsonStatement | classDefStatement | classStatement | styleStatement
///     | metadataAssignmentStatement | entityStatement
/// actorStatement: ACTOR actorItem [(COMMA actorItem)+ | relationTail] lineEnd
/// actorItem: actorName [metadata] [stereotype] [classSuffix]
/// actorName: IDENTIFIER [LPAREN nodeLabel RPAREN] | PLAIN_STRING | MARKDOWN_STRING
/// entityStatement: entityName [relationTail] lineEnd
/// entityName: (IDENTIFIER [LPAREN nodeLabel RPAREN | LBRACKET nodeLabel RBRACKET] | PLAIN_STRING | MARKDOWN_STRING)
///     [metadata] [stereotype] [classSuffix]
/// nodeLabel: PLAIN_STRING | MARKDOWN_STRING | LABEL_TEXT+
/// relationTail: [IDENTIFIER AT] arrow entityName
/// arrow: DEPENDENCY_ARROW COLON (INCLUDE | EXTEND) | GENERALIZATION | FORWARD_SOLID
///     | BACKWARD_SOLID [edgeLabel MARKERLESS_SOLID] | MARKERLESS_SOLID [edgeLabel (FORWARD_SOLID | MARKERLESS_SOLID
///     | FORWARD_CIRCLE | FORWARD_CROSS)] | FORWARD_CIRCLE | BACKWARD_CIRCLE [edgeLabel MARKERLESS_SOLID] | FORWARD_CROSS
///     | BACKWARD_CROSS [edgeLabel MARKERLESS_SOLID]
/// metadata: METADATA_START NEWLINE* [metadataProperty (metadataSeparator metadataProperty)* [COMMA] NEWLINE*] RBRACE
/// metadataProperty: (IDENTIFIER | PLAIN_STRING) COLON (IDENTIFIER | PLAIN_STRING | TRUE | FALSE)
/// metadataSeparator: COMMA NEWLINE* | NEWLINE+ [COMMA] NEWLINE*
/// systemBoundaryStatement: SYSTEM_BOUNDARY systemBoundaryName [metadata] [classSuffix] lineEnd
///     (blankLine | commentLine | actorDeclarationOnly | entityName lineEnd)* END lineEnd
/// actorDeclarationOnly: ACTOR actorItem (COMMA actorItem)* lineEnd
/// metadataAssignmentStatement: (IDENTIFIER | PLAIN_STRING | MARKDOWN_STRING) metadata lineEnd
/// noteStatement: NOTE FOR IDENTIFIER nodeLabel lineEnd
/// stereotype: STEREOTYPE_START STEREOTYPE_TEXT STEREOTYPE_END
/// classSuffix: CLASS_SEPARATOR IDENTIFIER (COMMA IDENTIFIER)*
/// jsonStatement: JSON_DECLARATION_START JSON_OBJECT_LITERAL [classSuffix] lineEnd
/// classDefStatement: CLASS_DEF IDENTIFIER (COMMA IDENTIFIER)* styles lineEnd
/// classStatement: CLASS IDENTIFIER (COMMA IDENTIFIER)* IDENTIFIER (COMMA IDENTIFIER)* lineEnd
/// styleStatement: STYLE IDENTIFIER styles lineEnd
/// styles: styleValue (COMMA styleValue)*
/// styleValue: (Word | CSS_IDENTIFIER | MARKERLESS_SOLID Word) COLON styleComponent+
/// </code>
/// chevrotain picks an alternative from at most three tokens of lookahead within the rule, without backtracking, so a
/// repetition takes every <c>COMMA</c> it can and an unexpected token refuses the source. Gates decide the rest: a
/// statement whose second token is <c>@{</c> is a metadata assignment, an entity cannot start with a PlantUML keyword
/// such as <c>package</c>, and an arrow takes a label only when label tokens and the arrow's second half follow it.
/// The text is prepared as mermaid.js prepares it for every parser, by <see cref="FlowchartText.Prepare"/>. Then
/// <see cref="UsecaseModelBuilder"/> refuses what <c>usecaseModelBuilder.ts</c> refuses.
/// </summary>
internal ref struct UsecaseParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<UsecaseToken> _tokens;
	private readonly UsecaseDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private int _elements;

	private PooledStringTable _ids;
	private PooledList<UsecaseStatement> _statements;
	private PooledList<UsecaseStatement> _children;
	private PooledList<UsecaseNode> _actors;
	private PooledList<UsecaseProperty> _properties;
	private PooledList<string> _names;
	private PooledChars _scratch;

	private UsecaseParser(ReadOnlySpan<char> text, ReadOnlySpan<UsecaseToken> tokens, DiagramParseContext context, UsecaseDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static UsecaseDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<UsecaseToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var unmatched = UsecaseLexer.Lex(text.AsSpan(), ref tokens);
			if (unmatched >= 0)
			{
				var (line, column) = TextPosition.Of(text.AsSpan(), unmatched);
				context.AddError(
					string.Create(CultureInfo.InvariantCulture, $"Error lexing usecase diagram: unexpected character: ->{text[unmatched]}<- at offset: {unmatched}"),
					line + BodyLine(source, context) - 1,
					column,
					1);
				return null;
			}

			var document = new UsecaseDocument();
			var parser = new UsecaseParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				document.Statements.AddRange(parser._statements.AsSpan());
			}
			finally
			{
				parser.Dispose();
			}

			if (UsecaseModelBuilder.Check(document) is { } problem)
			{
				context.AddError(problem, BodyLine(source, context), 1);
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

	private static int BodyLine(ReadOnlySpan<char> source, DiagramParseContext context) => TextPosition.Of(source, context.BodyStart).Line;

	private void Dispose()
	{
		_ids.Dispose();
		_statements.Dispose();
		_children.Dispose();
		_actors.Dispose();
		_properties.Dispose();
		_names.Dispose();
		_scratch.Dispose();
	}

	private readonly UsecaseToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	/// <summary>The token <paramref name="ahead"/> places after the current one, or the end.</summary>
	private readonly UsecaseToken Ahead(int ahead) => _tokens[Math.Min(_at + ahead, _tokens.Length - 1)];

	private UsecaseToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool Expect(Kind kind, string name, out UsecaseToken token)
	{
		token = Current;
		if (Peek != kind)
		{
			return Fail(name);
		}

		_ = Take();
		return true;
	}

	/// <summary><c>lineEnd</c>: a line break, or the end, which is not taken.</summary>
	private bool LineEnd()
	{
		if (Peek == Kind.NewLine)
		{
			_ = Take();
			return true;
		}

		return Peek == Kind.Eof || Fail("NEWLINE or EOF");
	}

	private bool ParseStart()
	{
		if (!Expect(Kind.Usecase, "USECASE", out _) || !LineEnd())
		{
			return false;
		}

		while (StartsLine(Peek))
		{
			if (!ParseLine())
			{
				return false;
			}

			Statement();
		}

		return Peek == Kind.Eof || Fail("EOF");
	}

	private void Statement()
	{
		_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
		_guard.Statement(_cursor);
	}

	private static bool StartsLine(Kind kind) => kind is Kind.NewLine or Kind.Comment or Kind.AccTitleLine or Kind.AccDescrLine
		or Kind.AccDescrBlock or Kind.Direction or Kind.Actor or Kind.SystemBoundary or Kind.Note or Kind.JsonDeclarationStart
		or Kind.ClassDef or Kind.Class or Kind.Style or Kind.Identifier or Kind.PlainString or Kind.MarkdownString;

	private static bool StartsRelationTail(Kind kind) => kind is Kind.Identifier or Kind.DependencyArrow or Kind.Generalization
		or Kind.ForwardSolid or Kind.BackwardSolid or Kind.MarkerlessSolid or Kind.ForwardCircle or Kind.BackwardCircle
		or Kind.ForwardCross or Kind.BackwardCross;

	private static bool IsName(Kind kind) => kind is Kind.Identifier or Kind.PlainString or Kind.MarkdownString;

	private bool ParseLine()
	{
		switch (Peek)
		{
			case Kind.NewLine:
				_ = Take();
				return true;
			case Kind.Comment:
				_ = Take();
				return LineEnd();
			default:
				return ParseStatement();
		}
	}

	private bool ParseStatement()
	{
		switch (Peek)
		{
			case Kind.AccTitleLine:
				{
					var line = Take().Text(_text);
					_document.AccessibilityTitle = Plain(Trim(line[(line.IndexOf(':') + 1)..]));
					return LineEnd();
				}

			case Kind.AccDescrLine:
				{
					var line = Take().Text(_text);
					_document.AccessibilityDescription = Plain(Trim(line[(line.IndexOf(':') + 1)..]));
					return LineEnd();
				}

			case Kind.AccDescrBlock:
				{
					var block = Take().Text(_text);
					_document.AccessibilityDescription = Plain(Trim(block[(block.IndexOf('{') + 1)..block.LastIndexOf('}')]));
					return LineEnd();
				}

			case Kind.Direction:
				return ParseDirection();
			case Kind.Actor:
				return ParseActorStatement();
			case Kind.SystemBoundary:
				return ParseBoundary();
			case Kind.Note:
				return ParseNote();
			case Kind.JsonDeclarationStart:
				return ParseJson();
			case Kind.ClassDef:
				return ParseClassDef();
			case Kind.Class:
				return ParseClass();
			case Kind.Style:
				return ParseStyle();
			case Kind.Identifier or Kind.PlainString or Kind.MarkdownString when Ahead(1).Kind == Kind.MetadataStart:
				return ParseMetadataStatement();
			case Kind.Identifier when IsPlantUmlKeyword(Current.Text(_text)):
				return Fail("a statement");
			case Kind.Identifier or Kind.PlainString or Kind.MarkdownString:
				return ParseEntityStatement();
			default:
				return Fail("a statement");
		}
	}

	/// <summary><c>forbiddenPlantUmlStatements</c>, which no entity statement may start with, in any case.</summary>
	private static bool IsPlantUmlKeyword(ReadOnlySpan<char> word) =>
		word.Equals("allowmixing", StringComparison.OrdinalIgnoreCase) || word.Equals("newpage", StringComparison.OrdinalIgnoreCase)
		|| word.Equals("package", StringComparison.OrdinalIgnoreCase) || word.Equals("rectangle", StringComparison.OrdinalIgnoreCase)
		|| word.Equals("skinparam", StringComparison.OrdinalIgnoreCase);

	private bool ParseDirection()
	{
		_ = Take();
		UsecaseDirection direction;
		switch (Peek)
		{
			case Kind.Td:
				direction = UsecaseDirection.TD;
				break;
			case Kind.Tb:
				direction = UsecaseDirection.TB;
				break;
			case Kind.Bt:
				direction = UsecaseDirection.BT;
				break;
			case Kind.Lr:
				direction = UsecaseDirection.LR;
				break;
			case Kind.Rl:
				direction = UsecaseDirection.RL;
				break;
			default:
				return Fail("TD, TB, BT, LR or RL");
		}

		_ = Take();
		_statements.Add(new UsecaseDirectionStatement { Direction = direction });
		return LineEnd();
	}

	private bool ParseActorStatement()
	{
		_ = Take();
		_actors.Truncate(0);
		if (!ParseActorItem())
		{
			return false;
		}

		UsecaseRelation? relation = null;
		if (Peek == Kind.Comma)
		{
			while (Peek == Kind.Comma)
			{
				_ = Take();
				if (!ParseActorItem())
				{
					return false;
				}
			}
		}
		else if (StartsRelationTail(Peek) && !ParseRelationTail(out relation))
		{
			return false;
		}

		var statement = new UsecaseActorStatement { Relation = relation };
		statement.Actors.AddRange(_actors.AsSpan());
		_statements.Add(statement);
		return LineEnd();
	}

	/// <summary><c>actorItem</c>, added to <see cref="_actors"/>.</summary>
	private bool ParseActorItem()
	{
		var node = new UsecaseNode();
		Count();
		if (Peek == Kind.Identifier)
		{
			node.Id = Id(Take());
			if (Peek == Kind.LeftParen)
			{
				_ = Take();
				if (!ParseLabel(out var label) || !Expect(Kind.RightParen, "RPAREN", out _))
				{
					return false;
				}

				node.Label = label;
			}
		}
		else if (Peek is Kind.PlainString or Kind.MarkdownString)
		{
			node.Label = StringText(Take());
		}
		else
		{
			return Fail("IDENTIFIER, PLAIN_STRING or MARKDOWN_STRING");
		}

		if (!ParseSuffixes(node, stereotype: true))
		{
			return false;
		}

		_actors.Add(node);
		return true;
	}

	/// <summary>
	/// <c>entityName</c>, or <c>systemBoundaryName</c> with <paramref name="boundary"/>, which reads no metadata,
	/// stereotype or classes.
	/// </summary>
	private bool ParseEntityName(out UsecaseNode node, bool boundary = false)
	{
		node = new UsecaseNode();
		Count();
		if (Peek == Kind.Identifier)
		{
			node.Id = Id(Take());
			if (Peek is Kind.LeftParen or Kind.LeftBracket)
			{
				var square = Take().Kind == Kind.LeftBracket;
				if (!ParseLabel(out var label) || !Expect(square ? Kind.RightBracket : Kind.RightParen, square ? "RBRACKET" : "RPAREN", out _))
				{
					return false;
				}

				node.Label = label;
				node.Square = square;
			}
		}
		else if (Peek is Kind.PlainString or Kind.MarkdownString)
		{
			node.Label = StringText(Take());
		}
		else
		{
			return Fail("IDENTIFIER, PLAIN_STRING or MARKDOWN_STRING");
		}

		return boundary || ParseSuffixes(node, stereotype: true);
	}

	/// <summary>The optional metadata, stereotype and classes after a name, in that order.</summary>
	private bool ParseSuffixes(UsecaseNode node, bool stereotype)
	{
		if (Peek == Kind.MetadataStart)
		{
			if (!ParseMetadata())
			{
				return false;
			}

			node.Metadata = _properties.ToList();
		}

		if (stereotype && Peek == Kind.StereotypeStart)
		{
			_ = Take();
			if (!Expect(Kind.StereotypeText, "STEREOTYPE_TEXT", out var text) || !Expect(Kind.StereotypeEnd, "STEREOTYPE_END", out _))
			{
				return false;
			}

			node.Stereotype = Plain(Trim(text.Text(_text)));
		}

		return Peek != Kind.ClassSeparator || ParseClassSuffix(node.Classes);
	}

	/// <summary><c>classSuffix</c>: every class after <c>:::</c>, each <c>COMMA</c> taken as the start of another.</summary>
	private bool ParseClassSuffix(List<string> classes)
	{
		_ = Take();
		_names.Truncate(0);
		if (!Expect(Kind.Identifier, "IDENTIFIER", out var first))
		{
			return false;
		}

		_names.Add(Id(first));
		while (Peek == Kind.Comma)
		{
			_ = Take();
			if (!Expect(Kind.Identifier, "IDENTIFIER", out var next))
			{
				return false;
			}

			_names.Add(Id(next));
		}

		classes.AddRange(_names.AsSpan());
		return true;
	}

	/// <summary><c>nodeLabel</c> and <c>edgeLabel</c>: a string, or unquoted label tokens as the source spells them.</summary>
	private bool ParseLabel(out UsecaseText label)
	{
		label = null!;
		if (Peek is Kind.PlainString or Kind.MarkdownString)
		{
			label = StringText(Take());
			return true;
		}

		if (!Current.IsLabelText)
		{
			return Fail("PLAIN_STRING, MARKDOWN_STRING or LABEL_TEXT");
		}

		var start = Current.Start;
		var end = start;
		while (Current.IsLabelText)
		{
			end = Take().End;
		}

		label = new UsecaseText(Plain(_text[start..end]));
		return true;
	}

	/// <summary>The text of a <c>PLAIN_STRING</c> or <c>MARKDOWN_STRING</c>, without its delimiters.</summary>
	private UsecaseText StringText(UsecaseToken token)
	{
		var text = token.Text(_text);
		return token.Kind == Kind.MarkdownString ? new UsecaseText(Plain(text[2..^2]), Markdown: true) : new UsecaseText(Plain(text[1..^1]));
	}

	private bool ParseEntityStatement()
	{
		if (!ParseEntityName(out var node))
		{
			return false;
		}

		UsecaseRelation? relation = null;
		if (StartsRelationTail(Peek) && !ParseRelationTail(out relation))
		{
			return false;
		}

		_statements.Add(new UsecaseNodeStatement { Node = node, Relation = relation });
		return LineEnd();
	}

	private bool ParseRelationTail(out UsecaseRelation relation)
	{
		relation = null!;
		string? id = null;
		if (Peek == Kind.Identifier && Ahead(1).Kind == Kind.At)
		{
			id = Id(Take());
			_ = Take();
		}

		var type = UsecaseRelationshipType.Association;
		var arrow = UsecaseArrowType.SolidArrow;
		UsecaseText? label = null;
		var length = 1;
		var token = Current;
		switch (Peek)
		{
			case Kind.DependencyArrow:
				_ = Take();
				if (!Expect(Kind.Colon, "COLON", out _))
				{
					return false;
				}

				if (Peek is not Kind.Include and not Kind.Extend)
				{
					return Fail("INCLUDE or EXTEND");
				}

				type = Take().Kind == Kind.Include ? UsecaseRelationshipType.Include : UsecaseRelationshipType.Extend;
				break;
			case Kind.Generalization:
				_ = Take();
				type = UsecaseRelationshipType.Generalization;
				break;
			case Kind.ForwardSolid:
				length = Minlen(Take());
				break;
			case Kind.BackwardSolid:
				_ = Take();
				arrow = UsecaseArrowType.BackArrow;
				if (token.Text(_text) is "<--" && HasLabeledRight(Kind.MarkerlessSolid, Kind.MarkerlessSolid))
				{
					if (!ParseLabel(out label) || !Expect(Kind.MarkerlessSolid, "MARKERLESS_SOLID", out token))
					{
						return false;
					}
				}

				length = Minlen(token);
				break;
			case Kind.MarkerlessSolid:
				_ = Take();
				arrow = UsecaseArrowType.LineSolid;
				if (token.Text(_text) is "--" && HasLabeledRight(Kind.ForwardSolid, Kind.MarkerlessSolid, Kind.ForwardCircle, Kind.ForwardCross))
				{
					if (!ParseLabel(out label))
					{
						return false;
					}

					if (Peek is not Kind.ForwardSolid and not Kind.MarkerlessSolid and not Kind.ForwardCircle and not Kind.ForwardCross)
					{
						return Fail("FORWARD_SOLID, MARKERLESS_SOLID, FORWARD_CIRCLE or FORWARD_CROSS");
					}

					token = Take();
					arrow = token.Kind switch
					{
						Kind.ForwardSolid => UsecaseArrowType.SolidArrow,
						Kind.ForwardCircle => UsecaseArrowType.CircleArrow,
						Kind.ForwardCross => UsecaseArrowType.CrossArrow,
						_ => UsecaseArrowType.LineSolid,
					};
				}

				length = arrow is UsecaseArrowType.SolidArrow or UsecaseArrowType.LineSolid ? Minlen(token) : 1;
				break;
			case Kind.ForwardCircle:
				_ = Take();
				arrow = UsecaseArrowType.CircleArrow;
				break;
			case Kind.ForwardCross:
				_ = Take();
				arrow = UsecaseArrowType.CrossArrow;
				break;
			case Kind.BackwardCircle or Kind.BackwardCross:
				arrow = Take().Kind == Kind.BackwardCircle ? UsecaseArrowType.CircleArrowReversed : UsecaseArrowType.CrossArrowReversed;
				if (HasLabeledRight(Kind.MarkerlessSolid, Kind.MarkerlessSolid)
					&& (!ParseLabel(out label) || !Expect(Kind.MarkerlessSolid, "MARKERLESS_SOLID", out _)))
				{
					return false;
				}

				break;
			default:
				return Fail("an arrow");
		}

		if (!ParseEntityName(out var target))
		{
			return false;
		}

		relation = new UsecaseRelation { Id = id, Type = type, Arrow = arrow, Label = label, Length = length, Target = target };
		return true;
	}

	/// <summary>
	/// <c>hasLabeledRight</c>: whether label tokens and strings start here and the first other token is one of the
	/// arrow halves. The parser of the second half follows its label, and the label ends at the first token that is not
	/// label text.
	/// </summary>
	private readonly bool HasLabeledRight(Kind first, Kind second, Kind third = Kind.MarkerlessSolid, Kind fourth = Kind.MarkerlessSolid)
	{
		if (!Current.IsLabel)
		{
			return false;
		}

		for (var ahead = 1; ; ahead++)
		{
			var token = Ahead(ahead);
			if (token.Kind == first || token.Kind == second || token.Kind == third || token.Kind == fourth)
			{
				return true;
			}

			if (!token.IsLabel)
			{
				return false;
			}
		}
	}

	/// <summary><c>solidMinlen</c>: one less than the dashes, and at least 1.</summary>
	private readonly int Minlen(UsecaseToken token) => Math.Max(1, token.Text(_text).Count('-') - 1);

	/// <summary><c>metadata</c>, its properties left in <see cref="_properties"/>.</summary>
	private bool ParseMetadata()
	{
		_ = Take();
		SkipLines();
		_properties.Truncate(0);
		if (Peek is Kind.Identifier or Kind.PlainString)
		{
			if (!ParseProperty())
			{
				return false;
			}

			while (StartsSeparator())
			{
				if (Take().Kind == Kind.Comma)
				{
					SkipLines();
				}
				else
				{
					SkipLines();
					if (Peek == Kind.Comma)
					{
						_ = Take();
					}

					SkipLines();
				}

				if (!ParseProperty())
				{
					return false;
				}
			}

			if (Peek == Kind.Comma)
			{
				_ = Take();
			}

			SkipLines();
		}

		return Expect(Kind.RightBrace, "RBRACE", out _);
	}

	private void SkipLines()
	{
		while (Peek == Kind.NewLine)
		{
			_ = Take();
		}
	}

	/// <summary>
	/// Whether <c>(metadataSeparator metadataProperty)*</c> takes another turn. chevrotain decides on up to three tokens,
	/// and where three tokens fit both another property and the end, as <c>, NEWLINE NEWLINE</c> does, it takes the turn.
	/// </summary>
	private readonly bool StartsSeparator()
	{
		var first = Peek;
		var second = Ahead(1).Kind;
		var third = Ahead(2).Kind;
		var startsProperty = second is Kind.Identifier or Kind.PlainString;
		return first switch
		{
			Kind.Comma => startsProperty || (second == Kind.NewLine && third is Kind.NewLine or Kind.Identifier or Kind.PlainString),
			Kind.NewLine => startsProperty || second == Kind.Comma
				|| (second == Kind.NewLine && third is Kind.NewLine or Kind.Comma or Kind.Identifier or Kind.PlainString),
			_ => false,
		};
	}

	private bool ParseProperty()
	{
		string key;
		if (Peek == Kind.Identifier)
		{
			key = Id(Take());
		}
		else if (Peek == Kind.PlainString)
		{
			key = Plain(Take().Text(_text)[1..^1]);
		}
		else
		{
			return Fail("IDENTIFIER or PLAIN_STRING");
		}

		if (!Expect(Kind.Colon, "COLON", out _))
		{
			return false;
		}

		var value = Peek switch
		{
			Kind.Identifier => new UsecaseProperty(key, Id(Current)),
			Kind.PlainString => new UsecaseProperty(key, Plain(Current.Text(_text)[1..^1])),
			Kind.True => new UsecaseProperty(key, true),
			Kind.False => new UsecaseProperty(key, false),
			_ => null,
		};
		if (value is null)
		{
			return Fail("IDENTIFIER, PLAIN_STRING, TRUE or FALSE");
		}

		_ = Take();
		_properties.Add(value);
		return true;
	}

	private bool ParseBoundary()
	{
		_ = Take();
		if (!ParseEntityName(out var boundary, boundary: true) || !ParseSuffixes(boundary, stereotype: false) || !LineEnd())
		{
			return false;
		}

		_children.Truncate(0);
		while (true)
		{
			if (Peek == Kind.NewLine)
			{
				_ = Take();
			}
			else if (Peek == Kind.Comment)
			{
				_ = Take();
				if (!LineEnd())
				{
					return false;
				}
			}
			else if (Peek == Kind.Actor)
			{
				_ = Take();
				_actors.Truncate(0);
				if (!ParseActorItem())
				{
					return false;
				}

				while (Peek == Kind.Comma)
				{
					_ = Take();
					if (!ParseActorItem())
					{
						return false;
					}
				}

				var actors = new UsecaseActorStatement();
				actors.Actors.AddRange(_actors.AsSpan());
				_children.Add(actors);
				if (!LineEnd())
				{
					return false;
				}
			}
			else if (IsName(Peek))
			{
				if (!ParseEntityName(out var node))
				{
					return false;
				}

				_children.Add(new UsecaseNodeStatement { Node = node });
				if (!LineEnd())
				{
					return false;
				}
			}
			else
			{
				break;
			}

			Statement();
		}

		if (!Expect(Kind.End, "END", out _))
		{
			return false;
		}

		var statement = new UsecaseBoundaryStatement { Boundary = boundary };
		statement.Children.AddRange(_children.AsSpan());
		_statements.Add(statement);
		return LineEnd();
	}

	private bool ParseMetadataStatement()
	{
		var target = Take();
		var statement = new UsecaseMetadataStatement();
		if (target.Kind == Kind.Identifier)
		{
			statement.Id = Id(target);
		}
		else
		{
			statement.Name = StringText(target);
		}

		if (!ParseMetadata())
		{
			return false;
		}

		statement.Properties.AddRange(_properties.AsSpan());
		_statements.Add(statement);
		return LineEnd();
	}

	private bool ParseNote()
	{
		_ = Take();
		if (!Expect(Kind.For, "FOR", out _) || !Expect(Kind.Identifier, "IDENTIFIER", out var target) || !ParseLabel(out var label))
		{
			return false;
		}

		_statements.Add(new UsecaseNoteStatement { Target = Id(target), Text = label });
		return LineEnd();
	}

	private bool ParseJson()
	{
		var start = Take().Text(_text);
		var idStart = 4;
		while (start[idStart] is ' ' or '\t')
		{
			idStart++;
		}

		var idEnd = idStart;
		while (UsecaseLexer.IsWordChar(start[idEnd]))
		{
			idEnd++;
		}

		if (!Expect(Kind.JsonObjectLiteral, "JSON_OBJECT_LITERAL", out var literal))
		{
			return false;
		}

		var json = literal.Text(_text);
		if (UsecaseJson.Check(json, _guard) is { } problem)
		{
			_errorAt = _at - 1;
			_expected = problem;
			return false;
		}

		var statement = new UsecaseJsonStatement { Id = Id(start[idStart..idEnd]), Json = Plain(json) };
		Count();
		if (Peek == Kind.ClassSeparator && !ParseClassSuffix(statement.Classes))
		{
			return false;
		}

		_statements.Add(statement);
		return LineEnd();
	}

	private bool ParseClassDef()
	{
		_ = Take();
		var statement = new UsecaseClassDefStatement();
		if (!ParseIdList(statement.Names) || !ParseStyles(statement.Styles))
		{
			return false;
		}

		_statements.Add(statement);
		return LineEnd();
	}

	private bool ParseClass()
	{
		_ = Take();
		var statement = new UsecaseClassStatement();
		if (!ParseIdList(statement.Targets) || !ParseIdList(statement.Classes))
		{
			return false;
		}

		_statements.Add(statement);
		return LineEnd();
	}

	/// <summary><c>IDENTIFIER (COMMA IDENTIFIER)*</c>.</summary>
	private bool ParseIdList(List<string> ids)
	{
		_names.Truncate(0);
		if (!Expect(Kind.Identifier, "IDENTIFIER", out var first))
		{
			return false;
		}

		_names.Add(Id(first));
		while (Peek == Kind.Comma)
		{
			_ = Take();
			if (!Expect(Kind.Identifier, "IDENTIFIER", out var next))
			{
				return false;
			}

			_names.Add(Id(next));
		}

		ids.AddRange(_names.AsSpan());
		return true;
	}

	private bool ParseStyle()
	{
		_ = Take();
		if (!Expect(Kind.Identifier, "IDENTIFIER", out var target))
		{
			return false;
		}

		var statement = new UsecaseStyleStatement { Target = Id(target) };
		if (!ParseStyles(statement.Styles))
		{
			return false;
		}

		_statements.Add(statement);
		return LineEnd();
	}

	/// <summary><c>styles</c>: each <c>styleValue</c> as the source spells it, with <c>\,</c> read as <c>,</c>.</summary>
	private bool ParseStyles(List<string> styles)
	{
		_names.Truncate(0);
		do
		{
			if (_names.Count > 0)
			{
				_ = Take();
			}

			var start = Current.Start;
			if (Current.IsWord || Peek == Kind.CssIdentifier)
			{
				_ = Take();
			}
			else if (Peek == Kind.MarkerlessSolid)
			{
				_ = Take();
				if (!Current.IsWord)
				{
					return Fail("Word");
				}

				_ = Take();
			}
			else
			{
				return Fail("Word, CSS_IDENTIFIER or MARKERLESS_SOLID");
			}

			if (!Expect(Kind.Colon, "COLON", out _))
			{
				return false;
			}

			if (!IsStyleComponent(Current))
			{
				return Fail("a style value");
			}

			var end = start;
			while (IsStyleComponent(Current))
			{
				end = Take().End;
			}

			_names.Add(StyleText(_text[start..end]));
		}
		while (Peek == Kind.Comma);

		styles.AddRange(_names.AsSpan());
		return true;
	}

	private static bool IsStyleComponent(UsecaseToken token) => token.IsWord || token.Kind is Kind.PlainString or Kind.Number
		or Kind.HashColor or Kind.CssIdentifier or Kind.CssEscapedComma or Kind.Dash or Kind.Dot or Kind.Percent
		or Kind.CssPunctuation or Kind.Colon or Kind.LeftParen or Kind.RightParen or Kind.LeftBracket or Kind.RightBracket
		or Kind.LeftBrace or Kind.RightBrace or Kind.At or Kind.MarkerlessSolid;

	private string StyleText(ReadOnlySpan<char> text)
	{
		if (text.IndexOf("\\,", StringComparison.Ordinal) < 0)
		{
			return text.ToString();
		}

		_scratch.Truncate(0);
		int at;
		while ((at = text.IndexOf("\\,", StringComparison.Ordinal)) >= 0)
		{
			_scratch.AddRange(text[..at]);
			_scratch.Add(',');
			text = text[(at + 2)..];
		}

		_scratch.AddRange(text);
		return _scratch.AsSpan().ToString();
	}

	private string Id(UsecaseToken token) => Id(token.Text(_text));

	private string Id(ReadOnlySpan<char> id) => _ids[_ids.GetOrAdd(id)];

	private void Count()
	{
		_elements++;
		_guard.Elements(_elements, _cursor);
	}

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

	/// <summary>The text with mermaid.js's entity placeholders turned back into the source's <c>#name;</c>.</summary>
	private string Plain(ReadOnlySpan<char> text)
	{
		if (!FlowchartText.HasPlaceholder(text))
		{
			return text.ToString();
		}

		_scratch.Truncate(0);
		FlowchartText.Restore(text, ref _scratch);
		return _scratch.AsSpan().ToString();
	}

	private bool Fail(string expected)
	{
		if (_expected is null)
		{
			_errorAt = _at;
			_expected = expected;
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var found = token.Kind == Kind.Eof ? "EOF" : token.Text(_text).ToString();
		context.AddError(
			string.Create(CultureInfo.InvariantCulture, $"Error parsing usecase diagram: Expecting {_expected} but found '{found}'"),
			line + BodyLine(source, context) - 1,
			column,
			DiagramParseContext.TokenLength(_text, offset, token.Length));
	}
}
