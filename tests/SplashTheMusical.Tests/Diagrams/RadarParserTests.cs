using SplashTheMusical.Diagrams.Radar;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The grammar of <c>radar.langium</c> and the checks of <c>db.ts</c> at mermaid 12.3.0.</summary>
public class RadarParserTests
{
	[VerifyTest]
	[Row("radar-beta")]
	[Row("radar-beta:\n")]
	[Row("radar-beta :\n")]
	[Row("radar-beta %% a comment\naxis A\n")]
	[Row("radar-beta\naxis A, B\ncurve c{1, 2}\n")]
	[Row("radar-beta\naxis A curve c{1}\n")]
	[Row("radar-beta\ncurve c{1}\naxis A\n")]
	[Row("radar-beta\ncurve a{1}, b{2}\n")]
	[Row("radar-beta\naxis A,B\ncurve c{\n  B: 2,\n  A 1\n}\n")]
	[Row("radar-beta\naxis a[\"x\"], b['y'] , c [ \"z\" ]\n")]
	[Row("radar-beta\nticks 5, max 10, min 0.5\nshowLegend false\ngraticule polygon\n")]
	[Row("radar-beta\naxis maxi, axis-2, Title, truth, _x\n")]
	[Row("radar-beta\naxis A\ncurve c{A 1, Z 2}\n")]
	[Row("radar-beta\r\n  title x\r\n  axis A\r\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("radar-betas\n")]
	[Row("radar-beta\naxis\n")]
	[Row("radar-beta\naxis max\n")]
	[Row("radar-beta\naxis true\n")]
	[Row("radar-beta\naxis circles\n")]
	[Row("radar-beta\naxis titled\n")]
	[Row("radar-beta\naxis 1a\n")]
	[Row("radar-beta\naxis a-\n")]
	[Row("radar-beta\naxis a b\n")]
	[Row("radar-beta\naxis a,\n")]
	[Row("radar-beta\ncurve c\n")]
	[Row("radar-beta\ncurve c{}\n")]
	[Row("radar-beta\ncurve c{1\n, 2}\n")]
	[Row("radar-beta\naxis A, B\ncurve c{1, A 2}\n")]
	[Row("radar-beta\naxis A, B\ncurve c{A 1 B 2}\n")]
	[Row("radar-beta\naxis A\ncurve c{B 1}\n")]
	[Row("radar-beta\ncurve c{A 1}\n")]
	[Row("radar-beta\nticks -1\n")]
	[Row("radar-beta\nmax 1.\n")]
	[Row("radar-beta\nshowLegend yes\n")]
	[Row("radar-beta\ngraticule square\n")]
	[Row("radar-beta\naccDescr {x} axis A\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void ReadsTheAxesAndCurves()
	{
		var document = Parse("radar-beta\n  axis s[\"Speed\"], p\n  curve a[\"A \\\"1\\\"\"]{1, 2.5}\n  curve b{\n    p: 4,\n    s 3\n  }\n");

		document.Axes.Select(a => (a.Name, a.Label)).Should().Equal([("s", "Speed"), ("p", null)]);
		document.Curves.Select(c => (c.Name, c.Label)).Should().Equal([("a", "A \"1\""), ("b", null)]);
		document.Curves[0].Entries.Select(e => (e.Axis, e.Value)).Should().Equal([(null, 1), (null, 2.5)]);
		document.Curves[1].Entries.Select(e => (e.Axis, e.Value)).Should().Equal([("p", 4), ("s", 3)]);
		RadarDb.Values(document, document.Curves[1]).Should().Equal([3, 4]);
	}

	[VerifyTest]
	public void InternsEachName()
	{
		var document = Parse("radar-beta\naxis A\ncurve c{A 1}\n");

		ReferenceEquals(document.Axes[0].Name, document.Curves[0].Entries[0].Axis).Should().BeTrue();
	}

	[VerifyTest]
	public void KeepsTheLastOfEachOptionAndTitle()
	{
		var document = Parse("radar-beta\ntitle a\nticks 3, max 5\nticks 4\nshowLegend true\nshowLegend false\ngraticule circle\ngraticule polygon\ntitle  b  c\n");

		document.DiagramTitle.Should().Be("b c");
		document.Ticks.Should().Be(4);
		document.Max.Should().Be(5);
		document.Min.Should().NotHaveValue();
		document.ShowLegend.Should().Be(false);
		document.Graticule.Should().Be(RadarGraticule.Polygon);
	}

	[VerifyTest]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("radar-beta\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\naxis A\n");

		document.AccessibilityTitle.Should().Be("a title");
		document.AccessibilityDescription.Should().Be("one\ntwo lines");
	}

	[VerifyTest]
	public void AParseErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("radar-beta\n  axis my-axis my-axis2\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed:  Parse error on line 2, column 16: Expecting token of type 'EOF' but found `my-axis2`.");
	}

	[VerifyTest]
	public void RefusesAMissingEntryAsDbDoes()
	{
		Mermaid.Default.TryParse("radar-beta\naxis A, B[\"Bee\"]\ncurve c{A 1}\n", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Missing entry for axis Bee");
	}

	private static RadarDocument Parse(string source) => (RadarDocument)Mermaid.Default.Parse(source);
}
