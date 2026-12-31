using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// A node of mermaid.js's layout data, as <c>FlowDB.getData</c> makes it, and what the dagre renderer adds to it as it
/// measures, lays out and draws it.
/// </summary>
internal sealed class FlowNode
{
	public required string Id { get; init; }

	public bool IsGroup { get; init; }

	public string Label { get; init; } = "";

	public FlowchartLabelType LabelType { get; init; }

	public string? ParentId { get; set; }

	/// <summary>The shape name, which <see cref="NodeShapes.Find"/> resolves.</summary>
	public string Shape { get; init; } = "squareRect";

	/// <summary>A subgraph's own direction.</summary>
	public string? Dir { get; init; }

	public double Padding { get; init; }

	public string DomId { get; init; } = "";

	/// <summary><c>type</c>: a mindmap node's type number, or null for a node of another diagram, where it is undefined.</summary>
	public string? Type { get; init; }

	public string Classes { get; set; } = "";

	/// <summary><c>centerLabel</c>, which a mindmap's nodes set.</summary>
	public bool CenterLabel { get; init; }

	/// <summary><c>cssStyles</c>: the declarations of <c>style</c> statements.</summary>
	public IReadOnlyList<string> CssStyles { get; set; } = [];

	/// <summary><c>cssCompiledStyles</c>: the declarations of the node's <c>classDef</c> classes, as <c>getCompiledStyles</c> joins them.</summary>
	public IReadOnlyList<string> CssCompiledStyles { get; set; } = [];

	/// <summary><c>colorIndex</c>: a subgraph's place in the depth-first order of the subgraphs, which picks its colour slot.</summary>
	public int? ColorIndex { get; init; }

	/// <summary>
	/// <c>link</c>: <c>insertNode</c> wraps a linked node in an <c>a</c>, which takes the node's <c>data-look</c>. STM
	/// writes no <c>a</c>, so a linked node has no <c>data-look</c>.
	/// </summary>
	public string? Link { get; init; }

	public bool IsDummy { get; init; }

	/// <summary>Whether the node is a subgraph's, which <c>FlowDB</c> gives no <c>minWidth</c>.</summary>
	public bool IsSubgraph { get; init; }

	/// <summary><c>metadata.containerType</c>, which agentflow gives a collapsed <c>flow</c>, or null.</summary>
	public string? ContainerType { get; init; }

	/// <summary>
	/// The place the diagram declared the node in among its nodes, or -1 when the diagram's type does not give it or the
	/// place is over <see cref="short.MaxValue"/>. A collapsed subgraph's node has the place of the first node the
	/// subgraph hides, so it is ordered as the open subgraph is. A short keeps the node of every diagram its size.
	/// </summary>
	public short Declared { get; init; } = -1;

	/// <summary><paramref name="place"/> as <see cref="Declared"/> holds it.</summary>
	public static short DeclaredAt(int place) => place <= short.MaxValue ? (short)place : (short)-1;

	/// <summary>
	/// <c>metadata.algorithm</c> of a subgraph's <c>@{ }</c> block, such as <c>elk.box</c>, as
	/// <see cref="FlowchartElk.ContainerAlgorithmOf"/> numbers it, or 0 for none that <c>resolveContainerAlgorithm</c>
	/// knows. A byte keeps the node of every diagram its size.
	/// </summary>
	public byte ContainerAlgorithm { get; init; }

	/// <summary>The source's node, with the icon and image of a <c>@{ }</c> block. Null for a subgraph.</summary>
	public FlowchartNode? Vertex { get; init; }

	// Measured and laid out.

	public double Width { get; set; }

