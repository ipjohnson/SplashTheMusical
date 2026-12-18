using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.DeathRattleDazzle;
using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The layout step the graph diagrams share, as <c>rendering-util/render.ts</c>'s <c>render</c> runs the layout
/// <c>getRegisteredLayoutAlgorithm</c> picks: the layout data laid out with the engine <see cref="GraphLayoutChoice"/>
/// picks for the <c>layout</c> config, and painted by a <see cref="FlowchartDagre"/> of the diagram's type.
/// </summary>
internal static class GraphDrawing
{
	/// <summary>
	/// The drawing of the layout data: with a host's <see cref="ILayoutEngine"/> that answers to the <c>layout</c>
	/// config, through <see cref="FlowchartElk.LayOutWith"/>, or through mermaid.js's ELK glue with the context's <see cref="DiagramRenderContext.ElkEngine"/>,
	/// or with <paramref name="elk"/> when it is given, or through the dagre port with the spacings.
	/// </summary>
	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	/// <exception cref="MermaidParseException">dagre or the engine refuses the graph.</exception>
	public static FlowchartDrawing Draw(
		FlowchartMeasure measure,
		FlowchartDagre painter,
		List<FlowNode> nodes,
		List<FlowEdge> edges,
		string direction,
		double nodeSpacing,
		double rankSpacing,
		DiagramRenderContext context,
		Func<ElkGraph, ElkResult>? elk = null)
	{
		var root = Lay(measure, painter, nodes, edges, direction, nodeSpacing, rankSpacing, context, elk);
		if (context.Look.SeparateEdgeLabels)
		{
			FlowchartLabelSeparation.Apply(root, context.Checkpoint);
		}

		return root;
	}

