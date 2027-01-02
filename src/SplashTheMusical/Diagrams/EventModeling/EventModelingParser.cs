// Upstream grammar: packages/parser/src/language/eventmodeling/event-modeling.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.EventModeling.EventModelingTokenKind;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The parser of <c>packages/parser/src/language/eventmodeling/event-modeling.langium</c> at mermaid 12.3.0, over the
/// tokens of <see cref="EventModelingLexer"/>:
/// <code>
/// entry EventModel: 'eventmodeling' (accDescr=EM_ACC_DESCR | accTitle=EM_ACC_TITLE | title=EM_TITLE
///     | modelEntities+=EmModelEntity | frames+=EmFrame | dataEntities+=EmDataEntity | noteEntities+=EmNoteEntity
///     | gwtEntities+=EmGwt)*;
/// EmFrame: EmTimeFrame | EmResetFrame;
/// EmTimeFrame: ('tf' | 'timeframe') name=EM_FI modelEntityType=EmModelEntityType entityIdentifier=QualifiedName
///     ('-&gt;&gt;' sourceFrames+=[EmFrame:EM_FI])* ('[[' dataReference=[EmDataEntity:EM_EID] ']]')? EmDataInline?;
/// EmResetFrame: ('rf' | 'resetframe') ..., as EmTimeFrame;
/// EmModelEntity: 'entity' name=QualifiedName;
/// EmDataEntity: 'data' name=EM_EID EmDataBlock;
/// EmNoteEntity: 'note' sourceFrame=[EmFrame:EM_FI] EmDataBlock;
/// EmGwt: 'gwt' sourceFrame=[EmFrame:EM_FI] 'given' givenStatements+=EmGwtStatement+
///     ('when' whenStatements+=EmGwtStatement+)? 'then' thenStatements+=EmGwtStatement+;
/// EmGwtStatement: EmModelEntityType entityIdentifier=[EmModelEntity:EM_EID];
/// fragment EmDataInline: ('`' dataType=EmDataType '`')? dataInlineValue=EM_DATA_INLINE;
/// fragment EmDataBlock: ('`' dataType=EmDataType '`')? dataBlockValue=EM_DATA_BLOCK;
/// QualifiedName returns string: EM_EID ('.' EM_EID)*;
/// </code>
/// The accessibility and title terminals never match, so mermaid.js refuses those statements. The parse does not link
/// references, so a reference to a name nothing has is kept. <c>setAst</c> in the db then refuses two frames of one
/// name. The text is prepared as mermaid.js prepares a diagram whose db has <c>preserveCommentsWhenParsing</c>, by
/// <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js refuses the parse on any lexer
/// or parser error.
/// </summary>
internal ref struct EventModelingParser
{
	/// <summary>The words of every type, with a <c>@note</c> above a statement.</summary>
	public static AnnotationWords Words { get; } = new("An event model", ["a statement"], []);

	/// <summary>mermaid.js's default <c>maxTextSize</c>, past which <c>Diagram.fromText</c> parses the text without its comments.</summary>
	private const int MaxTextSize = 50000;

	private const string EntityTypes = "Expecting: one of these possible Token sequences:\n  1. [rmo]\n  2. [readmodel]\n  3. [ui]\n  4. [cmd]\n  5. [command]\n  6. [evt]\n  7. [event]\n  8. [pcr]\n  9. [processor]\nbut found:";

	private const string DataTypes = "Expecting: one of these possible Token sequences:\n  1. [json]\n  2. [jsobj]\n  3. [figma]\n  4. [salt]\n  5. [uri]\n  6. [md]\n  7. [html]\n  8. [text]\nbut found:";

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<EventModelingToken> _tokens;
	private readonly EventModelingDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private int _elements;
	private string? _error;
	private int _errorAt;

	// The name token of the first frame whose name an earlier frame has, or a token of length 0.
	private EventModelingToken _duplicate;

	private PooledChars _value;
	private PooledChars _restored;
	private PooledStringTable _ids;
	private PooledStringTable _frames;
	private AnnotationReader _annotations;

	private EventModelingParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<EventModelingToken> tokens, DiagramParseContext context, EventModelingDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, Words);
	}

	public static EventModelingDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<EventModelingToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false, keepComments: body.Length <= MaxTextSize);
			var lexerError = EventModelingLexer.Lex(text.AsSpan(), ref tokens);
			var document = new EventModelingDocument();
			var parser = new EventModelingParser(source, text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseModel() || lexerError is not null)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				if (parser._duplicate.Length > 0)
				{
					parser.ReportDuplicate(source, context);
					return null;
				}

				parser._annotations.Finish(document);
				return document;
			}
			finally
			{
				parser.Dispose();
			}
		}
		finally
		{
			text.Dispose();
			tokens.Dispose();
		}
	}

	private void Dispose()
	{
		_value.Dispose();
		_restored.Dispose();
		_ids.Dispose();
		_frames.Dispose();
		_annotations.Dispose();
	}

	private readonly Kind Peek => _tokens[_at].Kind;

	private EventModelingToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private readonly ReadOnlySpan<char> Image(EventModelingToken token) => _text.Slice(token.Start, token.Length);

	private bool ParseModel()
	{
		if (Peek != Kind.EventModeling)
		{
			return Fail("Expecting keyword 'eventmodeling' but found");
		}

		_annotations.ReadPreamble();
		_ = Take();
		while (true)
		{
			var parsed = Peek switch
			{
				Kind.TimeFrame or Kind.ResetFrame => ParseFrame(),
				Kind.Entity => ParseEntity(),
				Kind.Data => ParseData(),
				Kind.Note => ParseNote(),
				Kind.Gwt => ParseGwt(),
				Kind.End => (bool?)null,
				_ => Fail("Expecting end of file but found"),
			};
			if (parsed is not true)
			{
				return parsed is null;
			}

			_cursor.Advance(Math.Min(_tokens[_at].Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	/// <summary><paramref name="above"/>, and the annotations on lines inside the statement up to the last token that was taken.</summary>
	private IReadOnlyList<MermaidAnnotation> Through(IReadOnlyList<MermaidAnnotation> above) =>
		_annotations.Through(above, _tokens[_at - 1].Start, AnnotationWords.FirstStatement);

	private bool ParseFrame()
	{
		var above = _annotations.Above(_tokens[_at].Start, AnnotationWords.FirstStatement);
		var kind = Take().Kind == Kind.ResetFrame ? EventModelingFrameKind.ResetFrame : EventModelingFrameKind.TimeFrame;
		if (Peek != Kind.FrameId)
		{
			return Fail("Expecting token of type 'EM_FID' but found");
		}

		var nameToken = Take();
		var name = Intern(Image(nameToken));
		if (!ParseEntityType(out var type) || !ParseQualifiedName(out var identifier))
		{
			return false;
		}

		var frame = new EventModelingFrame { Kind = kind, Name = name, EntityType = type, EntityIdentifier = identifier };
		while (Peek == Kind.Arrow)
		{
			_ = Take();
			if (Peek != Kind.FrameId)
			{
				return Fail("Expecting token of type 'EM_FID' but found");
			}

			frame.SourceFrames.Add(Intern(Image(Take())));
			_guard.Elements(++_elements, _cursor);
		}

		if (Peek == Kind.OpenReference)
		{
			_ = Take();
			if (Peek != Kind.Id)
			{
				return Fail("Expecting token of type 'EM_ID' but found");
			}

			frame.DataReference = Intern(Image(Take()));
			if (Peek != Kind.CloseReference)
			{
				return Fail("Expecting keyword ']]' but found");
			}

			_ = Take();
		}

		if (Peek == Kind.Backtick)
		{
			if (!ParseDataType(out var dataType))
			{
				return false;
			}

			frame.DataType = dataType;
			if (Peek != Kind.DataInline)
			{
				return Fail("Expecting token of type 'EM_DATA_INLINE' but found");
			}
		}

		if (Peek == Kind.DataInline)
		{
			frame.DataInline = Store(Image(Take()));
		}

		if (_duplicate.Length == 0)
		{
			if (_frames.TryGetIndex(name, out _))
			{
				_duplicate = nameToken;
			}
			else
			{
				_frames.GetOrAdd(name);
			}
		}

		above = Through(above);
		if (above.Count > 0)
		{
			frame.Annotations = above;
		}

		_document.Frames.Add(frame);
		_guard.Elements(++_elements, _cursor);
		return true;
	}

	private bool ParseEntity()
	{
		var above = _annotations.Above(_tokens[_at].Start, AnnotationWords.FirstStatement);
		_ = Take();
		if (!ParseQualifiedName(out var name))
		{
			return false;
		}

		_document.Entities.Add(name);
		above = Through(above);
		if (above.Count > 0)
		{
			(_document.EntityAnnotations ??= []).Add(new EventModelingEntityAnnotations(_document.Entities.Count - 1, above));
		}

		_guard.Elements(++_elements, _cursor);
		return true;
	}

	private bool ParseData()
	{
		var above = _annotations.Above(_tokens[_at].Start, AnnotationWords.FirstStatement);
		_ = Take();
		if (Peek != Kind.Id)
		{
			return Fail("Expecting token of type 'EM_ID' but found");
		}

		var name = Intern(Image(Take()));
		if (!ParseDataBlock(ref above, out var dataType, out var block))
		{
			return false;
		}

		_document.Data.Add(new EventModelingData { Name = name, DataType = dataType, Block = block, Annotations = above });
		_guard.Elements(++_elements, _cursor);
		return true;
	}

	private bool ParseNote()
	{
		var above = _annotations.Above(_tokens[_at].Start, AnnotationWords.FirstStatement);
		_ = Take();
		if (Peek != Kind.FrameId)
		{
			return Fail("Expecting token of type 'EM_FID' but found");
		}

		var frame = Intern(Image(Take()));
		if (!ParseDataBlock(ref above, out var dataType, out var block))
		{
			return false;
		}

		_document.Notes.Add(new EventModelingNote { Frame = frame, DataType = dataType, Block = block, Annotations = above });
		_guard.Elements(++_elements, _cursor);
		return true;
	}

	private bool ParseGwt()
	{
		var above = _annotations.Above(_tokens[_at].Start, AnnotationWords.FirstStatement);
		_ = Take();
		if (Peek != Kind.FrameId)
		{
			return Fail("Expecting token of type 'EM_FID' but found");
		}

		var gwt = new EventModelingGwt { Frame = Intern(Image(Take())) };
		if (Peek != Kind.Given)
		{
			return Fail("Expecting keyword 'given' but found");
		}

		_ = Take();
		if (!ParseGwtStatements(gwt.Given))
		{
			return false;
		}

		if (Peek == Kind.When)
		{
			_ = Take();
			if (!ParseGwtStatements(gwt.When))
			{
				return false;
			}
		}

		if (Peek != Kind.Then)
		{
			return Fail("Expecting keyword 'then' but found");
		}

		_ = Take();
		if (!ParseGwtStatements(gwt.Then))
		{
			return false;
		}

		above = Through(above);
		if (above.Count > 0)
		{
			gwt.Annotations = above;
		}

		_document.Gwts.Add(gwt);
		_guard.Elements(++_elements, _cursor);
		return true;
	}

	/// <summary><c>EmGwtStatement+</c>.</summary>
	private bool ParseGwtStatements(List<EventModelingGwtStatement> statements)
	{
		do
		{
			if (!ParseEntityType(out var type))
			{
				return false;
			}

			if (Peek != Kind.Id)
			{
				return Fail("Expecting token of type 'EM_ID' but found");
			}

			statements.Add(new EventModelingGwtStatement { EntityType = type, Entity = Intern(Image(Take())) });
			_guard.Elements(++_elements, _cursor);
		}
		while (Peek == Kind.EntityType);

		return true;
	}

	private bool ParseEntityType(out EventModelingEntityType type)
	{
		if (Peek != Kind.EntityType)
		{
			type = default;
			return Fail(EntityTypes);
		}

		type = EventModelingLexer.EntityType(Image(Take()))!.Value;
		return true;
	}

	/// <summary><c>'`' EmDataType '`'</c>.</summary>
	private bool ParseDataType(out EventModelingDataType type)
	{
		type = default;
		_ = Take();
		if (Peek != Kind.DataType)
		{
			return Fail(DataTypes);
		}

		type = EventModelingLexer.DataType(Image(Take()))!.Value;
		if (Peek != Kind.Backtick)
		{
			return Fail("Expecting keyword '`' but found");
		}

		_ = Take();
		return true;
	}

	/// <summary>
	/// <c>EmDataBlock</c>, with the line break after the block's <c>}</c> left out of the value. The comments before the
	/// block are added to <paramref name="above"/>, and a line of the block that starts with <c>%%</c> is data.
	/// </summary>
	private bool ParseDataBlock(ref IReadOnlyList<MermaidAnnotation> above, out EventModelingDataType? dataType, out string block)
	{
		dataType = null;
		block = "";
		if (Peek == Kind.Backtick)
		{
			if (!ParseDataType(out var type))
			{
				return false;
			}

			dataType = type;
		}

		if (Peek != Kind.DataBlock)
		{
			return Fail("Expecting token of type 'EM_DATA_BLOCK' but found");
		}

		var token = Take();
		var image = Image(token);
		var length = image.LastIndexOf('}') + 1;
		block = Store(image[..length]);
		above = Through(above);
		_annotations.Pass(token.Start + length - 1);
		return true;
	}

	/// <summary><c>QualifiedName</c>: the names and dots, without the hidden text between them.</summary>
	private bool ParseQualifiedName(out string name)
	{
		name = "";
		if (Peek != Kind.Id)
		{
			return Fail("Expecting token of type 'EM_ID' but found");
		}

		var first = Take();
		if (Peek != Kind.Dot)
		{
			name = Intern(Image(first));
			return true;
		}

		_value.Truncate(0);
		_value.AddRange(Image(first));
		while (Peek == Kind.Dot)
		{
			_ = Take();
			if (Peek != Kind.Id)
			{
				return Fail("Expecting token of type 'EM_ID' but found");
			}

			_value.Add('.');
			_value.AddRange(Image(Take()));
		}

		name = Intern(_value.AsSpan());
		return true;
	}

	private string Intern(ReadOnlySpan<char> id) => _ids[_ids.GetOrAdd(id)];

	/// <summary><paramref name="value"/> as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store(ReadOnlySpan<char> value)
	{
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
			var at = "line ?, column ?";
			if (token.Kind != Kind.End)
			{
				var (line, column) = TextPosition.Of(_text, token.Start);
				at = string.Create(CultureInfo.InvariantCulture, $"line {line}, column {column}");
			}

			var found = _error.EndsWith(':') ? $" '{Image(token)}'" : $" `{Image(token)}`.";
			parserError = $"Parse error on {at}: {_error}{found}";
		}

		var refused = _error is null ? default : _tokens[_errorAt];
		LangiumError.Add(context, $"Parsing failed: {lexerError} {parserError}".Trim(), source, _text, lexerError, _error is null ? -1 : refused.Start, refused.Length);
	}

	/// <summary>Adds the error <c>setAst</c> throws for the first frame whose name an earlier frame has.</summary>
	private readonly void ReportDuplicate(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var (line, _) = TextPosition.Of(_text, _duplicate.Start);
		var message = string.Create(CultureInfo.InvariantCulture, $"Duplicate event modeling frame ID \"{Image(_duplicate)}\" on line {line}");
		LangiumError.Add(context, message, source, _text, null, _duplicate.Start, _duplicate.Length);
	}
}
