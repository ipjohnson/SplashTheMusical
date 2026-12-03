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
}
