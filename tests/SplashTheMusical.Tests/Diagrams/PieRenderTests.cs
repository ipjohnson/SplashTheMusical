using AwesomeAssertions;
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
	[Test]
	public void ArcsAndCentroidsAreD3s()
	{
		// d3-shape 3.2.1: pie().value(d => d).sort(null), arc().innerRadius(37).outerRadius(185), and the centroids of
		// arc().innerRadius(92.5).outerRadius(92.5), as corpus/pie/docs-pie-002 draws them.
		var angles = PieArc.Pie([42.96, 50.05, 10.01, 5]);
		angles.Select(a => PieArc.Path(37, 185, a)).Should().Equal(
			"M0,-185A185,185,0,0,1,110.888,148.084L22.178,29.617A37,37,0,0,0,0,-37Z",
			"M110.888,148.084A185,185,0,0,1,-141.768,-118.856L-28.354,-23.771A37,37,0,0,0,22.178,29.617Z",
			"M-141.768,-118.856A185,185,0,0,1,-53.049,-177.231L-10.61,-35.446A37,37,0,0,0,-28.354,-23.771Z",
			"M-53.049,-177.231A185,185,0,0,1,0,-185L0,-37A37,37,0,0,0,-10.61,-35.446Z");
		angles.Select(a => PieArc.Centroid(92.5, 92.5, a)).Select(c => $"{JsNumber.ToString(c.X)},{JsNumber.ToString(c.Y)}").Should().Equal(
			"87.76427315133017,-29.21784314795852",
			"-67.18009568557264,63.58525570977367",
			"-50.843731452688694,-77.27331345274948",
			"-13.40373233897587,-91.52371255245873");

		PieArc.Pie([386, 85, 15]).Select(a => PieArc.Path(0, 185, a)).Should().Equal(
			"M0,-185A185,185,0,1,1,-177.899,-50.763L0,0Z",
			"M-177.899,-50.763A185,185,0,0,1,-35.652,-181.532L0,0Z",
			"M-35.652,-181.532A185,185,0,0,1,0,-185L0,0Z");

		var whole = PieArc.Pie([100])[0];
		Verify(() => PieArc.Path(0, 185, whole) == "M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185Z");
		Verify(() => PieArc.Path(74, 185, whole) == "M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185M0,-74A74,74,0,1,0,0,74A74,74,0,1,0,0,-74Z");
	}

	[Test]
	public void ASliceBoxIsTheArcsTightBox()
	{
		// corpus/pie/docs-pie-001: the oracle's slice boxes.
		var layout = Layout("pie title Pets adopted by volunteers\n\"Dogs\" : 386\n\"Cats\" : 85\n\"Rats\" : 15\n");
		Near(layout.Slices[0].Box, 40, 40, 370, 370);
		Near(layout.Slices[1].Box, 47.101, 43.468, 177.899, 181.532);
		Near(layout.Slices[2].Box, 189.348, 40, 35.652, 185);
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 551.6875, 450));
		Near(layout.TitleBox!.Value, 73.508, 2, 302.984, 28);
		Near(layout.Legend[0].Box, 441, 191, 61.688, 19);
	}

	[Test]
	public void SectionsUnderOnePercentDrawNoSliceButKeepTheirLegend()
	{
		var layout = Layout("pie\n\"Big\" : 1000\n\"Tiny\" : 5\n\"Tiny\" : 500\n");
		Verify(() => layout.Slices.Count == 1);
		Verify(() => layout.Slices[0].Percent == "100%");
		Verify(() => layout.Slices[0].Path == "M0,-185A185,185,0,1,1,0,185A185,185,0,1,1,0,-185Z");
		layout.Legend.Select(e => e.Text).Should().Equal("Big", "Tiny");
		Verify(() => layout.Legend[0].Transform == "translate(216,-22)");
		Verify(() => layout.Legend[1].Transform == "translate(216,0)");
	}

	[Test]
	public void PercentagesRoundTiesUp()
	{
		var layout = Layout("pie\n\"A\" : 1\n\"B\" : 1\n\"C\" : 2\n\"D\" : 4\n");
		layout.Slices.Select(s => s.Percent).Should().Equal("13%", "13%", "25%", "50%");
	}

	[Test]
	public void ShowDataAddsTheValueToTheLegend()
	{
		var layout = Layout("pie showData\n\"Dogs\" : 50\n\"Cats\" : 25.5\n");
		layout.Legend.Select(e => e.Text).Should().Equal("Dogs [50]", "Cats [25.5]");
	}

	[Test]
	public void TheLegendGoesWhereLegendPositionSays()
	{
		const string Body = "pie\n\"A\" : 1\n\"B\" : 1\n";
		var right = Layout(Body);
		var width = right.Legend.Max(e => e.Box.Width) - 22;
		Verify(() => right.ViewBox == new SvgViewBox(0, 0, 490 + 22 + width, 450));
		Verify(() => right.PieTransform is null);

		var center = Layout(Config("center") + Body);
		Verify(() => center.Legend[0].Transform == $"translate({JsNumber.ToString((-width / 2) - 22)},-22)");
		Verify(() => center.ViewBox == new SvgViewBox(0, 0, 490, 450));

		var top = Layout(Config("top") + Body);
		Verify(() => top.Legend[1].Transform == $"translate({JsNumber.ToString((-width / 2) - 22)}, -163)");
		Verify(() => top.PieTransform == "translate(0, 66)");
		Verify(() => top.ViewBox == new SvgViewBox(0, 0, 490, 494));
		Verify(() => top.Slices[0].Box.Y == 225 + 66 - 185);

		var bottom = Layout(Config("bottom") + Body);
		Verify(() => bottom.Legend[0].Transform == $"translate({JsNumber.ToString((-width / 2) - 22)},207)");
		Verify(() => bottom.ViewBox == new SvgViewBox(0, 0, 490, 494));

		var left = Layout(Config("left") + Body);
		Verify(() => left.Legend[0].Transform == "translate(-207,-22)");
		Verify(() => left.PieTransform == $"translate({JsNumber.ToString(width + 22)}, 0)");
		Verify(() => left.Slices[0].Box.X == 225 + width + 22);

		static string Config(string position) => $"---\nconfig:\n  pie:\n    legendPosition: {position}\n---\n";
	}

	[Test]
	public void AHighlightedSliceIsScaledAndHoverOnlyGetsTheClass()
	{
		var named = Layout("---\nconfig:\n  pie:\n    highlightSlice: B\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		Verify(() => named.Slices[0].ClassName == "pieCircle" && !named.Slices[0].Highlighted);
		Verify(() => named.Slices[1].ClassName == "pieCircle highlighted" && named.Slices[1].Highlighted);
		Near(named.Slices[1].Box, 225 - (185 * 1.05), 225 - (185 * 1.05), 185 * 1.05, 185 * 1.05);

		var hover = Layout("---\nconfig:\n  pie:\n    highlightSlice: hover\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		Verify(() => hover.Slices.All(s => s.ClassName == "pieCircle highlightedOnHover" && !s.Highlighted));
	}

	[Test]
	public void ADonutHoleOutsideItsRangeIsIgnored()
	{
		var donut = Layout("---\nconfig:\n  pie:\n    donutHole: 0.4\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
		Verify(() => donut.Slices[0].Path.Contains("A74,74", StringComparison.Ordinal));
		foreach (var hole in new[] { "-0.3", "1.2", "0" })
		{
			var layout = Layout($"---\nconfig:\n  pie:\n    donutHole: {hole}\n---\npie\n\"A\" : 3\n\"B\" : 1\n");
			Verify(() => layout.Slices.All(s => s.Path.EndsWith("L0,0Z", StringComparison.Ordinal)), $"{hole}");
		}
	}

	[Test]
	public void ColoursFollowTheSectionsAndWrapAfterTwelve()
	{
		var source = "pie\n" + string.Concat(Enumerable.Range(1, 13).Select(i => $"\"S{i}\" : 10\n"));
		var layout = Layout(source);
		Verify(() => layout.Legend[12].Color == layout.Legend[0].Color);
		Verify(() => layout.Legend.Take(12).Select(e => e.Color).Distinct().Count() == 12);
		Verify(() => layout.Slices.Select(s => s.Fill).SequenceEqual(layout.Legend.Select(e => e.Color)));
	}

	[Test]
	public void ALongTitleWidensTheViewBoxBothWays()
	{
		var layout = Layout("pie title " + new string('W', 40) + "\n\"A\" : 1\n");
		var title = layout.TitleBox!.Value;
		Verify(() => title.X < 0);
		Verify(() => layout.ViewBox == new SvgViewBox(title.X, 0, title.Width, 450));
	}

	[Test]
	public void UseMaxWidthFalseGivesTheHeight()
	{
		Verify(() => Layout("pie\n\"A\" : 1\n").Height is null);
		Verify(() => Layout("---\nconfig:\n  pie:\n    useMaxWidth: false\n---\npie\n\"A\" : 1\n").Height == 450);
	}

	[Test]
	public void AnEmptyPieIsHalfTheChartWide()
	{
		// Math.max() of no legend texts is -Infinity, so only the title's middle at 225 holds the viewBox open.
		var layout = Layout("pie\n");
		Verify(() => layout.Slices.Count == 0 && layout.Legend.Count == 0 && layout.TitleBox is null);
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 225, 450));
	}

	[Test]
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
		Verify(() => svg.Contains("<g transform=\"translate(225,225)\"><g><circle cx=\"0\" cy=\"0\" r=\"187.5\" class=\"pieOuterCircle\"/>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("class=\"pieCircle highlighted\" transform=\"scale(1.05)\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("text-anchor=\"middle\" class=\"slice\">82%</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text x=\"0\" y=\"-200\" class=\"pieTitleText\">Pets</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<g class=\"legend\" transform=\"translate(216,-22)\"><rect width=\"18\" height=\"18\" fill=\"#ECECFF\" stroke=\"#ECECFF\"/><text x=\"22\" y=\"14\">Dogs [386]</text></g>", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .pieCircle{stroke:black;stroke-width:2px;opacity:0.7;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .pieOuterCircle{stroke:black;stroke-width:5px;fill:none;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .legend text{fill:black;", StringComparison.Ordinal));
	}

	[Test]
	public void AColourTheWriterRefusesIsLeftOut()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    pie1: \"url(https://example.com/x)\"\n---\npie\n\"A\" : 1\n"));
		Verify(() => !svg.Contains("example.com", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect width=\"18\" height=\"18\"/>", StringComparison.Ordinal), $"{svg}");
	}

	private static void Near(PieBox box, double x, double y, double width, double height)
	{
		const double Tolerance = 0.001;
		Verify(() => Math.Abs(box.X - x) <= Tolerance && Math.Abs(box.Y - y) <= Tolerance, $"at {box.X}, {box.Y}");
		Verify(() => Math.Abs(box.Width - width) <= Tolerance && Math.Abs(box.Height - height) <= Tolerance, $"{box.Width} by {box.Height}");
	}

	private static PieLayout Layout(string source)
	{
		var document = (PieDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new PieModule().Layout(document, context);
	}
}
