using SplashTheMusical.Levels;

namespace SplashTheMusical.Schemas;

/// <summary>
/// Maps a schema onto a level of its fields, and gives the type a row shows for a schema and the name of the schema a
/// row refers to.
/// </summary>
/// <remarks>
/// <para>
/// A field's row shows its name, a <c>*</c> when the schema requires it, its type, <c>R</c> when it is readOnly and
/// <c>W</c> when it is writeOnly. A nullable type, as <c>nullable: true</c>, <c>type: [string, 'null']</c> or
/// a <c>oneOf</c> of a schema and <c>type: 'null'</c> write it, is drawn as <c>User┃null</c>. A deprecated field
/// is struck through, and the values of an enum are chips. A primitive's <c>format</c> follows its type, as in
/// <c>string &lt;date-time&gt;</c>.
/// </para>
/// <para>
/// A field that references a schema <paramref name="names"/> names, or is an array of one, refers to it, so a cycle such
/// as <c>Step.plan</c> to <c>Plan</c> is one more level. A field whose schema is an inline object, array of objects or
/// composition drills to a level of its own.
/// </para>
/// <para>
/// The members of <c>allOf</c>, <c>oneOf</c> and <c>anyOf</c> are rows that read <c>and</c>, <c>or</c> and
/// <c>and/or</c>, before the fields. An inline member of <c>allOf</c> adds its fields to the level instead, as the
/// schema it is part of has them. Under a discriminator each member's row has a badge of the value that selects it,
/// from the mapping or else the schema's name, and the field the discriminator names has the badge
/// <c>discriminator</c>.
/// </para>
/// <para>
/// A level with fields has the switch of <paramref name="filters"/>. It shows the filter <see cref="SchemaFilter.All"/>
/// first, or else the first one. The rows of members show under every filter.
/// </para>
/// <para>
/// With <paramref name="jsonSchema"/> the levels also show what JSON Schema has and an OpenAPI spec's levels leave out:
/// the constraints of a schema, each type of a list, boolean schemas, tuples, <c>patternProperties</c>,
/// <c>unevaluatedProperties</c>, <c>propertyNames</c>, <c>contains</c>, <c>if</c> with its <c>then</c> and <c>else</c>,
/// <c>not</c>, <c>dependentRequired</c> and <c>dependentSchemas</c>, required fields the schema does not describe, and
/// a <c>$ref</c> out of the document. docs/json-schema.md gives each one's drawing. A row that opens nothing and has no
/// room in <paramref name="frame"/> for its constraints opens a level that shows them whole. The frame is
/// <see cref="LevelFrame.Default"/> when none is given.
/// </para>
/// </remarks>
internal sealed partial class SchemaLevels(SchemaReferences references, SchemaNames names, IReadOnlyList<SchemaFilter> filters, bool jsonSchema = false, LevelFrame? frame = null)
{
	public const string Discriminator = "discriminator";

	/// <summary>The name of the row of a schema that describes one value and no fields.</summary>
	private const string Value = "value";

	private static readonly string[] Combiners = BuildCombiners();

	private static readonly string[] Words = BuildWords();

	private readonly LevelFrame _frame = frame ?? LevelFrame.Default;

	private static string[] BuildCombiners() => ["allOf", "oneOf", "anyOf"];

	private static string[] BuildWords() => ["and", "or", "and/or"];

	/// <summary>
	/// Adds a definition of each named schema to <paramref name="tree"/>, which a row's <see cref="LevelRow.Reference"/>
	/// names.
	/// </summary>
	public void Define(LevelTree tree) => names.Define(tree, Named);

	/// <summary>The level of the schema named <paramref name="name"/>.</summary>
	public Level Named(string name, MermaidValue schema) => Level(name, null, schema);

	/// <summary>The level of an inline schema, such as a field's object, titled <paramref name="title"/>.</summary>
	public Level Inline(string title, string? crumb, MermaidValue? schema) => Level(title, crumb, schema);

