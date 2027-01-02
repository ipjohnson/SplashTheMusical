using SplashTheMusical.Config;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// A laid out flowchart: the size of the root <c>svg</c>, its viewBox, and the drawing mermaid.js's dagre renderer
/// leaves, a <c>g.root</c> of clusters, edges, edge labels and nodes in which an extracted subgraph is a node holding a
/// <c>g.root</c> of its own. With <c>%% @view matrix</c> in an enhanced look it holds <see cref="Matrix"/> instead.
/// </summary>
public sealed class FlowchartLayout : DiagramLayout
{
	internal FlowchartLayout(
		double width,
		double? height,
		SvgViewBox viewBox,
		FlowchartDrawing root,
		FlowchartTitle? title,
		FlowchartStyle style,
		IReadOnlyList<DagreInput> dagreInputs,
		IReadOnlyList<StyleClass> classes)
		: base(width, height)
	{
		ViewBox = viewBox;
		Root = root;
		Title = title;
		Style = style;
		DagreInputs = dagreInputs;
		Classes = classes;
		ElementRules = FlowchartStyles.ElementRules(root);
	}

	internal override IReadOnlyList<StyleClass> Classes { get; }

	internal override IReadOnlyList<CssRule> ElementRules { get; }

	internal FlowchartDrawing Root { get; }

	/// <summary>The flowchart as a matrix, whose <see cref="Root"/> is empty, or <c>null</c>.</summary>
	internal FlowchartMatrixDrawing? Matrix { get; init; }

	internal FlowchartTitle? Title { get; }

	internal FlowchartStyle Style { get; }

	/// <summary>The graph of each call to dagre's <c>layout</c>, in call order: each extracted subgraph before the graph that holds it.</summary>
	internal IReadOnlyList<DagreInput> DagreInputs { get; }

	/// <summary>
	/// The box of each node, subgraph, edge and edge label in the viewBox's space, named as the oracle's flowchart
	/// extractor names them: a node or subgraph by its id, an edge and its label by <c>start --&gt; end</c>, with
	/// <c> #2</c> and on for a name used again, in the order of the document's edges.
	/// </summary>
	/// <param name="selfLoopSegments">
	/// Whether the three segments of a self loop that is not merged back into one edge get boxes. The flowchart
	/// extractor finds an edge by the db's id, which such a segment's <c>-cyclic-special-</c> id is not.
	/// </param>
	internal IReadOnlyList<FlowchartBox> Boxes(bool selfLoopSegments = true) => BoxesOf(Root, selfLoopSegments);

	/// <inheritdoc cref="Boxes"/>
	internal static IReadOnlyList<FlowchartBox> BoxesOf(FlowchartDrawing root, bool selfLoopSegments = true)
	{
		var boxes = new List<FlowchartBox>();
		var edges = new List<(FlowchartEdgeDrawing Edge, double Dx, double Dy)>();
		Collect(root, 0, 0, boxes, edges);
		var used = new Dictionary<string, int>(StringComparer.Ordinal);
		var sorted = new List<(FlowchartEdgeDrawing Edge, double Dx, double Dy, int At)>(edges.Count);
		for (var i = 0; i < edges.Count; i++)
		{
			sorted.Add((edges[i].Edge, edges[i].Dx, edges[i].Dy, i));
		}

		sorted.Sort((a, b) => a.Edge.Index != b.Edge.Index ? a.Edge.Index.CompareTo(b.Edge.Index) : a.At.CompareTo(b.At));
		foreach (var (edge, dx, dy, _) in sorted)
		{
			if (!selfLoopSegments && edge.Id.Contains("-cyclic-special-", StringComparison.Ordinal))
			{
				continue;
			}

			var name = edge.Start + " --> " + edge.End;
			var count = used[name] = used.GetValueOrDefault(name) + 1;
			var unique = count > 1 ? $"{name} #{count}" : name;
			if (!edge.PathBounds.IsEmpty)
			{
				boxes.Add(new FlowchartBox("edge", unique, edge.PathBounds.MinX + dx, edge.PathBounds.MinY + dy, edge.PathBounds.Width, edge.PathBounds.Height));
			}

			if (edge.Label is { HasText: true } label)
			{
				boxes.Add(new FlowchartBox("edge-label", unique, edge.LabelX - (label.Width / 2) + dx, edge.LabelY - (label.Height / 2) + dy, label.Width, label.Height));
			}

			if (edge.Badge is { } badge)
			{
				const double R = FlowchartStepBadges.Radius;
				boxes.Add(new FlowchartBox("step-badge", unique, badge.X - R + dx, badge.Y - R + dy, 2 * R, 2 * R));
			}
		}

		return boxes;
	}

