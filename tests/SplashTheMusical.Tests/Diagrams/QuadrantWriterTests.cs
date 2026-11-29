using AwesomeAssertions;
using SplashTheMusical.Diagrams.Quadrant;

namespace SplashTheMusical.Tests.Diagrams;

public class QuadrantWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new QuadrantBuilder("Reach and engagement")
			.XAxis("Low Reach", "High Reach")
			.YAxis("Engagement")
			.Quadrant(1, "We should expand")
			.Point("Campaign A", 0.3, 0.6)
			.Point("Campaign B", "class1", 0.45, 1, "radius: 12", "color: #ff3300")
			.Build();
		document.AccessibilityTitle = "Campaigns";
		document.AccessibilityDescription = "One\nTwo";
		document.Statements.Add(new QuadrantAxis(QuadrantAxisKind.Y, "Engagement") { Arrow = true });
		document.Statements.Add(new QuadrantClassDef("class1", ["stroke-width: 10px"]));

		Mermaid.Default.Write(document).Should().Be("""
			quadrantChart
			    accTitle: Campaigns
			    accDescr {
			One
			Two
			}
			    title Reach and engagement
			    x-axis Low Reach --> High Reach
			    y-axis Engagement
			    quadrant-1 We should expand
			    Campaign A: [0.3, 0.6]
			    Campaign B:::class1: [0.45, 1] radius: 12, color: #ff3300
			    y-axis Engagement -->
			    classDef class1 stroke-width: 10px

			""".Replace("\r", "", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("my title", "\"my title\"")]
	[Arguments("May be: improved", "\"May be: improved\"")]
	[Arguments("-a", "\"-a\"")]
	[Arguments("a --> b", "\"a --> b\"")]
	[Arguments("x-axis", "\"x-axis\"")]
	[Arguments("a #35; b", "\"a #35; b\"")]
	[Arguments("a\nb", "\"a\nb\"")]
	[Arguments("", "\" \"")]
	[Arguments("Café x1 & 日本語", "Café x1 & 日本語")]
	public void QuotesTextTheLexerWouldReadOtherwise(string text, string written)
	{
		var document = new QuadrantDocument { Statements = [new QuadrantLabel(2, text)] };

		Mermaid.Default.Write(document).Should().Be($"quadrantChart\n    quadrant-2 {written}\n");
		Mermaid.Default.TryParse(Mermaid.Default.Write(document), out var parsed, out _).Should().BeTrue();
		((QuadrantLabel)((QuadrantDocument)parsed!).Statements[0]).Text.Should().Be(text);
	}

	[Test]
	public void RefusesWhatCannotBeReadBack()
	{
		QuadrantDocument[] documents =
		[
			new() { Statements = [new QuadrantLabel(1, "say \"hi\"")] },
			new() { Statements = [new QuadrantLabel(1, " padded")] },
			new() { Statements = [new QuadrantLabel(5, "a")] },
			new() { Statements = [new QuadrantPoint("a", "0.5", "2")] },
			new() { Statements = [new QuadrantPoint("a", "0.5", "0.5") { ClassName = "a-b" }] },
			new() { Statements = [new QuadrantPoint("a", "0.5", "0.5") { Styles = ["fill: #fff"] }] },
			new() { Statements = [new QuadrantPoint("a", "0.5", "0.5") { Styles = ["radius: 1.5"] }] },
			new() { Statements = [new QuadrantClassDef("c", [])] },
			new() { Statements = [new QuadrantClassDef("c d", ["radius: 1"])] },
			new() { Statements = [new QuadrantAxis(QuadrantAxisKind.X, "a") { End = "b" }] },
			new() { DiagramTitle = "two\nlines" },
			new() { AccessibilityTitle = "" },
			new() { AccessibilityDescription = "a\n}" },
			new() { DiagramTitle = "%%{init: {}}%%" },
		];

		foreach (var document in documents)
		{
			var write = () => Mermaid.Default.Write(document);
			write.Should().Throw<ArgumentException>();
		}
	}

	[Test]
	public void BuildsPositionsInTheirShortestForm()
	{
		var document = new QuadrantBuilder().Point("a", 0, 1).Point("b", 0.125, 0.5).Build();

		document.Statements.Cast<QuadrantPoint>().Select(p => (p.X, p.Y)).Should().Equal(("0", "1"), ("0.125", "0.5"));
		var outside = () => new QuadrantBuilder().Point("a", 1.5, 0);
		outside.Should().Throw<ArgumentOutOfRangeException>();
	}
}