	public double Height { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	/// <summary>
	/// The ELK output step never placed the node, because no node of the ELK graph has its id or a later node of its id
	/// took its place. mermaid.js paints a group's frame and title at <c>NaN</c>, which the browser draws at 0.
	/// </summary>
	public bool Unplaced { get; set; }

	public ShapeGeometry? Geometry { get; set; }

	/// <summary>
	/// The copy of an entity <c>erBox</c> draws under it in the <c>handDrawn</c> look, in the default look and filled with
	/// the theme's <c>background</c>, with the node's labels, or null.
	/// </summary>
	public ShapeGeometry? Background { get; set; }

	/// <summary>The styles that stand for the node's own on <see cref="Background"/>: <c>stroke: none</c> and its fill.</summary>
	public IReadOnlyList<string> BackgroundStyles { get; set; } = [];

	public FlowchartLabelBox? LabelBox { get; set; }

	/// <summary>A subgraph the extractor took out of its graph, whose <see cref="Graph"/> is laid out on its own.</summary>
	public bool ClusterNode { get; init; }

	public FlowGraph? Graph { get; init; }

	/// <summary>The subgraph's node before it was extracted.</summary>
	public FlowNode? ClusterData { get; init; }

	/// <summary><c>node.diff</c>: how far <c>insertCluster</c> widened the frame for its title, less the padding.</summary>
	public double Diff { get; set; }

	public FlowchartDrawing? Drawing { get; set; }

	/// <summary>Whether <c>insertCluster</c> drew the node as a frame, which edges meet as a rectangle.</summary>
	public bool IsFrame { get; set; }

	/// <summary>A state's descriptions, which <c>rectWithTitle</c> draws under its label.</summary>
	public IReadOnlyList<string> Description { get; init; } = [];

	/// <summary>A class's annotation, name, members and methods, which <c>classBox</c> draws, or <c>null</c>.</summary>
	public Class.ClassBoxContent? ClassBox { get; init; }

	/// <summary>An entity's attributes, which <c>erBox</c> draws as rows under its name, or <c>null</c> for any other node.</summary>
	public IReadOnlyList<Er.ErAttribute>? Attributes { get; init; }

	/// <summary>A requirement's or an element's texts, which <c>requirementBox</c> draws, or <c>null</c> for any other node.</summary>
	public Requirement.RequirementBoxContent? RequirementBox { get; init; }

	/// <summary>A use case diagram's actor, use case or JSON table, which <see cref="Usecase.UsecaseShapes"/> draws, or <c>null</c>.</summary>
	public Usecase.UsecaseNodeContent? Usecase { get; init; }

	/// <summary>The font the diagram's styles give the node's label, or <c>null</c> for the theme's.</summary>
	public FlowchartFont? LabelFont { get; init; }

	/// <summary><c>spreadPorts</c>: the ELK input gives the node <c>elk.portAlignment.default</c> <c>CENTER</c>.</summary>
	public bool SpreadPorts { get; init; }

	/// <summary>The labels of a shape that draws more than one, each with the top left corner of its box, or <c>null</c>.</summary>
	public IReadOnlyList<(FlowchartLabelBox Box, double X, double Y)>? Labels { get; set; }

	/// <summary>
	/// The labels of a shape that draws them in groups of the class <c>text</c>, as <c>classBox</c>'s
	/// <c>g.members-group</c>, or <c>null</c>. A node with groups has no <see cref="Labels"/>.
	/// </summary>
	public IReadOnlyList<FlowLabelGroup>? LabelGroups { get; set; }

	public FlowNode Clone() => (FlowNode)MemberwiseClone();
}

/// <summary>
/// A <c>g</c> of a shape's labels with its class, at its translate, and each label's <c>g.label</c> at its offset in the
/// group.
/// </summary>
internal readonly struct FlowLabelGroup(string @class, double x, double y, IReadOnlyList<(FlowchartLabelBox Box, double Y)> labels)
{
	public string Class { get; } = @class;

	public double X { get; } = x;

	public double Y { get; } = y;

	public IReadOnlyList<(FlowchartLabelBox Box, double Y)> Labels { get; } = labels;
}

/// <summary>
/// A step edge of <c>FlowDB.getData</c>: its <c>step</c>, the highest step of the diagram, the seconds of one step from
/// <c>flowchart.stepDuration</c>, and whether <c>flowchart.stepNumbers</c> gives it a badge.
/// </summary>
internal sealed class FlowEdgeStep(int step, int count, double duration, bool showNumber)
{
	public int Step { get; } = step;

	public int Count { get; } = count;

	public double Duration { get; } = duration;

