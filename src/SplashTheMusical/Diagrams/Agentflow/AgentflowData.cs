// Upstream: packages/mermaid/src/diagrams/agentflow/agentflowDb.ts, shapes.ts, colorSlots.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// <c>AgentFlowDB.getData</c>: the nodes and edges mermaid.js hands its layout. A collapsed flow hides what it holds
/// and becomes a <c>collapsedGroup</c> node, and an edge to a hidden node goes to the collapsed flow instead. Every
/// other flow is a <c>flowGroup</c> cluster. <c>normaliseNodeShapes</c> draws a shape outside the agentflow vocabulary
/// as <c>roundedRect</c>, and <c>assignColorSlots</c> gives each container a palette slot and each node the class of
/// its kind.
/// </summary>
internal static class AgentflowData
{
	/// <summary><c>MERMAID_DOM_ID_PREFIX</c>.</summary>
	private const string DomIdPrefix = "agentflow-";

	/// <summary><c>KIND_SLOT</c>: the palette slot of each vertex kind, in its order.</summary>
	private static readonly string[] Kinds = BuildKinds();

	private static string[] BuildKinds() => ["tool", "task", "decision", "input", "refdoc", "connector", "action"];

	/// <summary><c>REMOVED_SHAPES</c>.</summary>
	private static bool IsRemovedShape(string shape) =>
		shape is "doc" or "stadium" or "terminal" or "circle" or "trapezoid" or "inv_trapezoid" or "inv-trapezoid"
			or "doublecircle" or "double-circle" or "typeDeclaration" or "procs" or "lean_left" or "lean-left"
			or "in-out" or "cylinder" or "ellipse" or "odd" or "tag-rect" or "tagged-rectangle" or "delay"
			or "half-rounded-rectangle" or "lin-rect" or "lined-rectangle" or "win-pane" or "window-pane"
			or "curv-trap" or "curved-trapezoid";

	/// <summary><c>ALLOWED_SHAPES</c>.</summary>
	private static bool IsAllowedShape(string shape) =>
		shape is "roundedRect" or "subroutine" or "subprocess" or "subproc" or "framed-rectangle" or "lean-right"
			or "diamond" or "lin-doc" or "lined-document" or "hexagon" or "hex" or "connector" or "collapsedGroup";

	/// <summary>The layout data of the document under the resolved config.</summary>
	public static (List<FlowNode> Nodes, List<FlowEdge> Edges) Get(AgentflowDocument document, MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		var flows = document.Flows;
		var lookup = new Dictionary<string, AgentflowFlow>(StringComparer.Ordinal);
		foreach (var flow in flows)
		{
			lookup[flow.Id] = flow;
		}

		// collectDescendants, from each collapsed flow that is not hidden, in the order of the flows.
		var hidden = new HashSet<string>(StringComparer.Ordinal);
		var collapsedAncestor = new Dictionary<string, string>(StringComparer.Ordinal);
		void Collect(string id, string ancestor, HashSet<string> seen)
		{
			if (!seen.Add(id) || !lookup.TryGetValue(id, out var flow))
			{
				return;
			}

			foreach (var child in flow.Nodes)
			{
				if (child == ancestor || seen.Contains(child))
				{
					continue;
				}

				_ = hidden.Add(child);
				collapsedAncestor[child] = ancestor;
				Collect(child, ancestor, seen);
			}
		}

		foreach (var flow in flows)
		{
			if (IsCollapsed(flow) && !hidden.Contains(flow.Id))
			{
				Collect(flow.Id, flow.Id, new HashSet<string>(StringComparer.Ordinal));
			}
		}

		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		bool ClosesCycle(string child, string parent)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (string? current = parent; current is not null && seen.Add(current); current = parents.GetValueOrDefault(current))
			{
				if (current == child)
				{
					return true;
				}
			}

			return false;
		}

		for (var i = flows.Count - 1; i >= 0; i--)
		{
			var flow = flows[i];
			if (hidden.Contains(flow.Id))
			{
				continue;
			}

			foreach (var id in flow.Nodes)
			{
				if (!ClosesCycle(id, flow.Id))
				{
					parents[id] = flow.Id;
				}
			}
		}

		var classes = new Dictionary<string, AgentflowClass>(StringComparer.Ordinal);
		foreach (var cls in document.Classes)
		{
			classes[cls.Id] = cls;
		}