	private Level Level(string title, string? crumb, MermaidValue? schema, IReadOnlyList<LevelRow>? after = null)
	{
		var resolved = references.Deref(schema);
		var parts = new Parts();
		Collect(resolved, title, parts, 0);
		var rows = new List<LevelRow>(parts.Members.Count + parts.Fields.Count + 1);
		rows.AddRange(parts.Members);
		var fields = new HashSet<LevelRow>();
		var discriminator = PropertyOf(parts.Discriminator);
		foreach (var item in parts.Items)
		{
			rows.Add(FieldRow(title, item.Name, item.Schema, false, false, whole: true));
		}

		foreach (var field in parts.Fields)
		{
			var row = FieldRow(title, field.Name, field.Schema, parts.Required.Contains(field.Name), field.Name == discriminator, parts.Needs.GetValueOrDefault(field.Name));
			rows.Add(row);
			fields.Add(row);
		}

		foreach (var other in parts.Others)
		{
			var row = FieldRow(title, other.Name, other.Schema, false, false);
			rows.Add(row);
			fields.Add(row);
		}

		if (jsonSchema)
		{
			AddUndescribed(title, parts, rows, fields);
			rows.AddRange(parts.Conditions);
			AddValue(schema, resolved, parts, rows);
		}
		else if (rows.Count == 0 && resolved is { Kind: MermaidValueKind.Mapping } primitive && primitive["properties"] is null
			&& ((TypeName(primitive) is { } type && type != "object") || primitive["enum"] is not null))
		{
			rows.AddRange(ValueRows(primitive));
		}

		if (after is not null)
		{
			rows.AddRange(after);
		}

		return new Level
		{
			Title = title,
			Crumb = crumb,
			Note = NoteOf(title, schema, resolved),
			Rows = rows,
			Schema = schema,
			Filters = fields.Count > 0 ? Filters(fields) : [],
			DefaultFilter = fields.Count > 0 ? DefaultFilter() : 0,
		};
	}

	/// <summary>The switch of a level whose rows in <paramref name="fields"/> are fields, and whose other rows show under each filter.</summary>
	private List<LevelFilter> Filters(HashSet<LevelRow> fields)
	{
		var made = new List<LevelFilter>(filters.Count);
		foreach (var filter in filters)
		{
			made.Add(new LevelFilter(filter.Name, row => !fields.Contains(row) || filter.Keeps(row.Flags)));
		}

		return made;
	}

	private int DefaultFilter()
	{
		for (var i = 0; i < filters.Count; i++)
		{
			if (filters[i].Name == SchemaFilter.AllName)
			{
				return i;
			}
		}

		return 0;
	}

