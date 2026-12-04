using AwesomeAssertions;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="TimelineParser"/>. The sources of these tests went through mermaid.js 12.3.0's <c>mermaid.parse</c> and
/// <c>timelineDb.js</c>, which accepted and refused them and kept the text as the tests say.
/// </summary>
public class TimelineParserTests
{
	[Test]
	public void ReadsEveryStatement()
	{
		var document = Parse("""
			timeline TD
			  accTitle: Platforms
			  accDescr: When each platform started
			  title History of Social Media Platform
			  2001
			  section Early
			    2002 : LinkedIn
			    2004 : Facebook
			         : Google
			  section Video
			    2005 : YouTube : Vimeo
			""");

		document.DiagramType.Should().Be("timeline");
		document.Direction.Should().Be(TimelineDirection.TopDown);
		(document.AccessibilityTitle, document.AccessibilityDescription, document.DiagramTitle)
			.Should().Be(("Platforms", "When each platform started", "History of Social Media Platform"));
		document.Periods.Select(p => p.Text).Should().Equal("2001");
		document.Periods[0].Events.Should().BeEmpty();
		document.Sections.Select(s => s.Text).Should().Equal("Early", "Video");
		document.Sections[0].Periods.Select(p => (p.Text, string.Join("|", p.Events))).Should().Equal(("2002 ", "LinkedIn"), ("2004 ", "Facebook|Google"));
		document.Sections[1].Periods.Select(p => (p.Text, string.Join("|", p.Events))).Should().Equal(("2005 ", "YouTube |Vimeo"));
	}

	[Test]
	[Arguments("timeline\n  : a\n", false)]
	[Arguments("timeline\n  2002\n  : a\n", true)]
	[Arguments("timeline\n  2002 :a\n", false)]
	[Arguments("timeline\n  2002 :\n  2003\n", true)]
	[Arguments("timeline\n  title\n  2002\n", true)]
	[Arguments("timeline\n  SECTION s : a\n  2002\n", false)]
	[Arguments("timeline\n  2001\n  Section s : a\n", true)]
	[Arguments("timeline\n  timeline\n", false)]
	[Arguments("timeline\n  timelines\n", true)]
	[Arguments("timeline TDX\n  a\n", true)]
	[Arguments("timeline\n  2002 # c : x\n", true)]
	[Arguments("timeline\n  a%%b\n", true)]
	[Arguments("timeline\n  2002 :%% x\n", true)]
	[Arguments("timeline\n  accDescr {\n a\n", false)]
	[Arguments("timeline\n  accTitle:", false)]
	[Arguments("timeline\n  accTitle:\n  2002\n", true)]
	[Arguments("timeline 2002 : a\n", true)]
	[Arguments("timeline\n  section a:b\n", false)]
	[Arguments("timeline\n  2002 : x:: y\n", true)]
	[Arguments("timeline\n  2002 : x::\n  2003\n", true)]
	[Arguments("timeline\n  2002 : x:\n", false)]
	[Arguments("timeline\n  }%% x\n", true)]
	[Arguments("timeline\n  title\n", true)]
	[Arguments("timeline\n  2002 : a\n  timeline LR\n", false)]
	[Arguments("timeline\n  section x\nsection y : z\n", false)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().Be(accepted);

	[Test]
	public void RefusesAnEventBeforeEveryPeriodWithTheDbsTypeError()
	{
		Mermaid.Default.TryParse("timeline\n  : a\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics[0].Message.Should().Be("Cannot read properties of undefined (reading 'events')");
		(diagnostics[0].Line, diagnostics[0].Column).Should().Be((2, 3));
	}

	[Test]
	[Arguments("timeline\n  a\n", null)]
	[Arguments("timeline lr\n  a\n", TimelineDirection.LeftToRight)]
	[Arguments("timeline\tTD\n  a\n", TimelineDirection.TopDown)]
	public void ReadsTheDirectionOfTheHeader(string source, TimelineDirection? direction) =>
		Parse(source).Direction.Should().Be(direction);

	[Test]
	public void ReadsTimelineAndTextAfterItAsTheHeaderAndAPeriod()
	{
		var document = Parse("timeline TDX\n  a\n");

		document.Direction.Should().BeNull();
		document.Periods.Select(p => p.Text).Should().Equal("TDX", "a");
	}

	[Test]
	public void KeepsTheSpacesTheDbKeeps()
	{
		var period = Parse("timeline\n  2002 : a : b:c : d\n").Periods.Single();

		period.Text.Should().Be("2002 ");
		period.Events.Should().Equal("a ", "b:c ", "d");
		Parse("timeline\n  2002 :  spaced  \n").Periods[0].Events.Should().Equal(" spaced  ");
	}

	[Test]
	public void TakesTheNextLineAfterAKeywordOrAColonAtTheEndOfALine()
	{
		Parse("timeline\n  title\n  2002\n").DiagramTitle.Should().Be("  2002");
		Parse("timeline\n  section\n  2002\n").Sections.Single().Text.Should().Be("  2002");
		Parse("timeline\n  2002 :\n  2003\n").Periods.Single().Events.Should().Equal("  2003");
		Parse("timeline\n  2002 : x::\n  2003\n").Periods.Single().Events.Should().Equal("x:", "  2003");
		Parse("timeline\n  accTitle:\n  2002\n").AccessibilityTitle.Should().Be("2002");
	}

	[Test]
	public void ReadsAKeywordWithNoSpaceOrTextAfterItAsAPeriod()
	{
		Parse("timeline\n  title\n").Periods.Single().Text.Should().Be("title");
		Parse("timeline\n  sections\n").Periods.Single().Text.Should().Be("sections");
		Parse("timeline\n  accTitle x : y\n").Periods.Single().Text.Should().Be("accTitle x ");
	}

	[Test]
	public void AddsAnEventToTheLastPeriodAcrossASection()
	{
		var document = Parse("timeline\n  2001\n  Section s : a\n");

		document.Periods.Single().Events.Should().Equal("a");
		document.Sections.Single().Text.Should().Be("s ");
		document.Sections[0].Periods.Should().BeEmpty();
	}

	[Test]
	public void SkipsCommentsAsTheLexerDoes()
	{
		Parse("timeline\n  2002 # c : x\n").Periods.Single().Events.Should().BeEmpty();
		Parse("timeline\n  2002 : a # b\n").Periods.Single().Events.Should().Equal("a # b");
		Parse("timeline\n  a%%b\n").Periods.Should().BeEmpty();
		Parse("timeline\n  2002 :%% x\n").Periods.Single().Events.Should().BeEmpty();
		Parse("timeline\n  }%% x\n").Periods.Single().Text.Should().Be("}%% x");
	}

	[Test]
	public void KeepsTheLastTitleAndAccessibilityText()
	{
		var document = Parse("timeline\n title a\n title b\n  accDescr: d\n  accTitle : t\n  accDescr {\n a\n b\n }\n");

		(document.DiagramTitle, document.AccessibilityTitle, document.AccessibilityDescription).Should().Be(("b", "t", "a\n b"));
	}

	[Test]
	public void KeepsEntityCodesAsWritten()
	{
		var document = Parse("timeline\n  title #my#title#\n  section #a#bc-123#\n  task1: #ev#ent1# : a #35; b\n");

		document.DiagramTitle.Should().Be("#my#title#");
		document.Sections[0].Text.Should().Be("#a#bc-123#");
		document.Sections[0].Periods[0].Events.Should().Equal("#ev#ent1# ", "a #35; b");
	}

	private static TimelineDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (TimelineDocument)document!;
	}
}