	public bool ShowNumber { get; } = showNumber;
}

/// <summary>An edge of mermaid.js's layout data, and what the dagre renderer adds to it.</summary>
internal sealed class FlowEdge
{
	public required string Id { get; set; }

	public int Index { get; init; }

	public required string Start { get; init; }

	public required string End { get; init; }

	public string Label { get; set; } = "";

	public FlowchartLabelType LabelType { get; init; }

	public double MinLen { get; init; } = 1;

	/// <summary>
	/// <c>labelpos</c>: <c>c</c>, which the db gives every edge, or dagre's default <c>r</c> for an edge without one,
	/// as a class note's is. dagre widens an edge whose label is not centred by the label offset.
	/// </summary>
	public string LabelPos { get; init; } = "c";

	public string ArrowTypeStart { get; set; } = "none";

	public string ArrowTypeEnd { get; set; } = "arrow_point";

	public FlowchartStroke Stroke { get; init; }

	/// <summary>The curve's name. The ELK output sets <c>rounded</c> on a routed edge and <c>linear</c> on a straight one.</summary>
	public string? Curve { get; set; }

	public string Classes { get; init; } = "";

	/// <summary><c>style</c>: the declarations of <c>linkStyle default</c>, then the edge's own <c>linkStyle</c>.</summary>
	public IReadOnlyList<string> Styles { get; init; } = [];

	/// <summary><c>cssCompiledStyles</c>: the declarations of the edge's <c>classDef</c> classes.</summary>
	public IReadOnlyList<string> CssCompiledStyles { get; init; } = [];

	/// <summary>
	/// <c>animatedEdge</c> of <c>insertEdge</c>: <c>animate</c> is true, <c>animation</c> is set, or a class style holds
	/// <c>animation</c>. The neo look draws such an edge without its dash array and margin markers.
	/// </summary>
	public bool Animated { get; init; }

	/// <summary><c>insertEdge</c>'s <c>animationClass</c>: <c>edge-animation-</c> and the edge's <c>animation</c>, or <c>edge-animation-fast</c> for <c>animate</c>.</summary>
	public string? AnimationClass { get; init; }

	/// <summary>The edge's <c>step</c>, with what <c>getData</c> adds to a step edge, or <c>null</c>.</summary>
	public FlowEdgeStep? Step { get; init; }

	/// <summary>Whether the drawing keeps the edge's <c>data-points</c>, which a diagram with step badges places them by.</summary>
	public bool KeepsPoints { get; init; }

	/// <summary><c>pattern</c>: <c>dashed</c> for a state note's edge, or <c>null</c> for the stroke's pattern.</summary>
	public string? Pattern { get; init; }

	/// <summary><c>startLabelLeft</c>, a terminal label by the edge's start.</summary>
	public string? StartLabelLeft { get; init; }

	/// <summary><c>startLabelRight</c>, such as a class relation's first cardinality.</summary>
	public string? StartLabelRight { get; init; }

	/// <summary><c>endLabelLeft</c>, such as a class relation's second cardinality.</summary>
	public string? EndLabelLeft { get; init; }

	/// <summary><c>endLabelRight</c>.</summary>
	public string? EndLabelRight { get; init; }

	// Measured and laid out.

	/// <summary><c>terminalLabelSizes</c>: the box of each terminal label <c>insertEdgeLabel</c> measured, in its order.</summary>
	public IReadOnlyList<(string Key, double Width, double Height)> TerminalLabelSizes { get; set; } = [];

