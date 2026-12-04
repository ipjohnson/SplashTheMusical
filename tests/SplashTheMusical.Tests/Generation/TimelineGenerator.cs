using CsCheck;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random timelines in the form <see cref="TimelineParser"/> gives them: each header, the title, the accessibility title
/// and description in both forms, periods before the first section and under sections, with no events or several, a
/// period with the space the lexer keeps before a <c>:</c>, and events with spaces at either end. Texts are
/// <see cref="GenText.Label"/> text, with entity codes, quotes, brackets and HTML line breaks.
/// </summary>
/// <remarks>
/// No text holds a line break, which ends every statement, or a <c>%</c>, which starts a comment. A period holds no
/// <c>:</c>, which ends it, and no <c>#</c>, which starts a comment where it is not an entity code, and a section and
/// an event hold no <c>:</c>, which a space after it would end them at. <see cref="GenText"/>'s words hold no keyword
/// a period could start with.
/// </remarks>
public static class TimelineGenerator
{
	private static readonly Gen<string> SectionText = GenText.Label.Select(t => Plain(t, ":"));

	private static readonly Gen<string> PeriodText =
		Gen.Select(GenText.Label.Select(t => Plain(t, ":#")), Gen.Frequency((3, Gen.Const("")), (1, Gen.Const(" "))), (text, space) => text + space);

	private static readonly Gen<string> EventText =
		Gen.Select(
			Gen.Frequency((4, Gen.Const("")), (1, Gen.Const(" "))),
			GenText.Label.Select(t => Plain(t, ":")),
			Gen.Frequency((4, Gen.Const("")), (1, Gen.Const(" "))),
			(before, text, after) => before + text + after);

	private static readonly Gen<TimelinePeriod> Period =
		Gen.Select(PeriodText, EventText.List[0, 3], (text, events) => new TimelinePeriod(text) { Events = events });

	private static readonly Gen<TimelineSection> Section =
		Gen.Select(SectionText, Period.List[0, 3], (text, periods) => new TimelineSection(text) { Periods = periods });

	public static Gen<TimelineDocument> Document { get; } =
		Gen.Select(
			Gen.OneOf<TimelineDirection?>(null, TimelineDirection.LeftToRight, TimelineDirection.TopDown),
			GenText.Line.OrNull(),
			GenText.Line.OrNull(),
			GenText.Lines.OrNull(),
			Period.List[0, 3],
			Section.List[0, 3],
			(direction, title, accTitle, description, periods, sections) => new TimelineDocument
			{
				Direction = direction,
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = description,
				Periods = periods,
				Sections = sections,
			});

	/// <summary>
	/// The text on one line, without a <c>%</c> or the characters of <paramref name="removed"/>. The tags go last,
	/// because taking the <c>#</c> out of <c>&lt;#9829;</c> leaves a tag start.
	/// </summary>
	private static string Plain(string text, string removed) =>
		GenText.WithoutTags(GenText.Without(text.Replace('\n', ' '), "%" + removed));
}
