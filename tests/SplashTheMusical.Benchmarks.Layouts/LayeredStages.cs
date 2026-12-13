using System.Diagnostics;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The stages of the new engine, each measured inside whole layouts of a case with a reused scratch, because ELK's
/// processors change the graph and cannot run twice on it. <c>fill</c> is <see cref="RrkLayered.Fill(RrkGraph, LayeredInput, List{LayeredNode}, Dictionary{string, int}, Stack{ValueTuple{LayeredNode, int}})"/>,
/// <c>import</c> is <see cref="ElkGraphImporter"/>, <c>P1</c> to <c>P5</c> are ELK's five phases,
/// <c>before-P1</c> to <c>before-P5</c> and <c>after-P5</c> the intermediate processors of each graph in the slot
/// before each phase and after the last, <c>box</c> is <see cref="BoxLayoutProvider"/>, <c>export</c> is
/// <see cref="ElkGraphLayoutTransferrer"/>, and <c>output</c> is <see cref="RrkLayered.Layout"/>. A processor's stage is
/// the slot after the last phase its graph has passed, and P3, which the root runs for every graph of a run, passes
/// every graph of the run.
/// </summary>
internal static class LayeredStages
{
	public static readonly IReadOnlyList<string> Names =
		["fill", "import", "before-P1", "P1", "before-P2", "P2", "before-P3", "P3", "before-P4", "P4", "before-P5", "P5", "after-P5", "box", "export", "output"];

	private const int Fill = 0;
	private const int Import = 1;
	private const int BeforeP1 = 2;
	private const int AfterP5 = 12;
	private const int Box = 13;
	private const int Export = 14;
	private const int Output = 15;

	/// <summary>
	/// Each stage's bytes and nanoseconds per layout of the case: <paramref name="layouts"/> layouts after a warmup of as
	/// many and at least a second, so the JIT has compiled the engine's code at its last tier, all with one reused
	/// scratch. A stage the case does not reach has 0 for both.
	/// </summary>
	public static (long[] Bytes, double[] Nanoseconds) Measure(LayoutCase c, int layouts)
	{
		var meter = new StageMeter();
		var warmup = Stopwatch.StartNew();
		for (var i = 0; i < layouts || warmup.Elapsed < TimeSpan.FromSeconds(1); i++)
		{
			meter.Run(c);
		}

		meter.Clear();
		for (var i = 0; i < layouts; i++)
		{
			meter.Run(c);
		}

		var bytes = new long[Names.Count];
		var nanoseconds = new double[Names.Count];
		for (var s = 0; s < Names.Count; s++)
		{
			bytes[s] = meter.Bytes[s] / layouts;
			nanoseconds[s] = meter.Ticks[s] * (1e9 / Stopwatch.Frequency) / layouts;
		}

		return (bytes, nanoseconds);
	}

	/// <summary>Lays out a case as <see cref="RrkLayered.Run"/> does, and adds each stage's bytes and ticks to its totals.</summary>
	private sealed class StageMeter
	{
		public readonly long[] Bytes = new long[Names.Count];
		public readonly long[] Ticks = new long[Names.Count];

		private readonly DagreScratch _scratch = new();
		private readonly ProcessorObserver _observer;
		private int[] _phaseOf = [];
		private int _runPhase;
		private long _markBytes;
		private long _markTicks;

		public StageMeter() => _observer = Observed;

		public void Clear()
		{
			Array.Clear(Bytes);
			Array.Clear(Ticks);
		}

		public void Run(LayoutCase c)
		{
			foreach (var input in c.Layered)
			{
				RunOne(input);
			}
		}

		private void RunOne(LayeredInput input)
		{
			var buffers = _scratch.Rrk!;
			var rrk = buffers.Scratch;
			var graph = rrk.Graph;
			Mark();
			RrkLayered.Fill(graph, input, buffers.Nodes, buffers.Index, buffers.Pending);
			Add(Fill);
			var runs = graph.LayoutRuns();
			for (var i = 0; i < runs; i++)
			{
				var run = graph.Run(i);
				if (graph.IsBox(run))
				{
					rrk.Box.Layout(run);
					Add(Box);
					continue;
				}

				var model = rrk.Model;
				model.Reset();
				var lgraph = rrk.Importer.ImportGraph(graph, model, run);
				Add(Import);
				if (_phaseOf.Length < model.GraphCount)
				{
					_phaseOf = new int[model.GraphCount * 2];
				}

				Array.Clear(_phaseOf);
				_runPhase = 0;
				rrk.Layered.Observe(_observer);
				try
				{
					if (graph.Hierarchy(run) == HierarchyHandling.IncludeChildren)
					{
						rrk.Layered.DoCompoundLayout(model, lgraph);
					}
					else
					{
						rrk.Layered.DoLayout(model, lgraph);
					}
				}
				finally
				{
					rrk.Layered.StopObserving();
				}

				Add(AfterP5);
				rrk.Transferrer.ApplyLayout(model, graph, lgraph);
				Add(Export);
			}

			_ = RrkLayered.Layout(graph, buffers.Nodes, input);
			Add(Output);
		}

		private void Observed(int graph, LayoutProcessor processor)
		{
			var phase = processor switch
			{
				LayoutProcessor.DepthFirstCycleBreaker => 1,
				LayoutProcessor.NetworkSimplexLayerer => 2,
				LayoutProcessor.LayerSweepCrossingMinimizer or LayoutProcessor.TwoSidedGreedySwitch => 3,
				LayoutProcessor.BKNodePlacer => 4,
				LayoutProcessor.OrthogonalEdgeRouter => 5,
				_ => 0,
			};
			if (phase == 3)
			{
				_runPhase = 3;
			}

			if (phase > 0)
			{
				_phaseOf[graph] = phase;
				Add(BeforeP1 + phase * 2 - 1);
				return;
			}

			var passed = processor == LayoutProcessor.CompoundGraphPostprocessor ? 5 : Math.Max(_phaseOf[graph], _runPhase);
			Add(BeforeP1 + passed * 2);
		}

		private void Mark()
		{
			_markBytes = GC.GetAllocatedBytesForCurrentThread();
			_markTicks = Stopwatch.GetTimestamp();
		}

		private void Add(int stage)
		{
			var ticks = Stopwatch.GetTimestamp();
			var bytes = GC.GetAllocatedBytesForCurrentThread();
			Bytes[stage] += bytes - _markBytes;
			Ticks[stage] += ticks - _markTicks;
			_markBytes = bytes;
			_markTicks = ticks;
		}
	}
}
