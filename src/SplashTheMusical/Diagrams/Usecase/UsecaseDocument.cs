namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// A use case diagram: the statements of <c>usecase.parser.ts</c> in source order. mermaid.js's
/// <c>usecaseModelBuilder.ts</c> orders actors and use cases by where their ids first appear, merges repeated
/// declarations and lets a later metadata statement replace an earlier value, so the model keeps the statements and
/// <see cref="UsecaseDb"/> resolves them. Text keeps the entity codes, such as <c>#quot;</c>, as the source wrote them.
/// </summary>
public sealed class UsecaseDocument : MermaidDocument
{
	public override string DiagramType => "usecase";

	/// <summary>The statements after the <c>usecase-beta</c> header, in source order.</summary>
	public List<UsecaseStatement> Statements { get; init; } = [];
}

/// <summary>A statement of a use case diagram.</summary>
public abstract class UsecaseStatement
{
	private protected UsecaseStatement() { }
}

/// <summary>The direction a <c>direction</c> statement names. The db reads <see cref="TD"/> as <see cref="TB"/>.</summary>
public enum UsecaseDirection
{
	TD,
	TB,
	BT,
	LR,
	RL,
}

/// <summary><c>direction TD</c>. The last one sets the diagram's direction, which is <c>LR</c> without one.</summary>
public sealed class UsecaseDirectionStatement : UsecaseStatement
{
	public UsecaseDirection Direction { get; set; }
}

/// <summary>
/// <c>actor A, B</c>, or <c>actor A</c> with a relationship to a use case. Each actor is declared. A relationship needs
/// a single actor, and only the last actor of a list can have classes, because <c>:::a, b</c> reads every name after it
/// as a class.
/// </summary>
public sealed class UsecaseActorStatement : UsecaseStatement
{
	public List<UsecaseNode> Actors { get; init; } = [];

	/// <summary>The relationship from the actor, or <c>null</c>.</summary>
	public UsecaseRelation? Relation { get; set; }
}

/// <summary>
/// A use case, or a relationship between two nodes. Without a relationship the node is a declared use case. With one,
/// each end is declared only when it has a label in brackets, metadata or a stereotype, and an undeclared end that names
/// no actor, boundary or JSON node becomes a use case. A node with only an id and metadata cannot start a statement,
/// because that is a <see cref="UsecaseMetadataStatement"/>.
/// </summary>
public sealed class UsecaseNodeStatement : UsecaseStatement
{
	public required UsecaseNode Node { get; set; }

	public UsecaseRelation? Relation { get; set; }
}

/// <summary>
/// <c>systemBoundary name ... end</c>. The boundary is a <see cref="UsecaseNode"/> without a stereotype. Its children are
/// <see cref="UsecaseActorStatement"/> and <see cref="UsecaseNodeStatement"/> declarations without relationships, and a
/// node child with only an id and metadata is a declaration, not a metadata statement.
/// </summary>
public sealed class UsecaseBoundaryStatement : UsecaseStatement
{
	public required UsecaseNode Boundary { get; set; }

	public List<UsecaseStatement> Children { get; init; } = [];
}

/// <summary><c>note for A text</c>: a note on an actor or a use case.</summary>
public sealed class UsecaseNoteStatement : UsecaseStatement
{
	public required string Target { get; set; }

	public required UsecaseText Text { get; set; }
}

/// <summary><c>json id @ { ... }</c>: a table of a JSON object's values, with the object as the source wrote it.</summary>
public sealed class UsecaseJsonStatement : UsecaseStatement
{
	public required string Id { get; set; }

	/// <summary>The JSON object, from its <c>{</c> to its <c>}</c>.</summary>
	public required string Json { get; set; }

	public List<string> Classes { get; init; } = [];
}

/// <summary><c>classDef a, b fill:red, stroke:blue</c>.</summary>
public sealed class UsecaseClassDefStatement : UsecaseStatement
{
	public List<string> Names { get; init; } = [];

	/// <summary>Each declaration as the source wrote it, with <c>\,</c> read as <c>,</c>.</summary>
	public List<string> Styles { get; init; } = [];
}

/// <summary><c>class a, b c1, c2</c>: classes on actors, use cases, boundaries, JSON nodes or named relationships.</summary>
public sealed class UsecaseClassStatement : UsecaseStatement
{
	public List<string> Targets { get; init; } = [];

	public List<string> Classes { get; init; } = [];
}

/// <summary><c>style a fill:red</c>.</summary>
public sealed class UsecaseStyleStatement : UsecaseStatement
{
	public required string Target { get; set; }

	/// <summary>Each declaration as the source wrote it, with <c>\,</c> read as <c>,</c>.</summary>
	public List<string> Styles { get; init; } = [];
}

/// <summary>
/// <c>id@{ key: value }</c>: metadata on a node, a boundary or a named relationship declared anywhere in the diagram.
/// The target is an id, or a string whose generated id names it.
/// </summary>
public sealed class UsecaseMetadataStatement : UsecaseStatement
{
	/// <summary>The target's id as written, or <c>null</c> when <see cref="Name"/> names it.</summary>
	public string? Id { get; set; }

