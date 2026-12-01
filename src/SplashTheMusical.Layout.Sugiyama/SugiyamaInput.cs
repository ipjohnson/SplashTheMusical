using System.Globalization;
using SplashTheMusical.Diagrams;
using Sg = global::Sugiyama;

namespace SplashTheMusical.Layout.Sugiyama;

/// <summary>
/// A <see cref="LayoutGraph"/> as <c>Sugiyama</c>'s input. Every id is the engine's own, so a diagram's ids never clash:
/// node <c>i</c> is <c>n{i}</c>, group <c>i</c> is <c>g{i}</c>, and the member a group without members gets is <c>e{i}</c>.
/// </summary>
internal static class SugiyamaInput
{
	public const char NodePrefix = 'n';

	public const char GroupPrefix = 'g';

	public const char EmptyPrefix = 'e';

	/// <summary>
	/// <c>Sugiyama</c> 0.18.0 sizes a group's title from the length of its text alone: <see cref="TitleCharacter"/> per
	/// character and <see cref="TitleBase"/> on top. It gets a title of the length that is as wide as the measured one.
	/// </summary>
	public const double TitleCharacter = 7.8;

	public const double TitleBase = 64;

	/// <summary>How far an outline may lie from a box, a diamond or an ellipse, as a share of the node's half size, and still be read as it.</summary>
	private const double OutlineTolerance = 0.08;

	public static Sg.LayoutGraph Build(LayoutGraph graph)
	{
		var nodes = new List<Sg.LayoutNode>(graph.Nodes.Count);
		for (var i = 0; i < graph.Nodes.Count; i++)
		{
			var node = graph.Nodes[i];
			nodes.Add(new Sg.LayoutNode(Id(NodePrefix, i), node.Width, node.Height) { Outline = Outline(node) });
		}

		// Sugiyama refuses an edge to a group without members, so each gets one of no size.
		for (var i = 0; i < graph.Groups.Count; i++)
		{
			if (IsEmpty(graph.Groups[i]))
			{
				nodes.Add(new Sg.LayoutNode(Id(EmptyPrefix, i), 0, 0));
			}
		}

		var edges = new List<Sg.LayoutEdge>(graph.Edges.Count);
		foreach (var edge in graph.Edges)
		{
			var (labelWidth, labelHeight) = CentreLabel(edge);
			var (source, sourceGroup) = End(graph, edge, edge.Source, edge.SourceGroup);
			var (target, targetGroup) = End(graph, edge, edge.Target, edge.TargetGroup);
			edges.Add(new Sg.LayoutEdge(source, target, labelWidth, labelHeight, MinLength(edge.MinLength))
			{
				SourceGroup = sourceGroup,
				TargetGroup = targetGroup,
			});
		}

		var subgraphs = new List<Sg.LayoutSubgraph>();
		for (var i = 0; i < graph.Groups.Count; i++)
		{
			if (graph.Groups[i].Group < 0)
			{
				subgraphs.Add(Subgraph(graph, i));
			}
		}

		return new Sg.LayoutGraph(Direction(graph.Direction), nodes, edges, subgraphs);
	}

	public static Sg.LayoutOptions Options(LayoutGraph graph, CancellationToken cancellationToken)
	{
		var padding = 0.0;
		var header = 0.0;
		foreach (var group in graph.Groups)
		{
			padding = Math.Max(padding, group.Padding);
			header = Math.Max(header, group.LabelHeight);
		}

		return new Sg.LayoutOptions
		{
			Padding = 0,
			NodeSpacing = graph.NodeSpacing,
			LayerSpacing = graph.RankSpacing,
			GroupPadding = padding,
			GroupHeaderHeight = header,
			// Mermaider's flowchart setting: ties between a long edge and a node follow the diagram's order.
			UseModelOrderForVirtualNodes = true,
			CancellationToken = cancellationToken,
		};
	}

	public static string Id(char prefix, int index) => string.Create(CultureInfo.InvariantCulture, $"{prefix}{index}");

	/// <summary>A group without nodes or groups.</summary>
	public static bool IsEmpty(LayoutGroup group) => group.Nodes.Count == 0 && group.Groups.Count == 0;

