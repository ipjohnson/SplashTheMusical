using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams;
using DagreScratch = SplashTheMusical.Layout.Dagre.DagreScratch;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The bytes of DeathRattleDazzle, the engine <c>layout: dread</c> had until 2026-12-26 and which these tests give a
/// render as a host's engine of that name, once a <see cref="MermaidBufferPool"/> holds its buffers, on the flowcharts
/// of the benchmark set that the <c>render-dread</c> rows measure. The engine keeps every buffer in its
/// <see cref="DreadScratch"/>, so a layout with a scratch it used before allocates nothing, and the layout step of a render
/// allocates only the <see cref="DreadInput"/> that <see cref="DreadLayoutEngine"/> maps the graph to.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class DreadAllocationTests
{
	public static IEnumerable<string> Cases() => DreadGraphs.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void ALayoutWithAScratchItUsedBeforeAllocatesNothing(string id)
	{
		var inputs = DreadGraphs.Inputs(BenchmarkSet.Find(id).Source);
		var scratch = new DreadScratch();
		var options = new DreadOptions();

		var bytes = Allocations.Measure(() => DreadGraphs.Layout(inputs, scratch, options));

		bytes.Should().Be(0);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheLayoutStepWithAPooledScratchAllocatesOnlyTheEnginesInput(string id)
	{
		var graphs = DreadGraphs.Graphs(BenchmarkSet.Find(id).Source);
		var pool = new DagreScratch();

		var layout = Allocations.Measure(() =>
		{
			for (var i = 0; i < graphs.Count; i++)
			{
				DreadLayoutEngine.Instance.LayoutWith(graphs[i], pool, default);
			}
		});
		var input = Allocations.Measure(() =>
		{
			for (var i = 0; i < graphs.Count; i++)
			{
				_ = DreadLayoutEngine.Input(graphs[i], out _);
			}
		});

		input.Should().BeGreaterThan(0);
		layout.Should().Be(input);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void ASecondRenderWithLayoutDreadAllocatesNoMoreThanWithAnEngineThatKeepsItsBuffers(string id)
	{
		var source = BenchmarkSet.Find(id).Source;
		var pooled = new Mermaid(DreadRender.Options, layoutEngines: [DreadLayoutEngine.Instance], bufferPool: new MermaidBufferPool(maxRetained: 1));
		var kept = new Mermaid(DreadRender.Options, layoutEngines: [new KeptBuffers()], bufferPool: new MermaidBufferPool(maxRetained: 1));
		pooled.RenderSvg(source).Should().Be(kept.RenderSvg(source));

		var second = Allocations.Measure(() => pooled.RenderSvg(source));
		var withKeptBuffers = Allocations.Measure(() => kept.RenderSvg(source));

		// Both renders are given a host's engine. The seam's call of DeathRattleDazzle with the render's pool holds the
		// pool in a closure of its own, 32 B, which its call of any other engine does not make.
		second.Should().BeGreaterThan(0);
		second.Should().BeLessThanOrEqualTo(withKeptBuffers + 32);
	}

	/// <summary>The built-in engine as a host's engine of the name <c>dread</c>, with buffers it keeps for its lifetime.</summary>
	private sealed class KeptBuffers : ILayoutEngine
	{
		private readonly DagreScratch _scratch = new();

		public string Name => GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => DreadLayoutEngine.Instance.LayoutWith(graph, _scratch, cancellationToken);
	}
}
