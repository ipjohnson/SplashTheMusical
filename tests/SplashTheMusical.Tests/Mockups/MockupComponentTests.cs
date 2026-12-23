using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's Components: a component a source defines with props and slots, each use of it drawn as its root,
/// and the problems of each.
/// </summary>
public class MockupComponentTests
{
	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]);

	private const string Plans = """
		mockup
		components:
		  PlanCard:
		    props:
		      title:
		      steps: ""
		      status: info
		    body:
		      - .card:
		          class: $status
		          children:
		            - .row:
		                - h3: $title
		                - .spacer:
		                - slot: actions
		            - p.muted: { if: steps, text: $steps }
		            - slot:
		  Chip:
		    props:
		      text:
		    body:
		      - span.chip: $text
		body:
		  - PlanCard:
		      title: Ship the editor
		      steps: 12 of 14
		      status: ok
		      children:
		        - p: Two steps wait for review.
		        - button: { slot: actions, text: Open }
		  - PlanCard.wide: { title: Delete version 1 }
		  - PlanCard#last:
		      title: Write the guide
		      children:
		        - Chip: Blocked
		""";

	[VerifyTest]
	public void ThreeUsesOfPlanCardDrawThreeCardsEachWithItsOwnTitleAndChildren()
	{
		var document = MockupParserTests.Parse(Plans);
		var cards = document.Drawn;

		cards.Select(card => card.Tag).Should().Equal(["div", "div", "div"]);
		cards.Select(card => card.Children[0].Children[0].Text).Should().Equal(["Ship the editor", "Delete version 1", "Write the guide"]);
		cards.Select(card => string.Join(' ', card.Children.Select(child => child.Tag))).Should().Equal(["div p p", "div", "div span"]);
		cards.Select(card => string.Join(' ', card.Children[0].Children.Select(child => child.Tag))).Should().Equal(["h3 div button", "h3 div", "h3 div"]);
		(cards[0].Children[1].Text, cards[0].Children[2].Text, cards[0].Children[0].Children[2].Text).Should().Be(("12 of 14", "Two steps wait for review.", "Open"));
		document.Body.Select(use => use.Tag).Should().Equal(["PlanCard", "PlanCard", "PlanCard"]);
		var svg = Stm.RenderSvg(Plans);
		svg.Should().Contain(">Ship the editor</text>");
		svg.Should().Contain(">Delete version 1</text>");
		svg.Should().Contain(">Two steps wait for review.</text>");
		svg.Should().Contain(">Blocked</text>");
	}

	[VerifyTest]
	public void AScalarGivesThePropTextAndTheKeysClassesAndIdGoOnTheRoot()
	{
		var cards = MockupParserTests.Parse(Plans).Drawn;

		cards.Select(card => (card.Id, string.Join(' ', card.Classes))).Should().Equal([(null, "card ok"), (null, "card info wide"), ("last", "card info")]);
		var chip = cards[2].Children[1];
		(chip.Tag, string.Join(' ', chip.Classes), chip.Text).Should().Be(("span", "chip", "Blocked"));
	}

	[VerifyTest]
	public void APropTakesARowsValueAndASlotsChildrenReadTheRowsWhereTheUseStands()
	{
		const string Source = """
			mockup
			data:
			  plans:
			    - { name: Ship, owner: Ada }
			    - { name: Docs, owner: Lin }
			components:
			  Card:
			    props:
			      title:
			    body:
			      - .card:
			          - h3: $title
			          - slot:
			body:
			  - Card:
			      each: plans
			      title: $name
			      children:
			        - p: $owner
			""";

		var cards = MockupParserTests.Parse(Source).Drawn;

		cards.Select(card => (card.Children[0].Text, card.Children[1].Text)).Should().Equal([("Ship", "Ada"), ("Docs", "Lin")]);
	}

	[VerifyTest]
	public void AComponentInsideAComponentSendsItsSlotWhatTheOuterOnesPropsGive()
	{
		const string Source = """
			mockup
			components:
			  Shell:
			    props:
			      title:
			    body:
			      - main:
			          - Bar:
			              label: $title
			              children:
			                - span: { slot: end, text: "$title, again" }
			          - slot:
			  Bar:
			    props:
			      label:
			    body:
			      - header.toolbar:
			          - h2: $label
			          - slot: end
			body:
			  - Shell:
			      title: Plans
			      children:
			        - Bar: { label: Inner }
			""";

		var main = Single(MockupParserTests.Parse(Source).Drawn);

		(main.Tag, main.Children.Count).Should().Be(("main", 2));
		main.Children.Select(bar => bar.Children[0].Text).Should().Equal(["Plans", "Inner"]);
		(main.Children[0].Children[1].Text, main.Children[1].Children.Count).Should().Be(("Plans, again", 1));
	}

	[VerifyTest]
	public void ClassStyleInAndIfKeepTheirMeaningOnAUse()
	{
		const string Source = """
			mockup
			states: [Empty, List]
			components:
			  Note:
			    props:
			      text:
			      tone: ""
			    body:
			      - p:
			          style: "color: red"
			          text: $text
			body:
			  - Note: { text: Always, class: big wide, style: "margin: 4px" }
			  - Note: { text: Listed, in: List }
			""";

		Stm.TryParse(Source + "\n  - Note: { text: Toned, if: tone }\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics[0].Message.Should().Be("'if: tone' reads a field of a row, and the element is under no repeat. Put it under an element with 'each', such as 'each: plans'.");
		var notes = MockupParserTests.Parse(Source).Drawn;
		(string.Join(' ', notes[0].Classes), notes[0].StyleText, notes[0].Style.Count).Should().Be(("big wide", "color: red; margin: 4px", 2));
		VerifyEquivalent(NotNull(notes[1].In), ["list"]);
		notes[0].In.Should().BeNull();
	}

	[VerifyTest]
	public void AnIfInTheBodyReadsAPropAndASlotGivenNothingDrawsNothing()
	{
		var cards = MockupParserTests.Parse(Plans).Drawn;

		cards[1].Children.Should().HaveCount(1);
		cards[1].Children[0].Children.Select(child => child.Tag).Should().Equal(["h3", "div"]);
	}

	[VerifyTest]
	public void AUseNeedsNoDataAndASourceWithAnUnusedComponentDrawsItsBody()
	{
		var document = MockupParserTests.Parse("mockup\ncomponents:\n  Chip:\n    body:\n      - span: x\nbody:\n  - p: y\n");

		Single(document.Drawn).Text.Should().Be("y");
		Single(document.Components).Name.Should().Be("Chip");
	}

	[VerifyTest]
	public void TheCanonicalFormWritesComponentsAfterTheBodyAndAScalarPropAfterTheKey()
	{
		var written = Mockup.Default.Write(MockupParserTests.Parse(Plans));

		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
		LineAssert.Equal(
			written.Split('\n'),
			"mockup",
			"body:",
			"  - PlanCard:",
			"      title: Ship the editor",
			"      steps: 12 of 14",
			"      status: ok",
			"      children:",
			"        - p: Two steps wait for review.",
			"        - button: { text: Open, slot: actions }",
			"  - PlanCard.wide: { title: Delete version 1 }",
			"  - PlanCard#last:",
			"      title: Write the guide",
			"      children:",
			"        - Chip: Blocked",
			"components:",
			"  PlanCard:",
			"    props:",
			"      title:",
			"      steps: \"\"",
			"      status: info",
			"    body:",
			"      - .card:",
			"          class: $status",
			"          children:",
			"            - .row:",
			"                - h3: $title",
			"                - .spacer:",
			"                - slot: actions",
			"            - p.muted: { text: $steps, if: steps }",
			"            - slot:",
			"  Chip:",
			"    props:",
			"      text:",
			"    body:",
			"      - span.chip: $text",
			"");
	}

	private const string Defined = """
		mockup
		components:
		  PlanCard:
		    props:
		      title:
		      status: info
		    body:
		      - .card:
		          - h3: $title
		          - slot: actions
		          - slot:
		  Chip:
		    props:
		      text:
		    body:
		      - span.chip: $text
		body:

		""";

	[VerifyTest]
	[Row("  - PlanCard: { title: x, titel: y }\n", 18, 27, "UnknownProp", "'titel' is not a prop of PlanCard. Its props are title and status.")]
	[Row("  - PlanCard: Ship\n", 18, 15, "UnknownProp", "'text' is not a prop of PlanCard. The text after 'PlanCard:' gives the prop text. Its props are title and status.")]
	[Row("  - PlanCard: { status: ok }\n", 18, 5, "MissingProp", "PlanCard needs the prop 'title', which has no default. Give it on the use, as '- PlanCard: { title: ... }', or give the prop a default.")]
	[Row("  - Chip:\n      text: x\n      children:\n        - p: y\n", 21, 11, "UnknownSlot", "Chip has no default slot, so a child without 'slot' is drawn nowhere. Chip has no slots, so a use gives it no children. Put '- slot:' in the body of Chip.")]
	[Row("  - PlanCard:\n      title: x\n      children:\n        - p: { slot: footer, text: y }\n", 21, 22, "UnknownSlot", "'footer' is not a slot of PlanCard. Its slots are 'actions' and the default slot.")]
	[Row("  - PlanCrd: x\n", 18, 5, "UnknownComponent", "'PlanCrd' is not a component. The components are PlanCard and Chip. The built-in components are AppBar, NavigationRail, NavigationBar, NavigationDrawer, NavigationDestination, Tabs, Tab, Card, List, ListItem, Dialog, Menu, Divider, DataTable, Button, IconButton, TextField, Checkbox, Radio, Switch, Badge, Snackbar and ProgressIndicator.")]
	[Row("  - div:\n      - p: { slot: actions, text: x }\n", 19, 20, "InvalidElement", "'slot: actions' sends a child of a component's use to a slot, and its parent is 'div'. Put it under a use, such as '- PlanCard:' with the 'p' under it.")]
	[Row("  - PlanCard: { title: x, class: \"a b\", wide: y }\n", 18, 41, "UnknownProp", "'wide' is not a prop of PlanCard. Its props are title and status.")]
	public void AProblemOfAUseHasItsPlaceItsCodeAndWhatToWrite(string body, int line, int column, string code, string message)
	{
		Stm.TryParse(Defined.TrimEnd('\n') + "\n" + body, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Severity, problem.Code, problem.Line, problem.Column, problem.Message).Should().Be((DiagnosticSeverity.Error, code, line, column, message));
	}

	[VerifyTest]
	[Row("mockup\nbody:\n  - PlanCard: x\n", 3, 5, "UnknownComponent", "'PlanCard' is not a component, and the source defines none. Define it under 'components', with its props and a body of one element, such as 'components:' with '  PlanCard:' and '    body: [.card: $text]' under it. The built-in components are AppBar, NavigationRail, NavigationBar, NavigationDrawer, NavigationDestination, Tabs, Tab, Card, List, ListItem, Dialog, Menu, Divider, DataTable, Button, IconButton, Chip, TextField, Checkbox, Radio, Switch, Badge, Snackbar and ProgressIndicator.")]
	[Row("mockup\ncomponents:\n  Chip:\n    props: { text: x }\n    body:\n      - span: $txt\nbody:\n  - Chip:\n", 6, 9, "UnknownProp", "'$txt' is not a prop of Chip, and a component sees its props and nothing else. Its props are text.")]
	[Row("mockup\ndata:\n  user: { name: Alex }\ncomponents:\n  Chip:\n    body:\n      - span: $user.name\nbody:\n  - Chip:\n", 7, 9, "UnknownProp", "'$user.name' reads a set, and a component sees its props and nothing else. Give the value to a prop on the use, as 'title: $user.name'. Chip has no props.")]
	[Row("mockup\ncomponents:\n  Chip:\n    props: { text: x }\n    body:\n      - span: { if: late, text: $text }\nbody:\n  - Chip:\n", 6, 21, "UnknownProp", "'if: late' names no prop of Chip, and a component's 'if' reads its props. Its props are text.")]
	[Row("mockup\ndata:\n  plans: []\ncomponents:\n  Chip:\n    body:\n      - span: { each: plans, text: x }\nbody:\n  - Chip:\n", 7, 17, "InvalidElement", "'each' is in the body of the component Chip, and a component sees no data. Put 'each' on the use, such as '- Chip: { each: plans }', and give each row's values as props.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - span#x: y\nbody:\n  - Chip:\n", 5, 13, "InvalidElement", "The id 'x' is in the body of the component Chip, which each use draws again, and an id names one element. Write a class, such as 'span.x', or give the use an id, as '- Chip#x:'.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - span:\n          - Chip:\nbody:\n  - Chip:\n", 6, 13, "InvalidElement", "Chip uses itself, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.")]
	[Row("mockup\ncomponents:\n  Aa:\n    body:\n      - div:\n          - Bb:\n  Bb:\n    body:\n      - div:\n          - Aa:\nbody:\n  - Aa:\n", 10, 13, "InvalidElement", "Aa uses itself through Bb, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.")]
	[Row("mockup\ncomponents:\n  chip:\n    body:\n      - span: x\nbody:\n  - p: x\n", 3, 3, "InvalidValue", "'chip' is not a component's name. A name starts with a capital letter, as PlanCard, or holds a hyphen, as plan-card, so that it is never a tag.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - span: x\n      - span: y\nbody:\n  - p: x\n", 5, 7, "InvalidElement", "The body of Chip is one element, its root, and it has 2. Write it as 'body:' with one '- .card:' under it, and the rest under that.")]
	[Row("mockup\ncomponents:\n  Chip:\n    props: { text: x }\nbody:\n  - p: x\n", 3, 3, "InvalidElement", "The component Chip needs a 'body' of one element, its root, such as 'body:' with '  - .card: $title' under it.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - slot:\nbody:\n  - p: x\n", 5, 9, "InvalidElement", "The root of Chip is a slot, and a root is an element. Put the slot in one, such as '- div:' with '- slot:' under it.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - div:\n          - slot:\n          - slot:\nbody:\n  - p: x\n", 7, 13, "InvalidElement", "The default slot is in the body of Chip twice. A slot draws what a use gives it, so give each slot one place.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - div:\n          - slot.x:\nbody:\n  - p: x\n", 6, 13, "InvalidElement", "'slot.x' is not a slot's key. A slot is the key 'slot' alone, as '- slot:' for the default slot or '- slot: actions' for a named one.")]
	[Row("mockup\ncomponents:\n  Chip:\n    props: { class: x }\n    body:\n      - span: x\nbody:\n  - p: x\n", 4, 14, "InvalidValue", "'class' keeps its meaning on a use, so it is never a prop. Name the prop otherwise, such as 'tone'.")]
	[Row("mockup\ncomponents:\n  Chip:\n    props: { text: [a] }\n    body:\n      - span: x\nbody:\n  - p: x\n", 4, 20, "InvalidValue", "A prop's default is a text, such as 'text: info', or nothing for a prop each use gives, as 'text:'.")]
	[Row("mockup\ncomponents:\n  Chip:\n    body:\n      - span: x\nbody:\n  - Chip: { text: [a] }\n", 7, 19, "InvalidValue", "A prop's value is a text, such as 'text: Ship the editor'.")]
	[Row("mockup\ncomponents:\n  Chip:\n    look: round\n    body:\n      - span: x\nbody:\n  - p: x\n", 4, 5, "UnknownKey", "'look' is not a key of a component. The keys are props, style and body.")]
	[Row("mockup\nbody:\n  - div:\n      - slot:\n", 4, 9, "InvalidElement", "'slot' is only for a component's body.")]
	public void AProblemOfAComponentHasItsPlaceItsCodeAndWhatToWrite(string source, int line, int column, string code, string message)
	{
		Stm.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Severity, problem.Code, problem.Line, problem.Column, problem.Message).Should().Be((DiagnosticSeverity.Error, code, line, column, message));
	}

	[VerifyTest]
	public void APropTheBodyLacksIsOneProblemHoweverManyUsesDrawIt()
	{
		const string Source = "mockup\ncomponents:\n  Chip:\n    body:\n      - span: $label\nbody:\n  - Chip:\n  - Chip:\n  - Chip:\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		Single(diagnostics).Code.Should().Be("UnknownProp");
	}

	[VerifyTest]
	public void AUseInAPlaceItsRootCannotStandIsAProblemAtTheRoot()
	{
		const string Source = "mockup\ncomponents:\n  Row:\n    body:\n      - tr:\n          - td: x\nbody:\n  - div:\n      - Row:\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		var problem = Single(diagnostics);
		(problem.Line, problem.Message).Should().Be((5, "A 'tr' is a row of a table, and its parent is 'div'. Put it under a table, such as '- table:' with '- tr:' under it."));
		Stm.TryParse("mockup\ncomponents:\n  Row:\n    body:\n      - tr:\n          - td: x\nbody:\n  - table:\n      - Row:\n", out _, out var none).Should().BeTrue();
		none.Should().BeEmpty();
	}
}
