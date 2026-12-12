using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Ishikawa diagrams, Cynefin diagrams, Wardley maps and swimlanes: their targets, natural order and <c>auto</c>, and
/// both outputs on a corpus case of each.
/// </summary>
public class AnimationIshikawaCynefinWardleyTests
{
	private const string Ishikawa = "ishikawa/docs-ishikawa-001";
	private const string Cynefin = "cynefin/docs-cynefin-002";
	private const string Wardley = "wardley/docs-wardley-001";
	private const string Swimlane = "swimlanes/docs-swimlanes-001";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Fishbone = """
		ishikawa-beta
		    Late delivery
		    People
		        Training
		    Machine
		        Old parts
		            Worn belt
		        Training
		""";

	private const string Overflowing = """
		cynefin-beta
		  confusion
		    "One"
		    "Two"
		    "Three"
		    "Four"
		    "Five"
		  complex --> complex : "Dropped"
		  complex --> clear
		""";

	[Test]
	public void AnIshikawaCauseIsNamedByItsTextOrPathAndBuildsCauseByCause()
	{
		var named = Animate("steps:\n  - show: Old parts\n  - show: Machine/Training\n  - show: Late delivery", Fishbone);
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["Machine/Old parts", "Machine/Training", "Late delivery"]);

		var shared = Animate("steps:\n  - show: Training", Fishbone).Problems.Single();
		shared.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		shared.Message.Should().Contain("People/Training");

