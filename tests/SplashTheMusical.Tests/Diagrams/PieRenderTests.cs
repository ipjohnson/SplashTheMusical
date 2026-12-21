using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The pie layout and renderer: d3's arcs and centroids, which sections draw a slice, the legend at each
/// <c>legendPosition</c>, the highlight, the viewBox and the SVG.
/// </summary>
public class PieRenderTests
{
	[VerifyTest]
	public void ArcsAndCentroidsAreD3s()
	{
		// d3-shape 3.2.1: pie().value(d => d).sort(null), arc().innerRadius(37).outerRadius(185), and the centroids of
		// arc().innerRadius(92.5).outerRadius(92.5), as corpus/pie/docs-pie-002 draws them.
		var angles = PieArc.Pie([42.96, 50.05, 10.01, 5]);
		angles.Select(a => PieArc.Path(37, 185, a)).Should().Equal(
			["M0,-185A185,185,0,0,1,110.888,148.084L22.178,29.617A37,37,0,0,0,0,-37Z",
			"M110.888,148.084A185,185,0,0,1,-141.768,-118.856L-28.354,-23.771A37,37,0,0,0,22.178,29.617Z",
			"M-141.768,-118.856A185,185,0,0,1,-53.049,-177.231L-10.61,-35.446A37,37,0,0,0,-28.354,-23.771Z",
			"M-53.049,-177.231A185,185,0,0,1,0,-185L0,-37A37,37,0,0,0,-10.61,-35.446Z"]);
		angles.Select(a => PieArc.Centroid(92.5, 92.5, a)).Select(c => $"{JsNumber.ToString(c.X)},{JsNumber.ToString(c.Y)}").Should().Equal(
			["87.76427315133017,-29.21784314795852",
			"-67.18009568557264,63.58525570977367",
			"-50.843731452688694,-77.27331345274948",
			"-13.40373233897587,-91.52371255245873"]);

		PieArc.Pie([386, 85, 15]).Select(a => PieArc.Path(0, 185, a)).Should().Equal(
			["M0,-185A185,185,0,1,1,-177.899,-50.763L0,0Z",
			"M-177.899,-50.763A185,185,0,0,1,-35.652,-181.532L0,0Z",
			"M-35.652,-181.532A185,185,0,0,1,0,-185L0,0Z"]);

		var whole = PieArc.Pie([100])[0];
		PieArc.Path(0, 185, whole).Should().Be("M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185Z");
		PieArc.Path(74, 185, whole).Should().Be("M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185M0,-74A74,74,0,1,0,0,74A74,74,0,1,0,0,-74Z");
	}

