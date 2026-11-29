using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The stages of the layered engine in <c>src/SplashTheMusical.Layout/Layered</c> as entries of
/// <c>docs/layered-layout/stages.md</c>, scored by the measures of <see cref="ElkStageComparer"/> as the spikes are. Each
/// rollout step of <c>docs/layered-layout/design.md</c> adds its stage here.
/// </summary>
internal static class ElkEngineEntries
{
	public static readonly ElkStageEntry[] Entries =
	[
		new("S0", "engine: least source first", c => ElkStageComparer.Components(c, Components(c))),
		new(ElkStageComparer.WholeEngine, "engine: graphs without edges", c => c.Record.Input.Edges.Count > 0 ? null : ElkStageComparer.Whole(c, Layout(c))),
	];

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
