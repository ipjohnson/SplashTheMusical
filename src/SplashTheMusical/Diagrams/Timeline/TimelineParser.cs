// Upstream grammar: packages/mermaid/src/diagrams/timeline/parser/timeline.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Timeline.TimelineTokenKind;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The parser of <c>timeline.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="TimelineLexer"/> by
/// recursive descent over the grammar:
/// <code>
/// start: timeline_header document EOF
/// timeline_header: timeline | timeline_lr | timeline_td
/// document: /* empty */ | document line
/// line: SPACE statement | statement | NEWLINE | EOF
/// statement: title | acc_title acc_title_value | acc_descr acc_descr_value | acc_descr_multiline_value | section
///     | period_statement | event_statement
/// period_statement: period
/// event_statement: event
/// </code>
/// The lexer returns no <c>SPACE</c>. The actions are those of <c>timelineDb.js</c>: <c>title</c> takes the text after
/// its first six characters, <c>section</c> after its first eight and <c>event</c> after its first two, and
/// <c>addEvent</c> adds to the last period, so an event before every period throws a TypeError, which mermaid.js
/// reports as the parse's error. The text is prepared as mermaid.js prepares it for every jison diagram, by
/// <see cref="FlowchartText.Prepare"/>.
/// </summary>
internal ref struct TimelineParser
{
	private const string NoPeriod = "Cannot read properties of undefined (reading 'events')";

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<TimelineToken> _tokens;
	private readonly TimelineDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private string? _scriptError;

	private PooledList<TimelineSection> _sections;
	private PooledList<TimelinePeriod> _periods;
	private PooledList<string> _events;
	private PooledChars _scratch;
	private TimelineSection? _section;
	private TimelinePeriod? _period;

	// The token of the last statement of each, whose text the document gets once the parse succeeds.
	private TimelineToken _title;
	private TimelineToken _accTitle;
	private TimelineToken _accDescr;

	private TimelineParser(ReadOnlySpan<char> text, ReadOnlySpan<TimelineToken> tokens, DiagramParseContext context, TimelineDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static TimelineDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<TimelineToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			TimelineLexer.Lex(text.AsSpan(), ref tokens);
			var document = new TimelineDocument();
			var parser = new TimelineParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				parser.Finish();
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
		_sections.Dispose();
		_periods.Dispose();
		_events.Dispose();
		_scratch.Dispose();
	}

	private readonly TimelineToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private TimelineToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		switch (Peek)
		{
			case Kind.Timeline:
				break;
			case Kind.TimelineLr:
				_document.Direction = TimelineDirection.LeftToRight;
				break;
			case Kind.TimelineTd:
				_document.Direction = TimelineDirection.TopDown;
				break;
			default:
				return Fail("'timeline', 'timeline_lr', 'timeline_td'");
		}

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
					if (!ParseStatement())
					{
						return false;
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
				FlushPeriods();
				_section = new TimelineSection(Plain(Take().Text(_text)[8..]));
				_sections.Add(_section);
				return true;
			case Kind.Period:
				FlushEvents();
				_period = new TimelinePeriod(Plain(Take().Text(_text)));
				_periods.Add(_period);
				return true;
			case Kind.Event:
				if (_period is null)
				{
					_scriptError = NoPeriod;
					return false;
				}

				_events.Add(Plain(Take().Text(_text)[2..]));
				return true;
			default:
				return Fail("'title', 'acc_title', 'acc_descr', 'acc_descr_multiline_value', 'section', 'period', 'event', 'NEWLINE', 'EOF'");
		}
	}

	/// <summary>Gives the last period the events read since it.</summary>
	private void FlushEvents()
	{
		_period?.Events.AddRange(_events.AsSpan());
		_events.Truncate(0);
	}

	/// <summary>Gives the last section, or the document before the first, the periods read since it.</summary>
	private void FlushPeriods()
	{
		(_section?.Periods ?? _document.Periods).AddRange(_periods.AsSpan());
		_periods.Truncate(0);
	}

	private void Finish()
	{
		FlushEvents();
		FlushPeriods();
		_document.Sections.AddRange(_sections.AsSpan());
		if (_title.Kind == Kind.Title)
		{
			_document.DiagramTitle = Plain(_title.Text(_text)[6..]);
		}

		if (_accTitle.Kind == Kind.AccTitleValue)
		{
			_document.AccessibilityTitle = Plain(StateLexer.Trim(_accTitle.Text(_text)));
		}

		if (_accDescr.Kind is Kind.AccDescrValue or Kind.AccDescrMultilineValue)
		{
			_document.AccessibilityDescription = Plain(StateLexer.Trim(_accDescr.Text(_text)));
		}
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
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		if (_scriptError is { } error)
		{
			var at = Math.Min(Current.Start, _text.Length);
			var (errorLine, errorColumn) = TextPosition.Of(_text, at);
			context.AddError(error, errorLine + bodyLine - 1, errorColumn);
			return;
		}

		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var message = token.Kind == Kind.End
			? string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got 'end of input'")
			: string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{Terminal(token.Kind)}'");
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
	}

	/// <summary>The grammar's name of a terminal.</summary>
	private static string Terminal(Kind kind) => kind switch
	{
		Kind.Timeline => "timeline",
		Kind.TimelineLr => "timeline_lr",
		Kind.TimelineTd => "timeline_td",
		Kind.Invalid => "INVALID",
		Kind.Eof => "EOF",
		Kind.Newline => "NEWLINE",
		Kind.Title => "title",
		Kind.AccTitle => "acc_title",
		Kind.AccDescr => "acc_descr",
		Kind.AccDescrMultilineValue => "acc_descr_multiline_value",
		Kind.Section => "section",
		Kind.Event => "event",
		Kind.Period => "period",
		_ => kind.ToString(),
	};

	/// <summary>jison's <c>showPosition</c>: the line up to the error and a caret under it.</summary>
	private readonly string Excerpt(int offset)
	{
		var lineStart = _text[..offset].LastIndexOf('\n') + 1;
		var lineEnd = _text[offset..].IndexOf('\n');
		var line = _text[lineStart..(lineEnd < 0 ? _text.Length : offset + lineEnd)];
		return string.Concat(line, "\n", new string('-', offset - lineStart), "^");
	}
}
