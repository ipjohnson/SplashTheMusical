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
	private readonly List<Place> _places = [];

	public SchemaNames(SchemaReferences references, IReadOnlyList<string> places)
	{
		var names = new HashSet<string>(StringComparer.Ordinal);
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
				while (!names.Add(name))
				{
					name = prefix + name;
				}

				place.Names.Add(key, name);
			}

			_places.Add(place);
		}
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
