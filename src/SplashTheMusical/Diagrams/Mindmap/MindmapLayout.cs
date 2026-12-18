// Upstream: packages/mermaid/src/diagrams/mindmap/mindmapRenderer.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/cose-bilkent/render.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Cose;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// A laid out mindmap: the size of the root <c>svg</c>, its viewBox, and the nodes and edges the layout placed, which the
/// renderer flowchart shares draws. A mindmap without nodes has no drawing, as mermaid.js draws nothing for it.
/// </summary>
public sealed class MindmapLayout : DiagramLayout
{
	internal MindmapLayout(double width, double? height, FlowchartDrawing? root, FlowchartStyle style)
		: base(width, height)
	{
		Root = root;
		Style = style;
		ElementRules = root is null ? [] : FlowchartStyles.ElementRules(root);
	}

	internal override IReadOnlyList<CssRule> ElementRules { get; }

	/// <summary>The drawing, or <c>null</c> for a mindmap without nodes.</summary>
	internal FlowchartDrawing? Root { get; }

	internal FlowchartStyle Style { get; }

	/// <summary>
	/// The box of each node and edge in the viewBox's space: a node by its id in the db's order, and an edge by
	/// <c>parent --&gt; child</c>.
	/// </summary>
	internal IReadOnlyList<FlowchartBox> Boxes() => Root is null ? [] : FlowchartLayout.BoxesOf(Root);
}

/// <summary>
/// <c>mindmapRenderer.ts</c>'s <c>draw</c>: <see cref="MindmapData"/>, laid out with the layout
/// <c>getRegisteredLayoutAlgorithm</c> picks, then <c>setupViewPortForSVG</c> with the mindmap's padding. The default
/// layout, <c>cose-bilkent</c>, is the cose-bilkent renderer's <c>render</c>: each node measured by its shape, the
/// sizes laid out by <see cref="CoseBilkentLayout"/>, each node moved to its centre, and each edge drawn through
/// cytoscape's start, middle and end with the basis curve, without meeting the nodes' outlines.
/// </summary>
internal static class MindmapLayoutStep
{
	/// <summary>The layout <c>getData</c> sets when the user sets none, and <c>draw</c>'s fallback.</summary>
	public const string CoseBilkent = "cose-bilkent";

	public const string DiagramType = "mindmap";

	/// <summary><c>data4Layout.nodeSpacing</c> and <c>rankSpacing</c>, which the graph layouts read.</summary>
	private const double Spacing = 50;

	public static MindmapLayout Run(MindmapDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var mindmap = config.Mindmap;
		var measure = Measure(context);
		var style = EdgeLabelBackground.InLook(Style(config, measure), context);
		var (nodes, edges) = MindmapData.Get(document, config);
		if (nodes.Count == 0)
		{
			return new MindmapLayout(0, null, null, style);
		}

		var painter = new FlowchartDagre(measure, DiagramType, 0, 0, context);
		var root = Draw(measure, painter, nodes, edges, LayoutName(context), context);
		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		var padding = mindmap.Padding ?? 10;
		var width = bounds.Width + (padding * 2);
		var height = bounds.Height + (padding * 2);
		return new MindmapLayout(width, !(mindmap.UseMaxWidth ?? true) ? height : null, root, style)
		{
			ViewBox = new SvgViewBox(bounds.MinX - padding, bounds.MinY - padding, width, height),
		};
	}

	/// <summary>
	/// The layout the mindmap is drawn with: the config's <c>layout</c> when the site config or the document sets one,
	/// as <c>getUserDefinedConfig</c> reads them, or else <c>cose-bilkent</c>.
	/// </summary>
	internal static string LayoutName(DiagramRenderContext context)
	{
		var key = context.Styles.Key;
		return Sets(key.DocumentConfig) || Sets(key.SiteConfig) ? context.Config.Layout ?? CoseBilkent : CoseBilkent;

		static bool Sets(MermaidValue? config) =>
			config is { Kind: MermaidValueKind.Mapping } && config.Entries.TryGetValue("layout", out var value) && value.Kind != MermaidValueKind.Null;
	}

