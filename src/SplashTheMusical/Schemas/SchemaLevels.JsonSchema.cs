using SplashTheMusical.Levels;

namespace SplashTheMusical.Schemas;

// What the levels of a JSON Schema show and those of an OpenAPI spec leave out.
internal sealed partial class SchemaLevels
{
	/// <summary>The badge of a row whose <c>$ref</c> leaves the document.</summary>
	public const string External = "external";

	private const string Any = "any";

	/// <summary>The level of a document's root schema, with <paramref name="after"/> after its own rows.</summary>
	public Level Root(string title, MermaidValue schema, IReadOnlyList<LevelRow> after) => Level(title, null, schema, after);

	/// <summary>Whether a schema says nothing of its value, or no more than that it is an object, so its level has nothing to list.</summary>
	public bool IsSilent(MermaidValue schema) =>
		references.Deref(schema) is { Kind: MermaidValueKind.Mapping } resolved && !IsStructured(resolved)
		&& resolved["enum"] is null && resolved["const"] is null && SchemaKeywords.Constraints(resolved) is null
		&& TypeOf(resolved) is Any or "object";

	/// <summary>The row of a schema named <paramref name="name"/> in a list of named schemas, where its key is <paramref name="key"/>.</summary>
	public LevelRow DefinitionRow(string key, string name, MermaidValue schema)
	{
		var badges = new List<LevelMark>(1);
		AddExternal(badges, schema);
		return new LevelRow
		{
			Name = key,
			Chips = Values(references.Deref(schema)),
			Badges = badges,
			Type = TypeOf(schema),
			Preview = Join(null, SchemaKeywords.Constraints(schema), Description(schema)),
			Reference = name,
		};
	}

	private string? Description(MermaidValue? schema) =>
		SchemaValues.FirstLine(SchemaValues.Get(schema, "description")) ?? (jsonSchema ? SchemaValues.FirstLine(SchemaValues.Get(schema, "title")) : null);

	// The title is no note under itself.
	private string? NoteOf(string title, MermaidValue? schema, MermaidValue? resolved)
	{
		var note = (jsonSchema ? Description(schema) : null) ?? Description(resolved);
		return jsonSchema && note == title ? null : note;
	}

	private string? MemberPreview(MermaidValue? member) =>
		jsonSchema ? Join(SchemaKeywords.Condition(member), SchemaKeywords.Constraints(member), Description(member)) : Description(member);

	private static string? Join(string? first, string? second, string? third)
	{
		var text = first;
		if (second is not null)
		{
			text = text is null ? second : $"{text}, {second}";
		}

		return third is null ? text : text is null ? third : $"{text} · {third}";
	}

	/// <summary>Adds the badge <see cref="External"/> for a schema, or an array's items, whose <c>$ref</c> leaves the document.</summary>
	private void AddExternal(List<LevelMark> badges, MermaidValue? schema)
	{
		if (!jsonSchema || schema is not { Kind: MermaidValueKind.Mapping })
		{
			return;
		}

		var reference = SchemaReferences.RefOf(schema);
		if (reference is null && SchemaKeywords.IsArray(schema))
		{
			reference = SchemaReferences.RefOf(SchemaKeywords.Rest(schema));
		}

		if (reference is not null && references.Resolve(reference) is null)
		{
			badges.Add(new LevelMark(External, LevelTone.Amber));
		}
	}

	private static string? NeedsOf(Parts parts, string name) =>
		parts.Needs.TryGetValue(name, out var needs) ? "needs " + string.Join(", ", needs) : null;

	/// <summary>
	/// Adds a row for each field that the schema requires, or that requires others, and does not describe, as a schema
	/// that extends another may do.
	/// </summary>
	private static void AddUndescribed(Parts parts, List<LevelRow> rows, HashSet<LevelRow> fields)
	{
		var names = new List<string>();
		foreach (var name in parts.Required)
		{
			names.Add(name);
		}

		foreach (var name in parts.Needs.Keys)
		{
			if (!parts.Required.Contains(name))
			{
				names.Add(name);
			}
		}

		foreach (var name in names)
		{
			if (parts.Fields.Exists(f => f.Name == name))
			{
				continue;
			}

			var row = new LevelRow
			{
				Name = name,
				Preview = NeedsOf(parts, name),
				Flags = parts.Required.Contains(name) ? LevelRowFlags.Required : LevelRowFlags.None,
			};
			rows.Add(row);
			fields.Add(row);
		}
	}