	/// <summary>The string that names the target, or <c>null</c> when <see cref="Id"/> does.</summary>
	public UsecaseText? Name { get; set; }

	public List<UsecaseProperty> Properties { get; init; } = [];
}

/// <summary>
/// An actor, a use case or a boundary as a statement names it: an id with an optional label in brackets, or a string,
/// whose text gives the id with each character outside <c>[A-Za-z0-9_]</c> read as <c>_</c>. Then optional metadata,
/// a stereotype and classes.
/// </summary>
public sealed class UsecaseNode
{
	/// <summary>The id as written, or <c>null</c> when <see cref="Label"/> is a string that names the node.</summary>
	public string? Id { get; set; }

	/// <summary>The label in brackets after <see cref="Id"/>, the string that names the node, or <c>null</c>.</summary>
	public UsecaseText? Label { get; set; }

	/// <summary>
	/// Whether the label after <see cref="Id"/> is in square brackets, which makes a use case a rectangle. Round
	/// brackets make it an ellipse. An actor's label is always in round brackets.
	/// </summary>
	public bool Square { get; set; }

	/// <summary>The properties of <c>@{ }</c>, an empty list for <c>@{}</c>, or <c>null</c> when there is none.</summary>
	public List<UsecaseProperty>? Metadata { get; set; }

	/// <summary>The trimmed text of <c>&lt;&lt;text&gt;&gt;</c>, or <c>null</c>.</summary>
	public string? Stereotype { get; set; }

	/// <summary>The classes of <c>:::a, b</c>.</summary>
	public List<string> Classes { get; init; } = [];
}

/// <summary>
/// A label: text, which a string holds or the source writes unquoted, or a Markdown string, written <c>"`...`"</c>.
/// Text holds no line break, and not both <c>"</c> and <c>'</c>.
/// </summary>
public sealed record UsecaseText(string Text, bool Markdown = false);

/// <summary>A property of <c>@{ }</c>: a key and either a string or <c>true</c> or <c>false</c>.</summary>
public sealed class UsecaseProperty
{
	public UsecaseProperty(string key, string value)
	{
		Key = key;
		Value = value;
	}

	public UsecaseProperty(string key, bool flag)
	{
		Key = key;
		Flag = flag;
	}

	public string Key { get; }

	/// <summary>The value, an id or a string, or <c>null</c> when it is <c>true</c> or <c>false</c>.</summary>
	public string? Value { get; }

	/// <summary>The value <c>true</c> or <c>false</c>, or <c>null</c> when it is a string.</summary>
	public bool? Flag { get; }
}

/// <summary>The kind of a relationship.</summary>
public enum UsecaseRelationshipType
{
	/// <summary>An arrow of <see cref="UsecaseArrowType"/>, with an optional label.</summary>
	Association,

	/// <summary><c>..&gt;:include</c>, between two use cases.</summary>
	Include,

	/// <summary><c>..&gt;:extend</c>, between two use cases.</summary>
	Extend,

	/// <summary><c>--|&gt;</c>, between two actors or two use cases.</summary>
	Generalization,
}

/// <summary>The <c>ARROW_TYPE</c> of an association, in <c>usecaseTypes.ts</c>'s order.</summary>
public enum UsecaseArrowType
{
	/// <summary><c>--&gt;</c>, or <c>-- label --&gt;</c>.</summary>
	SolidArrow,

	/// <summary><c>&lt;--</c>, or <c>&lt;-- label --</c>.</summary>
	BackArrow,

	/// <summary><c>--</c>, or <c>-- label --</c>.</summary>
	LineSolid,

	/// <summary><c>--o</c>, or <c>-- label --o</c>.</summary>
	CircleArrow,

	/// <summary><c>--x</c>, or <c>-- label --x</c>.</summary>
	CrossArrow,

	/// <summary><c>o--</c>, or <c>o-- label --</c>.</summary>
	CircleArrowReversed,

	/// <summary><c>x--</c>, or <c>x-- label --</c>.</summary>
	CrossArrowReversed,
}

/// <summary>The arrow and the second end of a relationship.</summary>
public sealed class UsecaseRelation
{
	/// <summary>The id of <c>id@--&gt;</c>, which metadata, classes and styles name the relationship by, or <c>null</c>.</summary>
	public string? Id { get; set; }

	public UsecaseRelationshipType Type { get; set; }

	/// <summary>The arrow of an <see cref="UsecaseRelationshipType.Association"/>. The other types draw <see cref="UsecaseArrowType.SolidArrow"/>.</summary>
	public UsecaseArrowType Arrow { get; set; }

	/// <summary>The label of an association, or <c>null</c>.</summary>
	public UsecaseText? Label { get; set; }

	/// <summary>
	/// The minimum length in ranks, one less than the dashes of a solid arrow or line: 2 for <c>---&gt;</c>. Only
	/// <see cref="UsecaseArrowType.SolidArrow"/>, <see cref="UsecaseArrowType.BackArrow"/> and
	/// <see cref="UsecaseArrowType.LineSolid"/> associations have a length other than 1.
	/// </summary>
	public int Length { get; set; } = 1;

	public required UsecaseNode Target { get; set; }
}
