using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s railroad extractor over the document, as <c>railroadDb.ts</c> holds it: the title when it is
/// not empty, and each rule with its expression written as the extractor's <c>expr</c> writes the db's nodes. An
/// exception is the db's sequence of the element, the terminal <c>-</c> and the exception, and a lookahead the db's
/// special node of <see cref="RailroadText.LookaheadText"/>. A text is what the extractor's <c>decode</c> makes of the
/// db's <c>sanitizeText</c>.
/// </summary>
internal static class RailroadFacts
{
	public static void Add(List<string> facts, RailroadDocument document, string svg)
	{
		if (document.DiagramTitle is { } title && Decode(title) is { Length: > 0 } shownTitle)
		{
			facts.Add(ConfigLines.Line("title", shownTitle));
		}

		var shown = new List<string>();
		foreach (var rule in document.Rules)
		{
			var expression = new StringBuilder();
			Expression(expression, rule.Definition, shown);
			facts.Add(ConfigLines.Line("rule", Decode(rule.Name), expression.ToString()));
			shown.Add(Decode(rule.Name));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static void Expression(StringBuilder output, RailroadExpression expression, List<string> shown)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				Terminal(output, terminal.Value, shown);
				break;
			case RailroadNonterminal nonterminal:
				shown.Add(Decode(nonterminal.Name));
				output.Append('<').Append(Decode(nonterminal.Name)).Append('>');
				break;
			case RailroadSpecial special:
				shown.Add(Decode(special.Text));
				output.Append('?').Append(Decode(special.Text)).Append('?');
				break;
			case RailroadSequence sequence:
				List(output, sequence.Elements, " ", shown);
				break;
			case RailroadChoice choice:
				List(output, choice.Alternatives, " | ", shown);
				break;
			case RailroadOptional optional:
				output.Append('[');
				Expression(output, optional.Element, shown);
				output.Append(']');
				break;
			case RailroadRepetition repetition:
				output.Append('{');
				Expression(output, repetition.Element, shown);
				output.Append('}').Append(repetition.Min.ToString(CultureInfo.InvariantCulture)).Append("..");
				if (repetition.Max is { } max)
				{
					output.Append(max.ToString(CultureInfo.InvariantCulture));
				}

				break;
			case RailroadLookahead lookahead:
				var text = Decode(RailroadText.LookaheadText(lookahead));
				shown.Add(text);
				output.Append('?').Append(text).Append('?');
				break;
			case RailroadExclusion exclusion:
				output.Append('(');
				Expression(output, exclusion.Element, shown);
				output.Append(' ');
				Terminal(output, "-", shown);
				output.Append(' ');
				Expression(output, exclusion.Except, shown);
				output.Append(')');
				break;
		}
	}

	private static void Terminal(StringBuilder output, string value, List<string> shown)
	{
		shown.Add(Decode(value));
		output.Append('"').Append(Decode(value)).Append('"');
	}

	/// <summary>A sequence or choice, which <c>transformExpression</c> reads as its expression when it has one.</summary>
	private static void List(StringBuilder output, List<RailroadExpression> items, string separator, List<string> shown)
	{
		if (items.Count == 1)
		{
			Expression(output, items[0], shown);
			return;
		}

		output.Append('(');
		for (var i = 0; i < items.Count; i++)
		{
			if (i > 0)
			{
				output.Append(separator);
			}

			Expression(output, items[i], shown);
		}

		output.Append(')');
	}

	/// <summary>The extractor's <c>decode</c>, which ends with <c>norm</c>: white space folded to one space and trimmed.</summary>
	private static string Decode(string text)
	{
		var decoded = FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(text));
		var normed = new StringBuilder(decoded.Length);
		foreach (var c in decoded)
		{
			if (!Parsing.PreambleParser.IsSpace(c))
			{
				normed.Append(c);
			}
			else if (normed.Length > 0 && normed[^1] != ' ')
			{
				normed.Append(' ');
			}
		}

		return normed.ToString().TrimEnd(' ');
	}
}
