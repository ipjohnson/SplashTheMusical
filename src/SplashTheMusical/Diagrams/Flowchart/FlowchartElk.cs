// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/render.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/subgraphFeedbackEdges.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/nestedEdgeOrder.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/elk/find-common-ancestor.ts
// Upstream: packages/mermaid/src/rendering-util/layout-algorithms/common/index.ts
// Upstream: packages/mermaid/src/rendering-util/createGraph.ts
using System.Globalization;
using SplashTheMusical.Config;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>A node of the graph mermaid.js gives ELK: a leaf with its size, or a container with its children.</summary>
internal sealed class ElkGraphNode
{
	public required string Id { get; init; }

	/// <summary>The id of the parent in the graph, or null for the root.</summary>
	public string? Parent { get; init; }

	/// <summary>The layout data's node, or null for the root.</summary>
	public FlowNode? Node { get; init; }

	public double? Width { get; set; }

	public double? Height { get; set; }

	/// <summary><c>layoutOptions</c> in key order. A null value is a key mermaid.js set to <c>undefined</c>, which ELK never sees.</summary>
	public OrderedDictionary<string, string?>? LayoutOptions { get; set; }

	public List<ElkGraphLabel> Labels { get; } = [];

	/// <summary>The children, or null for a leaf.</summary>
	public List<ElkGraphNode>? Children { get; set; }

	/// <summary>The node of the graph <see cref="FlowchartElk.EngineGraph"/> last built for an ELK engine, which holds its layout.</summary>
	public Layout.Elk.ElkNode? Engine { get; set; }
}

/// <summary>An edge of the graph mermaid.js gives ELK. Every edge is held by the root.</summary>
internal sealed class ElkGraphEdge
{
	public required FlowEdge Edge { get; init; }

	public string Id => Edge.Id;

	public required string Source { get; set; }

	public required string Target { get; set; }

	public List<ElkGraphLabel> Labels { get; } = [];

	/// <summary><c>layoutReversed</c>: <c>reverseSubgraphFeedbackEdges</c> swapped the ends, which the output step swaps back.</summary>
	public bool LayoutReversed { get; set; }

	/// <summary>The edge's place in the diagram's edges, which is the order the author wrote it in.</summary>
	public int Declared { get; init; }
}

internal sealed class ElkGraphLabel(string text, double width, double height, IReadOnlyList<KeyValuePair<string, string>> layoutOptions,
	string? terminal = null)
{
	public string Text { get; } = text;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public IReadOnlyList<KeyValuePair<string, string>> LayoutOptions { get; } = layoutOptions;

	/// <summary>The terminal label's key, <c>startLeft</c>, <c>startRight</c>, <c>endLeft</c> or <c>endRight</c>, or null for the centre label.</summary>
	public string? Terminal { get; } = terminal;
}

/// <summary>The graph <c>buildElkGraphFromLayoutData</c> builds, with its <c>nodeDb</c>.</summary>
internal sealed class ElkGraph
{
	public required ElkGraphNode Root { get; init; }

	public List<ElkGraphEdge> Edges { get; set; } = [];

	/// <summary><c>nodeDb</c>: every node of the graph but the root, by id.</summary>
	public Dictionary<string, ElkGraphNode> Nodes { get; } = new(StringComparer.Ordinal);

	/// <summary>The ids made for the nodes whose id an earlier node of the tree has, or null when no id repeats.</summary>
	public Dictionary<ElkGraphNode, string>? MadeEngineIds { get; set; }

	/// <summary><c>parentLookupDb.parentById</c>: the group of each node a group holds.</summary>
	public Dictionary<string, string> ParentById { get; } = new(StringComparer.Ordinal);

	/// <summary><c>data4Layout.nodes</c>: the measured layout nodes, in the layout data's order, which the output step places.</summary>
	public IReadOnlyList<FlowNode> LayoutNodes { get; init; } = [];

	/// <summary><c>data4Layout.edges</c>: the measured layout edges, in the layout data's order, which the output step routes.</summary>
	public IReadOnlyList<FlowEdge> LayoutEdges { get; init; } = [];

	/// <summary>
	/// The node's id in the graph and result of the ELK engine: its <see cref="ElkGraphNode.Id"/>, or the id made for it
	/// when an earlier node of the tree has that id. ELK lays out a namespace and a class of one id as two nodes, where
	/// the engine wants an id each.
	/// </summary>
	public string EngineId(ElkGraphNode node) => MadeEngineIds is { } made && made.TryGetValue(node, out var id) ? id : node.Id;
}

/// <summary>
/// mermaid.js 12.3.0's ELK renderer for the types that draw with flowchart's renderer: the measuring of
/// <c>defaultMeasureLayout</c> with <c>unwrapGroupLabels</c>, and <c>buildElkGraphFromLayoutData</c>, which builds the
/// graph mermaid.js gives ELK from the layout data. <see cref="Draw"/> is the output side, which places what ELK
/// returned and paints it.
/// </summary>
internal sealed partial class FlowchartElk
{
	private const string RootId = "root";

	/// <summary><c>PORTS_SURROUNDING</c>: a margin of 12 at the ends of every side.</summary>
	private const string PortsSurrounding = "[top=12,left=12,bottom=12,right=12]";

	/// <summary><c>SUBGRAPH_PADDING</c> as an ELK padding.</summary>
	private const string SubgraphPadding = "[top=24,left=24,bottom=24,right=24]";

	/// <summary><c>CONTAINER_PADDING</c>: the padding of a container that runs its own algorithm.</summary>
	private const double ContainerPadding = 15;

	/// <summary><c>RECTPACKING_CONTAINER_PADDING</c>: the padding of a container that runs <c>elk.rectpacking</c>.</summary>
	private const double RectpackingContainerPadding = 10;

