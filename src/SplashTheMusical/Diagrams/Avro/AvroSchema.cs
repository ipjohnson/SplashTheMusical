namespace SplashTheMusical.Diagrams.Avro;

/// <summary>The kinds of <see cref="AvroSchema"/>.</summary>
internal enum AvroKind
{
	Primitive,
	Record,
	Enum,
	Fixed,
	Array,
	Map,
	Union,
}

/// <summary>
/// A schema as <see cref="AvroReader"/> read it. A use of a named type is the one instance that defines it, so a record
/// that names itself holds itself.
/// </summary>
internal sealed class AvroSchema(AvroKind kind, string name)
{
	public const string Null = "null";

	public AvroKind Kind { get; } = kind;

	/// <summary>A record's, an enum's or a fixed type's name with its namespace, a primitive's name, or the word <c>array</c>, <c>map</c> or <c>union</c>.</summary>
	public string Name { get; } = name;

	/// <summary>The logical type as a row shows it, such as <c>timestamp-millis</c> or <c>decimal(10, 2)</c>.</summary>
	public string? Logical { get; init; }

	public string? Doc { get; init; }

	public IReadOnlyList<string> Aliases { get; init; } = [];

	/// <summary>The schema of an array's items or of a map's values.</summary>
	public AvroSchema? Items { get; init; }

	/// <summary>A union's members, in their order.</summary>
	public IReadOnlyList<AvroSchema> Members { get; init; } = [];

	/// <summary>A record's fields, which the reader adds after it defines the record, because a field may name it.</summary>
	public List<AvroField> Fields { get; } = [];

	public IReadOnlyList<string> Symbols { get; init; } = [];

	/// <summary>The symbol an enum gives a reader for one it does not know.</summary>
	public string? Default { get; init; }

	/// <summary>A fixed type's number of bytes, as the schema writes it.</summary>
	public string? Size { get; init; }

	public bool IsNamed => Kind is AvroKind.Record or AvroKind.Enum or AvroKind.Fixed;

	public bool IsNull => Kind == AvroKind.Primitive && Name == Null;

	/// <summary>The name without the namespace.</summary>
	public string SimpleName => Name[(Name.LastIndexOf('.') + 1)..];

	/// <summary>The namespace of a named type, where the names its fields use are looked up, or an empty text.</summary>
	public string Namespace => NamespaceOf(Name);

	public static string NamespaceOf(string name)
	{
		var dot = name.LastIndexOf('.');
		return dot < 0 ? "" : name[..dot];
	}

	/// <summary>
	/// The schema under a union of it and <c>null</c>, with whether it may be null. A union of more members is itself.
	/// </summary>
	public AvroSchema Core(out bool nullable)
	{
		nullable = false;
		if (Kind != AvroKind.Union)
		{
			return this;
		}

		AvroSchema? only = null;
		var others = 0;
		foreach (var member in Members)
		{
			if (member.IsNull)
			{
				nullable = true;
			}
			else
			{
				only = member;
				others++;
			}
		}

		return nullable && others == 1 ? only! : this;
	}

	/// <summary>
	/// The type as a row shows it: a named type without its namespace when that is <paramref name="space"/>, an array as
	/// its items' type and <c>[]</c>, a map as <c>map&lt;long&gt;</c>, and a union's members with <c>|</c> between them. A
	/// logical type follows its base type, as in <c>long &lt;timestamp-millis&gt;</c>.
	/// </summary>
	/// <param name="withNull">Whether a union's text holds its <c>null</c>, which a row draws by itself.</param>
	public string Text(string space, bool withNull)
	{
		switch (Kind)
		{
			case AvroKind.Array:
				var items = Items!.Text(space, true);
				return (Items.Kind == AvroKind.Union ? $"({items})" : items) + "[]";
			case AvroKind.Map:
				return $"map<{Items!.Text(space, true)}>";
			case AvroKind.Union:
				var texts = new List<string>(Members.Count);
				foreach (var member in Members)
				{
					if (withNull || !member.IsNull)
					{
						texts.Add(member.Text(space, true));
					}
				}

				return texts.Count == 0 ? Name : string.Join(" | ", texts);
			default:
				var name = IsNamed && Namespace == space ? SimpleName : Name;
				return Logical is null ? name : $"{name} <{Logical}>";
		}
	}
}

/// <summary>A field of a record.</summary>
internal sealed class AvroField(string name, AvroSchema type)
{
	public string Name { get; } = name;

	public AvroSchema Type { get; } = type;

	/// <summary>The default as the schema writes it, on one line, or <c>null</c> when the field has none.</summary>
	public string? Default { get; init; }

	public string? Doc { get; init; }

	public IReadOnlyList<string> Aliases { get; init; } = [];

	/// <summary><c>descending</c> or <c>ignore</c>, or <c>null</c> for the order a field has by itself, ascending.</summary>
	public string? Order { get; init; }
}
