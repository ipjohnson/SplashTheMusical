using System.Diagnostics;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.DeathRattleDazzle;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <c>layout: dread</c>, and <c>elk</c> without an ELK engine, which <see cref="DreadLayoutEngine"/> lays out with the
/// DeathRattleDazzle engine.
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

	/// <summary>The example of the collapse prototype: nested groups and a feedback edge from alerts to the operator.</summary>
	private const string Shop = """
		flowchart LR
		  user([Shopper]) --> cdn[CDN]
		  admin([Operator]) --> console[Admin console]
		  cdn --> web
		  cdn --> mobileApi

		  subgraph edge[Edge]
		    subgraph frontends[Front ends]
		      web[Web storefront]
		      mobileApi[Mobile API]
		      console
		    end
		    gateway[API gateway]
		    auth[Auth service]
		  end

		  web --> gateway
		  mobileApi --> gateway
		  console --> gateway
		  gateway --> auth

		  subgraph commerce[Commerce]
		    subgraph catalogue[Catalogue]
		      products[Product service]
		      search[Search service]
		      pricing[Pricing service]
		      productDb[(Product DB)]
		      searchIndex[(Search index)]
		    end
		    subgraph ordering[Ordering]
		      cart[Cart service]
		      checkout[Checkout service]
		      orders[Order service]
		      orderDb[(Order DB)]
		      cartCache[(Cart cache)]
		    end
		    subgraph payments[Payments]
		      payment[Payment service]
		      fraud[Fraud check]
		      ledger[(Ledger)]
		    end
		  end

		  gateway --> products
		  gateway --> search
		  gateway --> cart
		  gateway --> checkout
		  gateway --> orders
		  products --> productDb
		  products --> pricing
		  search --> searchIndex
		  products -->|reindex| searchIndex
		  cart --> cartCache
		  cart --> pricing
		  checkout --> cart
		  checkout --> orders
		  checkout --> payment
		  orders --> orderDb
		  payment --> fraud
		  payment --> ledger

		  subgraph fulfilment[Fulfilment]
		    subgraph warehouse[Warehouse]
		      inventory[Inventory service]
		      picking[Picking]
		      packing[Packing]
		      stockDb[(Stock DB)]
		    end
		    subgraph delivery[Delivery]
		      shipping[Shipping service]
		      carriers[Carrier adapters]
		      tracking[Tracking]
		    end
		  end

		  orders --> inventory
		  inventory --> stockDb
		  inventory --> picking
		  picking --> packing
		  packing --> shipping
		  shipping --> carriers
		  carriers --> tracking
		  products --> inventory

		  subgraph platform[Platform]
		    subgraph messaging[Messaging]
		      bus{{Event bus}}
		      dlq[(Dead letters)]
		    end
		    subgraph observe[Observability]
		      logs[Logs]
		      metrics[Metrics]
		      alerts[Alerting]
		    end
		    subgraph notify[Notifications]
		      email[Email]
		      sms[SMS]
		      push[Push]
		    end
		  end

		  orders -->|order placed| bus
		  payment -->|paid| bus
		  shipping -->|shipped| bus
		  tracking -->|delivered| bus
		  bus --> email
		  bus --> sms
		  bus --> push
		  bus --> dlq
		  bus --> metrics
		  gateway --> logs
		  orders --> logs
		  payment --> logs
		  metrics --> alerts
		  logs --> alerts
		  alerts --> admin
		""";

	/// <summary>The most a frame may run past its last member across the ranks, beyond its padding and border gap.</summary>
	private const double FrameSlack = 60;

	public static IEnumerable<string> Diagrams() => [Flowchart, State, Class, Er, Requirement];

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void EachGraphTypeIsDrawnByTheEngineWithNoWarning(string body)
	{
		var recorder = new Recorder();
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", body), new RenderOptions { Diagnostics = diagnostics });
		var builtIn = Mermaid.Default.RenderSvg(WithLayout("dread", body), new RenderOptions { Diagnostics = diagnostics });

		// The recorder lays out with DeathRattleDazzle, and the built-in engine of the name is the one on pele's
		// pipeline, so the two drawings differ.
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

		var svg = new Mermaid(elkEngine: engine).RenderSvg(body);

		svg.Should().NotBe(Mermaid.Default.RenderSvg(body));
		svg.Should().NotBe(Mermaid.Default.RenderSvg(WithLayout("dagre", body)));
	}

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void DagreForElkKeepsElkOnTheDagrePort(string body)
	{
		var mermaid = new Mermaid(new MermaidOptions { DagreForElk = true });

		var svg = mermaid.RenderSvg(body);

		svg.Should().Be(Mermaid.Default.RenderSvg(WithLayout("dagre", body)));
		mermaid.RenderSvg(WithLayout("dread", body)).Should().Be(Mermaid.Default.RenderSvg(WithLayout("dread", body)));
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
	public void TheEngineWidensANodeBeyondItsDrawnBoxAndEachEndIsKeptOnTheBox()
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", FanIn));
		var graph = recorder.Graphs.Single();
		var x = graph.Nodes.FindIndex(n => n.Id == "x");

		var drawn = DreadLayout.Run(DreadLayoutEngine.Input(graph, out _), new DreadScratch(), new DreadOptions());

		drawn.NodeWidth[x].Should().BeGreaterThan(graph.Nodes[x].Width);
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
			var input = DreadLayoutEngine.Input(graph, out _);
			for (var e = 0; e < graph.Edges.Count; e++)
			{
				input.EdgeLine[e].Should().Be(graph.Edges[e].Line);
				lines.Add(input.EdgeLine[e]);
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

	// The class, ER and requirement sources are trees, which the engine lays out by its tree path, which has no bound.
	public static IEnumerable<string> Layered() => [Flowchart, State];

	[VerifyTest]
	[RowSource(nameof(Layered))]
	public void AGraphOverTheEnginesBoundIsLaidOutWithDagreWithAWarning(string body)
	{
		// DeathRattleDazzle has the bound, so the render is given it as a host's engine of the name.
		var mermaid = new Mermaid(layoutEngines: [DreadLayoutEngine.Instance], bufferPool: new MermaidBufferPool(maxRetained: 1));
		var source = WithLayout("dread", body);
		mermaid.RenderSvg(source);
		var scratch = mermaid.BufferPool.Rent();
		NotNull(scratch.Dagre.Engine(() => throw new InvalidOperationException("The render kept no engine buffers.")) as DreadLayoutEngine.DreadBuffers).Options.MostItems = 1;
		mermaid.BufferPool.Return(scratch);
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = mermaid.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		warning.Severity.Should().Be(DiagnosticSeverity.Warning);
		warning.Message.Should().Contain("The layout dread would make ");
		warning.Message.Should().Contain("over its bound of 1, so the diagram is laid out with dagre.");
		svg.Should().Be(Mermaid.Default.RenderSvg(WithLayout("dagre", body)));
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
	public void EachTransitionLabelKeepsALabelLiftBeyondItsArrowhead()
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
			(label.Y + (label.Height / 2)).Should().BeLessThanOrEqualTo(end.Y - edge.TargetMarker - DreadRoutes.LabelLift + 1e-9);
		}

		labelled.Should().Be(3);
	}

	[VerifyTest]
	[Row("LR", true)]
	[Row("RL", true)]
	[Row("TD", false)]
	[Row("BT", false)]
	public void ARequestAndReplySpreadAroundAlignedLabels(string direction, bool horizontal)
	{
		var graph = Recorded($$"""
			flowchart {{direction}}
			  A[Browser] -->|POST /login| B[API gateway]
			  B -.->|200 OK| A
			""");
		var request = graph.Edges[0];
		var reply = graph.Edges[1];
		request.Points.Should().HaveCount(6);
		reply.Points.Should().HaveCount(6);
		var a = request.Labels[0];
		var b = reply.Labels[0];
		(horizontal ? a.X : a.Y).Should().Be(horizontal ? b.X : b.Y);
		var spread = horizontal ? b.Y - a.Y : b.X - a.X;
		spread.Should().BeGreaterThan(horizontal ? (a.Height + b.Height) / 2 : (a.Width + b.Width) / 2);
		var start = request.Points[0];
		var end = reply.Points[^1];
		(horizontal ? end.Y - start.Y : end.X - start.X).Should().Be(12);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("RL")]
	public void AWiderReplyGetsRoomForBothTurnsWithoutWideningTheNextGap(string direction)
	{
		var recorder = new Recorder();
		var source = $$"""
			---
			animation: auto
			config:
			  theme: default
			  layout: dread
			---
			flowchart {{direction}}
			  Client[Browser] -->|request| API[API gateway]
			  API -->|query| DB[(Database)]
			  DB -.->|rows| API
			  API -.->|response| Client
			""";
		new Mermaid(layoutEngines: [recorder]).RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Unlimited });
		var graph = Single(recorder.Graphs);
		var request = graph.Edges[0];
		var query = graph.Edges[1];
		var reply = graph.Edges[3];
		foreach (var edge in graph.Edges)
		{
			edge.Points.Should().HaveCount(6);
			Math.Abs(edge.Points[^1].X - edge.Points[^2].X).Should().BeGreaterThanOrEqualTo(edge.TargetMarker + 4);
		}

		reply.Labels[0].X.Should().Be(request.Labels[0].X);
		query.Labels[0].X.Should().Be(graph.Edges[2].Labels[0].X);
		// The first gap needs a 19px marker run and 14px beside the label on each side.
		// The second already fits with the standard rank spacing and label room.
		Math.Abs(request.Points[^1].X - request.Points[0].X).Should().Be(reply.Labels[0].Width + 66);
		Math.Abs(query.Points[^1].X - query.Points[0].X).Should().Be(graph.RankSpacing + query.Labels[0].Width + query.TargetMarker + 8);
	}

	[VerifyTest]
	[Row("LR", true)]
	[Row("RL", true)]
	[Row("TD", false)]
	[Row("BT", false)]
	public void ABypassKeepsBothAnswersBesideTheDecision(string direction, bool horizontal)
	{
		var graph = Recorded($$"""
			flowchart {{direction}}
			  Cart[Cart] --> Check{Signed in?}
			  Check -->|yes| Pay[Payment]
			  Check -->|no| Login[Sign in]
			  Login --> Pay
			  Pay --> Done([Order placed])
			""");
		var direct = graph.Edges[1];
		var branch = graph.Edges[2];
		var join = graph.Edges[3];
		direct.Points.Should().HaveCount(6);
		branch.Points.Should().HaveCount(4);
		join.Points.Should().HaveCount(4);
		var yes = direct.Labels[0];
		var no = branch.Labels[0];
		(horizontal ? yes.X : yes.Y).Should().Be(horizontal ? no.X : no.Y);
		var a = direct.Points[^1];
		var b = join.Points[^1];
		Math.Abs(horizontal ? a.Y - b.Y : a.X - b.X).Should().Be(16);
	}

	private static LayoutGraph Recorded(string body)
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", body), new RenderOptions { Limits = ResourceLimits.Unlimited });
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

		var input = DreadLayoutEngine.Input(graph, out _);
		DreadLayoutEngine.Instance.Layout(graph);

		VerifyEquivalent(input.NodeDeclared, new[] { 0, 1, 2 });
		VerifyEquivalent(input.EdgeDeclared, new[] { 0, 1, 2 });
		graph.Nodes[0].X.Should().BeLessThan(graph.Nodes[1].X);
		graph.Nodes[1].X.Should().BeLessThan(graph.Nodes[2].X);
	}

	[VerifyTest]
	public void TheShopExamplesFramesEndNearTheirLastMember()
	{
		var recorder = new Recorder();

		new Mermaid(layoutEngines: [recorder]).RenderSvg(WithLayout("dread", Shop));

		var graph = Single(recorder.Graphs);
		graph.Height.Should().BeLessThan(2600);
		var x = graph.Nodes.ToDictionary(n => n.Id, n => n.X);
		x["admin"].Should().BeLessThan(x["alerts"]);
		var problems = new List<string>();
		for (var g = 0; g < graph.Groups.Count; g++)
		{
			var group = graph.Groups[g];
			var last = double.NegativeInfinity;
			foreach (var v in group.Nodes)
			{
				last = Math.Max(last, graph.Nodes[v].Y + (graph.Nodes[v].Height / 2));
			}

			foreach (var inner in group.Groups)
			{
				last = Math.Max(last, graph.Groups[inner].Y + (graph.Groups[inner].Height / 2));
			}

			var past = group.Y + (group.Height / 2) - last;
			if (past > FrameSlack)
			{
				problems.Add($"{group.Id} ends {past} past its last member");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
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
