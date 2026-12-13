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

	[VerifyTest]
	public void PeriodsAndTheirEventsRunLeftToRight()
	{
		// corpus/timeline/docs-timeline-001.
		var layout = Layout("timeline\n    title History of Social Media Platform\n    2002 : LinkedIn\n    2004 : Facebook\n         : Google\n    2005 : YouTube\n    2006 : Twitter\n");
		var nodes = layout.Nodes.ToList();
		var periods = nodes.Where(n => n.Kind == TimelineNodeKind.Period).ToList();
		periods.Select(p => p.X).Should().Equal([200.0, 400, 600, 800]);
		periods.All(p => p.Y == 50 && p.Width == 190 && Math.Abs(p.Height - 66.1203125) < Near).Should().BeTrue();
		string.Join(' ', periods.Select(p => p.Section)).Should().Be("-1 0 1 2");
		var google = nodes.Single(n => n.Label == "Google");
		google.X.Should().Be(400);
		google.Y.Should().Be(310);
		google.Height.Should().Be(50);
		google.WrapperClass.Should().Be("eventWrapper");
		var lines = layout.Parts.OfType<TimelineLine>().ToList();
		lines[0].X1.Should().Be(295);
		Math.Abs(lines[0].Y1 - 116.1203125).Should().BeLessThan(Near);
		Math.Abs(lines[0].Y2 - 418.05625).Should().BeLessThan(Near);
		lines[0].Dashed.Should().BeTrue();
		var axis = lines[^1];
		axis.X1.Should().Be(150);
		axis.X2.Should().Be(1240);
		Math.Abs(axis.Y1 - 166.1203125).Should().BeLessThan(Near);
		axis.StrokeWidth.Should().Be(4);
		axis.Dashed.Should().BeFalse();
		var title = layout.Title!;
		title.X.Should().Be(245);
		title.Y.Should().Be(20);
		Math.Abs(title.FontSize - 33.8125).Should().BeLessThan(0.001);
		var viewBox = layout.ViewBox!.Value;
		viewBox.X.Should().Be(100);
		viewBox.Y.Should().Be(-61);
		viewBox.Width.Should().Be(1190);
		Math.Abs(viewBox.Height - 529.056).Should().BeLessThan(Near);
	}

	[VerifyTest]
	public void SectionsSpanTheirPeriodsAndTextWrapsAtTheNodeWidth()
	{
		// corpus/timeline/docs-timeline-003.
		var layout = Layout("timeline\n    title Timeline of Industrial Revolution\n    section 17th-20th century\n        Industry 1.0 : Machinery, Water power, Steam <br>power\n        Industry 2.0 : Electricity, Internal combustion engine, Mass production\n        Industry 3.0 : Electronics, Computers, Automation\n    section 21st century\n        Industry 4.0 : Internet, Robotics, Internet of Things\n        Industry 5.0 : Artificial intelligence, Big data, 3D printing\n");
		var nodes = layout.Nodes.ToList();
		var sections = nodes.Where(n => n.Kind == TimelineNodeKind.Section).ToList();
		sections[0].X.Should().Be(200);
		sections[0].Width.Should().Be(590);
		sections[1].X.Should().Be(800);
		sections[1].Width.Should().Be(390);
		nodes.Where(n => n.Kind == TimelineNodeKind.Period).All(p => Math.Abs(p.Y - 166.1203125) < Near).Should().BeTrue();
		var first = nodes.First(n => n.Kind == TimelineNodeKind.Event);
		string.Join('|', first.Text.Lines).Should().Be("Machinery,   Water|power,   Steam|power", string.Join('|', first.Text.Lines));
		Math.Abs(first.Y - 366.1203125).Should().BeLessThan(Near);
		Math.Abs(first.Height - 81.32).Should().BeLessThan(Near);
		string.Join('|', sections[0].Text.Lines).Should().Be("17th-20th   century");
		Math.Abs(layout.ViewBox!.Value.Height - 624.561).Should().BeLessThan(Near);
		layout.ViewBox!.Value.Width.Should().Be(1390);
	}

	[VerifyTest]
	public void TopDownPutsPeriodsLeftOfTheAxisAndEventsRightOfIt()
	{
		// corpus/timeline/e2e-timeline-pr-check-14-should-render-a-vertical-timeline-diagram-with-sections.
		var layout = Layout("timeline TD\n  title Timeline of Industrial Revolution\n  section 17th-20th century\n  Industry 1.0 : Machinery, Water power, Steam <br>power\n  Industry 2.0 : Electricity, Internal combustion engine, Mass production\n  Industry 3.0 : Electronics, Computers, Automation\n  section 21st century\n  Industry 4.0 : Internet, Robotics, Internet of Things\n  Industry 5.0 : Artificial intelligence, Big data,3D printing\n");
		var nodes = layout.Nodes.ToList();
		(nodes[0] is { Kind: TimelineNodeKind.Section, X: 200, Y: 50, Width: 590 }).Should().BeTrue();
		Math.Abs(nodes[0].Height - 31.1203125).Should().BeLessThan(Near);
		var period = nodes[1];
		(period is { Kind: TimelineNodeKind.Period, X: 200, Width: 210 }).Should().BeTrue();
		Math.Abs(period.Y - 101.1203125).Should().BeLessThan(Near);
		var e = nodes[2];
		(e is { Kind: TimelineNodeKind.Event, X: 480, Width: 310 }).Should().BeTrue();
		Math.Abs(e.Height - 48.72).Should().BeLessThan(Near);
		e.TextY.Should().Be(2.5);
		var lines = layout.Parts.OfType<TimelineLine>().ToList();
		layout.Parts[0].Should().BeSameAs(lines[0]);
		lines[0].X1.Should().Be(430);
		lines[0].Y1.Should().Be(18);
		lines[0].Arrow.Should().BeFalse();
		(lines[1] is { X1: 430, X2: 480, Dashed: true, Arrow: false }).Should().BeTrue();
		Math.Abs(lines[1].Y1 - 125.48046798706054).Should().BeLessThan(Near);
		layout.HasMarker.Should().BeFalse();
		var viewBox = layout.ViewBox!.Value;
		viewBox.X.Should().Be(95);
		viewBox.Y.Should().Be(-61);
		viewBox.Width.Should().Be(745);
		Math.Abs(viewBox.Height - 577.242).Should().BeLessThan(Near);
	}

	[VerifyTest]
	public void APeriodIsAtLeastAsHighAsTheTextOfItsTaskObject()
	{
		// Both renderers measure the period's task object, whose text is "[object Object]", and its j and brackets reach
		// further below the baseline than 2002 does.
		var period = Layout("timeline\n2002 : a\n").Nodes.First();
		Math.Abs(period.Height - 66.1203125).Should().BeLessThan(0.001);
		Math.Abs(period.Text.Height - 17).Should().BeLessThan(0.001);
	}

	[VerifyTest]
	public void WrapBreaksAtABreakAndLeavesTheFirstLineEmptyForAWideFirstWord()
	{
		var context = Checkpoint.Start(ResourceLimits.Unlimited, default);
		var font = new FontSpec("\"trebuchet ms\", verdana, arial, sans-serif", 16);
		// The split's last word, empty after a closing <br>, replaces the <br> the new line starts with.
		var broken = TimelineText.Of("a<br>", 150, TextMeasurer.Default, font, context);
		string.Join('|', broken.Lines).Should().Be("a|");
		var spaced = TimelineText.Of("a <br>b", 150, TextMeasurer.Default, font, context);
		string.Join('|', spaced.Lines).Should().Be("a|b");
		var wide = TimelineText.Of(new string('w', 30) + " b", 150, TextMeasurer.Default, font, context);
		wide.Lines[0].Length.Should().Be(0);
		wide.Lines[1].Should().Be(new string('w', 30));
		var empty = TimelineText.Of("", 150, TextMeasurer.Default, font, context);
		empty.IsEmpty.Should().BeTrue();
		empty.Height.Should().Be(0);
	}

	[VerifyTest]
	public void EntityCodesShowAsTheirCharacters()
	{
		var layout = Layout("timeline\ntitle A #35; B\nx #quot;y#quot; : e #amp; f\n");
		layout.Title!.Text.Should().Be("A # B");
		// wrap joins the words and the space between them with a space each, which Chromium collapses.
		layout.Nodes.First().Text.Lines[0].Should().Be("x   \"y\"");
		layout.Nodes.Last().Text.Lines[0].Should().Be("e   &   f");
	}

	[VerifyTest]
	public void DisableMulticolorKeepsOneSection()
	{
		var layout = Layout("%%{init: {'timeline': {'disableMulticolor': true}}}%%\ntimeline\na : x\nb : y\n");
		layout.Nodes.All(n => n.Section == "-1").Should().BeTrue();
	}

	[VerifyTest]
	public void TheStylesheetColoursSectionsAndBrightensEvents()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("timeline\n2002 : LinkedIn\n"));
		svg.Should().Contain("#mermaid .section--1 rect,#mermaid .section--1 path,#mermaid .section--1 circle,#mermaid .section--1 path{fill:hsl(240, 100%, 76.2745098039%);}", $"{svg}");
		svg.Should().Contain("#mermaid .section--1 line{stroke:hsl(60, 100%, 86.2745098039%);stroke-width:3;}");
		svg.Should().Contain("#mermaid .eventWrapper .section--1 rect,#mermaid .eventWrapper .section--1 path,#mermaid .eventWrapper .section--1 circle{fill:#a1a1ff;}");
		svg.Should().NotContain("brightness");
		svg.Should().Contain("marker-end=\"url(#mermaid-arrowhead)\"");
	}

	[VerifyTest]
	public void AReduxThemeDrawsSquareNodesInItsWeight()
	{
		var layout = Layout("---\nconfig:\n  theme: redux\n---\ntimeline\n2002 : LinkedIn\n");
		var period = layout.Nodes.First();
		period.Square.Should().BeTrue();
		period.TextY.Should().Be(20);
		layout.Nodes.Last().TextY.Should().Be(13);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: redux\n---\ntimeline\n2002 : LinkedIn\n"));
		// The redux theme's fontSize is 14px.
		svg.Should().Contain("d=\"M0 59.8 v-59.8 h190 v64.8 H0 Z\"", $"{svg}");
		svg.Should().NotContain("<filter");
		svg.Should().NotContain("path,#mermaid .section--1 circle{fill:#ffffff;stroke:#28253D;stroke-width:2;filter");
		var neo = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: redux\n  look: neo\n---\ntimeline\n2002 : LinkedIn\n"));
		neo.Should().Contain("<filter id=\"mermaid-drop-shadow\"", $"{neo}");
		neo.Should().Contain("filter:url(#mermaid-drop-shadow)", $"{neo}");
		neo.Should().Contain("data-look=\"neo\"");
	}

	[VerifyTest]
	public void TheNeoLookStrokesWithTheGradient()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: neo\n  look: neo\n---\ntimeline\n2002 : LinkedIn\n"));
		svg.Should().Contain("<linearGradient id=\"mermaid-gradient\"", $"{svg}");
		svg.Should().Contain("stroke:url(#mermaid-gradient)");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg("timeline\ntitle T\n2002 : LinkedIn\n", new RenderOptions { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().NotContain("dominant-baseline");
		svg.Should().NotContain("<marker");
		svg.Should().Contain("v61.1203125 H0 Z\" fill=\"#8686ff\"/>", $"{svg}");
	}

	private static TimelineLayout Layout(string source)
	{
		var document = (TimelineDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new TimelineModule().Layout(document, context);
	}
}
