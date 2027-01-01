using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Avro;

/// <summary>
/// Reads an Avro schema, in JSON after the keyword line <c>avro</c>, into an <see cref="AvroDocument"/>. Each name is
/// looked up in the namespace of the type around it and is defined before it is used, in the order of the text, as the
/// specification of Avro 1.12 says under Names.
/// </summary>
/// <remarks>
/// What stops a drawing is an error, such as a name with no definition. What Avro refuses and a level can still show, such
/// as a default of another type, is a warning.
/// </remarks>
internal sealed class AvroReader
{
	private const string NoSchema = "An Avro schema is the name of a type, an object with a type, or a list of the types of a union.";

	/// <summary>The most characters of a default that a row is given.</summary>
	private const int LongDefault = 120;

	private readonly DiagramParseContext _context;
	private readonly string _text;
	private readonly Dictionary<string, AvroSchema> _types = new(StringComparer.Ordinal);
	private readonly List<AvroSchema> _named = [];

	private AvroReader(DiagramParseContext context, string text)
	{
		_context = context;
		_text = text;
	}

	public static AvroDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), AvroDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var (line, column) = TextPosition.Of(source, start);
		var text = source[start..];
		if (text.IsWhiteSpace())
		{
			context.AddError(NoSchema, line, column);
			return null;
		}

		var errors = SchemaSource.CountErrors(context);
		if (SchemaSource.ReadJsonNode(text, context, ResourceGuard.Start(source, context), line, column) is not { } root)
		{
			return null;
		}

		var reader = new AvroReader(context, text.ToString());
		var schema = reader.Schema(root, "");
		return schema is null || SchemaSource.CountErrors(context) > errors
			? null
			: new AvroDocument { Text = reader._text, Schema = schema, Types = reader._named };
	}

	/// <summary>The schema of <paramref name="node"/>, or <c>null</c> with an error.</summary>
	/// <param name="space">The namespace of the named type around the schema, or an empty text.</param>
	private AvroSchema? Schema(JsonNode node, string space)
	{
		_context.Checkpoint.Check();
		switch (node.Kind)
		{
			case JsonKind.String:
				return Use(node, space);
			case JsonKind.Array:
				return Union(node, space);
			case JsonKind.Object:
				break;
			default:
				Error(NoSchema, node);
				return null;
		}

		if (node.Get("type") is not { Kind: JsonKind.String } type)
		{
			Error("A schema that is an object has a type, which is the name of a type, such as \"record\" or \"string\".", node.Get("type") ?? node);
			return null;
		}

		switch (type.Text)
		{
			// A protocol's errors are records of this type.
			case "record" or "error":
				return Record(node, space);
			case "enum":
				return Enum(node, space);
			case "fixed":
				return Fixed(node, space);
			case "array":
				return Container(AvroKind.Array, node, "items", space);
			case "map":
				return Container(AvroKind.Map, node, "values", space);
			default:
				return IsPrimitive(type.Text!) ? new AvroSchema(AvroKind.Primitive, type.Text!) { Logical = Logical(node) } : Use(type, space);
		}
	}

	/// <summary>The primitive or the defined type that a name stands for.</summary>
	private AvroSchema? Use(JsonNode node, string space)
	{
		var name = node.Text!;
		if (IsPrimitive(name))
		{
			return new AvroSchema(AvroKind.Primitive, name);
		}

		var full = Full(name, space);
		if (_types.TryGetValue(full, out var type))
		{
			return type;
		}

		// Avro's own Java reader looks a name up with no namespace when its namespace has no such type.
		if (_types.TryGetValue(name, out type))
		{
			Warn($"The name '{name}' stands for '{full}' here, which is not defined. The type '{name}', which has no namespace, is taken, as Avro's Java reader takes it.", node);
			return type;
		}

		Error($"The type '{full}' is not defined before this use. Avro defines a type where it is first used.", node);
		return null;
	}

	private AvroSchema? Union(JsonNode node, string space)
	{
		var members = new List<AvroSchema>(node.Items.Count);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in node.Items)
		{
			if (Schema(item, space) is not { } member)
			{
				continue;
			}

			if (member.Kind == AvroKind.Union)
			{
				Error("A union may not hold another union.", item);
			}
			else if (!seen.Add(member.Name))
			{
				Error($"The union holds the type '{member.Name}' twice.", item);
			}
			else
			{
				members.Add(member);
			}
		}

		return new AvroSchema(AvroKind.Union, "union") { Members = members };
	}

	private AvroSchema? Container(AvroKind kind, JsonNode node, string key, string space)
	{
		var name = kind == AvroKind.Array ? "array" : "map";
		if (node.Get(key) is not { } items)
		{
			Error($"The {name} has no {key}, which is the schema of each of its values.", node);
			return null;
		}

		return Schema(items, space) is { } schema ? new AvroSchema(kind, name) { Items = schema, Logical = Logical(node) } : null;
	}

	private AvroSchema? Record(JsonNode node, string space)
	{
		if (DefinitionName(node, space, "record") is not { } name)
		{
			return null;
		}

		var record = new AvroSchema(AvroKind.Record, name) { Doc = TextOf(node, "doc"), Aliases = Aliases(node) };
		Define(record);
		if (node.Get("fields") is not { Kind: JsonKind.Array } fields)
		{
			Error($"The record '{name}' has no fields, which are a list.", node.Get("fields") ?? node);
			return null;
		}

		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in fields.Items)
		{
			if (Field(item, record, seen) is { } field)
			{
				record.Fields.Add(field);
			}
		}

		return record;
	}

	private AvroField? Field(JsonNode node, AvroSchema record, HashSet<string> seen)
	{
		if (node.Kind != JsonKind.Object)
		{
			Error($"A field of the record '{record.Name}' is an object of its name and type.", node);
			return null;
		}

		if (TextOf(node, "name") is not { Length: > 0 } name)
		{
			Error($"A field of the record '{record.Name}' has no name.", node.Get("name") ?? node);
			return null;
		}

		CheckName(name, node.Get("name")!);
		if (!seen.Add(name))
		{
			Error($"The record '{record.Name}' has the field '{name}' twice.", node.Get("name")!);
			return null;
		}

		if (node.Get("type") is not { } typeNode)
		{
			Error($"The field '{name}' has no type.", node);
			return null;
		}

		if (Schema(typeNode, record.Namespace) is not { } type)
		{
			return null;
		}

		var value = node.Get("default");
		if (value is not null)
		{
			CheckDefault(name, type, value, record.Namespace);
		}

		return new AvroField(name, type)
		{
			Default = value is null ? null : OneLine(value),
			Doc = TextOf(node, "doc"),
			Aliases = Aliases(node),
			Order = Order(name, node.Get("order")),
		};
	}

	private string? Order(string field, JsonNode? node)
	{
		if (node is null || node is { Kind: JsonKind.String, Text: "ascending" })
		{
			return null;
		}

		if (node is { Kind: JsonKind.String, Text: "descending" or "ignore" })
		{
			return node.Text;
		}

		Warn($"The order of the field '{field}' is not ascending, descending or ignore.", node);
		return null;
	}

	private AvroSchema? Enum(JsonNode node, string space)
	{
		if (DefinitionName(node, space, "enum") is not { } name)
		{
			return null;
		}

		if (node.Get("symbols") is not { Kind: JsonKind.Array } list)
		{
			Error($"The enum '{name}' has no symbols, which are a list.", node.Get("symbols") ?? node);
			return null;
		}

		var symbols = new List<string>(list.Items.Count);
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in list.Items)
		{
			if (item.Kind != JsonKind.String)
			{
				Error($"A symbol of the enum '{name}' is a name in quotes.", item);
			}
			else if (!seen.Add(item.Text!))
			{
				Error($"The enum '{name}' has the symbol '{item.Text}' twice.", item);
			}
			else
			{
				CheckName(item.Text!, item);
				symbols.Add(item.Text!);
			}
		}

		var standard = node.Get("default");
		if (standard is not null && !(standard.Kind == JsonKind.String && seen.Contains(standard.Text!)))
		{
			Warn($"The default of the enum '{name}' is not one of its symbols.", standard);
		}

		return Define(new AvroSchema(AvroKind.Enum, name) { Doc = TextOf(node, "doc"), Aliases = Aliases(node), Symbols = symbols, Default = standard?.Text });
	}

	private AvroSchema? Fixed(JsonNode node, string space)
	{
		if (DefinitionName(node, space, "fixed type") is not { } name)
		{
			return null;
		}

		if (node.Get("size") is not { Kind: JsonKind.Number, Number: >= 0 } size || !IsWhole(size))
		{
			Error($"The fixed type '{name}' has no size, which is its number of bytes.", node.Get("size") ?? node);
			return null;
		}

		return Define(new AvroSchema(AvroKind.Fixed, name) { Logical = Logical(node), Doc = TextOf(node, "doc"), Aliases = Aliases(node), Size = size.Text });
	}

	private AvroSchema Define(AvroSchema type)
	{
		_types.Add(type.Name, type);
		_named.Add(type);
		return type;
	}

	/// <summary>The name with its namespace that <paramref name="node"/> defines, or <c>null</c> with an error when it has none or one that is taken.</summary>
	private string? DefinitionName(JsonNode node, string space, string kind)
	{
		if (TextOf(node, "name") is not { Length: > 0 } name)
		{
			Error($"The {kind} has no name.", node.Get("name") ?? node);
			return null;
		}

		var place = node.Get("name")!;
		var full = Full(name, TextOf(node, "namespace") ?? space);
		if (_types.ContainsKey(full))
		{
			Error($"The type '{full}' is defined twice.", place);
			return null;
		}

		CheckName(full, place);
		if (IsPrimitive(full[(full.LastIndexOf('.') + 1)..]))
		{
			Warn($"The {kind} '{full}' has the name of a primitive type, which Avro does not allow.", place);
		}

		return full;
	}

	/// <summary>A name with a dot holds its namespace itself.</summary>
	private static string Full(string name, string space) => space.Length == 0 || name.Contains('.') ? name : $"{space}.{name}";

	private void CheckName(string name, JsonNode place)
	{
		var starts = true;
		foreach (var c in name)
		{
			if (c == '.' && !starts)
			{
				starts = true;
			}
			else if (char.IsAsciiLetter(c) || c == '_' || (char.IsAsciiDigit(c) && !starts))
			{
				starts = false;
			}
			else
			{
				starts = true;
				break;
			}
		}

		if (starts)
		{
			Warn($"'{name}' is not a name Avro allows. A name starts with a letter or _ and holds only letters, digits and _.", place);
		}
	}

	/// <summary>
	/// Warns of a default that is no value of the field's type. Avro before 1.12 wants a union's default to be of its first
	/// member, and 1.12 of any member.
	/// </summary>
	private void CheckDefault(string field, AvroSchema type, JsonNode value, string space)
	{
		if (!Fits(type, value))
		{
			Warn($"The default of the field '{field}' is not a value of its type, {type.Text(space, true)}.", value);
		}
		else if (type.Kind == AvroKind.Union && !Fits(type.Members[0], value))
		{
			Warn($"The default of the field '{field}' is not of {type.Members[0].Text(space, true)}, the first type of its union, as Avro before 1.12 needs it to be.", value);
		}
	}

	private static bool Fits(AvroSchema type, JsonNode value)
	{
		switch (type.Kind)
		{
			case AvroKind.Record or AvroKind.Map:
				return value.Kind == JsonKind.Object;
			case AvroKind.Array:
				return value.Kind == JsonKind.Array;
			case AvroKind.Fixed:
				return value.Kind == JsonKind.String;
			case AvroKind.Enum:
				return value.Kind == JsonKind.String && Holds(type.Symbols, value.Text!);
			case AvroKind.Union:
				foreach (var member in type.Members)
				{
					if (Fits(member, value))
					{
						return true;
					}
				}

				return false;
			default:
				return type.Name switch
				{
					AvroSchema.Null => value.Kind == JsonKind.Null,
					"boolean" => value.Kind == JsonKind.Boolean,
					"int" => IsWhole(value) && value.Number is >= int.MinValue and <= int.MaxValue,
					"long" => IsWhole(value),
					// Avro's Java reader takes the numbers that JSON has no literal of as strings.
					"float" or "double" => value.Kind == JsonKind.Number || (value.Kind == JsonKind.String && value.Text is "NaN" or "Infinity" or "-Infinity"),
					_ => value.Kind == JsonKind.String,
				};
		}
	}

	private static bool Holds(IReadOnlyList<string> symbols, string symbol)
	{
		foreach (var each in symbols)
		{
			if (each == symbol)
			{
				return true;
			}
		}

		return false;
	}

	private static bool IsWhole(JsonNode value) => value.Kind == JsonKind.Number && value.Text!.AsSpan().IndexOfAny('.', 'e', 'E') < 0;

	private static bool IsPrimitive(string name) =>
		name is AvroSchema.Null or "boolean" or "int" or "long" or "float" or "double" or "bytes" or "string";

	/// <summary>The logical type as a row shows it. A decimal whose precision or scale is not valid has none, as the specification says.</summary>
	private static string? Logical(JsonNode node)
	{
		var name = TextOf(node, "logicalType");
		if (name != "decimal")
		{
			return string.IsNullOrEmpty(name) ? null : name;
		}

		if (node.Get("precision") is not { Number: > 0 } precision || !IsWhole(precision))
		{
			return null;
		}

		var scale = node.Get("scale");
		if (scale is not null && !(IsWhole(scale) && scale.Number >= 0 && scale.Number <= precision.Number))
		{
			return null;
		}

		return $"{name}({precision.Text}, {scale?.Text ?? "0"})";
	}

	private static string? TextOf(JsonNode node, string key) => node.Get(key) is { Kind: JsonKind.String } value ? value.Text : null;

	private static List<string> Aliases(JsonNode node)
	{
		var aliases = new List<string>();
		if (node.Get("aliases") is { } list)
		{
			foreach (var item in list.Items)
			{
				if (item is { Kind: JsonKind.String, Text: { } alias })
				{
					aliases.Add(alias);
				}
			}
		}

		return aliases;
	}

	/// <summary>The text of <paramref name="value"/> as the schema writes it, with each line break and the indent after it as one space.</summary>
	private string OneLine(JsonNode value)
	{
		var line = new StringBuilder();
		var breaks = false;
		for (var i = value.Offset; i < value.Offset + value.Length; i++)
		{
			var c = _text[i];
			if (c is '\r' or '\n' or '\t' || (breaks && c == ' '))
			{
				breaks = true;
				continue;
			}

			if (line.Length >= LongDefault)
			{
				return line.Append('…').ToString();
			}

			if (breaks)
			{
				line.Append(' ');
				breaks = false;
			}

			line.Append(c);
		}

		return line.ToString();
	}

	private void Error(string message, JsonNode place) => _context.AddError(message, place.Line, place.Column, place.Length);

	private void Warn(string message, JsonNode place) =>
		_context.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, place.Line, place.Column) { Length = place.Length });
}
