using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Diagrams.Info;

namespace SplashTheMusical.Tests.Diagrams;

public class InfoModuleTests
{
	[VerifyTest]
	[Row("info")]
	[Row("info showInfo")]
	[Row("\n\ninfo\n\nshowInfo\n\n")]
	[Row("info %% a comment\n")]
	[Row("info%% a comment")]
	[Row("info\r\n  showInfo\r\n")]
	[Row("info\n%%{init: {\"theme\": \"dark\"}}%%\nshowInfo")]
	[Row("info\ntitle\n")]
	[Row("info\n---\n---\n---\nshowInfo\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("infos")]
	[Row("info showInfo info")]
	[Row("info\naccTitle a title")]
	[Row("info title a\naccTitle b")]
	[Row("info\naccDescr {\n not closed\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void ALexerErrorReadsAsMermaidsError()
	{
		Mermaid.Default.TryParse("info unsupported", out _, out var diagnostics);

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("Parsing failed: Lexer error on line 1, column 6: unexpected character: ->u<- at offset: 5, skipped 11 characters.");
	}

	[VerifyTest]
	public void ReadsTheTitleAndAccessibilityStatements()
	{
		var document = (InfoDocument)Mermaid.Default.Parse("info\ntitle   The   title\naccTitle : Short\naccDescr {\n  line one\n\n  line two\n}\n");

		document.DiagramTitle.Should().Be("The title");
		document.AccessibilityTitle.Should().Be("Short");
		document.AccessibilityDescription.Should().Be("line one\nline two");
	}

	[VerifyTest]
	public void AWrittenDocumentParsesBackTheSame()
	{
		const string Source = "---\ntitle: Front\nconfig:\n  theme: dark\n---\n%%{init: {\"fontFamily\": \"courier\"}}%%\ninfo showInfo\ntitle Body\naccTitle: A\naccDescr {\nB\nC\n}\n";
		var document = (InfoDocument)Mermaid.Default.Parse(Source);

		var written = Mermaid.Default.Write(document);
		var again = (InfoDocument)Mermaid.Default.Parse(written);

		SequenceAssert.Equal(DocumentDump.Lines(again), DocumentDump.Lines(document).ToArray());
		written.Should().EndWith("info\nshowInfo\ntitle Body\naccTitle: A\naccDescr {\nB\nC\n}\n");
	}

	[VerifyTest]
	public void TheFrontMatterAndDirectivesAreTheDocuments()
	{
		var document = Mermaid.Default.Parse("---\ntitle: T\n---\n%%{wrap}%%\ninfo");

		document.Title.Should().Be("T");
		document.Directives.Should().HaveCount(1);
		document.Directives[0].Type.Should().Be("wrap");
	}
}
