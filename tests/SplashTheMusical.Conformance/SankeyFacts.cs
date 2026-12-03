using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s sankey extractor over <see cref="SankeyDb"/>, the port of <c>sankeyDB.ts</c>'s
/// <c>getGraph</c>: one <c>flow</c> per link, in the db's order, with its source and target ids and its value rounded
/// to 3 decimals. Text is what the extractor's <c>decode</c> makes of the db's ids.
/// </summary>
internal static class SankeyFacts
{
	public static void Add(List<string> facts, SankeyDocument document)
	{
		var db = SankeyDb.From(document);
		foreach (var link in db.Links)
		{
			facts.Add(ConfigLines.Line("flow", Decode(db.Nodes[link.Source]), Decode(db.Nodes[link.Target]), Number(link.Value)));
		}
	}

	/// <summary>The extractor's <c>num</c>: JavaScript's <c>Math.round</c> to 3 decimals, in its shortest form.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
