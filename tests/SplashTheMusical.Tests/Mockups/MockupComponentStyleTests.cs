using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's Styles of a component: the rules of a component's own <c>style</c> reach the root of each use and
/// what is under it, as CSS's <c>@scope</c> matches, and the cascade orders them by specificity, then by the nearest
/// root, then by order.
/// </summary>
public class MockupComponentStyleTests
{
	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]);

	private static readonly (double R, double G, double B, double A, bool Current) Accent = MockupValues.Rgb(0x1565c0);

	private static List<MockupNode> Nodes(string source, string? state = null)
	{
		var document = MockupParserTests.Parse(source);
		var shown = state is null ? null : document.States.Find(s => s.Slug == state);
		var nodes = new List<MockupNode>();
		Walk(new MockupCascade(document).Root(document, dark: false, shown), nodes);
		return nodes;
	}

	private static void Walk(MockupNode node, List<MockupNode> into)
	{
		into.Add(node);
		foreach (var child in node.Children)
		{
			Walk(child, into);
		}
	}

	private static MockupNode Text(List<MockupNode> nodes, string text) => Single(nodes.Where(node => node.Element?.Text == text).ToList());

	private static MockupNode Id(List<MockupNode> nodes, string id) => Single(nodes.Where(node => node.Id == id).ToList());

	private const string Cards = """
		mockup
		preset: none
		components:
		  PlanCard:
		    props:
		      title:
		    style: |
		      h3 { color: #1565c0 }
		      :scope { padding: 4px }
		      :scope.selected { padding: 16px }
		      .card { margin-top: 30px }
		    body:
		      - .card:
		          - h3: $title
		          - slot:
		  Chip:
		    props:
		      text:
		    body:
		      - div.chip:
		          - h3: $text
		body:
		  - h3: Outside
		  - section#parent:
		      - h3: Beside
		      - PlanCard#one:
		          title: First
		          children:
		            - h3: Slotted
		            - p.selected: Not a root
		            - Chip: In a chip in a card
		  - PlanCard#two.selected:
		      title: Second
		      children:
		        - PlanCard#inner: { title: Inner }
		  - PlanCard#three: { title: Third, class: selected }
		  - Chip: In a chip alone
		""";

	[VerifyTest]
	public void ARuleOfPlanCardColoursTheH3InsideEveryPlanCardAndNoH3OutsideOne()
	{
		var nodes = Nodes(Cards);
		var coloured = nodes.Where(node => node.Tag == "h3" && node.Style.Color.Fields() == Accent).Select(node => node.Element!.Text).ToList();

		coloured.Should().Equal(["First", "Slotted", "In a chip in a card", "Second", "Inner", "Third"]);
		nodes.Count(node => node.Tag == "h3").Should().Be(9);
	}

	[VerifyTest]
	public void ScopeSelectedStylesTheRootOfAUseWithTheClassSelectedAndNoOtherElement()
	{
		var nodes = Nodes(Cards);

		(Id(nodes, "one").Style.Padding[0], Id(nodes, "two").Style.Padding[0], Id(nodes, "three").Style.Padding[0]).Should().Be((4, 16, 16));
		Text(nodes, "Not a root").Style.Padding[0].Should().Be(0);
	}

	[VerifyTest]
	public void ASelectorWithoutScopeMatchesOnlyUnderTheRootSoItReachesTheRootOfACardInsideACard()
	{
		var nodes = Nodes(Cards);

		// .card is the root of each use, and only :scope selects a root from its own use's rules.
		(Id(nodes, "one").Style.Margin[0], Id(nodes, "two").Style.Margin[0], Id(nodes, "inner").Style.Margin[0]).Should().Be((0, 0, 30));
		Id(nodes, "parent").Style.Margin[0].Should().Be(0);
	}

	private const string States = """
		mockup
		preset: none
		states: [list, empty]
		components:
		  Panel:
		    style: |
		      .state-empty :scope .note { padding-left: 20px }
		      .state-empty .note { padding-right: 40px }
		      :root .note { padding-top: 40px }
		    body:
		      - section:
		          - p.note: Inside
		body:
		  - p.note: Outside
		  - Panel:
		""";

	[VerifyTest]
	[Row("list", 0)]
	[Row("empty", 20)]
	public void ASelectorWithScopeMatchesAboveTheRootSoItFollowsTheCanvassState(string state, double left)
	{
		var nodes = Nodes(States, state);
		var inside = Text(nodes, "Inside").Style;

		(inside.Padding[3], inside.Padding[1], inside.Padding[0]).Should().Be((left, 0, 0));
		Text(nodes, "Outside").Style.Padding[3].Should().Be(0);
	}

	[VerifyTest]
	public void SpecificityDecidesFirstThenTheNearestComponentThenTheOrder()
	{
		const string Source = """
			mockup
			preset: none
			style: |
			  p { padding-top: 1px; padding-right: 1px }
			  .box p { padding-left: 1px }
			components:
			  Inner:
			    style: |
			      p { padding-top: 3px; padding-bottom: 3px }
			      :scope { margin-top: 3px }
			    body:
			      - div.inner:
			          - p: Text
			  Outer:
			    style: |
			      p { padding-top: 2px; padding-right: 2px; padding-left: 2px; padding-bottom: 2px }
			      .inner { margin-top: 2px; margin-bottom: 2px }
			    body:
			      - div.box:
			          - Inner:
			  Shell:
			    style: |
			      :scope { margin-left: 4px }
			    body:
			      - Frame:
			  Frame:
			    style: |
			      :scope { margin-left: 5px }
			    body:
			      - div.frame:
			body:
			  - Outer:
			  - Shell#frame:
			""";

		var nodes = Nodes(Source);
		var text = Text(nodes, "Text").Style;
		var inner = Single(nodes.Where(node => node.Classes.Contains("inner")).ToList()).Style;

		// .box p outranks every p, the nearer Inner outranks the Outer written after it, and a component outranks the source.
		(text.Padding[3], text.Padding[0], text.Padding[2], text.Padding[1]).Should().Be((1, 3, 3, 2));
		(inner.Margin[0], inner.Margin[2]).Should().Be((3, 2));
		Id(nodes, "frame").Style.Margin[3].Should().Be(5);
		Id(nodes, "frame").Element!.Components!.Select(component => component.Name).Should().Equal(["Frame", "Shell"]);
	}

	[VerifyTest]
	public void ACustomPropertyOnScopeReachesAComponentUnderIt()
	{
		const string Source = """
			mockup
			preset: none
			components:
			  Chip:
			    props:
			      text:
			    style: |
			      :scope { color: var(--card-accent, #000000) }
			    body:
			      - span.chip: $text
			  PlanCard:
			    style: |
			      :scope { --card-accent: #1565c0 }
			    body:
			      - .card:
			          - Chip: Inside
			body:
			  - PlanCard:
			  - Chip: Outside
			""";

		var nodes = Nodes(Source);

		(Text(nodes, "Inside").Style.Color.Fields(), Text(nodes, "Outside").Style.Color.Fields()).Should().Be((Accent, MockupValues.Rgb(0)));
	}

	[VerifyTest]
	public void TheCanonicalFormWritesAComponentsStyleBetweenItsPropsAndItsBody()
	{
		const string Source = "mockup\ncomponents:\n  Chip:\n    style: |\n      :scope { gap: 4px }\n      h3 { margin: 0 }\n    props:\n      text:\n    body:\n      - span.chip: $text\nbody:\n  - Chip: x\n";

		var written = Mockup.Default.Write(MockupParserTests.Parse(Source));

		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
		written.Should().EndWith("components:\n  Chip:\n    props:\n      text:\n    style: |\n      :scope { gap: 4px }\n      h3 { margin: 0 }\n    body:\n      - span.chip: $text\n");
	}

	[VerifyTest]
	[Row("mockup\nstyle: |\n  :scope { gap: 4px }\nbody:\n  - p: x\n", 3, 3, "':scope' is the root of a component, so it is only for a component's own style, such as ':scope { gap: 8px }' in the 'style' under 'components:' and 'PlanCard:'.")]
	[Row("mockup\ncomponents:\n  Chip:\n    style: |\n      :scope > :hover2 { gap: 4px }\n    body:\n      - span: x\nbody:\n  - Chip:\n", 5, 7, "':hover2' is not supported. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.")]
	[Row("mockup\ncomponents:\n  Chip:\n    style: |\n      @media print { p { gap: 4px } }\n    body:\n      - span: x\nbody:\n  - Chip:\n", 5, 7, "At-rules such as @media and @import are not supported. A stylesheet holds only rules.")]
	public void AProblemOfAStyleHasItsPlace(string source, int line, int column, string message)
	{
		Stm.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Code, problem.Line, problem.Column, problem.Message).Should().Be(("UnknownSelector", line, column, message));
	}

	[VerifyTest]
	public void ARuleOfADrawnComponentThatMatchesNothingIsAWarningAndOneOfAnUnusedComponentIsNot()
	{
		const string Source = """
			mockup
			preset: none
			components:
			  Chip:
			    style: |
			      :scope { gap: 2px }
			      .crad { gap: 4px }
			    body:
			      - span.chip: x
			  Unused:
			    style: |
			      .nothing { gap: 4px }
			    body:
			      - div: y
			body:
			  - Chip:
			""";
		var diagnostics = new List<MermaidDiagnostic>();

		Stm.RenderSvg(Source, new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		(warning.Code, warning.Line, warning.Column).Should().Be(("UnmatchedRule", 7, 7));
		warning.Message.Should().Be("The selector '.crad' of Chip's style matches no element, so its rule draws nothing. It reaches only the root of each use of Chip, which ':scope' selects, and what is under it, so check its tags, classes and ids against the body of Chip and what its uses give its slots.");
	}
}
