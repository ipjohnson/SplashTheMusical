using System.Globalization;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// A short fluent way to build a <see cref="JourneyDocument"/> for the common case: a title, sections and tasks with
/// their scores and people. Each <see cref="Section"/> and <see cref="Task"/> adds the statement the source would
/// have, in order.
/// </summary>
/// <example>
/// <code>
/// var document = new JourneyBuilder("My working day")
///     .Section("Go to work")
///     .Task("Make tea", 5, "Me")
///     .Task("Do work", 1, "Me", "Cat")
///     .Build();
/// </code>
/// </example>
public sealed class JourneyBuilder
{
	private readonly JourneyDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for no <c>title</c> statement.</param>
	public JourneyBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds <c>section name</c>.</summary>
	public JourneyBuilder Section(string name)
	{
		_document.Statements.Add(new JourneySection(name));
		return this;
	}

	/// <summary>Adds <c>name: score: people</c>, or <c>name: score</c> when there are no people.</summary>
	/// <param name="score">How the people felt about the task, from 1 for the worst to 5 for the best.</param>
	public JourneyBuilder Task(string name, int score, params string[] people)
	{
		ArgumentNullException.ThrowIfNull(people);
		var task = new JourneyTask(name, score.ToString(CultureInfo.InvariantCulture));
		task.People.AddRange(people);
		_document.Statements.Add(task);
		return this;
	}

	public JourneyDocument Build() => _document;
}
