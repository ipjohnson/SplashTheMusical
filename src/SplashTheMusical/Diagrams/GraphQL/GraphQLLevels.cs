using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>
/// Maps a GraphQL schema onto a <see cref="LevelTree"/>. The top level lists the types the operations start from and then
/// the others by kind. Each type is a definition that rows refer to by its name, so types that name each other go back up.
/// docs/graphql.md gives the rows of each level.
/// </summary>
internal sealed class GraphQLLevels
{
	/// <summary>The badge of a row whose type is not defined in the source.</summary>
	public const string NotDefined = "not defined";

	private const string Separator = " · ";
	private const string Deprecated = "deprecated";
	private const string Returns = "returns";

	/// <summary>The most characters of a default or a directive's arguments that a row or a note shows.</summary>
	private const int LongText = 120;

	/// <summary>The most characters of a directive in a badge, which a row leaves out when it has no room for the whole.</summary>
	private const int LongBadge = 24;

	/// <summary>The kinds after the types of the operations, in the order the top level lists them.</summary>
	private static readonly GraphQLKind[] Kinds = BuildKinds();

	private readonly GraphQLSchema _schema;

	private GraphQLLevels(GraphQLSchema schema)
	{
		_schema = schema;
	}

	private static GraphQLKind[] BuildKinds() =>
	[
		GraphQLKind.Object, GraphQLKind.Interface, GraphQLKind.Union, GraphQLKind.Input, GraphQLKind.Enum, GraphQLKind.Scalar,
		GraphQLKind.Directive,
	];

	public static LevelTree Build(GraphQLDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var levels = new GraphQLLevels(document.Schema);
		var tree = new LevelTree(levels.Root());
		foreach (var definition in document.Schema.Definitions)
		{
			if (HasLevel(definition))
			{
				tree.Define(GraphQLSchema.KeyOf(definition), () => levels.LevelOf(definition));
			}
		}

		return tree;
	}

	/// <summary>Whether a definition has more to show than its row: any but a scalar with no directive.</summary>
	private static bool HasLevel(GraphQLDefinition definition) => definition.Kind != GraphQLKind.Scalar || definition.Directives.Count > 0;

	private Level Root()
	{
		var rows = new List<LevelRow>(_schema.Definitions.Count);
		var roots = new HashSet<string>(StringComparer.Ordinal);
		foreach (var operation in _schema.Operations)
		{
			roots.Add(operation.Type.Name);
			rows.Add(NamedRow(operation.Type.Name, operation.Type.Name, operation.Name));
		}

		foreach (var kind in Kinds)
		{
			foreach (var definition in _schema.Definitions)
			{
				if (definition.Kind == kind && !roots.Contains(GraphQLSchema.KeyOf(definition)))
				{
					rows.Add(DefinitionRow(definition, GraphQLSchema.KeyOf(definition), GraphQLSchema.WordOf(kind)));
				}
			}
		}

		return new Level { Title = "Schema", Note = Join(SchemaValues.LineOf(_schema.Description), DirectivesText(_schema.Directives)), Rows = rows };
	}

	private Level LevelOf(GraphQLDefinition definition)
	{
		var rows = new List<LevelRow>();
		switch (definition.Kind)
		{
			case GraphQLKind.Scalar:
				foreach (var directive in definition.Directives)
				{
					rows.Add(new LevelRow { Name = "@" + directive.Name, Preview = ArgumentsText(directive) });
				}

				break;
			case GraphQLKind.Union:
				foreach (var member in definition.Members)
				{
					rows.Add(NamedRow(member.Name, member.Name, null));
				}

				break;
			case GraphQLKind.Enum:
				foreach (var value in definition.Values)
				{
					rows.Add(ValueRow(value));
				}

				break;
			case GraphQLKind.Input:
				AddInputs(rows, definition.Fields);
				break;
			case GraphQLKind.Directive:
				AddInputs(rows, definition.Arguments);
				foreach (var location in definition.Locations)
				{
					rows.Add(new LevelRow { Name = "on " + location });
				}

				break;
			default:
				foreach (var field in definition.Fields)
				{
					rows.Add(FieldRow(definition.Name, field));
				}

				AddInterfaces(rows, definition);
				break;
		}

		var note = Join(SchemaValues.LineOf(definition.Description), definition.Kind == GraphQLKind.Scalar ? null : DirectivesText(definition.Directives));
		return new Level
		{
			Title = GraphQLSchema.KeyOf(definition),
			Note = definition.IsRepeatable ? Join("repeatable", note) : note,
			Rows = rows,
		};
	}