	/// <summary><c>CONTAINER_ALGORITHMS</c>: the ELK algorithms a container may select through <c>@{ algorithm: … }</c>.</summary>
	internal static readonly string[] ContainerAlgorithms = BuildContainerAlgorithms();

	private static string[] BuildContainerAlgorithms() =>
		["elk.layered", "elk.box", "elk.rectpacking", "elk.stress", "elk.force", "elk.mrtree", "elk.radial", "elk.sporeOverlap"];

	/// <summary><c>RECTPACKING_OPTIONS</c>, in their order.</summary>
	private static readonly KeyValuePair<string, string>[] RectpackingOptions = BuildRectpackingOptions();

	private static KeyValuePair<string, string>[] BuildRectpackingOptions() =>
	[
		new("spacing.baseValue", "15"),
		new("spacing.nodeNode", "15"),
		new("elk.aspectRatio", "1.6"),
		new("elk.expandNodes", "true"),
		new("elk.rectpacking.trybox", "true"),
		new("elk.rectpacking.packing.compaction.rowHeightReevaluation", "true"),
		new("elk.rectpacking.packing.compaction.iterations", "10"),
		new("elk.rectpacking.whiteSpaceElimination.strategy", "EQUAL_BETWEEN_STRUCTURES"),
		new("elk.rectpacking.widthApproximation.strategy", "SCANLINE"),
	];

	/// <summary>
	/// <c>CONTAINER_ALGORITHM_OVERRIDES</c>: the options <see cref="SubgraphOptions"/> sets because a container asked for
	/// an algorithm of its own, which <c>clearContainerAlgorithmOptions</c> removes.
	/// </summary>
	private static readonly string[] ContainerAlgorithmOverrides = AlgorithmOverrides(
		"nodeSize.constraints", "nodeSize.minimum", "elk.algorithm", "elk.aspectRatio", "elk.contentAlignment", "elk.expandNodes", "elk.padding");

	/// <summary>The width and height <c>configureSubgraphNodes</c> gives the label of a node without <c>labelData</c>.</summary>
	private const double UnmeasuredLabelSize = 50;

	private static string[] AlgorithmOverrides(params string[] options)
	{
		var overrides = new string[options.Length + RectpackingOptions.Length];
		options.CopyTo(overrides, 0);
		for (var i = 0; i < RectpackingOptions.Length; i++)
		{
			overrides[options.Length + i] = RectpackingOptions[i].Key;
		}

		return overrides;
	}

	/// <summary><c>TERMINAL_LABEL_MARKER_CLEARANCE</c>: half the width of the relation markers.</summary>
	private const double TerminalLabelMarkerClearance = 6;

	/// <summary>The font size of the <c>.edgeTerminals</c> rule, which a terminal label is measured in.</summary>
	internal const double TerminalFontSize = 11;

	private static KeyValuePair<string, string>[] CenterLabelOptions => ElkOptions.CenterLabel;

	private static KeyValuePair<string, string>[] TailLabelOptions => ElkOptions.TailLabel;

	private static KeyValuePair<string, string>[] HeadLabelOptions => ElkOptions.HeadLabel;

	private readonly FlowchartMeasure _measure;

	public FlowchartElk(FlowchartMeasure measure) => _measure = measure;

	/// <summary><c>ELK_PRESETS</c>.</summary>
	internal sealed class Preset(string layering, string placement, string containerPlacement, string alignment, string cycleBreaking)
	{
		public string Layering { get; } = layering;

		public string Placement { get; } = placement;

		public string ContainerPlacement { get; } = containerPlacement;

		public string Alignment { get; } = alignment;

		public string CycleBreaking { get; } = cycleBreaking;

		public static Preset Default { get; } = new("NETWORK_SIMPLEX", "BRANDES_KOEPF", "BRANDES_KOEPF", "BALANCED", "DEPTH_FIRST");
	}

	internal static Preset DefaultPreset => Preset.Default;

	/// <summary><c>resolveElkPreset</c>: the named preset, or <c>default</c> for an unknown name.</summary>
	internal static Preset ResolvePreset(string? name) => name switch
	{
		"legacy" => new("NETWORK_SIMPLEX", "BRANDES_KOEPF", "BRANDES_KOEPF", "NONE", "GREEDY"),
		"modelOrder" => new("NETWORK_SIMPLEX", "NETWORK_SIMPLEX", "BRANDES_KOEPF", "NONE", "GREEDY_MODEL_ORDER"),
		"depthFirst" => new("NETWORK_SIMPLEX", "NETWORK_SIMPLEX", "BRANDES_KOEPF", "NONE", "DEPTH_FIRST"),
		_ => DefaultPreset,
	};

	/// <summary>
	/// The ELK algorithm of a <c>layout</c> name, as <c>render.ts</c> registers the layouts: <c>elk</c> is
	/// <c>elk.layered</c>, and the names of <c>ELK_ALGORITHMS</c> are their own algorithm.
	/// </summary>
	public static string Algorithm(string? layout) => layout switch
	{
		"elk.stress" or "elk.force" or "elk.mrtree" or "elk.sporeOverlap" or "elk.box" or "elk.rectpacking" => layout,
		_ => "elk.layered",
	};