	/// <summary>
	/// Adds the row <c>value</c> of a schema that lists no fields and no items: its type and constraints, or a row per
	/// value of its enum. A <c>$ref</c> out of the document adds the row with its badge.
	/// </summary>
	private void AddValue(MermaidValue? schema, MermaidValue? resolved, Parts parts, List<LevelRow> rows)
	{
		if (parts.Fields.Count + parts.Others.Count + parts.Items.Count > 0)
		{
			return;
		}

		if (resolved is null)
		{
			var badges = new List<LevelMark>(1);
			AddExternal(badges, schema);
			rows.Add(new LevelRow { Name = "value", Type = TypeOf(schema), Badges = badges });
			return;
		}

		if (rows.Count == 0)
		{
			rows.AddRange(ValueRows(resolved));
		}
		else if (IsScalar(resolved))
		{
			rows.Insert(0, new LevelRow { Name = "value", Type = TypeOf(resolved), Chips = Values(resolved), Preview = SchemaKeywords.Constraints(resolved) });
		}
	}

	private static bool IsScalar(MermaidValue schema)
	{
		if (schema.Kind != MermaidValueKind.Mapping)
		{
			return false;
		}

		var types = SchemaKeywords.Types(schema);
		return types.Count > 0 && !types.Contains("object") && !types.Contains("array");
	}

	/// <summary>
	/// Gathers an array's items. The items' own fields are gathered in place of a row <c>items</c>, and it returns
	/// <c>true</c>, when the array is a plain one of inline objects.
	/// </summary>
	private bool CollectItems(MermaidValue array, string title, Parts parts, int depth)
	{
		var prefix = SchemaKeywords.Prefix(array);
		var rest = SchemaKeywords.Rest(array);
		var contains = array["contains"];
		if (prefix.Count == 0 && contains is null && SchemaOf(rest) is null && IsStructured(rest))
		{
			Collect(rest, title, parts, depth + 1);
			return true;
		}

		for (var i = 0; i < prefix.Count; i++)
		{
			Put(parts.Items, JsNumber.ToString(i), prefix[i]);
		}

		if (rest is not null || (prefix.Count == 0 && contains is null))
		{
			Put(parts.Items, "items", rest ?? MermaidValue.True);
		}

		if (array["unevaluatedItems"] is { Kind: MermaidValueKind.Mapping } unevaluated)
		{
			Put(parts.Items, "unevaluatedItems", unevaluated);
		}

		if (contains is not null)
		{
			Put(parts.Items, "contains", contains);
		}

		return false;
	}

	private static void CollectPatterns(MermaidValue schema, Parts parts)
	{
		if (schema["patternProperties"] is { Kind: MermaidValueKind.Mapping } patterns)
		{
			foreach (var (pattern, property) in patterns.Entries)
			{
				Put(parts.Others, $"/{pattern}/", property);
			}
		}
	}

	private void CollectKeywords(MermaidValue schema, string title, Parts parts)
	{
		if (schema["unevaluatedProperties"] is { Kind: MermaidValueKind.Mapping } unevaluated)
		{
			Put(parts.Others, "unevaluatedProperties", unevaluated);
		}

		if (schema["propertyNames"] is { Kind: MermaidValueKind.Mapping } names)
		{
			Put(parts.Others, "propertyNames", names);
		}

		// then and else mean nothing without if.
		if (schema["if"] is { } condition)
		{
			AddCondition(parts, title, "if", condition);
			AddCondition(parts, title, "then", schema["then"]);
			AddCondition(parts, title, "else", schema["else"]);
		}

		AddCondition(parts, title, "not", schema["not"]);
		CollectDependencies(schema["dependentRequired"], title, parts);
		CollectDependencies(schema["dependentSchemas"], title, parts);
		CollectDependencies(schema["dependencies"], title, parts);
	}

	// Before draft 2019-09, dependencies holds both the lists of dependentRequired and the schemas of dependentSchemas.
	private void CollectDependencies(MermaidValue? dependencies, string title, Parts parts)
	{
		if (dependencies is not { Kind: MermaidValueKind.Mapping })
		{
			return;
		}

		foreach (var (name, dependency) in dependencies.Entries)
		{
			if (dependency.Kind != MermaidValueKind.Sequence)
			{
				AddCondition(parts, title, "if " + name, dependency);
				continue;
			}

			var needs = SchemaKeywords.Names(dependency);
			if (needs.Count == 0)
			{
				continue;
			}

			if (parts.Needs.TryGetValue(name, out var known))
			{
				known.AddRange(needs);
			}
			else
			{
				parts.Needs.Add(name, needs);
			}
		}
	}

