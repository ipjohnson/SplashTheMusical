using SplashTheMusical.Levels;

namespace SplashTheMusical.Schemas;

/// <summary>
/// The named schemas of a document, which live in the mappings at <c>places</c>, and the name a <c>$ref</c> gives one.
/// A place is the JSON pointer of a mapping of schemas, such as <c>#/$defs</c>, <c>#/definitions</c> or
/// <c>#/components/schemas</c>, and the <c>$ref</c> <c>#/$defs/X</c> names its schema <c>X</c>.
/// </summary>
/// <remarks>
/// A schema has its key as its name. When an earlier place has a schema of that key, the later one is named with its
/// place, such as <c>#/definitions/X</c>, so each name is one schema.
/// </remarks>
internal sealed class SchemaNames
{
	/// <summary>The keywords whose value is a mapping of names to schemas, so the next token of a pointer is a name.</summary>
	private static readonly string[] Maps = BuildMaps();

	private readonly List<Place> _places = [];

	private readonly List<Other> _others = [];

	private readonly HashSet<string> _names = new(StringComparer.Ordinal);

	private string? _root;

	private static string[] BuildMaps() => ["$defs", "definitions", "properties", "patternProperties", "dependentSchemas", "dependencies"];

	public SchemaNames(SchemaReferences references, IReadOnlyList<string> places)
	{
		for (var i = 0; i < places.Count; i++)
		{
			var prefix = places[i] + "/";
			if (references.Resolve(places[i]) is not { Kind: MermaidValueKind.Mapping } schemas)
			{
				continue;
			}

			var place = new Place(prefix, schemas);
			foreach (var (key, _) in schemas.Entries)
			{
				var name = key;
				while (!_names.Add(name))
				{
					name = prefix + name;
				}

				place.Names.Add(key, name);
			}

			_places.Add(place);
		}
	}

	/// <summary>
	/// Names the schema of the whole document, which the <c>$ref</c> <c>#</c> refers to: <paramref name="name"/>, or
	/// <c>#</c> when another schema has that name. Returns the name.
	/// </summary>
	public string NameRoot(string name)
	{
		_root = _names.Add(name) ? name : "#";
		return _root;
	}

	/// <summary>Gives the schema of the whole document, which is a <c>$ref</c> to the schema <paramref name="name"/>, that name.</summary>
	public void RootIs(string name) => _root = name;

	/// <summary>
	/// Names the schema at the JSON pointer <paramref name="pointer"/>, which is in no place, by the names on the way to
	/// it, such as <c>order.customer</c> for <c>#/properties/order/properties/customer</c>, or by the pointer when
	/// another schema has that name or the way has none.
	/// </summary>
	public void NameOther(string pointer, MermaidValue schema)
	{
		var name = OnTheWay(pointer);
		if (name.Length == 0 || !_names.Add(name))
		{
			name = pointer;
			_names.Add(name);
		}

		_others.Add(new Other(pointer, name, schema));
	}

	private static string OnTheWay(string pointer)
	{
		var tokens = pointer.Split('/');
		var names = new List<string>();
		for (var i = 1; i < tokens.Length; i++)
		{
			if (Array.IndexOf(Maps, tokens[i]) >= 0 && i + 1 < tokens.Length)
			{
				i++;
				names.Add(SchemaReferences.Unescape(tokens[i]));
			}
		}

		return string.Join('.', names);
	}

	/// <summary>The keys, names and schemas of the place <paramref name="pointer"/>, in the order of the document.</summary>
	public List<(string Key, string Name, MermaidValue Schema)> In(string pointer)
	{
		var schemas = new List<(string Key, string Name, MermaidValue Schema)>();
		foreach (var place in _places)
		{
			if (place.Prefix.Length == pointer.Length + 1 && place.Prefix.StartsWith(pointer, StringComparison.Ordinal))
			{
				foreach (var (key, schema) in place.Schemas.Entries)
				{
					schemas.Add((key, place.Names[key], schema));
				}
			}
		}

		return schemas;
	}

	/// <summary>The name <see cref="NameOther"/> gave <paramref name="schema"/> itself, where no <c>$ref</c> leads to it, or <c>null</c>.</summary>
	public string? NameOfValue(MermaidValue schema)
	{
		foreach (var other in _others)
		{
			if (ReferenceEquals(other.Schema, schema))
			{
				return other.Name;
			}
		}

		return null;
	}

	/// <summary>The name of the schema the <c>$ref</c> <paramref name="reference"/> refers to, or <c>null</c> when it refers to no named schema.</summary>
	public string? NameOf(string? reference)
	{
		if (reference is null)
		{
			return null;
		}

		foreach (var place in _places)
		{
			if (reference.StartsWith(place.Prefix, StringComparison.Ordinal)
				&& reference.IndexOf('/', place.Prefix.Length) < 0
				&& place.Names.TryGetValue(SchemaReferences.Unescape(reference.AsSpan(place.Prefix.Length)), out var name))
			{
				return name;
			}
		}

		if (reference == "#")
		{
			return _root;
		}

		foreach (var other in _others)
		{
			if (other.Pointer == reference)
			{
				return other.Name;
			}
		}

		return null;
	}

	/// <summary>Adds a definition of each named schema to <paramref name="tree"/>, whose level <paramref name="level"/> builds from the name and the schema.</summary>
	public void Define(LevelTree tree, Func<string, MermaidValue, Level> level)
	{
		foreach (var place in _places)
		{
			foreach (var (key, schema) in place.Schemas.Entries)
			{
				var name = place.Names[key];
				tree.Define(name, () => level(name, schema));
			}
		}

		foreach (var other in _others)
		{
			tree.Define(other.Name, () => level(other.Name, other.Schema));
		}
	}

	private sealed class Other(string pointer, string name, MermaidValue schema)
	{
		public string Pointer { get; } = pointer;

		public string Name { get; } = name;

		public MermaidValue Schema { get; } = schema;
	}

	private sealed class Place(string prefix, MermaidValue schemas)
	{
		/// <summary>What the <c>$ref</c> of a schema of this place starts with, such as <c>#/$defs/</c>.</summary>
		public string Prefix { get; } = prefix;

		public MermaidValue Schemas { get; } = schemas;

		/// <summary>The name of the schema of each key.</summary>
		public Dictionary<string, string> Names { get; } = new(StringComparer.Ordinal);
	}
}
