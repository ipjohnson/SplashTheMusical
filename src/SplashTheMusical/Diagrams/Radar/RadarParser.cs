// Upstream grammar: packages/parser/src/language/radar/radar.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Radar.RadarTokenKind;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The parser of <c>packages/parser/src/language/radar/radar.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="RadarLexer"/>:
/// <code>
/// entry Radar: NEWLINE* ('radar-beta' | 'radar-beta:' | 'radar-beta' ':') NEWLINE*
///     (TitleAndAccessibilities | 'axis' axes+=Axis (',' axes+=Axis)* | 'curve' curves+=Curve (',' curves+=Curve)*
///     | options+=Option (',' options+=Option)* | NEWLINE)*;
/// fragment Label: '[' label=STRING ']';
/// Axis: name=ID (Label)?;
/// Curve: name=ID (Label)? '{' Entries '}';
/// fragment Entries: NEWLINE* entries+=NumberEntry (',' NEWLINE* entries+=NumberEntry)* NEWLINE*
///     | NEWLINE* entries+=DetailedEntry (',' NEWLINE* entries+=DetailedEntry)* NEWLINE*;
/// DetailedEntry returns Entry: axis=[Axis:ID] ':'? value=NUMBER;
/// NumberEntry returns Entry: value=NUMBER;
/// Option: name='showLegend' value=BOOLEAN | name='ticks' value=NUMBER | name='max' value=NUMBER
///     | name='min' value=NUMBER | name='graticule' value=GRATICULE;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value, and <c>db.ts</c>'s <c>setOptions</c> keeps the last option of each name.
/// The text is prepared as mermaid.js prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, and the whole of
/// it is lexed first. mermaid.js refuses the parse on any lexer or parser error. After the parse,
/// <c>computeCurveEntries</c> refuses a curve whose entries name axes when there are no axes, or when an axis has no
/// entry, as mermaid.js does.
/// </summary>
internal ref struct RadarParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<RadarToken> _tokens;
	private readonly RadarDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;

	private PooledList<RadarAxis> _axes;
	private PooledList<RadarCurve> _curves;
	private PooledList<RadarEntry> _entries;
	private PooledStringTable _names;
	private PooledChars _value;
	private PooledChars _restored;

	private RadarParser(ReadOnlySpan<char> text, ReadOnlySpan<RadarToken> tokens, DiagramParseContext context, RadarDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	public static RadarDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<RadarToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = RadarLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new RadarDocument();
			var parser = new RadarParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParseRadar();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				var axes = parser._axes.AsSpan();
				var curves = parser._curves.AsSpan();
				if (EntriesError(axes, curves) is { } entriesError)
				{
					var (line, _) = TextPosition.Of(source, context.BodyStart);
					context.AddError(entriesError, line, 1);
					return null;
				}

				document.Axes.AddRange(axes);
				document.Curves.AddRange(curves);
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

	/// <summary>
	/// What <c>computeCurveEntries</c> throws for the first curve whose entries name axes when there are none, or name no
	/// entry for an axis, or <c>null</c>.
	/// </summary>
	internal static string? EntriesError(ReadOnlySpan<RadarAxis> axes, ReadOnlySpan<RadarCurve> curves)
	{
		foreach (var curve in curves)
		{
			if (curve.Entries.Count == 0 || curve.Entries[0].Axis is null)
			{
				continue;
			}

			if (axes.IsEmpty)
			{
				return "Axes must be populated before curves for reference entries";
			}

			foreach (var axis in axes)
			{
				if (!Names(curve.Entries, axis.Name))
				{
					return "Missing entry for axis " + (axis.Label ?? axis.Name);
				}
			}
		}

		return null;
	}

	private static bool Names(List<RadarEntry> entries, string axis)
	{
		foreach (var entry in entries)
		{
			if (entry.Axis == axis)
			{
				return true;
			}
		}

		return false;
	}

	private void Dispose()
	{
		_axes.Dispose();
		_curves.Dispose();
		_entries.Dispose();
		_names.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly RadarToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private RadarToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseRadar()
	{
		SkipNewLines();
		switch (Peek)
		{
			case Kind.RadarBetaColon:
				_ = Take();
				break;
			case Kind.RadarBeta:
				_ = Take();
				if (Peek == Kind.Colon)
				{
					_ = Take();
				}

				break;
			default:
				return Fail("Expecting token of type 'radar-beta' but found");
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
				case Kind.Axis:
					_ = Take();
					do
					{
						if (!ParseAxis())
						{
							return false;
						}
					}
					while (TakeComma());

					break;
				case Kind.Curve:
					_ = Take();
					do
					{
						if (!ParseCurve())
						{
							return false;
						}
					}
					while (TakeComma());

					break;
				case Kind.ShowLegend or Kind.Ticks or Kind.Max or Kind.Min or Kind.Graticule:
					do
					{
						if (!ParseOption())
						{
							return false;
						}
					}
					while (TakeComma());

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

	private bool TakeComma()
	{
		if (Peek != Kind.Comma)
		{
			return false;
		}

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

	/// <summary><c>Axis: name=ID (Label)?</c>.</summary>
	private bool ParseAxis()
	{
		if (Peek != Kind.Id)
		{
			return Fail("Expecting token of type 'ID' but found");
		}

		var name = Name(Take());
		if (!ParseLabel(out var label))
		{
			return false;
		}

		_axes.Add(new RadarAxis(name, label));
		_guard.Elements(_axes.Count + _curves.Count, _cursor);
		return true;
	}

	/// <summary><c>Curve: name=ID (Label)? '{' Entries '}'</c>.</summary>
	private bool ParseCurve()
	{
		if (Peek != Kind.Id)
		{
			return Fail("Expecting token of type 'ID' but found");
		}

		var name = Name(Take());
		if (!ParseLabel(out var label))
		{
			return false;
		}

		if (Peek != Kind.LeftBrace)
		{
			return Fail("Expecting token of type '{' but found");
		}

		_ = Take();
		_entries.Truncate(0);
		if (!ParseEntries())
		{
			return false;
		}

		if (Peek != Kind.RightBrace)
		{
			return Fail("Expecting token of type '}' but found");
		}

		_ = Take();
		var curve = new RadarCurve(name, label);
		curve.Entries.AddRange(_entries.AsSpan());
		_curves.Add(curve);
		_guard.Elements(_axes.Count + _curves.Count, _cursor);
		return true;
	}

	/// <summary>
	/// <c>Entries</c>: newlines, then entries of one kind separated by commas, each comma followed by any newlines, then
	/// newlines. The first entry decides the kind.
	/// </summary>
	private bool ParseEntries()
	{
		SkipNewLines();
		var detailed = Peek == Kind.Id;
		if (!detailed && Peek != Kind.Number)
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [NUMBER]\n  2. [ID]\nbut found:");
		}

		do
		{
			SkipNewLines();
			string? axis = null;
			if (detailed)
			{
				if (Peek != Kind.Id)
				{
					return Fail("Expecting token of type 'ID' but found");
				}

				axis = Name(Take());
				if (Peek == Kind.Colon)
				{
					_ = Take();
				}
			}

			if (Peek != Kind.Number)
			{
				return Fail("Expecting token of type 'NUMBER' but found");
			}

			_entries.Add(new RadarEntry(axis, Number(Take())));
		}
		while (TakeComma());

		SkipNewLines();
		return true;
	}

	/// <summary><c>Label: '[' label=STRING ']'</c>, or <c>null</c> when the next token is not <c>[</c>.</summary>
	private bool ParseLabel(out string? label)
	{
		label = null;
		if (Peek != Kind.LeftBracket)
		{
			return true;
		}

		_ = Take();
		if (Peek != Kind.String)
		{
			return Fail("Expecting token of type 'STRING' but found");
		}

		var token = Take();
		if (Peek != Kind.RightBracket)
		{
			return Fail("Expecting token of type ']' but found");
		}

		_ = Take();
		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(token.Start, token.Length), ref _value);
		label = Store();
		return true;
	}

	private bool ParseOption()
	{
		var option = Take();
		var expected = option.Kind switch
		{
			Kind.ShowLegend => Kind.Boolean,
			Kind.Graticule => Kind.GraticuleValue,
			_ => Kind.Number,
		};
		if (Peek != expected)
		{
			return Fail(expected switch
			{
				Kind.Boolean => "Expecting token of type 'BOOLEAN' but found",
				Kind.GraticuleValue => "Expecting token of type 'GRATICULE' but found",
				_ => "Expecting token of type 'NUMBER' but found",
			});
		}

		var value = Take();
		switch (option.Kind)
		{
			case Kind.ShowLegend:
				_document.ShowLegend = _text[value.Start] == 't';
				break;
			case Kind.Graticule:
				_document.Graticule = _text[value.Start] == 'c' ? RadarGraticule.Circle : RadarGraticule.Polygon;
				break;
			case Kind.Ticks:
				_document.Ticks = Number(value);
				break;
			case Kind.Max:
				_document.Max = Number(value);
				break;
			default:
				_document.Min = Number(value);
				break;
		}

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

	private string Name(RadarToken token) => _names[_names.GetOrAdd(_text.Slice(token.Start, token.Length))];

	/// <summary>langium's conversion of a <c>NUMBER</c>, JavaScript's <c>Number</c>, which reads a number too large for a double as infinity.</summary>
	private readonly double Number(RadarToken token) =>
		double.Parse(_text.Slice(token.Start, token.Length), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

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
