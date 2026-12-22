// Upstream grammar: packages/parser/src/language/railroad/railroad.langium
// Upstream grammar: packages/parser/src/language/railroad-ebnf/railroad-ebnf.langium
// Upstream grammar: packages/parser/src/language/railroad-abnf/railroad-abnf.langium
// Upstream grammar: packages/parser/src/language/railroad-peg/railroad-peg.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Railroad.RailroadTokenKind;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The parsers of <c>railroad.langium</c>, <c>railroad-ebnf.langium</c>, <c>railroad-abnf.langium</c> and
/// <c>railroad-peg.langium</c> at mermaid 12.3.0, over the tokens of <see cref="RailroadLexer"/>, with the transforms of
/// <c>railroadParser.ts</c>, <c>ebnfParser.ts</c>, <c>abnfParser.ts</c> and <c>pegParser.ts</c>:
/// <code>
/// entry Railroad: 'railroad-beta' ((title=TITLE | accTitle=ACC_TITLE | accDescr=ACC_DESCR))* rules+=RailroadRule*;
/// RailroadRule: name=RR_ID '=' definition=RailroadExpression ';';
/// RailroadExpression: 'sequence' '(' elements+=RailroadExpression (',' elements+=RailroadExpression)* ')'
///     | 'choice' '(' ... ')' | 'optional' '(' element=RailroadExpression ')' | 'oneOrMore' '(' ... ')'
///     | 'zeroOrMore' '(' ... ')' | 'terminal' '(' value=RR_STRING ')' | 'nonterminal' '(' ... ')' | 'special' '(' ... ')';
///
/// entry RailroadEbnf: 'railroad-ebnf-beta' ((title=TITLE | accTitle=ACC_TITLE | accDescr=ACC_DESCR))* rules+=EbnfRule*;
/// EbnfRule: name=EBNF_ID ('=' | '::=') definition=EbnfChoice ';';
/// EbnfChoice: alternatives+=EbnfSequence ('|' alternatives+=EbnfSequence)*;
/// EbnfSequence: elements+=EbnfTerm (','? elements+=EbnfTerm)*;
/// EbnfTerm: base=EbnfPrimary postfixes+=EbnfPostfix*;
/// EbnfPrimary: EBNF_STRING | EBNF_SPECIAL_SEQUENCE | EBNF_ID | '(' EbnfChoice ')' | '[' EbnfChoice ']' | '{' EbnfChoice '}';
/// EbnfPostfix: '?' | '*' | '+' | '-' except=EbnfPrimary;
///
/// entry RailroadAbnf: 'railroad-abnf-beta' ((title=TITLE | accTitle=ACC_TITLE | accDescr=ACC_DESCR))* rules+=AbnfRule*;
/// AbnfRule: name=ABNF_RULENAME '=' definition=AbnfAlternation ';';
/// AbnfAlternation: alternatives+=AbnfConcatenation ('/' alternatives+=AbnfConcatenation)*;
/// AbnfConcatenation: elements+=AbnfElement+;
/// AbnfElement: (repeat=ABNF_REPEAT | repeat=ABNF_EXACT_REPEAT)? primary=AbnfPrimary;
/// AbnfPrimary: ABNF_STRING | ABNF_NUMVAL | ABNF_RULENAME | '(' AbnfAlternation ')' | '[' AbnfAlternation ']';
///
/// entry RailroadPeg: 'railroad-peg-beta' ((title=TITLE | accTitle=ACC_TITLE | accDescr=ACC_DESCR))* rules+=PegRule*;
/// PegRule: name=PEG_ID '&lt;-' definition=PegOrderedChoice ';';
/// PegOrderedChoice: alternatives+=PegSequence ('/' alternatives+=PegSequence)*;
/// PegSequence: elements+=PegPrefix+;
/// PegPrefix: (operator='&amp;' | operator='!')? suffix=PegSuffix;
/// PegSuffix: primary=PegPrimary (operator='?' | operator='*' | operator='+')?;
/// PegPrimary: PEG_STRING | PEG_ID | '(' PegOrderedChoice ')' | '.';
/// </code>
/// A repeated assignment keeps the last value. A sequence or choice of one expression is that expression, a group is
/// what it holds, and each postfix wraps the term so far, as the transforms do. ABNF's <c>n*m</c> and <c>n</c> read
/// their counts as <c>parseInt</c> does, and a count of 0 to 1 is an optional expression. ABNF reads a string and a
/// quoted title without escapes, and a number value as a terminal of its text. The text is prepared as mermaid.js
/// prepares every diagram's, by <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js
/// refuses the parse on any lexer or parser error.
/// </summary>
internal ref struct RailroadParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<RailroadToken> _tokens;
	private readonly RailroadDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private int _elements;
	private string? _error;
	private int _errorAt;

	private PooledChars _value;
	private PooledChars _converted;
	private PooledChars _restored;
	private PooledList<RailroadExpression> _stack;

	private RailroadParser(ReadOnlySpan<char> text, ReadOnlySpan<RailroadToken> tokens, DiagramParseContext context, RailroadDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static RailroadDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context, RailroadNotation notation)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<RailroadToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = RailroadLexer.Lex(text.AsSpan(), notation, ref tokens);
			var document = new RailroadDocument { Notation = notation };
			var parser = new RailroadParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				if (!parser.ParseDiagram() || lexerError is not null)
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
		_converted.Dispose();
		_restored.Dispose();
		_stack.Dispose();
	}

	private readonly RailroadToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private RailroadToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseDiagram()
	{
		if (Peek != Kind.Header)
		{
			return Fail($"Expecting token of type '{RailroadLexer.Header(_document.Notation)}' but found");
		}

		_ = Take();
		while (Peek is Kind.Title or Kind.AccTitle or Kind.AccDescr)
		{
			ParseTitleOrAccessibility();
		}

		while (Peek == Kind.Id)
		{
			if (!ParseRule())
			{
				return false;
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}

		return Peek == Kind.End || Fail("Expecting token of type 'EOF' but found");
	}

	private void ParseTitleOrAccessibility()
	{
		var token = Take();
		var text = _text.Slice(token.Start, token.Length);
		_value.Truncate(0);
		switch (token.Kind)
		{
			case Kind.AccDescr:
				CommonTerminals.AccDescrValue(text, ref _value);
				_document.AccessibilityDescription = Store(_value.AsSpan());
				break;
			case Kind.AccTitle:
				CommonTerminals.AccTitleValue(text, ref _value);
				_document.AccessibilityTitle = Store(_value.AsSpan());
				break;
			default:
				CommonTerminals.TitleValue(text, ref _value);
				var title = _value.AsSpan();
				if (RailroadText.IsQuoted(title))
				{
					_converted.Truncate(0);
					RailroadText.Unquote(title, _document.Notation, ref _converted);
					title = _converted.AsSpan();
				}

				_document.DiagramTitle = Store(title);
				break;
		}
	}

	private bool ParseRule()
	{
		var name = Take();
		var notation = _document.Notation;
		var defined = notation switch
		{
			RailroadNotation.Ebnf => Peek is Kind.Equals or Kind.DefinedAs,
			RailroadNotation.Peg => Peek == Kind.Arrow,
			_ => Peek == Kind.Equals,
		};
		if (defined)
		{
			_ = Take();
		}
		else
		{
			return Fail(notation switch
			{
				RailroadNotation.Ebnf => "Expecting: one of these possible Token sequences:\n  1. [=]\n  2. [::=]\nbut found:",
				RailroadNotation.Peg => "Expecting token of type '<-' but found",
				_ => "Expecting token of type '=' but found",
			});
		}

		var definition = notation switch
		{
			RailroadNotation.Ebnf => ParseChoice(1),
			RailroadNotation.Abnf => ParseAbnfAlternation(1),
			RailroadNotation.Peg => ParsePegChoice(1),
			_ => ParseExpression(1),
		};
		if (definition is null)
		{
			return false;
		}

		if (!Expect(Kind.Semicolon, ";"))
		{
			return false;
		}

		_document.Rules.Add(new RailroadRule { Name = Store(_text.Slice(name.Start, name.Length)), Definition = definition });
		return true;
	}

	/// <summary><c>RailroadExpression</c>, with <c>transformExpression</c>.</summary>
	private RailroadExpression? ParseExpression(int depth)
	{
		_guard.Depth(depth, _cursor);
		_guard.Elements(++_elements, _cursor);
		if (Peek is not (Kind.Sequence or Kind.Choice or Kind.Optional or Kind.OneOrMore or Kind.ZeroOrMore or Kind.Terminal or Kind.Nonterminal or Kind.Special))
		{
			return FailWith("Expecting: one of these possible Token sequences:\n  1. [sequence]\n  2. [choice]\n  3. [optional]\n  4. [oneOrMore]\n  5. [zeroOrMore]\n  6. [terminal]\n  7. [nonterminal]\n  8. [special]\nbut found:");
		}

		var keyword = Take();
		if (!Expect(Kind.OpenParen, "("))
		{
			return null;
		}

		RailroadExpression? result;
		switch (keyword.Kind)
		{
			case Kind.Terminal or Kind.Nonterminal or Kind.Special:
				if (Peek != Kind.String)
				{
					return FailWith("Expecting token of type 'RR_STRING' but found");
				}

				var value = StringValue(Take());
				if (keyword.Kind == Kind.Terminal)
				{
					result = new RailroadTerminal { Value = value };
				}
				else if (keyword.Kind == Kind.Nonterminal)
				{
					result = new RailroadNonterminal { Name = value };
				}
				else
				{
					result = new RailroadSpecial { Text = value };
				}

				break;
			case Kind.Sequence or Kind.Choice:
				var start = _stack.Count;
				while (true)
				{
					if (ParseExpression(depth + 1) is not { } element)
					{
						return null;
					}

					_stack.Add(element);
					if (Peek != Kind.Comma)
					{
						break;
					}

					_ = Take();
				}

				result = keyword.Kind == Kind.Sequence ? Sequence(start) : Choice(start);
				break;
			default:
				if (ParseExpression(depth + 1) is not { } inner)
				{
					return null;
				}

				if (keyword.Kind == Kind.Optional)
				{
					result = new RailroadOptional { Element = inner };
				}
				else if (keyword.Kind == Kind.OneOrMore)
				{
					result = new RailroadRepetition { Element = inner, Min = 1 };
				}
				else
				{
					result = new RailroadRepetition { Element = inner, Min = 0 };
				}

				break;
		}

		return Expect(Kind.CloseParen, ")") ? result : null;
	}

	/// <summary><c>EbnfChoice</c>, with <c>transformChoice</c>.</summary>
	private RailroadExpression? ParseChoice(int depth)
	{
		_guard.Depth(depth, _cursor);
		var start = _stack.Count;
		while (true)
		{
			if (ParseSequence(depth) is not { } alternative)
			{
				return null;
			}

			_stack.Add(alternative);
			if (Peek != Kind.Bar)
			{
				return Choice(start);
			}

			_ = Take();
		}
	}

	/// <summary><c>EbnfSequence</c>, with <c>transformSequence</c>.</summary>
	private RailroadExpression? ParseSequence(int depth)
	{
		var start = _stack.Count;
		while (true)
		{
			if (ParseTerm(depth) is not { } term)
			{
				return null;
			}

			_stack.Add(term);
			if (Peek == Kind.Comma)
			{
				_ = Take();
			}
			else if (!StartsPrimary(Peek))
			{
				return Sequence(start);
			}
		}
	}

	/// <summary><c>EbnfTerm</c>, with <c>transformTerm</c>: each postfix wraps the term so far.</summary>
	private RailroadExpression? ParseTerm(int depth)
	{
		if (ParsePrimary(depth) is not { } term)
		{
			return null;
		}

		while (true)
		{
			switch (Peek)
			{
				case Kind.Question:
					_ = Take();
					term = new RailroadOptional { Element = term };
					break;
				case Kind.Star:
					_ = Take();
					term = new RailroadRepetition { Element = term, Min = 0 };
					break;
				case Kind.Plus:
					_ = Take();
					term = new RailroadRepetition { Element = term, Min = 1 };
					break;
				case Kind.Minus:
					_ = Take();
					if (ParsePrimary(depth) is not { } except)
					{
						return null;
					}

					term = new RailroadExclusion { Element = term, Except = except };
					break;
				default:
					return term;
			}

			_guard.Elements(++_elements, _cursor);
		}
	}

	/// <summary><c>EbnfPrimary</c>, with <c>transformPrimary</c>.</summary>
	private RailroadExpression? ParsePrimary(int depth)
	{
		_guard.Elements(++_elements, _cursor);
		if (!StartsPrimary(Peek))
		{
			return FailWith("Expecting: one of these possible Token sequences:\n  1. [EBNF_STRING]\n  2. [EBNF_SPECIAL_SEQUENCE]\n  3. [EBNF_ID]\n  4. [(]\n  5. [[]\n  6. [{]\nbut found:");
		}

		var token = Take();
		switch (token.Kind)
		{
			case Kind.String:
				return new RailroadTerminal { Value = StringValue(token) };
			case Kind.SpecialSequence:
				var inner = _text.Slice(token.Start + 1, token.Length - 2);
				var start = 0;
				var end = inner.Length;
				while (start < end && PreambleParser.IsSpace(inner[start]))
				{
					start++;
				}

				while (end > start && PreambleParser.IsSpace(inner[end - 1]))
				{
					end--;
				}

				return new RailroadSpecial { Text = Store(inner[start..end]) };
			case Kind.Id:
				return new RailroadNonterminal { Name = Store(_text.Slice(token.Start, token.Length)) };
			case Kind.OpenParen:
				var group = ParseChoice(depth + 1);
				return group is not null && Expect(Kind.CloseParen, ")") ? group : null;
			case Kind.OpenBracket:
				var optional = ParseChoice(depth + 1);
				if (optional is null || !Expect(Kind.CloseBracket, "]"))
				{
					return null;
				}

				return new RailroadOptional { Element = optional };
			default:
				var repeated = ParseChoice(depth + 1);
				if (repeated is null || !Expect(Kind.CloseBrace, "}"))
				{
					return null;
				}

				return new RailroadRepetition { Element = repeated, Min = 0 };
		}
	}

	private static bool StartsPrimary(Kind kind) =>
		kind is Kind.String or Kind.SpecialSequence or Kind.Id or Kind.OpenParen or Kind.OpenBracket or Kind.OpenBrace;

	/// <summary><c>AbnfAlternation</c>, with <c>transformAlternation</c>.</summary>
	private RailroadExpression? ParseAbnfAlternation(int depth)
	{
		_guard.Depth(depth, _cursor);
		var start = _stack.Count;
		while (true)
		{
			if (ParseAbnfConcatenation(depth) is not { } alternative)
			{
				return null;
			}

			_stack.Add(alternative);
			if (Peek != Kind.Slash)
			{
				return Choice(start);
			}

			_ = Take();
		}
	}

	/// <summary><c>AbnfConcatenation</c>, with <c>transformConcatenation</c>.</summary>
	private RailroadExpression? ParseAbnfConcatenation(int depth)
	{
		var start = _stack.Count;
		do
		{
			if (ParseAbnfElement(depth) is not { } element)
			{
				return null;
			}

			_stack.Add(element);
		}
		while (Peek is Kind.Repeat or Kind.ExactRepeat or Kind.String or Kind.NumVal or Kind.Id or Kind.OpenParen or Kind.OpenBracket);

		return Sequence(start);
	}

	/// <summary>
	/// <c>AbnfElement</c>, with <c>transformElement</c> and <c>parseRepeat</c>: <c>n*m</c> repeats from n, or 0, to m,
	/// or without bound, <c>n</c> exactly n times, and 0 to 1 times is an optional expression.
	/// </summary>
	private RailroadExpression? ParseAbnfElement(int depth)
	{
		int? min = null;
		int? max = null;
		if (Peek is Kind.Repeat or Kind.ExactRepeat)
		{
			var token = Take();
			var repeat = _text.Slice(token.Start, token.Length);
			var star = repeat.IndexOf('*');
			if (star < 0)
			{
				min = max = Count(repeat);
			}
			else
			{
				min = Count(repeat[..star]);
				max = star + 1 < repeat.Length ? Count(repeat[(star + 1)..]) : null;
			}
		}

		if (ParseAbnfPrimary(depth) is not { } inner)
		{
			return null;
		}

		if (min is not { } least)
		{
			return inner;
		}

		_guard.Elements(++_elements, _cursor);
		if (least == 0 && max is 1)
		{
			return new RailroadOptional { Element = inner };
		}

		return new RailroadRepetition { Element = inner, Min = least, Max = max };
	}

	/// <summary><c>parseInt</c> of a run of digits, with an empty run as 0 and a count past <see cref="int.MaxValue"/> as it.</summary>
	private static int Count(ReadOnlySpan<char> digits)
	{
		var count = 0L;
		foreach (var digit in digits)
		{
			count = Math.Min(count * 10 + (digit - '0'), int.MaxValue);
		}

		return (int)count;
	}

	/// <summary><c>AbnfPrimary</c>, with <c>transformPrimary</c>.</summary>
	private RailroadExpression? ParseAbnfPrimary(int depth)
	{
		_guard.Elements(++_elements, _cursor);
		var token = Current;
		switch (token.Kind)
		{
			case Kind.String:
				_ = Take();
				return new RailroadTerminal { Value = Store(_text.Slice(token.Start + 1, token.Length - 2)) };
			case Kind.NumVal:
				_ = Take();
				return new RailroadTerminal { Value = Store(_text.Slice(token.Start, token.Length)) };
			case Kind.Id:
				_ = Take();
				return new RailroadNonterminal { Name = Store(_text.Slice(token.Start, token.Length)) };
			case Kind.OpenParen:
				_ = Take();
				var group = ParseAbnfAlternation(depth + 1);
				return group is not null && Expect(Kind.CloseParen, ")") ? group : null;
			case Kind.OpenBracket:
				_ = Take();
				var optional = ParseAbnfAlternation(depth + 1);
				if (optional is null || !Expect(Kind.CloseBracket, "]"))
				{
					return null;
				}

				return new RailroadOptional { Element = optional };
			default:
				return FailWith("Expecting: one of these possible Token sequences:\n  1. [ABNF_STRING]\n  2. [ABNF_NUMVAL]\n  3. [ABNF_RULENAME]\n  4. [(]\n  5. [[]\nbut found:");
		}
	}

	/// <summary><c>PegOrderedChoice</c>, with <c>transformOrderedChoice</c>.</summary>
	private RailroadExpression? ParsePegChoice(int depth)
	{
		_guard.Depth(depth, _cursor);
		var start = _stack.Count;
		while (true)
		{
			if (ParsePegSequence(depth) is not { } alternative)
			{
				return null;
			}

			_stack.Add(alternative);
			if (Peek != Kind.Slash)
			{
				return Choice(start);
			}

			_ = Take();
		}
	}

	/// <summary><c>PegSequence</c>, with <c>transformSequence</c>.</summary>
	private RailroadExpression? ParsePegSequence(int depth)
	{
		var start = _stack.Count;
		do
		{
			if (ParsePegPrefix(depth) is not { } element)
			{
				return null;
			}

			_stack.Add(element);
		}
		while (Peek is Kind.Ampersand or Kind.Bang or Kind.String or Kind.Id or Kind.OpenParen or Kind.Dot);

		return Sequence(start);
	}

	/// <summary><c>PegPrefix</c> and <c>PegSuffix</c>, with <c>transformPrefix</c> and <c>transformSuffix</c>.</summary>
	private RailroadExpression? ParsePegPrefix(int depth)
	{
		var prefix = Peek is Kind.Ampersand or Kind.Bang ? Take().Kind : (Kind?)null;
		if (ParsePegPrimary(depth) is not { } term)
		{
			return null;
		}

		switch (Peek)
		{
			case Kind.Question:
				_ = Take();
				term = new RailroadOptional { Element = term };
				_guard.Elements(++_elements, _cursor);
				break;
			case Kind.Star or Kind.Plus:
				term = new RailroadRepetition { Element = term, Min = Take().Kind == Kind.Plus ? 1 : 0 };
				_guard.Elements(++_elements, _cursor);
				break;
		}

		if (prefix is not { } op)
		{
			return term;
		}

		_guard.Elements(++_elements, _cursor);
		return new RailroadLookahead { Element = term, Negative = op == Kind.Bang };
	}

	/// <summary><c>PegPrimary</c>, with <c>transformPrimary</c>: <c>.</c> is the special node <c>.</c>.</summary>
	private RailroadExpression? ParsePegPrimary(int depth)
	{
		_guard.Elements(++_elements, _cursor);
		var token = Current;
		switch (token.Kind)
		{
			case Kind.String:
				_ = Take();
				return new RailroadTerminal { Value = StringValue(token) };
			case Kind.Id:
				_ = Take();
				return new RailroadNonterminal { Name = Store(_text.Slice(token.Start, token.Length)) };
			case Kind.OpenParen:
				_ = Take();
				var group = ParsePegChoice(depth + 1);
				return group is not null && Expect(Kind.CloseParen, ")") ? group : null;
			case Kind.Dot:
				_ = Take();
				return new RailroadSpecial { Text = "." };
			default:
				return FailWith("Expecting: one of these possible Token sequences:\n  1. [PEG_STRING]\n  2. [PEG_ID]\n  3. [(]\n  4. [.]\nbut found:");
		}
	}

	/// <summary>The expression on the stack from <paramref name="start"/>, or a sequence of them, taken off the stack.</summary>
	private RailroadExpression Sequence(int start)
	{
		if (_stack.Count - start == 1)
		{
			return Pop(start);
		}

		var sequence = new RailroadSequence();
		sequence.Elements.AddRange(_stack.AsSpan()[start..]);
		_stack.Truncate(start);
		return sequence;
	}

	/// <summary>The expression on the stack from <paramref name="start"/>, or a choice of them, taken off the stack.</summary>
	private RailroadExpression Choice(int start)
	{
		if (_stack.Count - start == 1)
		{
			return Pop(start);
		}

		var choice = new RailroadChoice();
		choice.Alternatives.AddRange(_stack.AsSpan()[start..]);
		_stack.Truncate(start);
		return choice;
	}

	private RailroadExpression Pop(int start)
	{
		var only = _stack[start];
		_stack.Truncate(start);
		return only;
	}

	private bool Expect(Kind kind, string image)
	{
		if (Peek == kind)
		{
			_ = Take();
			return true;
		}

		return Fail($"Expecting token of type '{image}' but found");
	}

	private string StringValue(RailroadToken token)
	{
		_converted.Truncate(0);
		RailroadText.Unescape(_text.Slice(token.Start, token.Length), ref _converted);
		return Store(_converted.AsSpan());
	}

	/// <summary><paramref name="value"/> as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store(ReadOnlySpan<char> value)
	{
		if (!FlowchartText.HasPlaceholder(value))
		{
			return value.ToString();
		}

		_restored.Truncate(0);
		FlowchartText.Restore(value, ref _restored);
		return _restored.AsSpan().ToString();
	}

	private RailroadExpression? FailWith(string message)
	{
		_ = Fail(message);
		return null;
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
			if (token.Kind == Kind.End)
			{
				parserError = $"Parse error on line ?, column ?: {_error} ``.";
			}
			else
			{
				var (line, column) = TextPosition.Of(_text, token.Start);
				parserError = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}, column {column}: {_error} `{_text.Slice(token.Start, token.Length)}`.");
			}
		}

		var refused = _error is null ? default : _tokens[_errorAt];
		LangiumError.Add(context, $"Parsing failed: {lexerError} {parserError}".Trim(), source, _text, lexerError, _error is null ? -1 : refused.Start, refused.Length);
	}
}
