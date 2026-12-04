using AwesomeAssertions;
using SplashTheMusical.Diagrams.Radar;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The grammar of <c>radar.langium</c> and the checks of <c>db.ts</c> at mermaid 12.3.0.</summary>
public class RadarParserTests
{
	[Test]
	[Arguments("radar-beta")]
	[Arguments("radar-beta:\n")]
	[Arguments("radar-beta :\n")]
	[Arguments("radar-beta %% a comment\naxis A\n")]
	[Arguments("radar-beta\naxis A, B\ncurve c{1, 2}\n")]
	[Arguments("radar-beta\naxis A curve c{1}\n")]
	[Arguments("radar-beta\ncurve c{1}\naxis A\n")]
	[Arguments("radar-beta\ncurve a{1}, b{2}\n")]
	[Arguments("radar-beta\naxis A,B\ncurve c{\n  B: 2,\n  A 1\n}\n")]
	[Arguments("radar-beta\naxis a[\"x\"], b['y'] , c [ \"z\" ]\n")]
	[Arguments("radar-beta\nticks 5, max 10, min 0.5\nshowLegend false\ngraticule polygon\n")]
	[Arguments("radar-beta\naxis maxi, axis-2, Title, truth, _x\n")]
	[Arguments("radar-beta\naxis A\ncurve c{A 1, Z 2}\n")]
	[Arguments("radar-beta\r\n  title x\r\n  axis A\r\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("radar-betas\n")]
	[Arguments("radar-beta\naxis\n")]
	[Arguments("radar-beta\naxis max\n")]
	[Arguments("radar-beta\naxis true\n")]
	[Arguments("radar-beta\naxis circles\n")]
	[Arguments("radar-beta\naxis titled\n")]
	[Arguments("radar-beta\naxis 1a\n")]
	[Arguments("radar-beta\naxis a-\n")]
	[Arguments("radar-beta\naxis a b\n")]
	[Arguments("radar-beta\naxis a,\n")]
	[Arguments("radar-beta\ncurve c\n")]
	[Arguments("radar-beta\ncurve c{}\n")]
	[Arguments("radar-beta\ncurve c{1\n, 2}\n")]
	[Arguments("radar-beta\naxis A, B\ncurve c{1, A 2}\n")]
	[Arguments("radar-beta\naxis A, B\ncurve c{A 1 B 2}\n")]
	[Arguments("radar-beta\naxis A\ncurve c{B 1}\n")]
	[Arguments("radar-beta\ncurve c{A 1}\n")]
	[Arguments("radar-beta\nticks -1\n")]
	[Arguments("radar-beta\nmax 1.\n")]
	[Arguments("radar-beta\nshowLegend yes\n")]
	[Arguments("radar-beta\ngraticule square\n")]
	[Arguments("radar-beta\naccDescr {x} axis A\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void ReadsTheAxesAndCurves()
	{
		var document = Parse("radar-beta\n  axis s[\"Speed\"], p\n  curve a[\"A \\\"1\\\"\"]{1, 2.5}\n  curve b{\n    p: 4,\n    s 3\n  }\n");

		document.Axes.Select(a => (a.Name, a.Label)).Should().Equal(("s", "Speed"), ("p", null));
		document.Curves.Select(c => (c.Name, c.Label)).Should().Equal(("a", "A \"1\""), ("b", null));
		document.Curves[0].Entries.Select(e => (e.Axis, e.Value)).Should().Equal((null, 1), (null, 2.5));
		document.Curves[1].Entries.Select(e => (e.Axis, e.Value)).Should().Equal(("p", 4), ("s", 3));
		RadarDb.Values(document, document.Curves[1]).Should().Equal(3, 4);
	}

	[Test]
	public void InternsEachName()
	{
		var document = Parse("radar-beta\naxis A\ncurve c{A 1}\n");

		Verify(() => ReferenceEquals(document.Axes[0].Name, document.Curves[0].Entries[0].Axis));
	}

	[Test]
	public void KeepsTheLastOfEachOptionAndTitle()
	{
		var document = Parse("radar-beta\ntitle a\nticks 3, max 5\nticks 4\nshowLegend true\nshowLegend false\ngraticule circle\ngraticule polygon\ntitle  b  c\n");

		Verify(() => document.DiagramTitle == "b c");
		Verify(() => document.Ticks == 4);
		Verify(() => document.Max == 5);
		Verify(() => document.Min == null);
		Verify(() => document.ShowLegend == false);
		Verify(() => document.Graticule == RadarGraticule.Polygon);
	}

	[Test]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("radar-beta\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\naxis A\n");

		Verify(() => document.AccessibilityTitle == "a title");
		Verify(() => document.AccessibilityDescription == "one\ntwo lines");
	}

	[Test]
	public void AParseErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("radar-beta\n  axis my-axis my-axis2\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Parsing failed:  Parse error on line 2, column 16: Expecting token of type 'EOF' but found `my-axis2`.");
	}

	[Test]
	public void RefusesAMissingEntryAsDbDoes()
	{
		Mermaid.Default.TryParse("radar-beta\naxis A, B[\"Bee\"]\ncurve c{A 1}\n", out _, out var diagnostics);

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "Missing entry for axis Bee");
	}

	private static RadarDocument Parse(string source) => (RadarDocument)Mermaid.Default.Parse(source);
}
