using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s radar extractor over the document, as <c>db.ts</c> keeps it: the title when it is not empty,
/// each axis by its label, and each curve by its label with the values <c>computeCurveEntries</c> gives, rounded to 3
/// decimals. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class RadarFacts
{
	public static void Add(List<string> facts, RadarDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var axis in document.Axes)
		{
			var label = Decode(RadarDb.Label(axis.Name, axis.Label));
			facts.Add(ConfigLines.Line("axis", label));
			shown.Add(label);
		}

		foreach (var curve in document.Curves)
		{
			var label = Decode(RadarDb.Label(curve.Name, curve.Label));
			facts.Add(ConfigLines.Line("curve", label, string.Join(',', RadarDb.Values(document, curve).Select(Number))));
			shown.Add(label);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
