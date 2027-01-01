using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="XyChartLayoutStep"/>, <see cref="XyChartRenderer"/> and the d3 scales they use. The expected places that
/// do not depend on a text's width are those of mermaid.js 12.3.0's SVG of the corpus case each test names.
/// </summary>
public class XyChartRenderTests
{
	private static readonly RenderOptions MermaidLook = new() { Look = "mermaid" };

	private const string SalesRevenue = """
		xychart
		    title "Sales Revenue"
		    x-axis [jan, feb, mar, apr, may, jun, jul, aug, sep, oct, nov, dec]
		    y-axis "Revenue (in $)" 4000 --> 11000
		    bar [5000, 6000, 7500, 8200, 9500, 10500, 11000, 10200, 9200, 8500, 7000, 6000]
		    line [5000, 6000, 7500, 8200, 9500, 10500, 11000, 10200, 9200, 8500, 7000, 6000]
		""";

	private const string HorizontalLabels = """
		---
		config:
		  xyChart:
		    showDataLabel: true
		    chartOrientation: horizontal
		---
		xychart
		  title "Sales Revenue"
		  x-axis Months [jan,b,c]
		  y-axis "Revenue (in $)" 4000 --> 12000
		  bar [5000, 6000, 7500]
		""";

	[VerifyTest]
	public void PlacesTheBarsAndTheLineOfAVerticalChart()
	{
		// corpus/xychart/docs-xyChart-001.
		var layout = Layout(SalesRevenue);
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 700, 500));
		(layout.Width, layout.Height).Should().Be((700, (double?)null));
		layout.Background.Should().Be("white");
		var bars = Shape(layout, "plot", "bar-plot-0").Rects;
		bars.Should().HaveCount(12);
		bars.Select(b => (b.Y, b.Height)).Take(3).Should().Equal([(400.5714285714286, 66.42857142857139), (342.14285714285717, 124.85714285714283), (254.5, 212.5)]);
		foreach (var b in bars)
		{
			b.Width.Should().Be(32.3);
		}
		bars[^1].X.Should().Be(666.85);
		bars[0].Fill.Should().Be("#ECECFF");
		var line = Shape(layout, "plot", "line-plot-1").Paths.Single();
		line.D.Should().StartWith("M").And.EndWith("L683,342.143");
		line.Stroke.Should().Be("#8493A6");
		VerifyEquivalent(Shape(layout, "chart-title").Texts.Single(), new { Y = 21.0, FontSize = 20.0, VerticalPos = "middle" });
		Shape(layout, "bottom-axis", "label").Texts.Select(t => t.Text).Should().Equal(["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"]);
		foreach (var t in Shape(layout, "bottom-axis", "label").Texts)
		{
			t.Y.Should().Be(479);
		}
		Shape(layout, "left-axis", "label").Texts.Select(t => t.Text).Should().Equal(["11000", "10500", "10000", "9500", "9000", "8500", "8000", "7500", "7000", "6500", "6000", "5500", "5000", "4500", "4000"]);
		VerifyEquivalent(Shape(layout, "left-axis", "title").Texts.Single(), new { X = 5.0, Y = 254.5, Rotation = 270.0 });
	}

	[VerifyTest]
	public void AHorizontalChartPutsTheXAxisOnTheLeftAndTheYAxisOnTop()
	{
		// corpus/xychart/e2e-xychart-nightly-check-data-labels-within-bars-horizontal, with three values.
		var layout = Layout(HorizontalLabels);
		layout.Shapes.Select(s => string.Join('/', s.Groups)).Should().Equal(
			["chart-title", "plot/bar-plot-0", "left-axis/axisl-line", "left-axis/label", "left-axis/ticks", "left-axis/title",
			"top-axis/axis-line", "top-axis/label", "top-axis/ticks", "top-axis/title"]);
		var bars = Shape(layout, "plot", "bar-plot-0").Rects;
		bars.Select(b => b.X).Distinct().Should().ContainSingle();
		bars.Should().Equal(bars.OrderBy(b => b.Y));
		bars.Should().Equal(bars.OrderBy(b => b.Width));
		VerifyEquivalent(Shape(layout, "left-axis", "title").Texts.Single(), new { Text = "Months", X = 5.0, Rotation = 270.0 });
		Shape(layout, "top-axis", "label").Texts.Select(t => t.Text).Should().Equal(["4000", "5000", "6000", "7000", "8000", "9000", "10000", "11000", "12000"]);
		Shape(layout, "top-axis", "label").Texts[^1].X.Should().Be(680.53125);
		var labels = Shape(layout, "plot", "bar-plot-0").DataLabels;
		labels.Select(l => (l.Text, l.Anchor, l.Baseline, l.FontSize)).Should().Equal([("5000", "end", "middle", 29), ("6000", "end", "middle", 29), ("7500", "end", "middle", 29)]);
		foreach (var p in labels.Zip(bars))
		{
			p.First.X.Should().Be(p.Second.X + p.Second.Width - 10);
		}
	}

	[VerifyTest]
	public void DataLabelsOfAVerticalChartGoInsideOrAboveTheBars()
	{
		var inside = Shape(Layout("%%{init: {\"xyChart\": {\"showDataLabel\": true}}}%%\nxychart\n  x-axis [a, b]\n  bar [10, 20]\n"), "plot", "bar-plot-0");
		inside.DataLabels.Select(l => (l.Text, l.Anchor, l.Baseline)).Should().Equal([("10", "middle", "hanging"), ("20", "middle", "hanging")]);
		foreach (var p in inside.DataLabels.Zip(inside.Rects))
		{
			p.First.Y.Should().Be(p.Second.Y + 10);
		}

		var outside = Shape(Layout("%%{init: {\"xyChart\": {\"showDataLabel\": true, \"showDataLabelOutsideBar\": true}}}%%\nxychart\n  x-axis [a, b]\n  bar [10, 20]\n"), "plot", "bar-plot-0");
		outside.DataLabels.Select(l => l.Baseline).Should().Equal(["auto", "auto"]);
		foreach (var p in outside.DataLabels.Zip(outside.Rects))
		{
			p.First.Y.Should().Be(p.Second.Y - 10);
		}
	}

	[VerifyTest]
	public void ADataLabelWithoutAValueFailsAsMermaidJsDoes()
	{
		Action act = () => Layout("%%{init: {\"xyChart\": {\"showDataLabel\": true}}}%%\nxychart\n  x-axis [a, b, c]\n  bar [10, 20]\n");
		act.Should().Throw<MermaidParseException>().Which.Diagnostics[0].Message.Should().Be(XyChartLayoutStep.MissingLabelMessage);
	}

	[VerifyTest]
	public void APlotWithATitleGetsALegendEntry()
	{
		// corpus/xychart/docs-xyChart-002: three titled lines give three line markers, one row apart.
		var layout = Layout("""
			xychart-beta
			  x-axis ["90d", "60d", "30d"]
			  line "avg" [48.1, 41.5, 45.7]
			  line "p50" [38.2, 36.8, 39.7]
			  line "p95" [112.2, 75.3, 103.0]
			""");
		var markers = layout.Shapes.Where(s => s.Groups is ["legend", "markers"]).SelectMany(s => s.Paths).ToList();
		markers.Select(m => m.Stroke).Should().Equal(["#ECECFF", "#8493A6", "#FFC3A0"]);
		markers.Select(m => m.Points[0].Y).Should().Equal([markers[0].Points[0].Y, markers[0].Points[0].Y + 21, markers[0].Points[0].Y + 42]);
		foreach (var m in markers)
		{
			(m.Points[1].X - m.Points[0].X).Should().Be(10.5);
		}
		Shape(layout, "legend", "label").Texts.Select(t => (t.Text, t.HorizontalPos)).Should().Equal([("avg", "left"), ("p50", "left"), ("p95", "left")]);
		Layout("%%{init: {\"xyChart\": {\"showLegend\": false}}}%%\nxychart\n  line \"avg\" [1, 2]\n").Shapes.Where(s => s.Groups[0] == "legend").Should().BeEmpty();
	}

	[VerifyTest]
	public void PointLabelsGoAboveTheLine()
	{
		var layout = Layout("xychart\n  x-axis [a, b]\n  line [10 \"low\", 20 \"high\"]\n");
		var line = Shape(layout, "plot", "line-plot-0").Paths.Single();
		var labels = Shape(layout, "plot", "line-plot-0", "labels").Texts;
		labels.Select(l => l.Text).Should().Equal(["low", "high"]);
		labels[0].Y.Should().Be(line.Points[0].Y - 10);
		labels[0].FontSize.Should().Be(12);
	}

	[VerifyTest]
	public void ALinearXAxisSpreadsTheValuesOverItsRange()
	{
		var layout = Layout("xychart\n  x-axis 0 --> 10\n  line [1, 2, 3]\n");
		Shape(layout, "bottom-axis", "label").Texts.Select(t => t.Text).Should().Equal(["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10"]);
		var points = Shape(layout, "plot", "line-plot-0").Paths.Single().Points;
		var ticks = Shape(layout, "bottom-axis", "label").Texts;
		points.Select(p => p.X).Should().Equal([ticks[0].X, ticks[5].X, ticks[10].X]);
	}

	[VerifyTest]
	public void TheLabelRotationTurnsTheBottomLabels()
	{
		var layout = Layout("%%{init: {\"xyChart\": {\"xAxis\": {\"labelRotation\": 45}}}}%%\nxychart\n  x-axis [alpha, beta]\n  bar [1, 2]\n");
		foreach (var t in Shape(layout, "bottom-axis", "label").Texts)
		{
			t.Rotation.Should().Be(45);
		}
		foreach (var t in Layout("%%{init: {\"xyChart\": {\"xAxis\": {\"labelRotation\": 120}}}}%%\nxychart\n  x-axis [alpha, beta]\n  bar [1, 2]\n")
			.Shapes.Single(s => s.Groups is ["bottom-axis", "label"]).Texts)
		{
			t.Rotation.Should().Be(0);
		}
	}

	[VerifyTest]
	public void HiddenPartsTakeNoSpace()
	{
		var layout = Layout("""
			%%{init: {"xyChart": {"showTitle": false, "xAxis": {"showLabel": false, "showTick": false, "showAxisLine": false}}}}%%
			xychart
			  title "Hidden"
			  x-axis [a, b]
			  bar [1, 2]
			""");
		layout.Shapes.Where(s => s.Groups[0] == "chart-title" || s.Groups[0] == "bottom-axis").Should().BeEmpty();
		foreach (var r in Shape(layout, "plot", "bar-plot-0").Rects)
		{
			(r.Y + r.Height).Should().Be(500);
		}
	}

	[VerifyTest]
	public void TheThemeVariablesColourTheChart()
	{
		var layout = Layout("""
			%%{init: {"themeVariables": {"xyChart": {"titleColor": "#ff0000", "plotColorPalette": "#000011, #000022"}}}}%%
			xychart
			  title "T"
			  bar [1, 2]
			  bar [3, 4]
			""");
		Shape(layout, "chart-title").Texts.Single().Fill.Should().Be("#ff0000");
		Shape(layout, "plot", "bar-plot-1").Rects[0].Fill.Should().Be("#000022");
		Layout("%%{init: {\"theme\": \"dark\"}}%%\nxychart\n  bar [1]\n").Shapes.Single(s => s.Groups is ["plot", "bar-plot-0"]).Rects[0].Fill.Should().Be("#3498db");
	}

	[VerifyTest]
	public void DrawsTheGroupsAsMermaidJsNestsThem()
	{
		// corpus/xychart/docs-xyChart-001.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(SalesRevenue, MermaidLook));
		var order = new[]
			{
				"<g class=\"main\"><rect width=\"700\" height=\"500\" class=\"background\" fill=\"white\"/>", "<g class=\"chart-title\">", "<g class=\"plot\"><g class=\"bar-plot-0\">",
				"<g class=\"line-plot-1\">", "<g class=\"bottom-axis\"><g class=\"axis-line\">", "<g class=\"left-axis\"><g class=\"axisl-line\">", "<g class=\"mermaid-tmp-group\"/></svg>",
			}
			.Select(g => svg.IndexOf(g, StringComparison.Ordinal)).ToList();
		order.Should().NotContain(-1);
		order.Should().Equal(order.Order());
		svg.Should().Contain("<rect x=\"666.85\" y=\"342.14285714285717\" width=\"32.3\" height=\"124.85714285714283\" fill=\"#ECECFF\" stroke=\"#ECECFF\" stroke-width=\"0\"/>");
		svg.Should().Contain("fill=\"#131300\" font-size=\"16\" dominant-baseline=\"text-before-edge\" text-anchor=\"middle\" transform=\"translate(5, 254.5) rotate(270)\">Revenue (in $)</text>");
	}

	[VerifyTest]
	public void WritesTheDataLabelsAfterTheirBars()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(HorizontalLabels, MermaidLook));
		svg.Should().Contain("text-anchor=\"end\" dominant-baseline=\"middle\" fill=\"#131300\" font-size=\"29px\">5000</text>");
		svg.IndexOf(">7500</text>", StringComparison.Ordinal).Should().BeLessThan(svg.IndexOf("<g class=\"left-axis\">", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void DrawsEntityCodesAsTheirCharacters()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("xychart\n  title \"a #quot;b#quot; #9829;\"\n  bar [1]\n", MermaidLook));
		svg.Should().Contain(">a \"b\" ♥</text>");
	}

	[VerifyTest]
	public void WritesTheAttributeOutput()
	{
		var svg = Mermaid.Default.RenderSvg(HorizontalLabels, MermaidLook with { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style");
		svg.Should().Contain(">Months</text>");
	}

	[VerifyTest]
	public void LinearTicksAreD3s()
	{
		XyChartLinearScale.Ticks(4000, 12000, 10).Should().Equal([4000, 5000, 6000, 7000, 8000, 9000, 10000, 11000, 12000]);
		XyChartLinearScale.Ticks(12000, 4000, 10).Should().Equal([12000, 11000, 10000, 9000, 8000, 7000, 6000, 5000, 4000]);
		XyChartLinearScale.Ticks(4000, 5000, 10).Should().Equal([4000, 4100, 4200, 4300, 4400, 4500, 4600, 4700, 4800, 4900, 5000]);
		XyChartLinearScale.Ticks(0, 198.2, 10).Should().Equal([0, 20, 40, 60, 80, 100, 120, 140, 160, 180]);
		XyChartLinearScale.Ticks(0, 1, 10).Should().Equal([0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1]);
		XyChartLinearScale.Ticks(5, 5, 10).Should().Equal([5]);
		new XyChartLinearScale(11000, 4000, 50, 467).Map(11000).Should().Be(50);
		new XyChartLinearScale(0, 10, 0, 100).Map(double.NaN).Should().Be(double.NaN);
	}

	[VerifyTest]
	public void BandsSpreadTheCategoriesFromEndToEnd()
	{
		var scale = new XyChartBandScale(["a", "b", "c"], 0, 100);
		(scale.Map("a"), scale.Map("b"), scale.Map("c"), scale.Map("d")).Should().Be(((double?)0, (double?)50, (double?)100, (double?)null));
		var repeated = new XyChartBandScale(["a", "a", "b"], 0, 100);
		(repeated.Map("a"), repeated.Map("b")).Should().Be(((double?)0, (double?)100));
		new XyChartBandScale(["a"], 0, 100).Map("a").Should().Be(50);
	}

	private static XyChartShape Shape(XyChartLayout layout, params string[] groups) => layout.Shapes.Single(s => s.Groups.SequenceEqual(groups));

	private static XyChartLayout Layout(string source)
	{
		var document = (XyChartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new XyChartModule().Layout(document, context);
	}
}
