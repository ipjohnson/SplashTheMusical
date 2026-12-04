using System.Globalization;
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

	/// <summary>
	/// The extractor's boxes over <see cref="MindmapLayout"/>: each node's group by its path, and each edge's path by its
	/// child's path. The layout names a node by its place in the db's order, which is the walk's. The canvas is the
	/// viewBox. A mindmap without nodes has none, and the oracle's page gives its SVG the body's width,
	/// <see cref="PageWidth"/>, and the 150 pixels of an SVG without a height.
	/// </summary>
	public static string Boxes(List<string> boxes, MindmapDocument document, MindmapLayout layout)
	{
		var drawn = new Dictionary<string, FlowchartBox>(StringComparer.Ordinal);
		foreach (var box in layout.Boxes())
		{
			drawn[box.Kind + "\t" + box.Name] = box;
		}

		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, string key)
		{
			if (!drawn.TryGetValue(kind + "\t" + key, out var box))
			{
				return;
			}

			var n = names[kind + "\t" + name] = names.GetValueOrDefault(kind + "\t" + name) + 1;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, box.X, box.Y, box.Width, box.Height));
		}

		if (document.Root is { } root)
		{
			var id = 0;
			var stack = new Stack<(MindmapNode Node, string? Path, int Parent)>();
			stack.Push((root, null, -1));
			while (stack.TryPop(out var item))
			{
				var (node, parent, parentId) = item;
				var label = Norm(FlowchartLabels.HtmlTextOf(node.Label));
				var path = parent is null ? label : parent + " / " + label;
				var key = id.ToString(CultureInfo.InvariantCulture);
				Add("node", path, key);
				if (parentId >= 0)
				{
					Add("edge", path, parentId.ToString(CultureInfo.InvariantCulture) + " --> " + key);
				}

				for (var i = node.Children.Count - 1; i >= 0; i--)
				{
					stack.Push((node.Children[i], path, id));
				}

				id++;
			}
		}

		if (layout.ViewBox is not { } viewBox)
		{
			return string.Join('\t', "canvas", "0", "0", StmFactsProvider.Number(PageWidth), StmFactsProvider.Number(EmptyHeight));
		}

		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The width of the oracle page's body: puppeteer's 800 pixel viewport less the body's 8 pixel margins.</summary>
	private const double PageWidth = 784;

	/// <summary>The height a browser gives an SVG that sets none.</summary>
	private const double EmptyHeight = 150;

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
