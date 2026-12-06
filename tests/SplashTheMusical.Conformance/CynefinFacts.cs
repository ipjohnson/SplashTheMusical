using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Cynefin extractor over the document, as <c>cynefinDb.ts</c> holds it: the title when it is not
/// empty, each domain's items, where a later block of a domain replaces the earlier one's, and the transitions without
/// the ones from a domain to itself, with an empty label read as none. A text is what the extractor's <c>decode</c>
/// makes of the db's.
/// </summary>
internal static class CynefinFacts
{
	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	public static void Add(List<string> facts, CynefinDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var block in CynefinLayoutStep.Domains(document))
		{
			var name = CynefinLexer.Name(block.Domain);
			for (var i = 0; i < block.Items.Count; i++)
			{
				facts.Add(ConfigLines.Line("item", name, i.ToString(System.Globalization.CultureInfo.InvariantCulture), Decode(block.Items[i])));
				shown.Add(Decode(block.Items[i]));
			}
		}

		foreach (var transition in document.Transitions.Where(t => t.From != t.To))
		{
			var label = string.IsNullOrEmpty(transition.Label) ? "" : Decode(transition.Label);
			facts.Add(ConfigLines.Line("transition", CynefinLexer.Name(transition.From), CynefinLexer.Name(transition.To), label));
			shown.Add(label);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="CynefinLayout"/>, each found as its <c>byText</c> finds it: the title's text,
	/// each domain's label and its items' groups in the db's order, and each transition's path and label, named by its
	/// ends. The boxes are in the viewBox's space, moved by the padding. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, CynefinDocument document, CynefinLayout layout, ITextMeasurer measurer)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		var texts = Texts(layout, measurer);
		var groups = layout.Items.Select(i => new Drawn("g", i.Text, (i.X, i.Y, i.Width, 26.0))).ToList();
		var taken = new HashSet<Drawn>(ReferenceEqualityComparer.Instance);

		var padding = layout.Padding;
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			Add(boxes, names, padding, "title", Decode(title), ByText(texts, null, Decode(title), taken));
		}

		foreach (var block in CynefinLayoutStep.Domains(document))
		{
			var name = CynefinLexer.Name(block.Domain);
			Add(boxes, names, padding, "domain-label", name, ByText(texts, "cynefinDomainLabel", name, taken));
			for (var i = 0; i < block.Items.Count; i++)
			{
				Add(boxes, names, padding, "item", $"{name} / {i}", ByText(groups, null, Decode(block.Items[i]), taken));
			}
		}

