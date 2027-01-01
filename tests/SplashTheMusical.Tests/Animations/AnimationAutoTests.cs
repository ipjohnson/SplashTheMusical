using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationPresetNamesTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// What <c>auto</c> plays on each type that animates: the one of <c>walk</c>, <c>build</c>, <c>point</c>,
/// <c>flow</c> and <c>tour</c> the type's module names, or <c>build</c> when that preset has nothing to play.
/// </summary>
public class AnimationAutoTests
{
	/// <summary>A corpus case or a diagram of each type that animates, and the preset <c>auto</c> plays on it.</summary>
	private static readonly (string Case, string Preset)[] Table =
	[
		("flowchart/docs-flowchart-007", "walk"),
		("flowchart-elk\n  A --> B\n  B --> C\n", "walk"),
		("block/docs-block-001", "walk"),
		("usecase/docs-usecase-001", "walk"),
		("agentflow/docs-agentflow-001", "walk"),
		("architecture/docs-architecture-001", "walk"),
		("c4/docs-c4-001", "walk"),
		("swimlanes/docs-swimlanes-001", "walk"),
		("sequence/docs-sequenceDiagram-001", "walk"),
		("zenuml/docs-zenuml-001", "walk"),
		("c4/docs-c4-005", "walk"),
		("state/docs-stateDiagram-001", "walk"),
		("gantt/docs-gantt-001", "walk"),
		("git/docs-gitgraph-001", "walk"),
		("timeline/docs-timeline-001", "walk"),
		("class/docs-classDiagram-001", "build"),
		("er/docs-entityRelationshipDiagram-001", "build"),
		("requirement/docs-requirementDiagram-001", "build"),
		("mindmap/docs-mindmap-001", "build"),
		("treeView/docs-treeView-001", "build"),
		("ishikawa/docs-ishikawa-001", "build"),
		("cynefin/docs-cynefin-001", "build"),
		("railroad/docs-railroad-001", "build"),
		("railroad/docs-railroad-014", "build"),
		("railroad/docs-railroad-011", "build"),
		("railroad/docs-railroad-013", "build"),
		("eventmodeling/docs-eventmodeling-001", "build"),
		("pie/docs-pie-001", "point"),
		("xychart/docs-xyChart-001", "point"),
		("radar/docs-radar-002", "point"),
		("quadrant-chart/docs-quadrantChart-001", "point"),
		("treemap/docs-treemap-001", "point"),
		("venn/docs-venn-001", "point"),
		("packet/docs-packet-001", "point"),
		("kanban/docs-kanban-003", "point"),
		("user-journey/docs-userJourney-001", "point"),
		("sankey/docs-sankey-001", "flow"),
		("wardley/docs-wardley-001", "flow"),
		("openapi: 3.1.0\ninfo:\n  title: Plans\n  version: 1.0.0\npaths:\n  /plans:\n    get:\n      responses:\n        '200':\n          description: The plans\n", "tour"),
		("asyncapi: 3.0.0\nchannels:\n  orders:\n    address: shop.orders\n", "tour"),
		("jsonschema\nproperties:\n  address: { type: object, properties: { street: { type: string } } }\n", "tour"),
		("json\n{\"shop\": {\"open\": true}}\n", "tour"),
		("mockup\nbody:\n  - label: Display name\n  - input: { value: Alex Morgan }\n  - button.primary: Save changes\n", "walk"),
	];

	public static IEnumerable<(string, string)> Rows() => Table;

	[VerifyTest]
	[RowSource(nameof(Rows))]
	public void AutoPlaysWhatThePresetOfItsTypePlays(string corpusCase, string preset)
	{
		var source = Source("auto", corpusCase);
		var auto = Mermaid.Default.Parse(source).Animation!;
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Should().NotBeEmpty();

		Mermaid.Default.ExpandAnimation(source).Should().Be(Mermaid.Default.ExpandAnimation(Source(preset, corpusCase)));
	}

	[VerifyTest]
	public void TheTableHoldsEveryTypeThatAnimates()
	{
		var animated = Mermaid.CoreModules.Where(m => m is SplashTheMusical.Diagrams.DiagramModuleBase { Animated: true }).Select(m => m.DiagramType).ToHashSet();
		var held = Table.Select(row => Mermaid.Default.Parse(Source("auto", row.Case)).DiagramType).ToHashSet();

		VerifyEquivalent(held, animated);
	}

	[VerifyTest]
	[Row("flowchart LR\n  A\n  B\n")]
	[Row("stateDiagram-v2\n  Idle\n  Busy\n")]
	[Row("xychart-beta\n  x-axis [a, b, c]\n  line [1, 3, 2]\n")]
	[Row("wardley-beta\n  title Tea\n  component Cup [0.8, 0.3]\n  component Tea [0.6, 0.5]\n")]
	public void AutoBuildsWhenThePresetOfItsTypeHasNothingToPlay(string diagram)
	{
		var source = $"---\nanimation: auto\n---\n{diagram}";
		var auto = Mermaid.Default.Parse(source).Animation!;
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Should().NotBeEmpty();

		Mermaid.Default.ExpandAnimation(source).Should().Be(Mermaid.Default.ExpandAnimation($"---\nanimation: build\n---\n{diagram}"));
	}