	/// <summary>Adds the interfaces a type implements, and for an interface the types that implement it.</summary>
	/// <remarks>Each name has a space, so it is the key of no field.</remarks>
	private void AddInterfaces(List<LevelRow> rows, GraphQLDefinition definition)
	{
		foreach (var type in definition.Interfaces)
		{
			rows.Add(NamedRow(type.Name, "implements " + type.Name, null));
		}

		if (definition.Kind != GraphQLKind.Interface)
		{
			return;
		}

		foreach (var other in _schema.Definitions)
		{
			foreach (var type in other.Interfaces)
			{
				if (type.Name == definition.Name)
				{
					rows.Add(DefinitionRow(other, "implemented by " + other.Name, GraphQLSchema.WordOf(other.Kind)));
				}
			}
		}
	}

	/// <summary>The row of a type that is named alone, as a union's member is, with its kind or <paramref name="word"/> for its type.</summary>
	private LevelRow NamedRow(string type, string name, string? word) =>
		_schema.TypeOf(type) is { } definition
			? DefinitionRow(definition, name, word ?? GraphQLSchema.WordOf(definition.Kind))
			: new LevelRow { Name = name, Badges = Badges(type, []), Type = word };

	private static LevelRow DefinitionRow(GraphQLDefinition definition, string name, string word) => new()
	{
		Name = name,
		Type = word,
		Preview = Join(CountText(definition), SchemaValues.LineOf(definition.Description)),
		Reference = HasLevel(definition) ? GraphQLSchema.KeyOf(definition) : null,
	};

	private static string? CountText(GraphQLDefinition definition) => definition.Kind switch
	{
		GraphQLKind.Union => Count(definition.Members.Count, "type"),
		GraphQLKind.Enum => Count(definition.Values.Count, "value"),
		GraphQLKind.Directive => definition.Arguments.Count == 0 ? null : Count(definition.Arguments.Count, "argument"),
		GraphQLKind.Scalar => null,
		_ => Count(definition.Fields.Count, "field"),
	};

	private static string Count(int count, string word) => count == 1 ? "1 " + word : $"{count} {word}s";

	private LevelRow FieldRow(string owner, GraphQLField field)
	{
		if (field.Arguments.Count == 0)
		{
			return InputRow(field, field.Name, null);
		}

		var chips = new List<LevelMark>(field.Arguments.Count);
		foreach (var argument in field.Arguments)
		{
			// The colon keeps a first chip with the text of the name from standing in the name's place.
			chips.Add(new LevelMark(argument.Name == field.Name ? argument.Name + ":" : argument.Name, LevelTone.Blue));
		}

		return new LevelRow
		{
			Name = field.Name,
			Chips = chips,
			Badges = Badges(field.Type.Name, field.Directives),
			Type = field.Type.Text,
			Preview = Join(DeprecationOf(field.Directives), SchemaValues.LineOf(field.Description)),
			Flags = FlagsOf(field.Directives),
			Child = () => ArgumentsLevel(owner, field),
		};
	}

	/// <summary>The level of a field with arguments: each argument, and then the type the field returns.</summary>
	private Level ArgumentsLevel(string owner, GraphQLField field)
	{
		var rows = new List<LevelRow>(field.Arguments.Count + 1);
		AddInputs(rows, field.Arguments);
		string? key = null;
		foreach (var argument in field.Arguments)
		{
			if (argument.Name == Returns)
			{
				key = Returns + " " + field.Type.Name;
			}
		}

		rows.Add(InputRow(new GraphQLField(Returns, field.Place, field.Type), Returns, key));
		return new Level
		{
			Title = $"{owner}.{field.Name}",
			Crumb = field.Name,
			Note = Join(Join(DeprecationOf(field.Directives), SchemaValues.LineOf(field.Description)), DirectivesText(field.Directives)),
			Rows = rows,
		};
	}

	private void AddInputs(List<LevelRow> rows, IReadOnlyList<GraphQLField> fields)
	{
		foreach (var field in fields)
		{
			rows.Add(InputRow(field, field.Name, null));
		}
	}

