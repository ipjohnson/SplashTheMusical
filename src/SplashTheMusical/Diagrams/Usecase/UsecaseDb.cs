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
internal sealed class UsecaseDbActor(
	string id,
	UsecaseText label,
	string type,
	string? icon,
	bool business,
	string? stereotype,
	string? parentId,
	List<string> classes,
	List<string> styles)
{
	public string Id { get; } = id;

	public UsecaseText Label { get; } = label;

	public string Type { get; } = type;

	public string? Icon { get; } = icon;

	public bool Business { get; } = business;

	public string? Stereotype { get; } = stereotype;

	public string? ParentId { get; } = parentId;

	public List<string> Classes { get; } = classes;

	public List<string> Styles { get; } = styles;
}

/// <summary>A use case: <see cref="Shape"/> is <c>ellipse</c> or <c>rect</c>.</summary>
internal sealed class UsecaseDbUseCase(
	string id,
	UsecaseText label,
	string shape,
	bool business,
	string? stereotype,
	string? parentId,
	List<string> classes,
	List<string> styles)
{
	public string Id { get; } = id;

	public UsecaseText Label { get; } = label;

	public string Shape { get; } = shape;

	public bool Business { get; } = business;

	public string? Stereotype { get; } = stereotype;

	public string? ParentId { get; } = parentId;

	public List<string> Classes { get; } = classes;

	public List<string> Styles { get; } = styles;
}

/// <summary>A system boundary: <see cref="Type"/> is <c>rect</c> or <c>package</c>.</summary>
internal sealed class UsecaseDbBoundary(string id, UsecaseText label, string type, List<string> members, List<string> classes,
	List<string> styles)
{
	public string Id { get; } = id;

	public UsecaseText Label { get; } = label;

	public string Type { get; } = type;

	public List<string> Members { get; } = members;

	public List<string> Classes { get; } = classes;

	public List<string> Styles { get; } = styles;
}

/// <summary>
/// A relationship. <see cref="Id"/> is the source's <c>id@</c>, or <c>edge-N</c> by the count of relationships without
/// one. <see cref="Label"/> is the association's label, or <c>include</c> or <c>extend</c>.
/// </summary>
internal sealed class UsecaseDbRelationship(
	string id,
	bool explicitId,
	string source,
	string target,
	UsecaseRelationshipType type,
	UsecaseArrowType arrow,
	UsecaseText? label,
	int minlen,
	bool animate,
	string? animation,
	List<string> classes,
	List<string> styles)
{
	public string Id { get; } = id;

	public bool ExplicitId { get; } = explicitId;

	public string Source { get; } = source;

	public string Target { get; } = target;

	public UsecaseRelationshipType Type { get; } = type;

	public UsecaseArrowType Arrow { get; } = arrow;

	public UsecaseText? Label { get; } = label;

	public int Minlen { get; } = minlen;

	public bool Animate { get; } = animate;

	public string? Animation { get; } = animation;

	public List<string> Classes { get; } = classes;

	public List<string> Styles { get; } = styles;
}

/// <summary>A note, with the id <c>note-N</c> by its place among the notes.</summary>
internal sealed class UsecaseDbNote(string id, string target, UsecaseText label)
{
	public string Id { get; } = id;

	public string Target { get; } = target;

	public UsecaseText Label { get; } = label;
}

/// <summary>A JSON table and its rows.</summary>
internal sealed class UsecaseDbJson(string id, List<UsecaseJson.Row> rows, List<string> classes, List<string> styles)
{
	public string Id { get; } = id;

	public List<UsecaseJson.Row> Rows { get; } = rows;

	public List<string> Classes { get; } = classes;

	public List<string> Styles { get; } = styles;
}
