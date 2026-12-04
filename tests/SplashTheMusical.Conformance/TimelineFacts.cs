using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s timeline extractor over the document, as <c>timelineDb.js</c> keeps it: the title, each
/// section statement in order, and each period in order with the section before it, which is empty before the first,
/// and its events. Text is what the extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML.
/// </summary>
internal static class TimelineFacts
{
	public static void Add(List<string> facts, TimelineDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var section in document.Sections)
		{
			facts.Add(ConfigLines.Line("section", Decode(section.Text)));
			shown.Add(Decode(section.Text));
		}

		Periods(facts, shown, "", document.Periods);
		foreach (var section in document.Sections)
		{
			Periods(facts, shown, section.Text, section.Periods);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static void Periods(List<string> facts, List<string> shown, string section, List<TimelinePeriod> periods)
	{
		foreach (var period in periods)
		{
			facts.Add(ConfigLines.Line("period", Decode(section), Decode(period.Text)));
			shown.Add(Decode(period.Text));
			foreach (var text in period.Events)
			{
				facts.Add(ConfigLines.Line("event", Decode(period.Text), Decode(text)));
				shown.Add(Decode(text));
			}
		}
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
