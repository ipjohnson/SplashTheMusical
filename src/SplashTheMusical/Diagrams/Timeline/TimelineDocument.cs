namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// A timeline: the periods <c>timeline.jison</c> parses, each with its events, in source order, grouped under the
/// section before them. mermaid.js's <c>timelineDb.js</c> gives each period the text of the last <c>section</c>
/// statement before it, or the empty string before the first, and adds an event to the last period before it, so the
/// model keeps the periods before the first section in <see cref="Periods"/> and the others under their section.
/// Text is what the grammar's action gives the db, untrimmed, with entity codes such as <c>#quot;</c> as written: a
/// period keeps the spaces before the <c>:</c> of its first event, and an event the spaces after its <c>: </c>.
/// </summary>
public sealed class TimelineDocument : MermaidDocument
{
	public override string DiagramType => "timeline";

	/// <summary>
	/// The direction the header names, <c>timeline LR</c> or <c>timeline TD</c>, or <c>null</c> for <c>timeline</c>,
	/// which mermaid.js draws as <c>LR</c>.
	/// </summary>
	public TimelineDirection? Direction { get; set; }

	/// <summary>
	/// The text of the last <c>title</c> statement after <c>title</c> and the one space character after it, or
	/// <c>null</c> when there is none. The front matter's <c>title</c> does not reach the timeline's db.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The periods before the first <c>section</c> statement.</summary>
	public List<TimelinePeriod> Periods { get; init; } = [];

	public List<TimelineSection> Sections { get; init; } = [];
}

/// <summary>The direction of <c>timeline LR</c> and <c>timeline TD</c>.</summary>
public enum TimelineDirection
{
	/// <summary><c>LR</c>: the periods from left to right.</summary>
	LeftToRight,

	/// <summary><c>TD</c>: the periods from top to bottom.</summary>
	TopDown,
}

/// <summary><c>section text</c> and the periods after it, up to the next <c>section</c>.</summary>
public sealed class TimelineSection(string text)
{
	/// <summary>The text after <c>section</c> and the one space character after it, up to the line end or a <c>:</c>.</summary>
	public string Text { get; } = text;

	public List<TimelinePeriod> Periods { get; init; } = [];
}

/// <summary>
/// A period, which <c>timelineDb.js</c> calls a task: a line's text up to a <c>:</c>, a <c>#</c> or the line end, and
/// the events after it, <c>: event</c>, on its line or on the lines after it.
/// </summary>
public sealed class TimelinePeriod(string text)
{
	public string Text { get; } = text;

	/// <summary>The text of each event after its <c>:</c> and the one space character after that.</summary>
	public List<string> Events { get; init; } = [];
}
