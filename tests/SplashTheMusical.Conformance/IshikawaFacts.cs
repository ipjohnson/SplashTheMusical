using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Ishikawa extractor over the document: the root's text as <c>head</c>, and each cause by its
/// path of texts below the root, depth first. A text is what the extractor's <c>decode</c> makes of the db's, which
/// keeps it after <c>sanitizeText</c>: entity codes and HTML read as HTML.
/// </summary>
internal static class IshikawaFacts
{
	public static void Add(List<string> facts, IshikawaDocument document, string svg)
	{
		if (document.Root is not { } root)
		{
			return;
		}

		var head = Text(root);
		facts.Add(ConfigLines.Line("head", head));
		var shown = new List<string> { head };
		var stack = new Stack<(IshikawaNode Node, string? Parent)>();
		for (var i = root.Children.Count - 1; i >= 0; i--)
		{
			stack.Push((root.Children[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var (node, parent) = item;
			var text = Text(node);
			var path = parent is null ? text : parent + " / " + text;
			facts.Add(ConfigLines.Line("cause", path));
			shown.Add(text);
			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((node.Children[i], path));
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Text(IshikawaNode node) => FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(node.Text));
}
