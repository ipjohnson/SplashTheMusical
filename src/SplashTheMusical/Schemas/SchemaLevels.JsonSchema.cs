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
			Preview = Join(null, Bounds(schema), Description(schema)),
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
		jsonSchema ? Join(SchemaKeywords.Condition(member), Bounds(member), Description(member)) : Description(member);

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

	private static string? NeedsText(List<string>? needs) => needs is null ? null : "needs " + string.Join(", ", needs);

	/// <summary>A row for each field of <paramref name="needs"/>, for a row that has no room for them.</summary>
	private static List<LevelRow>? NeedsRows(List<string>? needs)
	{
		if (needs is null)
		{
			return null;
		}

		var rows = new List<LevelRow>(needs.Count);
		foreach (var name in needs)
		{
			rows.Add(new LevelRow { Name = "needs", Preview = name });
		}

		return rows;
	}

	/// <summary>
	/// The constraints a row shows for a schema: its own, or those of the schema that it only wraps, and then, after
	/// <c>each</c>, those of an array's items. A schema the row refers to shows its own on its level.
	/// </summary>
	/// <param name="whole">Whether a long pattern is whole, and not cut after <see cref="SchemaKeywords.MaxPattern"/> characters.</param>
	private string? Bounds(MermaidValue? schema, bool whole = false, int depth = 0)
	{
		if (depth > SchemaReferences.MaxHops)
		{
			return null;
		}

		var core = Core(schema, out _);
		var inner = SchemaOf(core) is null ? references.Deref(core) : null;
		var own = SchemaKeywords.Constraints(schema, whole) ?? SchemaKeywords.Constraints(inner, whole);
		var items = inner is { Kind: MermaidValueKind.Mapping } && SchemaKeywords.IsArray(inner) && SchemaKeywords.Prefix(inner).Count == 0
			? Bounds(SchemaKeywords.Rest(inner), whole, depth + 1)
			: null;
		if (items is null)
		{
			return own;
		}

		var each = items.StartsWith("each ", StringComparison.Ordinal) ? items : "each " + items;
		return own is null ? each : $"{own}, {each}";
	}

	/// <summary>
	/// Whether <paramref name="row"/> opens nothing and cuts what it shows of the fields <paramref name="schema"/> needs
	/// and of its constraints, so it opens a level that shows them whole.
	/// </summary>
	/// <param name="whole">Whether the row shows a long pattern whole.</param>
	private bool IsCut(LevelRow row, List<string>? needs, MermaidValue? schema, bool whole = false)
	{
		if (!jsonSchema || row.Kind != LevelRowKind.Leaf || Join(NeedsText(needs), Bounds(schema, whole), null) is not { } shown)
		{
			return false;
		}

		return (!whole && Bounds(schema) != Bounds(schema, whole: true)) || !LevelRenderer.ShowsWhole(row, shown, _frame);
	}

	/// <summary>
	/// Adds a row for each field that the schema requires, or that requires others, and does not describe, as a schema
	/// that extends another may do.
	/// </summary>
	private void AddUndescribed(string title, Parts parts, List<LevelRow> rows, HashSet<LevelRow> fields)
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

			var needs = parts.Needs.GetValueOrDefault(name);
			LevelRow Row(Func<Level>? child) => new()
			{
				Name = name,
				Preview = NeedsText(needs),
				Flags = parts.Required.Contains(name) ? LevelRowFlags.Required : LevelRowFlags.None,
				Child = child,
			};

			var row = Row(null);
			if (IsCut(row, needs, null))
			{
				row = Row(() => new Level { Title = $"{title}.{name}", Crumb = name, Rows = NeedsRows(needs) ?? [] });
			}

			rows.Add(row);
			fields.Add(row);
		}
	}

	/// <summary>
	/// Adds the row <c>value</c> of a schema that lists no fields: its type and constraints, or a row per value of its
	/// enum. An array has the row before those of its items when it has constraints. A <c>$ref</c> out of the document adds
	/// the row with its badge.
	/// </summary>
	private void AddValue(MermaidValue? schema, MermaidValue? resolved, Parts parts, List<LevelRow> rows)
	{
		if (resolved is null)
		{
			var badges = new List<LevelMark>(1);
			AddExternal(badges, schema);
			rows.Add(new LevelRow { Name = Value, Type = TypeOf(schema), Badges = badges });
			return;
		}

		if (parts.Fields.Count + parts.Others.Count > 0 && SchemaKeywords.PatternOf(resolved) is null)
		{
			return;
		}

		if (rows.Count > 0)
		{
			if (SchemaKeywords.Constraints(resolved) is not null || (parts.Items.Count == 0 && IsScalar(resolved)))
			{
				rows.InsertRange(0, BoundedRows(new LevelRow { Name = Value, Type = TypeOf(resolved), Chips = parts.Items.Count == 0 ? Values(resolved) : [] }, resolved));
			}

			return;
		}

		var values = ValueRows(resolved);
		var bounded = SchemaKeywords.Constraints(resolved) is null ? references.Deref(Core(resolved, out _)) ?? resolved : resolved;
		if (values.Count == 1 && values[0].Name == Value && values[0].Type is not null)
		{
			rows.AddRange(BoundedRows(values[0], bounded));
			return;
		}

		if (SchemaKeywords.Constraints(bounded) is not null)
		{
			rows.AddRange(BoundedRows(new LevelRow { Name = Value, Type = TypeOf(resolved) }, bounded));
		}

		rows.AddRange(values);
	}

	/// <summary>
	/// <paramref name="value"/> with the constraints of <paramref name="schema"/>, whole. When the row has no room for them,
	/// it has none, and a row for each keyword follows it, with a long pattern over as many rows as it needs.
	/// </summary>
	private List<LevelRow> BoundedRows(LevelRow value, MermaidValue schema)
	{
		if (SchemaKeywords.Constraints(schema, whole: true) is not { } whole)
		{
			return [value];
		}

		var row = new LevelRow { Name = value.Name, Type = value.Type, Chips = value.Chips, Preview = whole };
		if (LevelRenderer.ShowsWhole(row, whole, _frame))
		{
			return [row];
		}

		var rows = new List<LevelRow> { value };
		foreach (var (keyword, text) in SchemaKeywords.EachConstraint(schema))
		{
			var name = keyword;
			foreach (var line in LevelRenderer.Lines(keyword, text, _frame))
			{
				rows.Add(new LevelRow { Name = name, Preview = line });
				name = "";
			}
		}

		return rows;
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
	/// <c>true</c>, when the array is a plain one of inline objects. Objects with a pattern that a row cuts keep the row
	/// <c>items</c>, which opens it.
	/// </summary>
	private bool CollectItems(MermaidValue array, string title, Parts parts, int depth)
	{
		var prefix = SchemaKeywords.Prefix(array);
		var rest = SchemaKeywords.Rest(array);
		var contains = array["contains"];
		if (prefix.Count == 0 && contains is null && SchemaOf(rest) is null && IsStructured(rest) && !SchemaKeywords.CutsPattern(rest))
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
		LevelRow Row(Func<Level>? child) => new()
		{
			Name = word,
			Key = key,
			Chips = named is null ? Values(references.Deref(schema)) : [],
			Badges = badges,
			Type = TypeOf(schema),
			Preview = named is null ? MemberPreview(references.Deref(schema)) : null,
			Reference = named,
			Child = child,
		};

		Level Open() => Inline($"{title}.{key}", key, schema);
		var made = Row(named is null && IsStructured(schema) ? Open : null);
		parts.Conditions.Add(IsCut(made, null, schema) ? Row(Open) : made);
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
