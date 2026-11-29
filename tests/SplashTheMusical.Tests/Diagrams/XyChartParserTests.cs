using AwesomeAssertions;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Tests.Diagrams;

public class XyChartParserTests
{
	[Test]
	public void ReadsTheHeaderTitleAxesAndPlots()
	{
		var document = Parse("""
			xychart-beta horizontal
			  title "Sales Revenue"
			  accTitle: Revenue
			  accDescr {
			    By month
			  }
			  x-axis Months [jan, "feb", mar]
			  y-axis "Revenue (in $)" 4000 --> 11000
			  bar [5000, 6000.5, -7500]
			  line "Target" [8200 "high", 9500]
			""");

		(document.DiagramType, document.Beta, document.Orientation, document.DiagramTitle).Should().Be(("xychart", true, XyChartOrientation.Horizontal, "Sales Revenue"));
		(document.AccessibilityTitle, document.AccessibilityDescription).Should().Be(("Revenue", "By month"));
		var x = (XyChartAxis)document.Statements[0];
		(x.Axis, x.Title, x.Range).Should().Be((XyChartAxisKind.X, "Months", null));
		x.Categories.Should().Equal("jan", "feb", "mar");
		var y = (XyChartAxis)document.Statements[1];
		(y.Axis, y.Title, y.Categories, y.Range).Should().Be((XyChartAxisKind.Y, "Revenue (in $)", null, new XyChartRange(4000, 11000)));
		var bar = (XyChartPlot)document.Statements[2];
		(bar.Kind, bar.Title).Should().Be((XyChartPlotKind.Bar, null));
		bar.Points.Should().Equal(new XyChartPoint(5000), new XyChartPoint(6000.5), new XyChartPoint(-7500));
		var line = (XyChartPlot)document.Statements[3];
		(line.Kind, line.Title).Should().Be((XyChartPlotKind.Line, "Target"));
		line.Points.Should().Equal(new XyChartPoint(8200, "high"), new XyChartPoint(9500));
	}

	[Test]
	public void JoinsTheTokensOfAnUnquotedTextWithoutTheSpaceBetweenThem()
	{
		var document = Parse("xychart\ntitle This is a-b\nline [1]\n");

		document.DiagramTitle.Should().Be("Thisisa-b");
	}

	[Test]
	public void ReadsKeywordsInAnyCaseButOnlyALowerCaseHorizontal()
	{
		Parse("xychart HORIZONTAL\nTITLE a\nLINE [1]\n").Orientation.Should().Be(XyChartOrientation.Vertical);
		Parse("xychart horizontal\nline [1]\n").Orientation.Should().Be(XyChartOrientation.Horizontal);
		Parse("xychart\nline [1]\n").Orientation.Should().BeNull();
		Parse("xychart xychart-beta vertical\nline [1]\n").Should().Match<XyChartDocument>(d => !d.Beta && d.Orientation == XyChartOrientation.Vertical);
	}

	[Test]
	public void KeepsTheSpaceOfAQuotedTextAndReadsAnEmptyOneAsNone()
	{
		var document = Parse("xychart\nx-axis \"  spaced  \" [\" a \"]\nline \"\" [.5, +2, -0]\n");

		var axis = (XyChartAxis)document.Statements[0];
		(axis.Title, axis.Categories![0]).Should().Be(("  spaced  ", " a "));
		var plot = (XyChartPlot)document.Statements[1];
		plot.Title.Should().BeNull();
		plot.Points.Select(p => p.Value).Should().Equal(0.5, 2, -0.0);
		double.IsNegative(plot.Points[2].Value).Should().BeTrue();
	}

	[Test]
	[Arguments("xychart title a line [1] bar [2]\n")]
	[Arguments("xychart\nline [1] %% a comment after a space\n")]
	[Arguments("xychart\nx-axis abc\ntitle 2023\nline [1]\n")]
	[Arguments("xychart\nline 2a [1]\n")]
	[Arguments("xychart\naccTitle:\nline [1]\n")]
	[Arguments("xychart\n\n;\nline [1];;\n")]
	public void AcceptsWhatMermaidAccepts(string source)
	{
		var mermaid = new Mermaid();

		mermaid.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		document.Should().NotBeNull();
	}

	[Test]
	[Arguments("xychart-1\n")]
	[Arguments("xychart abc\n")]
	[Arguments("xychart\ntitle a:b\nline [1]\n")]
	[Arguments("xychart\nline [1]%% the comment takes the bracket\n")]
	[Arguments("xychart\nx-axis abc \ntitle 2023\nline [1]\n")]
	[Arguments("xychart\ny-axis t [1]\nline [1]\n")]
	[Arguments("xychart\nline [1.]\n")]
	[Arguments("xychart\nline [ ]\n")]
	[Arguments("xychart\nline [1, , 2]\n")]
	[Arguments("xychart\nline [1]\ntitle \"abc\n")]
	[Arguments("xychart\ntitle verticalx\nline [1]\n")]
	[Arguments("xychart\nx-axis xAxisName 45.5 --> abc\n")]
	[Arguments("xychart\nx-axis [\"\", a]\nline [1]\n")]
	public void RefusesWhatMermaidRefuses(string source)
	{
		var mermaid = new Mermaid();

		mermaid.TryParse(source, out var document, out var diagnostics).Should().BeFalse();
		document.Should().BeNull();
		diagnostics.Should().ContainSingle(d => d.Severity == DiagnosticSeverity.Error);
	}

	[Test]
	public void AnAccessibilityTitleRunsToTheEndOfTheNextLineWithText()
	{
		var document = Parse("xychart\naccTitle:\nline [1]\n");

		document.AccessibilityTitle.Should().Be("line [1]");
		document.Statements.Should().BeEmpty();
	}

	[Test]
	public void RefusesToDrawAChartWithNoPlot()
	{
		var mermaid = new Mermaid();
		var document = mermaid.Parse("xychart\ntitle t\nx-axis [a, b]\n");

		var render = () => mermaid.RenderSvg(document);

		render.Should().Throw<MermaidParseException>().Which.Message.Should().Contain("Cannot read properties of undefined (reading 'data')");
		mermaid.RenderSvg(mermaid.Parse("xychart\nline [1]\n")).Should().NotBeNull();
	}

	[Test]
	public void ReportsTheLineOfAnError()
	{
		new Mermaid().TryParse("xychart\nline [1]\nline [2, ]\n", out _, out var diagnostics);

		diagnostics.Single().Line.Should().Be(3);
	}

	private static XyChartDocument Parse(string source) => (XyChartDocument)new Mermaid().Parse(source);
}
