using AwesomeAssertions;
using SplashTheMusical.Diagrams.Quadrant;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="QuadrantParser"/> and <see cref="QuadrantDb"/>. The sources of the acceptance tests went through the
/// oracle's mermaid.js 12.3.0, which accepted and refused them as the tests say.
/// </summary>
public class QuadrantParserTests
{
	[Test]
	public void ReadsEveryStatement()
	{
		var document = Parse("""
			quadrantChart
			  accTitle: Campaigns
			  accDescr: Reach and engagement
			  title Reach and engagement of campaigns
			  x-axis Low Reach --> High Reach
			  y-axis Engagement -->
			  quadrant-1 We should expand
			  quadrant-4 "May be: improved"
			  Campaign A: [0.3, 0.6]
			  Campaign B:::class1: [0.45, 0.23] radius: 10, color : #ff0000
			  classDef class1 stroke-color: #310085, stroke-width: 10px
			""");

		document.DiagramType.Should().Be("quadrantChart");
		(document.AccessibilityTitle, document.AccessibilityDescription, document.DiagramTitle)
			.Should().Be(("Campaigns", "Reach and engagement", "Reach and engagement of campaigns"));
		var x = (QuadrantAxis)document.Statements[0];
		(x.Axis, x.Start, x.Arrow, x.End).Should().Be((QuadrantAxisKind.X, "Low Reach", true, "High Reach"));
		var y = (QuadrantAxis)document.Statements[1];
		(y.Axis, y.Start, y.Arrow, y.End).Should().Be((QuadrantAxisKind.Y, "Engagement", true, (string?)null));
		document.Statements.Skip(2).Take(2).Cast<QuadrantLabel>().Select(l => (l.Quadrant, l.Text))
			.Should().Equal((1, "We should expand"), (4, "May be: improved"));
		var a = (QuadrantPoint)document.Statements[4];
		(a.Text, a.ClassName, a.X, a.Y, a.Styles.Count).Should().Be(("Campaign A", (string?)null, "0.3", "0.6", 0));
		var b = (QuadrantPoint)document.Statements[5];
		(b.Text, b.ClassName, b.X, b.Y).Should().Be(("Campaign B", "class1", "0.45", "0.23"));
		b.Styles.Should().Equal("radius: 10", "color : #ff0000");
		var classDef = (QuadrantClassDef)document.Statements[6];
		classDef.Name.Should().Be("class1");
		classDef.Styles.Should().Equal("stroke-color: #310085", "stroke-width: 10px");
	}

