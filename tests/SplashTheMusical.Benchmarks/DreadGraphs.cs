using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The inputs <see cref="DreadLayout.Run"/> gets when <see cref="DreadRender.Mermaid"/> renders a case of the benchmark
/// set, one per layout of the render, so the engine can be measured alone on what a render gives it.
/// </summary>
internal static class DreadGraphs
{
	/// <summary>The cases of the benchmark set the layout benchmarks lay out.</summary>
	public static IEnumerable<string> Cases() =>
		from c in BenchmarkSet.Selected()
		where DreadRender.Types.Contains(c.Type)
		select c.Id;

	/// <summary>The input of each layout of a render of <paramref name="source"/> with <c>layout: dread</c>.</summary>
	public static IReadOnlyList<DreadInput> Inputs(string source) => Record(source).Inputs;

	/// <summary>The graph of each layout of a render of <paramref name="source"/> with <c>layout: dread</c>, as the engine laid it out.</summary>
	public static IReadOnlyList<LayoutGraph> Graphs(string source) => Record(source).Graphs;

	private static Recorder Record(string source)
	{
		var recorder = new Recorder();
		var mermaid = new Mermaid(DreadRender.Options, layoutEngines: [recorder]);
		_ = mermaid.RenderSvg(source);
		if (recorder.Inputs.Count == 0)
		{
			throw new InvalidOperationException("The render laid out nothing with layout: dread.");
		}

		return recorder;
	}

	/// <summary>Lays out every input of a case with <paramref name="scratch"/>, as a render's pooled scratch would.</summary>
	public static DreadResult Layout(IReadOnlyList<DreadInput> inputs, DreadScratch scratch, DreadOptions options)
	{
		DreadResult? last = null;
		for (var i = 0; i < inputs.Count; i++)
		{
			last = DreadLayout.Run(inputs[i], scratch, options);
		}

		return last!;
	}

	/// <summary>
	/// An engine that answers to <c>dread</c>, which a host's engine of that name does before the built-in one, and
	/// keeps each graph and its input before the built-in engine lays it out.
	/// </summary>
	private sealed class Recorder : ILayoutEngine
	{
		public List<DreadInput> Inputs { get; } = [];

		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Inputs.Add(DreadLayoutEngine.Input(graph, out _));
			Graphs.Add(graph);
			DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
		}
	}
}
