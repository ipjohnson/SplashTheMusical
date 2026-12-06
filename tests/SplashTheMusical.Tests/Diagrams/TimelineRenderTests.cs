using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Timeline;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The timeline layout and renderer: the nodes and lines of both directions, the wrapped text, the title, the viewBox,
/// the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's SVG of the corpus cases named, within
/// the 1/64 of a pixel that Chromium adds to a line under <c>dominant-baseline: middle</c>.
/// </summary>
public class TimelineRenderTests
{
	private const double Near = 0.05;

	[Test]
	public void PeriodsAndTheirEventsRunLeftToRight()
	{
		// corpus/timeline/docs-timeline-001.
		var layout = Layout("timeline\n    title History of Social Media Platform\n    2002 : LinkedIn\n    2004 : Facebook\n         : Google\n    2005 : YouTube\n    2006 : Twitter\n");
		var nodes = layout.Nodes.ToList();
		var periods = nodes.Where(n => n.Kind == TimelineNodeKind.Period).ToList();
		Verify(() => periods.Select(p => p.X).SequenceEqual([200.0, 400, 600, 800]));
		Verify(() => periods.All(p => p.Y == 50 && p.Width == 190 && Math.Abs(p.Height - 66.1203125) < Near));
		Verify(() => string.Join(' ', periods.Select(p => p.Section)) == "-1 0 1 2");
		var google = nodes.Single(n => n.Label == "Google");
		Verify(() => google.X == 400 && google.Y == 310 && google.Height == 50 && google.WrapperClass == "eventWrapper");
		var lines = layout.Parts.OfType<TimelineLine>().ToList();
		Verify(() => lines[0].X1 == 295 && Math.Abs(lines[0].Y1 - 116.1203125) < Near && Math.Abs(lines[0].Y2 - 418.05625) < Near && lines[0].Dashed);
		var axis = lines[^1];
		Verify(() => axis.X1 == 150 && axis.X2 == 1240 && Math.Abs(axis.Y1 - 166.1203125) < Near && axis.StrokeWidth == 4 && !axis.Dashed);
		var title = layout.Title!;
		Verify(() => title.X == 245 && title.Y == 20 && Math.Abs(title.FontSize - 33.8125) < 0.001);
		var viewBox = layout.ViewBox!.Value;
		Verify(() => viewBox.X == 100 && viewBox.Y == -61 && viewBox.Width == 1190 && Math.Abs(viewBox.Height - 529.056) < Near);
	}

	[Test]
	public void SectionsSpanTheirPeriodsAndTextWrapsAtTheNodeWidth()
	{
		// corpus/timeline/docs-timeline-003.
		var layout = Layout("timeline\n    title Timeline of Industrial Revolution\n    section 17th-20th century\n        Industry 1.0 : Machinery, Water power, Steam <br>power\n        Industry 2.0 : Electricity, Internal combustion engine, Mass production\n        Industry 3.0 : Electronics, Computers, Automation\n    section 21st century\n        Industry 4.0 : Internet, Robotics, Internet of Things\n        Industry 5.0 : Artificial intelligence, Big data, 3D printing\n");
		var nodes = layout.Nodes.ToList();
		var sections = nodes.Where(n => n.Kind == TimelineNodeKind.Section).ToList();
		Verify(() => sections[0].X == 200 && sections[0].Width == 590 && sections[1].X == 800 && sections[1].Width == 390);
		Verify(() => nodes.Where(n => n.Kind == TimelineNodeKind.Period).All(p => Math.Abs(p.Y - 166.1203125) < Near));
		var first = nodes.First(n => n.Kind == TimelineNodeKind.Event);
		Verify(() => string.Join('|', first.Text.Lines) == "Machinery,   Water|power,   Steam|power", string.Join('|', first.Text.Lines));
		Verify(() => Math.Abs(first.Y - 366.1203125) < Near && Math.Abs(first.Height - 81.32) < Near);
		Verify(() => string.Join('|', sections[0].Text.Lines) == "17th-20th   century");
		Verify(() => Math.Abs(layout.ViewBox!.Value.Height - 624.561) < Near && layout.ViewBox!.Value.Width == 1390);
	}

	[Test]
	public void TopDownPutsPeriodsLeftOfTheAxisAndEventsRightOfIt()
	{
		// corpus/timeline/e2e-timeline-pr-check-14-should-render-a-vertical-timeline-diagram-with-sections.
		var layout = Layout("timeline TD\n  title Timeline of Industrial Revolution\n  section 17th-20th century\n  Industry 1.0 : Machinery, Water power, Steam <br>power\n  Industry 2.0 : Electricity, Internal combustion engine, Mass production\n  Industry 3.0 : Electronics, Computers, Automation\n  section 21st century\n  Industry 4.0 : Internet, Robotics, Internet of Things\n  Industry 5.0 : Artificial intelligence, Big data,3D printing\n");
		var nodes = layout.Nodes.ToList();
		Verify(() => nodes[0] is { Kind: TimelineNodeKind.Section, X: 200, Y: 50, Width: 590 } && Math.Abs(nodes[0].Height - 31.1203125) < Near);
		var period = nodes[1];
		Verify(() => period is { Kind: TimelineNodeKind.Period, X: 200, Width: 210 } && Math.Abs(period.Y - 101.1203125) < Near);
		var e = nodes[2];
		Verify(() => e is { Kind: TimelineNodeKind.Event, X: 480, Width: 310 } && Math.Abs(e.Height - 48.72) < Near && e.TextY == 2.5);
		var lines = layout.Parts.OfType<TimelineLine>().ToList();
		Verify(() => layout.Parts[0] == lines[0] && lines[0].X1 == 430 && lines[0].Y1 == 18 && !lines[0].Arrow);
		Verify(() => lines[1] is { X1: 430, X2: 480, Dashed: true, Arrow: false } && Math.Abs(lines[1].Y1 - 125.48046798706054) < Near);
		Verify(() => !layout.HasMarker);
		var viewBox = layout.ViewBox!.Value;
		Verify(() => viewBox.X == 95 && viewBox.Y == -61 && viewBox.Width == 745 && Math.Abs(viewBox.Height - 577.242) < Near);
	}

