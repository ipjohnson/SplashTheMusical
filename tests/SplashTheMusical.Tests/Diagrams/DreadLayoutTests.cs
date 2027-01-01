using System.Diagnostics;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <c>layout: dread</c>, and <c>elk</c> without an ELK engine, which <see cref="DreadLayoutEngine"/> lays out.
/// </summary>
public class DreadLayoutTests
{
	private const string Flowchart = """
		flowchart TD
		  A[Start] -->|go| B{Choice}
		  subgraph G [Group]
		    C[Inside] --> D((Round))
		  end
		  B -->|yes| C
		  B -- no --> G
		  D -.-> A
		""";

	private const string Boxes = """
		flowchart LR
		  A[Start] --> B[Load] --> C[Check]
		  C -->|ok| D[Save]
		  C -->|retry| B
		  A --> E[Log] --> D
		  D --> F[Done]
		""";

	private const string Nested = """
		flowchart TB
		  subgraph Outer
		    subgraph Inner
		      a --> b
		    end
		    c --> a
		  end
		  x --> x
		  x --> Inner
		  b -->|out| y
		""";

	private const string State = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Busy : start
		  state Busy {
		    [*] --> Working
		    Working --> Done
		  }
		  Busy --> [*]
		""";

	private const string Class = """
		classDiagram
		  Animal <|-- Dog : is
		  Animal "1" --> "*" Leg : has
		  class Dog {
		    +bark()
		  }
		""";

	private const string Er = """
		erDiagram
		  CUSTOMER ||--o{ ORDER : places
		  ORDER ||--|{ LINE-ITEM : contains
		""";

	private const string Requirement = """
		requirementDiagram
		  requirement test_req {
		    id: 1
		    text: the test text.
		    risk: high
		    verifymethod: test
		  }
		  element test_entity {
		    type: simulation
		  }
		  test_entity - satisfies -> test_req
		""";

	/// <summary>A cycle whose members sit in a group, so the graph's index lists the group's members before the first node.</summary>
	private const string Feedback = """
		flowchart LR
		  start[Start] --> work
		  subgraph G
		    work[Work] --> check[Check]
		  end
		  check --> start
		""";

	public static IEnumerable<string> Diagrams() => [Flowchart, State, Class, Er, Requirement];

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void EachGraphTypeIsDrawnByTheEngineWithNoWarning(string body)
	{
		var recorder = new Recorder();
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", body), new RenderOptions { Diagnostics = diagnostics });
		var builtIn = Mermaid.Default.RenderSvg(WithLayout("dread", body), new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Select(d => d.Message).Should().BeEmpty();
		recorder.Graphs.Should().HaveCount(1);
		svg.Should().NotBe(Mermaid.Default.RenderSvg(WithLayout("dagre", body)));
		builtIn.Should().NotBe(Mermaid.Default.RenderSvg(WithLayout("dagre", body)));
		SvgDocuments.Checked(builtIn);
	}

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void ElkWithoutAnElkEngineIsDrawnByTheEngine(string body)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var dread = Mermaid.Default.RenderSvg(WithLayout("dread", body));

		var svg = Mermaid.Default.RenderSvg(body, new RenderOptions { Diagnostics = diagnostics });

		svg.Should().Be(dread);
		Mermaid.Default.RenderSvg(WithLayout("elk", body)).Should().Be(dread);
		Mermaid.Default.RenderSvg(WithLayout("elk.box", body)).Should().Be(dread);
		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void ElkWithAnElkEngineIsDrawnByThatEngine(string body)
	{
		var engine = new ColumnElkEngine();

		// The enhanced layout of an ER diagram takes an ELK engine only when the diagram or the site names one.
		var look = new RenderOptions { Look = "mermaid" };

		var svg = new Mermaid(elkEngine: engine).RenderSvg(body, look);

		svg.Should().NotBe(Mermaid.Default.RenderSvg(body, look));
		svg.Should().NotBe(Mermaid.Default.RenderSvg(WithLayout("dagre", body), look));
	}

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void DagreForElkKeepsElkOnTheDagrePort(string body)
	{
		var mermaid = new Mermaid(new MermaidOptions { DagreForElk = true });

		// L3 sets the option, and compares the drawings of mermaid.js's layouts.
		var look = new RenderOptions { Look = "mermaid" };

		var svg = mermaid.RenderSvg(body, look);

		svg.Should().Be(Mermaid.Default.RenderSvg(WithLayout("dagre", body), look));
		mermaid.RenderSvg(WithLayout("dread", body), look).Should().Be(Mermaid.Default.RenderSvg(WithLayout("dread", body), look));
	}

	// x is narrower than the labels of the edges that enter it, so the engine widens it beyond its drawn box to hold their ports.
	private const string FanIn = """
		flowchart TD
		  a[First] -->|a long label| x[x]
		  b[Second] -->|another long label| x
		  c[Third] -->|a third long label| x
		  d[Fourth] -->|the fourth long label| x
		  x --> e[End] & f[Other end] & g[Last end]
		  x --> x
		""";

	public static IEnumerable<(string Body, int Edges)> BoxSources() =>
		[(Boxes, 7), (FanIn, 8), (FanIn.Replace("flowchart TD", "flowchart LR", StringComparison.Ordinal), 8), (FanIn.Replace("flowchart TD", "flowchart BT", StringComparison.Ordinal), 8)];

	[VerifyTest]
	[RowSource(nameof(BoxSources))]
	public void EveryEdgeBetweenBoxesRunsHorizontallyAndVerticallyAndIsDrawnSo(string body, int edges)
	{
		var recorder = new Recorder();
		var source = WithLayout("dread", body, "  flowchart:\n    curve: linear\n");
		new Mermaid(layoutEngines: [recorder]).RenderSvg(source);
		var root = Root(source);

		var problems = new List<string>();
		foreach (var edge in recorder.Graphs.Single().Edges)
		{
			for (var i = 1; i < edge.Points.Count; i++)
			{
				var (a, b) = (edge.Points[i - 1], edge.Points[i]);
				if (!Straight(a.X, a.Y, b.X, b.Y))
				{
					problems.Add($"{edge.Id}: the route runs from {a} to {b}");
				}
			}
		}

		// STM rounds each bend with short pieces, so the drawn path is held at its ends and its runs.
		foreach (var edge in root.Edges)
		{
			var points = FlowchartLabelSeparation.PathPoints(edge.PathData);
			for (var i = 1; i < points.Count; i++)
			{
				var (a, b) = (points[i - 1], points[i]);
				var end = i == 1 || i == points.Count - 1;
				if (!Straight(a.X, a.Y, b.X, b.Y) && (end || Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y) > Corner))
				{
					problems.Add($"{edge.Id}: ({a.X}, {a.Y}) to ({b.X}, {b.Y}) in {edge.PathData}");
				}
			}
		}

		root.Edges.Should().HaveCount(edges);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachEndOfAFanInIsOnItsNodesBox()
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", FanIn));
		var graph = recorder.Graphs.Single();

		var problems = new List<string>();
		foreach (var edge in graph.Edges)
		{
			foreach (var (node, point) in new[] { (edge.Source, edge.Points[0]), (edge.Target, edge.Points[^1]) })
			{
				var box = graph.Nodes[node];
				if (Math.Abs(point.X - box.X) > (box.Width / 2) + 0.5 || Math.Abs(point.Y - box.Y) > (box.Height / 2) + 0.5)
				{
					problems.Add($"{edge.Id} ends at {point}, beyond {box.Id} at ({box.X}, {box.Y}) of {box.Width} by {box.Height}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AFlowchartWithAGroupInAGroupASelfLoopAndAnEdgeToAGroupIsDrawn()
	{
		var source = WithLayout("dread", Nested);
		var diagnostics = new List<MermaidDiagnostic>();

		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics }));
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));

		diagnostics.Should().BeEmpty();
		var root = Root(source);
		var outer = root.Clusters.Single(c => c.Id == "Outer");
		var inner = root.Clusters.Single(c => c.Id == "Inner");
		(inner.Width > 0 && inner.Height > 0).Should().BeTrue();
		(inner.X >= outer.X && inner.X + inner.Width <= outer.X + outer.Width).Should().BeTrue($"{inner.X} {inner.Width} in {outer.X} {outer.Width}");
	}

	[VerifyTest]
	public void AHostsEngineNamedDreadComesFirst()
	{
		var grid = new GridLayoutEngine(GraphLayoutChoice.Dread);

		var svg = new Mermaid(layoutEngines: [grid]).RenderSvg(WithLayout("dread", Flowchart));

		grid.Graphs.Should().HaveCount(1);
		svg.Should().NotBe(Mermaid.Default.RenderSvg(WithLayout("dread", Flowchart)));
	}

	[VerifyTest]
	public void ACancelledTokenStopsTheLayout()
	{
		var graph = new LayoutGraph { Nodes = [new LayoutNode { Id = "a", Width = 10, Height = 10 }] };
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => DreadLayoutEngine.Instance.Layout(graph, source.Token));
		Throws<OperationCanceledException>(() => Mermaid.Default.RenderSvg(WithLayout("dread", Flowchart), null, source.Token));
	}

	[VerifyTest]
	[Trait("Category", "Deadline")]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	public void ATokenCancelledPartWayStopsTheLayout()
	{
		var watch = Stopwatch.StartNew();
		DreadLayoutEngine.Instance.Layout(Dense(300, 900));
		var full = watch.Elapsed;
		using var source = new CancellationTokenSource(full / 10);
		watch.Restart();

		Throws<OperationCanceledException>(() => DreadLayoutEngine.Instance.Layout(Dense(300, 900), source.Token));

		(watch.Elapsed < full / 2).Should().BeTrue($"the layout stopped after {watch.Elapsed} of {full}");
	}

	[VerifyTest]
	public void EachEdgeGivesTheEngineItsLineStyle()
	{
		var flowchart = new Recorder();
		var @class = new Recorder();
		new Mermaid(layoutEngines: [flowchart]).RenderSvg(WithLayout("dread", "flowchart LR\n  a --> b\n  b ==> c\n  c -.-> d\n  d ~~~ e\n  e --- f\n"));
		new Mermaid(layoutEngines: [@class]).RenderSvg(WithLayout("dread", "classDiagram\n  A <|-- B\n  B ..> C\n  C .. D\n"));

		var lines = new List<int>();
		foreach (var graph in new[] { flowchart.Graphs.Single(), @class.Graphs.Single() })
		{
			foreach (var edge in graph.Edges)
			{
				lines.Add(edge.Line);
			}
		}

		VerifyEquivalent(lines, [LayoutLine.Solid, LayoutLine.Thick, LayoutLine.Dotted, LayoutLine.Invisible, LayoutLine.Solid, LayoutLine.Solid, LayoutLine.Dashed, LayoutLine.Dashed]);
	}

	[VerifyTest]
	public void TheEngineGivesTheRendersTokenBackAfterTheLayout()
	{
		using var source = new CancellationTokenSource();
		var recorder = new Recorder { After = source.Cancel };

		Throws<OperationCanceledException>(() => new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", Flowchart), new RenderOptions { Limits = ResourceLimits.Unlimited }, source.Token));

		recorder.Graphs.Should().HaveCount(1);
	}

	[VerifyTest]
	public void EveryValueTheEngineWritesIsFinite()
	{
		foreach (var body in new[] { Flowchart, Boxes, Nested, State, Class, Er, Requirement })
		{
			var recorder = new Recorder();
			new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", body));
			var graph = recorder.Graphs.Single();
			var values = new List<double> { graph.Width, graph.Height };
			foreach (var node in graph.Nodes)
			{
				values.AddRange([node.X, node.Y]);
			}

			foreach (var group in graph.Groups)
			{
				values.AddRange([group.X, group.Y, group.Width, group.Height]);
			}

			foreach (var edge in graph.Edges)
			{
				foreach (var point in edge.Points)
				{
					values.AddRange([point.X, point.Y]);
				}

				foreach (var label in edge.Labels)
				{
					values.AddRange([label.X, label.Y]);
				}
			}

			values.TrueForAll(double.IsFinite).Should().BeTrue(body);
		}
	}

	private const string Transitions = """
		stateDiagram
		  [*] --> S1
		  S1 --> S2: long line using<br/>should work
		  S1 --> S3: long line using <br>should work
		  S1 --> S4: long line using \nshould work
		""";

	[VerifyTest]
	public void EachEdgeGivesTheEngineTheLengthsOfItsMarkers()
	{
		var flowchart = Recorded(Flowchart);
		var state = Recorded(State);
		var er = Recorded(Er);

		foreach (var edge in flowchart.Edges)
		{
			edge.SourceMarker.Should().Be(0);
			edge.TargetMarker.Should().Be(MarkerLengths.Of("arrow_point"));
		}

		foreach (var edge in state.Edges)
		{
			edge.SourceMarker.Should().Be(0);
			edge.TargetMarker.Should().Be(MarkerLengths.Of("arrow_barb"));
		}

		foreach (var edge in er.Edges)
		{
			edge.SourceMarker.Should().BeGreaterThan(0);
			edge.TargetMarker.Should().BeGreaterThan(0);
		}
	}

	[VerifyTest]
	public void EachTransitionLabelEndsBeforeItsArrowhead()
	{
		var graph = Recorded(Transitions);

		var labelled = 0;
		foreach (var edge in graph.Edges)
		{
			// The transition from the start state has a label of no size.
			if (edge.Labels is not [{ Height: > 0 } label])
			{
				continue;
			}

			labelled++;
			var end = edge.Points[^1];
			(label.Y + (label.Height / 2)).Should().BeLessThanOrEqualTo(end.Y - edge.TargetMarker + 1e-9);
		}

		labelled.Should().Be(3);
	}

	[VerifyTest]
	[Row("LR", 2, 24)]
	[Row("RL", 2, 24)]
	[Row("LR", 3, 16.5)]
	[Row("LR", 4, 11)]
	[Row("TB", 4, 24)]
	public void TheArrowsIntoAOneLineBoxEachHaveAPlaceOfTheirOwn(string direction, int arrows, double apart)
	{
		var graph = Recorded(Into(direction, "C[C]", arrows));

		var ends = Ends(graph, direction);
		ends.Should().HaveCount(arrows);
		for (var i = 1; i < ends.Count; i++)
		{
			(ends[i] - ends[i - 1]).Should().BeApproximately(apart, 0.01);
		}
	}

	[VerifyTest]
	[Row("C{C}", 3)]
	[Row("C((C))", 3)]
	[Row("C[C]", 6)]
	public void TheArrowsIntoAPointOrAFullSideMeet(string shape, int arrows)
	{
		var ends = Ends(Recorded(Into("LR", shape, arrows)), "LR");

		(ends[^1] - ends[0]).Should().BeApproximately(0, 0.01);
	}

	private static string Into(string direction, string shape, int arrows) =>
		$"flowchart {direction}\n  {shape}\n{string.Join('\n', Enumerable.Range(0, arrows).Select(i => $"  N{i} --> C"))}";

	// Where the graph's edges end along the side they arrive at, in order.
	private static List<double> Ends(LayoutGraph graph, string direction) =>
		graph.Edges.Select(edge => direction is "LR" or "RL" ? edge.Points[^1].Y : edge.Points[^1].X).Order().ToList();

	[VerifyTest]
	public void EntitiesStandNearerThanMermaidsDefaultUnderDagre()
	{
		var tight = ErWidth("layout: dread");

		tight.Should().Be(ErWidth("layout: dread, er: {nodeSpacing: 50}"));
		tight.Should().Be(ErWidth("layout: elk"));
		(ErWidth("layout: dread, er: {nodeSpacing: 140}") - tight).Should().BeApproximately(2 * 90, 0.01);
		ErWidth("layout: dagre").Should().Be(ErWidth("layout: dagre, er: {nodeSpacing: 140}"));
	}

	[VerifyTest]
	public void ASitesErNodeSpacingIsKept()
	{
		var er = MermaidValue.FromEntries(new() { ["nodeSpacing"] = MermaidValue.FromNumber(140) });
		var site = MermaidValue.FromEntries(new() { ["er"] = er });

		ErWidth("layout: dread", site).Should().Be(ErWidth("layout: dread, er: {nodeSpacing: 140}"));
	}

	// The width of an ER diagram of three entities side by side under the config.
	private static double ErWidth(string config, MermaidValue? site = null)
	{
		var svg = Mermaid.Default.RenderSvg($"---\nconfig: {{{config}}}\n---\nerDiagram\n  A ||--o{{ B : b\n  A ||--o{{ C : c\n  A ||--o{{ D : d", new RenderOptions { Look = "mermaid", SiteConfig = site });
		var from = svg.IndexOf("viewBox=\"", StringComparison.Ordinal) + 9;
		return double.Parse(svg[from..svg.IndexOf('"', from)].Split(' ')[2], System.Globalization.CultureInfo.InvariantCulture);
	}

	private static LayoutGraph Recorded(string body)
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", body), new RenderOptions { Look = "mermaid", Limits = ResourceLimits.Unlimited });
		return Single(recorder.Graphs);
	}

	// The most a piece of a rounded bend runs along x and y together.
	private const double Corner = 6;

	private static bool Straight(double ax, double ay, double bx, double by) => Math.Abs(ax - bx) < 0.01 || Math.Abs(ay - by) < 0.01;

	[VerifyTest]
	public void TheEngineGetsTheOrderTheAuthorWroteTheNodesAndEdgesIn()
	{
		var recorder = new Recorder();

		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", Feedback));

		var graph = Single(recorder.Graphs);
		graph.Nodes.Min(n => n.Declared).Should().BeGreaterThanOrEqualTo(0);
		VerifyEquivalent(graph.Nodes.OrderBy(n => n.Declared).Select(n => n.Id).ToList(), new List<string> { "start", "work", "check" });
		var edges = graph.Edges.ToDictionary(e => $"{graph.Nodes[e.Source].Id}>{graph.Nodes[e.Target].Id}", e => e.Declared);
		VerifyEquivalent(edges, new Dictionary<string, int> { ["start>work"] = 0, ["work>check"] = 1, ["check>start"] = 2 });
		graph.Nodes[0].Id.Should().NotBe("start");
	}

	[VerifyTest]
	public void TheEdgeWrittenLastOfACycleRunsBackAndTheFirstNodeStartsTheFlow()
	{
		var recorder = new Recorder();

		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", Feedback));

		var graph = Single(recorder.Graphs);
		var x = graph.Nodes.ToDictionary(n => n.Id, n => n.X);
		x["start"].Should().BeLessThan(x["work"]);
		x["work"].Should().BeLessThan(x["check"]);
	}

	[VerifyTest]
	public void AHostsGraphWithNoDeclaredOrderIsTakenInTheOrderOfItsIndex()
	{
		var graph = new LayoutGraph { Direction = LayoutDirection.LeftToRight };
		foreach (var id in new[] { "a", "b", "c" })
		{
			graph.Nodes.Add(new LayoutNode { Id = id, Width = 60, Height = 30 });
		}

		graph.Edges.Add(new LayoutEdge { Id = "e0", Source = 0, Target = 1 });
		graph.Edges.Add(new LayoutEdge { Id = "e1", Source = 1, Target = 2 });
		graph.Edges.Add(new LayoutEdge { Id = "e2", Source = 2, Target = 0 });

		DreadLayoutEngine.Instance.Layout(graph);

		graph.Nodes[0].X.Should().BeLessThan(graph.Nodes[1].X);
		graph.Nodes[1].X.Should().BeLessThan(graph.Nodes[2].X);
	}

	/// <summary>A seeded graph of <paramref name="nodes"/> boxes and <paramref name="edges"/> edges between boxes drawn at random.</summary>
	private static LayoutGraph Dense(int nodes, int edges)
	{
		var random = new Random(1);
		var graph = new LayoutGraph();
		for (var v = 0; v < nodes; v++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{v}", Width = 60, Height = 30 });
		}

		for (var e = 0; e < edges; e++)
		{
			graph.Edges.Add(new LayoutEdge { Id = $"e{e}", Source = random.Next(nodes), Target = random.Next(nodes) });
		}

		return graph;
	}

	internal static string WithLayout(string layout, string body, string more = "") =>
		$"---\nconfig:\n  layout: {layout}\n{more}---\n{body}";

	private static FlowchartDrawing Root(string source)
	{
		var document = Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var module = Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return ((FlowchartLayout)module.LayoutDocument(document, context)).Root;
	}

	/// <summary>An engine named <c>dread</c> that lays out with <see cref="DreadLayoutEngine"/> and keeps each graph it was given.</summary>
	private sealed class Recorder : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public Action? After { get; init; }

		public string Name => GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
			After?.Invoke();
		}
	}
}
