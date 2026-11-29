using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s pie extractor over the document, as <c>pieDb.ts</c> keeps it: the title when it is not empty,
/// <c>showdata</c>, and each section whose label no earlier section has, with its value rounded to 3 decimals. Text is
/// what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class PieFacts
{
	public static void Add(List<string> facts, PieDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		if (document.ShowData)
		{
			facts.Add(ConfigLines.Line("showdata", "yes"));
		}

		var labels = new HashSet<string>(StringComparer.Ordinal);
		foreach (var section in document.Sections)
		{
			if (!labels.Add(section.Label))
			{
				continue;
			}

			facts.Add(ConfigLines.Line("slice", Decode(section.Label), Number(section.Value)));
			shown.Add(Decode(section.Label));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="PieLayout"/>: the title, then for each section the legend entry whose text is
	/// the label, or the label and its value, and the first slice not yet taken whose fill is the swatch's. A section
	/// with no such entry has no boxes, and one whose slice is not drawn may take a later slice of the same colour, as the
	/// extractor does. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, PieDocument document, PieLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		if (document.DiagramTitle is { Length: > 0 } title && layout.TitleBox is { } titleBox)
		{
			Add(boxes, names, "title", Decode(title), titleBox);
		}

		var takenLegends = new HashSet<PieLegendDrawing>();
		var takenSlices = new HashSet<PieSliceDrawing>();
		foreach (var (label, value) in PieLayoutStep.Sections(document))
		{
			var name = Decode(label);
			var legend = layout.Legend.FirstOrDefault(g => !takenLegends.Contains(g) && (Text(g.Text) == name || Text(g.Text) == $"{name} [{JsNumber.ToString(value)}]"));
			if (legend is null)
			{
				continue;
			}

			takenLegends.Add(legend);
			Add(boxes, names, "legend", name, legend.Box);
			var slice = layout.Slices.FirstOrDefault(s => !takenSlices.Contains(s) && string.Equals(s.Fill, legend.Color, StringComparison.OrdinalIgnoreCase));
			if (slice is not null)
			{
				takenSlices.Add(slice);
				Add(boxes, names, "slice", name, slice.Box);
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, PieBox box)
	{
		var key = kind + "\t" + name;
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, box.X, box.Y, box.Width, box.Height));
	}

	/// <summary>The extractor's <c>text</c> of an element: its text with each run of space one space and the ends trimmed.</summary>
	private static string Text(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
