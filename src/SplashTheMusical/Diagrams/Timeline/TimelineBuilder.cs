namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// A short fluent way to build a <see cref="TimelineDocument"/>: a title, a direction, and periods with their events,
/// under the last section added or before every section.
/// </summary>
/// <example>
/// <code>
/// var document = new TimelineBuilder("History of Social Media Platform")
///     .Period("2002", "LinkedIn")
///     .Section("Video")
///     .Period("2005", "YouTube")
///     .Period("2006", "Twitter", "Vimeo")
///     .Build();
/// </code>
/// </example>
public sealed class TimelineBuilder
{
	private readonly TimelineDocument _document = new();
	private TimelineSection? _section;

	/// <param name="title">The title, or <c>null</c> for no <c>title</c> statement.</param>
	public TimelineBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Writes the header as <c>timeline LR</c> or <c>timeline TD</c>.</summary>
	public TimelineBuilder Direction(TimelineDirection direction)
	{
		_document.Direction = direction;
		return this;
	}

	/// <summary>Adds <c>section text</c>, which the periods after it belong to.</summary>
	public TimelineBuilder Section(string text)
	{
		_section = new TimelineSection(text);
		_document.Sections.Add(_section);
		return this;
	}

	/// <summary>Adds <c>text: event: event</c> to the last section, or before every section when there is none.</summary>
	public TimelineBuilder Period(string text, params string[] events)
	{
		ArgumentNullException.ThrowIfNull(events);
		(_section?.Periods ?? _document.Periods).Add(new TimelinePeriod(text) { Events = [.. events] });
		return this;
	}

	public TimelineDocument Build() => _document;
}