	/// <summary>
	/// Measures the nodes and edges as <c>createGraphWithElements</c> does, with group labels unwrapped, and builds the
	/// graph mermaid.js gives ELK.
	/// </summary>
	/// <param name="direction">The layout data's <c>direction</c>, such as <c>TB</c>.</param>
	/// <param name="algorithm">The ELK algorithm, or null for the one of the config's <c>layout</c>.</param>
	public ElkGraph Input(IReadOnlyList<FlowNode> layoutNodes, IReadOnlyList<FlowEdge> layoutEdges, string direction, MermaidConfig config, string? algorithm = null)
	{
		var nodes = new List<FlowNode>(layoutNodes.Count);
		foreach (var node in layoutNodes)
		{
			nodes.Add(node.Clone());
		}

		var edges = new List<FlowEdge>(layoutEdges.Count);
		foreach (var edge in layoutEdges)
		{
			edges.Add(edge.Clone());
		}

		// applyElkEdgeRenderData, before the measuring. createText decodes the db's placeholders and entities, so the
		// label is measured from the source's text, and ELK gets the db's text.
		var texts = new Dictionary<FlowEdge, string>(ReferenceEqualityComparer.Instance);
		foreach (var edge in edges)
		{
			texts[edge] = EdgeLabelText(edge.Label);
			edge.Label = LineBreaksToLineFeeds(edge.Label);
		}

		Measure(nodes, edges, direction);
		return Build(nodes, edges, texts, direction, config, algorithm ?? Algorithm(config.Layout));
	}

	// createGraphWithElements

	private void Measure(List<FlowNode> nodes, List<FlowEdge> edges, string direction)
	{
		var byId = new Dictionary<string, FlowNode>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			byId.TryAdd(node.Id, node);
		}

		_measure.HandDrawn?.BeginQueue();
		foreach (var node in nodes)
		{
			if (node.IsGroup)
			{
				// measureGroupLabel, unwrapped unless the label is Markdown.
				node.LabelBox = node.Label.Length == 0
					? null
					: _measure.Text(
						node.Label,
						node.LabelType,
						node.LabelType == FlowchartLabelType.Markdown ? _measure.WrappingWidth : double.PositiveInfinity,
						_measure.NodeHtmlLabels);
			}
			else
			{
				_measure.Node(node, NodeDirection(node, byId, direction));
			}
		}

		_measure.HandDrawn?.DrawQueued();

