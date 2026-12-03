using AwesomeAssertions;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class SankeyWriterTests
{
	[Test]
	public void WritesOneRecordPerLinkAndQuotesOnlyTheTextsThatNeedIt()
	{
		var document = new SankeyBuilder()
			.Link("Agricultural 'waste'", "Bio-conversion", 124.729)
			.Link("Bio-conversion", "Losses, \"heat\"", 26.862)
			.Link("", "two\nlines", -0.0)
			.Link("\"", "a", double.NaN)
			.Link("b", "c", 1e21)
			.Build();
		document.Beta = true;

		var text = new Mermaid().Write(document);

		text.Should().Be(
			"sankey-beta\n"
			+ "Agricultural 'waste',Bio-conversion,124.729\n"
			+ "Bio-conversion,\"Losses, \"\"heat\"\"\",26.862\n"
			+ " ,\"two\nlines\",-0\n"
			+ "\"\"\"\",a,NaN\n"
			+ "b,c,1e+21\n");
		RoundTripPropertyTests.AssertRoundTrips(document);
	}

	[Test]
	[Arguments(0.1)]
	[Arguments(-2.5e-12)]
	[Arguments(123456789012.5)]
	[Arguments(double.PositiveInfinity)]
	[Arguments(double.NegativeInfinity)]
	[Arguments(5e-324)]
	[Arguments(double.MaxValue)]
	public void WritesAValueThatReadsBackAsItself(double value) =>
		RoundTripPropertyTests.AssertRoundTrips(new SankeyBuilder().Link("a", "b", value).Build());

	[Test]
	public void RefusesADocumentNoTextReadsBack()
	{
		SankeyDocument[] documents =
		[
			new SankeyDocument(),
			new SankeyBuilder().Link(" a", "b", 1).Build(),
			new SankeyBuilder().Link("a", "b\n", 1).Build(),
			new SankeyBuilder().Link("a\n\nb", "c", 1).Build(),
			new SankeyBuilder().Link("a\tb", "c", 1).Build(),
			new SankeyBuilder().Link("Café", "c", 1).Build(),
			new SankeyBuilder().Link("a\r\nb", "c", 1).Build(),
			new SankeyBuilder().Link("a#amp;b", "c", 1).Build(),
			new SankeyBuilder().Link("a\n%% comment", "c", 1).Build(),
			new SankeyDocument { AccessibilityTitle = "title", Links = [new SankeyLink("a", "b", 1)] },
			new SankeyDocument { AccessibilityDescription = "description", Links = [new SankeyLink("a", "b", 1)] },
		];

		foreach (var document in documents)
		{
			var write = () => new Mermaid().Write(document);
			write.Should().Throw<ArgumentException>();
		}
	}
}