		Steps(Animate("build", Fishbone), "0-1 Late delivery", "1-2 People", "2-3 Machine");
		Steps(Animate("preset: auto", Fishbone), "0-1 Late delivery", "1-2 People", "2-3 Machine");
		Animate("build", Fishbone).Tracks.Select(t => t.Elements.Single().Id).Should()
			.Equal(["Late delivery", "People", "People/Training", "Machine", "Machine/Old parts", "Machine/Training", "Machine/Old parts/Worn belt"]);
	}

	[Test]
	public void AnIshikawaCauseExpandsAndAFocusLightsTheCausesBelowIt()
	{
		var expand = Animate("steps:\n  - expand: Machine", Fishbone);
		expand.Problems.Should().BeEmpty($"{string.Join('\n', expand.Problems)}");
		expand.Tracks.Select(t => (t.Elements.Single().Id, t.Keyframes[0].At.TotalSeconds)).Should()
			.Equal([("Machine/Old parts", 0d), ("Machine/Training", 0d), ("Machine/Old parts/Worn belt", 0.5)]);

		var focus = Animate("tracks:\n  - target: Machine\n    focus:\n      - { at: 0s, value: on }", Fishbone).Tracks.Single();
		focus.Elements.Select(e => e.Id).Should().Equal(["Machine", "Machine/Old parts", "Machine/Training", "Machine/Old parts/Worn belt"]);
	}

	[Test]
	public void ACynefinDiagramsDomainsItemsAndTransitionsAreTargets()
	{
		var named = Animate("steps:\n  - show: [Complex, clear, Market research]\n  - travel: complex -> complicated |Pattern identified|", Corpus(Cynefin));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["complex", "clear", "complex/Market research", "transition-1"]);

		var missing = Animate("steps:\n  - travel: complex -> clear", Corpus(Cynefin)).Problems.Single();
		missing.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		missing.Message.Should().Contain("has no transition to");

		// The domains are there from the start: the items arrive domain by domain, then each transition.
		Steps(
			Animate("build", Corpus(Cynefin)),
			"0-1 Market research",
			"1-2 Competitive analysis",
			"2-3 Standard pricing",
			"3-4 Crisis management",
			"4-5 Pattern identified",
			"5-6 Best practice codified",
			"6-7 Complacency",
			"7-8 Stabilized");
		Animate("preset: auto", Corpus(Cynefin)).Steps.Should().HaveCount(8);
	}

	[Test]
	public void ConfusionsUndrawnItemsAreNoTargetAndItsOverflowBadgeIsOne()
	{
		var build = Animate("build", Overflowing);
		build.Problems.Should().BeEmpty($"{string.Join('\n', build.Problems)}");
		build.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["confusion/One", "confusion/Two", "confusion/Three", "confusion/more", "transition-1"]);
		Animate("steps:\n  - show: \"+2 more\"", Overflowing).Tracks.Single().Elements.Single().Id.Should().Be("confusion/more");
		Animate("steps:\n  - show: Four", Overflowing).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[Test]
	public void AWardleyMapsComponentsLinksAndEvolvesAreTargets()
	{
		var named = Animate("steps:\n  - travel: Business -> Cup of Tea -> Hot Water\n  - travel: evolve:Kettle\n  - draw: Power evolves", Corpus(Wardley));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["link-1", "link-3", "evolve:Kettle", "evolve:Power"]);

		Steps(Animate("build", Corpus(Wardley)), "0-1 Business", "1-2 Cup of Tea", "2-3 Tea", "3-4 Kettle", "4-5 Power", "5-6 Power evolves");

		var flow = Animate("preset: flow", Corpus(Wardley));
		flow.Tracks.Select(t => t.Target).Should().Equal(["Business-->Cup of Tea", "Cup of Tea-->Hot Water", "Hot Water-->Kettle", "Kettle-->Power"]);
		Animate("preset: flow\npath: [Kettle, Power]", Corpus(Wardley)).Tracks.Select(t => t.Target).Should().Equal(["Kettle-->Power"]);

		var note = Animate("steps:\n  - show: Standardising power allows Kettles to evolve faster", Corpus(Wardley)).Problems.Single();
		note.Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[Test]
	public void ASwimlanesLanesAreGroupsAndItAnimatesAsAFlowchart()
	{
		var lanes = Animate("steps:\n  - show: Warehouse\n  - travel: Pay -> Pick", Corpus(Swimlane));
		lanes.Problems.Should().BeEmpty($"{string.Join('\n', lanes.Problems)}");
		lanes.Tracks.SelectMany(t => t.Elements).Select(e => (e.Id, e.Kind)).Should().Equal([("Warehouse", AnimationElementKind.Group), ("L_Pay_Pick_0", AnimationElementKind.Edge)]);
		var auto = Animate("preset: auto", Corpus(Swimlane));
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Opacity, AnimationProperty.Travel]);
		auto.Steps.Should().Equal(Animate("walk", Corpus(Swimlane)).Steps);
	}

	[Test]
	[Arguments(Ishikawa)]
	[Arguments(Cynefin)]
	[Arguments(Wardley)]
	[Arguments(Swimlane)]
	public void BothOutputsPlayEachFormAndTheLayersStackToTheStill(string corpusCase)
	{
		foreach (var block in Blocks(corpusCase))
		{
			var source = Framed(block, Corpus(corpusCase));
			var rendered = Mermaid.Default.Render(source, Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } });
			var animated = NotNull(rendered.Animation);

			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{block}\n{string.Join('\n', problems)}");
			animated.Layers.Where(l => !l.Id.StartsWith("static:", StringComparison.Ordinal)).Should().NotBeEmpty(block);
			if (block is "animation: build")
			{
				var still = Mermaid.Default.RenderSvg(source, Attributes);
				var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).ToList();
				stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(still), block);
				animated.FrameAt(animated.Animation!.Duration).Should().Be(still, block);
			}

			var stylesheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
			stylesheet.Should().Contain("class=\"stm-anim stm-anim-0\"", block);
			stylesheet.Should().Contain("-stm-anim-0", block);
			for (var step = 0; step < animated.Animation!.Steps.Count; step++)
			{
				SvgDocuments.Checked(animated.FrameAtStep(step));
			}
		}
	}

	[Test]
	[Arguments(Ishikawa, "Equipment/LENS")]
	[Arguments(Cynefin, "chaotic")]
	[Arguments(Wardley, "Kettle")]
	public void AScaledElementsGroupsHoldItsExtentAndAnUnscaledOnesDoNot(string corpusCase, string target)
	{
		var scaled = Framed($"animation:\n  highlights:\n    - node: {target}", Corpus(corpusCase));
		var shown = Framed($"animation:\n  steps:\n    - show: {target}", Corpus(corpusCase));
		Extents(Mermaid.Default.RenderSvg(scaled)).Should().BeGreaterThan(0);
		Extents(Mermaid.Default.RenderSvg(shown)).Should().Be(0);

		var layered = NotNull(Mermaid.Default.Render(scaled, Attributes).Animation);
		ManifestRules.Problems(layered.Manifest!, bundle: false).Should().BeEmpty();
		layered.Manifest.Should().Contain("\"center\"");
	}

	[Test]
	[Arguments(Ishikawa)]
	[Arguments(Cynefin)]
	[Arguments(Wardley)]
	public void AStillDiagramDrawsWhatItDrewBefore(string corpusCase)
	{
		var source = Corpus(corpusCase);
		Mermaid.Default.RenderSvg(source).Should().NotContain("stm-anim");
		Mermaid.Default.RenderSvg(source, Attributes).Should().NotContain("stm-");
	}

	private static string[] Blocks(string corpusCase) => corpusCase switch
	{
		Ishikawa => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - expand: Equipment\n      mark: { LENS: warn }\n    - highlight: Dirty lens\n      callout: { at: Dirty lens, text: clean it }\n    - focus: Process\n      badge: { at: User, text: often, as: fail }\n  highlights:\n    - node: Too dark"],
		Cynefin => ["animation: auto", "animation: build", "animation: walk", "animation:\n  steps:\n    - travel: complex -> complicated \"Pattern identified\"\n      mark: { Complex: warn }\n    - highlight: Competitive analysis\n      badge: { at: clear, text: next }\n    - callout: { at: Standard pricing, text: cheap }\n      focus: [chaotic, Crisis management]\n    - cut: clear -> chaotic\n  highlights:\n    - node: chaotic"],
		Wardley => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - travel: Business -> Cup of Tea -> Hot Water -> Kettle \"order\"\n      mark: { Kettle: warn, Hot Water -> Kettle: ok }\n    - travel: evolve:Kettle\n      badge: { at: Kettle, text: commodity }\n    - fail: Power\n      callout: { at: Power, text: grid }\n    - cut: Kettle -> Power\n  highlights:\n    - flow: Cup of Tea -> Tea"],
		_ => ["animation: auto", "animation: build", "animation:\n  steps:\n    - travel: Browse -> Pay -> Pick\n      mark: { Pay: ok }\n    - focus: Warehouse\n      callout: { at: Warehouse, text: busy }\n    - fail: Invoice"],
	};

	/// <summary>How many animated groups of the stylesheet output end with an unpainted rect, an element's extent.</summary>
	private static int Extents(string svg) =>
		XDocument.Parse(SvgDocuments.Checked(svg)).Descendants()
			.Where(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.StartsWith("stm-anim stm-anim-", StringComparison.Ordinal) == true)
			.Select(g => g.Elements().Last())
			.Count(e => e.Name.LocalName == "rect" && (string?)e.Attribute("fill") == "none" && (string?)e.Attribute("stroke") == "none");

	private static string Framed(string block, string body) =>
		body.StartsWith("---\n", StringComparison.Ordinal) ? $"---\n{block}\n{body[4..]}" : $"---\n{block}\n---\n{body}";

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);
}
