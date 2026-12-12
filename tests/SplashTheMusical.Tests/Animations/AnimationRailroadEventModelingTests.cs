using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Railroad and event modeling diagrams: their targets, natural order and <c>auto</c>, and both outputs on corpus cases
/// of each.
/// </summary>
public class AnimationRailroadEventModelingTests
{
	private const string Railroad = "railroad/docs-railroad-005";
	private const string RailroadJson = "railroad/e2e-railroad-pr-check-ir-multiple-rules-in-one-diagram";
	private const string EventModeling = "eventmodeling/docs-eventmodeling-006";
	private const string EventModelingSources = "eventmodeling/e2e-eventmodeling-pr-check-with-multiple-source-relations";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Grammar = """
		railroad-ebnf-beta
		list = "[" item { "," item } "]" ;
		item = digit | "-" digit ;
		digit = "0" | "1" ;
		list = "(" ")" ;
		""";

	private const string Cart = """
		eventmodeling

		tf 01 ui CartUI
		tf 02 cmd AddItem
		tf 03 evt ItemAdded
		tf 04 ui CartUI
		tf 05 evt Inventory.Reserved ->> 02
		tf 06 evt Inventory.Released ->> 05 ->> 02
		""";

	[Test]
	public void ARailroadRuleIsNamedByItsNameAndItsBoxesByTextOrPath()
	{
		var named = Animate("steps:\n  - show: [item, \"[\", item/digit, list/item (2), list (2), \"(\"]", Grammar);
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => (e.Id, e.Kind)).Should().Equal(
		[
			("item", AnimationElementKind.Node),
			("list/[", AnimationElementKind.Node),
			("item/digit", AnimationElementKind.Node),
			("list/item (2)", AnimationElementKind.Node),
			("list (2)", AnimationElementKind.Node),
			("list (2)/(", AnimationElementKind.Node),
		]);

		var shared = Animate("steps:\n  - show: \",\"", Grammar + "\nother = \",\" ;").Problems.Single();
		shared.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		shared.Message.Should().Contain("list/,");

