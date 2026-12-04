using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="TimelineGenerator"/> reaches every header, statement and form of period and event text the parser gives.</summary>
public class TimelineGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		TimelineGenerator.Document.Sample(
			document =>
			{
				_ = Mermaid.Default.Write(document);
				lock (seen)
				{
					Visit(document, seen);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"timeline", "timeline LeftToRight", "timeline TopDown", "title", "accTitle", "accDescr", "accDescr multiline",
			"period before sections", "section", "period in section", "no events", "events", "period space", "event space before",
			"event space after", "entity code", "line break tag",
		];
		expected.Should().BeSubsetOf(seen);
	}

	private static void Visit(TimelineDocument document, HashSet<string> seen)
	{
		_ = seen.Add(document.Direction is { } direction ? $"timeline {direction}" : "timeline");
		if (document.DiagramTitle is not null)
		{
			_ = seen.Add("title");
		}

		if (document.AccessibilityTitle is not null)
		{
			_ = seen.Add("accTitle");
		}

		if (document.AccessibilityDescription is { } description)
		{
			_ = seen.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr multiline" : "accDescr");
		}

		foreach (var period in document.Periods)
		{
			_ = seen.Add("period before sections");
			Visit(period, seen);
		}

		foreach (var section in document.Sections)
		{
			_ = seen.Add("section");
			Text(section.Text, seen);
			foreach (var period in section.Periods)
			{
				_ = seen.Add("period in section");
				Visit(period, seen);
			}
		}
	}

	private static void Visit(TimelinePeriod period, HashSet<string> seen)
	{
		_ = seen.Add(period.Events.Count == 0 ? "no events" : "events");
		if (period.Text.EndsWith(' '))
		{
			_ = seen.Add("period space");
		}

		Text(period.Text, seen);
		foreach (var text in period.Events)
		{
			if (text.StartsWith(' '))
			{
				_ = seen.Add("event space before");
			}

			if (text.EndsWith(' '))
			{
				_ = seen.Add("event space after");
			}

			Text(text, seen);
		}
	}

	private static void Text(string text, HashSet<string> seen)
	{
		if (text.Contains("#quot;", StringComparison.Ordinal) || text.Contains("#35;", StringComparison.Ordinal))
		{
			_ = seen.Add("entity code");
		}

		if (text.Contains("<br", StringComparison.Ordinal))
		{
			_ = seen.Add("line break tag");
		}
	}
}
