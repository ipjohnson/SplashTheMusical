using System.Text;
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

	/// <summary>
	/// The extractor's treemap boxes from the module's layout: each node, in the db's order, by the first section label
	/// or leaf label no node before it took whose text is its name, as <c>byText</c> finds it, with the box of that
	/// group's rectangle. A section label cut short with <c>...</c> matches no name. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, TreemapDocument document, TreemapLayout layout)
	{
		var sections = layout.Sections.Where(s => s.Label is not null).ToList();
		var takenSections = new HashSet<TreemapSectionDrawing>();
		var takenLeaves = new HashSet<TreemapLeafDrawing>();
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string name, double x, double y, double width, double height)
		{
			if (width == 0 && height == 0)
			{
				return;
			}

			var key = Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box("node", n > 1 ? $"{key} #{n}" : name, x, y + layout.TitleHeight, width, height));
		}

		void Walk(List<TreemapNode> nodes, string? trail)
		{
			foreach (var node in nodes)
			{
				var name = Decode(node.Name);
				var path = trail is null ? name : trail + " / " + name;
				var want = Key(name);
				if (want.Length > 0)
				{
					if (node.Children.Count > 0)
					{
						var section = sections.FirstOrDefault(s => !takenSections.Contains(s) && Key(s.Label!.Text) == want);
						if (section is not null)
						{
							takenSections.Add(section);
							Add(path, section.Box.X, section.Box.Y, section.Box.Width, section.Box.Height);
						}
					}
					else
					{
						var leaf = layout.Leaves.FirstOrDefault(l => !takenLeaves.Contains(l) && Key(l.Node?.Name ?? "") == want);
						if (leaf is not null)
						{
							takenLeaves.Add(leaf);
							Add(path, leaf.Box.X, leaf.Box.Y, leaf.Box.Width, leaf.Box.Height);
						}
					}
				}

				Walk(node.Children, path);
			}
		}

		Walk(document.Nodes, null);
		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);

	/// <summary>The extractor's <c>key</c>: letters and digits, case-folded.</summary>
	private static string Key(string text)
	{
		var builder = new StringBuilder(text.Length);
		foreach (var rune in Norm(text).ToLowerInvariant().EnumerateRunes())
		{
			if (Rune.IsLetter(rune) || Rune.IsNumber(rune))
			{
				builder.Append(rune.ToString());
			}
		}

		return builder.ToString();
	}

	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
