using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Tests.Diagrams;

public class CynefinWriterTests
{
	[VerifyTest]
	public void WritesOneStatementPerLine()
	{
		var document = new CynefinBuilder("Strategy")
			.Domain(CynefinDomain.Complex, "Market research", "Experiments")
			.Domain(CynefinDomain.Clear)
			.Transition(CynefinDomain.Complex, CynefinDomain.Clear, "Codified")
			.Transition(CynefinDomain.Chaotic, CynefinDomain.Confusion)
			.Build();
		document.AccessibilityTitle = "a title";
		document.AccessibilityDescription = "one\ntwo";

		Mermaid.Default.Write(document).Should().Be("""
			cynefin-beta
			    title Strategy
			    accTitle: a title
			    accDescr {
			one
			two
			    }
			    complex
			        "Market research"
			        "Experiments"
			    clear
			    complex --> clear : "Codified"
			    chaotic --> confusion

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void WritesAnEmptyTitleAndAnEmptyLabel()
	{
		var document = new CynefinBuilder("").Transition(CynefinDomain.Clear, CynefinDomain.Chaotic, "").Build();

		var text = Mermaid.Default.Write(document);

		text.Should().Be("cynefin-beta\n    title\n    clear --> chaotic : \"\"\n");
		var read = (CynefinDocument)Mermaid.Default.Parse(text);
		read.DiagramTitle.Should().Be("");
		read.Transitions[0].Label.Should().Be("");
	}

	[VerifyTest]
	[Row("a \"quoted\" \\ label")]
	[Row("two\nlines\r\nand\rmore")]
	[Row("style: #a; classDef x:#b;")]
	[Row("<br> #35; &amp; %% {}")]
	[Row("complex --> clear")]
	[Row("")]
	public void EscapesALabelSoItReadsBack(string label)
	{
		var text = Mermaid.Default.Write(new CynefinBuilder().Domain(CynefinDomain.Chaotic, label).Transition(CynefinDomain.Clear, CynefinDomain.Chaotic, label).Build());

		var read = (CynefinDocument)Mermaid.Default.Parse(text);
		read.Domains.Single().Items.Single().Should().Be(label);
		read.Transitions.Single().Label.Should().Be(label);
	}

	[VerifyTest]
	[Row("a %% b")]
	[Row(" a")]
	[Row("a  b")]
	public void RefusesATitleThatDoesNotReadBack(string title) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new CynefinBuilder(title).Build()));

	[VerifyTest]
	public void RefusesAnAccessibilityBlockWithABrace()
	{
		var document = new CynefinDocument { AccessibilityDescription = "one\n}two" };

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[VerifyTest]
	public void RefusesADomainOutsideTheFive() =>
		Throws<ArgumentOutOfRangeException>(() => Mermaid.Default.Write(new CynefinBuilder().Domain((CynefinDomain)9).Build()));
}
