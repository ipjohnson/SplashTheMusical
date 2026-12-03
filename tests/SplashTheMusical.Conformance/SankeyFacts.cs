using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s sankey extractor over <see cref="SankeyDb"/>, the port of <c>sankeyDB.ts</c>'s
/// <c>getGraph</c>: one <c>flow</c> per link, in the db's order, with its source and target ids and its value rounded
/// to 3 decimals, and a <c>label</c> for each node the SVG's text shows. Text is what the extractor's <c>decode</c>
/// makes of the db's ids.
/// </summary>
internal static class SankeyFacts
{
	public static void Add(List<string> facts, SankeyDocument document, string svg)
	{
		var db = SankeyDb.From(document);
		var shown = new List<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var link in db.Links)
		{
			var source = Decode(db.Nodes[link.Source]);
			var target = Decode(db.Nodes[link.Target]);
			facts.Add(ConfigLines.Line("flow", source, target, Number(link.Value)));
			foreach (var name in (ReadOnlySpan<string>)[source, target])
			{
				if (seen.Add(name))
				{
					shown.Add(name);
				}
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="SankeyLayout"/>: each link's path, named by its ends, then each node's rect,
	/// in the db's orders. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, SankeyLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var link in layout.Links)
		{
			var box = link.Box;
			Add(boxes, names, "flow", $"{Decode(link.Source)} --> {Decode(link.Target)}", box.X, box.Y, box.Width, box.Height);
		}

		foreach (var node in layout.Nodes)
		{
			Add(boxes, names, "node", Decode(node.Id), node.X0, node.Y0, node.X1 - node.X0, node.Y1 - node.Y0);
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The extractor's <c>box</c>: an element with no size, or with a coordinate that is not a number, gets none.</summary>
	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, double x, double y, double width, double height)
	{
		if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(width) || !double.IsFinite(height) || (width == 0 && height == 0))
		{
			return;
		}

		var key = kind + "\t" + name;
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, x, y, width, height));
	}

	/// <summary>The extractor's <c>num</c>: JavaScript's <c>Math.round</c> to 3 decimals, in its shortest form.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
