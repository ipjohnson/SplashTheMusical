using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// Maps a schema onto a level of its fields, and gives the type a row shows for a schema and the name of the schema a
/// row refers to.
/// </summary>
/// <remarks>
/// <para>
/// A field's row shows its name, a <c>*</c> when the schema requires it, its type, <c>R</c> when it is readOnly and
/// <c>W</c> when it is writeOnly. A nullable type, as 3.0's <c>nullable: true</c>, 3.1's <c>type: [User, 'null']</c>
/// or a <c>oneOf</c> of a schema and <c>type: 'null'</c> write it, is drawn as <c>User┃null</c>. A deprecated field
/// is struck through, and the values of an enum are chips. A primitive's <c>format</c> follows its type, as in
/// <c>string &lt;date-time&gt;</c>.
/// </para>
/// <para>
/// A field that references a schema of <c>components.schemas</c>, or is an array of one, refers to it, so a cycle such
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
/// A level with fields has the switch of <see cref="Filters"/>: the required fields, all fields, the fields of a
/// request, which leaves out readOnly ones, and the fields of a response, which leaves out writeOnly ones. It shows all
/// fields first. The rows of members show under every filter.
/// </para>
/// </remarks>
internal sealed class OpenApiSchemas(OpenApiSpec spec, HashSet<string> names)
{
	public const string RequiredFilter = "required";

	public const string AllFilter = "all";

	public const string RequestFilter = "request";

	public const string ResponseFilter = "response";

	public const string Discriminator = "discriminator";

	private static readonly string[] Combiners = BuildCombiners();

	private static readonly string[] Words = BuildWords();

	private static string[] BuildCombiners() => ["allOf", "oneOf", "anyOf"];

	private static string[] BuildWords() => ["and", "or", "and/or"];

	/// <summary>The level of the schema <paramref name="name"/> of <c>components.schemas</c>.</summary>
	public Level Named(string name, MermaidValue schema) => Level(name, null, schema);

	/// <summary>The level of an inline schema, such as a field's object, titled <paramref name="title"/>.</summary>
	public Level Inline(string title, string? crumb, MermaidValue? schema) => Level(title, crumb, schema);

	private Level Level(string title, string? crumb, MermaidValue? schema)
	{
		var resolved = spec.Deref(schema);
		var parts = new Parts();
		Collect(resolved, title, parts, 0);
		var rows = new List<LevelRow>(parts.Members.Count + parts.Fields.Count + 1);
		rows.AddRange(parts.Members);
		var fields = new HashSet<LevelRow>();
		var discriminator = OpenApiSpec.Text(OpenApiSpec.Get(parts.Discriminator, "propertyName"));
		if (parts.Items is { } items)
		{
			rows.Add(FieldRow(title, "items", items, false, false));
		}

		foreach (var field in parts.Fields)
		{
			var row = FieldRow(title, field.Name, field.Schema, parts.Required.Contains(field.Name), field.Name == discriminator);
			rows.Add(row);
			fields.Add(row);
		}

		if (parts.Additional is { } additional)
		{
			var row = FieldRow(title, "additionalProperties", additional, false, false);
			rows.Add(row);
			fields.Add(row);
		}

		if (rows.Count == 0 && resolved is { Kind: MermaidValueKind.Mapping } primitive && primitive["properties"] is null
			&& ((TypeName(primitive) is { } type && type != "object") || primitive["enum"] is not null))
		{
			rows.AddRange(ValueRows(primitive));
		}

		return new Level
		{
			Title = title,
			Crumb = crumb,
			Note = OpenApiSpec.FirstLine(OpenApiSpec.Get(resolved, "description")),
			Rows = rows,
			Filters = fields.Count > 0 ? Filters(fields) : [],
			DefaultFilter = fields.Count > 0 ? 1 : 0,
		};
	}

	/// <summary>The switch of a level whose rows in <paramref name="fields"/> are fields, and whose other rows show under each filter.</summary>
	private static List<LevelFilter> Filters(HashSet<LevelRow> fields) =>
	[
		new LevelFilter(RequiredFilter, row => !fields.Contains(row) || (row.Flags & LevelRowFlags.Required) != 0),
		new LevelFilter(AllFilter, _ => true),
		new LevelFilter(RequestFilter, row => !fields.Contains(row) || (row.Flags & LevelRowFlags.ReadOnly) == 0),
		new LevelFilter(ResponseFilter, row => !fields.Contains(row) || (row.Flags & LevelRowFlags.WriteOnly) == 0),
	];

