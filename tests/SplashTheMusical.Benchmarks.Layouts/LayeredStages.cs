using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// Each stage of the layered engine on its own, run on the graph the stages before it left, so that a row shows what the
/// stage alone costs. A rollout step of <c>docs/layered-layout/design.md</c> adds its stage here.
/// </summary>
internal static class LayeredStages
{
	/// <summary>
	/// <c>build</c> is <see cref="LayeredGraph.Build"/>, <c>output</c> is <see cref="LayeredGraph.ToLayout"/>, and the others
	/// are the stages of the design by number, with <c>edge-free</c> for <see cref="EdgeFreePlacement"/>.
	/// </summary>
	public static readonly IReadOnlyList<string> Names = ["build", "S0", "S1", "S2", "S3", "S5", "edge-free", "output"];

	/// <summary>The stages a graph with edges goes through, in order. S0 writes nothing the others read.</summary>
	private static readonly string[] WithEdges = ["build", "S0", "S1", "S2", "S3", "S5", "output"];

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
	public static List<(LayeredGraph Graph, LayeredInput Input)> Prepare(LayoutCase c, string stage, bool reused)
	{
		var graphs = new List<(LayeredGraph, LayeredInput)>();
		foreach (var input in c.Layered)
		{
			var graph = LayeredGraph.Build(input, reused ? new DagreScratch() : null);
			foreach (var before in Pipeline(input).TakeWhile(s => s != stage))
			{
				_ = Step(before, graph, input);
			}

			graphs.Add((graph, input));
		}

		return graphs;
	}

	/// <summary>Runs the stage once on each prepared graph.</summary>
	public static object Run(string stage, LayoutCase c, List<(LayeredGraph Graph, LayeredInput Input)> graphs)
	{
		object? last = null;
		foreach (var (graph, input) in graphs)
		{
			last = Step(stage, graph, input);
		}

		return last ?? c;
	}

	private static string[] Pipeline(LayeredInput input) => input.Edges.Count > 0 ? WithEdges : WithoutEdges;

	private static object Step(string stage, LayeredGraph graph, LayeredInput input)
	{
		switch (stage)
		{
			case "build":
				return LayeredGraph.Build(input, graph.Scratch);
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
			case "S5":
				Placement.Run(graph);
				return graph;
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