		// An exception's terminal and a lookahead are boxes as the diagram draws them.
		var drawn = Animate("steps:\n  - show: [a/-, a/z]", "railroad-ebnf-beta\na = \"y\" - \"z\" ;");
		drawn.Problems.Should().BeEmpty($"{string.Join('\n', drawn.Problems)}");
		Animate("steps:\n  - show: \"? !\\\"x\\\" ?\"", "railroad-peg-beta\na <- !\"x\" \"y\" ;").Problems.Should().BeEmpty();
	}

	[Test]
	public void ARailroadDiagramBuildsRuleByRule()
	{
		Steps(Animate("build", Grammar), "0-1 list", "1-2 item", "2-3 digit", "3-4 list");
		Steps(Animate("preset: auto", Grammar), "0-1 list", "1-2 item", "2-3 digit", "3-4 list");
		Animate("build", Grammar).Tracks.Select(t => t.Elements.Single().Id).Should().Equal(
		[
			"list", "list/[", "list/item", "list/,", "list/item (2)", "list/]",
			"item", "item/digit", "item/-", "item/digit (2)",
			"digit", "digit/0", "digit/1",
			"list (2)", "list (2)/(", "list (2)/)",
		]);

	}

	[Test]
	public void ARailroadRuleExpandsAndAFocusLightsItsBoxes()
	{
		var expand = Animate("steps:\n  - show: list\n  - expand: item", Grammar);
		expand.Problems.Should().BeEmpty($"{string.Join('\n', expand.Problems)}");
		expand.Tracks.Skip(1).Select(t => t.Elements.Single().Id).Should().Equal(["item/digit", "item/-", "item/digit (2)"]);

		var focus = Animate("tracks:\n  - target: item\n    focus:\n      - { at: 0s, value: on }", Grammar).Tracks.Single();
		focus.Elements.Select(e => e.Id).Should().Equal(["item", "item/digit", "item/-", "item/digit (2)"]);
	}

	[Test]
	public void AnEventModelingFrameIsNamedByItsNameOrEntityAndALaneByItsLabel()
	{
		var named = Animate("steps:\n  - show: [\"01\", AddItem, Events, \"Stream: Inventory\", \"Stream: Inventory (2)\"]\n  - travel: 01 -> 02 -> 03\n  - travel: 05 -> 06", Cart);
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => (e.Id, e.Kind)).Should().Equal(
		[
			("01", AnimationElementKind.Node),
			("02", AnimationElementKind.Node),
			("Events", AnimationElementKind.Group),
			("Stream: Inventory", AnimationElementKind.Group),
			("Stream: Inventory (2)", AnimationElementKind.Group),
			("relation-1", AnimationElementKind.Edge),
			("relation-2", AnimationElementKind.Edge),
			("relation-6", AnimationElementKind.Edge),
		]);

		var shared = Animate("steps:\n  - show: CartUI", Cart).Problems.Single();
		shared.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		shared.Message.Should().Contain("01");

		var missing = Animate("steps:\n  - travel: 01 -> 03", Cart).Problems.Single();
		missing.Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[Test]
	public void AnEventModelingDiagramBuildsFrameByFrameWithTheRelationsIntoEach()
	{
		Steps(Animate("build", Cart), "0-1 CartUI", "1-2 AddItem", "2-3 ItemAdded", "3-4 CartUI", "4-5 Inventory.Reserved", "5-6 Inventory.Released");
		Steps(Animate("preset: auto", Cart), "0-1 CartUI", "1-2 AddItem", "2-3 ItemAdded", "3-4 CartUI", "4-5 Inventory.Reserved", "5-6 Inventory.Released");
		Animate("build", Cart).Tracks.Select(t => t.Elements.Single().Id).Should().Equal(
		[
			"01", "UI/Automation",
			"02", "Command/Read Model", "relation-1",
			"03", "Events", "relation-2",
			"04", "relation-3",
			"05", "Stream: Inventory", "relation-4",
			"06", "Stream: Inventory (2)", "relation-5", "relation-6",
		]);
		Animate("walk", Cart).Tracks.Where(t => t.Travel is not null).Select(t => t.Target).Should().Equal(["01-->02", "02-->03", "03-->04", "02-->05", "02-->06", "05-->06"]);
	}

	[Test]
	[Arguments(Railroad)]
	[Arguments(RailroadJson)]
	[Arguments(EventModeling)]
	[Arguments(EventModelingSources)]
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
	public void AScaledRulesGroupsHoldItsExtentInTheirOwnCoordinates()
	{
		var scaled = Framed("animation:\n  highlights:\n    - node: number", Corpus(Railroad));
		var shown = Framed("animation:\n  steps:\n    - show: number", Corpus(Railroad));
		var extents = Extents(Mermaid.Default.RenderSvg(scaled));
		extents.Should().HaveCount(4);
		extents.Distinct().Should().HaveCount(1);
		Extents(Mermaid.Default.RenderSvg(shown)).Should().BeEmpty();

		var layered = NotNull(Mermaid.Default.Render(scaled, Attributes).Animation);
		ManifestRules.Problems(layered.Manifest!, bundle: false).Should().BeEmpty();
		layered.Manifest.Should().Contain("\"center\"");
	}

	[Test]
	[Arguments(Railroad)]
	[Arguments(RailroadJson)]
	[Arguments(EventModeling)]
	[Arguments(EventModelingSources)]
	public void AStillDiagramDrawsWhatItDrewBefore(string corpusCase)
	{
		var source = Corpus(corpusCase);
		Mermaid.Default.RenderSvg(source).Should().NotContain("stm-anim");
		Mermaid.Default.RenderSvg(source, Attributes).Should().NotContain("stm-");
	}

	private static string[] Blocks(string corpusCase) => corpusCase switch
	{
		Railroad => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - show: number\n      mark: { number/sign: warn }\n    - highlight: number/digit\n      callout: { at: \"+\", text: plus }\n    - expand: digit\n      focus: digit\n      badge: { at: \"9\", text: last, as: ok }\n  highlights:\n    - node: sign"],
		RailroadJson => ["animation: auto", "animation: build", "animation:\n  steps:\n    - focus: object\n    - fail: \"object/,\"\n      callout: { at: member/string, text: a key }"],
		EventModeling => ["animation: auto", "animation: build", "animation: walk", "animation: tour", "animation:\n  steps:\n    - travel: 01 -> 02 -> 03\n      mark: { ItemAdded: ok }\n    - travel: 04 -> 05 -> 06 -> 07\n      badge: { at: ChangeInventory, text: retry, as: warn }\n    - focus: \"Stream: Cart\"\n      callout: { at: Events, text: the stream }\n    - cut: 05 -> 06\n  highlights:\n    - node: \"02\""],
		_ => ["animation: auto", "animation: build", "animation:\n  steps:\n    - travel: 02 -> 04\n    - travel: 03 -> 04\n      mark: { ItemChanged: fail }"],
	};

	/// <summary>The extent rects of the animated groups of the stylesheet output, each as its x, y, width and height.</summary>
	private static List<string> Extents(string svg) =>
		XDocument.Parse(SvgDocuments.Checked(svg)).Descendants()
			.Where(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.StartsWith("stm-anim stm-anim-", StringComparison.Ordinal) == true)
			.Select(g => g.Elements().Last())
			.Where(e => e.Name.LocalName == "rect" && (string?)e.Attribute("fill") == "none" && (string?)e.Attribute("stroke") == "none")
			.Select(e => $"{Absolute(e, "x")} {Absolute(e, "y")} {e.Attribute("width")!.Value} {e.Attribute("height")!.Value}")
			.ToList();

	/// <summary>The rect's x or y in the root's coordinates, through the translates of the groups round it.</summary>
	private static double Absolute(XElement rect, string axis)
	{
		var value = double.Parse(rect.Attribute(axis)!.Value, System.Globalization.CultureInfo.InvariantCulture);
		foreach (var parent in rect.Ancestors())
		{
			if ((string?)parent.Attribute("transform") is { } transform && transform.StartsWith("translate(", StringComparison.Ordinal))
			{
				var parts = transform["translate(".Length..^1].Split(',', ' ', StringSplitOptions.RemoveEmptyEntries);
				value += double.Parse(parts[axis == "x" ? 0 : 1], System.Globalization.CultureInfo.InvariantCulture);
			}
		}

		return Math.Round(value, 6);
	}

	private static string Framed(string block, string body) =>
		body.StartsWith("---\n", StringComparison.Ordinal) ? $"---\n{block}\n{body[4..]}" : $"---\n{block}\n---\n{body}";

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);
}
