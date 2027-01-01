// Upstream grammar: packages/mermaid/src/diagrams/user-journey/parser/journey.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Journey.JourneyTokenKind;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The parser of <c>journey.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="JourneyLexer"/> by
/// recursive descent over the grammar:
/// <code>
/// start: journey document EOF
/// document: line*
/// line: SPACE statement | statement | NEWLINE | EOF
/// statement: title | acc_title acc_title_value | acc_descr acc_descr_value | acc_descr_multiline_value | section
///     | taskName taskData
/// </code>
/// The lexer returns no <c>SPACE</c>, and <c>EOF</c> only once, at the end, so a line is a statement or a line break,
/// and statements need no line break between them. The actions are <c>journeyDb.js</c>'s: <c>title</c> and
/// <c>section</c> keep the text after the keyword and one character, <c>addTask</c> splits the data after its
/// <c>:</c> at each <c>:</c> into the score and the people, and the accessibility texts are trimmed. The text is
/// prepared as mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>.
/// </summary>
internal ref struct JourneyParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<JourneyToken> _tokens;
	private readonly JourneyDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private AnnotationReader _annotations;
	private int _at;
	private string? _expected;
	private int _errorAt;

	private PooledStringTable _strings;
	private PooledList<JourneyStatement> _statements;
	private PooledList<string> _people;
	private PooledChars _scratch;

	// The token of the last statement of each, whose text the document gets once the parse succeeds.
	private JourneyToken _title;
	private JourneyToken _accTitle;
	private JourneyToken _accDescr;

	private JourneyParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<JourneyToken> tokens, DiagramParseContext context, JourneyDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, JourneyAnnotations.Words);
	}

	public static JourneyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<JourneyToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			JourneyLexer.Lex(text.AsSpan(), ref tokens);
			var document = new JourneyDocument();
			var parser = new JourneyParser(source, text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				parser.Finish();
				JourneyAnnotations.Check(document, context);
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

	private void Dispose()
	{
		_strings.Dispose();
		_statements.Dispose();
		_people.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly JourneyToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private JourneyToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		if (Peek != Kind.Journey)
		{
			return Fail("'journey'");
		}

		_annotations.ReadPreamble();
		_ = Take();
		while (true)
		{
			switch (Peek)
			{
				case Kind.Newline:
					_ = Take();
					continue;
				case Kind.Eof:
					_ = Take();
					return Peek == Kind.End || Fail("$end");
				default:
					var above = _annotations.Above(Current.Start, JourneyAnnotations.PlaceOf(Peek));
					if (!ParseStatement())
					{
						return false;
					}

					if (above.Count > 0)
					{
						_statements[_statements.Count - 1].Annotations = above;
					}

					_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
					_guard.Statement(_cursor);
					continue;
			}
		}
	}

	private bool ParseStatement()
	{
		switch (Peek)
		{
			case Kind.Title:
				_title = Take();
				return true;
			case Kind.AccTitle:
				_ = Take();
				if (Peek != Kind.AccTitleValue)
				{
					return Fail("'acc_title_value'");
				}

				_accTitle = Take();
				return true;
			case Kind.AccDescr:
				_ = Take();
				if (Peek != Kind.AccDescrValue)
				{
					return Fail("'acc_descr_value'");
				}

				_accDescr = Take();
				return true;
			case Kind.AccDescrMultilineValue:
				_accDescr = Take();
				return true;
			case Kind.Section:
				_statements.Add(new JourneySection(Plain(Value(Take(), "section"))));
				return true;
			case Kind.TaskName:
				{
					var name = Take();
					if (Peek != Kind.TaskData)
					{
						return Fail("'taskData'");
					}

					AddTask(name, Take());
					return true;
				}

			default:
				return Fail(null);
		}
	}

	/// <summary>
	/// <c>addTask</c>: the data split at <c>:</c>, the first part the score and the second, split at <c>,</c>, the
	/// people, each trimmed. The parts after the second are dropped.
	/// </summary>
	private void AddTask(JourneyToken name, JourneyToken data)
	{
		var rest = data.Text(_text);
		var colon = rest.IndexOf(':');
		var task = new JourneyTask(Plain(name.Text(_text)), Intern(StateLexer.Trim(colon < 0 ? rest : rest[..colon])));
		if (colon >= 0)
		{
			rest = rest[(colon + 1)..];
			var end = rest.IndexOf(':');
			if (end >= 0)
			{
				rest = rest[..end];
			}

			_people.Truncate(0);
			while (true)
			{
				var comma = rest.IndexOf(',');
				_people.Add(Intern(StateLexer.Trim(comma < 0 ? rest : rest[..comma])));
				if (comma < 0)
				{
					break;
				}

				rest = rest[(comma + 1)..];
			}

			task.People.AddRange(_people.AsSpan());
		}

		_statements.Add(task);
	}

	/// <summary>The text after a statement's keyword and the one character the rule reads after it.</summary>
	private readonly ReadOnlySpan<char> Value(JourneyToken token, string keyword) => token.Text(_text)[(keyword.Length + 1)..];

	/// <summary>Gives the document the text of the last title and accessibility statements, the statements and its annotations.</summary>
	private void Finish()
	{
		if (_title.Kind == Kind.Title)
		{
			_document.DiagramTitle = Plain(Value(_title, "title"));
		}

		if (_accTitle.Kind == Kind.AccTitleValue)
		{
			_document.AccessibilityTitle = Plain(StateLexer.Trim(_accTitle.Text(_text)));
		}

		if (_accDescr.Kind is Kind.AccDescrValue or Kind.AccDescrMultilineValue)
		{
			_document.AccessibilityDescription = Plain(StateLexer.Trim(_accDescr.Text(_text)));
		}

		_document.Statements.AddRange(_statements.AsSpan());
		_annotations.Finish(_document);
	}

	/// <summary>Text, with mermaid.js's entity placeholders turned back into the source's text.</summary>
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

	/// <summary><see cref="Plain"/>, with one string for equal texts, as scores and people repeat.</summary>
	private string Intern(ReadOnlySpan<char> text)
	{
		if (FlowchartText.HasPlaceholder(text))
		{
			_scratch.Truncate(0);
			FlowchartText.Restore(text, ref _scratch);
			text = _scratch.AsSpan();
		}

		return _strings[_strings.GetOrAdd(text)];
	}

	private bool Fail(string? expected)
	{
		if (_expected is null)
		{
			_errorAt = _at;
			_expected = expected ?? "";
		}

		return false;
	}

	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var message = string.Create(
			CultureInfo.InvariantCulture,
			$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {(_expected is { Length: > 0 } ? _expected : "a statement")}, got '{token.Kind}'");
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
	}

	/// <summary>jison's <c>showPosition</c>: the line up to the error and a caret under it.</summary>
	private readonly string Excerpt(int offset)
	{
		var lineStart = _text[..offset].LastIndexOf('\n') + 1;
		var lineEnd = _text[offset..].IndexOf('\n');
		var line = _text[lineStart..(lineEnd < 0 ? _text.Length : offset + lineEnd)];
		return string.Concat(line, "\n", new string('-', offset - lineStart), "^");
	}
}
