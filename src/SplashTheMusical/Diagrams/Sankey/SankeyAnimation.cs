using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// What an animation names on a sankey diagram: each node by its text, which is its id, and each flow, a record's link,
/// by its ends, such as <c>Coal -&gt; Electricity</c>, with its value as its <c>|text|</c>. A flow's element id is
/// <c>link:&lt;n&gt;</c> in source order. The highlight <c>biggest</c> picks the flows of the largest value, and
/// <c>lowest</c> those of the smallest.
/// </summary>
internal static class SankeyAnimation
{
	public const string LinkPrefix = "link:";

	private static ScopeWords Words => new("node", "flow", "node or flow");

	public static string LinkId(int index) => LinkPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The nodes in the order their ids first appear, then the flows in source order.</summary>
	public static AnimationScope Scope(SankeyDocument document)
	{
		var db = SankeyDb.From(document);
		var elements = new List<ScopeElement>(db.Nodes.Count + db.Links.Count);
		foreach (var id in db.Nodes)
		{
			elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, id, null, null, []));
		}

		var values = new List<(ScopeElement Flow, double Value)>(db.Links.Count);
		for (var i = 0; i < db.Links.Count; i++)
		{
			var link = db.Links[i];
			var flow = new ScopeElement(new AnimationElement(LinkId(i), AnimationElementKind.Edge), null, JsNumber.ToString(link.Value), db.Nodes[link.Source], db.Nodes[link.Target], []);
			elements.Add(flow);
			if (double.IsFinite(link.Value))
			{
				values.Add((flow, link.Value));
			}
		}

		IReadOnlyList<ScopeElement> Valued(double? value)
		{
			var valued = new List<ScopeElement>();
			foreach (var (flow, flowValue) in values)
			{
				if (value.HasValue && flowValue == value.Value)
				{
					valued.Add(flow);
				}
			}

			return valued;
		}

		double? lowest = null;
		double? biggest = null;
		foreach (var (_, flowValue) in values)
		{
			lowest = lowest is { } low && low <= flowValue ? low : flowValue;
			biggest = biggest is { } high && high >= flowValue ? high : flowValue;
		}

		return AnimationScope.Graph(
			"sankey diagram",
			elements,
			new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal),
			Words,
			lowest: Valued(lowest),
			biggest: Valued(biggest));
	}

	/// <summary>
	/// A node's rect in its fill, and a flow's path, drawn in its stroke, or in its source's colour when a gradient
	/// strokes it, at its width.
	/// </summary>
	public static AnimationTarget Target(SankeyLayout layout, AnimationElement element)
	{
		if (Link(layout, element) is { } link)
		{
			var stroke = link.Stroke is { } paint && SvgValues.IsAllowedPaint(paint) ? paint : link.StartColor;
			return new AnimationTarget(null, stroke, link.Path, link.StrokeWidth);
		}

		return Node(layout, element) is { } node ? new AnimationTarget(node.Fill, node.Fill, null) : default;
	}

	/// <summary>Where a node's rect and label are drawn, anchored at the rect, or a flow, anchored at the middle of its path.</summary>
	public static AttentionPlace? Place(SankeyLayout layout, AnimationElement element)
	{
		if (Link(layout, element) is { } link)
		{
			var box = new ShapeBounds(link.Box.X, link.Box.Y - (link.StrokeWidth / 2), link.Box.X + link.Box.Width, link.Box.Y + link.Box.Height + (link.StrokeWidth / 2));
			var anchor = PathSampler.Read(link.Path) is { TotalLength: > 0 } sampler && sampler.PointAtLength(sampler.TotalLength / 2) is { } middle
				? new ShapeBounds(middle.X, middle.Y, middle.X, middle.Y)
				: box;
			return new AttentionPlace(box, anchor);
		}

		for (var i = 0; i < layout.Nodes.Count; i++)
		{
			var node = layout.Nodes[i];
			if (node.Id == element.Id && element.Kind == AnimationElementKind.Node)
			{
				var rect = Box(node);
				var label = layout.Labels[i].Box;
				return new AttentionPlace(rect.Union(new ShapeBounds(label.X, label.Y, label.X + label.Width, label.Y + label.Height)), rect);
			}
		}

		return null;
	}

	/// <summary>The box of a node's rect.</summary>
	public static ShapeBounds Box(SankeyNodeDrawing node) => new(node.X0, node.Y0, node.X1, node.Y1);

	private static SankeyLinkDrawing? Link(SankeyLayout layout, AnimationElement element)
	{
		if (element.Kind != AnimationElementKind.Edge || !element.Id.StartsWith(LinkPrefix, StringComparison.Ordinal)
			|| !int.TryParse(element.Id.AsSpan(LinkPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
			|| number < 1 || number > layout.Links.Count)
		{
			return null;
		}

		return layout.Links[number - 1];
	}

	private static SankeyNodeDrawing? Node(SankeyLayout layout, AnimationElement element)
	{
		if (element.Kind != AnimationElementKind.Node)
		{
			return null;
		}

		foreach (var node in layout.Nodes)
		{
			if (node.Id == element.Id)
			{
				return node;
			}
		}

		return null;
	}
}