	/// <summary>What a schema's level lists, gathered through an array's items and the inline members of <c>allOf</c>.</summary>
	private void Collect(MermaidValue? schema, string title, Parts parts, int depth)
	{
		var resolved = references.Deref(schema);
		if (resolved is not { Kind: MermaidValueKind.Mapping } || depth > SchemaReferences.MaxHops)
		{
			return;
		}

		if (jsonSchema)
		{
			if (SchemaKeywords.IsArray(resolved) && resolved["properties"] is null && CollectItems(resolved, title, parts, depth))
			{
				return;
			}
		}
		else if (TypeName(resolved) == "array" && resolved["properties"] is null)
		{
			var items = resolved["items"];
			if (SchemaOf(items) is null && IsStructured(items))
			{
				Collect(items, title, parts, depth + 1);
			}
			else
			{
				Put(parts.Items, "items", items ?? MermaidValue.Null);
			}

			return;
		}

		if (resolved["discriminator"] is { Kind: MermaidValueKind.Mapping or MermaidValueKind.String } discriminator)
		{
			parts.Discriminator ??= discriminator;
		}

		for (var c = 0; c < Combiners.Length; c++)
		{
			if (resolved[Combiners[c]] is not { Kind: MermaidValueKind.Sequence } members)
			{
				continue;
			}

			for (var i = 0; i < members.Items.Count; i++)
			{
				var member = members.Items[i];
				if (c == 0 && SchemaReferences.RefOf(member) is null)
				{
					Collect(member, title, parts, depth + 1);
				}
				else
				{
					parts.Members.Add(MemberRow(title, Words[c], i, member, parts.Discriminator));
				}
			}
		}

		if (resolved["required"] is { Kind: MermaidValueKind.Sequence } required)
		{
			foreach (var name in required.Items)
			{
				if (SchemaValues.Text(name) is { } text)
				{
					parts.Required.Add(text);
				}
			}
		}

		if (resolved["properties"] is { Kind: MermaidValueKind.Mapping } properties)
		{
			foreach (var (name, property) in properties.Entries)
			{
				Put(parts.Fields, name, property);
			}
		}

		if (jsonSchema)
		{
			CollectPatterns(resolved, parts);
		}

		if (resolved["additionalProperties"] is { Kind: MermaidValueKind.Mapping } additional)
		{
			Put(parts.Others, "additionalProperties", additional);
		}

		if (jsonSchema)
		{
			CollectKeywords(resolved, title, parts);
		}
	}

	/// <summary>Adds a field to <paramref name="fields"/>, or replaces the schema of the field of that name.</summary>
	private static void Put(List<Field> fields, string name, MermaidValue schema)
	{
		var at = fields.FindIndex(f => f.Name == name);
		if (at >= 0)
		{
			fields[at] = new Field(name, schema);
		}
		else
		{
			fields.Add(new Field(name, schema));
		}
	}

	private LevelRow MemberRow(string title, string word, int index, MermaidValue member, MermaidValue? discriminator)
	{
		var named = SchemaOf(member);
		var type = TypeOf(member);
		var key = named ?? $"{word} {index + 1}";
		var badges = new List<LevelMark>(1);
		if (named is not null && PropertyOf(discriminator) is { } property)
		{
			badges.Add(new LevelMark($"{property}: {SelectingValue(discriminator!, named)}", LevelTone.Teal));
		}

		AddExternal(badges, member);
		LevelRow Row(Func<Level>? child) => new()
		{
			Name = word,
			Key = key,
			Chips = jsonSchema && named is null ? Values(references.Deref(member)) : [],
			Badges = badges,
			Type = type,
			Preview = named is null ? MemberPreview(references.Deref(member)) : null,
			Flags = jsonSchema && IsNullIn(SchemaValues.Get(member, "type")) ? LevelRowFlags.Nullable : LevelRowFlags.None,
			Reference = named,
			Child = child,
		};

		Level Open() => Inline(jsonSchema ? $"{title}.{key}" : type ?? word, key, member);
		var row = Row(named is null && IsStructured(member) ? Open : null);
		return IsCut(row, null, member) ? Row(Open) : row;
	}

	/// <summary>The field a discriminator names: OpenAPI's is an object with a <c>propertyName</c>, and AsyncAPI's is the name.</summary>
	private static string? PropertyOf(MermaidValue? discriminator) =>
		SchemaValues.Text(discriminator) ?? SchemaValues.Text(SchemaValues.Get(discriminator, "propertyName"));

	/// <summary>The values of a discriminator's mapping that select <paramref name="named"/>, or its name when the mapping names it nowhere.</summary>
	private string SelectingValue(MermaidValue discriminator, string named)
	{
		var values = new List<string>();
		if (SchemaValues.Get(discriminator, "mapping") is { Kind: MermaidValueKind.Mapping } mapping)
		{
			foreach (var (value, target) in mapping.Entries)
			{
				if (SchemaValues.Text(target) is { } reference && (reference == named || names.NameOf(reference) == named))
				{
					values.Add(value);
				}
			}
		}

		return values.Count > 0 ? string.Join(", ", values) : named;
	}

