using System.Text;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using DagreGraph = SplashTheMusical.Layout.Dagre.LayoutGraph;

namespace SplashTheMusical.Tests;

/// <summary>
/// The token and <see cref="ResourceLimits.RenderDeadline"/> during layout and drawing. The diagram is a flowchart of 200
/// nodes and 1,400 edges, each from one of the 16 nodes before its head.
/// </summary>
public class LayoutCancellationTests
{
	private const int Nodes = 200;
	private const int Edges = 1_400;

	/// <summary>The dagre port's ordering phase, which runs after ranking and before positioning.</summary>
	private const string OrderPhase = "SplashTheMusical.Layout.Dagre.Order.";

	private const string DagrePort = "SplashTheMusical.Layout.Dagre.";

	/// <summary>The layered engine's stage of the ordering.</summary>
	private const string EngineOrdering = "SplashTheMusical.Layout.Layered.Ordering.";

	private const string Engine = "SplashTheMusical.Layout.Layered.";

	/// <summary>The dense flowchart with <c>layout: dagre</c>, which the dagre port lays out.</summary>
	private static readonly MermaidDocument Dense = Mermaid.Default.Parse(DenseFlowchart("dagre"), new ParseOptions { Limits = ResourceLimits.Unlimited });

	/// <summary>The dense flowchart at the default <c>layout</c>, which the layered engine lays out.</summary>
	private static readonly MermaidDocument DenseElk = Mermaid.Default.Parse(DenseFlowchart(null), new ParseOptions { Limits = ResourceLimits.Unlimited });

