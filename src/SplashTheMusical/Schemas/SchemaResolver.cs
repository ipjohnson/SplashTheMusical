using SplashTheMusical.Parsing;

namespace SplashTheMusical.Schemas;

/// <summary>
/// Resolves the references of a JSON Schema within its document. It finds each schema that <c>$id</c>, draft 4's
/// <c>id</c>, <c>$anchor</c> and <c>$dynamicAnchor</c> name, and writes each <c>$ref</c> as the JSON pointer of the schema
/// it refers to.
/// </summary>
/// <remarks>
/// <para>
/// A <c>$ref</c> resolves against the nearest <c>$id</c> around it. One to a schema that the document does not hold is a
/// warning and stays as it is written, and one that points to nothing in the document is an error. A
/// <c>$dynamicRef</c> and a <c>$recursiveRef</c> resolve to the schema they start from, because a drawing has no dynamic
/// scope.
/// </para>
/// <para>
/// Drafts 4 to 7 ignore the keywords beside a <c>$ref</c>, so they are left out, apart from the description, which is
/// for the reader. From draft 2019-09 they apply too. When they describe fields, or a pattern too long for a row, the <c>$ref</c> becomes a member of
/// <c>allOf</c>, which means the same.
/// </para>
/// </remarks>
internal sealed class SchemaResolver
{
	/// <summary>The keywords whose value is a mapping of names to schemas.</summary>
	private static readonly string[] Maps = BuildMaps();

	/// <summary>The keywords whose value is a schema or a list of schemas.</summary>
	private static readonly string[] Applicators = BuildApplicators();

	/// <summary>The keywords whose value is data, which may look like a schema.</summary>
	private static readonly string[] Data = BuildData();

	/// <summary>The keywords beside a <c>$ref</c> that stay in drafts 4 to 7.</summary>
	private static readonly string[] Kept = BuildKept();

	private readonly SchemaSource _source;
	private readonly SchemaDraft _draft;
	private readonly Checkpoint _checkpoint;
	private readonly SchemaReferences _written;

	/// <summary>The JSON pointer of the schema with each URI. The empty one is the root's when no <c>$id</c> gives it another.</summary>
	private readonly Dictionary<string, string> _resources = new(StringComparer.Ordinal);

	/// <summary>The JSON pointer of the schema with each anchor, by its URI, <c>#</c> and its name.</summary>
	private readonly Dictionary<string, string> _anchors = new(StringComparer.Ordinal);

	private readonly List<Found> _found = [];

	private SchemaResolver(SchemaSource source, SchemaDraft draft, Checkpoint checkpoint)
	{
		_source = source;
		_draft = draft;
		_checkpoint = checkpoint;
		_written = new SchemaReferences(source.Root);
	}

	private static string[] BuildMaps() => ["$defs", "definitions", "properties", "patternProperties", "dependentSchemas", "dependencies"];

	private static string[] BuildApplicators() =>
	[
		"allOf", "anyOf", "oneOf", "not", "if", "then", "else", "items", "prefixItems", "additionalItems", "unevaluatedItems",
		"contains", "additionalProperties", "unevaluatedProperties", "propertyNames", "contentSchema",
	];

	private static string[] BuildData() => ["enum", "const", "default", "example", "examples", "required", "dependentRequired"];

	private static string[] BuildKept() => ["$defs", "definitions", "title", "description"];

	/// <summary>
	/// The schema of <paramref name="source"/>, whose root is a mapping or a boolean. Its problems are added to the
	/// source's diagnostics.
	/// </summary>
	public static ResolvedSchema Resolve(SchemaSource source, SchemaDraft draft, Checkpoint checkpoint)
	{
		var resolver = new SchemaResolver(source, draft, checkpoint);
		resolver._resources.Add("", "#");
		resolver.Index(source.Root, Position.Schema, "", "#");
		var root = resolver.Rewrite(source.Root, Position.Schema, "", true);
		var references = new SchemaReferences(root);
		var names = new SchemaNames(references, Pointers());
		var title = TitleOf(root) ?? resolver.FileOf(source.Root);
		var target = SchemaReferences.RefOf(root);
		var rootName = target is null ? names.NameRoot(title ?? ResolvedSchema.Untitled) : null;
		resolver.NameAndCheck(references, names);
		if (target is not null && names.NameOf(target) is { } named)
		{
			rootName = named;
			names.RootIs(named);
		}

		rootName ??= names.NameRoot(title ?? ResolvedSchema.Untitled);
		return new ResolvedSchema
		{
			Root = root,
			Draft = draft,
			References = references,
			Names = names,
			Title = title ?? (target is null ? ResolvedSchema.Untitled : rootName),
			RootName = rootName,
		};
	}

