using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Class, ER and requirement diagrams, which animate as a flowchart does: what their routes and <c>|text|</c> name, their
/// natural order and <c>auto</c>, the steps and highlights in both outputs, and the <see cref="AnimatedSvg.FrameAt"/>
/// stills of a corpus case of each.
/// </summary>
public class AnimationGraphTypesTests
{
	private const string Class = "class/docs-classDiagram-002";
	private const string Er = "er/docs-entityRelationshipDiagram-002";
	private const string Requirement = "requirement/docs-requirementDiagram-002";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	[Test]
	public void BuildShowsEachTypeBreadthFirstFromItsRoots()
	{
		var classes = Animate("build", Corpus(Class));
		Steps(classes, "0-1 Customer", "1-2 Order", "2-3 LineItem");
		Tracks(
			classes,
			"Customer opacity 0s=0, 0.5s=1/ease-out",
			"Order opacity 1s=0, 1.5s=1/ease-out",
			"Customer-->Order opacity 1s=0, 1.5s=1/ease-out",
			"LineItem opacity 2s=0, 2.5s=1/ease-out",
			"Payment opacity 2s=0, 2.5s=1/ease-out",
			"Order-->LineItem opacity 2s=0, 2.5s=1/ease-out",
			"Order-->Payment opacity 2s=0, 2.5s=1/ease-out");

		var er = Animate("build", Corpus(Er));
		Steps(er, "0-1 CUSTOMER", "1-2 ORDER", "2-3 LINE-ITEM");
		VerifyEquivalent(
			er.Tracks.Select(t => t.Elements.Single().Id).ToList(),
			["entity-CUSTOMER-0", "entity-ORDER-1", "id_entity-CUSTOMER-0_entity-ORDER-1_0", "entity-LINE-ITEM-2", "id_entity-ORDER-1_entity-LINE-ITEM-2_1"]);

		var requirement = Animate("build", Corpus(Requirement));
		Steps(requirement, "0-1 checkout_req", "1-2 payment_req");
		Tracks(
			requirement,
			"checkout_req opacity 0s=0, 0.5s=1/ease-out",
			"checkout_service opacity 0s=0, 0.5s=1/ease-out",
			"payment_req opacity 1s=0, 1.5s=1/ease-out",
			"checkout_req-->payment_req opacity 1s=0, 1.5s=1/ease-out",
			"checkout_service-->payment_req opacity 1s=0, 1.5s=1/ease-out");
	}

	[Test]
	public void ANamespaceOrASubgraphComesWithItsFirstMember()
	{
		var classes = Animate("build", "classDiagram\n  namespace Shop {\n    class Cart\n  }\n  Customer --> Cart");
		Tracks(
			classes,
			"Customer opacity 0s=0, 0.5s=1/ease-out",
			"Cart opacity 1s=0, 1.5s=1/ease-out",
			"Shop opacity 1s=0, 1.5s=1/ease-out",
			"Customer-->Cart opacity 1s=0, 1.5s=1/ease-out");

		var er = Animate("build", "erDiagram\n  subgraph Billing\n    INVOICE\n  end\n  CUSTOMER ||--o{ INVOICE : pays");
		Tracks(
			er,
			"CUSTOMER opacity 0s=0, 0.5s=1/ease-out",
			"INVOICE opacity 1s=0, 1.5s=1/ease-out",
			"Billing opacity 1s=0, 1.5s=1/ease-out",
			"CUSTOMER-->INVOICE opacity 1s=0, 1.5s=1/ease-out");
	}

	[Test]
	public void AutoFlowsAlongTheLongestPathOfEachType()
	{
		Tracks(
			Animate("auto", Corpus(Class)),
			"Customer-->Order dash 0s=[9 5]@0, 1s=[9 5]@-42",
			"Order-->LineItem dash 0s=[9 5]@0, 1s=[9 5]@-42");
		Tracks(
			Animate("auto", Corpus(Er)),
			"CUSTOMER-->ORDER dash 0s=[9 5]@0, 1s=[9 5]@-42",
			"ORDER-->LINE-ITEM dash 0s=[9 5]@0, 1s=[9 5]@-42");
		Tracks(
			Animate("auto", Corpus(Requirement)),
			"checkout_req-->payment_req dash 0s=[9 5]@0, 1s=[9 5]@-42");
		Tracks(
			Animate("preset: auto\nfrom: checkout_service", Corpus(Requirement)),
			"checkout_service-->payment_req dash 0s=[9 5]@0, 1s=[9 5]@-42");
	}

