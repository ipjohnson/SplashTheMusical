using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The stages of the layered engine in <c>src/SplashTheMusical.Layout/Layered</c> as entries of
/// <c>docs/layered-layout/stages</c>, scored by the measures of <see cref="ElkStageComparer"/> as the spikes are. Each
/// rollout step of <c>docs/layered-layout/design.md</c> adds its stage here.
/// </summary>
internal static class ElkEngineEntries
{
	public static readonly ElkStageEntry[] Entries =
	[
		new("S1", "engine: depth first, sources first", c => ElkStageComparer.CycleBreaking(c, Reversed(c))),
		new("S2", "engine: network simplex, a centre label takes a layer, balanced", c => ElkStageComparer.Layering(c, Layers(c))),
		new("S3", "engine: barycenter sweeps down and up, model order ties", c => ElkStageComparer.Ordering(c, Order(c))),
		new("S0", "engine: least source first", c => ElkStageComparer.Components(c, Components(c))),
		new(ElkStageComparer.WholeEngine, "engine: graphs without edges", c => c.Record.Input.Edges.Count > 0 ? null : ElkStageComparer.Whole(c, Layout(c))),
	];

	/// <summary>The edges <see cref="CycleBreaking"/> reverses.</summary>
	private static HashSet<string> Reversed(ElkStageCase c)
	{
		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		CycleBreaking.Run(graph);
		return [.. graph.Edges.Where(e => e.Reversed).Select(e => e.Id)];
	}

	/// <summary>
	/// The leaves of each layer <see cref="Layering"/> gives, with ELK's orientation of each edge whose ends ELK put in
	/// different layers, the measure's <see cref="ElkStageCase.Oriented"/>. The other edges are left out.
	/// </summary>
	private static List<IReadOnlyList<string>> Layers(ElkStageCase c)
	{
		if (c.Layers.Count < 2)
		{
			return [];
		}

		var earlier = c.Oriented.ToDictionary(e => e.Id, e => e.V, StringComparer.Ordinal);
		var input = ElkLayeredInput.From(c.Record.Input);
		input = input with { Edges = [.. input.Edges.Where(e => earlier.ContainsKey(e.Id))] };
		var graph = LayeredGraph.Build(input);
		foreach (var edge in graph.Edges)
		{
			edge.Reversed = graph.Nodes[edge.Tail].Id != earlier[edge.Id];
		}

		Layering.Run(graph);
		return [.. Enumerable.Range(0, graph.Nodes.Count)
			.Where(graph.IsLeaf)
			.GroupBy(i => graph.Nodes[i].Layer)
			.OrderBy(g => g.Key)
			.Select(g => (IReadOnlyList<string>)[.. g.Select(i => graph.Nodes[i].Id)])];
	}

	/// <summary>
	/// ELK's layers in the order <see cref="Ordering"/> gives them, with ELK's layer of each leaf and ELK's orientation
	/// of each edge whose ends ELK put in different layers. The other edges are left out.
	/// </summary>
	private static List<IReadOnlyList<string>> Order(ElkStageCase c)
	{
		if (!c.Layers.Any(l => l.Count > 1))
		{
			return [];
		}

		var earlier = c.Oriented.ToDictionary(e => e.Id, e => e.V, StringComparer.Ordinal);
		var input = ElkLayeredInput.From(c.Record.Input);
		input = input with { Edges = [.. input.Edges.Where(e => earlier.ContainsKey(e.Id))] };
		var graph = LayeredGraph.Build(input);
		foreach (var edge in graph.Edges)
		{
			edge.Reversed = graph.Nodes[edge.Tail].Id != earlier[edge.Id];
		}

		for (var i = 0; i < graph.Nodes.Count; i++)
		{
			if (graph.IsLeaf(i))
			{
				graph.Nodes[i].Layer = c.LayerOf.TryGetValue(graph.Nodes[i].Id, out var layer) ? layer : 0;
			}
		}

		Ordering.Run(graph);
		return [.. graph.Layers.Select(l => (IReadOnlyList<string>)[.. l.Where(v => !graph.IsDummy(v)).Select(v => graph.Nodes[v].Id)])];
	}

	/// <summary>The root's components in the order <see cref="ConnectedComponents"/> gives them, as ids of the root's children.</summary>
	private static List<IReadOnlyList<string>> Components(ElkStageCase c)
	{
		if (c.Components is null)
		{
			return [];
		}

		var graph = LayeredGraph.Build(ElkLayeredInput.From(c.Record.Input));
		return [.. ConnectedComponents.Run(graph, LayeredGraph.Root).Select(k => (IReadOnlyList<string>)[.. k.Select(i => graph.Nodes[i].Id)])];
	}

	private static CandidateLayout Layout(ElkStageCase c) =>
		ElkLayeredInput.Candidate(c.Record.Input, LayeredEngine.Run(ElkLayeredInput.From(c.Record.Input)));
}
