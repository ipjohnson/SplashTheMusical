using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A host's <see cref="ILayoutEngine"/>, which a diagram's <c>layout</c> names, laid out by <see cref="GridLayoutEngine"/>.</summary>
public class HostLayoutEngineTests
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

	public static IEnumerable<string> Diagrams() => [Flowchart, State, Class, Er, Requirement];

	[VerifyTest]
	[RowSource(nameof(Diagrams))]
	public void TheDiagramIsDrawnWhereTheEngineNamedByLayoutPutIt(string body)
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", body), engine);

		engine.Graphs.Should().HaveCount(1);
		VerifyPlaced(root, engine.Graphs[0]);
	}

	[VerifyTest]
	public void AFlowchartGivesTheEngineItsGroupLabelsSpacingAndAnEdgeToTheGroupsBorder()
	{
		var engine = new GridLayoutEngine("grid");

		Root(WithLayout("grid", Flowchart), engine);

		var graph = engine.Graphs[0];
		var group = graph.Groups.Single();
		group.Id.Should().Be("G");
		group.Nodes.Select(n => graph.Nodes[n].Id).Should().Equal(new[] { "C", "D" });
		group.LabelWidth.Should().BeGreaterThan(0);
		group.LabelHeight.Should().BeGreaterThan(0);
		group.Padding.Should().Be(24);
		graph.Direction.Should().Be(LayoutDirection.TopToBottom);
		graph.NodeSpacing.Should().Be(50);
		graph.RankSpacing.Should().Be(50);
		graph.Nodes.Single(n => n.Id == "D").Outline!.Should().HaveCount(24);
		graph.Nodes.Single(n => n.Id == "A").Outline.Should().BeNull();
		var toGroup = graph.Edges.Single(e => e.TargetGroup >= 0);
		graph.Nodes[toGroup.Source].Id.Should().Be("B");
		graph.Groups[toGroup.TargetGroup].Id.Should().Be("G");
		toGroup.Target.Should().Be(-1);
		graph.Edges.Single(e => e.Labels[0].Width > 0 && e.Target >= 0 && graph.Nodes[e.Target].Id == "B").Labels[0].Placement.Should().Be(LayoutLabelPlacement.Center);
	}

	[VerifyTest]
	public void AClassRelationsMultiplicitiesAreHeadAndTailLabels()
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", Class), engine);

		var edge = engine.Graphs[0].Edges.Single(e => e.Labels.Count == 3);
		edge.Labels.Select(l => l.Placement).Should().Equal(new[] { LayoutLabelPlacement.Center, LayoutLabelPlacement.Tail, LayoutLabelPlacement.Head });
		edge.Labels.All(l => l.Width > 0).Should().BeTrue();
		root.Edges.Single(e => e.Id == edge.Id).Label!.HasText.Should().BeTrue();
	}

	[VerifyTest]
	public void AFlowchartsLinearEdgeRunsThroughTheEnginesBend()
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", Flowchart, "  flowchart:\n    curve: linear\n"), engine);

		var graph = engine.Graphs[0];
		var edge = graph.Edges.Single(e => e.Source >= 0 && e.Target >= 0 && graph.Nodes[e.Source].Id == "A");
		var bend = edge.Points[1];
		var path = root.Edges.Single(e => e.Id == edge.Id).PathData;
		path.Should().Contain(Number(bend.X) + "," + Number(bend.Y), $"{path} has no {bend}");
	}

	[VerifyTest]
	public void AnEngineRegisteredAsDagreReplacesTheDagrePort()
	{
		var engine = new GridLayoutEngine(GraphLayoutChoice.Dagre);

		var root = Root(WithLayout("dagre", Flowchart), engine);

		engine.Graphs.Should().HaveCount(1);
		VerifyPlaced(root, engine.Graphs[0]);
	}

	[VerifyTest]
	public void AnEngineRegisteredAsElkReplacesTheLayeredEngineAtTheDefaultConfig()
	{
		var flowchart = new GridLayoutEngine(GraphLayoutChoice.Elk);
		var state = new GridLayoutEngine(GraphLayoutChoice.Elk);

		VerifyPlaced(Root(Flowchart, flowchart), flowchart.Graphs.Single());
		VerifyPlaced(Root(State, state), state.Graphs.Single());
	}

	[VerifyTest]
	public void AnEngineOfAnotherNameLeavesTheBuiltInEngines()
	{
		var engine = new GridLayoutEngine("grid");

		var withEngine = Mermaid(engine).RenderSvg(WithLayout("dagre", Flowchart));
		var stateWithEngine = Mermaid(engine).RenderSvg(State);

		engine.Graphs.Should().BeEmpty();
		withEngine.Should().Be(global::SplashTheMusical.Mermaid.Default.RenderSvg(WithLayout("dagre", Flowchart)));
		stateWithEngine.Should().Be(global::SplashTheMusical.Mermaid.Default.RenderSvg(State));
	}

	[VerifyTest]
	public void TheChoiceGoesToTheHostsEngineOnlyWhenOneAnswersToTheName()
	{
		var engine = new GridLayoutEngine("dagre");
		var context = Context([engine]);
		var none = Context([]);

		var hosted = GraphLayoutChoice.For("dagre", new ElkConfig(), context);
		var elk = GraphLayoutChoice.For("elk", new ElkConfig(), context);
		var dagre = GraphLayoutChoice.For("dagre", new ElkConfig(), none);

		(hosted.Engine, hosted.Warning, hosted.Host).Should().Be((GraphLayoutEngine.Host, null, engine));
		(elk.Engine, elk.Warning, elk.Host).Should().Be((GraphLayoutEngine.Host, null, DreadLayoutEngine.Instance));
		(dagre.Engine, dagre.Warning, dagre.Host).Should().Be((GraphLayoutEngine.Dagre, null, null));
		GraphLayoutChoice.HostEngine(null, context).Should().BeNull();
	}

	[VerifyTest]
	public void TheSiteConfigMakesTheEngineTheDefaultAndLockedKeysKeepsIt()
	{
		var engine = new GridLayoutEngine("grid");
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("grid") });
		var open = new Mermaid(new MermaidOptions { SiteConfig = site }, layoutEngines: [engine]);
		var locked = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] }, layoutEngines: [engine]);

		// The enhanced layout of an ER diagram may run its engine more than once.
		var look = new RenderOptions { Look = "mermaid" };

		open.RenderSvg(Er, look);
		engine.Graphs.Should().HaveCount(1);
		open.RenderSvg(WithLayout("dagre", Er), look);
		engine.Graphs.Should().HaveCount(1);
		locked.RenderSvg(WithLayout("dagre", Er), look);
		engine.Graphs.Should().HaveCount(2);
	}

	[VerifyTest]
	public void TwoEnginesOfOneInstanceNeverShareALayout()
	{
		var tall = new GridLayoutEngine("tall", columns: 1);
		var wide = new GridLayoutEngine("wide", columns: 5);
		var mermaid = Mermaid(tall, wide);

		var first = mermaid.RenderSvg(WithLayout("tall", Flowchart));
		var second = mermaid.RenderSvg(WithLayout("wide", Flowchart));
		var third = mermaid.RenderSvg(WithLayout("tall", Flowchart));
		var fourth = mermaid.RenderSvg(WithLayout("wide", Flowchart));

		first.Should().NotBe(second);
		first.Should().Be(third);
		second.Should().Be(fourth);
		tall.Graphs.Should().HaveCount(2);
		wide.Graphs.Should().HaveCount(2);
		SvgDocuments.Checked(first);
		SvgDocuments.Checked(second);
	}

	[VerifyTest]
	public void APositionThatIsNotFiniteIsRefusedWithTheEnginesName()
	{
		var engine = new NaNEngine();

		var thrown = Throws<InvalidOperationException>(() => Mermaid(engine).RenderSvg(WithLayout("broken", Flowchart)));

		thrown.Message.Should().Contain("broken", thrown.Message);
		thrown.Message.Should().Contain("not finite", thrown.Message);
	}

	[VerifyTest]
	public void ANamespaceAndAClassOfOneIdAreAGroupAndANodeOfTheEngine()
	{
		var engine = new GridLayoutEngine("grid");

		var svg = Mermaid(engine).RenderSvg(WithLayout("grid", "classDiagram\nnamespace A{class A}"));

		var graph = engine.Graphs.Single();
		graph.Groups.Single().Id.Should().Be("A");
		graph.Nodes.Single().Id.Should().Be("A#2");
		graph.Groups[0].Nodes.Should().HaveCount(1);
		svg.Should().Contain("data-id=\"A\"");
	}

	[VerifyTest]
	public void ACompositeStateThatDeclaresItsOwnIdGivesTheEngineNoNode()
	{
		var engine = new GridLayoutEngine("grid");

		Mermaid(engine).RenderSvg(WithLayout("grid", "stateDiagram state  a\n{state\ta[[choice]]}"));

		var graph = engine.Graphs.Single();
		graph.Nodes.Should().BeEmpty();
		graph.Groups.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnEngineThatDropsAnEdgeIsRefused()
	{
		var engine = new GridLayoutEngine("grid") { Before = (graph, _) => graph.Edges.RemoveAt(0) };

		var thrown = Throws<InvalidOperationException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart)));

		thrown.Message.Should().Contain("grid", thrown.Message);
	}

	[VerifyTest]
	public void MaxNodesAfterLayoutHoldsBeforeTheEngineIsCalled()
	{
		var engine = new GridLayoutEngine("grid");
		var limits = ResourceLimits.Default with { MaxNodesAfterLayout = 4 };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxNodesAfterLayout));
		engine.Graphs.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheEngineGetsTheRendersToken()
	{
		using var source = new CancellationTokenSource();
		var engine = new GridLayoutEngine("grid") { Before = (_, _) => source.Cancel() };

		Throws<OperationCanceledException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = ResourceLimits.Unlimited }, source.Token));

		engine.Graphs.Should().HaveCount(1);
	}

	[VerifyTest]
	[Trait("Category", "Deadline")]
	public void TheEnginesTokenIsCancelledAtTheDeadline()
	{
		var engine = new GridLayoutEngine("grid") { Before = (_, token) => token.WaitHandle.WaitOne(TimeSpan.FromSeconds(30)) };
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(2) };
		var started = DateTime.UtcNow;

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		engine.Graphs.Should().HaveCount(1);
		(DateTime.UtcNow - started < TimeSpan.FromSeconds(20)).Should().BeTrue();
	}

	[VerifyTest]
	public void AnEngineThatReturnsPastTheDeadlineFailsTheRender()
	{
		var clock = new ManualClock();
		var engine = new GridLayoutEngine("grid") { Before = (_, _) => clock.Now += TimeSpan.FromSeconds(10).Ticks };
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(5), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		engine.Graphs.Should().HaveCount(1);
	}

	[VerifyTest]
	public void ThePlacedSvgPassesTheSanitizerInBothOutputs()
	{
		var engine = new GridLayoutEngine("grid");
		var mermaid = Mermaid(engine);

		foreach (var body in new[] { Flowchart, State, Class, Er, Requirement })
		{
			SvgDocuments.Checked(mermaid.RenderSvg(WithLayout("grid", body)));
			SvgDocuments.Checked(mermaid.RenderSvg(WithLayout("grid", body), new RenderOptions { Output = SvgOutput.Attributes }));
		}
	}

	/// <summary>Each node at the engine's centre, each frame on the engine's box, and each edge label at the engine's centre.</summary>
	private static void VerifyPlaced(FlowchartDrawing root, LayoutGraph graph)
	{
		var problems = new List<string>();
		foreach (var node in graph.Nodes)
		{
			var drawn = root.Nodes.Single(n => n.Id == node.Id);
			if (!Near(drawn.X, node.X) || !Near(drawn.Y, node.Y))
			{
				problems.Add($"node {node.Id} at ({drawn.X}, {drawn.Y}), not ({node.X}, {node.Y})");
			}
		}

		foreach (var group in graph.Groups)
		{
			var drawn = root.Clusters.Single(c => c.Id == group.Id);
			if (!Near(drawn.X + (drawn.Width / 2), group.X) || !Near(drawn.Y + (drawn.Height / 2), group.Y) || !Near(drawn.Width, group.Width))
			{
				problems.Add($"group {group.Id} at ({drawn.X}, {drawn.Y}, {drawn.Width}, {drawn.Height}), not around ({group.X}, {group.Y}, {group.Width}, {group.Height})");
			}
		}

		foreach (var edge in graph.Edges)
		{
			var drawn = root.Edges.Single(e => e.Id == edge.Id);
			if (drawn.Label is { HasText: true } && (!Near(drawn.LabelX, edge.Labels[0].X) || !Near(drawn.LabelY, edge.Labels[0].Y)))
			{
				problems.Add($"label of {edge.Id} at ({drawn.LabelX}, {drawn.LabelY}), not ({edge.Labels[0].X}, {edge.Labels[0].Y})");
			}
		}

		graph.Nodes.Count.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static bool Near(double a, double b) => Math.Abs(a - b) < 0.01;

	private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

	private static string WithLayout(string layout, string body, string more = "") =>
		$"---\nconfig:\n  layout: {layout}\n{more}---\n{body}";

	private static Mermaid Mermaid(params ILayoutEngine[] engines) => new(layoutEngines: engines);

	private static DiagramRenderContext Context(ILayoutEngine[] engines) =>
		new(new MermaidConfig(), "mermaid", TextMeasurer.Default, NoIcons.Instance, engines, ResourceLimits.Unlimited);

	internal static FlowchartDrawing Root(string source, params ILayoutEngine[] engines)
	{
		var document = global::SplashTheMusical.Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var module = global::SplashTheMusical.Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, engines, ResourceLimits.Unlimited);
		return module.LayoutDocument(document, context) switch
		{
			FlowchartLayout layout => layout.Root,
			AgentflowLayout layout => layout.Root,
			StateLayout layout => layout.Root,
			ClassLayout layout => layout.Root,
			ErLayout layout => layout.Root,
			RequirementLayout layout => layout.Root,
			var other => throw new InvalidOperationException(other.GetType().Name),
		};
	}

	/// <summary>An engine that leaves the first node at no position a number can give.</summary>
	private sealed class NaNEngine : ILayoutEngine
	{
		public string Name => "broken";

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			new GridLayoutEngine("broken").Layout(graph, cancellationToken);
			graph.Nodes[0].X = double.NaN;
		}
	}

	private sealed class ManualClock : TimeProvider
	{
		public long Now { get; set; }

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp() => Now;
	}
}
