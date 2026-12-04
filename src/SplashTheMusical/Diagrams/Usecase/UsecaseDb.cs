namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The model <c>usecaseDb.ts</c> holds after <c>usecaseModelBuilder.ts</c> resolves a diagram: actors and use cases
/// in the order their ids first appear, boundaries with their members, relationships, notes and JSON tables, each with
/// the classes and styles the statements give it. <see cref="UsecaseModelBuilder.Build"/> makes it.
/// </summary>
internal sealed class UsecaseDb
{
	/// <summary><c>TB</c>, <c>BT</c>, <c>LR</c> or <c>RL</c>: the last direction statement's, with <c>TD</c> read as <c>TB</c>, or <c>LR</c>.</summary>
	public required string Direction { get; init; }

	public List<UsecaseDbActor> Actors { get; } = [];

	public List<UsecaseDbUseCase> UseCases { get; } = [];

	public List<UsecaseDbBoundary> Boundaries { get; } = [];

	public List<UsecaseDbRelationship> Relationships { get; } = [];

	public List<UsecaseDbNote> Notes { get; } = [];

	public List<UsecaseDbJson> JsonNodes { get; } = [];

	/// <summary>Each <c>classDef</c> name's declarations, from the last statement that names it.</summary>
	public Dictionary<string, List<string>> ClassDefs { get; } = new(StringComparer.Ordinal);
}

/// <summary>An actor: <see cref="Type"/> is <c>normal</c>, <c>hollow</c>, <c>awesome</c> or <c>icon</c>.</summary>
internal sealed record UsecaseDbActor(
	string Id,
	UsecaseText Label,
	string Type,
	string? Icon,
	bool Business,
	string? Stereotype,
	string? ParentId,
	List<string> Classes,
	List<string> Styles);

/// <summary>A use case: <see cref="Shape"/> is <c>ellipse</c> or <c>rect</c>.</summary>
internal sealed record UsecaseDbUseCase(
	string Id,
	UsecaseText Label,
	string Shape,
	bool Business,
	string? Stereotype,
	string? ParentId,
	List<string> Classes,
	List<string> Styles);

/// <summary>A system boundary: <see cref="Type"/> is <c>rect</c> or <c>package</c>.</summary>
internal sealed record UsecaseDbBoundary(string Id, UsecaseText Label, string Type, List<string> Members, List<string> Classes, List<string> Styles);

/// <summary>
/// A relationship. <see cref="Id"/> is the source's <c>id@</c>, or <c>edge-N</c> by the count of relationships without
/// one. <see cref="Label"/> is the association's label, or <c>include</c> or <c>extend</c>.
/// </summary>
internal sealed record UsecaseDbRelationship(
	string Id,
	bool ExplicitId,
	string Source,
	string Target,
	UsecaseRelationshipType Type,
	UsecaseArrowType Arrow,
	UsecaseText? Label,
	int Minlen,
	bool Animate,
	string? Animation,
	List<string> Classes,
	List<string> Styles);

/// <summary>A note, with the id <c>note-N</c> by its place among the notes.</summary>
internal sealed record UsecaseDbNote(string Id, string Target, UsecaseText Label);

/// <summary>A JSON table and its rows.</summary>
internal sealed record UsecaseDbJson(string Id, List<UsecaseJson.Row> Rows, List<string> Classes, List<string> Styles);
