using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>
/// The definitions of a <see cref="GraphQLDocument"/>, each with what its extensions add, and the types its operations
/// start from. What the GraphQL specification refuses and a level can still show, such as a type that is not defined, is
/// a warning.
/// </summary>
internal sealed class GraphQLSchema
{
	/// <summary>The word of a root operation, with the type it has in a schema with no <c>schema { ... }</c>.</summary>
	private static readonly (string Operation, string Type)[] DefaultOperations = BuildDefaultOperations();

	private readonly Dictionary<string, GraphQLDefinition> _byKey = new(StringComparer.Ordinal);
	private readonly List<GraphQLDefinition> _definitions = [];
	private readonly List<GraphQLField> _operations = [];
	private readonly DiagramParseContext _context;

	private GraphQLSchema(DiagramParseContext context)
	{
		_context = context;
	}

	public string? Description { get; private set; }

	/// <summary>The directives applied to the schema itself.</summary>
	public IReadOnlyList<GraphQLDirective> Directives { get; private set; } = [];

	/// <summary>The root operations, queries first, such as <c>query</c> with the type <c>Query</c>.</summary>
	public IReadOnlyList<GraphQLField> Operations => _operations;

	/// <summary>The types and the directives, each once, in the order of the text.</summary>
	public IReadOnlyList<GraphQLDefinition> Definitions => _definitions;

	private static (string Operation, string Type)[] BuildDefaultOperations() =>
		[("query", "Query"), ("mutation", "Mutation"), ("subscription", "Subscription")];

	/// <summary>The schema of <paramref name="definitions"/>, with its warnings in <paramref name="context"/>.</summary>
	public static GraphQLSchema Of(IReadOnlyList<GraphQLDefinition> definitions, DiagramParseContext context)
	{
		var schema = new GraphQLSchema(context);
		var keys = new List<string>();
		var parts = new Dictionary<string, List<GraphQLDefinition>>(StringComparer.Ordinal);
		foreach (var definition in definitions)
		{
			var key = KeyOf(definition);
			if (!parts.TryGetValue(key, out var same))
			{
				same = [];
				parts.Add(key, same);
				keys.Add(key);
			}

			same.Add(definition);
		}

		GraphQLDefinition? root = null;
		foreach (var key in keys)
		{
			var merged = schema.Merge(parts[key]);
			if (merged.Kind == GraphQLKind.Schema)
			{
				root = merged;
			}
			else
			{
				schema._byKey.Add(key, merged);
				schema._definitions.Add(merged);
			}
		}

		schema.AddOperations(root);
		schema.CheckNames();
		return schema;
	}

	/// <summary>The type of <paramref name="name"/>, or <c>null</c> for one that GraphQL itself defines or none does.</summary>
	public GraphQLDefinition? TypeOf(string name) => _byKey.TryGetValue(name, out var definition) ? definition : null;

	/// <summary>Whether the source or GraphQL itself defines the type <paramref name="name"/>.</summary>
	public bool Defines(string name) => _byKey.ContainsKey(name) || IsBuiltIn(name);

	/// <summary>The name of a type, a directive's with its <c>@</c>, which no type has, and an empty text for the schema.</summary>
	public static string KeyOf(GraphQLDefinition definition) =>
		definition.Kind == GraphQLKind.Directive ? "@" + definition.Name : definition.Name;

	/// <summary>The keyword of <paramref name="kind"/>.</summary>
	public static string WordOf(GraphQLKind kind) => kind switch
	{
		GraphQLKind.Schema => "schema",
		GraphQLKind.Scalar => "scalar",
		GraphQLKind.Object => "type",
		GraphQLKind.Interface => "interface",
		GraphQLKind.Union => "union",
		GraphQLKind.Enum => "enum",
		GraphQLKind.Input => "input",
		_ => "directive",
	};

	// GraphQL keeps the names that start with two underscores for its introspection, such as __Type.
	private static bool IsBuiltIn(string name) =>
		name is "Int" or "Float" or "String" or "Boolean" or "ID" || name.StartsWith("__", StringComparison.Ordinal);

