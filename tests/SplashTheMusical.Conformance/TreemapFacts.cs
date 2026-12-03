using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s treemap extractor over the document, as <c>getRoot</c> of the db gives the tree: each node by
/// the path of names from the top, with a leaf's value rounded to 3 decimals and none for a section. Text is what the
/// extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class TreemapFacts
{
	public static void Add(List<string> facts, TreemapDocument document, string svg)
	{
		var shown = new List<string>();
		Walk(document.Nodes, null);
		ErFacts.Labels(facts, shown, svg);

		void Walk(List<TreemapNode> nodes, string? trail)
		{
			foreach (var node in nodes)
			{
				var name = Decode(node.Name);
				var path = trail is null ? name : trail + " / " + name;
				facts.Add(ConfigLines.Line("node", path, node.Children.Count > 0 || node.Value is not { } value ? "" : Number(value)));
				shown.Add(name);
				Walk(node.Children, path);
			}
		}
	}

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
