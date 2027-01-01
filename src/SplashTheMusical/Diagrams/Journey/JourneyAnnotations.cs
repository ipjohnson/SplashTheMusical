using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The annotations of a user journey, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, the values they
/// hold, and the check of them.
/// </summary>
internal static class JourneyAnnotations
{
	private const int Section = AnnotationWords.FirstStatement;
	private const int Task = AnnotationWords.FirstStatement + 1;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A user journey",
		["a section", "a task"],
		[
			new AnnotationWord("quote", AnnotationValue.Some, "a text without quotation marks", 1 << Task),
			new AnnotationWord("fix", AnnotationValue.Some, "a text", 1 << Task),
			new AnnotationWord("lane", AnnotationValue.Some, "a name, a colon and a text", 1 << Task, repeats: true),
		]);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	public static int PlaceOf(JourneyTokenKind kind) => kind switch
	{
		JourneyTokenKind.Section => Section,
		JourneyTokenKind.TaskName => Task,
		_ => AnnotationWords.Setting,
	};

	/// <summary>
	/// Adds a warning for each value that is not one its word takes, and for each <c>@lane</c> whose cell a later one above
	/// the same task fills again.
	/// </summary>
	public static void Check(JourneyDocument document, DiagramParseContext context)
	{
		Dictionary<string, MermaidAnnotation>? lanes = null;
		foreach (var statement in document.Statements)
		{
			lanes?.Clear();
			for (var i = 0; i < statement.Annotations.Count; i++)
			{
				var annotation = statement.Annotations[i];
				if (annotation.Ignored || annotation.Value is not { } value)
				{
					continue;
				}

				if (annotation.Word == "quote" && IsQuoted(value))
				{
					AnnotationReader.RefuseValue(context, Words, annotation);
				}
				else if (annotation.Word == "lane")
				{
					if (Lane(value) is not { } lane)
					{
						AnnotationReader.RefuseValue(context, Words, annotation);
						continue;
					}

					lanes ??= new Dictionary<string, MermaidAnnotation>(StringComparer.Ordinal);
					if (lanes.TryGetValue(lane.Name, out var earlier))
					{
						AnnotationReader.RefuseWord(context, earlier, $"'@lane' names '{lane.Name}' again on line {annotation.Line}, and the last one counts.");
					}

					lanes[lane.Name] = annotation;
				}
			}
		}
	}

	/// <summary>The name and the text of a <c>@lane</c>, or <c>null</c> when <paramref name="value"/> is none.</summary>
	public static (string Name, string Text)? Lane(string value) => ErAnnotations.Mark(value);

	/// <summary>Whether one pair of quotation marks holds the whole of <paramref name="value"/>.</summary>
	private static bool IsQuoted(string value)
	{
		var close = value[0] switch
		{
			'"' => '"',
			'“' => '”',
			_ => '\0',
		};
		return close != '\0' && value.IndexOf(close, 1) == value.Length - 1;
	}
}