	[VerifyTest]
	public void ASliceBoxIsTheArcsTightBox()
	{
		// corpus/pie/docs-pie-001: the oracle's slice boxes.
		var layout = Layout("pie title Pets adopted by volunteers\n\"Dogs\" : 386\n\"Cats\" : 85\n\"Rats\" : 15\n");
		Near(layout.Slices[0].Box, 40, 40, 370, 370);
		Near(layout.Slices[1].Box, 47.101, 43.468, 177.899, 181.532);
		Near(layout.Slices[2].Box, 189.348, 40, 35.652, 185);
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 551.6875, 450));
		Near(layout.TitleBox!.Value, 73.508, 2, 302.984, 28);
		Near(layout.Legend[0].Box, 441, 191, 61.688, 19);
	}

	[VerifyTest]
	public void SectionsUnderOnePercentDrawNoSliceButKeepTheirLegend()
	{
		var layout = Layout("pie\n\"Big\" : 1000\n\"Tiny\" : 5\n\"Tiny\" : 500\n");
		layout.Slices.Should().HaveCount(1);
		layout.Slices[0].Percent.Should().Be("100%");
		layout.Slices[0].Path.Should().Be("M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185Z");
		layout.Legend.Select(e => e.Text).Should().Equal(["Big", "Tiny"]);
		layout.Legend[0].Transform.Should().Be("translate(216,-22)");
		layout.Legend[1].Transform.Should().Be("translate(216,0)");
		layout.Legend[0].Slice.Should().Be(0);
		layout.Legend[1].Slice.Should().BeNull();
	}

	[VerifyTest]
	public void PercentagesRoundTiesUp()
	{
		var layout = Layout("pie\n\"A\" : 1\n\"B\" : 1\n\"C\" : 2\n\"D\" : 4\n");
		layout.Slices.Select(s => s.Percent).Should().Equal(["13%", "13%", "25%", "50%"]);
	}

	[VerifyTest]
	public void ShowDataAddsTheValueToTheLegend()
	{
		var layout = Layout("pie showData\n\"Dogs\" : 50\n\"Cats\" : 25.5\n");
		layout.Legend.Select(e => e.Text).Should().Equal(["Dogs [50]", "Cats [25.5]"]);
	}

	[VerifyTest]
	public void TheLegendGoesWhereLegendPositionSays()
	{
		const string Body = "pie\n\"A\" : 1\n\"B\" : 1\n";
		var right = Layout(Body);
		var width = right.Legend.Max(e => e.Box.Width) - 22;
		right.ViewBox.Should().Be(new SvgViewBox(0, 0, 490 + 22 + width, 450));
		right.PieTransform.Should().BeNull();

		var center = Layout(Config("center") + Body);
		center.Legend[0].Transform.Should().Be($"translate({JsNumber.ToString((-width / 2) - 22)},-22)");
		center.ViewBox.Should().Be(new SvgViewBox(0, 0, 490, 450));

		var top = Layout(Config("top") + Body);
		top.Legend[1].Transform.Should().Be($"translate({JsNumber.ToString((-width / 2) - 22)}, -163)");
		top.PieTransform.Should().Be("translate(0, 66)");
		top.ViewBox.Should().Be(new SvgViewBox(0, 0, 490, 494));
		top.Slices[0].Box.Y.Should().Be(225 + 66 - 185);

		var bottom = Layout(Config("bottom") + Body);
		bottom.Legend[0].Transform.Should().Be($"translate({JsNumber.ToString((-width / 2) - 22)},207)");
		bottom.ViewBox.Should().Be(new SvgViewBox(0, 0, 490, 494));

		var left = Layout(Config("left") + Body);
		left.Legend[0].Transform.Should().Be("translate(-207,-22)");
		left.PieTransform.Should().Be($"translate({JsNumber.ToString(width + 22)}, 0)");
		left.Slices[0].Box.X.Should().Be(225 + width + 22);

		static string Config(string position) => $"---\nconfig:\n  pie:\n    legendPosition: {position}\n---\n";
	}

	[VerifyTest]
	public void AHighlightedSliceIsScaledAndHoverOnlyGetsTheClass()
	{
		var named = Layout("---\nconfig:\n  pie:\n    highlightSlice: B\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		named.Slices[0].ClassName.Should().Be("pieCircle");
		named.Slices[0].Highlighted.Should().BeFalse();
		named.Slices[1].ClassName.Should().Be("pieCircle highlighted");
		named.Slices[1].Highlighted.Should().BeTrue();
		Near(named.Slices[1].Box, 225 - (185 * 1.05), 225 - (185 * 1.05), 185 * 1.05, 185 * 1.05);

		var hover = Layout("---\nconfig:\n  pie:\n    highlightSlice: hover\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		hover.Slices.All(s => s.ClassName == "pieCircle highlightedOnHover" && !s.Highlighted).Should().BeTrue();
	}

	[VerifyTest]
	public void ADonutHoleOutsideItsRangeIsIgnored()
	{
		var donut = Layout("---\nconfig:\n  pie:\n    donutHole: 0.4\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		donut.Slices[0].Path.Should().Contain("A74,74");
		foreach (var hole in new[] { "-0.3", "1.2", "0" })
		{
			var layout = Layout($"---\nconfig:\n  pie:\n    donutHole: {hole}\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
			layout.Slices.All(s => s.Path.EndsWith("L0,0Z", StringComparison.Ordinal)).Should().BeTrue($"{hole}");
		}
	}

	[VerifyTest]
	public void ColoursFollowTheSectionsAndWrapAfterTwelve()
	{
		var source = "pie\n" + string.Concat(Enumerable.Range(1, 13).Select(i => $"\"S{i}\" : 10\n"));
		var layout = Layout(source);
		layout.Legend[12].Color.Should().Be(layout.Legend[0].Color);
		layout.Legend.Take(12).Select(e => e.Color).Distinct().Count().Should().Be(12);
		layout.Slices.Select(s => s.Fill).Should().Equal(layout.Legend.Select(e => e.Color));
	}

	[VerifyTest]
	public void ALongTitleWidensTheViewBoxBothWays()
	{
		var layout = Layout("pie title " + new string('W', 40) + "\n\"A\" : 1\n");
		var title = layout.TitleBox!.Value;
		title.X.Should().BeLessThan(0);
		layout.ViewBox.Should().Be(new SvgViewBox(title.X, 0, title.Width, 450));
	}

	[VerifyTest]
	public void UseMaxWidthFalseGivesTheHeight()
	{
		Layout("pie\n\"A\" : 1\n").Height.Should().NotHaveValue();
		Layout("---\nconfig:\n  pie:\n    useMaxWidth: false\n---\npie\n\"A\" : 1\n").Height.Should().Be(450);
	}

	[VerifyTest]
	public void AnEmptyPieIsHalfTheChartWide()
	{
		// Math.max() of no legend texts is -Infinity, so only the title's middle at 225 holds the viewBox open.
		var layout = Layout("pie\n");
		layout.Slices.Should().BeEmpty();
		layout.Legend.Should().BeEmpty();
		layout.TitleBox.Should().BeNull();
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 225, 450));
	}

	[VerifyTest]
	public void TheSvgHasMermaidJsClassesAndStyles()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			---
			config:
			  pie:
			    highlightSlice: Dogs
			  themeVariables:
			    pieOuterStrokeWidth: "5px"
			---
			pie showData title Pets
			  "Dogs" : 386
			  "Cats" : 85
			"""));
		svg.Should().Contain("<g transform=\"translate(225,225)\"><g><circle cx=\"0\" cy=\"0\" r=\"187.5\" class=\"pieOuterCircle\"/>", $"{svg}");
		svg.Should().Contain("class=\"pieCircle highlighted\" transform=\"scale(1.05)\"");
		svg.Should().Contain("text-anchor=\"middle\" class=\"slice\">82%</text>");
		svg.Should().Contain("<text x=\"0\" y=\"-200\" class=\"pieTitleText\">Pets</text>");
		svg.Should().Contain("<g class=\"legend\" transform=\"translate(216,-22)\"><rect width=\"18\" height=\"18\" fill=\"#ECECFF\" stroke=\"#ECECFF\"/><text x=\"22\" y=\"14\">Dogs [386]</text></g>");
		svg.Should().Contain("#mermaid .pieCircle{stroke:black;stroke-width:2px;opacity:0.7;}");
		svg.Should().Contain("#mermaid .pieOuterCircle{stroke:black;stroke-width:5px;fill:none;}");
		svg.Should().Contain("#mermaid .legend text{fill:black;");
	}

	[VerifyTest]
	public void AColourTheWriterRefusesIsLeftOut()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    pie1: \"url(https://example.com/x)\"\n---\npie\n\"A\" : 1\n"));
		svg.Should().NotContain("example.com");
		svg.Should().Contain("<rect width=\"18\" height=\"18\"/>", $"{svg}");
	}

	private static void Near(PieBox box, double x, double y, double width, double height)
	{
		const double Tolerance = 0.001;
		Math.Abs(box.X - x).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.X}, {box.Y}");
		Math.Abs(box.Y - y).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.X}, {box.Y}");
		Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
		Math.Abs(box.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
	}

	private static PieLayout Layout(string source)
	{
		var document = (PieDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new PieModule().Layout(document, context);
	}
}
