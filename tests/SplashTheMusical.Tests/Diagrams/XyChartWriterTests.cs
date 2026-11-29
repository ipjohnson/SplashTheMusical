using System.Text;
using AwesomeAssertions;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class XyChartWriterTests
{
	[Test]
	public void WritesOneStatementPerLineWithEveryTextQuoted()
	{
		var document = new XyChartBuilder(title: "Sales", orientation: XyChartOrientation.Horizontal)
			.XAxis("Month", "Jan", "Feb")
			.YAxis("Revenue", 0, 100.5)
			.Bar(null, 40, 55)
			.Line("Target", 50, 60)
			.XAxisRange(null, 1, 2)
			.YAxis("Only a title")
			.Build();
		document.AccessibilityTitle = "Revenue";
		document.AccessibilityDescription = "Two\n  lines";
		((XyChartPlot)document.Statements[3]).Points[0] = new XyChartPoint(50, "a label");

		var text = new Mermaid().Write(document);

		text.Should().Be("""
			xychart horizontal
			  title "Sales"
			  accTitle: Revenue
			  accDescr {
			Two
			  lines
			  }
			  x-axis "Month" ["Jan", "Feb"]
			  y-axis "Revenue" 0 --> 100.5
			  bar [40, 55]
			  line "Target" [50 "a label", 60]
			  x-axis 1 --> 2
			  y-axis "Only a title"

			""");
		RoundTripPropertyTests.AssertRoundTrips(document);
	}

	[Test]
	[Arguments(1e21, "1000000000000000000000")]
	[Arguments(-2.5e-12, "-0.0000000000025")]
	[Arguments(1e-7, "0.0000001")]
	[Arguments(123456789012.5, "123456789012.5")]
	[Arguments(-0.0, "-0")]
	[Arguments(1.5e30, "15" + "0000000000" + "0000000000" + "000000000")]
	public void WritesANumberWithoutAnExponent(double value, string expected)
	{
		var output = new StringBuilder();

		XyChartWriter.WriteNumber(value, output);

		output.ToString().Should().Be(expected);
		RoundTripPropertyTests.AssertRoundTrips(new XyChartBuilder().Line(null, value).Build());
	}

	[Test]
	public void RefusesADocumentNoTextReadsBack()
	{
		XyChartDocument[] documents =
		[
			new XyChartBuilder(title: "a \"quote\"").Line(null, 1).Build(),
			new XyChartBuilder(title: "").Line(null, 1).Build(),
			new XyChartDocument { Statements = [new XyChartAxis(XyChartAxisKind.X)] },
			new XyChartDocument { Statements = [new XyChartAxis(XyChartAxisKind.Y) { Categories = ["a"] }] },
			new XyChartDocument { Statements = [new XyChartAxis(XyChartAxisKind.X) { Categories = ["a"], Range = new XyChartRange(0, 1) }] },
			new XyChartDocument { Statements = [new XyChartAxis(XyChartAxisKind.X) { Categories = [] }] },
			new XyChartDocument { Statements = [new XyChartPlot(XyChartPlotKind.Line)] },
			new XyChartBuilder().Line(null, double.NaN).Build(),
			new XyChartBuilder().Line("a\n%% comment", 1).Build(),
			new XyChartDocument { AccessibilityTitle = " spaced" },
			new XyChartDocument { AccessibilityDescription = "two\n}lines" },
		];

		foreach (var document in documents)
		{
			var write = () => new Mermaid().Write(document);
			write.Should().Throw<ArgumentException>();
		}
	}
}
