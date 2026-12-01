using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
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

	public static IEnumerable<Func<string>> Diagrams() => [() => Flowchart, () => State, () => Class, () => Er, () => Requirement];

	[Test]
	[MethodDataSource(nameof(Diagrams))]
	public void TheDiagramIsDrawnWhereTheEngineNamedByLayoutPutIt(string body)
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", body), engine);

		Verify(() => engine.Graphs.Count == 1);
		VerifyPlaced(root, engine.Graphs[0]);
	}

	[Test]
	public void AFlowchartGivesTheEngineItsGroupLabelsSpacingAndAnEdgeToTheGroupsBorder()
	{
		var engine = new GridLayoutEngine("grid");

		Root(WithLayout("grid", Flowchart), engine);

		var graph = engine.Graphs[0];
		var group = graph.Groups.Single();
		Verify(() => group.Id == "G");
		Verify(() => group.Nodes.Select(n => graph.Nodes[n].Id).SequenceEqual(new[] { "C", "D" }));
		Verify(() => group.LabelWidth > 0 && group.LabelHeight > 0);
		Verify(() => group.Padding == 24);
		Verify(() => graph.Direction == LayoutDirection.TopToBottom);
		Verify(() => graph.NodeSpacing == 50 && graph.RankSpacing == 50);
		Verify(() => graph.Nodes.Single(n => n.Id == "D").Outline!.Count == 24);
		Verify(() => graph.Nodes.Single(n => n.Id == "A").Outline == null);
		var toGroup = graph.Edges.Single(e => e.TargetGroup >= 0);
		Verify(() => graph.Nodes[toGroup.Source].Id == "B");
		Verify(() => graph.Groups[toGroup.TargetGroup].Id == "G");
		Verify(() => toGroup.Target == -1);
		Verify(() => graph.Edges.Single(e => e.Labels[0].Width > 0 && e.Target >= 0 && graph.Nodes[e.Target].Id == "B").Labels[0].Placement == LayoutLabelPlacement.Center);
	}

	[Test]
	public void AClassRelationsMultiplicitiesAreHeadAndTailLabels()
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", Class), engine);

		var edge = engine.Graphs[0].Edges.Single(e => e.Labels.Count == 3);
		Verify(() => edge.Labels.Select(l => l.Placement).SequenceEqual(new[] { LayoutLabelPlacement.Center, LayoutLabelPlacement.Tail, LayoutLabelPlacement.Head }));
		Verify(() => edge.Labels.All(l => l.Width > 0));
		Verify(() => root.Edges.Single(e => e.Id == edge.Id).Label!.HasText);
	}

	[Test]
	public void AFlowchartsLinearEdgeRunsThroughTheEnginesBend()
	{
		var engine = new GridLayoutEngine("grid");

		var root = Root(WithLayout("grid", Flowchart, "  flowchart:\n    curve: linear\n"), engine);

		var graph = engine.Graphs[0];
		var edge = graph.Edges.Single(e => e.Source >= 0 && e.Target >= 0 && graph.Nodes[e.Source].Id == "A");
		var bend = edge.Points[1];
		var path = root.Edges.Single(e => e.Id == edge.Id).PathData;
		Verify(path.Contains(Number(bend.X) + "," + Number(bend.Y), StringComparison.Ordinal), $"{path} has no {bend}");
	}

	[Test]
	public void AnEngineRegisteredAsDagreReplacesTheDagrePort()
	{
		var engine = new GridLayoutEngine(GraphLayoutChoice.Dagre);

		var root = Root(WithLayout("dagre", Flowchart), engine);

		Verify(() => engine.Graphs.Count == 1);
		VerifyPlaced(root, engine.Graphs[0]);
	}

	[Test]
	public void AnEngineRegisteredAsElkReplacesTheLayeredEngineAtTheDefaultConfig()
	{
		var flowchart = new GridLayoutEngine(GraphLayoutChoice.Elk);
		var state = new GridLayoutEngine(GraphLayoutChoice.Elk);

		VerifyPlaced(Root(Flowchart, flowchart), flowchart.Graphs.Single());
		VerifyPlaced(Root(State, state), state.Graphs.Single());
	}

	[Test]
	public void AnEngineOfAnotherNameLeavesTheBuiltInEngines()
	{
		var engine = new GridLayoutEngine("grid");

		var withEngine = Mermaid(engine).RenderSvg(WithLayout("dagre", Flowchart));
		var stateWithEngine = Mermaid(engine).RenderSvg(State);

		Verify(() => engine.Graphs.Count == 0);
		Verify(() => withEngine == global::SplashTheMusical.Mermaid.Default.RenderSvg(WithLayout("dagre", Flowchart)));
		Verify(() => stateWithEngine == global::SplashTheMusical.Mermaid.Default.RenderSvg(State));
	}

	[Test]
	public void TheChoiceGoesToTheHostsEngineOnlyWhenOneAnswersToTheName()
	{
		var engine = new GridLayoutEngine("dagre");
		var context = Context([engine]);
		var none = Context([]);

		Verify(() => GraphLayoutChoice.For("dagre", new ElkConfig(), context) == new GraphLayoutChoice(GraphLayoutEngine.Host, null, engine));
		Verify(() => GraphLayoutChoice.For("elk", new ElkConfig(), context) == GraphLayoutChoice.For("elk", new ElkConfig()));
		Verify(() => GraphLayoutChoice.For("dagre", new ElkConfig(), none) == GraphLayoutChoice.For("dagre", new ElkConfig()));
		Verify(() => GraphLayoutChoice.HostEngine(null, context) == null);
	}

	[Test]
	public void TheSiteConfigMakesTheEngineTheDefaultAndLockedKeysKeepsIt()
	{
		var engine = new GridLayoutEngine("grid");
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("grid") });
		var open = new Mermaid(new MermaidOptions { SiteConfig = site }, layoutEngines: [engine]);
		var locked = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] }, layoutEngines: [engine]);

		open.RenderSvg(Er);
		Verify(() => engine.Graphs.Count == 1);
		open.RenderSvg(WithLayout("dagre", Er));
		Verify(() => engine.Graphs.Count == 1);
		locked.RenderSvg(WithLayout("dagre", Er));
		Verify(() => engine.Graphs.Count == 2);
	}

	[Test]
	public void TwoEnginesOfOneInstanceNeverShareALayout()
	{
		var tall = new GridLayoutEngine("tall", columns: 1);
		var wide = new GridLayoutEngine("wide", columns: 5);
		var mermaid = Mermaid(tall, wide);

		var first = mermaid.RenderSvg(WithLayout("tall", Flowchart));
		var second = mermaid.RenderSvg(WithLayout("wide", Flowchart));
		var third = mermaid.RenderSvg(WithLayout("tall", Flowchart));
		var fourth = mermaid.RenderSvg(WithLayout("wide", Flowchart));

		Verify(() => first != second);
		Verify(() => first == third);
		Verify(() => second == fourth);
		Verify(() => tall.Graphs.Count == 2 && wide.Graphs.Count == 2);
		SvgDocuments.Checked(first);
		SvgDocuments.Checked(second);
	}

	[Test]
	public void APositionThatIsNotFiniteIsRefusedWithTheEnginesName()
	{
		var engine = new NaNEngine();

		var thrown = Throws<InvalidOperationException>(() => Mermaid(engine).RenderSvg(WithLayout("broken", Flowchart)));

		Verify(thrown.Message.Contains("broken", StringComparison.Ordinal), thrown.Message);
		Verify(thrown.Message.Contains("not finite", StringComparison.Ordinal), thrown.Message);
	}

	[Test]
	public void AnEngineThatDropsAnEdgeIsRefused()
	{
		var engine = new GridLayoutEngine("grid") { Before = (graph, _) => graph.Edges.RemoveAt(0) };

		var thrown = Throws<InvalidOperationException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart)));

		Verify(thrown.Message.Contains("grid", StringComparison.Ordinal), thrown.Message);
	}

	[Test]
	public void MaxNodesAfterLayoutHoldsBeforeTheEngineIsCalled()
	{
		var engine = new GridLayoutEngine("grid");
		var limits = ResourceLimits.Default with { MaxNodesAfterLayout = 4 };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.MaxNodesAfterLayout));
		Verify(() => engine.Graphs.Count == 0);
	}

	[Test]
	public void TheEngineGetsTheRendersToken()
	{
		using var source = new CancellationTokenSource();
		var engine = new GridLayoutEngine("grid") { Before = (_, _) => source.Cancel() };

		Throws<OperationCanceledException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = ResourceLimits.Unlimited }, source.Token));

		Verify(() => engine.Graphs.Count == 1);
	}

	[Test]
	[Category("Deadline")]
	public void TheEnginesTokenIsCancelledAtTheDeadline()
	{
		var engine = new GridLayoutEngine("grid") { Before = (_, token) => token.WaitHandle.WaitOne(TimeSpan.FromSeconds(30)) };
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(2) };
		var started = DateTime.UtcNow;

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
		Verify(() => engine.Graphs.Count == 1);
		Verify(() => DateTime.UtcNow - started < TimeSpan.FromSeconds(20));
	}

	[Test]
	public void AnEngineThatReturnsPastTheDeadlineFailsTheRender()
	{
		var clock = new ManualClock();
		var engine = new GridLayoutEngine("grid") { Before = (_, _) => clock.Now += TimeSpan.FromSeconds(10).Ticks };
		var limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(5), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid(engine).RenderSvg(WithLayout("grid", Flowchart), new RenderOptions { Limits = limits }));

		Verify(() => thrown.LimitName == nameof(ResourceLimits.RenderDeadline));
		Verify(() => engine.Graphs.Count == 1);
	}

	[Test]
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

		Verify(() => graph.Nodes.Count > 0);
		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	private static bool Near(double a, double b) => Math.Abs(a - b) < 0.01;

	private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

	private static string WithLayout(string layout, string body, string more = "") =>
		$"---\nconfig:\n  layout: {layout}\n{more}---\n{body}";

	private static Mermaid Mermaid(params ILayoutEngine[] engines) => new(layoutEngines: engines);

	private static DiagramRenderContext Context(ILayoutEngine[] engines) =>
		new(new MermaidConfig(), "mermaid", TextMeasurer.Default, NoIcons.Instance, engines, ResourceLimits.Unlimited);

	private static FlowchartDrawing Root(string source, params ILayoutEngine[] engines)
	{
		var document = global::SplashTheMusical.Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var module = global::SplashTheMusical.Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, engines, ResourceLimits.Unlimited);
		return module.Layout(document, context) switch
		{
			FlowchartLayout layout => layout.Root,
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
