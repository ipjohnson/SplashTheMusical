using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>A GraphQL schema after the keyword line <c>graphql</c>, drawn one level at a time. The type is STM's own.</summary>
internal sealed class GraphQLDocument : LevelDocument
{
	public const string Type = AddedTypes.GraphQL;

	public override string DiagramType => Type;

	/// <summary>The schema's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	/// <summary>The definitions and the extensions, in the order of the text.</summary>
	internal required IReadOnlyList<GraphQLDefinition> Definitions { get; init; }

	/// <summary>The <see cref="Definitions"/> with each extension merged into what it extends.</summary>
	internal required GraphQLSchema Schema { get; init; }
}

/// <summary>What a <see cref="GraphQLDefinition"/> defines.</summary>
internal enum GraphQLKind
{
	Schema,
	Scalar,

	/// <summary>An object type, whose keyword is <c>type</c>.</summary>
	Object,
	Interface,
	Union,
	Enum,
	Input,
	Directive,
}

/// <summary>
/// A definition of the type system, or an extension of one. An extension is a definition of its own here, with only what
/// it adds.
/// </summary>
/// <remarks>A list that the definition's kind does not have is empty.</remarks>
internal sealed class GraphQLDefinition(GraphQLKind kind, string name, YamlSpan place, bool isExtension)
{
	public GraphQLKind Kind { get; } = kind;

	/// <summary>The name without a directive's <c>@</c>, or an empty text for a schema.</summary>
	public string Name { get; } = name;

	/// <summary>The place of the name, or of a schema's keyword.</summary>
	public YamlSpan Place { get; } = place;

	/// <summary>Whether <c>extend</c> stands before the keyword.</summary>
	public bool IsExtension { get; } = isExtension;

	public string? Description { get; init; }

	/// <summary>The interfaces an object type or an interface implements.</summary>
	public IReadOnlyList<GraphQLType> Interfaces { get; init; } = [];

	/// <summary>The directives applied to the definition.</summary>
	public IReadOnlyList<GraphQLDirective> Directives { get; init; } = [];

	/// <summary>
	/// The fields of an object type, an interface or an input. A schema's are its root operations, such as <c>query</c>
	/// with the type <c>Query</c>.
	/// </summary>
	public IReadOnlyList<GraphQLField> Fields { get; init; } = [];

	/// <summary>A directive's arguments.</summary>
	public IReadOnlyList<GraphQLField> Arguments { get; init; } = [];

	/// <summary>The types a union is one of.</summary>
	public IReadOnlyList<GraphQLType> Members { get; init; } = [];

	/// <summary>The values of an enum.</summary>
	public IReadOnlyList<GraphQLEnumValue> Values { get; init; } = [];

	/// <summary>Where a directive may stand, such as <c>FIELD_DEFINITION</c>.</summary>
	public IReadOnlyList<string> Locations { get; init; } = [];

	/// <summary>Whether a directive may be applied more than once at one place.</summary>
	public bool IsRepeatable { get; init; }
}

/// <summary>A field of a type, an input field, an argument, or a root operation of a schema.</summary>
internal sealed class GraphQLField(string name, YamlSpan place, GraphQLType type)
{
	public string Name { get; } = name;

	/// <summary>The place of the name.</summary>
	public YamlSpan Place { get; } = place;

	public GraphQLType Type { get; } = type;

	public string? Description { get; init; }

	/// <summary>The arguments of a field of an object type or an interface.</summary>
	public IReadOnlyList<GraphQLField> Arguments { get; init; } = [];

	/// <summary>The default of an argument or an input field, or <c>null</c> when it has none.</summary>
	public GraphQLValue? Default { get; init; }

	public IReadOnlyList<GraphQLDirective> Directives { get; init; } = [];
}

internal sealed class GraphQLEnumValue(string name, YamlSpan place)
{
	public string Name { get; } = name;

	/// <summary>The place of the name.</summary>
	public YamlSpan Place { get; } = place;

	public string? Description { get; init; }

	public IReadOnlyList<GraphQLDirective> Directives { get; init; } = [];
}

/// <summary>A use of a type.</summary>
internal sealed class GraphQLType(string name, string text, YamlSpan place)
{
	/// <summary>The named type under the lists and the <c>!</c>.</summary>
	public string Name { get; } = name;

	/// <summary>The type with its lists and its <c>!</c> and without space, such as <c>[Order!]!</c>.</summary>
	public string Text { get; } = text;

	/// <summary>The place of <see cref="Name"/>.</summary>
	public YamlSpan Place { get; } = place;
}

/// <summary>A directive applied to a definition, a field, an argument or an enum value.</summary>
internal sealed class GraphQLDirective(string name, IReadOnlyList<GraphQLArgument> arguments)
{
	/// <summary>The name without the <c>@</c>.</summary>
	public string Name { get; } = name;

	public IReadOnlyList<GraphQLArgument> Arguments { get; } = arguments;
}

/// <summary>An argument that an applied directive gives.</summary>
internal sealed class GraphQLArgument(string name, GraphQLValue value)
{
	public string Name { get; } = name;

	public GraphQLValue Value { get; } = value;
}

/// <summary>A constant value.</summary>
internal sealed class GraphQLValue(string text, string? content)
{
	/// <summary>The value as GraphQL writes it on one line, such as <c>{first: 10, after: "a"}</c>.</summary>
	public string Text { get; } = text;

	/// <summary>What a string holds, without its quotes and escapes, or <c>null</c> for any other value.</summary>
	public string? Content { get; } = content;
}
