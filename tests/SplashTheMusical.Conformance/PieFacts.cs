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

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
