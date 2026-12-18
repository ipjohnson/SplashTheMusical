using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s venn extractor over the document, as <c>vennDB.ts</c> keeps it: a <c>set</c> or <c>union</c>
/// fact per subset with its sets sorted, its label and its size rounded to 3 decimals, which is <c>10 / n²</c> for
/// <c>n</c> sets when the source gives none. Labels are what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class VennFacts
{
	public static void Add(List<string> facts, VennDocument document, string svg)
	{
		var shown = new List<string>();
		foreach (var subset in document.Subsets)
		{
			var sets = string.Join(',', subset.Sets.Order(StringComparer.Ordinal));
			var label = FlowchartLabels.HtmlTextOf(subset.Label ?? "");
			var size = subset.Size ?? 10 / (double)(subset.Sets.Count * subset.Sets.Count);
			facts.Add(ConfigLines.Line(subset.Sets.Count == 1 ? "set" : "union", sets, label, Number(size)));
			shown.Add(label);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="VennLayout"/>: for each subset, the path of the first area drawn for its
	/// sorted sets, in the viewBox's space. A path of no width and no height, venn.js's <c>M 0 0</c>, has no box. The
	/// canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, VennDocument document, VennLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var subset in document.Subsets)
		{
			var sets = string.Join(',', subset.Sets.Order(StringComparer.Ordinal));
			var area = layout.Areas.FirstOrDefault(a => string.Join(',', a.Sets) == sets);
			if (area is null)
			{
				continue;
			}

			var bounds = PathBounds.Measure(SplashTheMusical.Rendering.SvgText.Format(area.Path));
			if (bounds.IsEmpty || (bounds.Width == 0 && bounds.Height == 0))
			{
				continue;
			}

			var kind = subset.Sets.Count == 1 ? "set" : "union";
			var key = kind + "\t" + sets;
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{sets} #{n}" : sets, bounds.MinX, bounds.MinY + layout.OffsetY, bounds.Width, bounds.Height));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);
}