	/// <summary>
	/// The drawing with the layout <paramref name="layout"/> names: a host's engine that answers to it, the layered
	/// engine for <c>elk</c> and the dagre port for <c>dagre</c>, as the graph diagrams draw, or else cose-bilkent. A
	/// name STM has no layout for, such as <c>tidy-tree</c>, falls back to cose-bilkent with a warning, as
	/// <c>getRegisteredLayoutAlgorithm</c> falls back for a name nobody registered.
	/// </summary>
	private static FlowchartDrawing Draw(FlowchartMeasure measure, FlowchartDagre painter, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, string layout, DiagramRenderContext context)
	{
		if (layout != CoseBilkent)
		{
			if (GraphLayoutChoice.HostEngine(layout, context) is not null || layout is GraphLayoutChoice.Dagre or GraphLayoutChoice.Elk)
			{
				var flowNodes = new List<FlowNode>(nodes.Count);
				foreach (var node in nodes)
				{
					flowNodes.Add(node.Node);
				}

				return GraphDrawing.Draw(measure, painter, flowNodes, edges, "TB", Spacing, Spacing, context);
			}

			context.Report(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"STM has no layout {layout}, so the mindmap is laid out with {CoseBilkent}.", 0, 0));
		}

		return Cose(measure, painter, nodes, edges, context);
	}

	/// <summary>The nodes and edges the cose-bilkent layout gets for the document, each node measured as <c>render</c> measures it.</summary>
	internal static (CoseLayoutNode[] Nodes, CoseLayoutEdge[] Edges) CoseInput(MindmapDocument document, DiagramRenderContext context)
	{
		var (nodes, edges) = MindmapData.Get(document, context.Config);
		return CoseInput(Measure(context), nodes, edges, context);
	}

	/// <summary>
	/// The measure of the nodes: labels wrap at the node's width or <c>flowchart.wrappingWidth</c> with no minimum width,
	/// and an SVG label starts at x 0, because the mindmap's styles give it no <c>text-anchor</c>.
	/// </summary>
	private static FlowchartMeasure Measure(DiagramRenderContext context) =>
		new(context.Config, context.SvgId, DiagramType, context.TextMeasurer, null, (context.Config.Flowchart.WrappingWidth, 0), context.Checkpoint)
		{
			SvgLabelsStartAnchored = true,
		};

	private static (CoseLayoutNode[] Nodes, CoseLayoutEdge[] Edges) CoseInput(FlowchartMeasure measure, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, DiagramRenderContext context)
	{
		var input = new CoseLayoutNode[nodes.Count];
		for (var i = 0; i < nodes.Count; i++)
		{
			context.Checkpoint.Check();
			var entry = nodes[i];
			var node = entry.Node;
			measure.Node(node, "TB", entry.Width, entry.Height);

			// render reads each node's size from getBBox, whose SVGRect holds floats.
			input[i] = new CoseLayoutNode(node.Id, (float)node.Width, (float)node.Height);
		}

		var links = new CoseLayoutEdge[edges.Count];
		for (var i = 0; i < edges.Count; i++)
		{
			links[i] = new CoseLayoutEdge(edges[i].Id, edges[i].Start, edges[i].End);
		}

		return (input, links);
	}

	/// <summary>The cose-bilkent renderer's <c>render</c>.</summary>
	private static FlowchartDrawing Cose(FlowchartMeasure measure, FlowchartDagre painter, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, DiagramRenderContext context)
	{
		var (input, links) = CoseInput(measure, nodes, edges, context);

		// layout-base's RandomSeed starts at 1 on each page, and the oracle draws each case on a page of its own.
		var (placed, routes) = CoseBilkentLayout.Execute(input, links, new CoseRandom(), context.LayoutCheck());
		context.Checkpoint.Check();
		var drawing = new FlowchartDrawing();
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i].Node;
			node.X = placed[i].X;
			node.Y = placed[i].Y;
			drawing.Nodes.Add(painter.NodeDrawing(node));
		}

		for (var i = 0; i < edges.Count; i++)
		{
			var edge = edges[i];
			var route = routes[i];
			edge.Points = [new PathPoint(route.StartX, route.StartY), new PathPoint(route.MidX, route.MidY), new PathPoint(route.EndX, route.EndY)];
			drawing.Edges.Add(painter.SkipIntersectEdge(edge));
		}

		return drawing;
	}

	/// <summary>
	/// The theme values the renderer writes as presentation attributes. A mindmap's sections paint its nodes, edges and
	/// labels through the stylesheet alone, so it writes none of the node, line or text colours.
	/// </summary>
	private static FlowchartStyle Style(MermaidConfig config, FlowchartMeasure measure) =>
		new(DiagramType, measure.Look, null, null, null, null, null, null, measure.Font.Size)
		{
			Theme = config.Theme,
			Markers = MarkerDiagram.Mindmap,
			Gradient = config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["useGradient"] is { } useGradient
				&& Parsing.PreambleParser.IsTruthy(useGradient)
				? (Theme(config, "gradientStart"), Theme(config, "gradientStop"))
				: null,
		};

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
