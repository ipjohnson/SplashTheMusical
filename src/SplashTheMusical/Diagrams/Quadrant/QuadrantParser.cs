// Upstream grammar: packages/mermaid/src/diagrams/quadrant-chart/parser/quadrant.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Quadrant.QuadrantTokenKind;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// The parser of <c>quadrant.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="QuadrantLexer"/> by
/// recursive descent over the grammar:
/// <code>
/// start: eol start | SPACE start | QUADRANT document
/// document: /* empty */ | document line
/// line: statement eol
/// statement: /* empty */ | classDefStatement | SPACE statement | axisDetails | quadrantDetails | points
///     | title title_value | acc_title acc_title_value | acc_descr acc_descr_value | acc_descr_multiline_value
/// points: text point_start point_x point_y | text class_name point_start point_x point_y
///     | text point_start point_x point_y stylesOpt | text class_name point_start point_x point_y stylesOpt
/// axisDetails: X-AXIS text AXIS-TEXT-DELIMITER text | X-AXIS text AXIS-TEXT-DELIMITER | X-AXIS text
///     | Y-AXIS text AXIS-TEXT-DELIMITER text | Y-AXIS text AXIS-TEXT-DELIMITER | Y-AXIS text
/// quadrantDetails: QUADRANT_1 text | QUADRANT_2 text | QUADRANT_3 text | QUADRANT_4 text
/// classDefStatement: CLASSDEF SPACE idString SPACE stylesOpt
/// stylesOpt: style | stylesOpt COMMA style
/// style: styleComponent | style styleComponent
/// eol: NEWLINE | SEMI | EOF
/// text: alphaNumToken | text textNoTagsToken | STR | MD_STR
/// </code>
/// The grammar's <c>section</c> statement has no lexer rule, so nothing reaches it. The text is prepared as
/// mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>, and the parser starts at
/// <c>QUADRANT</c>, because the caller has read what comes before it. The lexer does not depend on the parser, so the
/// whole text is lexed first. <c>addPoint</c> and <c>addClass</c> run <c>parseStyles</c> as the statement ends, and
/// the parse fails with its message on a style it refuses, as mermaid.js's does.
/// </summary>
internal ref struct QuadrantParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<QuadrantToken> _tokens;
	private readonly QuadrantDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;
	private string? _styleError;

	private PooledStringTable _strings;
	private PooledList<QuadrantStatement> _statements;
	private PooledList<string> _styles;
	private PooledChars _scratch;

	private QuadrantParser(ReadOnlySpan<char> text, ReadOnlySpan<QuadrantToken> tokens, DiagramParseContext context, QuadrantDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static QuadrantDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<QuadrantToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			QuadrantLexer.Lex(text.AsSpan(), ref tokens);
			var document = new QuadrantDocument();
			var parser = new QuadrantParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				document.Statements.AddRange(parser._statements.AsSpan());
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
		_strings.Dispose();
		_statements.Dispose();
		_styles.Dispose();
		_scratch.Dispose();
	}

	private readonly QuadrantToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private QuadrantToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseStart()
	{
		if (Peek != Kind.Quadrant)
		{
			return Fail("'QUADRANT'");
		}

		_ = Take();
		while (Peek != Kind.End)
		{
			if (!ParseStatement())
			{
				return false;
			}

			if (Peek is not (Kind.Newline or Kind.Semi or Kind.Eof))
			{
				return Fail("'NEWLINE', 'SEMI', 'EOF'");
			}

			_ = Take();
			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}

		return true;
	}

	private bool ParseStatement()
	{
		while (Peek == Kind.Space)
		{
			_ = Take();
		}

		var token = Current;
		switch (token.Kind)
		{
			case Kind.Newline or Kind.Semi or Kind.Eof:
				return true;
			case Kind.Title:
				_ = Take();
				if (Peek != Kind.TitleValue)
				{
					return Fail("'title_value'");
				}

				_document.DiagramTitle = Plain(StateLexer.Trim(Take().Text(_text)));
				return true;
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
			case Kind.XAxis or Kind.YAxis:
				return ParseAxis(token.Kind == Kind.XAxis ? QuadrantAxisKind.X : QuadrantAxisKind.Y);
			case Kind.QuadrantN:
				_ = Take();
				if (!ParseText(out var label))
				{
					return false;
				}

				_statements.Add(new QuadrantLabel(token.Value, label));
				return true;
			case Kind.ClassDef:
				return ParseClassDef();
			default:
				return StartsText(token) ? ParsePoint() : Fail("a statement");
		}
	}

	private bool ParseAxis(QuadrantAxisKind axis)
	{
		_ = Take();
		if (!ParseText(out var start))
		{
			return false;
		}

		if (Peek != Kind.AxisTextDelimiter)
		{
			_statements.Add(new QuadrantAxis(axis, start));
			return true;
		}

		_ = Take();
		string? end = null;
		if (StartsText(Current) && !ParseText(out end))
		{
			return false;
		}

		_statements.Add(new QuadrantAxis(axis, start) { Arrow = true, End = end });
		return true;
	}

	private bool ParsePoint()
	{
		if (!ParseText(out var text))
		{
			return false;
		}

		string? className = null;
		if (Peek == Kind.ClassName)
		{
			className = _strings[_strings.GetOrAdd(Take().Text(_text))];
		}

		if (Peek != Kind.PointStart)
		{
			return Fail(className is null ? "'point_start', 'class_name'" : "'point_start'");
		}

		_ = Take();
		if (Peek != Kind.PointX)
		{
			return Fail("'point_x'");
		}

		var x = Take().Text(_text).ToString();
		if (Peek != Kind.PointY)
		{
			return Fail("'point_y'");
		}

		var y = Take().Text(_text).ToString();
		List<string>? styles = null;
		if (Current.IsStyleComponent && !ParseStyles(out styles))
		{
			return false;
		}

		QuadrantPoint point;
		if (styles is null)
		{
			point = new QuadrantPoint(text, x, y) { ClassName = className };
		}
		else
		{
			point = new QuadrantPoint(text, x, y) { ClassName = className, Styles = styles };
		}

		_statements.Add(point);
		return true;
	}

	private bool ParseClassDef()
	{
		_ = Take();
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_ = Take();
		if (!Current.IsIdStringToken)
		{
			return Fail("an id");
		}

		var from = _at;
		while (Current.IsIdStringToken)
		{
			_ = Take();
		}

		var name = Joined(from, _at);
		if (Peek != Kind.Space)
		{
			return Fail("'SPACE'");
		}

		_ = Take();
		if (!Current.IsStyleComponent)
		{
			return Fail("a style");
		}

		if (!ParseStyles(out var styles))
		{
			return false;
		}

		_statements.Add(new QuadrantClassDef(name, styles!));
		return true;
	}

	/// <summary><c>stylesOpt</c>: styles separated by commas, each trimmed, which <c>parseStyles</c> must accept.</summary>
	private bool ParseStyles(out List<string>? styles)
	{
		styles = null;
		var count = _styles.Count;
		while (true)
		{
			if (!Current.IsStyleComponent)
			{
				_styles.Truncate(count);
				return Fail("a style");
			}

			var from = _at;
			while (Current.IsStyleComponent)
			{
				_ = Take();
			}

			var style = JoinedSpan(from, _at);
			if (QuadrantDb.StyleError(style) is { } error)
			{
				_styleError = error;
				_styles.Truncate(count);
				return Fail(null);
			}

			_styles.Add(_strings[_strings.GetOrAdd(style)]);
			if (Peek != Kind.Comma)
			{
				break;
			}

			_ = Take();
		}

		var items = _styles.AsSpan()[count..];
		styles = new List<string>(items.Length);
		styles.AddRange(items);
		_styles.Truncate(count);
		return true;
	}

	/// <summary><c>text</c>: its tokens run together and trimmed, as <c>textSanitizer</c> trims them, with entity placeholders restored.</summary>
	private bool ParseText(out string text)
	{
		text = "";
		var first = Current;
		if (first.Kind is Kind.Str or Kind.MdStr)
		{
			_ = Take();
		}
		else if (first.IsAlphaNum)
		{
			_ = Take();
		}
		else
		{
			return Fail("a text");
		}

		var from = _at - 1;
		while (Current.IsTextPart)
		{
			_ = Take();
		}

		text = Joined(from, _at);
		return true;
	}

	private static bool StartsText(QuadrantToken token) => token.IsAlphaNum || token.Kind is Kind.Str or Kind.MdStr;

	/// <summary>The texts of the tokens from <paramref name="from"/> to before <paramref name="to"/>, as one string.</summary>
	private string Joined(int from, int to) => Plain(JoinedSpan(from, to));

	/// <summary>
	/// The texts of the tokens from <paramref name="from"/> to before <paramref name="to"/>, trimmed. Tokens that a
	/// skipped comment separates are copied together into the scratch space.
	/// </summary>
	private ReadOnlySpan<char> JoinedSpan(int from, int to)
	{
		var tokens = _tokens[from..to];
		var start = tokens[0].Start;
		var end = tokens[^1].Start + tokens[^1].Length;
		var contiguous = true;
		for (var i = 1; i < tokens.Length && contiguous; i++)
		{
			contiguous = tokens[i].Start == tokens[i - 1].Start + tokens[i - 1].Length;
		}

		if (contiguous)
		{
			return StateLexer.Trim(_text[start..end]);
		}

		_scratch.Truncate(0);
		foreach (var token in tokens)
		{
			_scratch.AddRange(token.Text(_text));
		}

		return StateLexer.Trim(_scratch.AsSpan());
	}

	/// <summary>Text, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Plain(ReadOnlySpan<char> text)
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
		var token = _tokens[Math.Min(_errorAt, _tokens.Length - 1)];
		var offset = Math.Min(token.Start, _text.Length);
		var (line, column) = TextPosition.Of(_text, offset);
		var (bodyLine, _) = TextPosition.Of(source, context.BodyStart);
		var message = _styleError
			?? (token.Kind == Kind.Error
				? string.Create(CultureInfo.InvariantCulture, $"Lexical error on line {line}. Unrecognized text.\n{Excerpt(offset)}")
				: string.Create(
					CultureInfo.InvariantCulture,
					$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {(_expected is { Length: > 0 } ? _expected : "a statement")}, got '{token.Kind}'"));
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Kind == Kind.Error ? 1 : token.Length));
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
