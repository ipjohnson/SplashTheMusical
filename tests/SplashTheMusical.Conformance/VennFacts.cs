using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Layout.Paths;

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

	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);
}