		foreach (var edge in edges)
		{
			if (!HasEdgeLabel(edge))
			{
				continue;
			}

			_measure.Edge(edge);
			var sizes = new List<(string Key, double Width, double Height)>();
			foreach (var (key, text) in TerminalLabels(edge))
			{
				var size = TerminalSize(text);
				sizes.Add((key, size.Width, size.Height));
			}

			edge.TerminalLabelSizes = sizes;
		}
	}

	/// <summary>
	/// The text mermaid.js's db holds for a label: <c>encodeEntities</c> turns <c>#name;</c> into a placeholder before the
	/// parse, and <c>sanitizeText</c> writes the label through DOMPurify, which writes each line break as <c>&lt;br&gt;</c>
	/// and a <c>&lt;</c> outside a tag as <c>&amp;lt;</c>.
	/// </summary>
	internal static string LabelText(string text)
	{
		if (text.Length == 0 || (text.IndexOfAny(['#', '<']) < 0))
		{
			return text;
		}

		var output = new System.Text.StringBuilder(text.Length + 8);
		var i = 0;
		while (i < text.Length)
		{
			var c = text[i];
			if (c == '#' && Entity(text, i) is { } end)
			{
				var inner = text.AsSpan(i + 1, end - i - 1);
				output.Append(inner.ContainsAnyExcept("0123456789") ? "ﬂ°" : "ﬂ°°").Append(inner).Append("¶ß");
				i = end + 1;
			}
			else if (c == '<' && LineBreak(text, i) is { } breakEnd)
			{
				output.Append("<br>");
				i = breakEnd;
			}
			else if (c == '<' && i + 1 < text.Length && (char.IsAsciiLetter(text[i + 1]) || text[i + 1] is '/' or '!' or '?') && text.IndexOf('>', i + 1) is var close and > 0)
			{
				output.Append(text, i, close + 1 - i);
				i = close + 1;
			}
			else if (c == '<')
			{
				output.Append("&lt;");
				i++;
			}
			else
			{
				output.Append(c);
				i++;
			}
		}

		return output.ToString();
	}

	/// <summary>
	/// An edge label's text as <c>buildEdgeData</c> gives it: the db's text with each line break of
	/// <c>lineBreakRegex</c> as a line feed.
	/// </summary>
	internal static string EdgeLabelText(string text) => LineBreaksToLineFeeds(LabelText(text));

	/// <summary><c>label.replace(lineBreakRegex, '\n')</c>.</summary>
	internal static string LineBreaksToLineFeeds(string text)
	{
		if (!text.Contains('<', StringComparison.Ordinal))
		{
			return text;
		}

		var output = new System.Text.StringBuilder(text.Length);
		var i = 0;
		while (i < text.Length)
		{
			if (text[i] == '<' && LineBreak(text, i) is { } end)
			{
				output.Append('\n');
				i = end;
			}
			else
			{
				output.Append(text[i]);
				i++;
			}
		}

		return output.ToString();
	}

	/// <summary>The index of the <c>;</c> that ends <c>#\w+;</c> at <paramref name="start"/>, or null.</summary>
	private static int? Entity(string text, int start)
	{
		var i = start + 1;
		while (i < text.Length && (char.IsAsciiLetterOrDigit(text[i]) || text[i] == '_'))
		{
			i++;
		}

		return i > start + 1 && i < text.Length && text[i] == ';' ? i : null;
	}

	/// <summary>The index after <c>&lt;/?br\s*/?&gt;</c> at <paramref name="start"/>, case-insensitive, or null.</summary>
	private static int? LineBreak(string text, int start)
	{
		var i = start + 1;
		if (i < text.Length && text[i] == '/')
		{
			i++;
		}

		if (i + 1 >= text.Length || char.ToLowerInvariant(text[i]) != 'b' || char.ToLowerInvariant(text[i + 1]) != 'r')
		{
			return null;
		}

		i += 2;
		while (i < text.Length && char.IsWhiteSpace(text[i]))
		{
			i++;
		}

		if (i < text.Length && text[i] == '/')
		{
			i++;
		}

		return i < text.Length && text[i] == '>' ? i + 1 : null;
	}

	/// <summary><c>hasEdgeLabel</c>.</summary>
	private static bool HasEdgeLabel(FlowEdge edge) =>
		edge.Label.Length > 0 || !string.IsNullOrEmpty(edge.StartLabelLeft) || !string.IsNullOrEmpty(edge.StartLabelRight)
		|| !string.IsNullOrEmpty(edge.EndLabelLeft) || !string.IsNullOrEmpty(edge.EndLabelRight);

	/// <summary>The terminal labels <c>insertEdgeLabel</c> draws, in its order.</summary>
	private static List<(string Key, string Text)> TerminalLabels(FlowEdge edge)
	{
		var labels = new List<(string Key, string Text)>();
		if (!string.IsNullOrEmpty(edge.StartLabelLeft))
		{
			labels.Add(("startLeft", edge.StartLabelLeft));
		}

		if (!string.IsNullOrEmpty(edge.StartLabelRight))
		{
			labels.Add(("startRight", edge.StartLabelRight));
		}

		if (!string.IsNullOrEmpty(edge.EndLabelLeft))
		{
			labels.Add(("endLeft", edge.EndLabelLeft));
		}

		if (!string.IsNullOrEmpty(edge.EndLabelRight))
		{
			labels.Add(("endRight", edge.EndLabelRight));
		}

		return labels;
	}

	/// <summary><c>createLabel</c>'s box of a terminal label, in the <c>.edgeTerminals</c> font size.</summary>
	private (double Width, double Height) TerminalSize(string text)
	{
		var font = new FlowchartFont(_measure.Font.Measurer, _measure.Font.Family, TerminalFontSize) { Checkpoint = _measure.Font.Checkpoint };
		var html = _measure.EdgeHtmlLabels;
		var box = html
			? FlowchartLabelText.Measure(FlowchartLabelText.Lines(text, FlowchartLabelType.String, true, _measure.MarkdownAutoWrap), font, double.PositiveInfinity, 0, true)
			: FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(text, FlowchartLabelType.String), font, double.PositiveInfinity, 0, false);
		return (box.Width, box.Height);
	}

	/// <summary><c>resolveNodeDir</c>: the <c>dir</c> of the nearest group that sets one, or the diagram's direction.</summary>
	private static string NodeDirection(FlowNode node, Dictionary<string, FlowNode> byId, string direction)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		for (var current = node; current is not null;)
		{
			if (!string.IsNullOrEmpty(current.Dir))
			{
				return current.Dir;
			}

			if (string.IsNullOrEmpty(current.ParentId) || !seen.Add(current.ParentId))
			{
				break;
			}

			current = byId.GetValueOrDefault(current.ParentId);
		}

		return direction;
	}

	// buildElkGraphFromLayoutData

	/// <param name="texts">The text ELK gets for each edge's label.</param>
	private static ElkGraph Build(List<FlowNode> nodes, List<FlowEdge> edges, Dictionary<FlowEdge, string> texts, string direction, MermaidConfig config, string algorithm)
	{
		var elk = config.Elk;
		var graph = new ElkGraph { Root = CreateRoot(elk, algorithm), LayoutNodes = nodes, LayoutEdges = edges };
		graph.Root.LayoutOptions!["elk.direction"] = ElkDirection(direction);
		AddSubGraphs(nodes, graph);
		AddVertices(nodes, graph.Root, graph, null);
		AddEdges(edges, texts, graph, algorithm);
		ConfigureSubgraphNodes(nodes, graph, elk, algorithm);
		ConfigureCrossHierarchyEdges(graph);
		if (elk.OrientFeedbackEdges ?? true)
		{
			ReverseSubgraphFeedbackEdges(graph);
		}

		OrderEdgesByNesting(graph);
		if (elk.KeepEntryNodeOnTop ?? false)
		{
			ApplyCyclicEntryConstraint(nodes, edges, graph);
		}

		return graph;
	}

	/// <summary><c>dir2ElkDirection</c>.</summary>
	public static string ElkDirection(string? direction) => direction switch
	{
		"LR" => "RIGHT",
		"RL" => "LEFT",
		"BT" => "UP",
		_ => "DOWN",
	};

	/// <summary><c>createRootElkGraph</c>, without the rectpacking options, which the graphs STM lays out do not ask for.</summary>
	private static ElkGraphNode CreateRoot(ElkConfig elk, string algorithm)
	{
		var preset = ResolvePreset(elk.Preset);
		var options = new OrderedDictionary<string, string?>(StringComparer.Ordinal)
		{
			["elk.hierarchyHandling"] = "INCLUDE_CHILDREN",
			["elk.algorithm"] = algorithm,
			["elk.layered.nodePlacement.strategy"] = elk.NodePlacementStrategy ?? preset.Placement,
			["elk.layered.nodePlacement.bk.fixedAlignment"] = elk.NodePlacementAlignment ?? preset.Alignment,
			["elk.layered.mergeEdges"] = Bool(elk.MergeEdges),
			["elk.direction"] = "DOWN",
			["spacing.baseValue"] = "40",
			["elk.layered.crossingMinimization.forceNodeModelOrder"] = Bool(elk.ForceNodeModelOrder),
			["elk.layered.considerModelOrder.strategy"] = elk.ConsiderModelOrder,
			["elk.layered.unnecessaryBendpoints"] = "true",
			["elk.layered.cycleBreaking.strategy"] = elk.CycleBreakingStrategy ?? preset.CycleBreaking,
			["elk.layered.layering.strategy"] = elk.LayeringStrategy ?? preset.Layering,
			["elk.layered.layering.coffmanGraham.layerBound"] = elk.LayeringLayerBound is { } bound ? JsNumber.ToString(bound) : null,
			["elk.layered.wrapping.multiEdge.improveCuts"] = "true",
			["elk.layered.wrapping.multiEdge.improveWrappedEdges"] = "true",
			["elk.layered.edgeRouting.selfLoopDistribution"] = "EQUALLY",
			["elk.layered.mergeHierarchyEdges"] = "true",
			["elk.spacing.portsSurrounding"] = PortsSurrounding,
		};
		return new ElkGraphNode { Id = RootId, LayoutOptions = options, Children = [] };
	}

	private static string? Bool(bool? value) => value is { } b ? (b ? "true" : "false") : null;

	private static string? ParentOf(FlowNode node) => string.IsNullOrEmpty(node.ParentId) ? null : node.ParentId;

	/// <summary><c>addSubGraphs</c>: the parent of each node a group holds.</summary>
	private static void AddSubGraphs(List<FlowNode> nodes, ElkGraph graph)
	{
		foreach (var subgraph in nodes)
		{
			if (!subgraph.IsGroup)
			{
				continue;
			}

			foreach (var node in nodes)
			{
				if (ParentOf(node) == subgraph.Id)
				{
					graph.ParentById[node.Id] = subgraph.Id;
				}
			}
		}
	}

	/// <summary>
	/// <c>addVertices</c> and <c>addVertex</c>: the nodes whose parent is <paramref name="parentId"/>, each with its
	/// children. A group's children are the nodes whose parent has its id, so a class in the namespace of its own id is
	/// the namespace's child, and <c>nodeDb</c> keeps the class.
	/// </summary>
	private static void AddVertices(List<FlowNode> nodes, ElkGraphNode parent, ElkGraph graph, string? parentId)
	{
		foreach (var node in nodes)
		{
			if (ParentOf(node) != parentId)
			{
				continue;
			}

			var child = new ElkGraphNode
			{
				Id = node.Id,
				Parent = parent.Id,
				Node = node,
				Width = node.IsGroup ? null : node.Width,
				Height = node.IsGroup ? null : node.Height,
				Children = node.IsGroup ? [] : null,
				LayoutOptions = !node.IsGroup && node.SpreadPorts
					? new(StringComparer.Ordinal) { ["elk.portAlignment.default"] = "CENTER" }
					: null,
			};
			parent.Children!.Add(child);
			if (graph.Nodes.ContainsKey(node.Id))
			{
				MakeEngineId(child, nodes, graph);
			}

			graph.Nodes[node.Id] = child;
			if (node.IsGroup)
			{
				AddVertices(nodes, child, graph, node.Id);
			}
		}
	}

	/// <summary>
	/// Gives <paramref name="child"/>, whose id a node added before has, the engine id <c>id#2</c>, <c>id#3</c> or on,
	/// past the layout nodes' ids and the ids made before.
	/// </summary>
	private static void MakeEngineId(ElkGraphNode child, List<FlowNode> nodes, ElkGraph graph)
	{
		var made = graph.MadeEngineIds ??= new(ReferenceEqualityComparer.Instance);
		for (var n = 2; ; n++)
		{
			var candidate = child.Id + "#" + n.ToString(CultureInfo.InvariantCulture);
			if (!nodes.Exists(node => node.Id == candidate) && !made.ContainsValue(candidate))
			{
				made.Add(child, candidate);
				return;
			}
		}
	}

	/// <summary><c>addEdgesToElkGraph</c>, with <c>terminalElkLabels</c> when the algorithm is layered.</summary>
	private static void AddEdges(List<FlowEdge> edges, Dictionary<FlowEdge, string> texts, ElkGraph graph, string algorithm)
	{
		foreach (var edge in edges)
		{
			var elkEdge = new ElkGraphEdge { Edge = edge, Source = edge.Start, Target = edge.End, Declared = graph.Edges.Count };
			elkEdge.Labels.Add(new ElkGraphLabel(texts[edge], edge.Width, edge.Height, CenterLabelOptions));
			if (algorithm == "elk.layered")
			{
				foreach (var label in edge.TerminalLabelSizes)
				{
					var key = label.Key;
					var atStart = key.StartsWith("start", StringComparison.Ordinal);
					var marker = atStart ? edge.ArrowTypeStart : edge.ArrowTypeEnd;
					var pad = !string.IsNullOrEmpty(marker) && marker != "none" ? TerminalLabelMarkerClearance : 0;
					var text = key switch
					{
						"startLeft" => edge.StartLabelLeft,
						"startRight" => edge.StartLabelRight,
						"endLeft" => edge.EndLabelLeft,
						_ => edge.EndLabelRight,
					};
					elkEdge.Labels.Add(new ElkGraphLabel(
						LabelText(text ?? ""),
						label.Width + (2 * pad),
						label.Height + (2 * pad),
						atStart ? TailLabelOptions : HeadLabelOptions,
						key));
				}
			}

			graph.Edges.Add(elkEdge);
		}
	}

	/// <summary><c>clusterPaintsTitle</c>: every cluster shape but <c>noteGroup</c> and <c>divider</c>.</summary>
	private static bool PaintsTitle(string? shape) => shape is not ("noteGroup" or "divider");

	/// <summary><c>configureSubgraphNodes</c>: each group that holds a node gets its label and container options.</summary>
	private static void ConfigureSubgraphNodes(List<FlowNode> nodes, ElkGraph graph, ElkConfig elk, string algorithm)
	{
		var parents = new HashSet<string>(graph.ParentById.Values, StringComparer.Ordinal);
		foreach (var n in nodes)
		{
			if (!graph.Nodes.TryGetValue(n.Id, out var node) || !parents.Contains(node.Id))
			{
				continue;
			}

			// addVertex gives a group its labelData, and a class that shares a namespace's id takes the label's default.
			var source = node.Node!;
			var (labelWidth, labelHeight) = source.IsGroup ? LabelData(source) : (UnmeasuredLabelSize, UnmeasuredLabelSize);
			node.Labels.Clear();
			node.Labels.Add(new ElkGraphLabel(LabelText(source.Label), labelWidth, labelHeight, []));
			node.LayoutOptions = SubgraphOptions(source, labelWidth, elk, algorithm);
			node.Width = null;
			node.Height = null;
		}
	}

	/// <summary><c>getMeasuredLabelData</c>: the label's box, 2 shorter.</summary>
	private static (double Width, double Height) LabelData(FlowNode node) =>
		node.LabelBox is { } box ? (box.Width, Math.Max(0, box.Height - 2)) : (0, 0);

	/// <summary><c>buildSubgraphLayoutOptions</c>.</summary>
	private static OrderedDictionary<string, string?> SubgraphOptions(FlowNode node, double labelWidth, ElkConfig elk, string algorithm)
	{
		var preset = ResolvePreset(elk.Preset);
		var options = new OrderedDictionary<string, string?>(StringComparer.Ordinal);
		if (PaintsTitle(node.Shape))
		{
			options["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
			options["nodeSize.minimum"] = "(" + JsNumber.ToString(labelWidth + node.Padding) + ", 0)";
		}

		options["spacing.baseValue"] = "24";
		options["elk.layered.spacing.edgeNodeBetweenLayers"] = "30";
		options["elk.spacing.edgeEdge"] = "20";
		options["spacing.nodeNode"] = "50";
		options["elk.padding"] = SubgraphPadding;
		options["nodeLabels.placement"] = "[H_CENTER V_TOP, INSIDE]";
		options["elk.layered.mergeEdges"] = Bool(elk.MergeEdges);
		options["elk.layered.nodePlacement.bk.fixedAlignment"] = elk.NodePlacementAlignment ?? preset.Alignment;
		options["elk.layered.nodePlacement.strategy"] = elk.NodePlacementStrategy ?? preset.ContainerPlacement;
		options["elk.layered.cycleBreaking.strategy"] = elk.CycleBreakingStrategy ?? preset.CycleBreaking;
		options["elk.layered.nodePlacement.networkSimplex.nodeFlexibility"] = "PORT_POSITION";
		options["elk.spacing.portsSurrounding"] = PortsSurrounding;
		if (ResolveContainerAlgorithm(node) is { } container)
		{
			var (labelW, labelH) = LabelData(node);
			var minWidth = labelW + (2 * node.Padding);
			var padTop = labelH + ContainerPadding;
			options["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
			options["nodeSize.minimum"] = "(" + JsNumber.ToString(minWidth) + ", " + JsNumber.ToString(padTop + ContainerPadding) + ")";
			options["elk.algorithm"] = container;
			options["elk.hierarchyHandling"] = "SEPARATE_CHILDREN";
			options["elk.aspectRatio"] = "2.0";
			options["elk.contentAlignment"] = "H_CENTER V_TOP";
			options["elk.expandNodes"] = "true";
			options["elk.padding"] = ContainerPaddingValue(padTop, ContainerPadding);
			if (container == "elk.rectpacking")
			{
				var rectPadTop = labelH + RectpackingContainerPadding;
				foreach (var option in RectpackingOptions)
				{
					options[option.Key] = option.Value;
				}

				options["elk.padding"] = ContainerPaddingValue(rectPadTop, RectpackingContainerPadding);
				options["nodeSize.minimum"] = "(" + JsNumber.ToString(minWidth) + ", " + JsNumber.ToString(rectPadTop + RectpackingContainerPadding) + ")";
			}
		}
		else if (!string.IsNullOrEmpty(node.Dir))
		{
			options["elk.algorithm"] = algorithm;
			options["elk.direction"] = ElkDirection(node.Dir);
			options["elk.hierarchyHandling"] = "SEPARATE_CHILDREN";
		}

		return options;
	}

	/// <summary>
	/// The place of <paramref name="requested"/> in <see cref="ContainerAlgorithms"/> plus one, or 0 when it is null or
	/// not there.
	/// </summary>
	internal static byte ContainerAlgorithmOf(string? requested) =>
		requested is null ? (byte)0 : (byte)(Array.IndexOf(ContainerAlgorithms, requested) + 1);

	/// <summary><c>resolveContainerAlgorithm</c>: the algorithm a container asks for when ELK knows it, or null.</summary>
	private static string? ResolveContainerAlgorithm(FlowNode node) =>
		node.ContainerAlgorithm == 0 ? null : ContainerAlgorithms[node.ContainerAlgorithm - 1];

	private static string ContainerPaddingValue(double top, double side) =>
		"[top=" + JsNumber.ToString(top) + ",left=" + JsNumber.ToString(side) + ",bottom=" + JsNumber.ToString(side) + ",right=" + JsNumber.ToString(side) + "]";

	/// <summary><c>configureCrossHierarchyEdges</c>: both ends of an edge between parents, and their groups up to the common one, include their children.</summary>
	private static void ConfigureCrossHierarchyEdges(ElkGraph graph)
	{
		foreach (var edge in graph.Edges)
		{
			if (graph.Nodes.TryGetValue(edge.Source, out var source) && graph.Nodes.TryGetValue(edge.Target, out var target)
				&& ParentOf(source.Node!) != ParentOf(target.Node!))
			{
				var ancestor = CommonAncestor(edge.Source, edge.Target, graph.ParentById);
				SetIncludeChildrenPolicy(graph, edge.Source, ancestor);
				SetIncludeChildrenPolicy(graph, edge.Target, ancestor);
			}
		}
	}

	/// <summary><c>setIncludeChildrenPolicy</c>.</summary>
	private static void SetIncludeChildrenPolicy(ElkGraph graph, string nodeId, string ancestorId)
	{
		while (graph.Nodes.TryGetValue(nodeId, out var node))
		{
			node.LayoutOptions ??= new(StringComparer.Ordinal);

			// A container with an algorithm of its own takes no edge across its border, so it goes back to a plain subgraph.
			var source = node.Node!;
			if (node.LayoutOptions.GetValueOrDefault("elk.hierarchyHandling") == "SEPARATE_CHILDREN" && ResolveContainerAlgorithm(source) is not null)
			{
				ClearContainerAlgorithmOptions(node.LayoutOptions);
				if (PaintsTitle(source.Shape))
				{
					node.LayoutOptions["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
					node.LayoutOptions["nodeSize.minimum"] = "(" + JsNumber.ToString(GroupTitleLabelWidth(node) + source.Padding) + ", 0)";
				}
			}

			node.LayoutOptions["elk.hierarchyHandling"] = "INCLUDE_CHILDREN";
			if (node.Id == ancestorId || ParentOf(source) is not { } parent)
			{
				return;
			}

			nodeId = parent;
		}
	}

	/// <summary><c>clearContainerAlgorithmOptions</c>: the options of a plain subgraph in place of a container algorithm's.</summary>
	private static void ClearContainerAlgorithmOptions(OrderedDictionary<string, string?> options)
	{
		foreach (var key in ContainerAlgorithmOverrides)
		{
			options.Remove(key);
		}

		options["spacing.baseValue"] = "24";
		options["spacing.nodeNode"] = "50";
	}

	/// <summary>The label width of <c>groupTitleWidth</c>: <c>labelData</c>'s, else the first label's.</summary>
	private static double GroupTitleLabelWidth(ElkGraphNode node) =>
		node.Node!.IsGroup ? LabelData(node.Node).Width : node.Labels.Count > 0 ? node.Labels[0].Width : 0;

	/// <summary><c>findCommonAncestor</c>.</summary>
	private static string CommonAncestor(string id1, string id2, Dictionary<string, string> parentById)
	{
		if (id1 == id2)
		{
			return parentById.GetValueOrDefault(id1) is { Length: > 0 } parent ? parent : RootId;
		}

		var visited = new HashSet<string>(StringComparer.Ordinal);
		for (var current = id1; !string.IsNullOrEmpty(current); current = parentById.GetValueOrDefault(current))
		{
			visited.Add(current);
			if (current == id2)
			{
				return current;
			}
		}

		for (var current = id2; !string.IsNullOrEmpty(current); current = parentById.GetValueOrDefault(current))
		{
			if (visited.Contains(current))
			{
				return current;
			}
		}

		return RootId;
	}

	/// <summary><c>childOnPath</c>: the ancestor of <paramref name="id"/> that <paramref name="ancestorId"/> holds directly, or the node itself.</summary>
	private static string ChildOnPath(string id, string ancestorId, Dictionary<string, string> parentById)
	{
		var current = id;
		while ((parentById.GetValueOrDefault(current) ?? RootId) != ancestorId)
		{
			current = parentById[current];
		}

		return current;
	}

	/// <summary>
	/// <c>reverseSubgraphFeedbackEdges</c> with <c>findSubgraphFeedbackEdges</c>: an edge a depth-first search finds
	/// closing a cycle on the graph of its lowest common group, with the groups below collapsed, is reversed when one
	/// of its ends is in a collapsed group.
	/// </summary>
	private static void ReverseSubgraphFeedbackEdges(ElkGraph graph)
	{
		var edges = graph.Edges;
		var parentById = graph.ParentById;
		var flags = new bool[edges.Count];
		var levels = new Dictionary<string, List<(int Index, string From, string To, bool Collapsed)>>(StringComparer.Ordinal);
		var levelOrder = new List<string>();
		for (var index = 0; index < edges.Count; index++)
		{
			var (source, target) = (edges[index].Source, edges[index].Target);
			if (source == target)
			{
				continue;
			}

			var ancestor = CommonAncestor(source, target, parentById);
			if (ancestor == source || ancestor == target)
			{
				continue;
			}

			var from = ChildOnPath(source, ancestor, parentById);
			var to = ChildOnPath(target, ancestor, parentById);
			if (!levels.TryGetValue(ancestor, out var level))
			{
				level = [];
				levels.Add(ancestor, level);
				levelOrder.Add(ancestor);
			}

			level.Add((index, from, to, from != source || to != target));
		}

		foreach (var name in levelOrder)
		{
			var level = levels[name];
			var successors = new Dictionary<string, List<(int Index, string From, string To, bool Collapsed)>>(StringComparer.Ordinal);
			var order = new List<string>();
			var inDegree = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var edge in level)
			{
				foreach (var node in (string[])[edge.From, edge.To])
				{
					if (!successors.ContainsKey(node))
					{
						successors.Add(node, []);
						order.Add(node);
						inDegree.Add(node, 0);
					}
				}

				successors[edge.From].Add(edge);
				inDegree[edge.To]++;
			}

			const int OnStack = 1;
			const int Done = 2;
			var state = new Dictionary<string, int>(StringComparer.Ordinal);
			var roots = new List<string>(order.Count * 2);
			foreach (var node in order)
			{
				if (inDegree[node] == 0)
				{
					roots.Add(node);
				}
			}

			roots.AddRange(order);
			foreach (var root in roots)
			{
				if (state.ContainsKey(root))
				{
					continue;
				}

				state[root] = OnStack;
				var stack = new List<(string Node, int Next)> { (root, 0) };
				while (stack.Count > 0)
				{
					var (node, next) = stack[^1];
					var outgoing = successors[node];
					if (next >= outgoing.Count)
					{
						state[node] = Done;
						stack.RemoveAt(stack.Count - 1);
						continue;
					}

					stack[^1] = (node, next + 1);
					var edge = outgoing[next];
					if (!state.TryGetValue(edge.To, out var seen))
					{
						state[edge.To] = OnStack;
						stack.Add((edge.To, 0));
					}
					else if (seen == OnStack)
					{
						flags[edge.Index] = edge.Collapsed;
					}
				}
			}
		}

		for (var index = 0; index < edges.Count; index++)
		{
			if (flags[index])
			{
				var edge = edges[index];
				(edge.Source, edge.Target) = (edge.Target, edge.Source);
				edge.LayoutReversed = true;
			}
		}
	}

	/// <summary><c>isInside</c>: whether <paramref name="id"/> is in the group <paramref name="ancestorId"/> at any depth.</summary>
	private static bool IsInside(string id, string ancestorId, Dictionary<string, string> parentById)
	{
		for (var current = parentById.GetValueOrDefault(id); current is not null; current = parentById.GetValueOrDefault(current))
		{
			if (current == ancestorId)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// <c>orderEdgesByNesting</c> with <c>orderNestedEdgeEnds</c>: an edge moves in front of the first earlier edge that
	/// leaves the group around its source for the same target, or enters the group around its target from the same
	/// source.
	/// </summary>
	private static void OrderEdgesByNesting(ElkGraph graph)
	{
		var edges = graph.Edges;
		var parentById = graph.ParentById;
		var order = new List<int>(edges.Count);
		for (var index = 0; index < edges.Count; index++)
		{
			order.Add(index);
		}

		for (var index = 0; index < edges.Count; index++)
		{
			var (source, target) = (edges[index].Source, edges[index].Target);
			var from = order.IndexOf(index);
			var to = -1;
			for (var position = 0; position < from; position++)
			{
				var earlier = edges[order[position]];
				if ((earlier.Target == target && IsInside(source, earlier.Source, parentById))
					|| (earlier.Source == source && IsInside(target, earlier.Target, parentById)))
				{
					to = position;
					break;
				}
			}

			if (to != -1)
			{
				order.RemoveAt(from);
				order.Insert(to, index);
			}
		}

		var ordered = new List<ElkGraphEdge>(order.Count);
		foreach (var index in order)
		{
			ordered.Add(edges[index]);
		}

		graph.Edges = ordered;
	}

	/// <summary><c>applyCyclicEntryConstraint</c> with <c>findCyclicEntryNodes</c>: the entry of each component without a source takes the first layer.</summary>
	private static void ApplyCyclicEntryConstraint(List<FlowNode> nodes, List<FlowEdge> edges, ElkGraph graph)
	{
		foreach (var id in CyclicEntryNodes(nodes, edges))
		{
			if (graph.Nodes.TryGetValue(id, out var node))
			{
				node.LayoutOptions ??= new(StringComparer.Ordinal);
				node.LayoutOptions["elk.layered.layering.layerConstraint"] = "FIRST";
			}
		}
	}

	/// <summary><c>findCyclicEntryNodes</c>.</summary>
	internal static List<string> CyclicEntryNodes(List<FlowNode> nodes, List<FlowEdge> edges)
	{
		var entries = new List<string>();
		var groups = new List<List<string>>();
		var groupOf = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			var key = ParentOf(node) ?? "\0";
			if (!groupOf.TryGetValue(key, out var group))
			{
				group = [];
				groupOf.Add(key, group);
				groups.Add(group);
			}

			group.Add(node.Id);
		}

		foreach (var ids in groups)
		{
			var idSet = new HashSet<string>(ids, StringComparer.Ordinal);
			var inDegree = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var id in ids)
			{
				inDegree.TryAdd(id, 0);
			}

			var neighbors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			foreach (var id in inDegree.Keys)
			{
				neighbors.Add(id, []);
			}

			var internalEdges = new List<(string Source, string Target)>();
			foreach (var edge in edges)
			{
				var (source, target) = (edge.Start, edge.End);
				if (source.Length == 0 || target.Length == 0 || source == target || !idSet.Contains(source) || !idSet.Contains(target))
				{
					continue;
				}

				inDegree[target]++;
				neighbors[source].Add(target);
				neighbors[target].Add(source);
				internalEdges.Add((source, target));
			}

			var component = new Dictionary<string, int>(StringComparer.Ordinal);
			var componentCount = 0;
			foreach (var id in ids)
			{
				if (component.ContainsKey(id))
				{
					continue;
				}

				var stack = new Stack<string>();
				stack.Push(id);
				component[id] = componentCount;
				while (stack.Count > 0)
				{
					foreach (var next in neighbors[stack.Pop()])
					{
						if (component.TryAdd(next, componentCount))
						{
							stack.Push(next);
						}
					}
				}

				componentCount++;
			}

			var hasSource = new bool[componentCount];
			foreach (var id in ids)
			{
				if (inDegree[id] == 0)
				{
					hasSource[component[id]] = true;
				}
			}

			if (Array.TrueForAll(hasSource, has => has))
			{
				continue;
			}

			var forward = new Dictionary<string, List<string>>(StringComparer.Ordinal);
			var residual = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var id in inDegree.Keys)
			{
				forward.Add(id, []);
				residual.Add(id, 0);
			}

			foreach (var (source, target) in internalEdges)
			{
				if (Reaches(forward, target, source))
				{
					continue;
				}

				forward[source].Add(target);
				residual[target]++;
			}

			var nominated = new bool[componentCount];
			foreach (var id in ids)
			{
				var c = component[id];
				if (!hasSource[c] && !nominated[c] && residual[id] == 0)
				{
					entries.Add(id);
					nominated[c] = true;
				}
			}
		}

		var distinct = new List<string>(entries.Count);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var entry in entries)
		{
			if (seen.Add(entry))
			{
				distinct.Add(entry);
			}
		}

		return distinct;
	}

	private static bool Reaches(Dictionary<string, List<string>> forward, string from, string to)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal) { from };
		var stack = new Stack<string>();
		stack.Push(from);
		while (stack.Count > 0)
		{
			var current = stack.Pop();
			if (current == to)
			{
				return true;
			}

			foreach (var next in forward[current])
			{
				if (seen.Add(next))
				{
					stack.Push(next);
				}
			}
		}

		return false;
	}
}