	/// <param name="whole">Whether a long pattern is whole where the row has room for it, as on the level a reader opened to see it.</param>
	private LevelRow FieldRow(string title, string name, MermaidValue property, bool required, bool discriminator, List<string>? needs = null, bool whole = false)
	{
		var core = Core(property, out var nullable);
		var named = SchemaOf(core);
		var resolved = references.Deref(core);
		var flags = Flags(property) | Flags(references.Deref(property));
		if (required)
		{
			flags |= LevelRowFlags.Required;
		}

		if (nullable)
		{
			flags |= LevelRowFlags.Nullable;
		}

		var type = TypeOf(core);
		if (named is null && resolved is { Kind: MermaidValueKind.Mapping } && SchemaValues.Text(resolved["format"]) is { Length: > 0 } format && type is not null)
		{
			type = $"{type} <{format}>";
		}

		var badges = new List<LevelMark>(1);
		if (discriminator)
		{
			badges.Add(new LevelMark(Discriminator, LevelTone.Teal));
		}

		AddExternal(badges, core);
		var preview = Description(property) ?? (named is null ? Description(resolved) : null);
		LevelRow Row(Func<Level>? child, bool uncut) => new()
		{
			Name = name,
			Chips = Values(resolved),
			Badges = badges,
			Type = type,
			Preview = jsonSchema ? Join(NeedsText(needs), Bounds(property, uncut), preview) : preview,
			Flags = flags,
			Reference = named,
			Child = child,
		};

		Func<Level>? child = named is null && IsStructured(core) ? () => Inline($"{title}.{name}", name, core) : null;
		if (whole && jsonSchema && child is null && Row(null, true) is var uncut && !IsCut(uncut, needs, property, whole: true))
		{
			return uncut;
		}

		var row = Row(child, false);
		return IsCut(row, needs, property)
			? Row(() => Level($"{title}.{name}", name, SchemaKeywords.Constraints(property) is null ? core : property, NeedsRows(needs)), false)
			: row;
	}

	private static LevelRowFlags Flags(MermaidValue? schema)
	{
		var flags = LevelRowFlags.None;
		if (SchemaValues.Get(schema, "readOnly") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.ReadOnly;
		}

		if (SchemaValues.Get(schema, "writeOnly") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.WriteOnly;
		}

		if (SchemaValues.Get(schema, "deprecated") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.Deprecated;
		}

		return flags;
	}

	/// <summary>
	/// The schema under the wrappers that only make a type nullable or name one schema: <c>nullable: true</c>, a
	/// <c>null</c> in a list of types, a <c>oneOf</c> or <c>anyOf</c> of a schema and <c>type: 'null'</c>, and a
	/// combiner of one schema.
	/// </summary>
	private MermaidValue? Core(MermaidValue? schema, out bool nullable)
	{
		nullable = false;
		for (var hop = 0; hop < SchemaReferences.MaxHops; hop++)
		{
			if (schema is not { Kind: MermaidValueKind.Mapping } || SchemaReferences.RefOf(schema) is not null)
			{
				return schema;
			}

			if (schema["nullable"] is { Kind: MermaidValueKind.Boolean, Boolean: true } || IsNullIn(schema["type"]))
			{
				nullable = true;
			}

			MermaidValue? next = null;
			if (schema["properties"] is null && !(jsonSchema && SchemaKeywords.HasOwnRows(schema)))
			{
				for (var c = 0; c < Combiners.Length && next is null; c++)
				{
					if (schema[Combiners[c]] is not { Kind: MermaidValueKind.Sequence } parts)
					{
						continue;
					}

					if (parts.Items.Count == 1)
					{
						next = parts.Items[0];
					}
					else if (c > 0 && parts.Items.Count == 2 && (IsNull(parts.Items[0]) || IsNull(parts.Items[1])))
					{
						nullable = true;
						next = IsNull(parts.Items[0]) ? parts.Items[1] : parts.Items[0];
					}
				}
			}

			// A pattern beside a $ref is shown in a level of the two.
			if (next is null || (jsonSchema && SchemaReferences.RefOf(next) is not null && SchemaKeywords.CutsPattern(schema)))
			{
				return schema;
			}

			schema = next;
		}

		return schema;
	}

