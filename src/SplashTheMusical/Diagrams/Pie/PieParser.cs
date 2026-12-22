// Upstream grammar: packages/parser/src/language/pie/pie.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Pie.PieTokenKind;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The parser of <c>packages/parser/src/language/pie/pie.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="PieLexer"/>:
/// <code>
/// entry Pie: NEWLINE* "pie" showData?="showData"? (TitleAndAccessibilities | sections+=PieSection | NEWLINE)*;
/// PieSection: label=STRING ":" value=NUMBER_PIE EOL;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value. The text is prepared as mermaid.js prepares every diagram's, by
/// <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js refuses the parse on any lexer
/// or parser error. After the parse, <c>pieDb.ts</c>'s <c>addSection</c> refuses a negative value, as mermaid.js does.
/// </summary>
internal ref struct PieParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<PieToken> _tokens;
	private readonly PieDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;

	private PooledList<PieSection> _sections;
	private PooledChars _value;
	private PooledChars _restored;

	private PieParser(ReadOnlySpan<char> text, ReadOnlySpan<PieToken> tokens, DiagramParseContext context, PieDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	public static PieDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<PieToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = PieLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new PieDocument();
			var parser = new PieParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParsePie();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				var sections = parser._sections.AsSpan();
				foreach (var section in sections)
				{
					if (section.Value < 0)
					{
						var (line, _) = TextPosition.Of(source, context.BodyStart);
						context.AddError(NegativeMessage(section), line, 1);
						return null;
					}
				}

				document.Sections.AddRange(sections);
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

	/// <summary>What <c>addSection</c> throws for a negative value.</summary>
	private static string NegativeMessage(PieSection section) =>
		$"\"{section.Label}\" has invalid value: {JsNumber.ToString(section.Value)}. Negative values are not allowed in pie charts. All slice values must be >= 0.";

	private void Dispose()
	{
		_sections.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly PieToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private PieToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParsePie()
	{
		SkipNewLines();
		if (Peek != Kind.Pie)
		{
			return Fail("Expecting token of type 'pie' but found");
		}

		_ = Take();
		if (Peek == Kind.ShowData)
		{
			_ = Take();
			_document.ShowData = true;
		}

		while (true)
		{
			switch (Peek)
			{
				case Kind.NewLine:
					_ = Take();
					continue;
				case Kind.AccDescr or Kind.AccTitle or Kind.Title:
					if (!ParseTitleOrAccessibility())
					{
						return false;
					}

					break;
				case Kind.String:
					if (!ParseSection())
					{
						return false;
					}

					break;
				case Kind.End:
					return true;
				default:
					return Fail("Expecting token of type 'EOF' but found");
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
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

	private bool ParseSection()
	{
		var label = Take();
		if (Peek != Kind.Colon)
		{
			return Fail("Expecting token of type ':' but found");
		}

		_ = Take();
		if (Peek != Kind.Number)
		{
			return Fail("Expecting token of type 'NUMBER_PIE' but found");
		}

		var number = Take();
		if (!ParseEndOfLine())
		{
			return false;
		}

		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(label.Start, label.Length), ref _value);
		var value = double.Parse(_text.Slice(number.Start, number.Length), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
		_sections.Add(new PieSection(Store(), value));
		_guard.Elements(_sections.Count, _cursor);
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
			return Fail("Expecting token of type 'NEWLINE' but found");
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