	private static void Collect(FlowchartDrawing drawing, double dx, double dy, List<FlowchartBox> boxes, List<(FlowchartEdgeDrawing, double, double)> edges)
	{
		// The extractor's box is the union of what draws the group: a frame without area, such as an empty subgraph's,
		// draws nothing, and its title still does.
		foreach (var cluster in drawing.Clusters)
		{
			// The swimlane layout adds the default lane, which is no group of the diagram.
			if (cluster.Id == Swimlane.SwimlaneDrawing.DefaultLaneId)
			{
				continue;
			}

			var bounds = cluster.Width > 0 && cluster.Height > 0
				? new ShapeBounds(cluster.X, cluster.Y, cluster.X + cluster.Width, cluster.Y + cluster.Height)
				: ShapeBounds.None;

			// A turned title lies inside its lane's title band.
			if (cluster.Label.HasText && !cluster.LabelTurned)
			{
				bounds = bounds.Union(new ShapeBounds(cluster.LabelX, cluster.LabelY, cluster.LabelX + cluster.Label.Width, cluster.LabelY + cluster.Label.Height));
			}

			if (!bounds.IsEmpty)
			{
				boxes.Add(new FlowchartBox("group", cluster.Id, bounds.MinX + dx, bounds.MinY + dy, bounds.Width, bounds.Height));
			}
		}

		foreach (var edge in drawing.Edges)
		{
			edges.Add((edge, dx, dy));
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Collect(subgraph, dx + node.X, dy + node.Y, boxes, edges);
			}
			else if (node.Geometry is { } geometry && !node.IsDummy && !geometry.Bounds.IsEmpty)
			{
				var bounds = geometry.Bounds;
				boxes.Add(new FlowchartBox(node.IsGroup ? "group" : "node", node.Id, bounds.MinX + node.X + dx, bounds.MinY + node.Y + dy, bounds.Width, bounds.Height));
			}
		}
	}
}

