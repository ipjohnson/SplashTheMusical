using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random user journeys in the form <see cref="JourneyParser"/> gives them: the title, with space after the keyword or
/// without, the accessibility title and description in both forms, sections, and tasks before and after the first
/// section with scores that are numbers, empty or not numbers, and with no people, one with an empty name, or several.
/// Every second journey has annotations. Text holds entity codes, quotes, brackets and HTML line breaks.
/// </summary>
/// <remarks>
/// No text holds a <c>#</c> or <c>;</c> outside an entity code, which end it, a <c>%</c>, which starts a comment, a
/// <c>:</c> in a name, a section, a score or a person, or a <c>,</c> in a person, because the grammar has no quotes
/// to hold them. Scores are finite, because the renderer places a task's face by its score.
/// </remarks>
public static class JourneyGenerator
{
	private static readonly string[] Scores = ["5", "1", "3", "4", "2", "0", "", "10", "-1", "4.5", "0x10", "1e1", "2rem", "high"];

	/// <summary>A task's name, which keeps the space before its <c>:</c>.</summary>
	private static readonly Gen<string> Name =
		Gen.Select(GenText.Line, Gen.Frequency((4, Gen.Const("")), (1, Gen.Const(" "))), (text, space) => Plain(text, ":") + space);

	/// <summary>A section's name, which keeps the space after the one character the rule reads after <c>section</c>.</summary>
	private static readonly Gen<string> SectionName =
		Gen.Select(GenText.Line, Gen.Frequency((4, Gen.Const("")), (1, Gen.Const(" "))), (text, space) => space + Plain(text, ":"));

	private static readonly Gen<string> Person = Gen.Frequency((6, GenText.Line.Select(t => Plain(t, ":,"))), (1, Gen.Const("")));

	private static readonly Gen<JourneyStatement> Section = SectionName.Select(name => (JourneyStatement)new JourneySection(name));

	private static readonly Gen<JourneyStatement> Task =
		Gen.Select(
			Name,
			Gen.OneOf(Scores),
			Gen.Frequency((2, Gen.Const(new List<string>())), (4, Person.List[1, 4])),
			(name, score, people) => (JourneyStatement)new JourneyTask(name, score) { People = people });

	public static Gen<JourneyDocument> Document { get; } =
		Gen.Select(
			Gen.Select(GenText.Line, Gen.Frequency((4, Gen.Const("")), (1, Gen.Const(" "))), (text, space) => space + Plain(text, "")).OrNull(),
			GenText.Line.OrNull(),
			GenText.Lines.OrNull(),
			Gen.Frequency((1, Section), (3, Task)).List[0, 12],
			(title, accTitle, description, statements) => new JourneyDocument
			{
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = description,
				Statements = statements,
			})
			.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) => Annotated(document, seed, text)));

	/// <summary>The journey with annotations the parser refuses none of, on every second seed.</summary>
	private static JourneyDocument Annotated(JourneyDocument document, uint seed, string text)
	{
		if (seed % 2 == 0)
		{
			return document;
		}

		var random = new Random((int)seed);
		document.DiagramAnnotations = Pick(random, new("subtitle", text), new("look", "mermaid"), new("note", text), new("source", text), new("source", "Five calls"));
		foreach (var statement in document.Statements)
		{
			statement.Annotations = statement is JourneyTask
				? Pick(
					random,
					new("quote", $"So: {text}"),
					new("fix", text),
					new("lane", $"Where: {text}"),
					new("lane", $"\"Who, and: when\": {text}"),
					new("note", text),
					new("note", "Ask @ada first"))
				: Pick(random, new MermaidAnnotation("note", text));
		}

		return document;
	}

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];

	/// <summary>
	/// <paramref name="text"/> without the characters of <paramref name="removed"/>, and without a <c>#</c> or
	/// <c>;</c> that is not part of an entity code such as <c>#quot;</c>, which <c>encodeEntities</c> reads as
	/// <c>/#\w+;/</c>.
	/// </summary>
	private static string Plain(string text, string removed)
	{
		var plain = new StringBuilder(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (c == '#' && EntityLength(text.AsSpan(i)) is > 0 and var length)
			{
				plain.Append(text, i, length);
				i += length - 1;
			}
			else if (c is not ('#' or ';') && !removed.Contains(c, StringComparison.Ordinal))
			{
				plain.Append(c);
			}
		}

		return GenText.Without(plain.ToString(), "");
	}

	/// <summary>The length of <c>#\w+;</c> at the start of <paramref name="text"/>, or 0.</summary>
	private static int EntityLength(ReadOnlySpan<char> text)
	{
		var end = 1;
		while (end < text.Length && (char.IsAsciiLetterOrDigit(text[end]) || text[end] == '_'))
		{
			end++;
		}

		return end > 1 && end < text.Length && text[end] == ';' ? end + 1 : 0;
	}
}
