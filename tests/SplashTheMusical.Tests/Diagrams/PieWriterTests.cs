using SplashTheMusical.Diagrams.Pie;

namespace SplashTheMusical.Tests.Diagrams;

public class PieWriterTests
{
	[VerifyTest]
	public void WritesOneStatementPerLine()
	{
		var document = new PieDocument
		{
			ShowData = true,
			DiagramTitle = "Pets",
			AccessibilityTitle = "a title",
			AccessibilityDescription = "one\ntwo",
			Sections = [new PieSection("Dogs", 386), new PieSection("Cats", 85.5)],
		};

		Mermaid.Default.Write(document).Should().Be("""
			pie showData
			    title Pets
			    accTitle: a title
			    accDescr {
			one
			two
			    }
			    "Dogs" : 386
			    "Cats" : 85.5

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new PieDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("pie\n    title\n");
		((PieDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).DiagramTitle.Should().Be("");
	}

	[VerifyTest]
	[Row("a \"quoted\" \\ label")]
	[Row("two\nlines\r\nand\rmore")]
	[Row("style: #a; classDef x:#b;")]
	[Row("<br> #35; &amp; %% {}")]
	[Row("")]
	public void EscapesALabelSoItReadsBack(string label)
	{
		var text = Mermaid.Default.Write(new PieBuilder().Section(label, 1).Build());

		((PieDocument)Mermaid.Default.Parse(text)).Sections.Single().Label.Should().Be(label);
	}

	[VerifyTest]
	[Row(0.1, "0.1")]
	[Row(42, "42")]
	[Row(1.5e25, "15000000000000000000000000")]
	[Row(2.5e-7, "0.00000025")]
	[Row(-0.0, "-0")]
	[Row(double.MaxValue, "179769313486231570000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000")]
	[Row(double.Epsilon, "0.000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000005")]
	public void WritesAValueInFullSoItReadsBack(double value, string written)
	{
		var text = Mermaid.Default.Write(new PieBuilder().Section("a", value).Build());

		text.Should().Be($"pie\n    \"a\" : {written}\n");
		var read = ((PieDocument)Mermaid.Default.Parse(text)).Sections.Single().Value;
		read.Should().Be(value);
		double.IsNegative(read).Should().Be(double.IsNegative(value));
	}

	[VerifyTest]
	public void WritesInfinityAsANumberThatReadsAsInfinity()
	{
		var text = Mermaid.Default.Write(new PieBuilder().Section("a", double.PositiveInfinity).Build());

		text.Should().Be($"pie\n    \"a\" : 1{new string('0', 309)}\n");
		double.IsPositiveInfinity(((PieDocument)Mermaid.Default.Parse(text)).Sections.Single().Value).Should().BeTrue();
	}

	[VerifyTest]
	[Row(-1.0)]
	[Row(double.NaN)]
	[Row(double.NegativeInfinity)]
	public void RefusesAValueMermaidRefuses(double value) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PieBuilder().Section("a", value).Build()));

	[VerifyTest]
	[Row("two\nlines")]
	[Row("a %% comment")]
	[Row(" padded")]
	[Row("double  space")]
	[Row("ﬂ°placeholder¶ß")]
	public void RefusesATitleThatDoesNotReadBack(string title) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PieBuilder(title).Build()));

	[VerifyTest]
	public void RefusesAnAccessibilityTextThatDoesNotReadBack()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PieDocument { AccessibilityTitle = "a\nb" }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PieDocument { AccessibilityDescription = "a\n}b" }));
	}

	[VerifyTest]
	public void TheBuilderBuildsTheCommonCase()
	{
		var document = new PieBuilder("Pets").Section("Dogs", 386).Section("Cats", 85).ShowData().Build();

		Mermaid.Default.Write(document).Should().Be("pie showData\n    title Pets\n    \"Dogs\" : 386\n    \"Cats\" : 85\n");
	}
}