	/// <summary><c>terminalLabelCenters</c>: the centre the ELK output gives each terminal label it placed, by key, in placing order.</summary>
	public OrderedDictionary<string, PathPoint>? TerminalLabelCenters { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public FlowchartLabelBox? LabelBox { get; set; }

	public List<PathPoint>? Points { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public bool HasPosition { get; set; }

	public string? FromCluster { get; set; }

	public string? ToCluster { get; set; }

	/// <summary>The id of the self loop a segment belongs to, and the segment's place in it.</summary>
	public string? SelfLoopId { get; set; }

	public int SelfLoopOrder { get; set; } = -1;

	public FlowEdge? OriginalEdge { get; set; }

	public FlowEdge Clone() => (FlowEdge)MemberwiseClone();
}

/// <summary>A graphlib graph of the dagre renderer, with the settings dagre reads from it.</summary>
internal sealed class FlowGraph
{
	public Layout.Dagre.Graph<FlowNode, FlowEdge> G { get; } = new(directed: true, multigraph: true, compound: true);

	public string RankDir { get; set; } = "TB";

	public double NodeSep { get; set; } = 50;

	public double RankSep { get; set; } = 50;

	public double MarginX { get; set; } = 8;

	public double MarginY { get; set; } = 8;
}

/// <summary><c>FlowDB.getData</c> in <c>diagrams/flowchart/flowDb.ts</c>: the nodes and edges the layout gets.</summary>
internal static class FlowchartData
{
	/// <param name="padding"><c>flowchart.padding</c>, or 8 when it is 0.</param>
	/// <param name="defaultCurve"><c>flowchart.curve</c>.</param>
	/// <param name="stepDuration"><c>flowchart.stepDuration</c>, which <c>getStepDuration</c> reads as 1 when it is not a positive number.</param>
	/// <param name="stepNumbers"><c>flowchart.stepNumbers</c>.</param>
	/// <param name="closed">The ids of the subgraphs drawn collapsed, as <see cref="FlowchartCollapse.Closed"/> gives them, or null for those the source collapses.</param>
	public static (List<FlowNode> Nodes, List<FlowEdge> Edges) Get(
		FlowchartDocument document,
		double padding,
		string? defaultCurve,
		double? stepDuration = null,
		bool stepNumbers = false,
		HashSet<string>? closed = null)
	{
		var subgraphs = document.Subgraphs;
		var lookup = new Dictionary<string, FlowchartSubgraph>(StringComparer.Ordinal);
		foreach (var subgraph in subgraphs)
		{
			lookup[subgraph.Id] = subgraph;
		}

		var subgraphParent = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in subgraphs)
		{
			foreach (var child in subgraph.Nodes)
			{
				if (lookup.ContainsKey(child))
				{
					subgraphParent[child] = subgraph.Id;
				}
			}
		}

		bool IsCollapsed(string id) => closed is not null
			? closed.Contains(id)
			: lookup.TryGetValue(id, out var s) && s.Metadata is { Kind: MermaidValueKind.Mapping } metadata
				&& metadata.Entries.TryGetValue("view", out var view) && view is { Kind: MermaidValueKind.String, String: "collapsed" };

		string? OutermostCollapsed(string id)
		{
			string? result = null;
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (string? current = id; current is not null && seen.Add(current); current = subgraphParent.GetValueOrDefault(current))
			{
				if (IsCollapsed(current))
				{
					result = current;
				}
			}

			return result;
		}

		var hidden = new HashSet<string>(StringComparer.Ordinal);
		var collapsedAncestor = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in subgraphs)
		{
			if (OutermostCollapsed(subgraph.Id) is not { } ancestor)
			{
				continue;
			}

			if (subgraph.Id != ancestor)
			{
				_ = hidden.Add(subgraph.Id);
				collapsedAncestor[subgraph.Id] = ancestor;
			}

			foreach (var child in subgraph.Nodes)
			{
				if (child != ancestor)
				{
					_ = hidden.Add(child);
					collapsedAncestor[child] = ancestor;
				}
			}
		}

		// declarationIndex: the subgraphs numbered depth first from each top-level one, in the order of the list.
		var childrenOf = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var subgraph in subgraphs)
		{
			if (subgraphParent.TryGetValue(subgraph.Id, out var parent))
			{
				if (!childrenOf.TryGetValue(parent, out var children))
				{
					childrenOf[parent] = children = [];
				}

				children.Add(subgraph.Id);
			}
		}

		var declarationIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		void Walk(string id)
		{
			if (!declarationIndex.TryAdd(id, declarationIndex.Count))
			{
				return;
			}

			foreach (var child in childrenOf.GetValueOrDefault(id) ?? [])
			{
				Walk(child);
			}
		}

		foreach (var subgraph in subgraphs)
		{
			if (!subgraphParent.ContainsKey(subgraph.Id))
			{
				Walk(subgraph.Id);
			}
		}