	private static FlowchartDrawing Lay(
		FlowchartMeasure measure,
		FlowchartDagre painter,
		List<FlowNode> nodes,
		List<FlowEdge> edges,
		string direction,
		double nodeSpacing,
		double rankSpacing,
		DiagramRenderContext context,
		Func<ElkGraph, ElkResult>? elk)
	{
		var config = context.Config;
		if (elk is null && GraphLayoutChoice.HostEngine(config.Layout, context) is { } host
			&& !(GraphLayoutChoice.IsElkFallback(config.Layout, host) && EdgeClimbsParentCycle(nodes, edges)))
		{
			try
			{
				return new FlowchartElk(measure).LayOutWith(host, nodes, edges, direction, nodeSpacing, rankSpacing, painter, context);
			}
			catch (DreadTooLargeException e)
			{
				context.Report(DreadLayoutEngine.TooLarge(e));
			}
		}
		else
		{
			elk ??= Choose(config.Layout, context);
		}

		// The ELK glue climbs the parents of an edge's ends without end. The dagre port refuses the graph as graphlib's
		// setParent does. A group that is its own parent and touches no edge is left out of ELK's graph, as mermaid.js
		// leaves it out.
		if (elk is not null && !EdgeClimbsParentCycle(nodes, edges))
		{
			var graph = new FlowchartElk(measure).Input(nodes, edges, direction, config);
			return FlowchartElk.Draw(graph, elk(graph), painter, config);
		}

		try
		{
			return painter.Render(nodes, edges, direction, nodeSpacing, rankSpacing);
		}
		catch (DagreException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	/// <summary>
	/// The context's ELK engine as the layout of <paramref name="layout"/>, or null for the dagre port. Without an
	/// <see cref="IElkLayoutEngine"/> the dagre port lays out <c>elk</c> and <c>elk.box</c> too, with no warning, because
	/// STM has no ELK engine of its own. A warning of the choice goes to the render's diagnostics.
	/// </summary>
	public static Func<ElkGraph, ElkResult>? Choose(string? layout, DiagramRenderContext context)
	{
		var choice = GraphLayoutChoice.For(layout, context.Config.Elk);
		if (choice.Warning is { } warning)
		{
			context.Report(new MermaidDiagnostic(DiagnosticSeverity.Warning, warning, 0, 0));
		}

		return choice.Engine == GraphLayoutEngine.Layered && context.ElkEngine is not null ? Engine(context) : null;
	}

	/// <summary>The context's <see cref="DiagramRenderContext.ElkEngine"/> under the render's limits, token and deadline, with its pooled scratch.</summary>
	public static Func<ElkGraph, ElkResult> Engine(DiagramRenderContext context)
	{
		var engine = context.ElkEngine ?? throw new InvalidOperationException("The render has no IElkLayoutEngine.");
		var scratch = context.Scratch?.Dagre;
		return graph =>
		{
			// The engine does not expose its dummies, so the graph's nodes are counted, where the dagre port counts its own dummies too.
			Parsing.ResourceGuard.NodesAfterLayout(graph.Nodes.Count + 1, context.Limits);
			context.Checkpoint.Check();
			var laid = FlowchartElk.LayOut(engine, graph, scratch, context.LayoutCheck(), context.Checkpoint, context.Look.LayeredSpacing);
			context.Checkpoint.Check();
			return laid;
		};
	}

	/// <summary>Whether a node is its own ancestor through the nodes' <see cref="FlowNode.ParentId"/>.</summary>
	public static bool HasParentCycle(List<FlowNode> nodes)
	{
		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (!string.IsNullOrEmpty(node.ParentId))
			{
				parents.TryAdd(node.Id, node.ParentId);
			}
		}

		foreach (var node in nodes)
		{
			var steps = 0;
			for (var id = node.ParentId; !string.IsNullOrEmpty(id); id = parents.GetValueOrDefault(id))
			{
				if (++steps > parents.Count)
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// Whether an edge's end, climbing the <see cref="FlowNode.ParentId"/> of every node of its id, comes to a node that
	/// is its own ancestor. <c>findCommonAncestor</c> and <c>setIncludeChildrenPolicy</c> in mermaid.js's ELK glue climb
	/// from an edge's ends and do not stop on such a graph.
	/// </summary>
	public static bool EdgeClimbsParentCycle(List<FlowNode> nodes, List<FlowEdge> edges)
	{
		if (edges.Count == 0)
		{
			return false;
		}

		// The first parent of each id. While no id has a second, each climb is one chain, which the parents' count bounds.
		var parents = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (!string.IsNullOrEmpty(node.ParentId) && !parents.TryAdd(node.Id, node.ParentId) && parents[node.Id] != node.ParentId)
			{
				return EdgeClimbsParentCycleOfMany(nodes, edges);
			}
		}

		if (parents.Count == 0)
		{
			return false;
		}

		foreach (var edge in edges)
		{
			if (ChainClimbsCycle(edge.Start, parents) || ChainClimbsCycle(edge.End, parents))
			{
				return true;
			}
		}

		return false;
	}

	private static bool ChainClimbsCycle(string start, Dictionary<string, string> parents)
	{
		var steps = 0;
		for (var id = start; parents.TryGetValue(id, out var parent); id = parent)
		{
			if (++steps > parents.Count)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary><see cref="EdgeClimbsParentCycle"/> where an id has more than one parent, so a climb branches.</summary>
	private static bool EdgeClimbsParentCycleOfMany(List<FlowNode> nodes, List<FlowEdge> edges)
	{
		var parents = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (string.IsNullOrEmpty(node.ParentId))
			{
				continue;
			}

			if (!parents.TryGetValue(node.Id, out var ids))
			{
				ids = [];
				parents.Add(node.Id, ids);
			}

			if (!ids.Contains(node.ParentId))
			{
				ids.Add(node.ParentId);
			}
		}

		if (parents.Count == 0)
		{
			return false;
		}

		// False while the id is on the climb, true once nothing above it is its own ancestor.
		var done = new Dictionary<string, bool>(StringComparer.Ordinal);
		var stack = new Stack<(string Id, int Next)>();
		foreach (var edge in edges)
		{
			if (ClimbsCycle(edge.Start, parents, done, stack) || ClimbsCycle(edge.End, parents, done, stack))
			{
				return true;
			}
		}

		return false;
	}

	private static bool ClimbsCycle(string start, Dictionary<string, List<string>> parents, Dictionary<string, bool> done, Stack<(string Id, int Next)> stack)
	{
		if (!done.TryAdd(start, false))
		{
			return false;
		}

		stack.Clear();
		stack.Push((start, 0));
		while (stack.Count > 0)
		{
			var (id, next) = stack.Pop();
			if (!parents.TryGetValue(id, out var ids) || next == ids.Count)
			{
				done[id] = true;
				continue;
			}

			stack.Push((id, next + 1));
			var parent = ids[next];
			if (!done.TryGetValue(parent, out var finished))
			{
				done.Add(parent, false);
				stack.Push((parent, 0));
			}
			else if (!finished)
			{
				return true;
			}
		}

		return false;
	}
}
