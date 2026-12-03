using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s mindmap extractor over the document: each node by its path of labels with its shape, and the
/// icon of each node that has one, as the first two of its classes without <c>fa-fw</c>, joined by <c>:</c>. A label is
/// what the extractor's <c>decode</c> makes of the db's text: entity codes and HTML read as HTML, with each run of
/// space one space.
/// </summary>
internal static class MindmapFacts
{
	public static void Add(List<string> facts, MindmapDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.Root is { } root)
		{
			var stack = new Stack<(MindmapNode Node, string? Parent)>();
			stack.Push((root, null));
			while (stack.TryPop(out var item))
			{
				var (node, parent) = item;
				var label = Norm(FlowchartLabels.HtmlTextOf(node.Label));
				var path = parent is null ? label : parent + " / " + label;
				facts.Add(ConfigLines.Line("node", path, Shape(node.Shape)));
				shown.Add(label);
				if (node.Icon is { } icon)
				{
					facts.Add(ConfigLines.Line("icon", path, IconName(icon)));
				}

				for (var i = node.Children.Count - 1; i >= 0; i--)
				{
					stack.Push((node.Children[i], path));
				}
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Shape(MindmapShape shape) => shape switch
	{
		MindmapShape.Default => "default",
		MindmapShape.RoundedRect => "rounded",
		MindmapShape.Rect => "rect",
		MindmapShape.Circle => "circle",
		MindmapShape.Cloud => "cloud",
		MindmapShape.Bang => "bang",
		MindmapShape.Hexagon => "hex",
		_ => throw new ArgumentOutOfRangeException(nameof(shape), shape, null),
	};

	/// <summary>The extractor's <c>iconName</c>: the first two classes other than <c>fa-fw</c>, joined by <c>:</c>.</summary>
	private static string IconName(string icon) =>
		string.Join(':', Norm(icon).Split(' ').Where(c => c.Length > 0 && c != "fa-fw").Take(2));

	/// <summary>The extractor's <c>norm</c>: each run of JavaScript's <c>\s</c> one space, and the ends trimmed.</summary>
	private static string Norm(string text)
	{
		var builder = new StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (PreambleParser.IsSpace(c))
			{
				space = builder.Length > 0;
				continue;
			}

			if (space)
			{
				builder.Append(' ');
				space = false;
			}

			builder.Append(c);
		}

		return builder.ToString();
	}
}