	private bool IsNull(MermaidValue schema) =>
		references.Deref(schema) is { Kind: MermaidValueKind.Mapping } resolved && resolved["type"] is { } type
		&& (SchemaValues.Text(type) == "null" || (type.Kind == MermaidValueKind.Sequence && type.Items.Count == 1 && SchemaValues.Text(type.Items[0]) == "null"));

	private static bool IsNullIn(MermaidValue? type)
	{
		if (type is not { Kind: MermaidValueKind.Sequence } || type.Items.Count < 2)
		{
			return false;
		}

		foreach (var item in type.Items)
		{
			if (SchemaValues.Text(item) == "null")
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The chips of a schema's <c>enum</c> or <c>const</c>, or of its items' for an array.</summary>
	private List<LevelMark> Values(MermaidValue? schema)
	{
		var chips = new List<LevelMark>();
		if (schema is not { Kind: MermaidValueKind.Mapping })
		{
			return chips;
		}

		if (schema["enum"] is { Kind: MermaidValueKind.Sequence } values)
		{
			foreach (var value in values.Items)
			{
				chips.Add(new LevelMark(ValueText(value)));
			}
		}
		else if (schema["const"] is { } constant)
		{
			chips.Add(new LevelMark(ValueText(constant)));
		}
		else if (jsonSchema)
		{
			return SchemaKeywords.IsArray(schema) && SchemaOf(schema) is null ? Values(references.Deref(SchemaKeywords.Rest(schema))) : chips;
		}
		else if (TypeName(schema) == "array" && SchemaOf(schema) is null)
		{
			return Values(references.Deref(schema["items"]));
		}

		return chips;
	}

	private static string ValueText(MermaidValue value) => value.Kind == MermaidValueKind.Null ? "null" : SchemaValues.Text(value) ?? "…";

	/// <summary>The rows of a schema that is not an object: one per value of its enum, or one of its type.</summary>
	private List<LevelRow> ValueRows(MermaidValue schema)
	{
		var rows = new List<LevelRow>();
		var values = Values(schema);
		if (values.Count > 0)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (var value in values)
			{
				if (seen.Add(value.Text))
				{
					rows.Add(new LevelRow { Name = value.Text });
				}
			}

			return rows;
		}

		var type = TypeOf(schema);
		if (SchemaValues.Text(schema["format"]) is { Length: > 0 } format)
		{
			type = $"{type} <{format}>";
		}

		rows.Add(new LevelRow { Name = Value, Type = type });
		return rows;
	}

	/// <summary>The name of the schema a row refers to: the schema's own, or its items' for an array.</summary>
	public string? SchemaOf(MermaidValue? schema)
	{
		if (jsonSchema)
		{
			return JsonSchemaOf(schema);
		}

		var name = names.NameOf(SchemaReferences.RefOf(schema));
		if (name is null && SchemaValues.Text(SchemaValues.Get(schema, "type")) == "array")
		{
			name = names.NameOf(SchemaReferences.RefOf(SchemaValues.Get(schema, "items")));
		}

		return name;
	}

	/// <summary>Whether a schema has a level of its own: an object, a composition, or an array of either.</summary>
	public bool IsStructured(MermaidValue? schema) => IsStructured(schema, 0);

	private bool IsStructured(MermaidValue? schema, int depth)
	{
		var resolved = references.Deref(schema);
		if (resolved is not { Kind: MermaidValueKind.Mapping } || depth > SchemaReferences.MaxHops)
		{
			return false;
		}

		if (jsonSchema)
		{
			return HasRows(resolved, depth);
		}

		if (resolved["properties"] is not null || resolved["allOf"] is not null || resolved["oneOf"] is not null || resolved["anyOf"] is not null)
		{
			return true;
		}

		return TypeName(resolved) switch
		{
			"object" => true,
			"array" => IsStructured(resolved["items"], depth + 1),
			_ => false,
		};
	}

	/// <summary>
	/// The type a row shows for a schema: a referred schema's name, an array as its items' type and <c>[]</c>, a
	/// primitive's type, <c>allOf</c>, <c>oneOf</c> or <c>anyOf</c>, or <c>object</c>.
	/// </summary>
	public string? TypeOf(MermaidValue? schema) => TypeOf(schema, 0);

	private string? TypeOf(MermaidValue? schema, int depth)
	{
		if (schema is null || depth > SchemaReferences.MaxHops)
		{
			return null;
		}

		if (SchemaReferences.RefOf(schema) is { } reference)
		{
			return names.NameOf(reference) ?? LastToken(reference);
		}

		if (jsonSchema)
		{
			return JsonTypeOf(schema, depth);
		}

		if (schema.Kind != MermaidValueKind.Mapping)
		{
			return null;
		}

		var type = TypeName(schema);
		if (type == "array")
		{
			return (TypeOf(Core(schema["items"], out _), depth + 1) ?? "any") + "[]";
		}

		if (type is not null)
		{
			return type;
		}

		foreach (var combiner in Combiners)
		{
			if (schema[combiner] is { Kind: MermaidValueKind.Sequence } parts)
			{
				return parts.Items.Count == 1 ? TypeOf(parts.Items[0], depth + 1) : combiner;
			}
		}

		return schema["properties"] is not null ? "object" : null;
	}

	/// <summary>The schema's type, the first that is not null where it is a list.</summary>
	public static string? TypeName(MermaidValue schema)
	{
		var type = schema["type"];
		if (type is { Kind: MermaidValueKind.Sequence })
		{
			foreach (var item in type.Items)
			{
				if (SchemaValues.Text(item) is { } name && name != "null")
				{
					return name;
				}
			}

			return null;
		}

		return SchemaValues.Text(type);
	}

	private static string LastToken(string reference)
	{
		if (reference.Length > 1 && reference[^1] == '#')
		{
			reference = reference.Substring(0, reference.Length - 1);
		}

		var slash = reference.LastIndexOf('/');
		return slash >= 0 && slash < reference.Length - 1 ? reference[(slash + 1)..] : reference;
	}

	/// <summary>What <see cref="Collect"/> gathers of a schema, in the order its level lists them.</summary>
	private sealed class Parts
	{
		public List<LevelRow> Members { get; } = [];

		/// <summary>The array's items, for an array whose items have no level of their own to list instead.</summary>
		public List<Field> Items { get; } = [];

		public List<Field> Fields { get; } = [];

		/// <summary>The schemas of the fields that <see cref="Fields"/> does not name, such as <c>additionalProperties</c>.</summary>
		public List<Field> Others { get; } = [];

		/// <summary>The rows of a JSON Schema's <c>if</c>, <c>then</c>, <c>else</c>, <c>not</c> and <c>dependentSchemas</c>.</summary>
		public List<LevelRow> Conditions { get; } = [];

		/// <summary>The fields that each field of a JSON Schema requires when it is present.</summary>
		public Dictionary<string, List<string>> Needs { get; } = new(StringComparer.Ordinal);

		public HashSet<string> Required { get; } = new(StringComparer.Ordinal);

		public MermaidValue? Discriminator { get; set; }
	}

	private sealed class Field(string name, MermaidValue schema)
	{
		public string Name { get; } = name;

		public MermaidValue Schema { get; } = schema;
	}
}
