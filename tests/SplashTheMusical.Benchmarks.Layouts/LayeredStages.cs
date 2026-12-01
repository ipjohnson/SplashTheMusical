using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Benchmarks;

/// <summary>A graph of a case taken through the stages before the one a row measures, with what those stages returned.</summary>
internal sealed class StageGraph(LayeredGraph graph, LayeredInput input)
{
	public LayeredGraph Graph { get; } = graph;

	public LayeredInput Input { get; } = input;

	/// <summary>The vertices S4 spreads the ports of, made once the stages before S4 have run.</summary>
	public Placement.Vertices? Vertices { get; set; }

	/// <summary>What S5 returned, which S6, S7 and S8 read.</summary>
	public Placement.Geometry? Geometry { get; set; }
}

/// <summary>
/// Each stage of the layered engine on its own, run on the graph the stages before it left, so that a row shows what the
/// stage alone costs. A rollout step of <c>docs/layered-layout/design.md</c> adds its stage here.
/// </summary>
internal static class LayeredStages
{
	/// <summary>
	/// <c>build</c> is <see cref="LayeredGraph.Build"/>, <c>output</c> is <see cref="LayeredGraph.ToLayout"/>, and the others
	/// are the stages of the design by number, with <c>edge-free</c> for <see cref="EdgeFreePlacement"/>. <c>S4</c> is
	/// <see cref="Ports.Run"/> alone, which <c>S5</c>'s <see cref="Placement.Run"/> also runs. <c>S9</c> is
	/// <see cref="Hierarchy"/>'s runs, cycle breaking, layering, ordering and sketch, on a nested graph only.
	/// </summary>
	public static readonly IReadOnlyList<string> Names = ["build", "S0", "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9", "edge-free", "output"];

	/// <summary>The stages whose rows add up to a layout of a graph with edges: <c>S5</c> holds <c>S4</c>, and S0 writes nothing the others read.</summary>
	public static readonly IReadOnlyList<string> Added = ["build", "S1", "S2", "S3", "S5", "S6", "S7", "S8", "output"];

	/// <summary>The stages a flat graph with edges goes through, in order.</summary>
	private static readonly string[] WithEdges = ["build", "S0", "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "output"];

	/// <summary>The stages of a nested graph with edges: the flat stages, which treat a container as its first leaf, and S9.</summary>
	private static readonly string[] Nested = ["build", "S0", "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9", "output"];

	private static readonly string[] WithoutEdges = ["build", "S0", "edge-free", "output"];

	/// <summary>Whether the stage runs on every graph of the case, given the stages before it.</summary>
	public static bool Applies(LayoutCase c, string stage)
	{
		if (!c.Layered.All(i => Pipeline(i).Contains(stage)))
		{
			return false;
		}

		try
		{
			_ = Run(stage, c, Prepare(c, stage, reused: false));
			return true;
		}
		catch (LayeredException)
		{
			return false;
		}
	}

	/// <summary>
	/// The graphs of the case, each built and taken through the stages before <paramref name="stage"/>, with a
	/// <see cref="DagreScratch"/> of its own when <paramref name="reused"/>. <see cref="Run"/> runs the stage on them as
	/// often as asked, because each stage sets all it writes.
	/// </summary>
	public static List<StageGraph> Prepare(LayoutCase c, string stage, bool reused)
	{
		var graphs = new List<StageGraph>();
		foreach (var input in c.Layered)
		{
			var graph = new StageGraph(LayeredGraph.Build(input, reused ? new DagreScratch() : null), input);
			foreach (var before in Pipeline(input).TakeWhile(s => s != stage))
			{
				_ = Step(before, graph);
			}

			graphs.Add(graph);
		}

		return graphs;
	}

	/// <summary>Runs the stage once on each prepared graph.</summary>
	public static object Run(string stage, LayoutCase c, List<StageGraph> graphs)
	{
		object? last = null;
		foreach (var graph in graphs)
		{
			last = Step(stage, graph);
		}

		return last ?? c;
	}

	private static string[] Pipeline(LayeredInput input) =>
		input.Edges.Count == 0 ? WithoutEdges : input.Root.Children.Any(n => n.Children.Count > 0) ? Nested : WithEdges;

	private static object Step(string stage, StageGraph prepared)
	{
		var graph = prepared.Graph;
		switch (stage)
		{
			case "build":
				return LayeredGraph.Build(prepared.Input, graph.Scratch);
			case "S0":
				return ConnectedComponents.Run(graph, LayeredGraph.Root);
			case "S1":
				CycleBreaking.Run(graph);
				return graph;
			case "S2":
				Layering.Run(graph);
				return graph;
			case "S3":
				Ordering.Run(graph);
				return graph;
			case "S4":
				var direction = graph.Nodes[LayeredGraph.Root].Options!.Direction;
				prepared.Vertices ??= new Placement.Vertices(graph, direction is LayeredDirection.Right or LayeredDirection.Left);
				Ports.Run(prepared.Vertices);
				return prepared.Vertices;
			case "S5":
				prepared.Geometry = Placement.Run(graph);
				return prepared.Geometry;
			case "S6":
				Routing.Run(graph, prepared.Geometry!);
				return graph;
			case "S7":
				SelfLoops.Run(graph, prepared.Geometry!);
				return graph;
			case "S8":
				Labels.Run(graph, prepared.Geometry!);
				return graph;
			case "S9":
				var runs = Hierarchy.Runs(graph);
				Hierarchy.BreakCycles(graph, runs);
				Hierarchy.Layer(graph, runs);
				Hierarchy.Order(graph, runs);
				Hierarchy.Sketch(graph, runs);
				return runs;
			case "edge-free":
				EdgeFreePlacement.Run(graph);
				return graph;
			case "output":
				return graph.ToLayout();
			default:
				throw new ArgumentException($"Unknown stage {stage}. Use one of {string.Join(", ", Names)}.", nameof(stage));
		}
	}
}
