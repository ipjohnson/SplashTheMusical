using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.JsonSchema;

/// <summary>
/// Maps a JSON Schema onto a <see cref="LevelTree"/>. The top level lists the root schema's fields, then a row for
/// <c>$defs</c> or <c>definitions</c> that opens the schemas it holds. A root that describes nothing lists those schemas
/// itself. <see cref="SchemaLevels"/> maps each schema.
/// </summary>
internal static class JsonSchemaLevels
{
	/// <param name="schema">The schema.</param>
	/// <param name="frame">The frame the levels are drawn in, or <c>null</c> for <see cref="LevelFrame.Default"/>. A row that it has no room for opens a level.</param>
	public static LevelTree Build(ResolvedSchema schema, LevelFrame? frame = null)
	{
		var levels = new SchemaLevels(schema.References, schema.Names, [SchemaFilter.Required(), SchemaFilter.All()], jsonSchema: true, frame);
		var silent = levels.IsSilent(schema.Root);
		var rows = new List<LevelRow>();
		foreach (var place in ResolvedSchema.Places)
		{
			var named = schema.Names.In("#/" + place);
			if (named.Count == 0)
			{
				continue;
			}

			if (silent)
			{
				rows.AddRange(Definitions(levels, named));
				continue;
			}

			rows.Add(new LevelRow
			{
				Name = place,
				// A field may have the name of the keyword, and a focus takes the first row of a key.
				Key = SchemaValues.Get(SchemaValues.Get(schema.Root, "properties"), place) is null ? null : "#/" + place,
				Preview = named.Count == 1 ? "1 schema" : $"{JsNumber.ToString(named.Count)} schemas",
				Child = () => new Level { Title = place, Rows = Definitions(levels, named) },
			});
		}

		var root = silent && rows.Count > 0
			? new Level { Title = schema.Title, Note = SchemaValues.FirstLine(SchemaValues.Get(schema.Root, "description")), Rows = rows }
			: levels.Root(schema.Title, schema.Root, rows);
		var tree = new LevelTree(root, schema.RootName);
		levels.Define(tree);
		return tree;
	}

	private static List<LevelRow> Definitions(SchemaLevels levels, List<(string Key, string Name, MermaidValue Schema)> named)
	{
		var rows = new List<LevelRow>(named.Count);
		foreach (var (key, name, schema) in named)
		{
			rows.Add(levels.DefinitionRow(key, name, schema));
		}

		return rows;
	}
}
