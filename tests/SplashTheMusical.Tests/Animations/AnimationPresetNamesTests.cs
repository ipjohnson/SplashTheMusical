using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The presets' names: <c>walk</c>, <c>build</c>, <c>tour</c>, <c>point</c>, <c>flow</c> and <c>auto</c>, what
/// <c>walk</c> and <c>point</c> expand to on each type, and the names that are no preset. <see cref="AnimationAutoTests"/> holds what <c>auto</c> plays,
/// and <see cref="AnimationPointTests"/> what <c>point</c> plays with named targets.
/// </summary>
public class AnimationPresetNamesTests
{
	[VerifyTest]
	public void ThePresetsAreTheFiveStoriesAndAuto() =>
		VerifyEquivalent(AnimationReader.Presets.ToHashSet(), new[] { "walk", "build", "tour", "point", "flow", "auto" }.ToHashSet());

	[VerifyTest]
	[Row("sequence/docs-sequenceDiagram-001", "auto")]
	[Row("zenuml/docs-zenuml-001", "auto")]
	[Row("c4/docs-c4-005", "auto")]
	[Row("state/docs-stateDiagram-001", "auto")]
	[Row("gantt/docs-gantt-001", "auto")]
	[Row("git/docs-gitgraph-001", "auto")]
	[Row("timeline/docs-timeline-001", "build")]
	[Row("user-journey/docs-userJourney-001", "build")]
	public void WalkExpandsAsTheTypesStoryInOrder(string corpusCase, string same)
	{
		var walk = Mermaid.Default.Parse(Framed("walk", corpusCase)).Animation!;
		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Count.Should().BeGreaterThan(1);

		var expanded = Mermaid.Default.ExpandAnimation(Framed("walk", corpusCase));
		expanded.Should().Be(Mermaid.Default.ExpandAnimation(Framed(same, corpusCase)));
		expanded.Should().Contain("\n  tracks:\n");
	}

	[VerifyTest]
	public void WalkOnAGraphTravelsEachLinkInSourceOrderAndPlaysAC4DynamicDiagramsRelations()
	{
		var flowchart = Mermaid.Default.Parse("---\nanimation: walk\n---\nflowchart LR\n  A --> B\n  A --> C\n  B --> D\n").Animation!;
		flowchart.Tracks.Where(t => t.Travel is not null).Select(t => (t.Target, t.Travel!.Dot is not null)).Should().Equal([("A-->B", true), ("A-->C", true), ("B-->D", true)]);

		var dynamic = Mermaid.Default.Parse(Framed("walk", "c4/docs-c4-005")).Animation!;
		dynamic.Tracks.Where(t => t.Travel is not null).Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
	}

	[VerifyTest]
	[Row("user-journey/docs-userJourney-001")]
	[Row("kanban/docs-kanban-003")]
	[Row("mindmap/docs-mindmap-001")]
	[Row("treeView/docs-treeView-001")]
	[Row("pie/docs-pie-001")]
	[Row("xychart/docs-xyChart-001")]
	[Row("radar/docs-radar-002")]
	[Row("quadrant-chart/docs-quadrantChart-001")]
	[Row("treemap/docs-treemap-001")]
	[Row("venn/docs-venn-001")]
	[Row("packet/docs-packet-001")]
	[Row("sankey/docs-sankey-001")]
	public void PointIsAStandingHighlightOfWhatTheDataPicks(string corpusCase)
	{
		var point = Mermaid.Default.Parse(Framed("point", corpusCase)).Animation!;
		point.Problems.Should().BeEmpty($"{string.Join('\n', point.Problems)}");
		point.Tracks.Should().NotBeEmpty();
		point.Hold.Should().Be(TimeSpan.Zero);

		var expanded = Mermaid.Default.ExpandAnimation(Framed("point", corpusCase));
		expanded.Should().Contain("\n  tracks:\n");
		Mermaid.Default.ExpandAnimation(Framed("\n  preset: point", corpusCase)).Should().Be(expanded);
	}

	/// <summary>The pie chart of issue #746, on which <c>flow</c> has nothing to play.</summary>
	internal const string Pets = "pie title Pets\n  \"Dogs\" : 386\n  \"Cats\" : 85\n";