	[Test]
	public void ARouteNamesARelationInTheDirectionItIsWrittenAndTextMatchesItsLabel()
	{
		var classes = Animate("steps:\n  - travel: Customer -> Order |places|\n  - travel: Payment -> Order", Corpus(Class));
		classes.Problems.Should().BeEmpty($"{string.Join('\n', classes.Problems)}");
		Tracks(classes, "Customer-->Order |places| travel 0s+1s dot until 1s", "Payment-->Order travel 1s+1s dot until 2s reverse");
		Steps(classes, "0-1 places Customer>Order", "1-2 settled by Payment>Order");
		classes.Tracks[0].Elements.Single().Id.Should().Be("id_Customer_Order_1");

		// Animal <|-- Duck is written from Animal, so Duck -> Animal is its reply.
		var inheritance = Animate("steps:\n  - travel: Duck -> Animal", "classDiagram\n  Animal <|-- Duck");
		Tracks(inheritance, "Duck-->Animal travel 0s+1s dot until 1s reverse");

		var er = Animate("steps:\n  - travel: CUSTOMER -> ORDER |places|\n  - highlight: ORDER -> LINE-ITEM", Corpus(Er));
		er.Problems.Should().BeEmpty($"{string.Join('\n', er.Problems)}");
		er.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["id_entity-CUSTOMER-0_entity-ORDER-1_0", "id_entity-ORDER-1_entity-LINE-ITEM-2_1"]);