	/// <summary>The first definition of <paramref name="parts"/>, which have one name, with what each extension of its kind adds.</summary>
	private GraphQLDefinition Merge(List<GraphQLDefinition> parts)
	{
		var first = parts[0];
		foreach (var part in parts)
		{
			if (!part.IsExtension)
			{
				first = part;
				break;
			}
		}

		var key = KeyOf(first);
		var isRoot = first.Kind == GraphQLKind.Schema;
		var named = isRoot ? "The schema" : $"The {WordOf(first.Kind)} '{key}'";
		var owner = isRoot ? "the schema" : $"'{key}'";
		if (first.IsExtension && !isRoot && !IsBuiltIn(key))
		{
			Warn($"{named} is extended and not defined in this source, so only what it is extended with is drawn.", first.Place);
		}

		var interfaces = new Distinct<GraphQLType>(this, "interface", owner, t => t.Name, t => t.Place);
		var fields = new Distinct<GraphQLField>(this, isRoot ? "operation" : "field", owner, f => f.Name, f => f.Place);
		var members = new Distinct<GraphQLType>(this, "type", owner, t => t.Name, t => t.Place);
		var values = new Distinct<GraphQLEnumValue>(this, "value", owner, v => v.Name, v => v.Place);
		var directives = new List<GraphQLDirective>();
		Add(first);
		foreach (var part in parts)
		{
			if (ReferenceEquals(part, first))
			{
				continue;
			}

			if (!part.IsExtension)
			{
				Warn($"{named} is already defined above, so this definition is not drawn.", part.Place);
			}
			else if (part.Kind != first.Kind)
			{
				Warn($"'{key}' is defined with the keyword '{WordOf(first.Kind)}' and not '{WordOf(part.Kind)}', so this extension is not drawn.", part.Place);
			}
			else
			{
				Add(part);
			}
		}

		return new GraphQLDefinition(first.Kind, first.Name, first.Place, first.IsExtension)
		{
			Description = first.Description,
			Interfaces = interfaces.Items,
			Directives = directives,
			Fields = fields.Items,
			Arguments = DistinctArguments(first.Arguments, owner),
			Members = members.Items,
			Values = values.Items,
			Locations = first.Locations,
			IsRepeatable = first.IsRepeatable,
		};

		void Add(GraphQLDefinition part)
		{
			_context.Checkpoint.Check(part.Place.Line, part.Place.Column);
			interfaces.Add(part.Interfaces);
			members.Add(part.Members);
			values.Add(part.Values);
			directives.AddRange(part.Directives);
			foreach (var field in part.Fields)
			{
				var arguments = DistinctArguments(field.Arguments, $"'{field.Name}'");
				fields.Add(arguments.Count == field.Arguments.Count ? field : new GraphQLField(field.Name, field.Place, field.Type)
				{
					Description = field.Description,
					Arguments = arguments,
					Default = field.Default,
					Directives = field.Directives,
				});
			}
		}
	}

	private IReadOnlyList<GraphQLField> DistinctArguments(IReadOnlyList<GraphQLField> arguments, string owner)
	{
		if (arguments.Count < 2)
		{
			return arguments;
		}

		var distinct = new Distinct<GraphQLField>(this, "argument", owner, a => a.Name, a => a.Place);
		distinct.Add(arguments);
		return distinct.Items;
	}

	private void AddOperations(GraphQLDefinition? root)
	{
		Description = root?.Description;
		Directives = root?.Directives ?? [];
		var given = root?.Fields ?? [];
		foreach (var (operation, type) in DefaultOperations)
		{
			GraphQLField? found = null;
			foreach (var field in given)
			{
				if (field.Name == operation)
				{
					found = field;
				}
			}

			// An extension alone, such as one that links a federation's directives, leaves the types their usual names.
			if (found is null && root is not { IsExtension: false } && TypeOf(type) is { Kind: GraphQLKind.Object } usual)
			{
				found = new GraphQLField(operation, usual.Place, new GraphQLType(type, type, usual.Place));
			}

			if (found is not null)
			{
				_operations.Add(found);
			}
		}
	}

	/// <summary>Warns of each type that is used and not defined, at its first use.</summary>
	private void CheckNames()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		CheckFields(_operations, seen);
		foreach (var definition in _definitions)
		{
			CheckTypes(definition.Interfaces, seen);
			CheckTypes(definition.Members, seen);
			CheckFields(definition.Arguments, seen);
			CheckFields(definition.Fields, seen);
		}
	}

	private void CheckFields(IReadOnlyList<GraphQLField> fields, HashSet<string> seen)
	{
		foreach (var field in fields)
		{
			CheckFields(field.Arguments, seen);
			CheckType(field.Type, seen);
		}
	}

	private void CheckTypes(IReadOnlyList<GraphQLType> types, HashSet<string> seen)
	{
		foreach (var type in types)
		{
			CheckType(type, seen);
		}
	}

	private void CheckType(GraphQLType type, HashSet<string> seen)
	{
		if (!Defines(type.Name) && seen.Add(type.Name))
		{
			Warn($"The type '{type.Name}' is not defined in this source, so a row of it opens nothing.", type.Place);
		}
	}

	private void Warn(string message, YamlSpan place) =>
		_context.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, place.Line, place.Column) { Length = place.Length });

	/// <summary>The items that are there once by their name. One that repeats a name is a warning and is left out.</summary>
	/// <param name="what">What a warning calls an item, such as <c>field</c>.</param>
	/// <param name="owner">What a warning says the items belong to, such as <c>'Order'</c>.</param>
	private sealed class Distinct<T>(GraphQLSchema schema, string what, string owner, Func<T, string> name, Func<T, YamlSpan> place)
	{
		private readonly HashSet<string> _names = new(StringComparer.Ordinal);
		private readonly List<T> _items = [];

		public IReadOnlyList<T> Items => _items;

		public void Add(IReadOnlyList<T> items)
		{
			foreach (var item in items)
			{
				Add(item);
			}
		}

		public void Add(T item)
		{
			if (_names.Add(name(item)))
			{
				_items.Add(item);
			}
			else
			{
				schema.Warn($"The {what} '{name(item)}' of {owner} is already there, so this one is not drawn.", place(item));
			}
		}
	}
}
