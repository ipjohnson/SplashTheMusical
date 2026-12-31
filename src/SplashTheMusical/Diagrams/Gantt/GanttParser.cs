// Upstream grammar: packages/mermaid/src/diagrams/gantt/parser/gantt.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Gantt.GanttTokenKind;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The parser of <c>gantt.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="GanttLexer"/> by recursive
/// descent over the grammar:
/// <code>
/// start: gantt document EOF
/// document: line*
/// line: SPACE statement | statement | NL | SPACE
/// statement: dateFormat | inclusiveEndDates | topAxis | axisFormat | tickInterval | excludes | includes
///     | todayMarker | weekday | weekend | title | acc_title acc_title_value | acc_descr acc_descr_value
///     | acc_descr_multiline_value | section | clickStatement | taskTxt taskData
/// weekday: weekday_monday | … | weekday_sunday
/// weekend: weekend_friday | weekend_saturday
/// clickStatement: click callbackname callbackargs? href? | click href (callbackname callbackargs?)?
/// </code>
/// The grammar's actions keep the text of each statement. Two of them throw in mermaid.js, which refuses the chart:
/// <c>topAxis</c> calls <c>yy.TopAxis</c>, which the db does not have, and <c>addTask</c> reads the first item of a
/// task's data after its tags, which is missing when the data holds only tags. The text is prepared as mermaid.js
/// prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>.
/// </summary>
internal ref struct GanttParser
{
	private static readonly string[] Tags = BuildTags();

	private static string[] BuildTags() => ["active", "done", "crit", "milestone", "vert"];

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<GanttToken> _tokens;
	private readonly GanttDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private AnnotationReader _annotations;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private string? _scriptError;

	private PooledList<GanttStatement> _statements;
	private PooledList<string> _excludes;
	private PooledList<string> _includes;
	private PooledChars _scratch;

	// The token of the last statement of each setting, whose text the document gets once the parse succeeds.
	private GanttToken _title;
	private GanttToken _dateFormat;
	private GanttToken _axisFormat;
	private GanttToken _tickInterval;
	private GanttToken _todayMarker;
	private GanttToken _accTitle;
	private GanttToken _accDescr;

	private GanttParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<GanttToken> tokens, DiagramParseContext context, GanttDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, GanttAnnotations.Words);
	}

	public static GanttDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<GanttToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			GanttLexer.Lex(text.AsSpan(), ref tokens);
			var document = new GanttDocument();
			var parser = new GanttParser(source, text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				parser.Finish();
				GanttAnnotations.Check(document, context);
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
		_statements.Dispose();
		_excludes.Dispose();
		_includes.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly GanttToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private GanttToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		if (Peek != Kind.Gantt)
		{
			return Fail("'gantt'");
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
					var place = GanttAnnotations.PlaceOf(Peek);
					var above = _annotations.Above(Current.Start, place);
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
		var token = Current;
		switch (token.Kind)
		{
			case Kind.DateFormat:
				_dateFormat = Take();
				return true;
			case Kind.InclusiveEndDates:
				_ = Take();
				_document.InclusiveEndDates = true;
				return true;
			case Kind.TopAxis:
				_ = Take();
				return ScriptError("yy.TopAxis is not a function");
			case Kind.AxisFormat:
				_axisFormat = Take();
				return true;
			case Kind.TickInterval:
				_tickInterval = Take();
				return true;
			case Kind.Excludes:
				_excludes.Add(Plain(Value(Take(), "excludes")));
				return true;
			case Kind.Includes:
				_includes.Add(Plain(Value(Take(), "includes")));
				return true;
			case Kind.TodayMarker:
				_todayMarker = Take();
				return true;
			case Kind.Weekday:
				_document.Weekday = (DayOfWeek)Take().Value;
				return true;
			case Kind.Weekend:
				_document.WeekendStart = (DayOfWeek)Take().Value;
				return true;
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
				_statements.Add(new GanttSection(Plain(Value(Take(), "section"))));
				return true;
			case Kind.TaskText:
				{
					var name = Take();
					if (Peek != Kind.TaskData)
					{
						return Fail("'taskData'");
					}

					var data = Take();
					if (!HasDataAfterTags(data.Text(_text)))
					{
						return ScriptError("Cannot read properties of undefined (reading 'match')");
					}

					_statements.Add(new GanttTask(Plain(name.Text(_text)), Plain(data.Text(_text))));
					return true;
				}

			case Kind.Click:
				return ParseClick();
			default:
				return Fail(null);
		}
	}

	/// <summary><c>clickStatement</c>, whose actions call <c>setClickEvent</c> and <c>setLink</c> on the tasks so far.</summary>
	private bool ParseClick()
	{
		var ids = Plain(Take().Text(_text));
		string? callback = null;
		string? arguments = null;
		string? href = null;
		if (Peek == Kind.CallbackName)
		{
			callback = Plain(Take().Text(_text));
			if (Peek == Kind.CallbackArgs)
			{
				arguments = Plain(Take().Text(_text));
			}

			if (Peek == Kind.Href)
			{
				href = Plain(Take().Text(_text));
			}
		}
		else if (Peek == Kind.Href)
		{
			href = Plain(Take().Text(_text));
			if (Peek == Kind.CallbackName)
			{
				callback = Plain(Take().Text(_text));
				if (Peek == Kind.CallbackArgs)
				{
					arguments = Plain(Take().Text(_text));
				}
			}
		}
		else
		{
			return Fail("'callbackname', 'href'");
		}

		_statements.Add(new GanttClick(ids) { Callback = callback, CallbackArguments = arguments, Href = href });
		return true;
	}

	/// <summary>
	/// <c>getTaskTags</c> on the data split at <c>,</c>: it drops each first item that is a tag, trying the tags in turn
	/// until none matches, and reads the first item again for each tag. Whether an item is left for that read.
	/// </summary>
	private static bool HasDataAfterTags(ReadOnlySpan<char> data)
	{
		var rest = data;
		var exhausted = false;
		var found = true;
		while (found)
		{
			found = false;
			foreach (var tag in Tags)
			{
				if (exhausted)
				{
					return false;
				}

				var comma = rest.IndexOf(',');
				var item = comma < 0 ? rest : rest[..comma];
				if (StateLexer.Trim(item).SequenceEqual(tag))
				{
					found = true;
					if (comma < 0)
					{
						exhausted = true;
					}
					else
					{
						rest = rest[(comma + 1)..];
					}
				}
			}
		}

		return true;
	}

	/// <summary>The text after a statement's keyword and the one space the rule reads after it.</summary>
	private readonly ReadOnlySpan<char> Value(GanttToken token, string keyword) => token.Text(_text)[(keyword.Length + 1)..];

	/// <summary>Gives the document the text of each setting's last statement and the statements.</summary>
	private void Finish()
	{
		if (_title.Kind == Kind.Title)
		{
			_document.DiagramTitle = Plain(Value(_title, "title"));
		}

		if (_dateFormat.Kind == Kind.DateFormat)
		{
			_document.DateFormat = Plain(Value(_dateFormat, "dateFormat"));
		}

		if (_axisFormat.Kind == Kind.AxisFormat)
		{
			_document.AxisFormat = Plain(Value(_axisFormat, "axisFormat"));
		}

		if (_tickInterval.Kind == Kind.TickInterval)
		{
			_document.TickInterval = Plain(Value(_tickInterval, "tickInterval"));
		}

		if (_todayMarker.Kind == Kind.TodayMarker)
		{
			_document.TodayMarker = Plain(Value(_todayMarker, "todayMarker"));
		}

		if (_accTitle.Kind == Kind.AccTitleValue)
		{
			_document.AccessibilityTitle = Plain(StateLexer.Trim(_accTitle.Text(_text)));
		}

		if (_accDescr.Kind is Kind.AccDescrValue or Kind.AccDescrMultilineValue)
		{
			_document.AccessibilityDescription = Plain(StateLexer.Trim(_accDescr.Text(_text)));
		}

		_document.Excludes.AddRange(_excludes.AsSpan());
		_document.Includes.AddRange(_includes.AsSpan());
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

	private bool Fail(string? expected)
	{
		if (_expected is null)
		{
			_errorAt = _at;
			_expected = expected ?? "";
		}

		return false;
	}

	/// <summary>A TypeError that an action throws, which mermaid.js reports in place of a parse error.</summary>
	private bool ScriptError(string message)
	{
		_scriptError = message;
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