		var requirement = Animate("steps:\n  - travel: checkout_service -> payment_req |satisfies|\n  - show: satisfies", Corpus(Requirement));
		requirement.Problems.Should().BeEmpty($"{string.Join('\n', requirement.Problems)}");
		requirement.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["checkout_service-payment_req-1", "checkout_service-payment_req-1"]);
	}

	[Test]
	public void ANameOrATextTheDiagramDoesNotHaveIsAProblemThatSaysWhatItHas()
	{
		var classes = Animate("steps:\n  - show: Custmer", Corpus(Class)).Problems.Single();
		classes.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		classes.Message.Should().StartWith("'Custmer' names no node, subgraph or edge of the class diagram");
		classes.Suggestion.Should().Be("Customer");

		var requirement = Animate("steps:\n  - travel: checkout_service -> payment_req |contains|", Corpus(Requirement)).Problems.Single();
		requirement.Message.Should().Be("checkout_service has no edge to payment_req with the text 'contains'. Its edges with payment_req have 'satisfies'");

		// A class's member and an entity's attribute are no target.
		Animate("steps:\n  - show: name", Corpus(Er)).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[Test]
	[Arguments(Class)]
	[Arguments(Er)]
	[Arguments(Requirement)]
	public void BothOutputsPlayEachPresetAndTheLayersStackToTheStill(string corpusCase)
	{
		foreach (var block in new[] { "animation: auto", "animation: build", "animation: walk", "animation: flow", "animation: tour", Highlights(corpusCase) })
		{
			var source = Framed(block, corpusCase);
			var rendered = Mermaid.Default.Render(source, Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } });
			var animated = NotNull(rendered.Animation);

			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{block}\n{string.Join('\n', problems)}");
			animated.Layers.Where(l => !l.Id.StartsWith("static:", StringComparison.Ordinal)).Should().NotBeEmpty(block);
			var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).ToList();
			var still = Mermaid.Default.RenderSvg(source, Attributes);
			if (!block.Contains("highlights", StringComparison.Ordinal))
			{
				// A highlight's ring and lit links are states the layers draw whole and the still draws only at the end.
				stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(still), block);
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
	public void TheClassDiagramsBuildFramesShowEachClassWithItsRelationsInTurn()
	{
		var animated = Render("animation: build", Class);

		Hidden(animated.FrameAt(TimeSpan.Zero)).Should().Contain("Customer");
		var first = Hidden(animated.FrameAtStep(0));
		first.Should().Equal(["places", "1", "*", "contains", "1", "*", "settled by", "Order", "+String id", "+Date placedAt", "+total() : Money", "LineItem", "+int quantity", "«interface»", "Payment", "+authorise() : bool"], $"{string.Join(" | ", first)}");
		var second = Hidden(animated.FrameAtStep(1));
		second.Should().Equal(["contains", "1", "*", "settled by", "LineItem", "+int quantity", "«interface»", "Payment", "+authorise() : bool"], $"{string.Join(" | ", second)}");
		Hidden(animated.FrameAtStep(2)).Should().BeEmpty();
		Fading(animated.FrameAt(TimeSpan.FromSeconds(1.25))).Should().Contain("Order");
		animated.FrameAt(animated.Animation!.Duration).Should().Be(Mermaid.Default.RenderSvg(Framed("animation: build", Class), Attributes));
	}

	[Test]
	public void TheErDiagramsWalkFramesRunADotAlongEachRelationship()
	{
		var animated = Render("animation: walk", Er);

		animated.Animation!.Steps.Skip(1).Select(s => s.Label).Should().Equal(["places", "contains"]);
		var moving = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(1.5)));
		// The cardinality markers draw circles of their own, so a travel's dot is the circle of radius 4.
		Count(moving, "r=\"4\"").Should().Be(1);
		Count(moving, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(1);
		var first = SvgDocuments.Checked(animated.FrameAtStep(1));
		Count(first, "r=\"4\"").Should().Be(0);
		Count(first, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(1);
		Hidden(first).Should().Contain("contains", $"{string.Join(" | ", Hidden(first))}");
		Hidden(animated.FrameAtStep(2)).Should().BeEmpty();
	}

	[Test]
	public void TheRequirementDiagramsHighlightFramesRingANodeAndLightAPath()
	{
		var animated = Render(Highlights(Requirement), Requirement);

		var stylesheet = Mermaid.Default.RenderSvg(Framed(Highlights(Requirement), Requirement));
		stylesheet.Should().Contain("@keyframes", stylesheet);
		var layers = animated.Layers.Select(l => l.Id).ToList();
		layers.Should().Contain("checkout_req");
		layers.Should().Contain("checkout_service-payment_req-1");
		var still = Mermaid.Default.RenderSvg(Framed(Highlights(Requirement), Requirement), Attributes);
		var breathing = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(1)));
		breathing.Should().NotBe(still);
		breathing.Should().Contain("scale(1.05", breathing);
	}

	private static string Highlights(string corpusCase) => corpusCase switch
	{
		Class => "animation:\n  highlights:\n    - node: Order\n      as: warn\n    - path: Customer -> Order -> LineItem\n    - flow: Order -> Payment",
		Er => "animation:\n  highlights:\n    - node: ORDER\n    - path: CUSTOMER -> ORDER |places|\n      as: ok\n    - flow: ORDER -> LINE-ITEM",
		_ => "animation:\n  highlights:\n    - node: checkout_req\n      as: fail\n    - path: checkout_service -> payment_req |satisfies|\n    - flow: checkout_req -> payment_req",
	};

	private static AnimatedSvg Render(string block, string corpusCase) =>
		NotNull(Mermaid.Default.Render(Framed(block, corpusCase), Attributes).Animation);

	private static string Framed(string block, string corpusCase) => $"---\n{block}\n---\n{Corpus(corpusCase)}";

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);

	/// <summary>The texts of a frame inside a group of opacity 0, in document order.</summary>
	private static List<string> Hidden(string frame) => Texts(frame, opacity => opacity == "0");

	/// <summary>The texts of a frame inside a group of an opacity between 0 and 1, in document order.</summary>
	private static List<string> Fading(string frame) => Texts(frame, opacity => opacity is not "0" and not "1");

	private static List<string> Texts(string frame, Func<string, bool> opacity)
	{
		var document = XDocument.Parse(SvgDocuments.Checked(frame));
		return [.. document.DescendantNodes().OfType<XText>()
			.Where(t => t.Parent is { Name.LocalName: not ("style" or "title" or "desc" or "metadata") })
			.Where(t => t.Value.Trim().Length > 0)
			.Where(t => t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") is { } value && opacity(value)))
			.Select(t => t.Value.Trim())];
	}

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}
}