		var order = ContainerOrder(flows, parents);
		var fallback = order.Count;
		var paletteLength = FlowchartStyles.PaletteLength(config);
		var nodes = new List<FlowNode>();
		var ids = new HashSet<string>(StringComparer.Ordinal);
		for (var i = flows.Count - 1; i >= 0; i--)
		{
			var flow = flows[i];
			if (hidden.Contains(flow.Id))
			{
				continue;
			}

			var collapsed = IsCollapsed(flow);
			var place = order.TryGetValue(flow.Id, out var walked) ? walked : fallback++;
			_ = ids.Add(flow.Id);
			nodes.Add(new FlowNode
			{
				Id = flow.Id,
				Label = flow.Title,
				LabelType = LabelType(flow.LabelType),
				ParentId = parents.GetValueOrDefault(flow.Id),
				Padding = 8,
				Classes = string.Join(' ', flow.Classes),
				CssCompiledStyles = CompiledStyles(classes, flow.Classes),
				Shape = collapsed ? "collapsedGroup" : "flowGroup",
				Dir = flow.Direction,
				IsGroup = !collapsed,
				IsSubgraph = true,
				DomId = flow.Id,
				ContainerType = collapsed ? "flow" : null,
				ColorIndex = ContainerSlot(place, paletteLength),
			});
		}

		var padding = config.Flowchart.Padding is { } configured && configured != 0 && !double.IsNaN(configured) ? configured : 8;
		var connectors = new HashSet<string>(StringComparer.Ordinal);
		var kinds = new Dictionary<string, string>(StringComparer.Ordinal);
		for (var i = 0; i < document.Nodes.Count; i++)
		{
			var vertex = document.Nodes[i];
			if (vertex.IsConnector)
			{
				_ = connectors.Add(vertex.Id);
			}

			kinds.TryAdd(vertex.Id, AgentflowShapes.VertexKind(vertex.Shape));
			if (hidden.Contains(vertex.Id))
			{
				continue;
			}

			if (!ids.Add(vertex.Id))
			{
				// addNodeFromVertex: a vertex with a flow's id gives the flow's node its styles and classes.
				var existing = nodes.Find(n => n.Id == vertex.Id)!;
				existing.CssStyles = vertex.Styles;
				existing.CssCompiledStyles = CompiledStyles(classes, vertex.Classes);
				existing.Classes = string.Join(' ', vertex.Classes);
				continue;
			}

			nodes.Add(new FlowNode
			{
				Id = vertex.Id,
				Label = vertex.Label,
				LabelType = LabelType(vertex.LabelType),
				ParentId = parents.GetValueOrDefault(vertex.Id),
				Padding = padding,
				Classes = "default " + string.Join(' ', vertex.Classes),
				CssStyles = vertex.Styles,
				CssCompiledStyles = CompiledStyles(classes, ["default", "node", .. vertex.Classes]),
				Shape = DrawnShape(vertex.Shape),
				Link = vertex.Link,
				DomId = DomIdPrefix + vertex.Id + "-" + i.ToString(CultureInfo.InvariantCulture),
			});
		}

		var edges = new List<FlowEdge>();
		for (var index = 0; index < document.Edges.Count; index++)
		{
			var raw = document.Edges[index];
			var start = collapsedAncestor.GetValueOrDefault(raw.Start) ?? raw.Start;
			var end = collapsedAncestor.GetValueOrDefault(raw.End) ?? raw.End;
			if (start == end && raw.Start != raw.End)
			{
				continue;
			}

			var (arrowEnd, stroke) = raw.Kind switch
			{
				AgentflowEdgeKind.Failure => ("arrow_cross", FlowchartStroke.Normal),
				AgentflowEdgeKind.Reference => ("none", FlowchartStroke.Dotted),
				_ => ("arrow_point", FlowchartStroke.Normal),
			};
			var compiled = CompiledStyles(classes, raw.Classes);
			var animate = raw.Metadata is { Kind: MermaidValueKind.Mapping } metadata && metadata.Entries.TryGetValue("animate", out var a) ? a : null;
			var animation = raw.Metadata is { Kind: MermaidValueKind.Mapping } data && data.Entries.TryGetValue("animation", out var n) ? n : null;
			var animated = animate is { Kind: MermaidValueKind.Boolean, Boolean: true };
			var animationName = animation is { Kind: not MermaidValueKind.Null } ? Parsing.PreambleParser.ToJsString(animation) : null;
			edges.Add(new FlowEdge
			{
				Id = raw.Id,
				Index = index,
				Start = start,
				End = end,
				Label = raw.Label,
				LabelType = LabelType(raw.LabelType),
				MinLen = raw.Length,
				ArrowTypeStart = "none",
				ArrowTypeEnd = arrowEnd,
				Stroke = stroke,
				Curve = raw.Interpolate ?? document.DefaultInterpolate ?? config.Flowchart.Curve,
				Classes = "edge-thickness-normal edge-pattern-solid flowchart-link",
				Styles = [.. document.DefaultEdgeStyles ?? [], .. raw.Styles ?? []],
				CssCompiledStyles = compiled,
				Animated = animated || animationName is not null || compiled.Exists(s => s.Contains("animation", StringComparison.Ordinal)),
				AnimationClass = animationName is not null ? "edge-animation-" + animationName : animated ? "edge-animation-fast" : null,
			});
		}