	/// <summary>The row of an argument, an input field or a field with no arguments, which opens its type.</summary>
	private LevelRow InputRow(GraphQLField field, string name, string? key)
	{
		var type = _schema.TypeOf(field.Type.Name);
		var chips = new List<LevelMark>();

		// A first chip with the text of the name would stand in the name's place.
		if (type is not null && type.Values.Count > 0 && type.Values[0].Name != name)
		{
			foreach (var value in type.Values)
			{
				chips.Add(new LevelMark(value.Name));
			}
		}

		return new LevelRow
		{
			Name = name,
			Key = key,
			Chips = chips,
			Badges = Badges(field.Type.Name, field.Directives),
			Type = field.Type.Text,
			Preview = Join(
				Join(field.Default is { } given ? "= " + Short(given.Text, LongText) : null, DeprecationOf(field.Directives)),
				SchemaValues.LineOf(field.Description)),
			Flags = FlagsOf(field.Directives),
			Reference = type is not null && HasLevel(type) ? type.Name : null,
		};
	}

	private static LevelRow ValueRow(GraphQLEnumValue value) => new()
	{
		Name = value.Name,
		Badges = DirectiveBadges([], value.Directives),
		Preview = Join(DeprecationOf(value.Directives), SchemaValues.LineOf(value.Description)),
		Flags = FlagsOf(value.Directives),
	};

	private List<LevelMark> Badges(string type, IReadOnlyList<GraphQLDirective> directives)
	{
		var badges = new List<LevelMark>();
		if (!_schema.Defines(type))
		{
			badges.Add(new LevelMark(NotDefined, LevelTone.Amber));
		}

		return DirectiveBadges(badges, directives);
	}

	/// <summary><paramref name="badges"/> with a badge for each directive but <c>@deprecated</c>, which strikes the name through.</summary>
	private static List<LevelMark> DirectiveBadges(List<LevelMark> badges, IReadOnlyList<GraphQLDirective> directives)
	{
		foreach (var directive in directives)
		{
			if (directive.Name == Deprecated)
			{
				continue;
			}

			var text = TextOf(directive);
			if (text.Length > LongBadge)
			{
				text = directive.Arguments.Count > 0 ? Short("@" + directive.Name, LongBadge - 3) + "(…)" : Short(text, LongBadge);
			}

			badges.Add(new LevelMark(text, LevelTone.Grey));
		}

		return badges;
	}

	private static LevelRowFlags FlagsOf(IReadOnlyList<GraphQLDirective> directives) =>
		DeprecationOf(directives) is null ? LevelRowFlags.None : LevelRowFlags.Deprecated;

	/// <summary>Why a field, an argument or a value is deprecated, or <c>null</c> when it is not. The specification gives the reason of a <c>@deprecated</c> that has none.</summary>
	private static string? DeprecationOf(IReadOnlyList<GraphQLDirective> directives)
	{
		foreach (var directive in directives)
		{
			if (directive.Name == Deprecated)
			{
				var reason = "No longer supported";
				foreach (var argument in directive.Arguments)
				{
					if (argument.Name == "reason" && SchemaValues.LineOf(argument.Value.Content) is { } given)
					{
						reason = given;
					}
				}

				return "Deprecated: " + reason;
			}
		}

		return null;
	}

	private static string? DirectivesText(IReadOnlyList<GraphQLDirective> directives)
	{
		string? text = null;
		foreach (var directive in directives)
		{
			if (directive.Name != Deprecated)
			{
				text = text is null ? TextOf(directive) : text + " " + TextOf(directive);
			}
		}

		return text;
	}

	private static string TextOf(GraphQLDirective directive) =>
		"@" + directive.Name + (ArgumentsText(directive) is { } arguments ? $"({arguments})" : "");

	private static string? ArgumentsText(GraphQLDirective directive)
	{
		string? text = null;
		foreach (var argument in directive.Arguments)
		{
			var one = $"{argument.Name}: {argument.Value.Text}";
			text = text is null ? one : $"{text}, {one}";
		}

		return text is null ? null : Short(text, LongText);
	}

	private static string Short(string text, int length)
	{
		if (text.Length <= length)
		{
			return text;
		}

		return text[..(char.IsHighSurrogate(text[length - 1]) ? length - 1 : length)] + "…";
	}

	private static string? Join(string? first, string? second) =>
		first is not null && second is not null ? first + Separator + second : first ?? second;
}
