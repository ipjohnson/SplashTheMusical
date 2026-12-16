using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// What the animation names on an architecture diagram: its services and junctions as nodes, its groups, and its edges,
/// each from its left-hand id to its right-hand id, as mermaid.js draws its path, whichever sides it leaves and enters.
/// A service and a group are also named by their title, and an edge's <c>|text|</c> is its title.
/// </summary>
internal static class ArchitectureAnimation
{
	private static readonly ScopeWords Words = new("node", "edge", "service, junction, group or edge");

	public static AnimationScope Scope(ArchitectureDocument document)
	{
		var elements = new List<ScopeElement>();
		var members = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var service in document.Services)
		{
			elements.Add(new ScopeElement(new AnimationElement(service.Id, AnimationElementKind.Node), service.Id, Label(service.Title, service.Id), null, null, []));
			Member(service.Parent, service.Id);
		}

		foreach (var junction in document.Junctions)
		{
			elements.Add(new ScopeElement(new AnimationElement(junction.Id, AnimationElementKind.Node), junction.Id, junction.Id, null, null, []));
			Member(junction.Parent, junction.Id);
		}

		foreach (var group in document.Groups)
		{
			elements.Add(new ScopeElement(new AnimationElement(group.Id, AnimationElementKind.Group), group.Id, Label(group.Title, group.Id), null, null, []));
			Member(group.Parent, group.Id);
		}

		foreach (var edge in document.Edges)
		{
			elements.Add(new ScopeElement(new AnimationElement(EdgeId(edge.LhsId, edge.RhsId), AnimationElementKind.Edge), null, edge.Title ?? "", edge.LhsId, edge.RhsId, []));
		}

		var children = new Dictionary<string, IReadOnlyList<string>>(members.Count, StringComparer.Ordinal);
		foreach (var (group, ids) in members)
		{
			children.Add(group, ids);
		}

		return AnimationScope.Graph("architecture diagram", elements, children, Words);

		void Member(string? parent, string id)
		{
			if (parent is null)
			{
				return;
			}

			if (!members.TryGetValue(parent, out var list))
			{
				members[parent] = list = [];
			}

			list.Add(id);
		}
	}

	/// <summary>The id of the edge from <paramref name="lhs"/> to <paramref name="rhs"/>, cytoscape's, which no other element has.</summary>
	public static string EdgeId(string lhs, string rhs) => lhs + "-" + rhs;

	/// <summary>
	/// The paint and path of an element: an edge's <c>archEdgeColor</c> and <c>archEdgeWidth</c> and its three points, and
	/// a node's and a group's <c>archGroupBorderColor</c>, which the <c>node-bkg</c> rule strokes them in.
	/// </summary>
	public static AnimationTarget Target(ArchitectureLayout layout, MermaidConfig config, AnimationElement element)
	{
		if (element.Kind != AnimationElementKind.Edge)
		{
			return new(null, ArchitectureLayoutStep.ThemeString(config, "archGroupBorderColor"), null);
		}

		var stroke = ArchitectureLayoutStep.ThemeString(config, "archEdgeColor");
		return new(null, stroke, Edge(layout, element.Id) is { } edge ? PathData(edge) : null, EdgeWidth(config));
	}

	/// <summary>The width of an edge's line, the theme's <c>archEdgeWidth</c>.</summary>
	public static double EdgeWidth(MermaidConfig config) =>
		double.TryParse(ArchitectureLayoutStep.ThemeString(config, "archEdgeWidth"), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && width >= 0 ? width : 3;

	/// <summary>
	/// Where an element is drawn: a service's icon and title, anchored at its icon, a junction's square, a group's frame,
	/// and an edge's path and title, anchored at the middle of its title or else of its path.
	/// </summary>
	public static AttentionPlace? Place(ArchitectureLayout layout, AnimationElement element)
	{
		switch (element.Kind)
		{
			case AnimationElementKind.Node:
				if (Service(layout, element.Id) is { } service)
				{
					return new AttentionPlace(Bounds(service.Box), Icon(service));
				}

				foreach (var junction in layout.Junctions)
				{
					if (junction.Id == element.Id)
					{
						return new AttentionPlace(Bounds(junction.Box), Bounds(junction.Box));
					}
				}

				return null;
			case AnimationElementKind.Group:
				foreach (var group in layout.Groups)
				{
					if (group.Id == element.Id)
					{
						return new AttentionPlace(Bounds(group.Box), Bounds(group.Box));
					}
				}

				return null;
			default:
				if (Edge(layout, element.Id) is not { } edge)
				{
					return null;
				}

				var box = Bounds(edge.Box);
				if (edge.Label is { } label && label.Text.HasText)
				{
					var labelBox = Bounds(label.Box);
					var (cx, cy) = ((labelBox.MinX + labelBox.MaxX) / 2, (labelBox.MinY + labelBox.MaxY) / 2);
					return new AttentionPlace(box.Union(labelBox), new ShapeBounds(cx, cy, cx, cy));
				}

				var middle = PathSampler.Read(PathData(edge)) is { } sampler ? sampler.PointAtLength(sampler.TotalLength / 2) : null;
				return new AttentionPlace(box, middle is { } m ? new ShapeBounds(m.X, m.Y, m.X, m.Y) : box);
		}
	}

	/// <summary>A service's icon square, which its ring and its badges are drawn on.</summary>
	public static ShapeBounds Icon(ArchitectureServiceDrawing service) =>
		new(service.X, service.Y, service.X + service.IconSize, service.Y + service.IconSize);

	/// <summary>The path's <c>d</c> as <see cref="ArchitectureRenderer"/> writes it.</summary>
	public static string PathData(ArchitectureEdgeDrawing edge) =>
		$"M {N(edge.Start.X)},{N(edge.Start.Y)} L {N(edge.Middle.X)},{N(edge.Middle.Y)} L{N(edge.End.X)},{N(edge.End.Y)}";

	private static ArchitectureServiceDrawing? Service(ArchitectureLayout layout, string id)
	{
		foreach (var service in layout.Services)
		{
			if (service.Id == id)
			{
				return service;
			}
		}

		return null;
	}

	private static ArchitectureEdgeDrawing? Edge(ArchitectureLayout layout, string id)
	{
		foreach (var edge in layout.Edges)
		{
			if (EdgeId(edge.Source, edge.Target) == id)
			{
				return edge;
			}
		}

		return null;
	}

	private static string Label(string? title, string id) => string.IsNullOrEmpty(title) ? id : title;

	private static ShapeBounds Bounds(ArchitectureBox box) => new(box.X, box.Y, box.Right, box.Bottom);

	private static string N(double value) => JsNumber.ToString(value);
}
