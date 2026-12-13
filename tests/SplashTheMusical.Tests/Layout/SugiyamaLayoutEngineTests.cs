using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.Sugiyama;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Layout;

/// <summary>The layout <c>sugiyama</c> of the package SplashTheMusical.Layout.Sugiyama.</summary>
public class SugiyamaLayoutEngineTests
{
	private const string Flowchart = """
		flowchart TD
		  A[Start] -->|go| B{Choice}
		  subgraph G [A group with a long title]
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
		  }
		  element test_entity {
		    type: simulation
		  }
		  test_entity - satisfies -> test_req
		""";

	private static readonly string[] Bodies = [Flowchart, State, Class, Er, Requirement];

	[VerifyTest]
	public void AddSugiyamaLayoutRegistersTheEngineOnce()
	{
		var services = new ServiceCollection();
		services.AddSugiyamaLayout();
		services.AddSplashTheMusical();
		services.AddSugiyamaLayout();
		using var provider = services.BuildServiceProvider();

		var engines = provider.GetServices<ILayoutEngine>().ToList();

		engines.Should().HaveCount(1);
		(engines[0] is SugiyamaLayoutEngine).Should().BeTrue();
		engines[0].Name.Should().Be("sugiyama");
	}

	[VerifyTest]
	public void AFrontMatterLayoutPicksTheEngineInEveryGraphType()
	{
		var services = new ServiceCollection();
		services.AddSplashTheMusical();
		services.AddSugiyamaLayout();
		using var provider = services.BuildServiceProvider();
		var mermaid = provider.GetRequiredService<IMermaid>();

		foreach (var body in Bodies)
		{
			var warnings = new List<MermaidDiagnostic>();
			var svg = mermaid.RenderSvg(WithLayout("sugiyama", body), new RenderOptions { Diagnostics = warnings });

			warnings.Should().BeEmpty();
			svg.Should().NotBe(mermaid.RenderSvg(body));
			svg.Should().Be(mermaid.RenderSvg(WithLayout("sugiyama", body)));
		}
	}

