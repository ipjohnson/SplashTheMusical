using AwesomeAssertions;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The radar layout and renderer: the frame, the rings, the axes and their label anchors, the closed curves and
/// polygons, the legend, the title, the options and the SVG.
/// </summary>
public class RadarRenderTests
{
	private const string ThreeAxes = "radar-beta\n  axis A, B, C\n  curve c{1, 2, 3}\n";

	[Test]
	public void TheFrameIsTheConfigsSizeAndMargins()
	{
		var layout = Layout(ThreeAxes);
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 700, 700));
		Verify(() => layout.Width == 700);
		Verify(() => layout.Height == null);
		Verify(() => layout.Center.X == 350 && layout.Center.Y == 350);
		layout.Rings.Should().Equal(60, 120, 180, 240, 300);
		Verify(() => layout.TitleY == -350);

		var sized = Layout("---\nconfig:\n  radar:\n    width: 400\n    height: 300\n    marginTop: 100\n    useMaxWidth: false\n---\n" + ThreeAxes);
		Verify(() => sized.ViewBox == new SvgViewBox(0, 0, 500, 450));
		Verify(() => sized.Height == 450);
		Verify(() => sized.Center.X == 250 && sized.Center.Y == 250);
		Verify(() => sized.Rings[^1] == 150);
		Verify(() => sized.TitleY == -250);
	}

	[Test]
	public void AxesAndLabelsAreRenderersToTheBit()
	{
		// renderer.ts's drawAxes in Node 22 on axes A, B and C.
		var layout = Layout(ThreeAxes);
		layout.Axes.Select(a => $"{N(a.End.X)},{N(a.End.Y)} {N(a.LabelAt.X)},{N(a.LabelAt.Y)} {a.Anchor} {a.Baseline}").Should().Equal(
			"1.8369701987210297e-14,-300 1.9533116446400285e-14,-319 middle auto",
			"259.8076211353316,149.99999999999994 276.2621038072359,159.49999999999994 start hanging",
			"-259.80762113533154,150.0000000000001 -276.26210380723586,159.5000000000001 end hanging");
	}

	[Test]
	public void ACircleGraticuleClosesTheCurveWithTension()
	{
		// renderer.ts's closedRoundCurve in Node 22 on the values 1, 2 and 3 of 3.
		var layout = Layout(ThreeAxes);
		Verify(() => layout.Curves.Length == 1);
		Verify(() => new RadarCurvePath(layout.Curves[0].Points, layout.CurveTension).ToString()
			== "M6.123233995736766e-15,-100 C73.61215932167728,-108.50000000000003 217.37237634989413,57.49999999999995 173.20508075688775,99.99999999999997 C129.03778516388138,142.5 -230.36275740666062,184.0000000000001 -259.80762113533154,150.0000000000001 C-289.25248486400244,116.00000000000011 -73.61215932167728,-91.49999999999997 6.123233995736766e-15,-100 Z");
	}

	[Test]
	public void APolygonGraticuleDrawsPolygons()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("radar-beta\n  axis A, B, C\n  curve c{1, 2, 3}\n  graticule polygon\n  ticks 2\n"));
		Verify(() => svg.Contains("<polygon points=\"9.184850993605149e-15,-150 129.9038105676658,74.99999999999997 -129.90381056766577,75.00000000000006\" class=\"radarGraticule\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<polygon points=\"6.123233995736766e-15,-100 173.20508075688775,99.99999999999997 -259.80762113533154,150.0000000000001\" class=\"radarCurve-0\"/>", StringComparison.Ordinal));
		Verify(() => !svg.Contains("<path", StringComparison.Ordinal));
		Verify(() => !svg.Contains("<circle", StringComparison.Ordinal));
	}

	[Test]
	public void APolygonGraticuleWithoutAxesDrawsNothing()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = Mermaid.Default.RenderSvg("radar-beta\n  ticks 10\n  showLegend false\n  graticule polygon\n", new RenderOptions { Output = output });
			Verify(() => !svg.Contains("<polygon", StringComparison.Ordinal), $"{output}");
		}

		Verify(() => Layout("radar-beta\n  graticule polygon\n").Rings.Length == 5);
	}

	[Test]
	public void ValuesAreClippedToMinAndMax()
	{
		var layout = Layout("radar-beta\n  axis A, B, C, D\n  curve c{0, 5, 10, 20}\n  min 5\n  max 10\n");
		layout.Curves[0].Points.Select(p => Math.Round(Math.Sqrt((p.X * p.X) + (p.Y * p.Y)), 9)).Should().Equal(0, 0, 300, 300);
		Verify(() => RadarLayoutStep.RelativeRadius(7.5, 5, 10, 300) == 150);
	}

	[Test]
	public void WithoutMaxTheLargestValueIsTheEdge()
	{
		var layout = Layout("radar-beta\n  axis A, B\n  curve a{1, 4}\n  curve b{2, 8}\n");
		Verify(() => Math.Abs(layout.Curves[1].Points[1].Y - 300) < 1e-9);
		Verify(() => Math.Abs(layout.Curves[0].Points[1].Y - 150) < 1e-9);
	}

	[Test]
	public void TicksAreAtMost32()
	{
		Verify(() => Layout(ThreeAxes + "  ticks 50\n").Rings.Length == 32);
		Verify(() => Layout(ThreeAxes + "  ticks 0\n").Rings.Length == 0);
		var fractional = Layout(ThreeAxes + "  ticks 2.5\n");
		fractional.Rings.Should().Equal(120, 240, 360);
	}

	[Test]
	public void ACurveWithoutAValuePerAxisIsNotDrawnButKeepsItsLegend()
	{
		var layout = Layout("radar-beta\n  axis A, B, C\n  curve short{1, 2}\n  curve full[\"Full\"]{1, 2, 3}\n");
		layout.Curves.Select(c => c.Index).Should().Equal(1);
		layout.Legend.Select(e => e.Label).Should().Equal("short", "Full");
		layout.Legend.Select(e => (e.At.X, e.At.Y)).Should().Equal((262.5, -262.5), (262.5, -242.5));
	}

	[Test]
	public void ShowLegendFalseDrawsNoLegend()
	{
		Verify(() => Layout(ThreeAxes + "  showLegend false\n").Legend.Length == 0);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(ThreeAxes + "  showLegend false\n"));
		Verify(() => !svg.Contains("class=\"radarLegendBox", StringComparison.Ordinal));
	}

	[Test]
	public void TheSvgHasMermaidsElementsAndClasses()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("radar-beta\n  title Skills\n  axis A, B, C\n  curve c[\"Curve\"]{1, 2, 3}\n"));
		Verify(() => svg.Contains("<g transform=\"translate(350, 350)\"><circle r=\"60\" class=\"radarGraticule\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<line x1=\"0\" y1=\"0\" x2=\"1.8369701987210297e-14\" y2=\"-300\" class=\"radarAxisLine\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("text-anchor=\"middle\" dominant-baseline=\"auto\" class=\"radarAxisLabel\">A</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"radarCurve-0\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<g transform=\"translate(262.5, -262.5)\"><rect width=\"12\" height=\"12\" class=\"radarLegendBox-0\"/><text x=\"16\" y=\"0\" dominant-baseline=\"hanging\" class=\"radarLegendText\">Curve</text></g>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"radarTitle\" x=\"0\" y=\"-350\" dominant-baseline=\"hanging\">Skills</text>", StringComparison.Ordinal));
	}

	[Test]
	public void TheFrontMattersTitleIsDrawnWhenTheBodyHasNone()
	{
		Verify(() => Layout("---\ntitle: Grades\n---\n" + ThreeAxes).Title == "Grades");
		Verify(() => Layout("---\ntitle: Grades\n---\n" + ThreeAxes + "  title Skills\n").Title == "Skills");
		Verify(() => Layout(ThreeAxes).Title == "");
	}

	[Test]
	public void TheStylesheetColoursEachCurveFromTheScale()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  theme: base\n  themeVariables:\n    cScale0: '#ff0000'\n    radar:\n      curveOpacity: 0.25\n---\n" + ThreeAxes));
		Verify(() => svg.Contains("#mermaid .radarCurve-0{color:#ff0000;fill:#ff0000;fill-opacity:0.25;stroke:#ff0000;stroke-width:2;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .radarLegendBox-11{", StringComparison.Ordinal));
		Verify(() => !svg.Contains("radarLegendBox-12", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputPlacesTheLabelsOnTheirBaselines()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(ThreeAxes, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("dominant-baseline", StringComparison.Ordinal));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"radarCurve-0\"", StringComparison.Ordinal));
	}

	private static string N(double value) => JsNumber.ToString(value);

	private static RadarLayout Layout(string source)
	{
		var document = (RadarDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new RadarModule().Layout(document, context);
	}
}
