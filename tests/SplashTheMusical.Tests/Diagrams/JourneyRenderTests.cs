using AwesomeAssertions;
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

	[Test]
	public void TheWorkingDayIsPlacedAsMermaidJsPlacesIt()
	{
		// corpus/user-journey/docs-userJourney-001: the oracle's boxes and canvas.
		var layout = Layout(WorkingDay);
		var drawing = layout.Drawing;
		Verify(() => layout.ViewBox == new SvgViewBox(0, -25, 1300, 540));
		Verify(() => layout.Width == 1300 && layout.Height == 565);
		var sections = drawing.Parts.OfType<JourneySectionPart>().ToList();
		sections.Select(s => (s.Name, s.Rect.X, s.Rect.Width, s.Rect.Class)).Should().Equal(
			("Go to work", 150.0, 550.0, "journey-section section-type-0"),
			("Go home", 750.0, 350.0, "journey-section section-type-1"));
		var tasks = drawing.Parts.OfType<JourneyTaskPart>().ToList();
		tasks.Select(t => (t.Rect.X, t.Face.Cy, t.Face.Mood)).Should().Equal(
			(150.0, 300.0, JourneyMood.Smile),
			(350.0, 360.0, JourneyMood.Ambivalent),
			(550.0, 420.0, JourneyMood.Sad),
			(750.0, 300.0, JourneyMood.Smile),
			(950.0, 300.0, JourneyMood.Smile));
		tasks[2].People.Select(p => (p.Title, p.Cx, p.Position, p.Fill)).Should().Equal(("Me", 564.0, 1, "#7CFC00"), ("Cat", 574.0, 0, "#8FBC8F"));
		drawing.Legend.Select(e => (e.Person, e.Circle.Cy, e.Lines[0].Y)).Should().Equal(("Cat", 60.0, 67.0), ("Me", 80.0, 87.0));
		Verify(() => drawing.ActivityLine == new JourneyActivityLine(150, 200, 1146));
		Verify(() => drawing.Title!.FontSize == 4 * 1082.0 / 2048 * 16);
		Verify(() => Math.Abs(drawing.Title!.Box.Width - 253.647) < 0.01);
	}

	[Test]
	public void AJourneyWithoutTasksIsTheLeftMarginWide()
	{
		// corpus/user-journey/parser-journey-001 and parser-journey-004.
		var titled = Layout("journey\ntitle Adding journey diagram functionality to mermaid\n");
		Verify(() => titled.ViewBox == new SvgViewBox(0, -25, 400, 90) && titled.Height == 115);
		Verify(() => titled.Drawing.ActivityLine == new JourneyActivityLine(150, 200, 246));
		var untitled = Layout("journey\n    accTitle: The title\n    section Order from website\n");
		Verify(() => untitled.ViewBox == new SvgViewBox(0, -25, 400, 20) && untitled.Height == 45);
		Verify(() => untitled.Drawing.Parts.Count == 0 && untitled.Drawing.Title is null);
	}

	[Test]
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
		Verify(() => entry.Lines.Count > 1);
		Verify(() => entry.Lines.All(l => TextMeasurer.Default.Measure(l.Text, new FontSpec("\"trebuchet ms\", verdana, arial, sans-serif", 16)).Width <= 320));
		Verify(() => string.Join(' ', entry.Lines.Select(l => l.Text)) == entry.Person);
		entry.Lines.Select(l => l.Y).Should().Equal(Enumerable.Range(0, entry.Lines.Count).Select(i => 67.0 + (20 * i)));
		var section = layout.Drawing.Parts.OfType<JourneySectionPart>().Single();
		var widest = entry.Lines.Max(l => l.Box.Width);
		Verify(() => section.Rect.X == 150 + widest);
	}

	[Test]
	public void AWordWiderThanTheLegendIsHyphenatedAndSpacesAreNot()
	{
		var word = Layout("---\nconfig:\n  journey:\n    maxLabelWidth: 100\n---\njourney\n  section Test\n    VeryLongWord: 5: Supercalifragilisticexpialidocious\n");
		var lines = word.Drawing.Legend.Single().Lines.Select(l => l.Text).ToList();
		Verify(() => lines.Count > 1 && lines.SkipLast(1).All(l => l.EndsWith('-')));
		Verify(() => string.Concat(lines.Select(l => l.TrimEnd('-'))) == "Supercalifragilisticexpialidocious");

		var spaced = Layout("---\nconfig:\n  journey:\n    maxLabelWidth: 200\n---\njourney\n  section Test\n    TextWithSpaces: 5: Gustavo Fring is played by Giancarlo Esposito and is a character in Breaking Bad.\n");
		Verify(() => spaced.Drawing.Legend.Single().Lines.Count > 1 && spaced.Drawing.Legend.Single().Lines.All(l => !l.Text.EndsWith('-')));
	}

	/// <summary>
	/// A name whose characters after the first hyphen break have no width never fills a legend line, and one with a long
	/// run of spaces never adds width per word. Each draws inside <see cref="ResourceLimits.Default"/>'s deadline.
	/// </summary>
	[Test]
	[NotInParallel]
	[Category("Deadline")]
	[Arguments(40, '́', 7900)]
	[Arguments(40, ' ', 7900)]
	public void ALongNameIsWrappedInsideTheDefaultDeadline(int letters, char filler, int fillers)
	{
		var name = new string('W', letters) + new string(filler, fillers) + "W";
		var source = "journey\n  section S\n    T: 5: " + name + "\n";
		var stopwatch = System.Diagnostics.Stopwatch.StartNew();
		var svg = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default }).RenderSvg(source);
		stopwatch.Stop();

		Verify(stopwatch.Elapsed < ResourceLimits.Default.RenderDeadline!.Value, $"{stopwatch.Elapsed}");
		Verify(() => svg.Contains("class=\"legend\"", StringComparison.Ordinal));
		var lines = Layout(source).Drawing.Legend.Single().Lines;
		Verify(() => lines.Count > 1 && lines[0].Text.EndsWith('-'));
	}

	[Test]
	public void AScoreThatIsNoNumberDrawsTheFaceAtZero()
	{
		// corpus/user-journey/e2e-journey-nightly-check-title-styling: "size: 2rem" puts the face's box at -15.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("journey\n  section S\n    size: 2rem\n"));
		Verify(() => svg.Contains("<circle cx=\"225\" cy=\"0\" class=\"face\" r=\"15\" stroke-width=\"2\"/>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<line class=\"mouth\" stroke=\"#666\" x1=\"220\" y1=\"0\" x2=\"230\" y2=\"0\" stroke-width=\"1px\"/>", StringComparison.Ordinal));
	}

	[Test]
	public void TasksBeforeTheFirstSectionHaveNoHeader()
	{
		var layout = Layout("journey\n  Wake up: 4: Me\n  section Day\n    Work: 2: Me\n");
		var parts = layout.Drawing.Parts;
		Verify(() => parts[0] is JourneyTaskPart { Rect.Fill: "#CCC", Rect.Class: "task task-type-0" });
		Verify(() => parts[1] is JourneySectionPart { Rect.X: 350, Rect.Class: "journey-section section-type-0" });
	}

	[Test]
	public void TheTitleSizeIsWrittenInPixels()
	{
		var layout = Layout("---\nconfig:\n  journey:\n    titleColor: '#2900A5'\n    titleFontFamily: Times New Roman\n    titleFontSize: 5rem\n---\njourney\n  title T\n");
		Verify(() => layout.Drawing.Title is { FontSize: 80, Fill: "#2900A5", FontFamily: "Times New Roman" });
		Verify(() => Layout("---\nconfig:\n  journey:\n    titleFontSize: nonsense\n---\njourney\n  title T\n").Drawing.Title!.FontSize == 16);
		Verify(() => Layout("---\nconfig:\n  journey:\n    titleFontSize: 150%\n---\njourney\n  title T\n").Drawing.Title!.FontSize == 24);
		Verify(() => Layout("journey\n  title T\n").Drawing.Title!.Fill is null);
	}

	[Test]
	public void TheSvgHasMermaidJsElementsAndStyles()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(WorkingDay));
		Verify(() => svg.Contains("<defs><marker id=\"mermaid-arrowhead\" refX=\"5\" refY=\"2\" markerWidth=\"6\" markerHeight=\"4\" orient=\"auto\"><path d=\"M 0,0 V 4 L6,2 Z\"/></marker></defs>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<circle cx=\"20\" cy=\"60\" class=\"actor-0\" fill=\"#8FBC8F\" stroke=\"#000\" r=\"7\"/><text x=\"40\" y=\"67\" class=\"legend\"><tspan x=\"50\">Cat</tspan></text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect x=\"150\" y=\"50\" fill=\"#191970\" stroke=\"#666\" width=\"550\" height=\"50\" rx=\"3\" ry=\"3\" class=\"journey-section section-type-0\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<line id=\"mermaid-task0\" x1=\"225\" y1=\"110\" x2=\"225\" y2=\"450\" class=\"task-line\" stroke-width=\"1px\" stroke-dasharray=\"4 2\" stroke=\"#666\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<path class=\"mouth\" d=\"M7.5,0A7.5,7.5,0,1,1,-7.5,0L-6.818,0A6.818,6.818,0,1,0,6.818,0Z\" transform=\"translate(225, 302)\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<circle cx=\"564\" cy=\"110\" class=\"actor-1\" fill=\"#7CFC00\" stroke=\"#000\" r=\"7\"><title>Me</title></circle>", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"label\" text-anchor=\"middle\">Make tea</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<line x1=\"150\" y1=\"200\" x2=\"1146\" y2=\"200\" stroke-width=\"4\" stroke=\"black\" marker-end=\"url(#mermaid-arrowhead)\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .face{fill:#FFF8DC;stroke:#999;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .task-type-0,#mermaid .section-type-0{fill:#ECECFF;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid line{stroke:#333;}", StringComparison.Ordinal));
	}

	[Test]
	public void TheOtherTextPlacementsAreByTspanAndByText()
	{
		var tspan = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  journey:\n    textPlacement: tspan\n---\njourney\n  section S\n    A<br>B: 5: Me\n"));
		Verify(() => tspan.Contains("dominant-baseline=\"central\" alignment-baseline=\"central\" class=\"task\" text-anchor=\"middle\" font-size=\"14\" font-family=\"&quot;Open Sans&quot;, sans-serif\"><tspan x=\"225\" dy=\"-7\">A</tspan>", StringComparison.Ordinal), $"{tspan}");
		Verify(() => tspan.Contains("<tspan x=\"225\" dy=\"7\">B</tspan>", StringComparison.Ordinal));
		var old = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  journey:\n    textPlacement: old\n---\njourney\n  section S\n    Task: 5: Me\n"));
		Verify(() => old.Contains("<text x=\"225\" y=\"140\" text-anchor=\"middle\" class=\"task\">Task</text>", StringComparison.Ordinal), $"{old}");
	}

	[Test]
	public void EntityCodesAreDrawnAsTheirCharacters()
	{
		var layout = Layout("journey\n  section A #amp; B\n    Say #quot;hi#quot;: 5: #9829;\n");
		Verify(() => layout.Drawing.Parts[0] is JourneySectionPart { Label.Lines: [{ Text: "A & B" }] });
		Verify(() => layout.Drawing.Parts[1] is JourneyTaskPart { Label.Lines: [{ Text: "Say \"hi\"" }] });
		Verify(() => layout.Drawing.Legend.Single().Person == "♥");
	}

	[Test]
	public void TheAttributeOutputWritesEveryJourney()
	{
		var svg = Mermaid.Default.RenderSvg(WorkingDay, new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal) && !svg.Contains("<marker", StringComparison.Ordinal));
		Verify(() => svg.Contains("Make tea", StringComparison.Ordinal));
	}

	private static JourneyLayout Layout(string source)
	{
		var document = (JourneyDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new JourneyModule().Layout(document, context);
	}
}