	[VerifyTest]
	[Row("flow", Pets, "flow has nothing to play on this pie chart, which has no links: write build, tour or point")]
	[Row("walk", Pets, "walk has nothing to play on this pie chart, which has no links: write build, tour or point")]
	[Row("walk", "kanban/docs-kanban-003", "walk has nothing to play on this kanban board, which has no links: write build, tour or point")]
	[Row("flow", "gantt/docs-gantt-001", "flow has nothing to play on this gantt chart, which has no links: write walk, build or tour")]
	public void APresetWithNothingToPlayIsAProblemThatNamesThePresetsThatDo(string preset, string diagram, string message)
	{
		var animation = Mermaid.Default.Parse(Framed(preset, diagram)).Animation!;

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Severity.Should().Be(DiagnosticSeverity.Warning);
		problem.Message.Should().Be(message);
		(problem.Line, problem.Column, problem.Length).Should().Be((2, 12, preset.Length));
		animation.Steps.Should().BeEmpty();
		animation.Tracks.Should().BeEmpty();
		animation.Duration.Should().Be(TimeSpan.Zero);

		var map = Mermaid.Default.Parse(Framed($"\n  preset: {preset}", diagram)).Animation!;
		map.Problems.Single().Message.Should().Be(message);
		(map.Problems.Single().Line, map.Problems.Single().Column).Should().Be((3, 11));
		map.Steps.Should().BeEmpty();
	}

	[VerifyTest]
	[Row(Pets)]
	[Row("kanban/docs-kanban-003")]
	[Row("gantt/docs-gantt-001")]
	public void BuildStillPlaysWhereAnotherPresetHasNothingToPlay(string diagram)
	{
		var build = Mermaid.Default.Parse(Framed("build", diagram)).Animation!;

		build.Problems.Should().BeEmpty($"{string.Join('\n', build.Problems)}");
		build.Steps.Count.Should().BeGreaterThan(1);
		build.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void AnOptionThatLeavesAPresetNothingIsTheProblemAndNamesTheOption()
	{
		const string Graph = "flowchart LR\n  A --> B\n  C\n";

		var only = Mermaid.Default.Parse($"---\nanimation:\n  preset: walk\n  only: [C]\n---\n{Graph}").Animation!;
		var problem = only.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("'only' leaves walk nothing to play on this flowchart: change it, or remove it");
		(problem.Line, problem.Column).Should().Be((3, 11));
		only.Steps.Should().BeEmpty();
		only.Tracks.Should().BeEmpty();

		var both = Mermaid.Default.Parse($"---\nanimation:\n  preset: flow\n  path: [A, B]\n  only: [C]\n---\n{Graph}").Animation!;
		both.Problems.Single().Message.Should().Be("'path' and 'only' leave flow nothing to play on this flowchart: change them, or remove them");
	}

	[VerifyTest]
	public void AnOptionWhoseErrorLeavesAPresetNothingIsNotReportedTwice()
	{
		var animation = Mermaid.Default.Parse("---\nanimation:\n  preset: walk\n  path: [A, C]\n---\nflowchart LR\n  A --> B\n  C\n").Animation!;

		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnOptionOnATypeThePresetHasNothingForNamesThePresetsThatPlay()
	{
		var animation = Mermaid.Default.Parse(Framed("\n  preset: flow\n  only: [Dogs]", Pets)).Animation!;

		animation.Problems.Single().Message.Should().Be("flow has nothing to play on this pie chart, which has no links: write build, tour or point");
	}

	[VerifyTest]
	public void APresetWithNothingToPlayNamesNoPresetWhenNoneDoes()
	{
		var animation = Mermaid.Default.Parse("---\nanimation: walk\n---\nflowchart LR\n").Animation!;

		animation.Problems.Single().Message.Should().Be("walk has nothing to play on this flowchart, which has no links: write steps or tracks, or remove it");
		animation.Steps.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("trace")]
	[Row("pulse")]
	[Row("play")]
	public void AnOldNameIsNoPreset(string name)
	{
		var word = Mermaid.Default.Parse($"---\nanimation: {name}\n---\nflowchart LR\n  A --> B\n").Animation!;
		var problem = word.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Message.Should().Be($"'{name}' is not a preset: write walk, build, tour, point, flow or auto, or a map with tracks");
		word.Tracks.Should().BeEmpty();

		var map = Mermaid.Default.Parse($"---\nanimation:\n  preset: {name}\n---\nflowchart LR\n  A --> B\n").Animation!;
		map.Problems.Single().Message.Should().Be($"'{name}' is not a preset: write walk, build, tour, point, flow or auto");
	}

	/// <summary>
	/// A corpus case, or a diagram when <paramref name="corpusCase"/> has a line break, with <c>animation:</c> and
	/// <paramref name="block"/> in its front matter, which it may have already.
	/// </summary>
	internal static string Framed(string block, string corpusCase)
	{
		var source = corpusCase.Contains('\n', StringComparison.Ordinal)
			? corpusCase
			: File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);
		return source.StartsWith("---\n", StringComparison.Ordinal)
			? $"---\nanimation: {block}\n{source[4..]}"
			: $"---\nanimation: {block}\n---\n{source}";
	}
}