		foreach (var arrow in layout.Arrows)
		{
			var name = $"{CynefinLexer.Name(arrow.From)} --> {CynefinLexer.Name(arrow.To)}";
			Add(boxes, names, padding, "transition", name, Curve(arrow));
			Add(boxes, names, padding, "transition-label", name, ByText(texts, "cynefinArrowLabel", arrow.Label is null ? "" : Decode(arrow.Label), taken));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>A drawn element: its tag, its class, its text and its box in the root group's space.</summary>
	private sealed record Drawn(string Class, string Text, (double X, double Y, double Width, double Height)? Box);

	/// <summary>Each <c>text</c> of the root group in document order, with Chromium's client rect.</summary>
	private static List<Drawn> Texts(CynefinLayout layout, ITextMeasurer measurer)
	{
		var texts = new List<Drawn>();
		foreach (var label in layout.DomainLabels)
		{
			texts.Add(new("cynefinDomainLabel", label.Text, TextBox(measurer, new FontSpec(layout.FontFamily, layout.DomainFontSize, 700), label, Baseline.Middle)));
		}

		foreach (var subtitle in layout.Subtitles)
		{
			texts.Add(new("cynefinSubtitle", subtitle.Text, TextBox(measurer, new FontSpec(layout.FontFamily, layout.LabelFontSize, 400, FontStyle.Italic), subtitle, Baseline.Middle)));
		}

		foreach (var item in layout.Items)
		{
			var text = new CynefinText(item.Text, item.X + (item.Width / 2), item.Y + 13);
			texts.Add(new("cynefinItemText", item.Text, TextBox(measurer, new FontSpec(layout.FontFamily, layout.ItemFontSize), text, Baseline.Central)));
		}

		foreach (var arrow in layout.Arrows)
		{
			if (arrow.Label is { } label)
			{
				var text = new CynefinText(label, arrow.ControlX, arrow.ControlY - 6);
				texts.Add(new("cynefinArrowLabel", label, TextBox(measurer, new FontSpec(layout.FontFamily, layout.LabelFontSize), text, Baseline.Auto)));
			}
		}

		if (layout.Title is { } title)
		{
			texts.Add(new("cynefinTitle", title.Text, TextBox(measurer, new FontSpec(layout.FontFamily, layout.TitleFontSize, 700), title, Baseline.Middle)));
		}

		return texts;
	}

	/// <summary>The extractor's <c>byText</c>: the first element of the class, or of any class, whose text has the label's letters and digits and that no earlier lookup took.</summary>
	private static (double X, double Y, double Width, double Height)? ByText(List<Drawn> elements, string? className, string label, HashSet<Drawn> taken)
	{
		var want = Key(label);
		if (want.Length == 0)
		{
			return null;
		}

		foreach (var element in elements)
		{
			if ((className is null || element.Class == className) && !taken.Contains(element) && Key(element.Text) == want)
			{
				taken.Add(element);
				return element.Box;
			}
		}

		return null;
	}

	private enum Baseline
	{
		Auto,
		Middle,
		Central,
	}

	/// <summary>
	/// The client rect Chromium gives a line of text centred on its x: its advance and its whole-pixel ascent and
	/// descent, on the alphabetic baseline at <c>y</c>, half an x-height below it for <c>middle</c>, and half the
	/// ascent less the descent below it for <c>central</c>.
	/// </summary>
	private static (double X, double Y, double Width, double Height)? TextBox(ITextMeasurer measurer, FontSpec font, CynefinText text, Baseline baseline)
	{
		var shown = Norm(text.Text);
		if (shown.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(shown, font);
		var advance = Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var shift = baseline switch
		{
			Baseline.Middle => font.Size * XHeight / 2,
			Baseline.Central => (ascent - descent) / 2,
			_ => 0,
		};
		return (text.X - (advance / 2), text.Y + shift - ascent, advance, ascent + descent);
	}

	/// <summary>
	/// The box of a transition's quadratic curve, as <c>getBoundingClientRect</c> gives it without the stroke and the
	/// marker: the ends and, where the curve turns, its extreme.
	/// </summary>
	private static (double X, double Y, double Width, double Height) Curve(CynefinArrow arrow)
	{
		var (minX, maxX) = Extent(arrow.X1, arrow.ControlX, arrow.X2);
		var (minY, maxY) = Extent(arrow.Y1, arrow.ControlY, arrow.Y2);
		return (minX, minY, maxX - minX, maxY - minY);
	}

	private static (double Min, double Max) Extent(double p0, double p1, double p2)
	{
		var (min, max) = (Math.Min(p0, p2), Math.Max(p0, p2));
		var denominator = p0 - (2 * p1) + p2;
		if (denominator != 0)
		{
			var t = (p0 - p1) / denominator;
			if (t is > 0 and < 1)
			{
				var u = 1 - t;
				var value = (u * u * p0) + (2 * u * t * p1) + (t * t * p2);
				(min, max) = (Math.Min(min, value), Math.Max(max, value));
			}
		}

		return (min, max);
	}

	/// <summary>Adds a box of the root group's space, moved by <paramref name="padding"/> into the viewBox's.</summary>
	private static void Add(List<string> boxes, Dictionary<string, int> names, double padding, string kind, string name, (double X, double Y, double Width, double Height)? box)
	{
		if (box is not { } b || (b.Width == 0 && b.Height == 0))
		{
			return;
		}

		var key = kind + "\t" + Norm(name);
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : name, b.X + padding, b.Y + padding, b.Width, b.Height));
	}

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, lower-cased.</summary>
	private static string Key(string text) => string.Concat(Norm(text).ToLowerInvariant().Where(char.IsLetterOrDigit));

	/// <summary>The extractor's <c>norm</c>: each run of white space one space, and the ends trimmed.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
