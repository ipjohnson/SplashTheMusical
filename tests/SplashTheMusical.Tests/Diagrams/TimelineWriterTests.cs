using AwesomeAssertions;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Tests.Diagrams;

public class TimelineWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new TimelineBuilder("History of Social Media Platform")
			.Direction(TimelineDirection.TopDown)
			.Period("2001")
			.Section("Early")
			.Period("2002", "LinkedIn")
			.Period("2004", "Facebook", "Google")
			.Build();
		document.AccessibilityTitle = "Platforms";
		document.AccessibilityDescription = "One\nTwo";

		Mermaid.Default.Write(document).Should().Be("""
			timeline TD
			    accTitle: Platforms
			    accDescr {
			One
			Two
			    }
			    title History of Social Media Platform
			    2001
			    section Early
			        2002: LinkedIn
			        2004: Facebook: Google

			""".Replace("\r", "", StringComparison.Ordinal));
	}

	[Test]
	public void WritesTheSpacesOfTheSourceBack()
	{
		const string Source = "timeline\n    title History\n    2002 : LinkedIn\n    2004 : Facebook : Google\n    2005 :  spaced  \n";
		Mermaid.Default.TryParse(Source, out var document, out _).Should().BeTrue();

		Mermaid.Default.Write(document!).Should().Be(Source);
	}

	[Test]
	[Arguments("a:b")]
	[Arguments("a#b")]
	[Arguments(" a")]
	[Arguments("a\nb")]
	[Arguments("section x")]
	[Arguments("%% a")]
	[Arguments("")]
	public void RefusesAPeriodThatReadsAsSomethingElse(string text)
	{
		var document = new TimelineBuilder().Period(text, "e").Build();

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void RefusesAKeywordPeriodThatTakesTheNextLine()
	{
		var document = new TimelineBuilder().Period("title").Period("2002").Build();

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>().WithMessage("*title*");
	}

	[Test]
	[Arguments("x:")]
	[Arguments("a: b")]
	[Arguments("a\nb")]
	[Arguments("")]
	public void RefusesAnEventThatReadsAsSomethingElse(string text)
	{
		var document = new TimelineBuilder().Period("2002", text).Build();

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void WritesAnEventThatEndsInAColonBeforeAnother()
	{
		var document = new TimelineBuilder().Period("2002", "x:", "y").Build();

		var written = Mermaid.Default.Write(document);

		written.Should().Be("timeline\n    2002: x:: y\n");
	}

	[Test]
	[Arguments("a:b")]
	[Arguments("")]
	public void RefusesASectionThatReadsAsSomethingElse(string text)
	{
		var document = new TimelineBuilder().Section(text).Build();

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void RefusesATitleWithALineBreak()
	{
		var document = new TimelineBuilder("a\nb").Build();

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}
}