/// <summary>A box of <see cref="FlowchartLayout.Boxes"/>: its kind, its name and its rectangle.</summary>
internal readonly struct FlowchartBox(string kind, string name, double x, double y, double width, double height)
{
	public string Kind { get; } = kind;

	public string Name { get; } = name;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A rectangle of a swimlane lane: its title band or its body.</summary>
internal readonly struct SwimlaneBand(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A copy of the marker <see cref="BaseId"/>, as <see cref="Id"/>, with its paths stroked, and filled when <see cref="Fill"/>, in <see cref="Color"/>.</summary>
internal sealed class ColoredMarker(string baseId, string id, string color, bool fill)
{
	public string BaseId { get; } = baseId;

	public string Id { get; } = id;

	public string Color { get; } = color;

	public bool Fill { get; } = fill;
}

/// <summary>
/// The <c>rx</c> and <c>ry</c> of the state diagram's stylesheet: <see cref="State"/> on the <c>rect.basic</c> and
/// <c>.title-state</c> of a <c>.statediagram-state</c>, and <see cref="Cluster"/> on the <c>rect.outer</c> of a
/// <c>.statediagram-cluster</c>. The <c>.inner</c> frame and a note's rect get none.
/// </summary>
internal readonly struct StateCorners(double state, double cluster)
{
	public double State { get; } = state;

	public double Cluster { get; } = cluster;
}

/// <summary>
/// An edge label drawn as a tag, as mermaid 13 draws it: a box with rounded corners, the label's size and
/// <see cref="PatchX"/> across and <see cref="PatchY"/> down, filled with the theme's <c>background</c> and bordered
/// 1 px in the line's colour. It follows <c>edgeLabel</c> of <c>packages/shared/src/svg/graph.ts</c> in
/// <c>@mermaid-js/core</c> 13.0.0's repository, MIT. The drawings of <c>layout: dread</c> have it.
/// </summary>
/// <remarks>
/// It is a kind of <see cref="EdgeLabelBackground"/>, which it stands in for on the style, so a style without one is
/// no larger for it. Its <see cref="EdgeLabelBackground.Paint"/> is the box of a label at an end of an edge in a look
/// with <see cref="LookOptions.OpaqueEdgeLabels"/>.
/// </remarks>
internal sealed class EdgeLabelTag(string fill, string? stroke, string paint, bool html) : EdgeLabelBackground(paint, html)
{
	public string Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	/// <summary>The room the tag has around its label across, both sides together.</summary>
	public const double PatchX = 16;

	/// <summary>The room the tag has around its label down, both sides together.</summary>
	public const double PatchY = 8;

	public const double Radius = 6;
}

/// <summary>The theme values the renderer writes as presentation attributes, which the flowchart stylesheet overrides.</summary>
internal sealed class FlowchartStyle(string diagramType, string look, string? nodeFill, string? nodeStroke, string? clusterFill,
	string? clusterStroke, string? lineColor, string? textColor, double fontSize)
{
	public string DiagramType { get; } = diagramType;

	public string Look { get; } = look;

	public string? NodeFill { get; } = nodeFill;

	public string? NodeStroke { get; } = nodeStroke;

	public string? ClusterFill { get; } = clusterFill;

	public string? ClusterStroke { get; } = clusterStroke;

	public string? LineColor { get; } = lineColor;

	public string? TextColor { get; } = textColor;

	public double FontSize { get; } = fontSize;

	/// <summary>The theme's name, whose <c>dark</c> darkens <c>insertLookDefs</c>'s shadows.</summary>
	public string? Theme { get; init; }

	/// <summary>The <c>gradientStart</c> and <c>gradientStop</c> of a theme whose <c>useGradient</c> is truthy, or <c>null</c>.</summary>
	public (string? Start, string? Stop)? Gradient { get; init; }

	/// <summary>
	/// The theme's <c>strokeWidth</c> as JavaScript writes it into the ER and requirement markers, or <c>null</c> for
	/// <c>undefined</c>.
	/// </summary>
	public string? MarkerStrokeWidth { get; init; }

	/// <summary>The marker sets <c>insertMarkers</c> writes: the diagram's <c>data4Layout.markers</c>.</summary>
	public Layout.Markers.MarkerDiagram Markers { get; init; } = Layout.Markers.MarkerDiagram.Flowchart;

	/// <summary>The box behind each edge label, or <c>null</c> for no background.</summary>
	public EdgeLabelBackground? EdgeLabelBackground { get; set; }

	/// <summary>The box behind the label of an icon or image shape, or <c>null</c> for no background.</summary>
	public PictureLabelBackground? PictureLabelBackground { get; init; }

	/// <summary>The size the diagram's styles give an edge's centre label, or <c>null</c> for <see cref="FontSize"/>.</summary>
	public double? EdgeLabelFontSize { get; init; }

	/// <summary>
	/// <see cref="LookOptions.CornerRadius"/>: the radius of a node's square rect outline and of a group's frame, or
	/// <c>null</c> for mermaid.js's corners.
	/// </summary>
	public double? CornerRadius { get; set; }

	/// <summary>
	/// The corners the state diagram's stylesheet gives its frames, which win over their <c>rx</c> and <c>ry</c>
	/// attributes, or <c>null</c> for another type. A look's <see cref="CornerRadius"/> wins over them.
	/// </summary>
	public StateCorners? StateCorners { get; init; }

	/// <summary><see cref="LookOptions.Shadow"/>.</summary>
	public LookShadow? Shadow { get; set; }

	/// <summary><see cref="LookOptions.Sheen"/>.</summary>
	public LookSheen? Sheen { get; set; }

	public FlowchartStyle Clone() => (FlowchartStyle)MemberwiseClone();
}

/// <summary>
/// The box mermaid.js paints behind an edge label. An HTML label's <c>div.labelBkg</c> and <c>span.edgeLabel</c> are
/// painted by <c>background-color</c> rules, which no <c>opacity</c> rule reaches, so with <see cref="Html"/> the
/// box is <see cref="Layers"/> <c>path</c>s, one per element mermaid.js paints, which the stylesheet's
/// <c>.edgeLabel rect</c> rules do not match. An SVG label's box is mermaid.js's <c>rect.background</c>, which those
/// rules style as they do mermaid.js's.
/// </summary>
internal class EdgeLabelBackground(string paint, bool html, int layers = 1)
{
	public string Paint { get; } = paint;

	public bool Html { get; } = html;

	public int Layers { get; } = layers;

	/// <summary>
	/// Whether the box is <see cref="LookOptions.OpaqueEdgeLabels"/>'s: one <c>path</c> of an opaque colour behind every
	/// edge label, terminal labels too, drawn after every edge line.
	/// </summary>
	public bool Opaque { get; init; }

	/// <summary>The background of a label mode, or <c>null</c> when the paint is.</summary>
	public static EdgeLabelBackground? Of(string? html, string? svg, bool htmlLabels, int htmlLayers = 1) =>
		(htmlLabels ? html : svg) is { } paint ? new EdgeLabelBackground(paint, htmlLabels, htmlLabels ? htmlLayers : 1) : null;

	/// <summary>
	/// <paramref name="style"/> in the look of <paramref name="context"/>: with <see cref="LookOptions.OpaqueEdgeLabels"/>
	/// on, its box is <see cref="Opaque"/>, in the colour of its own box, or else of the theme's
	/// <c>edgeLabelBackground</c>, laid over the theme's <c>background</c>. Its
	/// <see cref="FlowchartStyle.CornerRadius"/> is <see cref="LookOptions.CornerRadius"/>.
	/// </summary>
	public static FlowchartStyle InLook(FlowchartStyle style, DiagramRenderContext context, FlowchartDrawing? drawing = null)
	{
		var look = context.Look;
		if (look.CornerRadius is { } radius)
		{
			style = style.Clone();
			style.CornerRadius = radius;
		}

		if (look.Shadow is not null || look.Sheen is not null)
		{
			style = style.Clone();
			style.Shadow = look.Shadow;
			style.Sheen = look.Sheen;
		}

		if (drawing is { LabelTags: true })
		{
			var fill = Theme(context.Config, "background") ?? "#ffffff";
			var paint = look.OpaqueEdgeLabels ? OpaquePaint(context.Config, style.EdgeLabelBackground?.Paint) : fill;
			var tag = new EdgeLabelTag(fill, style.LineColor, paint, look.OpaqueEdgeLabels) { Opaque = look.OpaqueEdgeLabels };
			style = style.Clone();
			style.EdgeLabelBackground = tag;
			return style;
		}

		if (!look.OpaqueEdgeLabels)
		{
			return style;
		}

		var background = new EdgeLabelBackground(OpaquePaint(context.Config, style.EdgeLabelBackground?.Paint), true) { Opaque = true };
		style = style.Clone();
		style.EdgeLabelBackground = background;
		return style;
	}

	/// <summary>
	/// The hex colour of an opaque label box: <paramref name="paint"/>, or else the theme's <c>edgeLabelBackground</c>,
	/// laid over the theme's <c>background</c>.
	/// </summary>
	public static string OpaquePaint(MermaidConfig config, string? paint)
	{
		var under = Over(Theme(config, "background"), 255, 255, 255);
		paint ??= Theme(config, "edgeLabelBackground");
		var color = paint is null ? under : Over(paint, under.R, under.G, under.B);
		return $"#{color.R:x2}{color.G:x2}{color.B:x2}";
	}

	// The colour laid over (r, g, b), as a browser paints it, or (r, g, b) for a colour khroma does not read.
	private static (byte R, byte G, byte B) Over(string? color, byte r, byte g, byte b)
	{
		if (color is null || !Themes.Khroma.TryRgba(color, out var cr, out var cg, out var cb, out var alpha))
		{
			return (r, g, b);
		}

		alpha = Math.Clamp(alpha, 0, 1);
		static byte Mix(double top, byte under, double alpha) => (byte)Math.Clamp(Math.Round((top * alpha) + (under * (1 - alpha))), 0, 255);
		return (Mix(cr, r, alpha), Mix(cg, g, alpha), Mix(cb, b, alpha));
	}

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
			? value.String
			: null;
}

/// <summary>
/// The box <c>labelHelper</c>'s <c>addBackground</c> gives the label of an icon or image shape. An HTML label's
/// <c>div.labelBkg</c> paints <see cref="Faded"/>, and its <c>p</c>, which fills the div, the
/// <c>.icon-shape p</c> rule's <see cref="Paint"/>. Both are background colours no <c>rect</c> rule reaches, so
/// they are <c>path</c>s. An SVG label's box is <c>createFormattedText</c>'s <c>rect.background</c>, which the
/// <c>.icon-shape .label rect</c> rule paints.
/// </summary>
internal sealed class PictureLabelBackground(string? faded, string paint)
{
	public string? Faded { get; } = faded;

	public string Paint { get; } = paint;

	/// <summary>The background of the theme's <c>edgeLabelBackground</c>, or <c>null</c> when the theme has none.</summary>
	public static PictureLabelBackground? Of(string? edgeLabelBackground)
	{
		if (edgeLabelBackground is null)
		{
			return null;
		}

		// khroma throws on a colour it cannot read, and the stylesheet's .labelBkg rule is then left without it.
		string? faded;
		try
		{
			faded = Themes.Khroma.Fade(edgeLabelBackground, 0.5);
		}
		catch (MermaidFormatException)
		{
			faded = null;
		}

		return new PictureLabelBackground(faded, edgeLabelBackground);
	}
}

/// <summary><c>insertTitle</c>'s text: the front matter title, centred over the drawing, with the diagram's title class.</summary>
internal sealed class FlowchartTitle(string text, double x, double y, string @class = "flowchartTitleText")
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public string Class { get; } = @class;

	/// <summary>The box of the text, for the types whose numbered marks keep off it.</summary>
	public ShapeBounds Box { get; init; }
}

/// <summary>One <c>g.root</c>: its clusters, edges and nodes, in its own space.</summary>
internal sealed class FlowchartDrawing
{
	/// <summary>
	/// Whether an edge's label is drawn as an <see cref="EdgeLabelTag"/>, which <see cref="DreadLayoutEngine"/> keeps
	/// room for. Only a drawing that engine laid out has it.
	/// </summary>
	public bool LabelTags { get; set; }

	public List<FlowchartClusterDrawing> Clusters { get; } = [];

	public List<FlowchartEdgeDrawing> Edges { get; } = [];

	public List<FlowchartNodeDrawing> Nodes { get; } = [];

	/// <summary>
	/// The <see cref="FlowNode.Background"/> groups, which mermaid.js inserts before any node's own group because it
	/// inserts them before its first <c>await</c>.
	/// </summary>
	public List<FlowchartNodeDrawing> Backgrounds { get; } = [];

	/// <summary>The <c>getBBox</c> of the <c>g.root</c>: what it draws, without the edges' markers and empty labels.</summary>
	public ShapeBounds Bounds()
	{
		var bounds = ShapeBounds.None;
		foreach (var cluster in Clusters)
		{
			if (cluster.Rough is { } frames)
			{
				// The roughjs strokes stand in for the frame, and stray past its box.
				foreach (var frame in frames)
				{
					bounds = bounds.Union(frame.Bounds());
				}
			}
			// Chromium leaves a rect without area, such as an empty subgraph's, out of its group's box.
			else if (cluster.Width > 0 && cluster.Height > 0)
			{
				bounds = bounds.Union(new ShapeBounds(cluster.X, cluster.Y, cluster.X + cluster.Width, cluster.Y + cluster.Height));
			}

			if (cluster.Label.HasText)
			{
				bounds = bounds.Union(new ShapeBounds(cluster.LabelX, cluster.LabelY, cluster.LabelX + cluster.Label.Width, cluster.LabelY + cluster.Label.Height));
			}
		}

		foreach (var edge in Edges)
		{
			bounds = bounds.Union(edge.PathBounds);
			if (edge.Label is { HasText: true } label)
			{
				var x = edge.LabelX - (label.Width / 2);
				var y = edge.LabelY - (label.Height / 2);
				bounds = bounds.Union(new ShapeBounds(x, y, x + label.Width, y + label.Height));
			}

			if (edge.Badge is { } badge)
			{
				const double R = FlowchartStepBadges.Radius;
				bounds = bounds.Union(new ShapeBounds(badge.X - R, badge.Y - R, badge.X + R, badge.Y + R));
			}

			foreach (var terminal in edge.Terminals)
			{
				if (!terminal.Label.HasText)
				{
					continue;
				}

				// setTerminalWidth widens an HTML label's foreignObject to 9 per character of its text.
				var box = terminal.Label;
				var x = terminal.X - (box.Width / 2);
				var y = terminal.Y - (box.Height / 2);
				var width = box.Html ? Math.Max(TextLength(box.Lines) * 9, box.Width) : box.Width;
				bounds = bounds.Union(new ShapeBounds(x, y, x + width, y + box.Height));
			}
		}

		foreach (var node in Nodes)
		{
			var inner = node.Subgraph is { } subgraph ? subgraph.Bounds() : node.Geometry?.Bounds ?? ShapeBounds.None;
			bounds = bounds.Union(inner.Offset(new ShapePoint(node.X, node.Y)));
		}

		return bounds;
	}

	private static int TextLength(IReadOnlyList<IReadOnlyList<LabelRun>> lines)
	{
		var length = 0;
		foreach (var line in lines)
		{
			foreach (var run in line)
			{
				length = checked(length + run.Text.Length);
			}
		}

		return length;
	}
}

/// <summary>A subgraph's frame, as <c>insertCluster</c>'s <c>rect</c> draws it, and its title.</summary>
internal sealed class FlowchartClusterDrawing
{
	public required string Id { get; init; }

	/// <summary>The id of the cluster's <c>g</c>, after the SVG's id.</summary>
	public required string DomId { get; init; }

	/// <summary>The cluster shape: <c>rect</c>, or a state's <c>roundedWithTitle</c>, <c>divider</c> or <c>noteGroup</c>.</summary>
	public string Shape { get; init; } = "rect";

	/// <summary>The top and height of a <c>roundedWithTitle</c> frame's inner rectangle, below its title.</summary>
	public (double Y, double Height)? Inner { get; init; }

	/// <summary>
	/// The roughjs frames of a cluster in the <c>handDrawn</c> look, each with its <see cref="Rendering.Shapes.ShapeElement.Drawable"/>,
	/// which are written in place of the frame's rects, or <c>null</c> in any other look.
	/// </summary>
	public IReadOnlyList<Rendering.Shapes.ShapeElement>? Rough { get; set; }

	/// <summary>A <c>swimlane</c> lane's title band, which the theme fills.</summary>
	public SwimlaneBand? LaneTitle { get; init; }

	/// <summary>A <c>swimlane</c> lane's body, which is not filled.</summary>
	public SwimlaneBand? LaneBody { get; init; }

	/// <summary>A <c>usecaseSystemBoundary</c>'s body, below its tab.</summary>
	public SwimlaneBand? BoundaryBody { get; init; }

	/// <summary>A <c>package</c> <c>usecaseSystemBoundary</c>'s tab, which holds its title.</summary>
	public SwimlaneBand? BoundaryTab { get; init; }

	/// <summary>Whether the title is turned a quarter to the left about its centre, as a left to right lane's is.</summary>
	public bool LabelTurned { get; init; }

	public required string Classes { get; init; }

	public double X { get; init; }

	public double Y { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	public required FlowchartLabelBox Label { get; init; }

	/// <inheritdoc cref="FlowchartNodeDrawing.NodeStyles"/>
	public string NodeStyles { get; init; } = "";

	/// <inheritdoc cref="FlowchartNodeDrawing.LabelStyles"/>
	public string LabelStyles { get; init; } = "";

	/// <inheritdoc cref="FlowchartNodeDrawing.ColorId"/>
	public string? ColorId { get; init; }

	/// <inheritdoc cref="FlowchartNodeDrawing.StyleClass"/>
	public string? StyleClass { get; set; }

	/// <summary>The translate of the title's <c>g</c>, its top left corner.</summary>
	public double LabelX { get; set; }

	/// <inheritdoc cref="LabelX"/>
	public double LabelY { get; init; }
}

/// <summary>A node, at <see cref="X"/> and <see cref="Y"/>, or an extracted subgraph's <c>g.root</c> moved there.</summary>
internal sealed class FlowchartNodeDrawing
{
	public required string Id { get; init; }

	public required string DomId { get; init; }

	public string Classes { get; init; } = "node default";

	/// <summary>The translate of the node's <c>g</c>: the node's centre, or a subgraph's corner.</summary>
	public double X { get; init; }

	/// <inheritdoc cref="X"/>
	public double Y { get; init; }

	public ShapeGeometry? Geometry { get; init; }

	public FlowchartLabelBox? Label { get; init; }

	/// <summary>The labels of a shape that draws more than one, such as a state's <c>rectWithTitle</c>, each at its top left corner.</summary>
	public IReadOnlyList<(FlowchartLabelBox Box, double X, double Y)>? Labels { get; init; }

	/// <inheritdoc cref="FlowNode.LabelGroups"/>
	public IReadOnlyList<FlowLabelGroup>? LabelGroups { get; init; }

	/// <summary>The <c>nodeStyles</c> of <c>styles2String</c>, which mermaid.js writes on the shape's outline.</summary>
	public string NodeStyles { get; init; } = "";

	/// <summary>The <c>labelStyles</c> of <c>styles2String</c>, which mermaid.js writes on the label.</summary>
	public string LabelStyles { get; init; } = "";

	/// <summary>The <c>data-color-id</c> of a colour theme's colour slot, or <c>null</c> for none.</summary>
	public string? ColorId { get; init; }

	/// <summary>Whether the node has a <see cref="FlowNode.Link"/>, so its <c>data-look</c> is the left out <c>a</c>'s.</summary>
	public bool Linked { get; init; }

	/// <summary>The class that keys the node's <see cref="FlowchartLayout.ElementRules"/>, or <c>null</c> when it has none.</summary>
	public string? StyleClass { get; set; }

	/// <summary>The <c>icon</c> an icon shape draws in its <see cref="ShapeGeometry.Picture"/>, such as <c>fa:user</c>.</summary>
	public string? Icon { get; init; }

	/// <summary>The <c>stroke</c> of the node's styles, which colours its icon instead of the theme's <c>nodeBorder</c>.</summary>
	public string? IconColor { get; init; }

	/// <summary>The <c>img</c> URL an image shape draws in its <see cref="ShapeGeometry.Picture"/>.</summary>
	public string? Image { get; init; }

	/// <summary>A subgraph without members, which the dagre renderer draws as a node.</summary>
	public bool IsGroup { get; init; }

	/// <summary>One of the two nodes a self loop is laid out through, which draw nothing.</summary>
	public bool IsDummy { get; init; }

	/// <summary>Whether the group is a <see cref="FlowchartDrawing.Backgrounds"/> one, which has no <c>data-look</c>, no <c>data-id</c> and no layer.</summary>
	public bool IsBackground { get; init; }

	public FlowchartDrawing? Subgraph { get; init; }
}

/// <summary>An edge's path and its label.</summary>
internal sealed class FlowchartEdgeDrawing
{
	public required string Id { get; init; }

	/// <summary>The edge's place in the document, which orders the names of its boxes.</summary>
	public int Index { get; init; }

	/// <summary>The start the document gives the edge, before it is moved off a subgraph.</summary>
	public required string Start { get; init; }

	/// <inheritdoc cref="Start"/>
	public required string End { get; init; }

	/// <summary>The path's <c>d</c>, which the ELK output's line jumps rewrite after paint.</summary>
	public required string PathData { get; set; }

	public ShapeBounds PathBounds { get; set; }

	public required string Classes { get; init; }

	public string? MarkerStart { get; init; }

	public string? MarkerEnd { get; init; }

	/// <summary>The copies of markers this edge's stroke colour paints, which <c>addEdgeMarker</c> adds.</summary>
	public IReadOnlyList<ColoredMarker> ColoredMarkers { get; init; } = [];

	/// <summary>The <c>style</c> <c>insertEdge</c> writes on the path in the classic look.</summary>
	public string PathStyle { get; init; } = "";

	/// <summary>The edge's <c>labelStyle</c>, which mermaid.js writes on the label.</summary>
	public string LabelStyles { get; init; } = "";

	/// <summary>The class that keys the path's <see cref="FlowchartLayout.ElementRules"/>, or <c>null</c> when it has none.</summary>
	public string? StyleClass { get; set; }

	/// <summary>The class that keys the label's <see cref="FlowchartLayout.ElementRules"/>, or <c>null</c> when it has none.</summary>
	public string? LabelStyleClass { get; set; }

	public bool Invisible { get; init; }

	public bool Thick { get; init; }

	public FlowchartLabelBox? Label { get; init; }

	/// <summary>The centre of the label, which <see cref="FlowchartLabelSeparation"/> can move.</summary>
	public double LabelX { get; set; }

	/// <inheritdoc cref="LabelX"/>
	public double LabelY { get; set; }

	/// <summary>The labels at the edge's ends, such as a class relation's cardinalities, in <c>insertEdgeLabel</c>'s order.</summary>
	public IReadOnlyList<FlowchartTerminalLabel> Terminals { get; set; } = [];

	/// <summary>
	/// <c>data-points</c>: the points once they meet the node outlines, before the cluster borders cut them, which place
	/// the arrowheads a step badge keeps clear of.
	/// </summary>
	public IReadOnlyList<PathPoint> DataPoints { get; init; } = [];

	/// <summary><c>insertEdge</c>'s <c>lineData</c>, which a step badge is placed along when the path has no length.</summary>
	public IReadOnlyList<PathPoint> LinePoints { get; init; } = [];

	/// <summary>The dot and highlight <c>edgeStepAnimation.ts</c> draws on a step edge, or <c>null</c>.</summary>
	public FlowchartEdgeStep? Step { get; init; }

	/// <summary>The edge's stroke colour or the theme's <c>lineColor</c>, or <c>null</c> when the SVG writer does not take it.</summary>
	public string? StrokePaint { get; init; }

	/// <summary>The edge's step badge, in its <c>g.root</c>'s space, which <see cref="FlowchartStepBadges"/> places.</summary>
	public FlowchartStepBadge? Badge { get; set; }
}

/// <summary>
/// The marks of a step edge: its step, the seconds its dot starts at, moves for and waits before it moves again, the
/// path the dot follows, the colour of the dot and the highlight, or <c>null</c> for <c>currentColor</c>, and whether it
/// gets a badge.
/// </summary>
internal sealed class FlowchartEdgeStep(int step, double begin, double duration, double gap, string motionPath, string? color, bool showNumber)
{
	public int Step { get; } = step;

	public double Begin { get; } = begin;

	public double Duration { get; } = duration;

	public double Gap { get; } = gap;

	public string MotionPath { get; } = motionPath;

	public string? Color { get; } = color;

	public bool ShowNumber { get; } = showNumber;

	/// <summary>The colour of the badge's circle: the edge's colour, or <c>#333333</c>.</summary>
	public required string BadgeFill { get; init; }

	/// <summary>The colour of the badge's number, readable on <see cref="BadgeFill"/>.</summary>
	public required string BadgeText { get; init; }

	/// <summary>The steps of the dot's cycle: the diagram's highest step, which is at least <see cref="Step"/>.</summary>
	public int Count { get; init; }
}

/// <summary>A step badge's centre and step.</summary>
internal sealed class FlowchartStepBadge(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>A label at an edge's end, centred on <see cref="X"/> and <see cref="Y"/>, in the <c>.edgeTerminals</c> font size.</summary>
internal sealed class FlowchartTerminalLabel(FlowchartLabelBox label, double x, double y)
{
	public FlowchartLabelBox Label { get; } = label;

	public double X { get; } = x;

	public double Y { get; } = y;
}
