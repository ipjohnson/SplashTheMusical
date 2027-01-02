using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The user journey layout and renderer: the places of the sections, tasks and faces, the legend's wrapping and the
/// left margin it pushes out, the bounds and viewBox, the title's size, the text placements and the SVG.
/// </summary>
public class JourneyRenderTests
{
	private const string WorkingDay = """
		journey
		    title My working day
		    section Go to work
		      Make tea: 5: Me
		      Go upstairs: 3: Me
		      Do work: 1: Me, Cat
		    section Go home
		      Go downstairs: 5: Me
		      Sit down: 5: Me
		""";

	[VerifyTest]
	public void TheWorkingDayIsPlacedAsMermaidJsPlacesIt()
	{
		// corpus/user-journey/docs-userJourney-001: the oracle's boxes and canvas.
		var layout = Layout(WorkingDay);
		var drawing = layout.Drawing;
		layout.ViewBox.Should().Be(new SvgViewBox(0, -25, 1300, 540));
		layout.Width.Should().Be(1300);
		layout.Height.Should().Be(565);
		var sections = drawing.Parts.OfType<JourneySectionPart>().ToList();
		sections.Select(s => (s.Name, s.Rect.X, s.Rect.Width, s.Rect.Class)).Should().Equal(
			[("Go to work", 150.0, 550.0, "journey-section section-type-0"),
			("Go home", 750.0, 350.0, "journey-section section-type-1")]);
		var tasks = drawing.Parts.OfType<JourneyTaskPart>().ToList();
		tasks.Select(t => (t.Rect.X, t.Face.Cy, t.Face.Mood)).Should().Equal(
			[(150.0, 300.0, JourneyMood.Smile),
			(350.0, 360.0, JourneyMood.Ambivalent),
			(550.0, 420.0, JourneyMood.Sad),
			(750.0, 300.0, JourneyMood.Smile),
			(950.0, 300.0, JourneyMood.Smile)]);
		tasks[2].People.Select(p => (p.Title, p.Cx, p.Position, p.Fill)).Should().Equal([("Me", 564.0, 1, "#7CFC00"), ("Cat", 574.0, 0, "#8FBC8F")]);
		drawing.Legend.Select(e => (e.Person, e.Circle.Cy, e.Lines[0].Y)).Should().Equal([("Cat", 60.0, 67.0), ("Me", 80.0, 87.0)]);
		var line = drawing.ActivityLine;
		(line.X1, line.Y, line.X2).Should().Be((150, 200, 1146));
		drawing.Title!.FontSize.Should().Be(4 * 1082.0 / 2048 * 16);
		Math.Abs(drawing.Title!.Box.Width - 253.647).Should().BeLessThan(0.01);
	}

	[VerifyTest]
	public void AJourneyWithoutTasksIsTheLeftMarginWide()
	{
		// corpus/user-journey/parser-journey-001 and parser-journey-004.
		var titled = Layout("journey\ntitle Adding journey diagram functionality to mermaid\n");
		titled.ViewBox.Should().Be(new SvgViewBox(0, -25, 400, 90));
		titled.Height.Should().Be(115);
		var line = titled.Drawing.ActivityLine;
		(line.X1, line.Y, line.X2).Should().Be((150, 200, 246));
		var untitled = Layout("journey\n    accTitle: The title\n    section Order from website\n");
		untitled.ViewBox.Should().Be(new SvgViewBox(0, -25, 400, 20));
		untitled.Height.Should().Be(45);
		untitled.Drawing.Parts.Should().BeEmpty();
		untitled.Drawing.Title.Should().BeNull();
	}

	[VerifyTest]
	public void ALongLegendLinePushesTheTasksRight()
	{
		var layout = Layout("""
			---
			config:
			  journey:
			    maxLabelWidth: 320
			---
			journey
			  section Onboarding
			      Sign Up: 5: This is a long label that will be split into multiple lines to test the wrapping functionality
			""");
		var entry = layout.Drawing.Legend.Single();
		entry.Lines.Count.Should().BeGreaterThan(1);
		entry.Lines.All(l => TextMeasurer.Default.Measure(l.Text, new FontSpec("\"trebuchet ms\", verdana, arial, sans-serif", 16)).Width <= 320).Should().BeTrue();
		string.Join(' ', entry.Lines.Select(l => l.Text)).Should().Be(entry.Person);
		entry.Lines.Select(l => l.Y).Should().Equal(Enumerable.Range(0, entry.Lines.Count).Select(i => 67.0 + (20 * i)));
		var section = layout.Drawing.Parts.OfType<JourneySectionPart>().Single();
		var widest = entry.Lines.Max(l => l.Box.Width);
		section.Rect.X.Should().Be(150 + widest);
	}

