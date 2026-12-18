using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// Writes a <see cref="RailroadDocument"/> in its notation: the header, then the title, the accessibility statements
/// and one rule per line. The railroad notation writes each expression as its call, such as
/// <c>sequence(terminal("a"), nonterminal("b"))</c>. EBNF writes a choice with <c>|</c>, a sequence with <c>,</c>, an
/// optional expression in <c>[ ]</c>, zero or more in <c>{ }</c>, one or more with <c>+</c>, an exception with
/// <c>-</c> and a special sequence in <c>? ?</c>, and groups an expression in <c>( )</c> where it would otherwise read
/// as another. ABNF writes a choice with <c>/</c>, a sequence with spaces, an optional expression in <c>[ ]</c> and a
/// repetition with its counts before it, as <c>*</c>, <c>1*</c>, <c>2*5</c> or <c>3</c>. PEG writes a choice with
/// <c>/</c>, a sequence with spaces, <c>?</c>, <c>*</c> and <c>+</c> after a primary, a lookahead with <c>&amp;</c> or
/// <c>!</c> before it and the special <c>.</c> as <c>.</c>. Both group an expression in <c>( )</c> where it would
/// otherwise read as another. A string is written in double quotes, with <c>"</c>, <c>\</c>, line breaks and the
/// second <c>%</c> of <c>%%</c> escaped, except in ABNF, whose strings have no escapes. A title is written as it is
/// when it reads back as itself, and in quotes otherwise.
/// </summary>
/// <remarks>
/// A document that no text reads back as itself is refused: a sequence or choice of fewer than two expressions, a
/// repetition other than zero or one or more without an upper bound outside ABNF, a repetition of 0 to 1 in ABNF, an
/// exception outside EBNF, a lookahead outside PEG, a special sequence in ABNF and any but <c>.</c> in PEG, a rule name
/// or nonterminal that is not a name of the notation or that the lexer reads as another token, such as
/// <c>titles</c>, an EBNF special sequence whose text has a <c>?</c> or <c>;</c> or starts or ends with space, an ABNF
/// string with a <c>"</c>, an accessibility text that the value converter changes, and text that mermaid.js rewrites
/// before the lexer reads it.
/// </remarks>
internal static class RailroadWriter
{
	public static void Write(RailroadDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var notation = document.Notation;
		var body = new StringBuilder();
		body.Append(RailroadLexer.Header(notation)).Append('\n');
		if (document.DiagramTitle is { } title)
		{
			body.Append(TitleLine(title, notation)).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, RailroadTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(
				accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}",
				accDescr,
				RailroadTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(body, document, "");
		foreach (var rule in document.Rules)
		{
			ArgumentNullException.ThrowIfNull(rule, nameof(document));
			ArgumentNullException.ThrowIfNull(rule.Definition, nameof(document));
			CheckName(rule.Name, notation);
			body.Append(rule.Name).Append(notation == RailroadNotation.Peg ? " <- " : " = ");
			switch (notation)
			{
				case RailroadNotation.Ebnf:
					WriteChoice(body, rule.Definition);
					break;
				case RailroadNotation.Abnf:
					WriteAlternation(body, rule.Definition);
					break;
				case RailroadNotation.Peg:
					WriteOrderedChoice(body, rule.Definition);
					break;
				default:
					WriteCall(body, rule.Definition);
					break;
			}

			body.Append(" ;\n");
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !PieWriter.Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	/// <summary>An expression of the railroad notation.</summary>
	private static void WriteCall(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				WriteString(body.Append("terminal("), terminal.Value).Append(')');
				break;
			case RailroadNonterminal nonterminal:
				WriteString(body.Append("nonterminal("), nonterminal.Name).Append(')');
				break;
			case RailroadSpecial special:
				WriteString(body.Append("special("), special.Text).Append(')');
				break;
			case RailroadSequence sequence:
				WriteCalls(body.Append("sequence("), sequence.Elements);
				break;
			case RailroadChoice choice:
				WriteCalls(body.Append("choice("), choice.Alternatives);
				break;
			case RailroadOptional optional:
				WriteCall(body.Append("optional("), Element(optional.Element));
				body.Append(')');
				break;
			case RailroadRepetition repetition:
				WriteCall(body.Append(CheckMin(repetition) == 0 ? "zeroOrMore(" : "oneOrMore("), Element(repetition.Element));
				body.Append(')');
				break;
			default:
				throw Unwritable(expression, RailroadNotation.Railroad);
		}
	}

	private static void WriteCalls(StringBuilder body, List<RailroadExpression> items)
	{
		CheckCount(items);
		for (var i = 0; i < items.Count; i++)
		{
			if (i > 0)
			{
				body.Append(", ");
			}

			WriteCall(body, Element(items[i]));
		}

		body.Append(')');
	}

	/// <summary><c>EbnfChoice</c>: alternatives with <c>|</c>, a choice among them grouped.</summary>
	private static void WriteChoice(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadChoice choice)
		{
			WriteSequence(body, expression);
			return;
		}

		CheckCount(choice.Alternatives);
		for (var i = 0; i < choice.Alternatives.Count; i++)
		{
			if (i > 0)
			{
				body.Append(" | ");
			}

			var alternative = Element(choice.Alternatives[i]);
			if (alternative is RailroadChoice)
			{
				WriteGroup(body, alternative);
			}
			else
			{
				WriteSequence(body, alternative);
			}
		}
	}

	/// <summary><c>EbnfSequence</c>: terms with <c>,</c>, a sequence or choice among them grouped.</summary>
	private static void WriteSequence(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadSequence sequence)
		{
			WriteTerm(body, expression);
			return;
		}

		CheckCount(sequence.Elements);
		for (var i = 0; i < sequence.Elements.Count; i++)
		{
			if (i > 0)
			{
				body.Append(", ");
			}

			WriteTerm(body, Element(sequence.Elements[i]));
		}
	}