	private void AddCondition(Parts parts, string title, string word, MermaidValue? schema)
	{
		if (schema is null)
		{
			return;
		}

		var count = 1;
		foreach (var row in parts.Conditions)
		{
			if (row.Name == word)
			{
				count++;
			}
		}

		var key = count == 1 ? word : $"{word} {JsNumber.ToString(count)}";
		var named = SchemaOf(schema);
		var badges = new List<LevelMark>(1);
		AddExternal(badges, schema);
		parts.Conditions.Add(new LevelRow
		{
			Name = word,
			Key = key,
			Chips = named is null ? Values(references.Deref(schema)) : [],
			Badges = badges,
			Type = TypeOf(schema),
			Preview = named is null ? MemberPreview(references.Deref(schema)) : null,
			Reference = named,
			Child = named is null && IsStructured(schema) ? () => Inline($"{title}.{key}", key, schema) : null,
		});
	}

	private string? JsonSchemaOf(MermaidValue? schema)
	{
		if (schema is not { Kind: MermaidValueKind.Mapping })
		{
			return null;
		}

		if (OwnName(schema) is { } own)
		{
			return own;
		}

		return SchemaReferences.RefOf(schema) is null && SchemaKeywords.IsArray(schema) && SchemaKeywords.Prefix(schema).Count == 0
			&& SchemaKeywords.Rest(schema) is { Kind: MermaidValueKind.Mapping } items
			? OwnName(items)
			: null;
	}

	private string? OwnName(MermaidValue schema) => names.NameOf(SchemaReferences.RefOf(schema)) ?? names.NameOfValue(schema);

	private bool HasRows(MermaidValue schema, int depth) =>
		SchemaKeywords.DescribesFields(schema)
		|| (SchemaKeywords.IsArray(schema)
			&& (SchemaKeywords.Prefix(schema).Count > 0 || schema["contains"] is not null || IsStructured(SchemaKeywords.Rest(schema), depth + 1)));

	/// <summary>
	/// The type of a schema with each type of a list, such as <c>string | integer</c>, a tuple as
	/// <c>[number, number]</c>, and <c>any</c> and <c>never</c> for the schemas <c>true</c> and <c>false</c>.
	/// </summary>
	private string? JsonTypeOf(MermaidValue schema, int depth)
	{
		if (schema.Kind == MermaidValueKind.Boolean)
		{
			return schema.Boolean ? Any : "never";
		}

		if (schema.Kind != MermaidValueKind.Mapping)
		{
			return null;
		}

		var types = SchemaKeywords.Types(schema);
		if (types.Count == 0)
		{
			if (schema["type"] is not null)
			{
				return "null";
			}

			if (!SchemaKeywords.IsArray(schema))
			{
				return UntypedOf(schema, depth);
			}

			types.Add("array");
		}

		for (var i = 0; i < types.Count; i++)
		{
			if (types[i] == "array")
			{
				types[i] = ArrayTypeOf(schema, depth);
			}
		}

		return string.Join(" | ", types);
	}

	private string? UntypedOf(MermaidValue schema, int depth)
	{
		if (schema["properties"] is not null || schema["patternProperties"] is not null || schema["additionalProperties"] is { Kind: MermaidValueKind.Mapping })
		{
			return "object";
		}

		foreach (var combiner in Combiners)
		{
			if (schema[combiner] is { Kind: MermaidValueKind.Sequence } parts && parts.Items.Count > 0)
			{
				return parts.Items.Count == 1 ? TypeOf(parts.Items[0], depth + 1) : combiner;
			}
		}

		return schema["enum"] is not null || schema["const"] is not null || SchemaKeywords.DescribesFields(schema) ? null : Any;
	}

	private string ArrayTypeOf(MermaidValue schema, int depth)
	{
		var prefix = SchemaKeywords.Prefix(schema);
		if (prefix.Count > 0)
		{
			var parts = new List<string>(prefix.Count);
			foreach (var item in prefix)
			{
				parts.Add(TypeOf(item, depth + 1) ?? Any);
			}

			return $"[{string.Join(", ", parts)}]";
		}

		var type = TypeOf(Core(SchemaKeywords.Rest(schema), out var nullable), depth + 1) ?? Any;
		if (nullable)
		{
			type += " | null";
		}

		return type.Contains(" | ", StringComparison.Ordinal) ? $"({type})[]" : type + "[]";
	}
}