	[VerifyTest]
	public void AWordWiderThanTheLegendIsHyphenatedAndSpacesAreNot()
	{
		var word = Layout("---\nconfig:\n  journey:\n    maxLabelWidth: 100\n---\njourney\n  section Test\n    VeryLongWord: 5: Supercalifragilisticexpialidocious\n");
		var lines = word.Drawing.Legend.Single().Lines.Select(l => l.Text).ToList();
		lines.Count.Should().BeGreaterThan(1);
		lines.SkipLast(1).All(l => l.EndsWith('-')).Should().BeTrue();
		string.Concat(lines.Select(l => l.TrimEnd('-'))).Should().Be("Supercalifragilisticexpialidocious");

		var spaced = Layout("---\nconfig:\n  journey:\n    maxLabelWidth: 200\n---\njourney\n  section Test\n    TextWithSpaces: 5: Gustavo Fring is played by Giancarlo Esposito and is a character in Breaking Bad.\n");
		spaced.Drawing.Legend.Single().Lines.Count.Should().BeGreaterThan(1);
		spaced.Drawing.Legend.Single().Lines.All(l => !l.Text.EndsWith('-')).Should().BeTrue();
	}

	/// <summary>
	/// A name whose characters after the first hyphen break have no width never fills a legend line, and one with a long
	/// run of spaces never adds width per word. Each draws inside <see cref="ResourceLimits.Default"/>'s deadline.
	/// </summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	[Row(40, '́', 7900)]
	[Row(40, ' ', 7900)]
	public void ALongNameIsWrappedInsideTheDefaultDeadline(int letters, char filler, int fillers)
	{
		var name = new string('W', letters) + new string(filler, fillers) + "W";
		var source = "journey\n  section S\n    T: 5: " + name + "\n";
		var stopwatch = System.Diagnostics.Stopwatch.StartNew();
		var svg = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default }).RenderSvg(source, new RenderOptions { Look = "mermaid" });
		stopwatch.Stop();

		(stopwatch.Elapsed < ResourceLimits.Default.RenderDeadline!.Value).Should().BeTrue($"{stopwatch.Elapsed}");
		svg.Should().Contain("class=\"legend\"");
		var lines = Layout(source).Drawing.Legend.Single().Lines;
		lines.Count.Should().BeGreaterThan(1);
		lines[0].Text.EndsWith('-').Should().BeTrue();
	}

	[VerifyTest]
	public void AScoreThatIsNoNumberDrawsTheFaceAtZero()
	{
		// corpus/user-journey/e2e-journey-nightly-check-title-styling: "size: 2rem" puts the face's box at -15.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("journey\n  section S\n    size: 2rem\n", new RenderOptions { Look = "mermaid" }));
		svg.Should().Contain("<circle cx=\"225\" cy=\"0\" class=\"face\" r=\"15\" stroke-width=\"2\"/>", $"{svg}");
		svg.Should().Contain("<line class=\"mouth\" stroke=\"#666\" x1=\"220\" y1=\"0\" x2=\"230\" y2=\"0\" stroke-width=\"1px\"/>");
	}

	[VerifyTest]
	public void TasksBeforeTheFirstSectionHaveNoHeader()
	{
		var layout = Layout("journey\n  Wake up: 4: Me\n  section Day\n    Work: 2: Me\n");
		var parts = layout.Drawing.Parts;
		(parts[0] is JourneyTaskPart { Rect.Fill: "#CCC", Rect.Class: "task task-type-0" }).Should().BeTrue();
		(parts[1] is JourneySectionPart { Rect.X: 350, Rect.Class: "journey-section section-type-0" }).Should().BeTrue();
	}

	[VerifyTest]
	public void TheTitleSizeIsWrittenInPixels()
	{
		var layout = Layout("---\nconfig:\n  journey:\n    titleColor: '#2900A5'\n    titleFontFamily: Times New Roman\n    titleFontSize: 5rem\n---\njourney\n  title T\n");
		(layout.Drawing.Title is { FontSize: 80, Fill: "#2900A5", FontFamily: "Times New Roman" }).Should().BeTrue();
		Layout("---\nconfig:\n  journey:\n    titleFontSize: nonsense\n---\njourney\n  title T\n").Drawing.Title!.FontSize.Should().Be(16);
		Layout("---\nconfig:\n  journey:\n    titleFontSize: 150%\n---\njourney\n  title T\n").Drawing.Title!.FontSize.Should().Be(24);
		Layout("journey\n  title T\n").Drawing.Title!.Fill.Should().BeNull();
	}

	[VerifyTest]
	public void TheSvgHasMermaidJsElementsAndStyles()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(WorkingDay, new RenderOptions { Look = "mermaid" }));
		svg.Should().Contain("<defs><marker id=\"mermaid-arrowhead\" refX=\"5\" refY=\"2\" markerWidth=\"6\" markerHeight=\"4\" orient=\"auto\"><path d=\"M 0,0 V 4 L6,2 Z\"/></marker></defs>", $"{svg}");
		svg.Should().Contain("<circle cx=\"20\" cy=\"60\" class=\"actor-0\" fill=\"#8FBC8F\" stroke=\"#000\" r=\"7\"/><text x=\"40\" y=\"67\" class=\"legend\"><tspan x=\"50\">Cat</tspan></text>");
		svg.Should().Contain("<rect x=\"150\" y=\"50\" fill=\"#191970\" stroke=\"#666\" width=\"550\" height=\"50\" rx=\"3\" ry=\"3\" class=\"journey-section section-type-0\"/>");
		svg.Should().Contain("<line id=\"mermaid-task0\" x1=\"225\" y1=\"110\" x2=\"225\" y2=\"450\" class=\"task-line\" stroke-width=\"1px\" stroke-dasharray=\"4 2\" stroke=\"#666\"/>");
		svg.Should().Contain("<path class=\"mouth\" d=\"M7.5,0A7.5,7.5,0,1,1,-7.5,0L-6.818,0A6.818,6.818,0,1,0,6.818,0Z\" transform=\"translate(225, 302)\"/>");
		svg.Should().Contain("<circle cx=\"564\" cy=\"110\" class=\"actor-1\" fill=\"#7CFC00\" stroke=\"#000\" r=\"7\"><title>Me</title></circle>");
		svg.Should().Contain("class=\"label\" text-anchor=\"middle\">Make tea</text>");
		svg.Should().Contain("<line x1=\"150\" y1=\"200\" x2=\"1146\" y2=\"200\" stroke-width=\"4\" stroke=\"black\" marker-end=\"url(#mermaid-arrowhead)\"/>");
		svg.Should().Contain("#mermaid .face{fill:#FFF8DC;stroke:#999;}");
		svg.Should().Contain("#mermaid .task-type-0,#mermaid .section-type-0{fill:#ECECFF;}");
		svg.Should().Contain("#mermaid line{stroke:#333;}");
	}

	[VerifyTest]
	public void TheOtherTextPlacementsAreByTspanAndByText()
	{
		var tspan = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  journey:\n    textPlacement: tspan\n---\njourney\n  section S\n    A<br>B: 5: Me\n", new RenderOptions { Look = "mermaid" }));
		tspan.Should().Contain("dominant-baseline=\"central\" alignment-baseline=\"central\" class=\"task\" text-anchor=\"middle\" font-size=\"14\" font-family=\"&quot;Open Sans&quot;, sans-serif\"><tspan x=\"225\" dy=\"-7\">A</tspan>", $"{tspan}");
		tspan.Should().Contain("<tspan x=\"225\" dy=\"7\">B</tspan>");
		var old = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  journey:\n    textPlacement: old\n---\njourney\n  section S\n    Task: 5: Me\n", new RenderOptions { Look = "mermaid" }));
		old.Should().Contain("<text x=\"225\" y=\"140\" text-anchor=\"middle\" class=\"task\">Task</text>", $"{old}");
	}

	[VerifyTest]
	public void EntityCodesAreDrawnAsTheirCharacters()
	{
		var layout = Layout("journey\n  section A #amp; B\n    Say #quot;hi#quot;: 5: #9829;\n");
		(layout.Drawing.Parts[0] is JourneySectionPart { Label.Lines: [{ Text: "A & B" }] }).Should().BeTrue();
		(layout.Drawing.Parts[1] is JourneyTaskPart { Label.Lines: [{ Text: "Say \"hi\"" }] }).Should().BeTrue();
		layout.Drawing.Legend.Single().Person.Should().Be("♥");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesEveryJourney()
	{
		var svg = Mermaid.Default.RenderSvg(WorkingDay, new RenderOptions { Look = "mermaid", Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style");
		svg.Should().NotContain("<marker");
		svg.Should().Contain("Make tea");
	}

	private static JourneyLayout Layout(string source)
	{
		var document = (JourneyDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new JourneyModule().Layout(document, context);
	}
}
