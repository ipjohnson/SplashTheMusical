// Upstream grammar: packages/parser/src/language/packet/packet.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Packet.PacketTokenKind;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The parser of <c>packages/parser/src/language/packet/packet.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="PacketLexer"/>:
/// <code>
/// entry Packet: NEWLINE* ("packet" | "packet-beta") (TitleAndAccessibilities | blocks+=PacketBlock | NEWLINE)*;
/// PacketBlock: (start=INT ("-" end=INT)? | "+" bits=INT) ":" label=STRING EOL;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value. The text is prepared as mermaid.js prepares every diagram's, by
/// <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js refuses the parse on any lexer
/// or parser error. After the parse, <c>packet/parser.ts</c>'s <c>populate</c> refuses the blocks
/// <see cref="BlockError"/> names, as mermaid.js does.
/// </summary>
internal ref struct PacketParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<PacketToken> _tokens;
	private readonly PacketDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;

	private PooledList<PacketBlock> _blocks;
	private PooledChars _value;
	private PooledChars _restored;

	private PacketParser(ReadOnlySpan<char> text, ReadOnlySpan<PacketToken> tokens, DiagramParseContext context, PacketDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	public static PacketDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<PacketToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = PacketLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new PacketDocument();
			var parser = new PacketParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParsePacket();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				var blocks = parser._blocks.AsSpan();
				if (BlockError(blocks) is { } error)
				{
					var (line, _) = TextPosition.Of(source, context.BodyStart);
					context.AddError(error, line, 1);
					return null;
				}

				document.Blocks.AddRange(blocks);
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
	/// What <c>populate</c> throws for the first block that does not start at the bit after the last block's end, whose
	/// end is before its start, or whose width is 0, or <c>null</c>.
	/// </summary>
	internal static string? BlockError(ReadOnlySpan<PacketBlock> blocks)
	{
		var lastBit = -1.0;
		foreach (var block in blocks)
		{
			if (block.Start is { } first && block.End is { } last && last < first)
			{
				return $"Packet block {Number(first)} - {Number(last)} is invalid. End must be greater than start.";
			}

			var start = block.Start ?? lastBit + 1;
			if (start != lastBit + 1)
			{
				return $"Packet block {Number(start)} - {Number(block.End ?? start)} is not contiguous. It should start from {Number(lastBit + 1)}.";
			}

			if (block.Bits is 0)
			{
				return $"Packet block {Number(start)} is invalid. Cannot have a zero bit field.";
			}

			lastBit = block.End ?? start + (block.Bits ?? 1) - 1;
		}

		return null;
	}

	private static string Number(double value) => JsNumber.ToString(value);

	private void Dispose()
	{
		_blocks.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly PacketToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private PacketToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParsePacket()
	{
		SkipNewLines();
		if (Peek is not (Kind.Packet or Kind.PacketBeta))
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [packet]\n  2. [packet-beta]\nbut found:");
		}

		_ = Take();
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
				case Kind.Int or Kind.Plus:
					if (!ParseBlock())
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

	private bool ParseBlock()
	{
		double? start = null;
		double? end = null;
		double? bits = null;
		var first = Take();
		if (first.Kind == Kind.Plus)
		{
			if (Peek != Kind.Int)
			{
				return Fail("Expecting token of type 'INT' but found");
			}

			bits = Int(Take());
		}
		else
		{
			start = Int(first);
			if (Peek == Kind.Minus)
			{
				_ = Take();
				if (Peek != Kind.Int)
				{
					return Fail("Expecting token of type 'INT' but found");
				}

				end = Int(Take());
			}
		}

		if (Peek != Kind.Colon)
		{
			return Fail("Expecting token of type ':' but found");
		}

		_ = Take();
		if (Peek != Kind.String)
		{
			return Fail("Expecting token of type 'STRING' but found");
		}

		var label = Take();
		if (!ParseEndOfLine())
		{
			return false;
		}

		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(label.Start, label.Length), ref _value);
		_blocks.Add(new PacketBlock { Start = start, End = end, Bits = bits, Label = Store() });
		_guard.Elements(_blocks.Count, _cursor);
		return true;
	}

	/// <summary>langium's <c>convertInt</c>, <c>parseInt</c>, which reads a long run of digits as the nearest double.</summary>
	private readonly double Int(PacketToken token) =>
		double.Parse(_text.Slice(token.Start, token.Length), NumberStyles.None, CultureInfo.InvariantCulture);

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