		var classes = new Dictionary<string, FlowchartClass>(StringComparer.Ordinal);
		foreach (var cls in document.Classes)
		{
			classes[cls.Id] = cls;
		}

		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		var groups = new HashSet<string>(StringComparer.Ordinal);
		for (var i = subgraphs.Count - 1; i >= 0; i--)
		{
			var subgraph = subgraphs[i];
			if (hidden.Contains(subgraph.Id))
			{
				continue;
			}

			if (subgraph.Nodes.Count > 0)
			{
				_ = groups.Add(subgraph.Id);
			}

			foreach (var id in subgraph.Nodes)
			{
				parents[id] = subgraph.Id;
			}
		}

		// The place of the first node each collapsed subgraph hides, made only for a diagram with one.
		Dictionary<string, int>? firstHidden = null;
		for (var i = 0; i < document.Nodes.Count && collapsedAncestor.Count > 0; i++)
		{
			if (collapsedAncestor.TryGetValue(document.Nodes[i].Id, out var ancestor))
			{
				firstHidden ??= new Dictionary<string, int>(StringComparer.Ordinal);
				_ = firstHidden.TryAdd(ancestor, i);
			}
		}

		var nodes = new List<FlowNode>();
		var ids = new HashSet<string>(StringComparer.Ordinal);
		for (var i = subgraphs.Count - 1; i >= 0; i--)
		{
			var subgraph = subgraphs[i];
			if (hidden.Contains(subgraph.Id))
			{
				continue;
			}

			var collapsed = IsCollapsed(subgraph.Id);
			_ = ids.Add(subgraph.Id);
			nodes.Add(new FlowNode
			{
				Id = subgraph.Id,
				Label = FlowchartLabels.SubgraphTitle(subgraph.Title),
				LabelType = subgraph.LabelType,
				ParentId = parents.GetValueOrDefault(subgraph.Id),
				Padding = 8,
				Classes = string.Join(' ', subgraph.Classes),
				CssCompiledStyles = CompiledStyles(classes, subgraph.Classes),
				ColorIndex = declarationIndex.TryGetValue(subgraph.Id, out var colorIndex) ? colorIndex : null,
				Shape = collapsed ? "collapsedGroup" : "rect",
				Dir = subgraph.Direction,
				IsGroup = !collapsed,
				IsSubgraph = true,
				DomId = subgraph.Id,
				ContainerAlgorithm = collapsed ? (byte)0 : FlowchartElk.ContainerAlgorithmOf(MetadataString(subgraph.Metadata, "algorithm")),
				Declared = collapsed && firstHidden is not null && firstHidden.TryGetValue(subgraph.Id, out var first) ? FlowNode.DeclaredAt(first) : (short)-1,
			});
		}

		for (var i = 0; i < document.Nodes.Count; i++)
		{
			var vertex = document.Nodes[i];
			if (hidden.Contains(vertex.Id))
			{
				continue;
			}

			if (!ids.Add(vertex.Id))
			{
				// addNodeFromVertex: a vertex with a subgraph's id gives the subgraph's node its styles and classes.
				var existing = nodes.Find(n => n.Id == vertex.Id)!;
				existing.CssStyles = vertex.Styles;
				existing.CssCompiledStyles = CompiledStyles(classes, vertex.Classes);
				existing.Classes = string.Join(' ', vertex.Classes);
				continue;
			}

			nodes.Add(new FlowNode
			{
				Id = vertex.Id,
				Label = FlowchartLabels.Sanitized(vertex.Label),
				LabelType = vertex.LabelType,
				ParentId = parents.GetValueOrDefault(vertex.Id),
				Padding = padding,
				Classes = "default " + string.Join(' ', vertex.Classes),
				CssStyles = vertex.Styles,
				CssCompiledStyles = CompiledStyles(classes, ["default", "node", .. vertex.Classes]),
				Declared = FlowNode.DeclaredAt(i),
				Shape = FlowchartShapes.Drawn(vertex),
				Vertex = vertex,
				IsGroup = groups.Contains(vertex.Id),
				DomId = "flowchart-" + vertex.Id + "-" + i.ToString(System.Globalization.CultureInfo.InvariantCulture),
			});
		}