	[Test]
	[Arguments("quadrantChart\n  x-axis my title here\n", false)]
	[Arguments("quadrantChart\n  Point A: [0,0.3]\n", false)]
	[Arguments("quadrantChart\n  Point A: [0,5, 0.3]\n", true)]
	[Arguments("quadrantChart\n  quadrant-1 a --> b\n", false)]
	[Arguments("quadrantChart\n  Point A: [0.1, 0.2] radius: 1.5\n", false)]
	[Arguments("quadrantChart\n  Point A: [0.1, 0.2] radius: abc\n", false)]
	[Arguments("quadrantChart\n  x-axis a b%%c\n  y-axis d\n", true)]
	[Arguments("quadrantChart\n  x-axis \"\" --> b\n", false)]
	[Arguments("quadrantChart\n  title\n  quadrant-1 a\n", true)]
	[Arguments("quadrantChart\n  accDescr {\n  multi\n  line\n  }\n  quadrant-1 a\n", true)]
	[Arguments("quadrantChart\n  classDef  c1 radius: 10\n", false)]
	[Arguments("quadrantChart\n  Point A: [1.0, 0.2]\n", false)]
	[Arguments("quadrantChart\n  Campaign (A): [0.1, 0.2]\n", false)]
	[Arguments("quadrantChart\n  \"Campaign\" A: [0.1, 0.2]\n", true)]
	[Arguments("quadrantChart\n  x-axis \"\" -->\n", false)]
	[Arguments("quadrantChart\n  Point A: [0.1, 0.2]\t\n", false)]
	[Arguments("quadrantChart\n  Point A:::x: [0.1, 0.2] radius: 10, color: 0f0\n", true)]
	[Arguments("quadrantChart\n  quadrantChart\n", false)]
	[Arguments("quadrantChart; title x; quadrant-1 y\n", true)]
	[Arguments("quadrantChart\n  x-AXIS a\n  QUADRANT-2 b\n  TITLE c\n", true)]
	[Arguments("quadrantChart\n  accTitle:\n  quadrant-1 a\n", true)]
	[Arguments("quadrantChart\n  Point a \n: [0.1, 0.2]\n", true)]
	[Arguments("quadrantChart\n  Point a\n: [0.1, 0.2]\n", false)]
	[Arguments("quadrantChart\n  quadrant-3 a #35; b\n  quadrant-4 \"x\ny\"\n", true)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().Be(accepted);

	[Test]
	[Arguments("quadrantChart\n  Point A: [0.1, 0.2] radius: abc\n", "value for radius abc is invalid, please use a valid number")]
	[Arguments("quadrantChart\n  Point A: [0.1, 0.2]\t\n", "style named  is not supported.")]
	[Arguments("quadrantChart\n  classDef c fill: #f00\n", "style named fill is not supported.")]
	[Arguments("quadrantChart\n  classDef c radius\n", "value for radius undefined is invalid, please use a valid number")]
	[Arguments("quadrantChart\n  P: [0, 1] stroke-width: 3\n", "value for stroke-width 3 is invalid, please use a valid number of pixels (eg. 10px)")]
	public void RefusesAStyleWithTheMessageOfParseStyles(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		diagnostics[0].Message.Should().Be(message);
	}

	[Test]
	public void DropsTheCharacterBeforeACommentAsTheCommentRuleDoes()
	{
		var db = QuadrantDb.From(Parse("quadrantChart\n  x-axis a b%%c\n  y-axis d\n"));

		(db.XAxisLeft, db.XAxisRight, db.YAxisBottom).Should().Be(("a", "", "d"));
	}

	[Test]
	public void ReadsATitleAndAnEmptyAccessibilityTitleToTheEndOfTheLine()
	{
		Parse("quadrantChart; title x; quadrant-1 y\n").DiagramTitle.Should().Be("x; quadrant-1 y");
		var document = Parse("quadrantChart\n  accTitle:\n  quadrant-1 a\n");

		document.AccessibilityTitle.Should().Be("quadrant-1 a");
		document.Statements.Should().BeEmpty();
	}

	[Test]
	public void ReadsAnyCharacterButALineEndAsThePointOfAPosition()
	{
		var point = (QuadrantPoint)Parse("quadrantChart\n  Point A: [0,5, 0.3]\n").Statements[0];

		(point.X, point.Y).Should().Be(("0,5", "0.3"));
	}

	[Test]
	public void JoinsAQuotedTextWithTheTextAfterIt()
	{
		var point = (QuadrantPoint)Parse("quadrantChart\n  \"Campaign\" A: [0.1, 0.2]\n").Statements[0];

		point.Text.Should().Be("Campaign A");
	}

	[Test]
	public void KeepsEntityCodesAsWritten()
	{
		var label = (QuadrantLabel)Parse("quadrantChart\n  quadrant-3 \"a #35; b\"\n").Statements[0];

		label.Text.Should().Be("a #35; b");
	}

	[Test]
	public void RunsTheStatementsAsTheDbDoes()
	{
		var db = QuadrantDb.From(Parse("""
			quadrantChart
			  x-axis a --> b
			  x-axis c
			  y-axis d -->
			  quadrant-2 one
			  quadrant-2 two
			  P: [0.1, 0.2] radius: 7
			  Q:::k: [1, 0]
			  classDef k color: #abc
			  classDef k stroke-width: 2px
			"""));

		(db.XAxisLeft, db.XAxisRight, db.YAxisBottom, db.YAxisTop).Should().Be(("c", "b", "d ⟶", ""));
		db.Quadrants.Should().Equal("", "two", "", "");
		db.Points.Select(p => (p.Text, p.ClassName, p.X, p.Y)).Should().Equal(("Q", "k", "1", "0"), ("P", "", "0.1", "0.2"));
		db.Points[1].Styles.Radius.Should().Be(7);
		db.Classes["k"].Should().Be(new QuadrantStyles(StrokeWidth: "2px"));
	}

	private static QuadrantDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (QuadrantDocument)document!;
	}
}
