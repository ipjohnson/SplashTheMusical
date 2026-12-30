using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The kanban layout and renderer: the columns side by side, the cards stacked below the tallest title, the card's
/// labels and priority line, the viewBox, the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's
/// SVG of the corpus cases named.
/// </summary>
public class KanbanRenderTests
{
	private const string Board =
		"kanban\n  Todo\n    [Create Documentation]\n    docs[Create Blog about the new diagram]\n"
		+ "  [In progress]\n    id6[Create renderer so that it works in all cases. We also add some extra text here for testing purposes. And some more just for the extra flare.]\n"
		+ "  id9[Ready for deploy]\n    id8[Design grammar]@{ assigned: 'knsv' }\n"
		+ "  id10[Ready for test]\n    id4[Create parsing tests]@{ ticket: MC-2038, assigned: 'K.Sveidqvist', priority: 'High' }\n";

	private const string TicketBaseUrl = "---\nconfig:\n  kanban:\n    ticketBaseUrl: 'https://example.com/browse/#TICKET#'\n---\n";

	[VerifyTest]
	public void ColumnsSitSideBySideAndCardsStackBelowTheTitles()
	{
		// The first four columns of corpus/kanban/docs-kanban-003.
		var layout = Layout(Board);
		var sections = layout.Sections.Select(s => $"{s.Id} {s.Number} {s.X},{s.Y} {s.Width}x{s.Height}");
		string.Join('\n', sections).Should().Be("Todo 1 100,-300 200x152\nIn progress 2 305,-300 200x223\nid9 3 510,-300 200x91\nid10 4 715,-300 200x91");
		var cards = layout.Cards.Select(c => $"{c.Id} {c.X},{c.Y} {c.Width}x{c.Height}");
		string.Join('\n', cards).Should().Be("Create Documentation 200,-253 185x44\ndocs 200,-192 185x68\nid6 405,-181 185x188\nid8 610,-247 185x56\nid4 815,-247 185x56");
		layout.ViewBox.Should().Be(new SvgViewBox(90, -310, 835, 243));
		layout.Width.Should().Be(835);
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void ACardPutsItsTicketAndAssigneeBelowItsTitleAndItsPriorityDownItsLeft()
	{
		// corpus/kanban/docs-kanban-003.
		var layout = Layout(Board);
		var design = layout.Cards.Single(c => c.Id == "id8");
		(design.Title.X, design.Title.Y).Should().Be((-82.5, -24));
		(design.Assigned.X, design.Assigned.Y).Should().Be((49.59375, 0));
		design.Assigned.Box.Width.Should().Be(32.90625);
		design.Assigned.Box.Height.Should().Be(24);
		design.Ticket.Box.HasText.Should().BeFalse();
		design.Priority.Should().BeNull();

		var parsing = layout.Cards.Single(c => c.Id == "id4");
		(parsing.Ticket.X, parsing.Ticket.Y).Should().Be((-82.5, 0));
		(parsing.Assigned.X, parsing.Assigned.Y).Should().Be((-5.546875, 0));
		parsing.TicketLinked.Should().BeFalse();
		Fields(parsing.Priority).Should().Be((-90.5, -26, 26, "orange"));
	}

	[VerifyTest]
	public void AWrappingColumnTitleMovesTheCardsOfEveryColumnDown()
	{
		// corpus/kanban/e2e-kanban-pr-check-3-should-render-a-kanban-with-a-single-wrapping-node, with a card added.
		var layout = Layout("kanban\n  id1[Todo]\n    a[Card]\n  id2[Title of diagram is more than 100 chars when user duplicates diagram with 100 char, wrapping]\n");
		var title = layout.Sections[1].Label;
		(title.X, title.Y, title.Box.Width, title.Box.Height).Should().Be((305, -300, 200, 96));
		layout.Sections[0].Label.X.Should().Be(182.6484375);
		layout.Cards[0].Y.Should().Be(-182);
		layout.Sections[1].Height.Should().Be(121);
	}

	[VerifyTest]
	public void AWrappedCardLabelStartsAtItsLeft()
	{
		// corpus/kanban/mermaider-kanban-long-titles.
		var layout = Layout("kanban\n  todo[To Do]\n    t1[Investigate why the nightly reconciliation job occasionally double counts refunds]@{ ticket: OPS-2210, assigned: 'a.very.long.assignee.name', priority: 'High' }\n");
		var card = layout.Cards[0];
		(card.Y, card.Height).Should().Be((-211, 128));
		(card.Title.X, card.Title.Y, card.Title.Box.Width, card.Title.Box.Height).Should().Be((-82.5, -60, 175, 96));
		card.Title.Box.AlignStart.Should().BeTrue();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To Do]\n    t1[Investigate why the nightly reconciliation job occasionally double counts refunds]\n"));
		svg.Should().Contain("<g class=\"label\" transform=\"translate(-82.5, -48)\"><text text-anchor=\"start\" font-size=\"16\"><tspan x=\"0\"", $"{svg}");
	}