	[VerifyTest]
	[Row("flowchart/docs-flowchart-007")]
	[Row("pie/docs-pie-001")]
	public void TrueIsAuto(string corpusCase)
	{
		var source = Source("true", corpusCase);
		var animation = Mermaid.Default.Parse(source).Animation!;
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Should().NotBeEmpty();

		Mermaid.Default.ExpandAnimation(source).Should().Be(Mermaid.Default.ExpandAnimation(Source("auto", corpusCase)));
	}

	[VerifyTest]
	public void AutoOnTheLoginRequestFlowchartWalksEachEdgeCaptionedByItsLabel()
	{
		var auto = Mermaid.Default.Parse($"---\nanimation: auto\n---\n{LoginRequest}").Animation!;

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Steps.Select(s => s.Label).Should().Equal(["Browser", "POST /login", "check password", "SELECT user", "user row", "token", "200 OK"]);
		auto.Tracks.Where(t => t.Travel is not null).Select(t => (t.Target, t.Travel?.Dot is not null)).Should().Equal(
			[("e1", true), ("e2", true), ("e3", true), ("e4", true), ("e5", true), ("e6", true)]);
	}

	[VerifyTest]
	[Row("class/docs-classDiagram-001")]
	[Row("er/docs-entityRelationshipDiagram-001")]
	[Row("requirement/docs-requirementDiagram-001")]
	public void AutoShowsAClassAnErAndARequirementDiagramPieceByPieceWithoutDashes(string corpusCase)
	{
		var auto = Mermaid.Default.Parse(Framed("auto", corpusCase)).Animation!;

		auto.Steps.Count.Should().BeGreaterThan(1);
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Opacity]);
	}

	[VerifyTest]
	public void PointOnAMindmapRingsTheRootAndAutoBuildsIt()
	{
		var point = Mermaid.Default.Parse(Framed("point", "mindmap/docs-mindmap-001")).Animation!;
		point.Problems.Should().BeEmpty($"{string.Join('\n', point.Problems)}");
		point.Hold.Should().Be(TimeSpan.Zero);
		point.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("0", AnimationProperty.Role), ("0", AnimationProperty.Scale)]);

		var auto = Mermaid.Default.ExpandAnimation(Framed("auto", "mindmap/docs-mindmap-001"));
		auto.Should().Be(Mermaid.Default.ExpandAnimation(Framed("build", "mindmap/docs-mindmap-001")));
		auto.Should().NotBe(Mermaid.Default.ExpandAnimation(Framed("point", "mindmap/docs-mindmap-001")));
	}

	[VerifyTest]
	public void AutoTakesTheOptionsOfThePresetItPlays()
	{
		const string Flowchart = "flowchart LR\n  A e1@--> B\n  A e2@--> C\n  C --> D\n";
		Mermaid.Default.ExpandAnimation($"---\nanimation:\n  preset: auto\n  path: [A, C, D]\n---\n{Flowchart}")
			.Should().Be(Mermaid.Default.ExpandAnimation($"---\nanimation:\n  preset: walk\n  path: [A, C, D]\n---\n{Flowchart}"));

		var from = Mermaid.Default.Parse($"---\nanimation:\n  preset: auto\n  from: C\n---\n{Flowchart}").Animation!;
		from.Problems.Single().Message.Should().Be("walk takes the edges in the order the source declares them, so 'from' does not apply: remove it, or use path or only");

		var classes = Framed("\n  preset: auto\n  from: Order", "class/docs-classDiagram-002");
		Mermaid.Default.Parse(classes).Animation!.Problems.Should().BeEmpty();
		Mermaid.Default.ExpandAnimation(classes).Should().Be(Mermaid.Default.ExpandAnimation(Framed("\n  preset: build\n  from: Order", "class/docs-classDiagram-002")));
	}

	/// <summary>A row's corpus case, or its diagram when it has more than one line, with <c>animation:</c> and <paramref name="block"/>.</summary>
	private static string Source(string block, string row) =>
		row.Contains('\n', StringComparison.Ordinal) ? $"---\nanimation: {block}\n---\n{row}" : Framed(block, row);

	/// <summary>The flowchart of the playground's "Animated request flow" example, without its block.</summary>
	private const string LoginRequest = """
		flowchart LR
		  Client[Browser] e1@-->|POST /login| API[API gateway]
		  API e2@-->|check password| Auth[Auth service]
		  Auth e3@-->|SELECT user| DB[(Users DB)]
		  DB e4@-.->|user row| Auth
		  Auth e5@-.->|token| API
		  API e6@-.->|200 OK| Client

		""";
}
