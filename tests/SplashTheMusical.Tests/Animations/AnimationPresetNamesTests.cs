using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The presets' names: <c>walk</c>, <c>build</c>, <c>tour</c>, <c>point</c>, <c>flow</c> and <c>auto</c>, what
/// <c>walk</c> and <c>point</c> expand to on each type, and the names that are no preset. <see cref="AnimationAutoTests"/> holds what <c>auto</c> plays.
/// </summary>
public class AnimationPresetNamesTests
{
	[Test]
	public void ThePresetsAreTheFiveStoriesAndAuto() =>
		VerifyEquivalent(AnimationReader.Presets.ToHashSet(), new[] { "walk", "build", "tour", "point", "flow", "auto" }.ToHashSet());

	[Test]
	[Arguments("sequence/docs-sequenceDiagram-001", "auto")]
	[Arguments("zenuml/docs-zenuml-001", "auto")]
	[Arguments("c4/docs-c4-005", "auto")]
	[Arguments("state/docs-stateDiagram-001", "auto")]
	[Arguments("gantt/docs-gantt-001", "auto")]
	[Arguments("git/docs-gitgraph-001", "auto")]
	[Arguments("timeline/docs-timeline-001", "build")]
	[Arguments("user-journey/docs-userJourney-001", "build")]
	public void WalkExpandsAsTheTypesStoryInOrder(string corpusCase, string same)
	{
		var walk = Mermaid.Default.Parse(Framed("walk", corpusCase)).Animation!;
		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Count.Should().BeGreaterThan(1);

		var expanded = Mermaid.Default.ExpandAnimation(Framed("walk", corpusCase));
		expanded.Should().Be(Mermaid.Default.ExpandAnimation(Framed(same, corpusCase)));
		expanded.Should().Contain("\n  tracks:\n");
	}

	[Test]
	public void WalkOnAGraphTravelsEachLinkInSourceOrderAndPlaysAC4DynamicDiagramsRelations()
	{
		var flowchart = Mermaid.Default.Parse("---\nanimation: walk\n---\nflowchart LR\n  A --> B\n  A --> C\n  B --> D\n").Animation!;
		flowchart.Tracks.Where(t => t.Travel is not null).Select(t => (t.Target, t.Travel!.Dot is not null)).Should().Equal([("A-->B", true), ("A-->C", true), ("B-->D", true)]);

		var dynamic = Mermaid.Default.Parse(Framed("walk", "c4/docs-c4-005")).Animation!;
		dynamic.Tracks.Where(t => t.Travel is not null).Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
	}

	[Test]
	[Arguments("user-journey/docs-userJourney-001")]
	[Arguments("kanban/docs-kanban-003")]
	[Arguments("mindmap/docs-mindmap-001")]
	[Arguments("treeView/docs-treeView-001")]
	[Arguments("pie/docs-pie-001")]
	[Arguments("xychart/docs-xyChart-001")]
	[Arguments("radar/docs-radar-002")]
	[Arguments("quadrant-chart/docs-quadrantChart-001")]
	[Arguments("treemap/docs-treemap-001")]
	[Arguments("venn/docs-venn-001")]
	[Arguments("packet/docs-packet-001")]
	[Arguments("sankey/docs-sankey-001")]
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

	[Test]
	public void PointWithNothingToPickIsAProblemThatNamesThePresets()
	{
		var animation = Mermaid.Default.Parse("---\nanimation: point\n---\nflowchart LR\n  A --> B\n").Animation!;

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("the flowchart has nothing for the preset 'point' to pick yet, so it animates nothing: write walk, build, tour or flow");
		animation.Tracks.Should().BeEmpty();
	}

	[Test]
	[Arguments("trace")]
	[Arguments("pulse")]
	[Arguments("play")]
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

	/// <summary>A corpus case with <c>animation:</c> and <paramref name="block"/> in its front matter, which it may have already.</summary>
	internal static string Framed(string block, string corpusCase)
	{
		var source = File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);
		return source.StartsWith("---\n", StringComparison.Ordinal)
			? $"---\nanimation: {block}\n{source[4..]}"
			: $"---\nanimation: {block}\n---\n{source}";
	}
}