	[Test]
	public void APeriodIsAtLeastAsHighAsTheTextOfItsTaskObject()
	{
		// Both renderers measure the period's task object, whose text is "[object Object]", and its j and brackets reach
		// further below the baseline than 2002 does.
		var period = Layout("timeline\n2002 : a\n").Nodes.First();
		Verify(() => Math.Abs(period.Height - 66.1203125) < 0.001);
		Verify(() => Math.Abs(period.Text.Height - 17) < 0.001);
	}

	[Test]
	public void WrapBreaksAtABreakAndLeavesTheFirstLineEmptyForAWideFirstWord()
	{
		var context = Checkpoint.Start(ResourceLimits.Unlimited, default);
		var font = new FontSpec("\"trebuchet ms\", verdana, arial, sans-serif", 16);
		// The split's last word, empty after a closing <br>, replaces the <br> the new line starts with.
		var broken = TimelineText.Of("a<br>", 150, TextMeasurer.Default, font, context);
		Verify(() => string.Join('|', broken.Lines) == "a|");
		var spaced = TimelineText.Of("a <br>b", 150, TextMeasurer.Default, font, context);
		Verify(() => string.Join('|', spaced.Lines) == "a|b");
		var wide = TimelineText.Of(new string('w', 30) + " b", 150, TextMeasurer.Default, font, context);
		Verify(() => wide.Lines[0].Length == 0 && wide.Lines[1] == new string('w', 30));
		var empty = TimelineText.Of("", 150, TextMeasurer.Default, font, context);
		Verify(() => empty.IsEmpty && empty.Height == 0);
	}

	[Test]
	public void EntityCodesShowAsTheirCharacters()
	{
		var layout = Layout("timeline\ntitle A #35; B\nx #quot;y#quot; : e #amp; f\n");
		Verify(() => layout.Title!.Text == "A # B");
		// wrap joins the words and the space between them with a space each, which Chromium collapses.
		Verify(() => layout.Nodes.First().Text.Lines[0] == "x   \"y\"");
		Verify(() => layout.Nodes.Last().Text.Lines[0] == "e   &   f");
	}

	[Test]
	public void DisableMulticolorKeepsOneSection()
	{
		var layout = Layout("%%{init: {'timeline': {'disableMulticolor': true}}}%%\ntimeline\na : x\nb : y\n");
		Verify(() => layout.Nodes.All(n => n.Section == "-1"));
	}

	[Test]
	public void TheStylesheetColoursSectionsAndBrightensEvents()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("timeline\n2002 : LinkedIn\n"));
		Verify(() => svg.Contains("#mermaid .section--1 rect,#mermaid .section--1 path,#mermaid .section--1 circle,#mermaid .section--1 path{fill:hsl(240, 100%, 76.2745098039%);}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .section--1 line{stroke:hsl(60, 100%, 86.2745098039%);stroke-width:3;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .eventWrapper .section--1 rect,#mermaid .eventWrapper .section--1 path,#mermaid .eventWrapper .section--1 circle{fill:#a1a1ff;}", StringComparison.Ordinal));
		Verify(() => !svg.Contains("brightness", StringComparison.Ordinal));
		Verify(() => svg.Contains("marker-end=\"url(#mermaid-arrowhead)\"", StringComparison.Ordinal));
	}

	[Test]
	public void AReduxThemeDrawsSquareNodesInItsWeight()
	{
		var layout = Layout("---\nconfig:\n  theme: redux\n---\ntimeline\n2002 : LinkedIn\n");
		var period = layout.Nodes.First();
		Verify(() => period.Square && period.TextY == 20);
		Verify(() => layout.Nodes.Last().TextY == 13);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: redux\n---\ntimeline\n2002 : LinkedIn\n"));
		// The redux theme's fontSize is 14px.
		Verify(() => svg.Contains("d=\"M0 59.8 v-59.8 h190 v64.8 H0 Z\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("<filter", StringComparison.Ordinal) && !svg.Contains("path,#mermaid .section--1 circle{fill:#ffffff;stroke:#28253D;stroke-width:2;filter", StringComparison.Ordinal));
		var neo = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: redux\n  look: neo\n---\ntimeline\n2002 : LinkedIn\n"));
		Verify(() => neo.Contains("<filter id=\"mermaid-drop-shadow\"", StringComparison.Ordinal) && neo.Contains("filter:url(#mermaid-drop-shadow)", StringComparison.Ordinal), $"{neo}");
		Verify(() => neo.Contains("data-look=\"neo\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheNeoLookStrokesWithTheGradient()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: neo\n  look: neo\n---\ntimeline\n2002 : LinkedIn\n"));
		Verify(() => svg.Contains("<linearGradient id=\"mermaid-gradient\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("stroke:url(#mermaid-gradient)", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg("timeline\ntitle T\n2002 : LinkedIn\n", new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("dominant-baseline", StringComparison.Ordinal));
		Verify(() => !svg.Contains("<marker", StringComparison.Ordinal));
		Verify(() => svg.Contains("v61.1203125 H0 Z\" fill=\"#8686ff\"/>", StringComparison.Ordinal), $"{svg}");
	}

	private static TimelineLayout Layout(string source)
	{
		var document = (TimelineDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new TimelineModule().Layout(document, context);
	}
}