		AssignKindClasses(nodes, connectors, kinds);
		return (nodes, edges);
	}

	/// <summary><c>metadata.view</c> is <c>collapsed</c>.</summary>
	public static bool IsCollapsed(AgentflowFlow flow) =>
		flow.Metadata is { Kind: MermaidValueKind.Mapping } metadata
		&& metadata.Entries.TryGetValue("view", out var view) && view is { Kind: MermaidValueKind.String, String: "collapsed" };

	/// <summary><c>getTypeFromVertex</c> and then <c>normaliseNodeShapes</c>: the shape a vertex draws.</summary>
	public static string DrawnShape(string? type)
	{
		var resolved = type is null ? null : AgentflowShapes.Resolve(type);
		var shape = resolved switch
		{
			null or "square" or "squareRect" or "rect" => "roundedRect",
			_ => resolved,
		};
		return IsRemovedShape(shape) || !IsAllowedShape(shape) ? "roundedRect" : shape;
	}

	/// <summary>
	/// <c>getData</c>'s <c>containerOrder</c>: the flows numbered depth first from each one without a parent, in the
	/// order of the flows.
	/// </summary>
	private static Dictionary<string, int> ContainerOrder(List<AgentflowFlow> flows, Dictionary<string, string> parents)
	{
		var children = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var flow in flows)
		{
			if (parents.TryGetValue(flow.Id, out var parent))
			{
				if (!children.TryGetValue(parent, out var list))
				{
					children[parent] = list = [];
				}

				list.Add(flow.Id);
			}
		}

		var order = new Dictionary<string, int>(StringComparer.Ordinal);
		void Walk(string id)
		{
			if (!order.TryAdd(id, order.Count))
			{
				return;
			}

			foreach (var child in children.GetValueOrDefault(id) ?? [])
			{
				Walk(child);
			}
		}

		foreach (var flow in flows)
		{
			if (!parents.ContainsKey(flow.Id))
			{
				Walk(flow.Id);
			}
		}

		return order;
	}

	/// <summary><c>assignColorSlots</c>' class of each node that is not a container: <c>af-kind-</c> and its kind.</summary>
	private static void AssignKindClasses(List<FlowNode> nodes, HashSet<string> connectors, Dictionary<string, string> kinds)
	{
		foreach (var node in nodes)
		{
			if (node.IsGroup || node.Shape == "collapsedGroup")
			{
				continue;
			}

			var kind = connectors.Contains(node.Id) ? "connector" : kinds.GetValueOrDefault(node.Id);
			if (kind is not null && Array.IndexOf(Kinds, kind) >= 0)
			{
				node.Classes = string.Join(' ', (node.Classes + " af-kind-" + kind).Split(' ', StringSplitOptions.RemoveEmptyEntries));
			}
		}
	}

	/// <summary><c>containerSlot</c>: <c>KIND_COUNT</c> plus the container's place modulo the slots left for containers.</summary>
	public static int ContainerSlot(int n, int paletteLength)
	{
		var slot = Kinds.Length + (n % Math.Max(1, paletteLength - Kinds.Length));
		return paletteLength > 0 ? slot % paletteLength : slot;
	}

	private static FlowchartLabelType LabelType(AgentflowLabelType type) => type switch
	{
		AgentflowLabelType.String => FlowchartLabelType.String,
		AgentflowLabelType.Markdown => FlowchartLabelType.Markdown,
		_ => FlowchartLabelType.Text,
	};

	/// <summary><c>getCompiledStyles</c>: the styles of each class that is defined, trimmed.</summary>
	private static List<string> CompiledStyles(Dictionary<string, AgentflowClass> classes, IReadOnlyList<string> names)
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

				foreach (var style in TextStyles(cls))
				{
					compiled.Add(style.Trim());
				}
			}
		}

		return compiled;
	}

	/// <summary><c>addClass</c>'s <c>textStyles</c>: each style that holds <c>color</c>, with its first <c>fill</c> written <c>bgFill</c>.</summary>
	public static List<string> TextStyles(AgentflowClass cls)
	{
		ArgumentNullException.ThrowIfNull(cls);
		var styles = new List<string>();
		foreach (var style in cls.Styles)
		{
			if (style.Contains("color", StringComparison.Ordinal))
			{
				var at = style.IndexOf("fill", StringComparison.Ordinal);
				styles.Add(at < 0 ? style : string.Concat(style.AsSpan(0, at), "bgFill", style.AsSpan(at + 4)));
			}
		}

		return styles;
	}
}
