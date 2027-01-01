using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The annotations of a gantt chart, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, and the check of
/// the values that need the chart's <c>dateFormat</c>, which a statement after them may set.
/// </summary>
internal static class GanttAnnotations
{
	private const int Section = AnnotationWords.FirstStatement;
	private const int Task = AnnotationWords.FirstStatement + 1;
	private const int Click = AnnotationWords.FirstStatement + 2;

	// 1 January 2024. A date that leaves out the year or the month is checked in a leap year and a month of 31 days.
	private const double Now = 1_704_067_200_000;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A gantt chart",
		["a section", "a task", "a click"],
		[
			new AnnotationWord("owner", AnnotationValue.Some, "a name", 1 << Task),
			new AnnotationWord("progress", AnnotationValue.Percentage, "a percentage from 0% to 100%", 1 << Task),
			new AnnotationWord("planned", AnnotationValue.Some, "a duration such as 10d or a date in the chart's dateFormat", 1 << Task),
			new AnnotationWord("wait", AnnotationValue.Some, "a text", 1 << Task),
			new AnnotationWord("asof", AnnotationValue.Some, "a date in the chart's dateFormat", 1 << AnnotationWords.Diagram),
		]);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	public static int PlaceOf(GanttTokenKind kind) => kind switch
	{
		GanttTokenKind.Section => Section,
		GanttTokenKind.TaskText => Task,
		GanttTokenKind.Click => Click,
		_ => AnnotationWords.Setting,
	};

	/// <summary>
	/// Adds a warning for each <c>@planned</c> and <c>@asof</c> that is no date of the chart, and no duration for the first,
	/// and for each annotation of a milestone or a <c>vert</c> task that its drawing has no place for.
	/// </summary>
	public static void Check(GanttDocument document, DiagramParseContext context)
	{
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			var annotation = document.DiagramAnnotations[i];
			if (annotation is { Word: "asof", Ignored: false, Value: { } value } && !IsDate(value, document.DateFormat))
			{
				AnnotationReader.RefuseValue(context, Words, annotation);
			}
		}

		foreach (var statement in document.Statements)
		{
			if (statement.Annotations.Count == 0)
			{
				continue;
			}

			var vert = statement is GanttTask { Data: var line } && GanttDb.HasTag(line, "vert");
			for (var i = 0; i < statement.Annotations.Count; i++)
			{
				var annotation = statement.Annotations[i];
				if (annotation.Ignored)
				{
					continue;
				}

				if (vert && annotation.Word != "note")
				{
					AnnotationReader.RefuseWord(context, annotation, $"'@{annotation.Word}' stands above a task with a bar, not above a 'vert' task, which is a line.");
				}
				else if (annotation is { Word: "planned", Value: { } length } && GanttDb.ParseDuration(length) is not null)
				{
					if (statement is GanttTask { Data: var data } && GanttDb.HasTag(data, "milestone"))
					{
						AnnotationReader.RefuseWord(context, annotation, $"'@planned' above a milestone takes a date in the chart's dateFormat, and '{length}' is a duration.");
					}
				}
				else if (annotation is { Word: "planned", Value: { } value } && !IsDate(value, document.DateFormat))
				{
					AnnotationReader.RefuseValue(context, Words, annotation);
				}
			}
		}
	}

	private static bool IsDate(string value, string? dateFormat)
	{
		try
		{
			return !double.IsNaN(GanttDb.ParseDate(value, dateFormat, Now));
		}
		catch (GanttScriptException)
		{
			// The format holds a token that no date of the chart can be read with, so the chart itself is refused when it is drawn.
			return true;
		}
	}
}