	/// <summary>What a schema's level lists, gathered through an array's items and the inline members of <c>allOf</c>.</summary>
	private void Collect(MermaidValue? schema, string title, Parts parts, int depth)
	{
		var resolved = spec.Deref(schema);
		if (resolved is not { Kind: MermaidValueKind.Mapping } || depth > OpenApiSpec.MaxHops)
		{
			return;
		}

		if (TypeName(resolved) == "array" && resolved["properties"] is null)
		{
			var items = resolved["items"];
			if (SchemaOf(items) is null && IsStructured(items))
			{
				Collect(items, title, parts, depth + 1);
			}
			else
			{
				parts.Items = items ?? MermaidValue.Null;
			}

			return;
		}

		if (resolved["discriminator"] is { Kind: MermaidValueKind.Mapping } discriminator)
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
				if (c == 0 && OpenApiSpec.RefOf(member) is null)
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
				if (OpenApiSpec.Text(name) is { } text)
				{
					parts.Required.Add(text);
				}
			}
		}

		if (resolved["properties"] is { Kind: MermaidValueKind.Mapping } properties)
		{
			foreach (var (name, property) in properties.Entries)
			{
				var at = parts.Fields.FindIndex(f => f.Name == name);
				if (at >= 0)
				{
					parts.Fields[at] = new Field(name, property);
				}
				else
				{
					parts.Fields.Add(new Field(name, property));
				}
			}
		}

		if (resolved["additionalProperties"] is { Kind: MermaidValueKind.Mapping } additional)
		{
			parts.Additional = additional;
		}
	}

	private LevelRow MemberRow(string title, string word, int index, MermaidValue member, MermaidValue? discriminator)
	{
		var named = SchemaOf(member);
		var type = TypeOf(member);
		var key = named ?? $"{word} {index + 1}";
		var badges = new List<LevelMark>(1);
		if (named is not null && OpenApiSpec.Text(OpenApiSpec.Get(discriminator, "propertyName")) is { } property)
		{
			badges.Add(new LevelMark($"{property}: {SelectingValue(discriminator!, named)}", LevelTone.Teal));
		}

		return new LevelRow
		{
			Name = word,
			Key = key,
			Badges = badges,
			Type = type,
			Preview = named is null ? OpenApiSpec.FirstLine(OpenApiSpec.Get(spec.Deref(member), "description")) : null,
			Reference = named,
			Child = named is null && IsStructured(member) ? () => Inline(type ?? word, key, member) : null,
		};
	}

	/// <summary>The values of a discriminator's mapping that select <paramref name="named"/>, or its name when the mapping names it nowhere.</summary>
	private static string SelectingValue(MermaidValue discriminator, string named)
	{
		var values = new List<string>();
		if (discriminator["mapping"] is { Kind: MermaidValueKind.Mapping } mapping)
		{
			foreach (var (value, target) in mapping.Entries)
			{
				if (OpenApiSpec.Text(target) is { } reference && (reference == named || reference == "#/components/schemas/" + named))
				{
					values.Add(value);
				}
			}
		}

		return values.Count > 0 ? string.Join(", ", values) : named;
	}

	private LevelRow FieldRow(string title, string name, MermaidValue property, bool required, bool discriminator)
	{
		var core = Core(property, out var nullable);
		var named = SchemaOf(core);
		var resolved = spec.Deref(core);
		var flags = Flags(property) | Flags(spec.Deref(property));
		if (required)
		{
			flags |= LevelRowFlags.Required;
		}

		if (nullable)
		{
			flags |= LevelRowFlags.Nullable;
		}

		var type = TypeOf(core);
		if (named is null && resolved is { Kind: MermaidValueKind.Mapping } && OpenApiSpec.Text(resolved["format"]) is { Length: > 0 } format && type is not null)
		{
			type = $"{type} <{format}>";
		}

		return new LevelRow
		{
			Name = name,
			Chips = Values(resolved),
			Badges = discriminator ? [new LevelMark(Discriminator, LevelTone.Teal)] : [],
			Type = type,
			Preview = OpenApiSpec.FirstLine(OpenApiSpec.Get(property, "description"))
				?? (named is null ? OpenApiSpec.FirstLine(OpenApiSpec.Get(resolved, "description")) : null),
			Flags = flags,
			Reference = named,
			Child = named is null && IsStructured(core) ? () => Inline($"{title}.{name}", name, core) : null,
		};
	}

	private static LevelRowFlags Flags(MermaidValue? schema)
	{
		var flags = LevelRowFlags.None;
		if (OpenApiSpec.Get(schema, "readOnly") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.ReadOnly;
		}

		if (OpenApiSpec.Get(schema, "writeOnly") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.WriteOnly;
		}

		if (OpenApiSpec.Get(schema, "deprecated") is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			flags |= LevelRowFlags.Deprecated;
		}

		return flags;
	}

	/// <summary>
	/// The schema under the wrappers that only make a type nullable or name one schema: <c>nullable: true</c>, a
	/// <c>null</c> in 3.1's list of types, a <c>oneOf</c> or <c>anyOf</c> of a schema and <c>type: 'null'</c>, and a
	/// combiner of one schema.
	/// </summary>
	private MermaidValue? Core(MermaidValue? schema, out bool nullable)
	{
		nullable = false;
		for (var hop = 0; hop < OpenApiSpec.MaxHops; hop++)
		{
			if (schema is not { Kind: MermaidValueKind.Mapping } || OpenApiSpec.RefOf(schema) is not null)
			{
				return schema;
			}

			if (schema["nullable"] is { Kind: MermaidValueKind.Boolean, Boolean: true } || IsNullIn(schema["type"]))
			{
				nullable = true;
			}

			MermaidValue? next = null;
			if (schema["properties"] is null)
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

			if (next is null)
			{
				return schema;
			}

			schema = next;
		}

		return schema;
	}

	private bool IsNull(MermaidValue schema) =>
		spec.Deref(schema) is { Kind: MermaidValueKind.Mapping } resolved && resolved["type"] is { } type
		&& (OpenApiSpec.Text(type) == "null" || (type.Kind == MermaidValueKind.Sequence && type.Items.Count == 1 && OpenApiSpec.Text(type.Items[0]) == "null"));

	private static bool IsNullIn(MermaidValue? type)
	{
		if (type is not { Kind: MermaidValueKind.Sequence } || type.Items.Count < 2)
		{
			return false;
		}

		foreach (var item in type.Items)
		{
			if (OpenApiSpec.Text(item) == "null")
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
		else if (TypeName(schema) == "array" && SchemaOf(schema) is null)
		{
			return Values(spec.Deref(schema["items"]));
		}

		return chips;
	}

	private static string ValueText(MermaidValue value) => value.Kind == MermaidValueKind.Null ? "null" : OpenApiSpec.Text(value) ?? "…";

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
		if (OpenApiSpec.Text(schema["format"]) is { Length: > 0 } format)
		{
			type = $"{type} <{format}>";
		}

		rows.Add(new LevelRow { Name = "value", Type = type });
		return rows;
	}

	/// <summary>The name of the schema a row refers to: the schema's own, or its items' for an array.</summary>
	public string? SchemaOf(MermaidValue? schema)
	{
		var name = OpenApiSpec.SchemaName(schema);
		if (name is null && OpenApiSpec.Text(OpenApiSpec.Get(schema, "type")) == "array")
		{
			name = OpenApiSpec.SchemaName(OpenApiSpec.Get(schema, "items"));
		}

		return name is not null && names.Contains(name) ? name : null;
	}

	/// <summary>Whether a schema has a level of its own: an object, a composition, or an array of either.</summary>
	public bool IsStructured(MermaidValue? schema) => IsStructured(schema, 0);

	private bool IsStructured(MermaidValue? schema, int depth)
	{
		var resolved = spec.Deref(schema);
		if (resolved is not { Kind: MermaidValueKind.Mapping } || depth > OpenApiSpec.MaxHops)
		{
			return false;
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
		if (schema is null || depth > OpenApiSpec.MaxHops)
		{
			return null;
		}

		if (OpenApiSpec.RefOf(schema) is { } reference)
		{
			return OpenApiSpec.SchemaName(schema) ?? LastToken(reference);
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

	/// <summary>The schema's type, the first that is not null where 3.1 gives a list.</summary>
	public static string? TypeName(MermaidValue schema)
	{
		var type = schema["type"];
		if (type is { Kind: MermaidValueKind.Sequence })
		{
			foreach (var item in type.Items)
			{
				if (OpenApiSpec.Text(item) is { } name && name != "null")
				{
					return name;
				}
			}

			return null;
		}

		return OpenApiSpec.Text(type);
	}

	private static string LastToken(string reference)
	{
		var slash = reference.LastIndexOf('/');
		return slash >= 0 && slash < reference.Length - 1 ? reference[(slash + 1)..] : reference;
	}

	/// <summary>What <see cref="Collect"/> gathers of a schema, in the order its level lists them.</summary>
	private sealed class Parts
	{
		public List<LevelRow> Members { get; } = [];

		/// <summary>The array's items, for an array whose items have no level of their own to list instead.</summary>
		public MermaidValue? Items { get; set; }

		public List<Field> Fields { get; } = [];

		public HashSet<string> Required { get; } = new(StringComparer.Ordinal);

		public MermaidValue? Additional { get; set; }

		public MermaidValue? Discriminator { get; set; }
	}

	private sealed class Field(string name, MermaidValue schema)
	{
		public string Name { get; } = name;

		public MermaidValue Schema { get; } = schema;
	}
}
