using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Avro;

/// <summary>
/// Maps an Avro schema onto a <see cref="LevelTree"/>. The top level is the root schema's, and each other record, enum and
/// fixed type is a definition that rows refer to by its name with its namespace, so a record that names itself or one
/// above it goes back up. docs/avro.md gives the rows of each level.
/// </summary>
internal static class AvroLevels
{
	private const string Separator = " · ";

	public static LevelTree Build(AvroDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var root = document.Schema;
		var tree = new LevelTree(LevelOf(root), root.IsNamed ? root.Name : null);
		foreach (var type in document.Types)
		{
			if (!ReferenceEquals(type, root))
			{
				tree.Define(type.Name, () => LevelOf(type));
			}
		}

		return tree;
	}

	private static Level LevelOf(AvroSchema schema) => schema.Kind switch
	{
		AvroKind.Record => Named(schema, FieldRows(schema)),
		AvroKind.Enum => Named(schema, SymbolRows(schema)),
		AvroKind.Fixed => Named(schema, FixedRows(schema)),
		AvroKind.Union => new Level { Title = schema.Name, Rows = MemberRows(schema, schema.Name, "") },
		AvroKind.Array => new Level { Title = schema.Name, Rows = [Row("items", schema.Items!, schema.Name, "", null)] },
		AvroKind.Map => new Level { Title = schema.Name, Rows = [Row("values", schema.Items!, schema.Name, "", null)] },
		_ => new Level { Title = schema.Name, Rows = [Row("value", schema, schema.Name, "", null)] },
	};

	private static Level Named(AvroSchema schema, List<LevelRow> rows) => new()
	{
		Title = schema.Name,
		Crumb = schema.SimpleName,
		Note = Join(SchemaValues.LineOf(schema.Doc), AliasText(schema.Aliases)),
		Rows = rows,
	};

	private static List<LevelRow> FieldRows(AvroSchema record)
	{
		var rows = new List<LevelRow>(record.Fields.Count);
		foreach (var field in record.Fields)
		{
			rows.Add(Row(field.Name, field.Type, record.SimpleName, record.Namespace, field));
		}

		return rows;
	}

	private static List<LevelRow> SymbolRows(AvroSchema type)
	{
		var rows = new List<LevelRow>(type.Symbols.Count);
		foreach (var symbol in type.Symbols)
		{
			rows.Add(new LevelRow { Name = symbol, Badges = symbol == type.Default ? [new LevelMark("default", LevelTone.Grey)] : [] });
		}

		return rows;
	}

	private static List<LevelRow> FixedRows(AvroSchema type)
	{
		var rows = new List<LevelRow> { new() { Name = "size", Preview = SizeText(type) } };
		if (type.Logical is { } logical)
		{
			rows.Add(new LevelRow { Name = "logical type", Preview = logical });
		}

		return rows;
	}

	/// <summary>The rows of a union: one per member, whose key is its type, which no other member has.</summary>
	private static List<LevelRow> MemberRows(AvroSchema union, string title, string space)
	{
		var rows = new List<LevelRow>(union.Members.Count);
		foreach (var member in union.Members)
		{
			var target = TargetOf(member);
			var name = member.Text(space, true);
			var key = member.IsNamed ? name : member.Name;
			rows.Add(new LevelRow
			{
				Name = name,
				Key = key,
				Chips = Symbols(target),
				Type = member.Kind switch
				{
					AvroKind.Record => "record",
					AvroKind.Enum => "enum",
					AvroKind.Fixed => "fixed",
					_ => null,
				},
				Preview = Join(SizeText(member), member.IsNamed ? SchemaValues.LineOf(member.Doc) : null),
				Reference = target.IsNamed ? target.Name : null,
				Child = target.Kind == AvroKind.Union ? () => UnionLevel(target, $"{title}.{key}", key, space) : null,
			});
		}

		return rows;
	}

	private static Level UnionLevel(AvroSchema union, string title, string crumb, string space) =>
		new() { Title = title, Crumb = crumb, Rows = MemberRows(union, title, space) };

	/// <param name="title">The title of the level the row is on, which the level of a union starts its own with.</param>
	/// <param name="space">The namespace whose types the row names without it.</param>
	/// <param name="field">The record's field the row shows, or <c>null</c> for an array's items or a map's values.</param>
	private static LevelRow Row(string name, AvroSchema type, string title, string space, AvroField? field)
	{
		var core = type.Core(out var nullable);
		var target = TargetOf(core);
		var badges = new List<LevelMark>();
		if (field?.Order is { } order)
		{
			badges.Add(new LevelMark("order: " + order, LevelTone.Grey));
		}

		if (field is not null && AliasText(field.Aliases) is { } aliases)
		{
			badges.Add(new LevelMark(aliases, LevelTone.Grey));
		}

		return new LevelRow
		{
			Name = name,
			Chips = Symbols(target),
			Badges = badges,
			Type = core.Text(space, false),
			Preview = Join(Join(field?.Default is { } value ? "= " + value : null, SizeText(core)), SchemaValues.LineOf(field?.Doc)),
			Flags = nullable ? LevelRowFlags.Nullable : LevelRowFlags.None,
			Reference = target.IsNamed ? target.Name : null,
			Child = target.Kind == AvroKind.Union ? () => UnionLevel(target, $"{title}.{name}", name, space) : null,
		};
	}

	/// <summary>The schema a row opens: the one in any arrays, maps and unions with <c>null</c>.</summary>
	private static AvroSchema TargetOf(AvroSchema schema)
	{
		var target = schema.Core(out _);
		while (target.Items is { } items)
		{
			target = items.Core(out _);
		}

		return target;
	}

	private static List<LevelMark> Symbols(AvroSchema type)
	{
		var chips = new List<LevelMark>(type.Symbols.Count);
		foreach (var symbol in type.Symbols)
		{
			chips.Add(new LevelMark(symbol));
		}

		return chips;
	}

	private static string? SizeText(AvroSchema type) => type.Size is { } size ? size == "1" ? "1 byte" : size + " bytes" : null;

	private static string? AliasText(IReadOnlyList<string> aliases) =>
		aliases.Count == 0 ? null : (aliases.Count == 1 ? "alias: " : "aliases: ") + string.Join(", ", aliases);

	private static string? Join(string? first, string? second) =>
		first is not null && second is not null ? first + Separator + second : first ?? second;
}
