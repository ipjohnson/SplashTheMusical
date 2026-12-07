using AwesomeAssertions;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class IshikawaWriterTests
{
	[Test]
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

	[Test]
	public void WritesTheKeywordAloneForADocumentWithoutARoot()
	{
		Mermaid.Default.Write(new IshikawaDocument()).Should().Be("ishikawa-beta\n");
	}

	[Test]
	public void TheBuilderRefusesToGoAboveTheEffect()
	{
		var builder = new IshikawaBuilder("Effect");

		builder.Invoking(b => b.Up()).Should().Throw<InvalidOperationException>();
	}

	[Test]
	[Arguments("Effect", "#quot;x#quot; &amp; <br> [a] (b) {c}")]
	[Arguments("Effect", "a %% b")]
	[Arguments("Effect", "x ishikawa")]
	[Arguments("Effect", "ishikawas")]
	[Arguments("Effect", "Ishikawa_x")]
	[Arguments("Effect", "-beta")]
	[Arguments("Effect", "100% sure")]
	public void WritesTextThatReadsBackAsItself(string effect, string cause)
	{
		var document = new IshikawaBuilder(effect).Leaf(cause).Build();

		var text = Mermaid.Default.Write(document);
		Mermaid.Default.TryParse(text, out var parsed, out _).Should().BeTrue();
		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines(document));
	}

	[Test]
	[Arguments("")]
	[Arguments(" a")]
	[Arguments("a ")]
	[Arguments("a\nb")]
	[Arguments("a\rb")]
	[Arguments("%%x")]
	[Arguments("%%{init: {}}%%")]
	[Arguments("ishikawa")]
	[Arguments("Ishikawa-x")]
	[Arguments("ishikawa-beta")]
	[Arguments("<a href=\"x\">y</a>")]
	public void RefusesTextThatDoesNotReadBack(string text)
	{
		var document = new IshikawaBuilder("Effect").Leaf(text).Build();

		document.Invoking(d => Mermaid.Default.Write(d)).Should().Throw<ArgumentException>();
	}

	[Test]
	public void RefusesAccessibilityText()
	{
		var document = new IshikawaBuilder("Effect").Build();
		document.AccessibilityTitle = "title";

		document.Invoking(d => Mermaid.Default.Write(d)).Should().Throw<ArgumentException>();
	}

	[Test]
	public void RefusesANodeThatIsInTheTreeTwice()
	{
		var document = new IshikawaBuilder("Effect").Leaf("a").Build();
		document.Root!.Children.Add(document.Root.Children[0]);

		document.Invoking(d => Mermaid.Default.Write(d)).Should().Throw<ArgumentException>();
	}
}
