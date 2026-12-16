using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Text;
using Extent = (double Left, double Top, double Right, double Bottom);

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

	/// <summary>
	/// The extractor's boxes over <see cref="RailroadLayout"/>: each rule's <c>g</c>, and each terminal, nonterminal and
	/// special of the rule as its <c>byText</c> finds it among the rule's boxes, named by the rule and the text. A box is
	/// the union of its elements' boxes without strokes. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, RailroadDocument document, RailroadLayout layout, ITextMeasurer measurer)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		var taken = new HashSet<Leaf>(ReferenceEqualityComparer.Instance);
		var rules = new List<(List<Leaf> Leaves, Extent? Definition, Extent? Name)>();
		foreach (var rule in layout.Rules)
		{
			var leaves = new List<Leaf>();
			var definition = Item(rule.Definition, rule.DefinitionX, rule.Y + rule.DefinitionY, layout.Font, measurer, leaves);
			rules.Add((leaves, definition, TextBox(measurer, rule.Name, layout.Font with { Weight = 700 }, 0, rule.Y + rule.BaselineY, false)));
		}

		if (document.DiagramTitle is { } title && Decode(title) is { Length: > 0 } shownTitle && Key(shownTitle) is { Length: > 0 } want)
		{
			var texts = rules.SelectMany((r, i) => r.Leaves.Select(l => (l.Text, l.TextBox)).Append((layout.Rules[i].Name, r.Name)));
			foreach (var (text, box) in texts)
			{
				if (Key(text) == want)
				{
					Add(boxes, names, "title", shownTitle, box);
					break;
				}
			}
		}

		for (var i = 0; i < document.Rules.Count && i < layout.Rules.Count; i++)
		{
			var rule = layout.Rules[i];
			var name = Decode(document.Rules[i].Name);
			var (leaves, box, nameBox) = rules[i];
			box = Union(box, nameBox);
			foreach (var x in new[] { rule.StartX, rule.EndX })
			{
				box = Union(box, (x - rule.MarkerRadius, rule.Y + rule.BaselineY - rule.MarkerRadius, x + rule.MarkerRadius, rule.Y + rule.BaselineY + rule.MarkerRadius));
			}

			box = Union(box, (rule.StartX + rule.MarkerRadius, rule.Y + rule.BaselineY, rule.EndX - rule.MarkerRadius, rule.Y + rule.BaselineY));
			Add(boxes, names, "rule", name, box);
			LeafBoxes(boxes, names, name, document.Rules[i].Definition, leaves, taken);
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>A terminal, nonterminal or special as drawn: its kind, its text, its group's box and its text's box.</summary>
	private sealed record Leaf(RailroadItemKind Kind, string Text, Extent? Box, Extent? TextBox);

	/// <summary>The box of an item at <paramref name="x"/> and <paramref name="y"/>, adding its leaves in drawing order.</summary>
	private static Extent? Item(RailroadItem item, double x, double y, FontSpec font, ITextMeasurer measurer, List<Leaf> leaves)
	{
		if (item.Placed)
		{
			x += item.X;
			y += item.Y;
		}

		if (item.Children.Count == 0 && item.Kind is RailroadItemKind.Terminal or RailroadItemKind.Nonterminal or RailroadItemKind.Special)
		{
			var text = TextBox(measurer, item.Text, font, x + (item.Width / 2), y + (item.Height / 2), true);
			var leaf = Union(item.Width == 0 && item.Height == 0 ? null : (x, y, x + item.Width, y + item.Height), text);
			leaves.Add(new Leaf(item.Kind, item.Text, leaf, text));
			return leaf;
		}

		Extent? box = null;
		foreach (var child in item.Children)
		{
			box = Union(box, Item(child, x, y, font, measurer, leaves));
		}

		foreach (var path in item.Paths)
		{
			var values = path.Data.Values;
			var at = 0;
			foreach (var command in path.Data.Commands)
			{
				at += command == 'A' ? 5 : 0;
				box = Union(box, (x + values[at], y + values[at + 1], x + values[at], y + values[at + 1]));
				at += 2;
			}
		}

		return box;
	}

	/// <summary>
	/// The box Chromium gives a line of text: its advance widened to 64ths of a pixel and its whole-pixel ascent and
	/// descent about the baseline, half an x-height below <paramref name="y"/> for <c>dominant-baseline: middle</c>,
	/// united with the outlines of its glyphs.
	/// </summary>
	private static Extent? TextBox(ITextMeasurer measurer, string text, FontSpec font, double x, double y, bool centred)
	{
		var shown = string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
		if (shown.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(shown, font);
		var advance = Math.Ceiling(metrics.Width * 64) / 64;
		var left = centred ? x - (advance / 2) : x;
		var baseline = centred ? y + ((metrics.XHeight > 0 ? metrics.XHeight : font.Size / 2) / 2) : y;
		Extent box = (left, baseline - Math.Floor(metrics.Ascent + 0.5), left + advance, baseline + Math.Floor(metrics.Descent + 0.5));
		if (measurer is FontTableTextMeasurer inkMeasurer && inkMeasurer.Ink(shown, font) is { } ink)
		{
			box = (Math.Min(box.Left, left + ink.Left), Math.Min(box.Top, baseline + ink.Top), Math.Max(box.Right, left + ink.Right), Math.Max(box.Bottom, baseline + ink.Bottom));
		}

		return box;
	}

	private static Extent? Union(Extent? a, Extent? b) =>
		a is not { } first ? b
		: b is not { } second ? a
		: (Math.Min(first.Left, second.Left), Math.Min(first.Top, second.Top), Math.Max(first.Right, second.Right), Math.Max(first.Bottom, second.Bottom));

	/// <summary>The boxes of the rule's terminals, nonterminals and specials in the db's order, as <c>item</c> finds them.</summary>
	private static void LeafBoxes(List<string> boxes, Dictionary<string, int> names, string rule, RailroadExpression expression, List<Leaf> leaves, HashSet<Leaf> taken)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				Find(boxes, names, rule, RailroadItemKind.Terminal, "terminal", Decode(terminal.Value), leaves, taken);
				break;
			case RailroadNonterminal nonterminal:
				Find(boxes, names, rule, RailroadItemKind.Nonterminal, "nonterminal", Decode(nonterminal.Name), leaves, taken);
				break;
			case RailroadSpecial special:
				Find(boxes, names, rule, RailroadItemKind.Special, "special", Decode(special.Text), leaves, taken);
				break;
			case RailroadSequence sequence:
				sequence.Elements.ForEach(e => LeafBoxes(boxes, names, rule, e, leaves, taken));
				break;
			case RailroadChoice choice:
				choice.Alternatives.ForEach(e => LeafBoxes(boxes, names, rule, e, leaves, taken));
				break;
			case RailroadOptional optional:
				LeafBoxes(boxes, names, rule, optional.Element, leaves, taken);
				break;
			case RailroadRepetition repetition:
				LeafBoxes(boxes, names, rule, repetition.Element, leaves, taken);
				break;
			case RailroadExclusion exclusion:
				LeafBoxes(boxes, names, rule, exclusion.Element, leaves, taken);
				Find(boxes, names, rule, RailroadItemKind.Terminal, "terminal", "-", leaves, taken);
				LeafBoxes(boxes, names, rule, exclusion.Except, leaves, taken);
				break;
			case RailroadLookahead lookahead:
				Find(boxes, names, rule, RailroadItemKind.Special, "special", Decode(RailroadText.LookaheadText(lookahead)), leaves, taken);
				break;
		}
	}

	/// <summary>The extractor's <c>byText</c> over the rule's boxes of a kind.</summary>
	private static void Find(List<string> boxes, Dictionary<string, int> names, string rule, RailroadItemKind kind, string boxKind, string label, List<Leaf> leaves, HashSet<Leaf> taken)
	{
		var want = Key(label);
		if (want.Length == 0)
		{
			return;
		}

		foreach (var leaf in leaves)
		{
			if (leaf.Kind == kind && !taken.Contains(leaf) && Key(leaf.Text) == want)
			{
				taken.Add(leaf);
				Add(boxes, names, boxKind, $"{rule} / {label}", leaf.Box);
				return;
			}
		}
	}

	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, Extent? box)
	{
		if (box is not { } b || (b.Right - b.Left == 0 && b.Bottom - b.Top == 0))
		{
			return;
		}

		var key = kind + "\t" + name;
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, b.Left, b.Top, b.Right - b.Left, b.Bottom - b.Top));
	}

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, lower-cased.</summary>
	private static string Key(string text) => string.Concat(text.ToLowerInvariant().Where(char.IsLetterOrDigit));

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
