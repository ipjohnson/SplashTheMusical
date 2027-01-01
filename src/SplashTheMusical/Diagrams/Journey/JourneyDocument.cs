namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// A user journey: the title and the sections and tasks of <c>journey.jison</c> in source order, as
/// <c>journeyDb.js</c> keeps them. A task belongs to the section before it, or to the empty section when none is.
/// Text keeps entity codes such as <c>#quot;</c> as written, and the title, a section's name and a task's name keep
/// the space around them that the grammar's token holds.
/// </summary>
public sealed class JourneyDocument : MermaidDocument
{
	public override string DiagramType => "journey";

	/// <summary>The text after <c>title</c> and one space, of the last <c>title</c> statement, or <c>null</c>.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The sections and tasks in source order.</summary>
	public List<JourneyStatement> Statements { get; init; } = [];
}

/// <summary>A section or a task of a user journey.</summary>
public abstract class JourneyStatement
{
	/// <summary>
	/// The annotations above the statement, such as <c>%% @fix Ask for less</c>, in source order. A write puts them above it again.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary><c>section name</c>, which the tasks after it belong to.</summary>
public sealed class JourneySection : JourneyStatement
{
	public JourneySection(string name)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		Name = name;
	}

	/// <summary>The text after <c>section</c> and one space.</summary>
	public string Name { get; }
}

/// <summary>
/// <c>name: score</c> or <c>name: score: people</c>: a task, how the people felt about it and who took part. The db
/// splits the text after the first <c>:</c> at each <c>:</c>, reads the first part as the score and the second as a
/// comma-separated list of people, and ignores the parts after them.
/// </summary>
public sealed class JourneyTask : JourneyStatement
{
	public JourneyTask(string name, string score)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		ArgumentNullException.ThrowIfNull(score);
		Name = name;
		Score = score;
	}

	/// <summary>The text before the <c>:</c>, with the space before the <c>:</c>.</summary>
	public string Name { get; }

	/// <summary>
	/// The text of the score, trimmed, such as <c>5</c>. The db reads it with JavaScript's <c>Number</c>, so text that
	/// is not a number, such as <c>2rem</c>, is NaN, and empty text is 0.
	/// </summary>
	public string Score { get; }

	/// <summary>
	/// The people of the text after the second <c>:</c>, each trimmed, or none when the task has no second <c>:</c>.
	/// <c>name: 5:</c> has one person with an empty name.
	/// </summary>
	public List<string> People { get; init; } = [];
}
