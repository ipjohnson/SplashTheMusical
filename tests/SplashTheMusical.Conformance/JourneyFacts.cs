using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s journey extractor over the document, as <c>journeyDb.js</c> keeps it: the title when it is not
/// empty, each section, and each task with its section, its score read with JavaScript's <c>Number</c> and rounded to
/// 3 decimals, and its people sorted and joined with <c>,</c>. The title is the last <c>title</c> statement's, or the
/// front matter's, which mermaid.js sets before it parses. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class JourneyFacts
{
	public static void Add(List<string> facts, JourneyDocument document, string svg)
	{
		var shown = new List<string>();
		if ((document.DiagramTitle ?? document.Title) is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var section in document.Statements.OfType<JourneySection>())
		{
			facts.Add(ConfigLines.Line("section", Decode(section.Name)));
			shown.Add(Decode(section.Name));
		}

		var people = new SortedSet<string>(StringComparer.Ordinal);
		var current = "";
		foreach (var statement in document.Statements)
		{
			if (statement is JourneySection section)
			{
				current = section.Name;
				continue;
			}

			var task = (JourneyTask)statement;
			var names = task.People.Select(Decode).Order(StringComparer.Ordinal).ToList();
			facts.Add(ConfigLines.Line("task", Decode(current), Decode(task.Name), Score(task.Score), string.Join(',', names)));
			shown.Add(Decode(task.Name));
			people.UnionWith(names);
		}

		shown.AddRange(people);
		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>The extractor's <c>num</c> of the db's <c>Number</c> of the score.</summary>
	private static string Score(string score) => JsNumber.ToString(JsMath.Round(JsDate.ToNumber(score) * 1000) / 1000);

	/// <summary>The extractor's <c>decode</c>, whose space is folded before the people are sorted.</summary>
	private static string Decode(string text) => ConfigLines.Fold(GanttFacts.Decode(text));
}
