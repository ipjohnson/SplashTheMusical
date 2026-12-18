using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// What an animation names on a Wardley map: each anchor and component as a node, by its name; each link the map
/// draws as an edge from its first name to its second, with its label as its text; and each <c>evolve</c> as an edge
/// from its component to the component, its arrow, named <c>evolve:&lt;name&gt;</c> or <c>&lt;label&gt; evolves</c>. A
/// pipeline's box, the notes, the annotations and the accelerators are no target.
/// </summary>
internal static class WardleyAnimation
{
	/// <summary>The prefix of an evolve's arrow's id.</summary>
	public const string EvolvePrefix = "evolve:";

	private static ScopeWords Words => new("component", "link", "component, link or evolve");

	/// <summary>The id of the <paramref name="number"/>th link the map draws, from 1.</summary>
	public static string LinkId(int number) => "link-" + number.ToString(CultureInfo.InvariantCulture);

	/// <summary>The id of the arrow of the component <paramref name="nodeId"/>'s <c>evolve</c>.</summary>
	public static string EvolveId(string nodeId) => EvolvePrefix + nodeId;

	/// <summary>The nodes in the db's order, then the links the map draws, then the evolves' arrows.</summary>
	public static AnimationScope Scope(WardleyDocument document)
	{
		var data = WardleyData.Build(document);
		var elements = new List<ScopeElement>();
		var labels = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var node in data.Nodes)
		{
			labels[node.Id] = node.Label;
			elements.Add(new ScopeElement(new AnimationElement(node.Id, AnimationElementKind.Node), node.Id, node.Label, null, null, []));
		}

		var links = WardleyLayoutStep.DrawnLinks(data);
		for (var i = 0; i < links.Count; i++)
		{
			var link = links[i];
			elements.Add(new ScopeElement(new AnimationElement(LinkId(i + 1), AnimationElementKind.Edge), null, link.Label ?? "", link.Source, link.Target, []));
		}

		foreach (var trend in data.Trends)
		{
			if (labels.TryGetValue(trend.NodeId, out var label))
			{
				var id = EvolveId(trend.NodeId);
				elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Edge), id, label + " evolves", trend.NodeId, trend.NodeId, []));
			}
		}

		return AnimationScope.Graph("Wardley map", elements, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal), Words);
	}

	/// <summary>The groups, lines and texts of the map, depth first, as the renderer writes them.</summary>
	public static List<IWardleyShape> Shapes(WardleyGroup group)
	{
		var shapes = new List<IWardleyShape>();
		AddShapes(group, shapes);
		return shapes;
	}

	private static void AddShapes(WardleyGroup group, List<IWardleyShape> shapes)
	{
		foreach (var child in group.Children)
		{
			shapes.Add(child);
			if (child is WardleyGroup inner)
			{
				AddShapes(inner, shapes);
			}
		}
	}

	/// <summary>The line of a link or an evolve, which a travel runs along, or <c>null</c>.</summary>
	public static WardleyLine? Line(WardleyLayout layout, string id)
	{
		foreach (var shape in Shapes(layout.Map))
		{
			if (shape is WardleyLine line && line.Owner == id)
			{
				return line;
			}
		}

		return null;
	}

	/// <summary>The path of a line as the renderer draws it, or <c>null</c> when an end is not a number.</summary>
	public static string? PathData(WardleyLine line) =>
		double.IsFinite(line.X1) && double.IsFinite(line.Y1) && double.IsFinite(line.X2) && double.IsFinite(line.Y2)
			? $"M {N(line.X1)} {N(line.Y1)} L {N(line.X2)} {N(line.Y2)}"
			: null;

	/// <summary>
	/// A link's or an evolve's line with its stroke. A node's shapes have paint of their own, which no step action
	/// changes, so none is given here.
	/// </summary>
	public static AnimationTarget Target(WardleyLayout layout, AnimationElement element) =>
		element.Kind == AnimationElementKind.Edge && Line(layout, element.Id) is { } line && PathData(line) is { } path
			? new(null, line.Stroke, path, line.StrokeWidth)
			: default;

	/// <summary>
	/// Where an element is drawn: a node's shapes and label, anchored at its mark, and a link's or an evolve's line,
	/// anchored at its middle.
	/// </summary>
	public static AttentionPlace? Place(WardleyLayout layout, AnimationElement element)
	{
		if (element.Kind == AnimationElementKind.Edge)
		{
			if (Line(layout, element.Id) is not { } line || PathData(line) is null)
			{
				return null;
			}

			var (x, y) = ((line.X1 + line.X2) / 2, (line.Y1 + line.Y2) / 2);
			var box = new ShapeBounds(Math.Min(line.X1, line.X2), Math.Min(line.Y1, line.Y2), Math.Max(line.X1, line.X2), Math.Max(line.Y1, line.Y2));
			return new AttentionPlace(box, new ShapeBounds(x, y, x, y));
		}

		return Node(layout, element.Id) is { } node && node.Extent.HasValue && node.Mark.HasValue ? new AttentionPlace(node.Extent.Value, node.Mark.Value) : null;
	}

	/// <summary>The group of the node with the id.</summary>
	public static WardleyGroup? Node(WardleyLayout layout, string id)
	{
		foreach (var shape in Shapes(layout.Map))
		{
			if (shape is WardleyGroup group && group.NodeId == id)
			{
				return group;
			}
		}

		return null;
	}

	private static string N(double value) => JsNumber.ToString(value);
}