	/// <summary><c>EbnfTerm</c>: a primary with the postfixes <c>+</c> and <c>- except</c>.</summary>
	private static void WriteTerm(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadRepetition repetition when CheckMin(repetition) == 1:
				WriteTerm(body, Element(repetition.Element));
				body.Append('+');
				break;
			case RailroadExclusion exclusion:
				WriteTerm(body, Element(exclusion.Element));
				body.Append(" - ");
				WritePrimary(body, Element(exclusion.Except));
				break;
			default:
				WritePrimary(body, expression);
				break;
		}
	}

	/// <summary><c>EbnfPrimary</c>, with any other expression grouped.</summary>
	private static void WritePrimary(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				WriteString(body, terminal.Value);
				break;
			case RailroadNonterminal nonterminal:
				CheckName(nonterminal.Name, RailroadNotation.Ebnf);
				body.Append(nonterminal.Name);
				break;
			case RailroadSpecial special:
				CheckSpecial(special.Text);
				body.Append("? ").Append(special.Text).Append(" ?");
				break;
			case RailroadOptional optional:
				body.Append("[ ");
				WriteChoice(body, Element(optional.Element));
				body.Append(" ]");
				break;
			case RailroadRepetition repetition when CheckMin(repetition) == 0:
				body.Append("{ ");
				WriteChoice(body, Element(repetition.Element));
				body.Append(" }");
				break;
			case RailroadSequence or RailroadChoice or RailroadRepetition or RailroadExclusion:
				WriteGroup(body, expression);
				break;
			default:
				throw Unwritable(expression, RailroadNotation.Ebnf);
		}
	}

	private static void WriteGroup(StringBuilder body, RailroadExpression expression)
	{
		body.Append("( ");
		WriteChoice(body, expression);
		body.Append(" )");
	}

	/// <summary><c>AbnfAlternation</c>: concatenations with <c>/</c>, a choice among them grouped.</summary>
	private static void WriteAlternation(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadChoice choice)
		{
			WriteConcatenation(body, expression);
			return;
		}

		CheckCount(choice.Alternatives);
		for (var i = 0; i < choice.Alternatives.Count; i++)
		{
			if (i > 0)
			{
				body.Append(" / ");
			}

			var alternative = Element(choice.Alternatives[i]);
			if (alternative is RailroadChoice)
			{
				WriteAbnfPrimary(body, alternative);
			}
			else
			{
				WriteConcatenation(body, alternative);
			}
		}
	}

	/// <summary><c>AbnfConcatenation</c>: elements with spaces, a sequence or choice among them grouped.</summary>
	private static void WriteConcatenation(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadSequence sequence)
		{
			WriteAbnfElement(body, expression);
			return;
		}

		CheckCount(sequence.Elements);
		for (var i = 0; i < sequence.Elements.Count; i++)
		{
			if (i > 0)
			{
				body.Append(' ');
			}

			WriteAbnfElement(body, Element(sequence.Elements[i]));
		}
	}

	/// <summary><c>AbnfElement</c>: a primary, with the counts of a repetition before it.</summary>
	private static void WriteAbnfElement(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadRepetition repetition)
		{
			WriteAbnfPrimary(body, expression);
			return;
		}

		var (min, max) = (repetition.Min, repetition.Max);
		if (min < 0 || max is < 0 || (min == 0 && max is 1))
		{
			throw new ArgumentException($"ABNF has no repetition of {min} to {max?.ToString(CultureInfo.InvariantCulture) ?? "any"} times. A repetition of 0 to 1 reads back as an optional expression.", nameof(expression));
		}

		if (max.HasValue && max.Value == min)
		{
			body.Append(CultureInfo.InvariantCulture, $"{min}");
		}
		else
		{
			if (min > 0)
			{
				body.Append(CultureInfo.InvariantCulture, $"{min}");
			}

			body.Append('*');
			if (max is { } most)
			{
				body.Append(CultureInfo.InvariantCulture, $"{most}");
			}
		}

		WriteAbnfPrimary(body, Element(repetition.Element));
	}

	/// <summary><c>AbnfPrimary</c>, with any other expression grouped.</summary>
	private static void WriteAbnfPrimary(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				ArgumentNullException.ThrowIfNull(terminal.Value, nameof(expression));
				if (terminal.Value.Contains('"', StringComparison.Ordinal))
				{
					throw new ArgumentException($"The ABNF string {terminal.Value} holds a \", which ABNF cannot escape.", nameof(expression));
				}

				body.Append('"').Append(terminal.Value).Append('"');
				break;
			case RailroadNonterminal nonterminal:
				CheckName(nonterminal.Name, RailroadNotation.Abnf);
				body.Append(nonterminal.Name);
				break;
			case RailroadOptional optional:
				body.Append("[ ");
				WriteAlternation(body, Element(optional.Element));
				body.Append(" ]");
				break;
			case RailroadSequence or RailroadChoice or RailroadRepetition:
				body.Append("( ");
				WriteAlternation(body, expression);
				body.Append(" )");
				break;
			default:
				throw Unwritable(expression, RailroadNotation.Abnf);
		}
	}

	/// <summary><c>PegOrderedChoice</c>: sequences with <c>/</c>, a choice among them grouped.</summary>
	private static void WriteOrderedChoice(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadChoice choice)
		{
			WritePegSequence(body, expression);
			return;
		}

		CheckCount(choice.Alternatives);
		for (var i = 0; i < choice.Alternatives.Count; i++)
		{
			if (i > 0)
			{
				body.Append(" / ");
			}

			var alternative = Element(choice.Alternatives[i]);
			if (alternative is RailroadChoice)
			{
				WritePegPrimary(body, alternative);
			}
			else
			{
				WritePegSequence(body, alternative);
			}
		}
	}

	/// <summary><c>PegSequence</c>: prefixes with spaces, a sequence or choice among them grouped.</summary>
	private static void WritePegSequence(StringBuilder body, RailroadExpression expression)
	{
		if (expression is not RailroadSequence sequence)
		{
			WritePrefix(body, expression);
			return;
		}

		CheckCount(sequence.Elements);
		for (var i = 0; i < sequence.Elements.Count; i++)
		{
			if (i > 0)
			{
				body.Append(' ');
			}

			WritePrefix(body, Element(sequence.Elements[i]));
		}
	}

	/// <summary><c>PegPrefix</c>: a suffix, with the operator of a lookahead before it.</summary>
	private static void WritePrefix(StringBuilder body, RailroadExpression expression)
	{
		if (expression is RailroadLookahead lookahead)
		{
			body.Append(lookahead.Negative ? '!' : '&');
			expression = Element(lookahead.Element);
		}

		WriteSuffix(body, expression);
	}

	/// <summary><c>PegSuffix</c>: a primary, with <c>?</c>, <c>*</c> or <c>+</c> after it.</summary>
	private static void WriteSuffix(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadOptional optional:
				WritePegPrimary(body, Element(optional.Element));
				body.Append('?');
				break;
			case RailroadRepetition repetition:
				var min = CheckMin(repetition);
				WritePegPrimary(body, Element(repetition.Element));
				body.Append(min == 0 ? '*' : '+');
				break;
			default:
				WritePegPrimary(body, expression);
				break;
		}
	}

	/// <summary><c>PegPrimary</c>, with any other expression grouped.</summary>
	private static void WritePegPrimary(StringBuilder body, RailroadExpression expression)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				WriteString(body, terminal.Value);
				break;
			case RailroadNonterminal nonterminal:
				CheckName(nonterminal.Name, RailroadNotation.Peg);
				body.Append(nonterminal.Name);
				break;
			case RailroadSpecial { Text: "." }:
				body.Append('.');
				break;
			case RailroadSequence or RailroadChoice or RailroadOptional or RailroadRepetition or RailroadLookahead:
				body.Append("( ");
				WriteOrderedChoice(body, expression);
				body.Append(" )");
				break;
			default:
				throw Unwritable(expression, RailroadNotation.Peg);
		}
	}

	private static ArgumentException Unwritable(RailroadExpression expression, RailroadNotation notation) => expression switch
	{
		RailroadExclusion => new ArgumentException($"{RailroadLexer.Header(notation)} has no exception. Write the document as EBNF, or use a sequence.", nameof(expression)),
		RailroadLookahead => new ArgumentException($"{RailroadLexer.Header(notation)} has no lookahead. Write the document as PEG.", nameof(expression)),
		RailroadSpecial special => new ArgumentException($"{RailroadLexer.Header(notation)} has no special sequence '{special.Text}'.", nameof(expression)),
		_ => new ArgumentException($"The expression {expression} is not one a railroad diagram holds.", nameof(expression)),
	};

	/// <summary>
	/// A string in double quotes. <c>decodeEscapedString</c> reads <c>\%</c> as <c>%</c>, so the second <c>%</c> of
	/// <c>%%</c> is escaped and no directive or comment starts in it, and <c>style</c> and <c>classDef</c> are escaped as
	/// <see cref="PieWriter.WriteLabel"/> escapes them, because <c>encodeEntities</c> rewrites a line with them.
	/// </summary>
	private static StringBuilder WriteString(StringBuilder body, string value) => Quote(body, value, title: false);

	/// <summary>
	/// <paramref name="value"/> in double quotes, escaped as <see cref="WriteString"/> says, and for a
	/// <paramref name="title"/> also with tabs and the second of two spaces escaped.
	/// </summary>
	private static StringBuilder Quote(StringBuilder body, string value, bool title)
	{
		ArgumentNullException.ThrowIfNull(value);
		body.Append('"');
		for (var i = 0; i < value.Length; i++)
		{
			var c = value[i];
			switch (c)
			{
				case '"':
					body.Append("\\\"");
					break;
				case '\\':
					body.Append(@"\\");
					break;
				case '\n':
					body.Append(@"\n");
					break;
				case '\r':
					body.Append(@"\r");
					break;
				case '\t' when title:
					body.Append(@"\t");
					break;
				case ' ' when title && i > 0 && value[i - 1] == ' ':
					body.Append(@"\ ");
					break;
				case '%' when i > 0 && value[i - 1] == '%':
					body.Append(@"\%");
					break;
				case 's' when value.AsSpan(i).StartsWith("style", StringComparison.Ordinal):
					body.Append(@"st\yle");
					i += "style".Length - 1;
					break;
				case 'c' when value.AsSpan(i).StartsWith("classDef", StringComparison.Ordinal):
					body.Append(@"cl\assDef");
					i += "classDef".Length - 1;
					break;
				default:
					body.Append(c);
					break;
			}
		}

		return body.Append('"');
	}

	/// <summary>
	/// <c>title</c> and the title as it is when <c>TITLE</c> and its converter read it back and mermaid.js's rewrites
	/// keep it, and otherwise the title quoted as <see cref="Quote"/> writes it, which escapes tabs and runs of spaces
	/// because the converter folds them before it reads the quotes. ABNF reads no escapes, so its title is quoted as it is.
	/// </summary>
	private static string TitleLine(string title, RailroadNotation notation)
	{
		var line = title.Length > 0 ? "title " + title : "title";
		if (ReadsAsTitle(line, title, notation) && PieWriter.Survives(line))
		{
			return line;
		}

		line = notation == RailroadNotation.Abnf ? "title \"" + title + "\"" : Quote(new StringBuilder("title "), title, title: true).ToString();
		return ReadsAsTitle(line, title, notation)
			? line
			: throw new ArgumentException($"The title {title} of a railroad diagram does not read back as itself.", nameof(title));
	}

	private static bool ReadsAsTitle(string line, string title, RailroadNotation notation)
	{
		if (CommonTerminals.Title(line) != line.Length)
		{
			return false;
		}

		var value = new PooledList<char>(line.Length);
		var read = new PooledList<char>(line.Length);
		try
		{
			CommonTerminals.TitleValue(line, ref value);
			if (!RailroadText.IsQuoted(value.AsSpan()))
			{
				return value.AsSpan().SequenceEqual(title);
			}

			RailroadText.Unquote(value.AsSpan(), notation, ref read);
			return read.AsSpan().SequenceEqual(title);
		}
		finally
		{
			value.Dispose();
			read.Dispose();
		}
	}

	/// <summary>Refuses an accessibility value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, RailroadTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind == RailroadTokenKind.AccTitle ? CommonTerminals.AccTitle(statement) : CommonTerminals.AccDescr(statement);
			if (length == statement.Length)
			{
				if (kind == RailroadTokenKind.AccTitle)
				{
					CommonTerminals.AccTitleValue(statement, ref read);
				}
				else
				{
					CommonTerminals.AccDescrValue(statement, ref read);
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a railroad diagram's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}

	/// <summary>
	/// Refuses a name that the lexer would not read as one <c>ID</c>, or <c>ABNF_RULENAME</c> in ABNF: <c>TITLE</c>
	/// matches the start of any word that starts with <c>title</c>, and a keyword or the header is read as itself.
	/// </summary>
	private static void CheckName(string name, RailroadNotation notation)
	{
		ArgumentNullException.ThrowIfNull(name);
		if (RailroadLexer.IdLength(name, notation) != name.Length
			|| name.StartsWith("title", StringComparison.Ordinal)
			|| name == RailroadLexer.Header(notation)
			|| (notation == RailroadNotation.Railroad && RailroadLexer.Keyword(name) is not null))
		{
			throw new ArgumentException($"The name '{name}' is not one the {RailroadLexer.Header(notation)} lexer reads as a name.", nameof(name));
		}
	}

	/// <summary>Refuses a special sequence that <c>? text ?</c> does not read back as.</summary>
	private static void CheckSpecial(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		var written = "? " + text + " ?";
		var prepared = new PooledList<char>(written.Length + 1);
		try
		{
			FlowchartText.Prepare(written, ref prepared, foldSpaceAfterBraces: false);
			var span = prepared.AsSpan()[..^1];
			if (text.Length == 0
				|| PreambleParser.IsSpace(text[0])
				|| PreambleParser.IsSpace(text[^1])
				|| RailroadLexer.SpecialSequence(span) != span.Length)
			{
				throw new ArgumentException($"The special sequence '{text}' cannot be written as ? text ?.", nameof(text));
			}
		}
		finally
		{
			prepared.Dispose();
		}
	}

	/// <summary>The <see cref="RailroadRepetition.Min"/> of a repetition outside ABNF, which is 0 or 1 without an upper bound.</summary>
	private static int CheckMin(RailroadRepetition repetition) =>
		repetition.Min is 0 or 1 && repetition.Max is null
			? repetition.Min
			: throw new ArgumentException($"A railroad repetition outside ABNF repeats zero or more times or one or more, not {repetition.Min} to {repetition.Max?.ToString(CultureInfo.InvariantCulture) ?? "any"}.", nameof(repetition));

	private static void CheckCount(List<RailroadExpression> items)
	{
		ArgumentNullException.ThrowIfNull(items);
		if (items.Count < 2)
		{
			throw new ArgumentException("A sequence or choice of fewer than two expressions reads back as its expression or not at all.", nameof(items));
		}
	}

	private static RailroadExpression Element(RailroadExpression? expression) =>
		expression ?? throw new ArgumentException("A railroad expression holds a null expression.", nameof(expression));
}