	[Test]
	public void ATokenCancelledDuringTheEnginesOrderingThrowsAtTheNextCheckOfTheEngine()
	{
		using var source = new CancellationTokenSource();
		var clock = new PhaseClock(EngineOrdering, _ => source.Cancel());

		var thrown = Throws<OperationCanceledException>(
			() => Mermaid.Default.RenderSvg(DenseElk, new RenderOptions { Limits = Limits(clock) }, source.Token));

		Verify(() => thrown.CancellationToken == source.Token);
		Verify(clock.Triggered);
		Verify(() => clock.ReadsAfterTrigger == 0);
		Verify(thrown.StackTrace!.Contains(Engine, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	[Test]
	public void ADeadlineOfAFewMillisecondsStopsTheDiagramInTheEngine()
	{
		var clock = new PhaseClock(Engine, c => c.Step = TimeSpan.FromMilliseconds(1));
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromMilliseconds(3), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(DenseElk, new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
		Verify(thrown.StackTrace!.Contains(Engine, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	[Test]
	public void TheDenseFlowchartHasTheNodesAndEdgesItSays()
	{
		var flowchart = (FlowchartDocument)Dense;

		Verify(() => flowchart.Nodes.Count == Nodes);
		Verify(() => flowchart.Edges.Count == Edges);
	}

	[Test]
	public void ATokenCancelledDuringTheDagreOrderingThrowsAtTheNextCheckOfThePort()
	{
		using var source = new CancellationTokenSource();
		var clock = new PhaseClock(OrderPhase, _ => source.Cancel());
		var full = ReadsOfAWholeRender();

		var thrown = Throws<OperationCanceledException>(
			() => Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = Limits(clock) }, source.Token));

		Verify(() => thrown.CancellationToken == source.Token);
		Verify(clock.Triggered);
		Verify(() => clock.ReadsAfterTrigger == 0);
		Verify(thrown.StackTrace!.Contains(DagrePort, StringComparison.Ordinal), $"{thrown.StackTrace}");
		Verify(() => clock.Reads * 2 < full);
	}

	[Test]
	public void ATokenCancelledFromAnotherThreadDuringTheDagreOrderingStopsTheRenderThere()
	{
		using var source = new CancellationTokenSource();
		using var entered = new ManualResetEventSlim();
		using var cancelled = new ManualResetEventSlim();
		var canceller = Task.Run(() =>
		{
			if (entered.Wait(TimeSpan.FromSeconds(30)))
			{
				source.Cancel();
				cancelled.Set();
			}
		});

		// The render thread waits in the clock read until the other thread has cancelled, so the next check sees it.
		var clock = new PhaseClock(OrderPhase, _ =>
		{
			entered.Set();
			cancelled.Wait(TimeSpan.FromSeconds(30));
		});

		var thrown = Throws<OperationCanceledException>(
			() => Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = Limits(clock) }, source.Token));
		canceller.Wait(TimeSpan.FromSeconds(30));

		Verify(() => cancelled.IsSet);
		Verify(() => thrown.CancellationToken == source.Token);
		Verify(() => clock.ReadsAfterTrigger == 0);
		Verify(thrown.StackTrace!.Contains(DagrePort, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	[Test]
	public void TheDefaultDeadlinePassedDuringTheDagreOrderingThrowsTheResourceLimit()
	{
		var clock = new PhaseClock(OrderPhase, c => c.Step = TimeSpan.FromSeconds(1));

		var thrown = Throws<MermaidResourceLimitException>(
			() => Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = ResourceLimits.Default with { TimeProvider = clock } }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
		Verify(() => thrown.LimitValue == 5_000);
		Verify(() => clock.ReadsAfterTrigger == 6);
		Verify(thrown.StackTrace!.Contains(DagrePort, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	[Test]
	public void ADeadlineOfAFewMillisecondsStopsTheDiagramInTheDagrePort()
	{
		var clock = new PhaseClock(DagrePort, c => c.Step = TimeSpan.FromMilliseconds(1));
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromMilliseconds(3), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
		Verify(() => thrown.LimitValue == 3);
		Verify(thrown.StackTrace!.Contains(DagrePort, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	[Test]
	public void UnlimitedWithATokenThatIsNeverCancelledDrawsTheWholeDiagram()
	{
		using var source = new CancellationTokenSource();
		var options = new RenderOptions { Limits = ResourceLimits.Unlimited };

		var svg = Mermaid.Default.RenderSvg(Dense, options, source.Token);

		Verify(() => svg == Mermaid.Default.RenderSvg(Dense, options));
		Verify(() => Count(svg, "data-edge=\"true\"") == Edges);
		Verify(() => Count(svg, "<g class=\"node default\"") == Nodes);
	}

	[Test]
	public void ALimitOnTheNodesAfterLayoutCountsTheDummyNodesOfLongEdges()
	{
		var limits = ResourceLimits.Unlimited with { MaxNodesAfterLayout = Nodes };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.MaxNodesAfterLayout));
		Verify(() => thrown.ObservedValue > Nodes);
		Verify(() => thrown.LimitValue == Nodes);
		var drawn = Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = limits with { MaxNodesAfterLayout = (int)thrown.ObservedValue } });
		Verify(() => Count(drawn, "data-edge=\"true\"") == Edges);
	}

	[Test]
	public void TheNodesOfEveryDagreGraphOfARenderCountTowardsTheLimit()
	{
		const string Source = "---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  subgraph S\n    direction LR\n    a --> b --> c\n  end\n  x --> y --> z\n";
		var document = (FlowchartDocument)Mermaid.Default.Parse(Source);
		var context = new DiagramRenderContext(
			MermaidConfig.Resolve(null, document, document.DiagramType),
			"mermaid",
			TextMeasurer.Default,
			IconRegistry.Default,
			[],
			ResourceLimits.Unlimited)
		{
			RecordDagreInputs = true,
		};
		var inputs = new FlowchartModule().Layout(document, context).DagreInputs;
		var sum = 0;
		foreach (var input in inputs)
		{
			var g = DagreLayout.BuildLayoutGraph(input);
			DagreLayout.RunRankPhases(g);
			DagreLayout.RunOrderPhases(g);
			sum += g.NodeCount;
		}

		Verify(() => inputs.Count == 2);
		var thrown = Throws<MermaidResourceLimitException>(
			() => Mermaid.Default.RenderSvg(document, new RenderOptions { Limits = ResourceLimits.Unlimited with { MaxNodesAfterLayout = sum - 1 } }));
		Verify(() => thrown.ObservedValue == sum);
		Mermaid.Default.RenderSvg(document, new RenderOptions { Limits = ResourceLimits.Unlimited with { MaxNodesAfterLayout = sum } });
	}

	[Test]
	public void RenderSvgOfASourceGivesTheParseAndTheRenderOneDeadline()
	{
		var clock = new ManualClock();
		var module = new SlowModule(clock, TimeSpan.FromSeconds(3));
		var mermaid = new Mermaid(modules: [module]);
		var options = new RenderOptions { Limits = ResourceLimits.Default with { TimeProvider = clock } };

		var document = mermaid.Parse("slow", new ParseOptions { Limits = options.Limits });
		mermaid.RenderSvg(document, options);
		var thrown = Throws<MermaidResourceLimitException>(() => mermaid.RenderSvg("slow", options));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
	}

	[Test]
	public void ALiveCheckLeavesTheDagreLayoutAsItIs()
	{
		var input = DagreGraphs.Flowchart(300);
		var calls = 0;
		var nodes = -1;
		var check = new LayoutCheck(() => calls++, count => nodes = count);

		var plain = DagreLayout.Run(input);
		var checkedLayout = DagreLayout.Run(input, check);

		Verify(() => Positions(checkedLayout) == Positions(plain));
		Verify(() => calls > 10);
		Verify(() => nodes > 300);
	}

	[Test]
	public void ACheckThatThrowsStopsTheDagrePort()
	{
		var input = DagreGraphs.Flowchart(1_000);
		var calls = 0;
		var check = new LayoutCheck(() =>
		{
			if (++calls == 5)
			{
				throw new OperationCanceledException();
			}
		});

		var thrown = Throws<OperationCanceledException>(() => DagreLayout.Run(input, check));

		Verify(() => calls == 5);
		Verify(thrown.StackTrace!.Contains(DagrePort, StringComparison.Ordinal), $"{thrown.StackTrace}");
	}

	private static ResourceLimits Limits(TimeProvider clock) =>
		ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromHours(1), TimeProvider = clock };

	/// <summary>The clock reads of a whole render of the dense flowchart.</summary>
	private static int ReadsOfAWholeRender()
	{
		var clock = new PhaseClock(null, _ => { });
		Mermaid.Default.RenderSvg(Dense, new RenderOptions { Limits = Limits(clock) });
		return clock.Reads;
	}

	private static string Positions(DagreGraph g)
	{
		var text = new StringBuilder();
		foreach (var v in g.Nodes())
		{
			var node = g.Node(v);
			text.Append(g.Name(v)).Append(' ').Append(node.X).Append(' ').Append(node.Y).Append('\n');
		}

		foreach (var e in g.Edges())
		{
			foreach (var (x, y) in g.Edge(e).Points ?? [])
			{
				text.Append(x).Append(',').Append(y).Append(' ');
			}

			text.Append('\n');
		}

		return text.ToString();
	}

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var i = text.IndexOf(part, StringComparison.Ordinal); i >= 0; i = text.IndexOf(part, i + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}

	/// <summary>
	/// <see cref="Nodes"/> nodes and <see cref="Edges"/> edges: seven edges into each node after the first, each from one
	/// of the 16 nodes before it, as <see cref="DagreGraphs"/> keeps its edges between nearby nodes.
	/// </summary>
	/// <param name="layout">The <c>layout</c> its front matter sets, or null for none.</param>
	private static string DenseFlowchart(string? layout)
	{
		var state = unchecked(2654435761u * Nodes) | 1;
		int Next(int bound)
		{
			state ^= state << 13;
			state ^= state >> 17;
			state ^= state << 5;
			return (int)(state % (uint)bound);
		}

		var source = new StringBuilder(layout is null ? "" : "---\nconfig:\n  layout: " + layout + "\n---\n").Append("flowchart TD\n");
		var edges = 0;
		for (var i = 1; i < Nodes; i++)
		{
			for (var k = 0; k < 7 && edges < Edges; k++, edges++)
			{
				source.Append("  n").Append(i - 1 - Next(Math.Min(i, 16))).Append(" --> n").Append(i).Append('\n');
			}
		}

		for (; edges < Edges; edges++)
		{
			source.Append("  n").Append(Next(Nodes - 1)).Append(" --> n").Append(Nodes - 1).Append('\n');
		}

		return source.ToString();
	}

	/// <summary>
	/// A clock that stands still until it is first read from a method whose frame starts with the phase, then calls the
	/// trigger, and from then on moves by <see cref="Step"/> on each read. With no phase it only counts its reads.
	/// </summary>
	private sealed class PhaseClock(string? phase, Action<PhaseClock> trigger) : TimeProvider
	{
		private long _now;

		public int Reads { get; private set; }

		public bool Triggered { get; private set; }

		public int ReadsAfterTrigger { get; private set; }

		public TimeSpan Step { get; set; }

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp()
		{
			Reads++;
			if (Triggered)
			{
				ReadsAfterTrigger++;
				return _now += Step.Ticks;
			}

			if (phase is not null && Environment.StackTrace.Contains(phase, StringComparison.Ordinal))
			{
				Triggered = true;
				trigger(this);
			}

			return _now;
		}
	}

	private sealed class ManualClock : TimeProvider
	{
		public long Now { get; set; }

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp() => Now;
	}

	private sealed class SlowDocument : MermaidDocument
	{
		public override string DiagramType => "slow";
	}

	/// <summary>A host's module whose parse and layout each move the clock on, and whose layout checks the deadline as a core module does.</summary>
	private sealed class SlowModule(ManualClock clock, TimeSpan each) : DiagramModule<SlowDocument, DiagramLayout>
	{
		public override string DiagramType => "slow";

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("slow", StringComparison.Ordinal);

		public override SlowDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
		{
			clock.Now += each.Ticks;
			return new SlowDocument();
		}

		public override void Write(SlowDocument document, StringBuilder output) => output.Append("slow\n");

		public override DiagramLayout Layout(SlowDocument document, DiagramRenderContext context)
		{
			clock.Now += each.Ticks;
			return new DiagramLayout(10, 10);
		}

		public override void Render(SlowDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context)
		{
		}
	}
}