	[VerifyTest]
	public void TheSiteConfigMakesItTheDefaultAndADiagramMayAskForElk()
	{
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString(SugiyamaLayoutEngine.LayoutName) });
		var services = new ServiceCollection();
		services.AddSplashTheMusical();
		services.AddSugiyamaLayout();
		services.ConfigureMermaid(options => options with { SiteConfig = site });
		using var provider = services.BuildServiceProvider();
		var mermaid = provider.GetRequiredService<IMermaid>();
		var withSugiyama = new Mermaid(layoutEngines: [new SugiyamaLayoutEngine()]);
		var builtIn = new Mermaid();

		mermaid.RenderSvg(Flowchart).Should().Be(withSugiyama.RenderSvg(WithLayout("sugiyama", Flowchart)));
		mermaid.RenderSvg(WithLayout("elk", Flowchart)).Should().Be(builtIn.RenderSvg(Flowchart));
	}

	[VerifyTest]
	public void ThePlacedSvgPassesTheSanitizerInBothOutputs()
	{
		var mermaid = new Mermaid(layoutEngines: [new SugiyamaLayoutEngine()]);

		foreach (var body in Bodies)
		{
			SvgDocuments.Checked(mermaid.RenderSvg(WithLayout("sugiyama", body)));
			SvgDocuments.Checked(mermaid.RenderSvg(WithLayout("sugiyama", body), new RenderOptions { Output = SvgOutput.Attributes }));
		}
	}

	[VerifyTest]
	public void GroupsHoldTheirMembersAndAreWideEnoughForTheirTitles()
	{
		var graph = Graph(LayoutDirection.TopToBottom);

		new SugiyamaLayoutEngine().Layout(graph);

		var outer = graph.Groups[0];
		var inner = graph.Groups[1];
		Holds(outer, Box(inner)).Should().BeTrue();
		Holds(inner, Box(graph.Nodes[1])).Should().BeTrue();
		Holds(inner, Box(graph.Nodes[2])).Should().BeTrue();
		Holds(outer, Box(graph.Nodes[0])).Should().BeFalse();
		outer.Width.Should().BeGreaterThanOrEqualTo(outer.LabelWidth + (2 * outer.Padding));
		inner.Width.Should().BeGreaterThanOrEqualTo(inner.LabelWidth + (2 * inner.Padding));
	}

	[VerifyTest]
	public void AnEdgeToAGroupWithoutMembersIsRouted()
	{
		var graph = Graph(LayoutDirection.TopToBottom);

		new SugiyamaLayoutEngine().Layout(graph);

		var empty = graph.Groups[2];
		var edge = graph.Edges[2];
		empty.Width.Should().BeGreaterThan(0);
		empty.Height.Should().BeGreaterThan(0);
		edge.Points.Count.Should().BeGreaterThanOrEqualTo(2);
		(Math.Abs(edge.Points[^1].Y - (empty.Y - (empty.Height / 2))) < 1 || Holds(empty, (edge.Points[^1].X, edge.Points[^1].Y, 0, 0))).Should().BeTrue();
	}

	[VerifyTest]
	public void EveryLabelIsPlacedAndTheEndLabelsSitBesideTheirEnds()
	{
		var graph = Graph(LayoutDirection.LeftToRight);

		new SugiyamaLayoutEngine().Layout(graph);

		var edge = graph.Edges[0];
		var (centre, head, tail) = (edge.Labels[0], edge.Labels[1], edge.Labels[2]);
		edge.Points.Count.Should().BeGreaterThanOrEqualTo(2);
		double.IsFinite(centre.X).Should().BeTrue();
		(centre.X != 0 || centre.Y != 0).Should().BeTrue();
		Near(head, edge.Points[^1]).Should().BeTrue();
		Near(head, edge.Points[0]).Should().BeFalse();
		Near(tail, edge.Points[0]).Should().BeTrue();
		Near(tail, edge.Points[^1]).Should().BeFalse();
		graph.Nodes[0].X.Should().BeLessThan(graph.Nodes[1].X);
	}

	[VerifyTest]
	public void ACancelledTokenStopsTheLayout()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => new SugiyamaLayoutEngine().Layout(Graph(LayoutDirection.TopToBottom), source.Token));
	}

	[VerifyTest]
	public void AnEndThatIsNeitherANodeNorAGroupIsRefused()
	{
		var graph = new LayoutGraph
		{
			Nodes = [new LayoutNode { Id = "a", Width = 10, Height = 10 }],
			Edges = [new LayoutEdge { Id = "e", Source = 0 }],
		};

		Throws<ArgumentException>(() => new SugiyamaLayoutEngine().Layout(graph));
	}

	/// <summary>
	/// A node <c>a</c> outside the groups, a group <c>outer</c> with a long title that holds <c>inner</c>, which holds
	/// <c>b</c> and <c>c</c>, and an empty group <c>empty</c>. The edge <c>a</c> to <c>b</c> has a centre, a head and a tail label.
	/// </summary>
	private static LayoutGraph Graph(LayoutDirection direction) => new()
	{
		Direction = direction,
		Nodes =
		[
			new LayoutNode { Id = "a", Width = 60, Height = 30 },
			new LayoutNode { Id = "b", Width = 60, Height = 30, Group = 1 },
			new LayoutNode { Id = "c", Width = 80, Height = 40, Group = 1, Outline = [new(40, 0), new(0, 20), new(-40, 0), new(0, -20)] },
		],
		Groups =
		[
			new LayoutGroup { Id = "outer", Groups = [1], LabelWidth = 400, LabelHeight = 24, Padding = 8 },
			new LayoutGroup { Id = "inner", Group = 0, Nodes = [1, 2], LabelWidth = 30, LabelHeight = 24, Padding = 8 },
			new LayoutGroup { Id = "empty", LabelWidth = 50, LabelHeight = 24, Padding = 8 },
		],
		Edges =
		[
			new LayoutEdge
			{
				Id = "ab",
				Source = 0,
				Target = 1,
				Labels =
				[
					new LayoutLabel { Placement = LayoutLabelPlacement.Center, Width = 40, Height = 20 },
					new LayoutLabel { Placement = LayoutLabelPlacement.Head, Width = 10, Height = 20 },
					new LayoutLabel { Placement = LayoutLabelPlacement.Tail, Width = 10, Height = 20 },
				],
			},
			new LayoutEdge { Id = "bc", Source = 1, Target = 2 },
			new LayoutEdge { Id = "a-empty", Source = 0, TargetGroup = 2 },
		],
	};

	private static (double X, double Y, double Width, double Height) Box(LayoutNode node) => (node.X, node.Y, node.Width, node.Height);

	private static (double X, double Y, double Width, double Height) Box(LayoutGroup group) => (group.X, group.Y, group.Width, group.Height);

	private static bool Holds(LayoutGroup group, (double X, double Y, double Width, double Height) box) =>
		box.X - (box.Width / 2) >= group.X - (group.Width / 2) - 0.01 && box.X + (box.Width / 2) <= group.X + (group.Width / 2) + 0.01
		&& box.Y - (box.Height / 2) >= group.Y - (group.Height / 2) - 0.01 && box.Y + (box.Height / 2) <= group.Y + (group.Height / 2) + 0.01;

	/// <summary>Whether the label's centre is within 30 of the point.</summary>
	private static bool Near(LayoutLabel label, LayoutPoint point) => Math.Abs(label.X - point.X) < 30 && Math.Abs(label.Y - point.Y) < 30;

	private static string WithLayout(string layout, string body) => $"---\nconfig:\n  layout: {layout}\n---\n{body}";
}
