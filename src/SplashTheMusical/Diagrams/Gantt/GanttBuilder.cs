namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// A short fluent way to build a <see cref="GanttDocument"/> for the common case: a title, a date format, sections and
/// tasks. Each <see cref="Section"/> and <see cref="Task"/> adds the statement the source would have, in order. For
/// the other settings and <c>click</c> statements, set them on the document.
/// </summary>
/// <example>
/// <code>
/// var document = new GanttBuilder()
///     .Title("Release")
///     .DateFormat("YYYY-MM-DD")
///     .Section("Build")
///     .Task("Design", "2024-01-01", "5d", id: "design")
///     .Task("Implement", "after design", "10d", tags: "crit")
///     .Build();
/// </code>
/// </example>
public sealed class GanttBuilder
{
	private readonly GanttDocument _document = new();

	/// <summary>Sets the <c>title</c> statement's text.</summary>
	public GanttBuilder Title(string title)
	{
		_document.DiagramTitle = title;
		return this;
	}

	/// <summary>Sets the dayjs format the dates of the tasks are written in, such as <c>YYYY-MM-DD</c>.</summary>
	public GanttBuilder DateFormat(string format)
	{
		_document.DateFormat = format;
		return this;
	}

	/// <summary>Adds <c>section name</c>.</summary>
	public GanttBuilder Section(string name)
	{
		_document.Statements.Add(new GanttSection(name));
		return this;
	}

	/// <summary>
	/// Adds <c>name :tags, id, start, end</c>. The start is a date or <c>after</c> and task ids, or <c>null</c> for the
	/// end of the task before it, and the end is a date, a duration such as <c>3d</c>, or <c>until</c> and task ids.
	/// An id needs a start. <paramref name="tags"/> is a comma-separated list such as <c>done, crit</c>.
	/// </summary>
	public GanttBuilder Task(string name, string? start, string end, string? id = null, string? tags = null)
	{
		ArgumentException.ThrowIfNullOrEmpty(end);
		if (id is not null && start is null)
		{
			throw new ArgumentException("A task with an id needs a start.", nameof(start));
		}

		var items = new List<string>(4);
		if (!string.IsNullOrEmpty(tags))
		{
			items.Add(tags);
		}

		if (id is not null)
		{
			items.Add(id);
		}

		if (start is not null)
		{
			items.Add(start);
		}

		items.Add(end);
		_document.Statements.Add(new GanttTask(name, string.Join(", ", items)));
		return this;
	}

	public GanttDocument Build() => _document;
}