		var edges = new List<FlowEdge>();
		var stepCount = 0;
		foreach (var raw in document.Edges)
		{
			stepCount = Math.Max(stepCount, raw.Step ?? 0);
		}

		var duration = stepDuration is { } seconds && double.IsFinite(seconds) && seconds > 0 ? seconds : 1;
		for (var index = 0; index < document.Edges.Count; index++)
		{
			var raw = document.Edges[index];
			var start = collapsedAncestor.GetValueOrDefault(raw.Start) ?? raw.Start;
			var end = collapsedAncestor.GetValueOrDefault(raw.End) ?? raw.End;
			if (start == end && (collapsedAncestor.ContainsKey(raw.Start) || collapsedAncestor.ContainsKey(raw.End)))
			{
				continue;
			}

			var (arrowStart, arrowEnd) = raw.Type switch
			{
				FlowchartEdgeType.Circle => ("none", "arrow_circle"),
				FlowchartEdgeType.Cross => ("none", "arrow_cross"),
				FlowchartEdgeType.DoublePoint => ("arrow_point", "arrow_point"),
				FlowchartEdgeType.DoubleCircle => ("arrow_circle", "arrow_circle"),
				FlowchartEdgeType.DoubleCross => ("arrow_cross", "arrow_cross"),
				_ => ("none", "arrow_point"),
			};
			if (raw.Stroke == FlowchartStroke.Invisible || raw.Type == FlowchartEdgeType.Open)
			{
				(arrowStart, arrowEnd) = ("none", "none");
			}

			var compiled = CompiledStyles(classes, raw.Classes);
			edges.Add(new FlowEdge
			{
				// getEdgeId returns the parser's id, so a redirected edge keeps the id of its original ends.
				Id = raw.Id,
				Index = index,
				Start = start,
				End = end,
				Label = FlowchartLabels.Sanitized(raw.Label),
				LabelType = raw.LabelType,
				MinLen = raw.Length ?? 1,
				ArrowTypeStart = arrowStart,
				ArrowTypeEnd = arrowEnd,
				Stroke = raw.Stroke,
				Curve = raw.Interpolate ?? document.DefaultInterpolate ?? defaultCurve,
				Classes = raw.Stroke == FlowchartStroke.Invisible ? "" : "edge-thickness-normal edge-pattern-solid flowchart-link",
				Styles = [.. document.DefaultEdgeStyles ?? [], .. raw.Styles ?? []],
				CssCompiledStyles = compiled,
				Animated = (raw.Animate ?? false) || raw.Animation is not null || compiled.Exists(s => s.Contains("animation", StringComparison.Ordinal)),
				AnimationClass = raw.Animation is { } animation ? "edge-animation-" + animation : (raw.Animate ?? false) ? "edge-animation-fast" : null,
				Step = raw.Step is { } step ? new FlowEdgeStep(step, stepCount, duration, stepNumbers) : null,
				KeepsPoints = stepNumbers && stepCount > 0,
			});
		}

		return (nodes, edges);
	}

	/// <summary>The value of <paramref name="key"/> in a <c>@{ }</c> block's metadata when it is a string, or null.</summary>
	private static string? MetadataString(MermaidValue? metadata, string key) =>
		metadata is { Kind: MermaidValueKind.Mapping } mapping && mapping.Entries.TryGetValue(key, out var value) && value is { Kind: MermaidValueKind.String }
			? value.String
			: null;

	/// <summary><c>getCompiledStyles</c>: the styles, then the text styles, of each class that is defined, trimmed.</summary>
	private static List<string> CompiledStyles(Dictionary<string, FlowchartClass> classes, IReadOnlyList<string> names)
	{
		var compiled = new List<string>();
		foreach (var name in names)
		{
			if (classes.TryGetValue(name, out var cls))
			{
				foreach (var style in cls.Styles)
				{
					compiled.Add(style.Trim());
				}

				foreach (var style in cls.TextStyles)
				{
					compiled.Add(style.Trim());
				}
			}
		}

		return compiled;
	}
}
