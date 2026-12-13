using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class IshikawaWriterTests
{
	[VerifyTest]
	public void WritesOneLinePerNodeIndentedByDepth()
	{
		var document = new IshikawaBuilder("Blurry Photo")
			.Cause("Process")
				.Leaf("Out of focus")
				.Cause("Shutter")
					.Leaf("Too slow")
				.Up()
			.Up()
			.Leaf("User")
			.Build();

		Mermaid.Default.Write(document).Should().Be("""
			ishikawa-beta
			  Blurry Photo
			  Process
			    Out of focus
			    Shutter
			      Too slow
			  User

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void WritesTheKeywordAloneForADocumentWithoutARoot()
	{
		Mermaid.Default.Write(new IshikawaDocument()).Should().Be("ishikawa-beta\n");
	}

	[VerifyTest]
	public void TheBuilderRefusesToGoAboveTheEffect()
	{
		var builder = new IshikawaBuilder("Effect");

		Throws<InvalidOperationException>(() => builder.Up());
	}

	[VerifyTest]
	[Row("Effect", "#quot;x#quot; &amp; <br> [a] (b) {c}")]
	[Row("Effect", "a %% b")]
	[Row("Effect", "x ishikawa")]
	[Row("Effect", "ishikawas")]
	[Row("Effect", "Ishikawa_x")]
	[Row("Effect", "-beta")]
	[Row("Effect", "100% sure")]
	public void WritesTextThatReadsBackAsItself(string effect, string cause)
	{
		var document = new IshikawaBuilder(effect).Leaf(cause).Build();

		var text = Mermaid.Default.Write(document);
		Mermaid.Default.TryParse(text, out var parsed, out _).Should().BeTrue();
		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines(document));
	}

	[VerifyTest]
	[Row("")]
	[Row(" a")]
	[Row("a ")]
	[Row("a\nb")]
	[Row("a\rb")]
	[Row("%%x")]
	[Row("%%{init: {}}%%")]
	[Row("ishikawa")]
	[Row("Ishikawa-x")]
	[Row("ishikawa-beta")]
	[Row("<a href=\"x\">y</a>")]
	public void RefusesTextThatDoesNotReadBack(string text)
	{
		var document = new IshikawaBuilder("Effect").Leaf(text).Build();

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[VerifyTest]
	public void RefusesAccessibilityText()
	{
		var document = new IshikawaBuilder("Effect").Build();
		document.AccessibilityTitle = "title";

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[VerifyTest]
	public void RefusesANodeThatIsInTheTreeTwice()
	{
		var document = new IshikawaBuilder("Effect").Leaf("a").Build();
		document.Root!.Children.Add(document.Root.Children[0]);

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}
}