	/// <summary>The title <c>Sugiyama</c> measures as wide as the group's title with the group's padding on each side, or none.</summary>
	public static string Title(LayoutGroup group)
	{
		if (group.LabelWidth <= 0)
		{
			return "";
		}

		var length = Math.Ceiling((group.LabelWidth + (2 * group.Padding) - TitleBase) / TitleCharacter);
		return length <= 0 ? "" : new string('x', (int)Math.Min(length, 4096));
	}

	private static Sg.LayoutSubgraph Subgraph(LayoutGraph graph, int index)
	{
		var group = graph.Groups[index];
		var members = new List<string>(Math.Max(1, group.Nodes.Count));
		foreach (var node in group.Nodes)
		{
			members.Add(Id(NodePrefix, node));
		}

		if (IsEmpty(group))
		{
			members.Add(Id(EmptyPrefix, index));
		}

		var children = new List<Sg.LayoutSubgraph>(group.Groups.Count);
		foreach (var child in group.Groups)
		{
			children.Add(Subgraph(graph, child));
		}

		return new Sg.LayoutSubgraph(Id(GroupPrefix, index), Title(group), members, children);
	}

	/// <summary>
	/// An edge's end: a node, or a group's border, which <c>Sugiyama</c> takes as a node inside the group and the group.
	/// </summary>
	private static (string Node, string? Group) End(LayoutGraph graph, LayoutEdge edge, int node, int group)
	{
		if (node >= 0)
		{
			return (Id(NodePrefix, node), null);
		}

		if (group < 0)
		{
			throw new ArgumentException($"The edge {edge.Id} has an end that is neither a node nor a group.", nameof(graph));
		}

		return (FirstLeaf(graph, group), Id(GroupPrefix, group));
	}

	/// <summary>The first node inside the group, depth first, or the member an empty group gets.</summary>
	private static string FirstLeaf(LayoutGraph graph, int group)
	{
		while (true)
		{
			var current = graph.Groups[group];
			if (current.Nodes.Count > 0)
			{
				return Id(NodePrefix, current.Nodes[0]);
			}

			if (current.Groups.Count == 0)
			{
				return Id(EmptyPrefix, group);
			}

			group = current.Groups[0];
		}
	}

	private static (double Width, double Height) CentreLabel(LayoutEdge edge)
	{
		foreach (var label in edge.Labels)
		{
			if (label.Placement == LayoutLabelPlacement.Center)
			{
				return (label.Width, label.Height);
			}
		}

		return (0, 0);
	}

	private static int MinLength(double minLength) =>
		double.IsFinite(minLength) ? (int)Math.Clamp(Math.Round(minLength), 0, 1000) : 1;

	private static Sg.LayoutDirection Direction(LayoutDirection direction) => direction switch
	{
		LayoutDirection.BottomToTop => Sg.LayoutDirection.BT,
		LayoutDirection.LeftToRight => Sg.LayoutDirection.LR,
		LayoutDirection.RightToLeft => Sg.LayoutDirection.RL,
		_ => Sg.LayoutDirection.TD,
	};

	/// <summary>The outline of <c>Sugiyama</c>'s four that the node's lies closest to: its box, a diamond, an ellipse, or a side's middle for the rest.</summary>
	private static Sg.PortOutline Outline(LayoutNode node)
	{
		if (node.Outline is not { Count: > 0 } outline || node.Width <= 0 || node.Height <= 0)
		{
			return Sg.PortOutline.Rectangle;
		}

		var (a, b) = (node.Width / 2, node.Height / 2);
		var (box, diamond, ellipse) = (0.0, 0.0, 0.0);
		foreach (var point in outline)
		{
			var (x, y) = (Math.Abs(point.X) / a, Math.Abs(point.Y) / b);
			box += Math.Abs(Math.Max(x, y) - 1);
			diamond += Math.Abs(x + y - 1);
			ellipse += Math.Abs(Math.Sqrt((x * x) + (y * y)) - 1);
		}

		var least = Math.Min(box, Math.Min(diamond, ellipse));
		if (least / outline.Count > OutlineTolerance)
		{
			return Sg.PortOutline.Centre;
		}

		return least == box ? Sg.PortOutline.Rectangle : least == diamond ? Sg.PortOutline.Diamond : Sg.PortOutline.Ellipse;
	}
}