	private static List<string> Pointers()
	{
		var pointers = new List<string>(ResolvedSchema.Places.Length);
		foreach (var place in ResolvedSchema.Places)
		{
			pointers.Add("#/" + place);
		}

		return pointers;
	}

	private static string? TitleOf(MermaidValue root) => SchemaValues.FirstLine(SchemaValues.Get(root, "title"));

	/// <summary>The file that the root's <c>$id</c> names, without its ending, such as <c>user</c> for <c>https://example.com/user.schema.json</c>.</summary>
	private string? FileOf(MermaidValue root)
	{
		if (IdOf(root) is not { } id)
		{
			return null;
		}

		var end = id.AsSpan().IndexOfAny('#', '?');
		var path = end < 0 ? id : id.Substring(0, end);
		var name = path.Substring(path.LastIndexOf('/') + 1);
		foreach (var ending in new[] { ".json", ".yaml", ".yml", ".schema" })
		{
			if (name.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
			{
				name = name.Substring(0, name.Length - ending.Length);
			}
		}

		return name.Length == 0 ? null : name;
	}

	private string? IdOf(MermaidValue schema) =>
		SchemaValues.Get(schema, _draft == SchemaDraft.Draft4 ? "id" : "$id") is { Kind: MermaidValueKind.String } id ? id.String : null;

	/// <summary>What the value of <paramref name="key"/> is, in a value at <paramref name="position"/>.</summary>
	private static Position PositionOf(Position position, string key, MermaidValue value)
	{
		if (position == Position.Map)
		{
			// A list under dependencies is one of names.
			return value.Kind == MermaidValueKind.Sequence ? Position.Data : Position.Schema;
		}

		return Array.IndexOf(Data, key) >= 0 ? Position.Data : Array.IndexOf(Maps, key) >= 0 ? Position.Map : Position.Schema;
	}

	/// <summary>Finds the schemas that an identifier names, under <paramref name="value"/>.</summary>
	private void Index(MermaidValue value, Position position, string from, string pointer)
	{
		if (value.Kind == MermaidValueKind.Sequence)
		{
			for (var i = 0; i < value.Items.Count; i++)
			{
				Index(value.Items[i], position, from, $"{pointer}/{JsNumber.ToString(i)}");
			}

			return;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return;
		}

		_checkpoint.Check();
		if (position == Position.Schema)
		{
			from = Base(value, from, pointer);
		}

		foreach (var (key, entry) in value.Entries)
		{
			if (entry.Kind is MermaidValueKind.Mapping or MermaidValueKind.Sequence && PositionOf(position, key, entry) is var next and not Position.Data)
			{
				Index(entry, next, from, $"{pointer}/{SchemaReferences.Escape(key)}");
			}
		}
	}

	/// <summary>
	/// The URI that the references of <paramref name="schema"/> resolve against. With <paramref name="pointer"/>, the
	/// schema's own URI and anchors are kept too.
	/// </summary>
	private string Base(MermaidValue schema, string from, string? pointer)
	{
		// Drafts 4 to 7 ignore an $id beside a $ref. The root's names the document all the same.
		if (IdOf(schema) is { } id && (_draft >= SchemaDraft.Draft201909 || SchemaReferences.RefOf(schema) is null || ReferenceEquals(schema, _source.Root)))
		{
			var hash = id.IndexOf('#');
			var uri = hash < 0 ? id : id.Substring(0, hash);
			if (uri.Length > 0)
			{
				from = SchemaUri.Resolve(from, uri);
				if (pointer is not null)
				{
					_resources.TryAdd(from, pointer);
				}
			}

			// Drafts 4 to 7 write an anchor as an $id of a fragment alone.
			if (pointer is not null && hash >= 0 && hash + 1 < id.Length && id[hash + 1] != '/')
			{
				_anchors.TryAdd($"{from}#{id.Substring(hash + 1)}", pointer);
			}
		}

		if (pointer is not null)
		{
			Anchor(schema["$anchor"], from, pointer);
			Anchor(schema["$dynamicAnchor"], from, pointer);
		}

		return from;
	}

	private void Anchor(MermaidValue? name, string from, string pointer)
	{
		if (name is { Kind: MermaidValueKind.String })
		{
			_anchors.TryAdd($"{from}#{name.String}", pointer);
		}
	}

	/// <summary><paramref name="value"/> with each <c>$ref</c> under it as a JSON pointer, or the value itself when nothing under it changes.</summary>
	/// <param name="known">Whether the way to the value is of keywords that apply a schema, so a problem of a <c>$ref</c> is one of the schema.</param>
	private MermaidValue Rewrite(MermaidValue value, Position position, string from, bool known)
	{
		if (value.Kind == MermaidValueKind.Sequence)
		{
			var items = new List<MermaidValue>(value.Items.Count);
			var different = false;
			foreach (var item in value.Items)
			{
				var made = Rewrite(item, position, from, known);
				different |= !ReferenceEquals(made, item);
				items.Add(made);
			}

			return different ? MermaidValue.FromItems(items) : value;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return value;
		}

		_checkpoint.Check();
		string? key = null;
		string? reference = null;
		if (position == Position.Schema)
		{
			from = Base(value, from, null);
			key = ReferenceKey(value);
			reference = key is null ? null : Pointer(value, key, from, known);
		}

		var alone = reference is not null && _draft < SchemaDraft.Draft201909;
		var entries = new OrderedDictionary<string, MermaidValue>(value.Entries.Count, StringComparer.Ordinal);
		var changed = alone;
		foreach (var (name, entry) in value.Entries)
		{
			if (reference is not null && (name is "$ref" or "$dynamicRef" or "$recursiveRef"))
			{
				changed = true;
				if (name == key)
				{
					entries.Add("$ref", MermaidValue.FromString(reference));
				}

				continue;
			}

			if (alone && Array.IndexOf(Kept, name) < 0)
			{
				continue;
			}

			var next = PositionOf(position, name, entry);
			var made = next == Position.Data
				? entry
				: Rewrite(entry, next, from, known && (position == Position.Map || next == Position.Map || Array.IndexOf(Applicators, name) >= 0));
			changed |= !ReferenceEquals(made, entry);
			entries.Add(name, made);
		}

		if (!changed)
		{
			return value;
		}

		return MermaidValue.FromEntries(reference is not null && !alone && Describes(value) ? AsMember(entries) : entries);
	}

	/// <summary>The keyword of a schema's reference, or <c>null</c> when it has none.</summary>
	private static string? ReferenceKey(MermaidValue schema)
	{
		if (SchemaReferences.RefOf(schema) is not null)
		{
			return "$ref";
		}

		return schema["$dynamicRef"] is { Kind: MermaidValueKind.String } ? "$dynamicRef"
			: schema["$recursiveRef"] is { Kind: MermaidValueKind.String } ? "$recursiveRef"
			: null;
	}

	/// <summary>Whether the keywords beside a <c>$ref</c> have rows of their own. A pattern that a row cuts has, so its field opens it.</summary>
	private static bool Describes(MermaidValue schema) =>
		SchemaKeywords.DescribesFields(schema) || SchemaKeywords.CutsPattern(schema) || schema["items"] is not null || schema["prefixItems"] is not null || schema["contains"] is not null;

	/// <summary>The keywords of a schema with its <c>$ref</c> as the last member of <c>allOf</c>, so the pointers to the other members hold.</summary>
	private static OrderedDictionary<string, MermaidValue> AsMember(OrderedDictionary<string, MermaidValue> entries)
	{
		var members = new List<MermaidValue>();
		if (entries.TryGetValue("allOf", out var all) && all.Kind == MermaidValueKind.Sequence)
		{
			members.AddRange(all.Items);
		}

		members.Add(MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["$ref"] = entries["$ref"] }));
		entries.Remove("$ref");
		entries["allOf"] = MermaidValue.FromItems(members);
		return entries;
	}

	/// <summary>The JSON pointer from the root of the schema that the <paramref name="key"/> of <paramref name="schema"/> refers to, or the reference as it is written when it leaves the document.</summary>
	private string Pointer(MermaidValue schema, string key, string from, bool known)
	{
		var reference = schema[key]!.String;
		var hash = reference.IndexOf('#');
		var file = hash < 0 ? reference : reference.Substring(0, hash);
		var fragment = hash < 0 ? "" : reference.Substring(hash + 1);
		var uri = file.Length == 0 ? from : SchemaUri.Resolve(from, file);
		var place = _source.ValuePlace(schema, key);
		if (!_resources.TryGetValue(uri, out var pointer))
		{
			if (known)
			{
				_source.Warn($"The {key} '{reference}' refers to '{file}', which is not in this document, so its row opens nothing.", place);
			}

			return reference;
		}

		if (fragment.Length == 0)
		{
			_found.Add(new Found(pointer, reference, key, place));
			return pointer;
		}

		string? found;
		if (fragment[0] == '/')
		{
			// A pointer of a schema with an $id of its own starts at that schema. Many schemas write it from the root all the same.
			var rest = Canonical(fragment);
			found = IsSchema(pointer + rest) ? pointer + rest : IsSchema("#" + rest) ? "#" + rest : null;
		}
		else
		{
			found = _anchors.GetValueOrDefault($"{uri}#{fragment}");
		}

		if (found is null)
		{
			if (known)
			{
				_source.Error($"The {key} '{reference}' points to no schema in the document.", place);
			}

			return reference;
		}

		_found.Add(new Found(found, reference, key, place));
		return found;
	}

	private bool IsSchema(string pointer) => _written.Resolve(pointer) is { Kind: MermaidValueKind.Mapping or MermaidValueKind.Boolean };

	// A pointer has one text here, with each token escaped the same way, so two references to a schema are equal.
	private static string Canonical(string fragment)
	{
		var tokens = fragment.Split('/');
		for (var i = 0; i < tokens.Length; i++)
		{
			tokens[i] = SchemaReferences.Escape(SchemaReferences.Unescape(tokens[i]));
		}

		return string.Join('/', tokens);
	}

	/// <summary>Names each schema that a <c>$ref</c> refers to and that has no name, and adds an error for a chain of <c>$ref</c>s that does not end.</summary>
	private void NameAndCheck(SchemaReferences references, SchemaNames names)
	{
		foreach (var found in _found)
		{
			if (!Ends(references, found.Pointer))
			{
				_source.Error($"The {found.Key} '{found.Reference}' starts a chain of $ref that does not end.", found.Place);
			}
			else if (found.Pointer != "#" && names.NameOf(found.Pointer) is null && references.Resolve(found.Pointer) is { } schema)
			{
				names.NameOther(found.Pointer, schema);
			}
		}
	}

	private static bool Ends(SchemaReferences references, string reference)
	{
		for (var hop = 0; hop < SchemaReferences.MaxHops; hop++)
		{
			if (SchemaReferences.RefOf(references.Resolve(reference)) is not { } next)
			{
				return true;
			}

			reference = next;
		}

		return false;
	}

	private enum Position
	{
		Schema,
		Map,
		Data,
	}

	/// <summary>A reference that resolved: the pointer of its schema, and the keyword, its text and its place.</summary>
	private sealed class Found(string pointer, string reference, string key, YamlSpan place)
	{
		public string Pointer { get; } = pointer;

		public string Reference { get; } = reference;

		public string Key { get; } = key;

		public YamlSpan Place { get; } = place;
	}
}
