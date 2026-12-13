using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="QuadrantLayoutStep"/> and <see cref="QuadrantRenderer"/>. The expected places are those of mermaid.js
/// 12.3.0's SVG of the corpus case each test names.
/// </summary>
public class QuadrantRenderTests
{
	private const string Complete = """
		quadrantChart
		  title Reach and engagement of campaigns
		  x-axis Low Reach --> High Reach
		  y-axis Low Engagement --> High Engagement
		  quadrant-1 We should expand
		  quadrant-2 Need to promote
		  quadrant-3 Re-evaluate
		  quadrant-4 May be improved
		  Campaign A: [0.3, 0.6]
		  Campaign B: [0.45, 0.23]
		""";

	[VerifyTest]
	public void PlacesTheQuadrantsAxesTitleAndPoints()
	{
		// corpus/quadrant-chart/e2e-quadrant-chart-pr-check-should-render-a-complete-quadrant-chart.
		var layout = Layout(Complete);
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 500, 500));
		(layout.Width, layout.Height).Should().Be((500, (double?)null));
		layout.Quadrants.Select(q => (q.X, q.Y, q.Width, q.Height)).Should().Equal([(263, 45, 232, 212), (31, 45, 232, 212), (31, 257, 232, 212), (263, 257, 232, 212)]);
		layout.Quadrants.Select(q => (q.Text.X, q.Text.Y, q.Text.Hanging)).Should().Equal([(379, 50, true), (147, 50, true), (147, 262, true), (379, 262, true)]);
		layout.BorderLines.Select(l => (l.X1, l.Y1, l.X2, l.Y2, l.StrokeWidth)).Should().Equal(
			[(30, 45, 496, 45, 2), (495, 46, 495, 468, 2), (30, 469, 496, 469, 2), (31, 46, 31, 468, 2), (263, 46, 263, 468, 1), (32, 257, 494, 257, 1)]);
		layout.AxisLabels.Select(l => (l.Text, l.X, l.Y, l.Rotation, l.Start)).Should().Equal(
			[("Low Reach", 147, 479, 0, false), ("High Reach", 379, 479, 0, false), ("Low Engagement", 5, 363, -90, false), ("High Engagement", 5, 151, -90, false)]);
		layout.Points.Select(p => (p.Text.Text, p.X, p.Y, p.Radius, p.Text.Y)).Should().Equal(
			[("Campaign B", 239.8, 371.48, 5, 376.48), ("Campaign A", 170.2, 214.60000000000002, 5, 219.60000000000002)]);
		(layout.Title!.Text, layout.Title.X, layout.Title.Y, layout.Title.FontSize).Should().Be(("Reach and engagement of campaigns", 250, 10, 20));
	}

	[VerifyTest]
	public void WithoutPointsCentresTheQuadrantTextsAndKeepsTheXAxisOnTop()
	{
		// corpus/quadrant-chart/e2e-quadrant-chart-pr-check-should-render-without-points.
		var layout = Layout("""
			quadrantChart
			  title Reach and engagement of campaigns
			  x-axis Low Reach --> High Reach
			  y-axis Low Engagement --> High Engagement
			  quadrant-1 We should expand
			""");
		VerifyEquivalent(layout.Quadrants[0].Text, new { X = 379.0, Y = 177.0, Hanging = false });
		layout.AxisLabels[0].Y.Should().Be(45);
		layout.Quadrants[0].Y.Should().Be(71);
	}

	[VerifyTest]
	public void OneLabelPerAxisStartsAtTheAxisEnd()
	{
		// corpus/quadrant-chart/e2e-quadrant-chart-nightly-check-should-render-both-axes-labels-on-the-left-and-bottom-if-both-axes-have-only-one-label.
		var layout = Layout("quadrantChart\n  x-axis Reach -->\n  y-axis Engagement -->\n  A: [0.5, 0.5]\n");
		layout.AxisLabels.Select(l => (l.Text, l.X, l.Y, l.Start)).Should().Equal([("Reach ⟶", 31, 479, true), ("Engagement ⟶", 5, 469, true)]);
	}

	[VerifyTest]
	public void TheYAxisGoesRightWhenConfigured()
	{
		// corpus/quadrant-chart/e2e-quadrant-chart-pr-check-should-able-to-render-y-axis-on-right-side.
		var layout = Layout("""
			%%{init: {"quadrantChart": {"yAxisPosition": "right"}}}%%
			quadrantChart
			  y-axis Low --> High
			""");
		layout.Quadrants[1].X.Should().Be(5);
		layout.AxisLabels.Select(l => l.X).Should().Equal([479, 479]);
	}

	[VerifyTest]
	public void InlineStylesWinOverTheirClass()
	{
		// corpus/quadrant-chart/e2e-quadrant-chart-pr-check-it-should-render-data-points-with-styles-classes.
		var layout = Layout("""
			quadrantChart
			  Campaign A:::class1: [0.3, 0.6] radius: 20
			  Campaign D:::class2: [0.78, 0.34] stroke-width: 3px
			  Campaign C: [0.57, 0.69] stroke-color: #ff00ff
			  classDef class1 color: #908342, radius : 10, stroke-color: #310085, stroke-width: 10px
			  classDef class2 color: #f00fff, radius : 10
			""");
		layout.Points.Select(p => (p.Text.Text, p.Radius, p.Fill, p.Stroke, p.StrokeWidth)).Should().Equal(
			[("Campaign C", 5, "hsl(240, 100%, NaN%)", "#ff00ff", "0px"),
			("Campaign D", 10, "#f00fff", "hsl(240, 100%, NaN%)", "3px"),
			("Campaign A", 20, "#908342", "#310085", "10px")]);
	}

	[VerifyTest]
	public void TheChartSizeAndPaddingComeFromTheConfig()
	{
		var layout = Layout("""
			%%{init: {"quadrantChart": {"chartWidth": 600, "chartHeight": 400, "quadrantPadding": 20, "useMaxWidth": false}}}%%
			quadrantChart
			  quadrant-1 a
			""");
		(layout.Width, layout.Height).Should().Be((600, (double?)400));
		VerifyEquivalent(layout.Quadrants[1], new { X = 20.0, Y = 20.0, Width = 280.0, Height = 180.0 });
	}

	[VerifyTest]
	public void DrawsTheGroupsInMermaidsOrder()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Complete));
		var order = new[] { "<g class=\"main\">", "<g class=\"quadrants\">", "<g class=\"border\">", "<g class=\"data-points\">", "<g class=\"labels\">", "<g class=\"title\">" }
			.Select(g => svg.IndexOf(g, StringComparison.Ordinal)).ToList();
		order.Should().NotContain(-1);
		order.Should().Equal(order.Order());
		svg.Should().Contain("<circle cx=\"170.2\" cy=\"214.60000000000002\" r=\"5\"");
		svg.Should().Contain("<text x=\"0\" y=\"0\" fill=\"#131300\" font-size=\"16\" dominant-baseline=\"hanging\" text-anchor=\"middle\" transform=\"translate(5, 363) rotate(-90)\">Low Engagement</text>");
		svg.Should().Contain("<line x1=\"30\" y1=\"45\" x2=\"496\" y2=\"45\" stroke=\"hsl(240, 60%, 86.2745098039%)\" stroke-width=\"2\"/>");
	}

	[VerifyTest]
	public void LeavesOutAColourThatIsNotAPaint()
	{
		// corpus/quadrant-chart/docs-quadrantChart-002: mermaid.js writes fill="ff0000", which the browser ignores.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			config:
			  themeVariables:
			    quadrant1TextFill: "ff0000"
			---
			quadrantChart
			  quadrant-1 Plan
			"""));
		svg.Should().NotContain("ff0000");
		svg.Should().Contain(">Plan</text>");
	}

	[VerifyTest]
	public void DrawsEntityCodesAsTheirCharacters()
	{
		var layout = Layout("quadrantChart\n  quadrant-1 \"a #quot;b#quot; #9829;\"\n");
		layout.Quadrants[0].Text.Text.Should().Be("a \"b\" ♥");
	}

	[VerifyTest]
	public void WritesTheAttributeOutput()
	{
		var svg = Mermaid.Default.RenderSvg(Complete, new RenderOptions { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style");
		svg.Should().Contain("Campaign A</text>");
	}

	private static QuadrantLayout Layout(string source)
	{
		var document = (QuadrantDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new QuadrantModule().Layout(document, context);
	}
}