	[VerifyTest]
	public void ColumnsOfOneIdDrawTheCardsOfBothAndTheSecondDrawOfACardGrows()
	{
		// corpus/kanban/stm-kanban-shared-column-id.
		var layout = Layout("kanban\n  todo[To do]\n    a[Card with an assignee]@{ assigned: 'knsv' }\n  todo[Also to do]\n    b[Card with a ticket]@{ ticket: MC-1 }\n    c[Plain card]\n");
		var cards = layout.Cards.Select(c => $"{c.Id} {c.X},{c.Y} {c.Height}");
		string.Join(' ', cards).Should().Be("a 200,-247 56 b 200,-186 56 c 200,-131 44 a 200,-76 56 b 200,-15 56 c 200,40 44 a 405,-241 68 b 405,-168 68 c 405,-107 44 a 405,-46 68 b 405,27 68 c 405,88 44");
		layout.ViewBox.Should().Be(new SvgViewBox(90, -310, 425, 440));
	}

	[VerifyTest]
	public void TheTicketIsALinkOnlyWithATicketBaseUrl()
	{
		var layout = Layout(TicketBaseUrl + "kanban\n  todo\n    a[Card]@{ ticket: MC-1 }\n    b[Card]\n");
		layout.Cards[0].TicketLinked.Should().BeTrue();
		layout.Cards[1].TicketLinked.Should().BeFalse();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TicketBaseUrl + "kanban\n  todo\n    a[Card]@{ ticket: MC-1 }\n"));
		svg.Should().Contain("<g class=\"kanban-ticket-link\"><g class=\"label\" transform=\"translate(-82.5, 0)\"><text text-anchor=\"start\" font-size=\"16\" text-decoration=\"underline\">", $"{svg}");
		svg.Should().NotContain("href");
	}

	[VerifyTest]
	[Row("Very High", "red")]
	[Row("High", "orange")]
	[Row("Low", "blue")]
	[Row("Very Low", "lightblue")]
	[Row("Medium", null)]
	[Row("Urgent", null)]
	public void APriorityColoursTheLineDownTheCard(string priority, string? stroke)
	{
		var layout = Layout($"kanban\n  todo\n    a[Card]@{{ priority: '{priority}' }}\n");
		Fields(layout.Cards[0].Priority).Should().Be((-90.5, -20, 20, stroke));
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($"kanban\n  todo\n    a[Card]@{{ priority: '{priority}' }}\n"));
		var line = stroke is null ? "<line x1=\"-90.5\" y1=\"-20\" x2=\"-90.5\" y2=\"20\" stroke-width=\"4\"/>" : $"<line x1=\"-90.5\" y1=\"-20\" x2=\"-90.5\" y2=\"20\" stroke-width=\"4\" stroke=\"{stroke}\"/>";
		svg.Should().Contain(line, $"{svg}");
	}

	[VerifyTest]
	public void SectionWidthSetsTheColumnsAndCardsWidth()
	{
		var layout = Layout("---\nconfig:\n  kanban:\n    sectionWidth: 300\n---\nkanban\n  a\n    x[Card]\n  b\n");
		layout.Sections.Select(s => (s.X, s.Width)).Should().Equal([(150.0, 300.0), (455.0, 300.0)]);
		(layout.Cards[0].X, layout.Cards[0].Width).Should().Be((300, 285));
		layout.Sections[0].Y.Should().Be(-450);
	}

	[VerifyTest]
	public void ABoardWithoutNodesDrawsNothingInsideThePadding()
	{
		// corpus/kanban/parser-kanban-001 has one column and no card: its viewBox is 90 -310 220 70.
		Layout("kanban\n    root\n").ViewBox.Should().Be(new SvgViewBox(90, -310, 220, 70));
		var empty = Layout("kanban\n");
		empty.Sections.Should().BeEmpty();
		empty.ViewBox.Should().Be(new SvgViewBox(-10, -10, 20, 20));
	}

	[VerifyTest]
	public void UseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  mindmap:\n    useMaxWidth: false\n---\nkanban\n  a\n");
		layout.Height.Should().Be(70);
	}

	[VerifyTest]
	public void TheSvgHasMermaidsIdsAndClasses()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]\n"));
		svg.Should().Contain("<g class=\"sections\"><g class=\"cluster undefined section-1\" id=\"mermaid-todo\" data-look=\"classic\"><rect rx=\"5\" ry=\"5\" x=\"100\" y=\"-300\" width=\"200\" height=\"79\"/><g class=\"cluster-label\" transform=\"translate(", $"{svg}");
		svg.Should().Contain("<g class=\"items\"><g class=\"node undefined\" id=\"mermaid-a\" transform=\"translate(200, -253)\"><rect class=\"basic label-container __APA__\" rx=\"5\" ry=\"5\" x=\"-92.5\" y=\"-22\" width=\"185\" height=\"44\"/>");
	}

	[VerifyTest]
	public void TheStylesheetColoursEachColumnWithItsLightenedScaleColour()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]\n"));
		svg.Should().Contain("#mermaid .section-1 rect,#mermaid .section-1 path,#mermaid .section-1 circle,#mermaid .section-1 polygon,#mermaid .section-1 path{fill:hsl(80, 100%, 86.2745098039%);stroke:hsl(80, 100%, 86.2745098039%);}", $"{svg}");
		svg.Should().Contain("#mermaid .node rect,#mermaid .node circle,#mermaid .node ellipse,#mermaid .node polygon,#mermaid .node path{fill:white;stroke:#9370DB;stroke-width:1px;}");
		svg.Should().Contain("#mermaid .cluster-label,#mermaid .label{color:#333;fill:#333;}");
		svg.Should().NotContain(".section-1 text");
		svg.Should().NotContain("kanban-ticket-link{");
	}

	[VerifyTest]
	public void SvgLabelsKeepTheColumnTextRules()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  htmlLabels: false\n---\nkanban\n  todo[To do]\n    a[Card]\n");
		svg.Should().Contain("#mermaid .section-1 text{fill:black;}", $"{svg}");
	}

	[VerifyTest]
	public void DarkModeDarkensTheColumnsAndTheDarkThemeDoesNotSetIt()
	{
		// mermaid.js writes these, from cScale2 of the default theme, hsl(80, 100%, 76.2745098039%), and of the dark theme, #4d1037.
		var darkMode = Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    darkMode: true\n---\nkanban\n  a\n");
		darkMode.Should().Contain("polygon,#mermaid .section-1 path{fill:hsl(80, 100%, 66.2745098039%);", $"{darkMode}");
		var dark = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\nkanban\n  a\n");
		dark.Should().Contain("polygon,#mermaid .section-1 path{fill:hsl(321.6393442623, 65.5913978495%, 28.2352941176%);", $"{dark}");
	}

	[VerifyTest]
	[Row("calm")]
	[Row("paper-dark")]
	[Row("scheme-zinc-light")]
	[Row("scheme-one-dark")]
	public void StmsLooksDrawTheBoard(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]@{ priority: 'High', assigned: 'ana' }\n", new RenderOptions { Look = look }));
		svg.Should().Contain("#mermaid .section-1 rect,", $"{svg}");
		svg.Should().Contain("id=\"mermaid-a\"");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg(TicketBaseUrl + "kanban\n  todo[To do]\n    a[Card]@{ ticket: MC-1 }\n", new RenderOptions { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().Contain("<rect rx=\"5\" ry=\"5\" x=\"100\" y=\"-300\" width=\"200\" height=\"91\" fill=\"");
		svg.Should().Contain("<rect class=\"basic label-container __APA__\" rx=\"5\" ry=\"5\" x=\"-92.5\" y=\"-28\" width=\"185\" height=\"56\" fill=\"#ffffff\" stroke=\"#9370db\" stroke-width=\"1\"/>");
		svg.Should().Contain("text-decoration=\"underline\"");
	}

	private static (double X, double Y1, double Y2, string? Stroke)? Fields(KanbanPriorityLine? line) =>
		line is { } drawn ? (drawn.X, drawn.Y1, drawn.Y2, drawn.Stroke) : null;

	private static KanbanLayout Layout(string source)
	{
		var document = (KanbanDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new KanbanModule().Layout(document, context);
	}
}
