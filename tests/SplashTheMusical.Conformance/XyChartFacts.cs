using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s xychart extractor over <see cref="XyChartDb"/>, the port of <c>xychartDb.ts</c>: the title,
/// the orientation when it is horizontal, the x-axis's title and categories, the y-axis's title, then each plot's kind
/// and values, with an empty value where a band axis has more categories than the plot has values. Text is what the
/// extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML, and a <c>br</c> tag as a space.
/// </summary>
internal static class XyChartFacts
{
	public static void Add(List<string> facts, XyChartDocument document, MermaidConfig config)
	{
		var db = XyChartDb.From(document, config.XyChart.ChartOrientation);
		if (Decode(db.Title) is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", title));
		}

		if (db.Horizontal)
		{
			facts.Add(ConfigLines.Line("orientation", "horizontal"));
		}

		facts.Add(ConfigLines.Line("x-axis", Decode(db.XAxis.Title), string.Join(',', (db.XAxis.Categories ?? []).Select(Decode))));
		facts.Add(ConfigLines.Line("y-axis", Decode(db.YAxis.Title)));
		foreach (var plot in db.Plots)
		{
			var kind = plot.Kind == XyChartPlotKind.Line ? "line" : "bar";
			facts.Add(ConfigLines.Line("series", kind, string.Join(',', plot.Data.Select(d => d.Value is { } value ? Number(value) : ""))));
		}
	}

	/// <summary>The extractor's <c>num</c>: JavaScript's <c>Math.round</c> to 3 decimals, in its shortest form.</summary>
	private static string Number(double value)
	{
		var scaled = value * 1000;
		var rounded = Math.Abs(scaled) >= 4503599627370496 ? scaled : Math.Floor(scaled + 0.5);
		return JsNumber.ToString(rounded / 1000);
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
