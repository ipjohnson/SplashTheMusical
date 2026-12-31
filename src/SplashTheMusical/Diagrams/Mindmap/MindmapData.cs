// Upstream: packages/mermaid/src/diagrams/mindmap/mindmapDb.ts
// Upstream: packages/mermaid/src/diagrams/mindmap/mindmapRenderer.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>A node of <see cref="MindmapData"/> with the size <c>draw</c> gives it before <c>insertNode</c>.</summary>
internal readonly struct MindmapLayoutNode(FlowNode node, double? width, double? height)
{
	public FlowNode Node { get; } = node;

	/// <summary><c>node.width</c>, which wraps the label, or null where <c>draw</c> sets it to 0.</summary>
	public double? Width { get; } = width;

	/// <summary><c>node.height</c>, or null where it is 0.</summary>
	public double? Height { get; } = height;
}

/// <summary>
/// <c>MindmapDB.getData</c>: the tree in the db's order as the layout's nodes and edges, with the section of each node
/// that <c>assignSections</c> gives, and the changes <c>draw</c> in <c>mindmapRenderer.ts</c> makes to each node's
/// shape, width and padding before the render measures it.
/// </summary>
internal static class MindmapData
{
	/// <summary><c>MAX_SECTIONS</c> of <c>svgDraw.ts</c>. A branch's section cycles through one less than it.</summary>
	public const int MaxSections = 12;

	/// <summary>The nodes in the db's order, which is the source's, and the edges from each parent to its children.</summary>
	public static (List<MindmapLayoutNode> Nodes, List<FlowEdge> Edges) Get(MindmapDocument document, MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		var nodes = new List<MindmapLayoutNode>();
		var edges = new List<FlowEdge>();
		if (document.Root is not { } root)
		{
			return (nodes, edges);
		}

		var mindmap = config.Mindmap;
		var basePadding = mindmap.Padding ?? 10;
		var maxNodeWidth = mindmap.MaxNodeWidth ?? 200;
		var byDepth = mindmap.ColorBy == "depth";
		var redux = (config.Theme ?? "").ToLowerInvariant().Contains("redux", StringComparison.Ordinal);
		var stack = new Stack<(MindmapNode Node, int Level, int Depth, int? Section, int Parent, int ParentLevel)>();
		stack.Push((root, 0, 0, null, -1, 0));
		while (stack.TryPop(out var item))
		{
			var (node, level, depth, section, parent, parentLevel) = item;
			var id = nodes.Count;
			nodes.Add(Node(node, id, level == 0, section, basePadding, maxNodeWidth, redux));
			if (parent >= 0)
			{
				// generateEdges: the edge to a node follows the edges of the nodes before it in the db's order.
				edges.Add(Edge(parent, id, section, parentLevel, edges.Count));
			}

			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				var child = node.Children[i];
				var childLevel = child.Level ?? level + 2;
				var childSection = level == 0 ? i % (MaxSections - 1) : section;
				if (byDepth)
				{
					childSection = depth % (MaxSections - 1);
				}

				stack.Push((child, childLevel, depth + 1, childSection, id, level));
			}
		}

		return (nodes, edges);
	}

	/// <summary><c>flattenNodes</c>' node, with <c>addNode</c>'s padding and width and <c>draw</c>'s changes.</summary>
	private static MindmapLayoutNode Node(MindmapNode node, int id, bool isRoot, int? section, double basePadding, double maxNodeWidth, bool redux)
	{
		var padding = node.Shape is MindmapShape.RoundedRect or MindmapShape.Rect or MindmapShape.Hexagon ? basePadding * 2 : basePadding;
		double? width = maxNodeWidth;
		double? height = null;
		var shape = node.Shape switch
		{
			MindmapShape.Circle => "mindmapCircle",
			MindmapShape.Rect => "rect",
			MindmapShape.RoundedRect => "rounded",
			MindmapShape.Cloud => "cloud",
			MindmapShape.Bang => "bang",
			MindmapShape.Hexagon => "hexagon",
			_ => redux ? "rounded" : "defaultMindmapNode",
		};
		switch (shape)
		{
			case "rounded":
				width = null;
				padding = 15;
				break;
			case "rect":
				width = null;
				padding = 10;
				break;
			case "hexagon":
				width = null;
				height = null;
				break;
		}

		var classes = "mindmap-node" + (isRoot ? " section-root section--1" : section is { } number ? " section-" + Number(number) : "");
		if (!string.IsNullOrEmpty(node.Class))
		{
			classes += " " + node.Class;
		}

		var key = Number(id);
		var flowNode = new FlowNode
		{
			Id = key,
			DomId = "node_" + key,
			Label = node.Label,
			LabelType = FlowchartLabelType.Markdown,

			// insertNode draws a rect without rx and ry as squareRect, and the shapes map names rounded roundedRect.
			Shape = shape switch
			{
				"rect" => "squareRect",
				"rounded" => "roundedRect",
				_ => shape,
			},
			Padding = padding,
			Type = Number((int)TypeNumber(node.Shape)),
			Classes = classes,
			CenterLabel = true,
		};
		return new MindmapLayoutNode(flowNode, width, height);
	}

	/// <summary><c>generateEdges</c>' edge from a parent to its child, drawn with the basis curve and no arrowheads.</summary>
	private static FlowEdge Edge(int parent, int child, int? section, int parentLevel, int index)
	{
		var classes = "edge" + (section is { } number ? " section-edge-" + Number(number) : "") + " edge-depth-" + Number(parentLevel + 1);
		return new FlowEdge
		{
			Id = "edge_" + Number(parent) + "_" + Number(child),
			Index = index,
			Start = Number(parent),
			End = Number(child),
			LabelType = FlowchartLabelType.Markdown,
			ArrowTypeStart = "none",
			ArrowTypeEnd = "none",
			Curve = "basis",
			Classes = classes,
		};
	}

	/// <summary><c>nodeType</c>: the db's number of each shape.</summary>
	public static MindmapNodeType TypeNumber(MindmapShape shape) => shape switch
	{
		MindmapShape.RoundedRect => MindmapNodeType.RoundedRect,
		MindmapShape.Rect => MindmapNodeType.Rect,
		MindmapShape.Circle => MindmapNodeType.Circle,
		MindmapShape.Cloud => MindmapNodeType.Cloud,
		MindmapShape.Bang => MindmapNodeType.Bang,
		MindmapShape.Hexagon => MindmapNodeType.Hexagon,
		_ => MindmapNodeType.Default,
	};

	private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}

/// <summary>The db's <c>nodeType</c> numbers.</summary>
internal enum MindmapNodeType
{
	Default = 0,
	RoundedRect = 1,
	Rect = 2,
	Circle = 3,
	Cloud = 4,
	Bang = 5,
	Hexagon = 6,
}
