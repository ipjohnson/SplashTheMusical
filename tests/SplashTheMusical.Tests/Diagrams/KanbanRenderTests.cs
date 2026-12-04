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

	[Test]
	public void ColumnsSitSideBySideAndCardsStackBelowTheTitles()
	{
		// The first four columns of corpus/kanban/docs-kanban-003.
		var layout = Layout(Board);
		var sections = layout.Sections.Select(s => $"{s.Id} {s.Number} {s.X},{s.Y} {s.Width}x{s.Height}");
		Verify(() => string.Join('\n', sections) == "Todo 1 100,-300 200x152\nIn progress 2 305,-300 200x223\nid9 3 510,-300 200x91\nid10 4 715,-300 200x91");
		var cards = layout.Cards.Select(c => $"{c.Id} {c.X},{c.Y} {c.Width}x{c.Height}");
		Verify(() => string.Join('\n', cards) == "Create Documentation 200,-253 185x44\ndocs 200,-192 185x68\nid6 405,-181 185x188\nid8 610,-247 185x56\nid4 815,-247 185x56");
		Verify(() => layout.ViewBox == new SvgViewBox(90, -310, 835, 243));
		Verify(() => layout.Width == 835 && layout.Height is null);
	}

	[Test]
	public void ACardPutsItsTicketAndAssigneeBelowItsTitleAndItsPriorityDownItsLeft()
	{
		// corpus/kanban/docs-kanban-003.
		var layout = Layout(Board);
		var design = layout.Cards.Single(c => c.Id == "id8");
		Verify(() => (design.Title.X, design.Title.Y) == (-82.5, -24));
		Verify(() => (design.Assigned.X, design.Assigned.Y) == (49.59375, 0));
		Verify(() => design.Assigned.Box.Width == 32.90625 && design.Assigned.Box.Height == 24);
		Verify(() => !design.Ticket.Box.HasText && design.Priority is null);

		var parsing = layout.Cards.Single(c => c.Id == "id4");
		Verify(() => (parsing.Ticket.X, parsing.Ticket.Y) == (-82.5, 0));
		Verify(() => (parsing.Assigned.X, parsing.Assigned.Y) == (-5.546875, 0));
		Verify(() => !parsing.TicketLinked);
		Verify(() => parsing.Priority == new KanbanPriorityLine(-90.5, -26, 26, "orange"));
	}

	[Test]
	public void AWrappingColumnTitleMovesTheCardsOfEveryColumnDown()
	{
		// corpus/kanban/e2e-kanban-pr-check-3-should-render-a-kanban-with-a-single-wrapping-node, with a card added.
		var layout = Layout("kanban\n  id1[Todo]\n    a[Card]\n  id2[Title of diagram is more than 100 chars when user duplicates diagram with 100 char, wrapping]\n");
		var title = layout.Sections[1].Label;
		Verify(() => (title.X, title.Y, title.Box.Width, title.Box.Height) == (305, -300, 200, 96));
		Verify(() => layout.Sections[0].Label.X == 182.6484375);
		Verify(() => layout.Cards[0].Y == -182);
		Verify(() => layout.Sections[1].Height == 121);
	}

	[Test]
	public void AWrappedCardLabelStartsAtItsLeft()
	{
		// corpus/kanban/mermaider-kanban-long-titles.
		var layout = Layout("kanban\n  todo[To Do]\n    t1[Investigate why the nightly reconciliation job occasionally double counts refunds]@{ ticket: OPS-2210, assigned: 'a.very.long.assignee.name', priority: 'High' }\n");
		var card = layout.Cards[0];
		Verify(() => (card.Y, card.Height) == (-211, 128));
		Verify(() => (card.Title.X, card.Title.Y, card.Title.Box.Width, card.Title.Box.Height) == (-82.5, -60, 175, 96));
		Verify(() => card.Title.Box.AlignStart);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To Do]\n    t1[Investigate why the nightly reconciliation job occasionally double counts refunds]\n"));
		Verify(() => svg.Contains("<g class=\"label\" transform=\"translate(-82.5, -48)\"><text text-anchor=\"start\" font-size=\"16\"><tspan x=\"0\"", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void ColumnsOfOneIdDrawTheCardsOfBothAndTheSecondDrawOfACardGrows()
	{
		// corpus/kanban/stm-kanban-shared-column-id.
		var layout = Layout("kanban\n  todo[To do]\n    a[Card with an assignee]@{ assigned: 'knsv' }\n  todo[Also to do]\n    b[Card with a ticket]@{ ticket: MC-1 }\n    c[Plain card]\n");
		var cards = layout.Cards.Select(c => $"{c.Id} {c.X},{c.Y} {c.Height}");
		Verify(() => string.Join(' ', cards) == "a 200,-247 56 b 200,-186 56 c 200,-131 44 a 200,-76 56 b 200,-15 56 c 200,40 44 a 405,-241 68 b 405,-168 68 c 405,-107 44 a 405,-46 68 b 405,27 68 c 405,88 44");
		Verify(() => layout.ViewBox == new SvgViewBox(90, -310, 425, 440));
	}

	[Test]
	public void TheTicketIsALinkOnlyWithATicketBaseUrl()
	{
		var layout = Layout(TicketBaseUrl + "kanban\n  todo\n    a[Card]@{ ticket: MC-1 }\n    b[Card]\n");
		Verify(() => layout.Cards[0].TicketLinked && !layout.Cards[1].TicketLinked);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TicketBaseUrl + "kanban\n  todo\n    a[Card]@{ ticket: MC-1 }\n"));
		Verify(() => svg.Contains("<g class=\"kanban-ticket-link\"><g class=\"label\" transform=\"translate(-82.5, 0)\"><text text-anchor=\"start\" font-size=\"16\" text-decoration=\"underline\">", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("href", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("Very High", "red")]
	[Arguments("High", "orange")]
	[Arguments("Low", "blue")]
	[Arguments("Very Low", "lightblue")]
	[Arguments("Medium", null)]
	[Arguments("Urgent", null)]
	public void APriorityColoursTheLineDownTheCard(string priority, string? stroke)
	{
		var layout = Layout($"kanban\n  todo\n    a[Card]@{{ priority: '{priority}' }}\n");
		Verify(() => layout.Cards[0].Priority == new KanbanPriorityLine(-90.5, -20, 20, stroke));
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($"kanban\n  todo\n    a[Card]@{{ priority: '{priority}' }}\n"));
		var line = stroke is null ? "<line x1=\"-90.5\" y1=\"-20\" x2=\"-90.5\" y2=\"20\" stroke-width=\"4\"/>" : $"<line x1=\"-90.5\" y1=\"-20\" x2=\"-90.5\" y2=\"20\" stroke-width=\"4\" stroke=\"{stroke}\"/>";
		Verify(() => svg.Contains(line, StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void SectionWidthSetsTheColumnsAndCardsWidth()
	{
		var layout = Layout("---\nconfig:\n  kanban:\n    sectionWidth: 300\n---\nkanban\n  a\n    x[Card]\n  b\n");
		Verify(() => layout.Sections.Select(s => (s.X, s.Width)).SequenceEqual([(150.0, 300.0), (455.0, 300.0)]));
		Verify(() => (layout.Cards[0].X, layout.Cards[0].Width) == (300, 285));
		Verify(() => layout.Sections[0].Y == -450);
	}

	[Test]
	public void ABoardWithoutNodesDrawsNothingInsideThePadding()
	{
		// corpus/kanban/parser-kanban-001 has one column and no card: its viewBox is 90 -310 220 70.
		Verify(() => Layout("kanban\n    root\n").ViewBox == new SvgViewBox(90, -310, 220, 70));
		var empty = Layout("kanban\n");
		Verify(() => empty.Sections.Count == 0 && empty.ViewBox == new SvgViewBox(-10, -10, 20, 20));
	}

	[Test]
	public void UseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  mindmap:\n    useMaxWidth: false\n---\nkanban\n  a\n");
		Verify(() => layout.Height == 70);
	}

	[Test]
	public void TheSvgHasMermaidsIdsAndClasses()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]\n"));
		Verify(() => svg.Contains("<g class=\"sections\"><g class=\"cluster undefined section-1\" id=\"mermaid-todo\" data-look=\"classic\"><rect rx=\"5\" ry=\"5\" x=\"100\" y=\"-300\" width=\"200\" height=\"79\"/><g class=\"cluster-label\" transform=\"translate(", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<g class=\"items\"><g class=\"node undefined\" id=\"mermaid-a\" transform=\"translate(200, -253)\"><rect class=\"basic label-container __APA__\" rx=\"5\" ry=\"5\" x=\"-92.5\" y=\"-22\" width=\"185\" height=\"44\"/>", StringComparison.Ordinal));
	}

	[Test]
	public void TheStylesheetColoursEachColumnWithItsLightenedScaleColour()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]\n"));
		Verify(() => svg.Contains("#mermaid .section-1 rect,#mermaid .section-1 path,#mermaid .section-1 circle,#mermaid .section-1 polygon,#mermaid .section-1 path{fill:hsl(80, 100%, 86.2745098039%);stroke:hsl(80, 100%, 86.2745098039%);}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .node rect,#mermaid .node circle,#mermaid .node ellipse,#mermaid .node polygon,#mermaid .node path{fill:white;stroke:#9370DB;stroke-width:1px;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .cluster-label,#mermaid .label{color:#333;fill:#333;}", StringComparison.Ordinal));
		Verify(() => !svg.Contains(".section-1 text", StringComparison.Ordinal));
		Verify(() => !svg.Contains("kanban-ticket-link{", StringComparison.Ordinal));
	}

	[Test]
	public void SvgLabelsKeepTheColumnTextRules()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  htmlLabels: false\n---\nkanban\n  todo[To do]\n    a[Card]\n");
		Verify(() => svg.Contains("#mermaid .section-1 text{fill:black;}", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void DarkModeDarkensTheColumnsAndTheDarkThemeDoesNotSetIt()
	{
		// mermaid.js writes these, from cScale2 of the default theme, hsl(80, 100%, 76.2745098039%), and of the dark theme, #4d1037.
		var darkMode = Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    darkMode: true\n---\nkanban\n  a\n");
		Verify(() => darkMode.Contains("polygon,#mermaid .section-1 path{fill:hsl(80, 100%, 66.2745098039%);", StringComparison.Ordinal), $"{darkMode}");
		var dark = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\nkanban\n  a\n");
		Verify(() => dark.Contains("polygon,#mermaid .section-1 path{fill:hsl(321.6393442623, 65.5913978495%, 28.2352941176%);", StringComparison.Ordinal), $"{dark}");
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	[Arguments("scheme-zinc-light")]
	[Arguments("scheme-one-dark")]
	public void StmsLooksDrawTheBoard(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("kanban\n  todo[To do]\n    a[Card]@{ priority: 'High', assigned: 'ana' }\n", new RenderOptions { Look = look }));
		Verify(() => svg.Contains("#mermaid .section-1 rect,", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("id=\"mermaid-a\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg(TicketBaseUrl + "kanban\n  todo[To do]\n    a[Card]@{ ticket: MC-1 }\n", new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<rect rx=\"5\" ry=\"5\" x=\"100\" y=\"-300\" width=\"200\" height=\"91\" fill=\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect class=\"basic label-container __APA__\" rx=\"5\" ry=\"5\" x=\"-92.5\" y=\"-28\" width=\"185\" height=\"56\" fill=\"#ffffff\" stroke=\"#9370db\" stroke-width=\"1\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("text-decoration=\"underline\"", StringComparison.Ordinal));
	}

	private static KanbanLayout Layout(string source)
	{
		var document = (KanbanDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new KanbanModule().Layout(document, context);
	}
}
