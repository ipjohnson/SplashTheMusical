// Upstream grammar: packages/mermaid/src/diagrams/sankey/parser/sankey.jison
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Sankey.SankeyTokenKind;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The parser of <c>sankey.jison</c> at mermaid 12.3.0. It reads the tokens of <see cref="SankeyLexer"/> by recursive
/// descent over the grammar:
/// <code>
/// start: SANKEY NEWLINE csv opt_eof
/// csv: record csv_tail
/// csv_tail: NEWLINE csv | /* empty */
/// opt_eof: EOF | /* empty */
/// record: field COMMA field COMMA field
/// field: escaped | non_escaped
/// escaped: DQUOTE ESCAPED_TEXT DQUOTE
/// non_escaped: NON_ESCAPED_TEXT
/// </code>
/// The record's action trims each field and reads <c>""</c> as <c>"</c>, and the value field with <c>parseFloat</c>.
/// The text is prepared as mermaid.js prepares it for every jison diagram, by <see cref="FlowchartText.Prepare"/>, and
/// then as <c>prepareTextForParsing</c> of <c>sankeyUtils.ts</c> does: each run of line breaks becomes one <c>\n</c>,
/// and the space at both ends goes. Its pattern for the space around each row has no <c>m</c> flag, so a line keeps its
/// own space, and a line of only space is a record that fails.
/// </summary>
internal ref struct SankeyParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<SankeyToken> _tokens;
	private readonly SankeyDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _expected;
	private int _errorAt;

	private PooledStringTable _names;
	private PooledList<SankeyLink> _links;
	private PooledChars _scratch;

	private SankeyParser(ReadOnlySpan<char> text, ReadOnlySpan<SankeyToken> tokens, DiagramParseContext context, SankeyDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static SankeyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var prepared = new PooledChars(body.Length + 16);
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<SankeyToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref prepared, foldSpaceAfterBraces: false);
			PrepareForParsing(prepared.AsSpan(), ref text);
			SankeyLexer.Lex(text.AsSpan(), ref tokens);
			var document = new SankeyDocument();
			var parser = new SankeyParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseStart())
				{
					parser.Report(source, context);
					return null;
				}

				document.Links.AddRange(parser._links.AsSpan());
				return document;
			}
			finally
			{
				parser.Dispose();
			}
		}
		finally
		{
			prepared.Dispose();
			text.Dispose();
			tokens.Dispose();
		}
	}

	/// <summary>
	/// <c>prepareTextForParsing</c>: <c>/^[^\S\n\r]+|[^\S\n\r]+$/g</c> taken out, <c>/([\n\r])+/g</c> replaced by
	/// <c>\n</c>, and <c>trim()</c>. The first step only takes space the last one takes too.
	/// </summary>
	internal static void PrepareForParsing(ReadOnlySpan<char> text, ref PooledChars output)
	{
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		var end = text.Length;
		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		text = text[start..end];
		int at;
		while ((at = text.IndexOfAny('\n', '\r')) >= 0)
		{
			output.AddRange(text[..at]);
			output.Add('\n');
			var next = at + 1;
			while (next < text.Length && text[next] is '\n' or '\r')
			{
				next++;
			}

			text = text[next..];
		}

		output.AddRange(text);
	}

	private void Dispose()
	{
		_names.Dispose();
		_links.Dispose();
		_scratch.Dispose();
	}

	private readonly SankeyToken Current => _tokens[Math.Min(_at, _tokens.Length - 1)];

	private readonly Kind Peek => Current.Kind;

	private SankeyToken Take()
	{
		var token = Current;
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	/// <summary><c>start</c>, then <c>$end</c>.</summary>
	private bool ParseStart()
	{
		if (Peek != Kind.Sankey)
		{
			return Fail("'SANKEY'");
		}

		_document.Beta = Take().Length == "sankey-beta".Length;
		if (Peek != Kind.Newline)
		{
			return Fail("'NEWLINE'");
		}

		_ = Take();
		while (true)
		{
			if (!ParseRecord())
			{
				return false;
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
			_guard.Elements(_links.Count, _cursor);
			if (Peek != Kind.Newline)
			{
				break;
			}

			_ = Take();
		}

		if (Peek == Kind.Eof)
		{
			_ = Take();
		}

		return Peek == Kind.End || Fail("'NEWLINE', 'EOF', '$end'");
	}

	/// <summary><c>record</c>: three fields between two commas, and the action's link.</summary>
	private bool ParseRecord()
	{
		if (!ParseField(out var source) || !ParseComma() || !ParseField(out var target) || !ParseComma() || !ParseField(out var value))
		{
			return false;
		}

		var sourceName = Name(source);
		var targetName = Name(target);
		_links.Add(new SankeyLink(sourceName, targetName, SankeyNumber.ParseFloat(Trimmed(value))));
		return true;
	}

	private bool ParseComma()
	{
		if (Peek != Kind.Comma)
		{
			return Fail("'COMMA'");
		}

		_ = Take();
		return true;
	}

	/// <summary><c>field</c>: the token that holds its text.</summary>
	private bool ParseField(out SankeyToken text)
	{
		text = default;
		if (Peek == Kind.NonEscapedText)
		{
			text = Take();
			return true;
		}

		if (Peek != Kind.DQuote)
		{
			return Fail("'DQUOTE', 'NON_ESCAPED_TEXT'");
		}

		_ = Take();
		if (Peek != Kind.EscapedText)
		{
			return Fail("'ESCAPED_TEXT'");
		}

		text = Take();
		if (Peek != Kind.DQuote)
		{
			return Fail("'DQUOTE'");
		}

		_ = Take();
		return true;
	}

	/// <summary>The action's text of the value field: trimmed.</summary>
	private readonly ReadOnlySpan<char> Trimmed(SankeyToken token)
	{
		var text = token.Text(_text);
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		var end = text.Length;
		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}

	/// <summary>The action's text of a source or target field: trimmed, with <c>""</c> read as <c>"</c>.</summary>
	private ReadOnlySpan<char> Field(SankeyToken token)
	{
		var text = Trimmed(token);
		if (!text.Contains("\"\"", StringComparison.Ordinal))
		{
			return text;
		}

		_scratch.Truncate(0);
		int at;
		while ((at = text.IndexOf("\"\"", StringComparison.Ordinal)) >= 0)
		{
			_scratch.AddRange(text[..(at + 1)]);
			text = text[(at + 2)..];
		}

		_scratch.AddRange(text);
		return _scratch.AsSpan();
	}

	private string Name(SankeyToken token) => _names[_names.GetOrAdd(Field(token))];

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
		var message = string.Create(
			CultureInfo.InvariantCulture,
			$"Parse error on line {line}:\n{Excerpt(offset)}\nExpecting {_expected}, got '{Terminal(token.Kind)}'");
		context.AddError(message, line + bodyLine - 1, column, DiagramParseContext.TokenLength(_text, offset, token.Length));
	}

	private static string Terminal(Kind kind) =>
		kind switch
		{
			Kind.End => "$end",
			Kind.Error => "NON_ESCAPED_TEXT",
			Kind.Sankey => "SANKEY",
			Kind.Eof => "EOF",
			Kind.Newline => "NEWLINE",
			Kind.Comma => "COMMA",
			Kind.DQuote => "DQUOTE",
			Kind.EscapedText => "ESCAPED_TEXT",
			_ => "NON_ESCAPED_TEXT",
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
