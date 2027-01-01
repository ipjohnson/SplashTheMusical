// Upstream grammar: packages/mermaid/src/diagrams/xychart/parser/xychart.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.XyChart.XyChartTokenKind;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The parser of <c>xychart.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="XyChartLexer"/> by recursive
/// descent over the grammar:
/// <code>
/// start: eol start | XYCHART chartConfig start | XYCHART start | document
/// chartConfig: CHART_ORIENTATION
/// document: /* empty */ | document statement
/// statement: statement eol | title text | X_AXIS parseXAxis | Y_AXIS parseYAxis | LINE plotData | LINE text plotData
///     | BAR plotData | BAR text plotData | acc_title acc_title_value | acc_descr acc_descr_value
///     | acc_descr_multiline_value
/// plotData: SQUARE_BRACES_START dataPoints SQUARE_BRACES_END
/// dataPoints: dataPoint COMMA dataPoints | dataPoint
/// dataPoint: NUMBER_WITH_DECIMAL STR | NUMBER_WITH_DECIMAL
/// parseXAxis: text | text xAxisData | xAxisData
/// xAxisData: bandData | NUMBER_WITH_DECIMAL ARROW_DELIMITER NUMBER_WITH_DECIMAL
/// bandData: SQUARE_BRACES_START commaSeparatedTexts SQUARE_BRACES_END
/// commaSeparatedTexts: text COMMA commaSeparatedTexts | text
/// parseYAxis: text | text yAxisData | yAxisData
/// yAxisData: NUMBER_WITH_DECIMAL ARROW_DELIMITER NUMBER_WITH_DECIMAL
/// eol: NEWLINE | SEMI | EOF
/// text: alphaNum | STR | MD_STR
/// alphaNum: alphaNumToken | alphaNum alphaNumToken
/// alphaNumToken: AMP | NUM | ALPHA | PLUS | EQUALS | MULT | DOT | BRKT | MINUS | UNDERSCORE
/// </code>
/// So statements need no line break between them, and an <c>alphaNum</c> text is its tokens joined without the space
/// between them. The text is prepared as mermaid.js prepares it for every jison diagram, by
/// <see cref="FlowchartText.Prepare"/>, and the whole text is lexed first, because the lexer does not depend on the
/// parser.
/// </summary>
internal ref struct XyChartParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<XyChartToken> _tokens;
	private readonly XyChartDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private AnnotationReader _annotations;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private int _elements;
	private bool _header;

	private PooledList<XyChartStatement> _statements;
	private PooledList<string> _texts;
	private PooledList<XyChartPoint> _points;
	private PooledChars _scratch;

	private XyChartParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<XyChartToken> tokens, DiagramParseContext context, XyChartDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, XyChartAnnotations.Words);
	}

	public static XyChartDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<XyChartToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			XyChartLexer.Lex(text.AsSpan(), ref tokens);
			var document = new XyChartDocument();
			var parser = new XyChartParser(source, text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				document.Statements.AddRange(parser._statements.AsSpan());
				parser._annotations.Finish(document);
				XyChartAnnotations.Check(document, context);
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
		_statements.Dispose();
		_texts.Dispose();
		_points.Dispose();
		_scratch.Dispose();
		_annotations.Dispose();
	}

	private readonly XyChartToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private readonly bool AtEol => Peek is Kind.Newline or Kind.Semi or Kind.Eof;

	private XyChartToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	/// <summary><c>start</c>: line ends and headers, then the <c>document</c> and <c>$end</c>.</summary>
	private bool ParseStart()
	{
		_annotations.ReadPreamble();
		while (true)
		{
			if (AtEol)
			{
				_ = Take();
			}
			else if (Peek == Kind.XyChart)
			{
				var header = Take();
				if (_header)
				{
					_ = _annotations.Above(header.Start, AnnotationWords.Setting);
				}
				else
				{
					_header = true;
					_document.Beta = header.Length == "xychart-beta".Length;
				}

				if (Peek == Kind.ChartOrientation)
				{
					_document.Orientation = Take().Text(_text).SequenceEqual("horizontal")
						? XyChartOrientation.Horizontal
						: XyChartOrientation.Vertical;
				}
			}
			else
			{
				break;
			}
		}

		while (Peek != Kind.End)
		{
			var above = _annotations.Above(Current.Start, XyChartAnnotations.PlaceOf(Peek));
			if (!ParseStatement())
			{
				return false;
			}

			if (above.Count > 0)
			{
				_statements[_statements.Count - 1].Annotations = above;
			}

			while (AtEol)
			{
				_ = Take();
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}

		return true;
	}

	private bool ParseStatement()
	{
		switch (Peek)
		{
			case Kind.Title:
				_ = Take();
				if (!ParseText(out var title))
				{
					return Fail("'ALPHA', 'NUM', 'STR', 'MD_STR'");
				}

				_document.DiagramTitle = title;
				return true;
			case Kind.XAxis or Kind.YAxis:
				return ParseAxis(Take().Kind == Kind.XAxis ? XyChartAxisKind.X : XyChartAxisKind.Y);
			case Kind.Line or Kind.Bar:
				return ParsePlot(Take().Kind == Kind.Line ? XyChartPlotKind.Line : XyChartPlotKind.Bar);
			case Kind.AccTitle:
				_ = Take();
				if (Peek != Kind.AccTitleValue)
				{
					return Fail("'acc_title_value'");
				}

				_document.AccessibilityTitle = Plain(StateLexer.Trim(Take().Text(_text)));
				return true;
			case Kind.AccDescr:
				_ = Take();
				if (Peek != Kind.AccDescrValue)
				{
					return Fail("'acc_descr_value'");
				}

				_document.AccessibilityDescription = Plain(StateLexer.Trim(Take().Text(_text)));
				return true;
			case Kind.AccDescrMultilineValue:
				_document.AccessibilityDescription = Plain(StateLexer.Trim(Take().Text(_text)));
				return true;
			default:
				return Fail("'title', 'X_AXIS', 'Y_AXIS', 'LINE', 'BAR', 'acc_title', 'acc_descr', 'acc_descr_multiline_value'");
		}
	}

	/// <summary><c>parseXAxis</c> or <c>parseYAxis</c>, after the keyword.</summary>
	private bool ParseAxis(XyChartAxisKind kind)
	{
		var axis = new XyChartAxis(kind);
		var titled = ParseText(out var title);
		if (titled)
		{
			axis.Title = title;
		}

		if (kind == XyChartAxisKind.X && Peek == Kind.SquareBracesStart)
		{
			_ = Take();
			var first = _texts.Count;
			while (true)
			{
				if (!ParseText(out var category))
				{
					return Fail("'ALPHA', 'NUM', 'STR', 'MD_STR'");
				}

				_texts.Add(category);
				Count(1);
				if (Peek == Kind.Comma)
				{
					_ = Take();
					continue;
				}

				if (Peek != Kind.SquareBracesEnd)
				{
					return Fail("'COMMA', 'SQUARE_BRACES_END'");
				}

				_ = Take();
				break;
			}

			var categories = _texts.AsSpan()[first..];
			axis.Categories = new List<string>(categories.Length);
			axis.Categories.AddRange(categories);
			_texts.Truncate(first);
		}
		else if (Peek == Kind.Number)
		{
			var min = Number(Take());
			if (Peek != Kind.ArrowDelimiter)
			{
				return Fail("'ARROW_DELIMITER'");
			}

			_ = Take();
			if (Peek != Kind.Number)
			{
				return Fail("'NUMBER_WITH_DECIMAL'");
			}

			axis.Range = new XyChartRange(min, Number(Take()));
		}
		else if (!titled)
		{
			return Fail(kind == XyChartAxisKind.X
				? "'SQUARE_BRACES_START', 'NUMBER_WITH_DECIMAL', 'ALPHA', 'NUM', 'STR', 'MD_STR'"
				: "'NUMBER_WITH_DECIMAL', 'ALPHA', 'NUM', 'STR', 'MD_STR'");
		}

		Count(1);
		_statements.Add(axis);
		return true;
	}

	/// <summary><c>LINE plotData</c>, <c>LINE text plotData</c> and the same of <c>BAR</c>, after the keyword.</summary>
	private bool ParsePlot(XyChartPlotKind kind)
	{
		var titled = ParseText(out var title);
		if (Peek != Kind.SquareBracesStart)
		{
			return Fail("'SQUARE_BRACES_START'");
		}

		_ = Take();
		var first = _points.Count;
		while (true)
		{
			if (Peek != Kind.Number)
			{
				return Fail("'NUMBER_WITH_DECIMAL'");
			}

			var value = Number(Take());
			string? label = null;
			if (Peek == Kind.Str)
			{
				label = Plain(Take().Text(_text));
			}

			_points.Add(new XyChartPoint(value, label));
			Count(1);
			if (Peek == Kind.Comma)
			{
				_ = Take();
				continue;
			}

			if (Peek != Kind.SquareBracesEnd)
			{
				return Fail("'COMMA', 'SQUARE_BRACES_END'");
			}

			_ = Take();
			break;
		}

		var points = _points.AsSpan()[first..];
		var list = new List<XyChartPoint>(points.Length);
		list.AddRange(points);
		_points.Truncate(first);
		Count(1);
		_statements.Add(new XyChartPlot(kind) { Title = titled ? title : null, Points = list });
		return true;
	}

	/// <summary><c>text</c>: a <c>STR</c>, or the <c>alphaNumToken</c>s that follow each other, joined.</summary>
	private bool ParseText(out string text)
	{
		if (Peek == Kind.Str)
		{
			text = Plain(Take().Text(_text));
			return true;
		}

		if (!Current.IsAlphaNum)
		{
			text = "";
			return false;
		}

		var token = Take();
		if (!Current.IsAlphaNum)
		{
			text = token.Text(_text).ToString();
			return true;
		}

		_scratch.Truncate(0);
		_scratch.AddRange(token.Text(_text));
		while (Current.IsAlphaNum)
		{
			_scratch.AddRange(Take().Text(_text));
		}

		text = _scratch.AsSpan().ToString();
		return true;
	}

	private readonly double Number(XyChartToken token) =>
		double.Parse(token.Text(_text), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

	private void Count(int elements)
	{
		_elements += elements;
		_guard.Elements(_elements, _cursor);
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
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = token.Kind == Kind.Error
			? string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}")
			: string.Create(
				CultureInfo.InvariantCulture,
				$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{token.Kind}'");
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
