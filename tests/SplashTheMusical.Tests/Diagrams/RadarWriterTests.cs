using AwesomeAssertions;
using SplashTheMusical.Diagrams.Radar;

namespace SplashTheMusical.Tests.Diagrams;

public class RadarWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new RadarDocument
		{
			DiagramTitle = "Skills",
			AccessibilityTitle = "a title",
			AccessibilityDescription = "one\ntwo",
			Axes = [new RadarAxis("s", "Speed"), new RadarAxis("p")],
			Curves =
			[
				new RadarCurve("a", "Alice") { Entries = [new RadarEntry(null, 1), new RadarEntry(null, 2.5)] },
				new RadarCurve("b") { Entries = [new RadarEntry("p", 4), new RadarEntry("s", 3)] },
			],
			ShowLegend = false,
			Ticks = 3,
			Max = 8,
			Min = 0,
			Graticule = RadarGraticule.Polygon,
		};

		Mermaid.Default.Write(document).Should().Be("""
			radar-beta
			    title Skills
			    accTitle: a title
			    accDescr {
			one
			two
			    }
			    axis s["Speed"]
			    axis p
			    curve a["Alice"]{1, 2.5}
			    curve b{p 4, s 3}
			    showLegend false
			    ticks 3
			    max 8
			    min 0
			    graticule polygon

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("a \"quoted\" \\ label")]
	[Arguments("two\nlines\r\nand\rmore")]
	[Arguments("<br> #35; &amp; {} [x]")]
	[Arguments("")]
	public void EscapesALabelSoItReadsBack(string label)
	{
		var text = Mermaid.Default.Write(new RadarBuilder().Axis("a", label).Curve("c", label, 1).Build());
		var read = (RadarDocument)Mermaid.Default.Parse(text);

		read.Axes.Single().Label.Should().Be(label);
		read.Curves.Single().Label.Should().Be(label);
	}

	[Test]
	[Arguments("maxi")]
	[Arguments("axis-2")]
	[Arguments("Title")]
	[Arguments("truth")]
	[Arguments("_")]
	public void WritesANameThatReadsAsAnId(string name)
	{
		var document = new RadarDocument
		{
			Axes = [new RadarAxis(name)],
			Curves = [new RadarCurve(name) { Entries = [new RadarEntry(name, 1)] }],
		};

		var read = (RadarDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document));

		read.Axes.Single().Name.Should().Be(name);
		read.Curves.Single().Entries.Single().Axis.Should().Be(name);
	}

	[Test]
	[Arguments("max")]
	[Arguments("curve")]
	[Arguments("true")]
	[Arguments("circle2")]
	[Arguments("title2")]
	[Arguments("1a")]
	[Arguments("a-")]
	[Arguments("a b")]
	[Arguments("é")]
	[Arguments("radar-beta")]
	public void RefusesANameThatDoesNotReadAsAnId(string name) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder().Axis(name).Build()));

	[Test]
	public void RefusesACurveNamedAccDescr() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder().Curve("accDescr", null, 1).Build()));

	[Test]
	public void RefusesCurvesMermaidRefuses()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder().Curve("c", null).Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarDocument { Curves = [new RadarCurve("c") { Entries = [new RadarEntry(null, 1), new RadarEntry("a", 2)] }] }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarDocument { Axes = [new RadarAxis("a"), new RadarAxis("b")], Curves = [new RadarCurve("c") { Entries = [new RadarEntry("a", 2)] }] }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarDocument { Curves = [new RadarCurve("c") { Entries = [new RadarEntry("a", 2)] }] }));
	}

	[Test]
	[Arguments(-1.0)]
	[Arguments(-0.0)]
	[Arguments(double.NaN)]
	public void RefusesANumberNumberDoesNotRead(double value)
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder().Curve("c", null, value).Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder().Max(value).Build()));
	}

	[Test]
	[Arguments(0.1, "0.1")]
	[Arguments(1.5e25, "15000000000000000000000000")]
	[Arguments(2.5e-7, "0.00000025")]
	public void WritesANumberInFullSoItReadsBack(double value, string written)
	{
		var text = Mermaid.Default.Write(new RadarBuilder().Curve("c", null, value).Build());

		text.Should().Be($"radar-beta\n    curve c{{{written}}}\n");
		((RadarDocument)Mermaid.Default.Parse(text)).Curves.Single().Entries.Single().Value.Should().Be(value);
	}

	[Test]
	[Arguments("two\nlines")]
	[Arguments("a %% comment")]
	[Arguments(" padded")]
	[Arguments("double  space")]
	public void RefusesATitleThatDoesNotReadBack(string title) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new RadarBuilder(title).Build()));

	[Test]
	public void TheBuilderBuildsTheCommonCase()
	{
		var document = new RadarBuilder("Grades").Axis("m", "Math").Axis("s").Curve("a", "Alice", 85, 90).Curve("b", null, 70, 75).Max(100).Min(0).Build();

		Mermaid.Default.Write(document).Should().Be("radar-beta\n    title Grades\n    axis m[\"Math\"]\n    axis s\n    curve a[\"Alice\"]{85, 90}\n    curve b{70, 75}\n    max 100\n    min 0\n");
	}
}
