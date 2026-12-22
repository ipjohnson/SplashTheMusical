// Upstream grammar: packages/parser/src/language/cynefin/cynefin.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Cynefin.CynefinTokenKind;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The parser of <c>packages/parser/src/language/cynefin/cynefin.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="CynefinLexer"/>:
/// <code>
/// entry Cynefin: NEWLINE* ("cynefin-beta" | "cynefin-beta:") NEWLINE*
///     (TitleAndAccessibilities | domains+=DomainBlock | transitions+=Transition | NEWLINE)*;
/// DomainBlock: domain=DOMAIN_NAME NEWLINE* (items+=DomainItem NEWLINE*)*;
/// DomainItem: label=STRING;
/// Transition: from=DOMAIN_NAME "-->" to=DOMAIN_NAME (":" label=STRING)? EOL;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value. langium's LL(*) lookahead takes <c>Transition</c> only when the whole
/// statement follows, and a domain block otherwise, which then fails at the <c>--&gt;</c>. The text is prepared as
/// mermaid.js prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first.
/// mermaid.js refuses the parse on any lexer or parser error.
/// </summary>
internal ref struct CynefinParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<CynefinToken> _tokens;
	private readonly CynefinDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private int _elements;
	private string? _error;
	private int _errorAt;

	private PooledChars _value;
	private PooledChars _restored;

	private CynefinParser(ReadOnlySpan<char> text, ReadOnlySpan<CynefinToken> tokens, DiagramParseContext context, CynefinDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context.Limits);
		_cursor = new SourceCursor(text);
	}

	public static CynefinDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<CynefinToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = CynefinLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new CynefinDocument();
			var parser = new CynefinParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseCynefin() || lexerError is not null)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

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
	}

	private readonly CynefinToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	/// <summary>The kind of the token <paramref name="offset"/> after the current one, or <see cref="Kind.End"/> past the last.</summary>
	private readonly Kind PeekAt(int offset) => _tokens[Math.Min(_at + offset, _tokens.Length - 1)].Kind;

	private CynefinToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseCynefin()
	{
		SkipNewLines();
		if (Peek is not (Kind.CynefinBeta or Kind.CynefinBetaColon))
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [cynefin-beta]\n  2. [cynefin-beta:]\nbut found:");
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
				case Kind.Domain when PeekAt(1) == Kind.Arrow && IsTransition():
					ParseTransition();
					break;
				case Kind.Domain:
					ParseDomainBlock();
					break;
				case Kind.End:
					return true;
				default:
					return Fail("Expecting end of file but found");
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

	/// <summary>Whether the tokens from the current one are a whole <c>Transition</c>, its <c>EOL</c> included.</summary>
	private readonly bool IsTransition()
	{
		if (PeekAt(2) != Kind.Domain)
		{
			return false;
		}

		var end = PeekAt(3) == Kind.Colon ? (PeekAt(4) == Kind.String ? PeekAt(5) : Kind.Colon) : PeekAt(3);
		return end is Kind.NewLine or Kind.End;
	}

	private void ParseDomainBlock()
	{
		var block = new CynefinDomainBlock { Domain = DomainOf(Take()) };
		SkipNewLines();
		while (Peek == Kind.String)
		{
			block.Items.Add(StringValue(Take()));
			_guard.Elements(++_elements, _cursor);
			SkipNewLines();
		}

		_document.Domains.Add(block);
	}

	/// <summary>Reads a statement <see cref="IsTransition"/> has checked.</summary>
	private void ParseTransition()
	{
		var from = DomainOf(Take());
		_ = Take();
		var to = DomainOf(Take());
		string? label = null;
		if (Peek == Kind.Colon)
		{
			_ = Take();
			label = StringValue(Take());
		}

		SkipNewLines();
		_document.Transitions.Add(new CynefinTransition { From = from, To = to, Label = label });
		_guard.Elements(++_elements, _cursor);
	}

	private readonly CynefinDomain DomainOf(CynefinToken token) => CynefinLexer.Domain(_text.Slice(token.Start, token.Length));

	private string StringValue(CynefinToken token)
	{
		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(token.Start, token.Length), ref _value);
		return Store();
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
