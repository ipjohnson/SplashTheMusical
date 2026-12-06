using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s tree view extractor over the document: each node by its path of names, depth first, with
/// <c>dir</c> or <c>file</c> and its description, and the icon of each node that has one. A text is what the
/// extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML. The db keeps a description after
/// <c>sanitizeText</c>.
/// </summary>
internal static class TreeViewFacts
{
	public static void Add(List<string> facts, TreeViewDocument document, string svg)
	{
		var shown = new List<string>();
		var stack = new Stack<(TreeViewNode Node, string? Parent)>();
		for (var i = document.Nodes.Count - 1; i >= 0; i--)
		{
			stack.Push((document.Nodes[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var (node, parent) = item;
			var name = FlowchartLabels.HtmlTextOf(node.Name);
			var description = node.Description is { } d ? FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(d)) : "";
			var path = parent is null ? name : parent + " / " + name;
			facts.Add(ConfigLines.Line("node", path, node.NodeType == TreeViewNodeType.Directory ? "dir" : "file", description));
			shown.Add(name);
			shown.Add(description);
			if (node.Icon is { } icon)
			{
				facts.Add(ConfigLines.Line("icon", path, icon));
			}

			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((node.Children[i], path));
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's tree view boxes from the module's layout: each node, depth first, by the first row's group no
	/// node before it took whose text is its name and description, or else its name, as <c>byText</c> finds it, with the
	/// box of what the group draws. A node whose text has no letter or digit has no box. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, TreeViewDocument document, TreeViewLayout layout)
	{
		var rows = layout.Parts.OfType<TreeViewRow>().ToList();
		var taken = new HashSet<TreeViewRow>();
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		TreeViewRow? ByText(string label)
		{
			var want = Key(label);
			if (want.Length == 0)
			{
				return null;
			}

			var row = rows.FirstOrDefault(r => !taken.Contains(r) && Key(r.Name + r.Description) == want);
			if (row is not null)
			{
				taken.Add(row);
			}

			return row;
		}

		void Walk(List<TreeViewNode> nodes, string? trail)
		{
			foreach (var node in nodes)
			{
				var name = FlowchartLabels.HtmlTextOf(node.Name);
				var description = node.Description is { } d ? FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(d)) : "";
				var path = trail is null ? name : trail + " / " + name;
				var row = (description.Length > 0 ? ByText(name + " " + description) : null) ?? ByText(name);
				if (row?.Drawn is { } box)
				{
					var key = Norm(path);
					var n = names.GetValueOrDefault(key) + 1;
					names[key] = n;
					boxes.Add(StmFactsProvider.Box("node", n > 1 ? $"{key} #{n}" : key, box.X, box.Y, box.Width, box.Height));
				}

				Walk(node.Children, path);
			}
		}

		Walk(document.Nodes, null);
		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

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
