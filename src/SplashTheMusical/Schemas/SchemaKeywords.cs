using System.Text;

namespace SplashTheMusical.Schemas;

/// <summary>
/// Reads the keywords of a JSON Schema whose form differs between the drafts, and gives the texts a row shows for a
/// schema's constraints and conditions. Each keyword is read in the form of any draft, whichever the schema names.
/// </summary>
internal static class SchemaKeywords
{
	/// <summary>The most characters of a <c>pattern</c> a constraint shows.</summary>
	public const int MaxPattern = 32;

	/// <summary>The one keyword of a constraint whose value may be of any length.</summary>
	public const string Pattern = "pattern";

	/// <summary>The most values of an <c>enum</c> a condition shows.</summary>
	private const int MaxConditionValues = 3;

	private static readonly string[] OwnKeywords = BuildOwnKeywords();

	private static readonly string[] FieldKeywords = BuildFieldKeywords();

	private static readonly string[] ConstraintKeywords = BuildConstraintKeywords();

	private static string[] BuildOwnKeywords() =>
		["patternProperties", "propertyNames", "dependentRequired", "dependentSchemas", "dependencies", "if", "not", "required"];

	private static string[] BuildFieldKeywords() => ["properties", "allOf", "oneOf", "anyOf"];

	private static string[] BuildConstraintKeywords() =>
	[
		"minimum", "exclusiveMinimum", "maximum", "exclusiveMaximum", "multipleOf", "minLength", "maxLength", "minItems", "maxItems",
		"uniqueItems", "minProperties", "maxProperties", Pattern,
	];

	/// <summary>Whether a schema describes the fields of an object, or is a composition or a condition of schemas.</summary>
	public static bool DescribesFields(MermaidValue schema) => Has(schema, FieldKeywords) || HasOwnRows(schema);

	/// <summary>Whether a schema has rows of keywords that only the levels of a JSON Schema show, or of fields it does not name.</summary>
	public static bool HasOwnRows(MermaidValue schema) =>
		schema["additionalProperties"] is { Kind: MermaidValueKind.Mapping }
		|| schema["unevaluatedProperties"] is { Kind: MermaidValueKind.Mapping }
		|| Has(schema, OwnKeywords);

	private static bool Has(MermaidValue schema, string[] keywords)
	{
		foreach (var keyword in keywords)
		{
			if (schema[keyword] is { } value && (value.Kind == MermaidValueKind.Boolean
				|| (value.Kind == MermaidValueKind.Mapping && value.Entries.Count > 0)
				|| (value.Kind == MermaidValueKind.Sequence && value.Items.Count > 0)))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The names of <c>type</c>, without <c>null</c>.</summary>
	public static List<string> Types(MermaidValue schema)
	{
		var types = new List<string>(1);
		var type = schema["type"];
		if (type is { Kind: MermaidValueKind.Sequence })
		{
			foreach (var item in type.Items)
			{
				if (SchemaValues.Text(item) is { } name && name != "null")
				{
					types.Add(name);
				}
			}
		}
		else if (SchemaValues.Text(type) is { } single)
		{
			types.Add(single);
		}

		return types;
	}

	/// <summary>Whether a schema is one of an array: its <c>type</c> says so, or it has no type and describes items.</summary>
	public static bool IsArray(MermaidValue schema)
	{
		var types = Types(schema);
		return types.Contains("array") || (types.Count == 0 && schema["type"] is null && (schema["items"] is not null || schema["prefixItems"] is not null));
	}

	/// <summary>The schemas of an array's first items: <c>prefixItems</c>, or the list that <c>items</c> is before draft 2020-12.</summary>
	public static IReadOnlyList<MermaidValue> Prefix(MermaidValue schema) =>
		schema["prefixItems"] is { Kind: MermaidValueKind.Sequence } prefix ? prefix.Items
		: schema["items"] is { Kind: MermaidValueKind.Sequence } items ? items.Items
		: [];

	/// <summary>
	/// The schema of the items after <see cref="Prefix"/>: <c>items</c>, or <c>additionalItems</c> where <c>items</c> is a
	/// list. <c>null</c> when the schema gives none, and any item is valid.
	/// </summary>
	public static MermaidValue? Rest(MermaidValue schema)
	{
		var items = schema["items"];
		return items is { Kind: MermaidValueKind.Sequence } ? schema["additionalItems"] : items;
	}

	/// <summary>
	/// The constraints of a schema in short form, such as <c>1 to 64 chars, /^[a-z]+$/</c> or <c>&gt; 0</c>, or
	/// <c>null</c> when it has none. A pattern is cut after <see cref="MaxPattern"/> characters, unless
	/// <paramref name="whole"/> holds.
	/// </summary>
	public static string? Constraints(MermaidValue? schema, bool whole = false)
	{
		if (schema is not { Kind: MermaidValueKind.Mapping })
		{
			return null;
		}

		var text = new StringBuilder();
		Add(text, Bounds(schema));
		if (Number(schema["multipleOf"]) is { } step)
		{
			Add(text, $"multiple of {JsNumber.ToString(step)}");
		}

		Add(text, Count(schema, "minLength", "maxLength", "char", "chars"));
		Add(text, Count(schema, "minItems", "maxItems", "item", "items"));
		if (schema["uniqueItems"] is { Kind: MermaidValueKind.Boolean, Boolean: true })
		{
			Add(text, "unique");
		}

		Add(text, Count(schema, "minProperties", "maxProperties", "field", "fields"));
		if (PatternOf(schema) is { } pattern)
		{
			Add(text, $"/{(whole ? pattern : Cut(pattern))}/");
		}

		return text.Length == 0 ? null : text.ToString();
	}

	/// <summary>The schema's <c>pattern</c>, or <c>null</c> when it has none.</summary>
	public static string? PatternOf(MermaidValue? schema) =>
		SchemaValues.Get(schema, Pattern) is { Kind: MermaidValueKind.String } pattern ? pattern.String : null;

	/// <summary>Whether <see cref="Constraints"/> cuts the schema's <c>pattern</c>.</summary>
	public static bool CutsPattern(MermaidValue? schema) => PatternOf(schema) is { Length: > MaxPattern };

	/// <summary>Each keyword that <see cref="Constraints"/> reads, with its value as the schema writes it.</summary>
	public static List<(string Keyword, string Value)> EachConstraint(MermaidValue schema)
	{
		var each = new List<(string Keyword, string Value)>();
		foreach (var keyword in ConstraintKeywords)
		{
			if (schema[keyword] is { } value
				&& (keyword == Pattern ? value.Kind == MermaidValueKind.String : value is { Kind: MermaidValueKind.Number } or { Kind: MermaidValueKind.Boolean, Boolean: true })
				&& SchemaValues.Text(value) is { } text)
			{
				each.Add((keyword, text));
			}
		}

		return each;
	}

	/// <summary>
	/// What an inline schema asks of the fields it names, such as <c>country = US</c> for a <c>const</c>,
	/// <c>requires card</c> for a required field it does not describe, or <c>without card</c> for a field it forbids.
	/// <c>null</c> when it asks none of them.
	/// </summary>
	public static string? Condition(MermaidValue? schema)
	{
		if (schema is not { Kind: MermaidValueKind.Mapping })
		{
			return null;
		}

		var text = new StringBuilder();
		var properties = schema["properties"] is { Kind: MermaidValueKind.Mapping } mapping ? mapping : null;
		if (properties is not null)
		{
			foreach (var (name, property) in properties.Entries)
			{
				if (ValuesOf(property) is { } values)
				{
					Add(text, $"{name} = {values}");
				}
			}
		}

		var missing = new List<string>();
		foreach (var name in Names(schema["required"]))
		{
			if (properties?[name] is null)
			{
				missing.Add(name);
			}
		}

		if (missing.Count > 0)
		{
			Add(text, "requires " + string.Join(", ", missing));
		}

		if (SchemaValues.Get(schema, "not") is { Kind: MermaidValueKind.Mapping } forbidden && forbidden.Entries.Count == 1 && Names(forbidden["required"]) is { Count: 1 } names)
		{
			Add(text, "without " + names[0]);
		}

		return text.Length == 0 ? null : text.ToString();
	}

	/// <summary>The texts of a list of names, such as <c>required</c>.</summary>
	public static List<string> Names(MermaidValue? list)
	{
		var names = new List<string>();
		if (list is { Kind: MermaidValueKind.Sequence })
		{
			foreach (var item in list.Items)
			{
				if (SchemaValues.Text(item) is { } name)
				{
					names.Add(name);
				}
			}
		}

		return names;
	}

	private static string? ValuesOf(MermaidValue property)
	{
		if (SchemaValues.Get(property, "const") is { } constant)
		{
			return SchemaValues.Text(constant);
		}

		if (SchemaValues.Get(property, "enum") is not { Kind: MermaidValueKind.Sequence } values || values.Items.Count is 0 or > MaxConditionValues)
		{
			return null;
		}

		var texts = Names(values);
		return texts.Count == values.Items.Count ? string.Join(" or ", texts) : null;
	}

	private static double? Number(MermaidValue? value) => value is { Kind: MermaidValueKind.Number } ? value.Number : null;

	// Draft 4 writes an exclusive bound as minimum: 0 and exclusiveMinimum: true, and the later drafts as exclusiveMinimum: 0.
	private static string? Bounds(MermaidValue schema)
	{
		var low = Bound(schema, "minimum", "exclusiveMinimum", 1, out var above);
		var high = Bound(schema, "maximum", "exclusiveMaximum", -1, out var below);
		if (low is { } from && high is { } to && !above && !below)
		{
			return from == to ? $"= {JsNumber.ToString(from)}" : $"{JsNumber.ToString(from)} to {JsNumber.ToString(to)}";
		}

		var lower = low is { } least ? $"{(above ? ">" : "≥")} {JsNumber.ToString(least)}" : null;
		var upper = high is { } most ? $"{(below ? "<" : "≤")} {JsNumber.ToString(most)}" : null;
		return lower is null ? upper : upper is null ? lower : $"{lower}, {upper}";
	}

	// The stricter of the two keywords, where sign is 1 for a lower bound and -1 for an upper one.
	private static double? Bound(MermaidValue schema, string key, string exclusiveKey, int sign, out bool exclusive)
	{
		var bound = Number(schema[key]);
		exclusive = bound is not null && schema[exclusiveKey] is { Kind: MermaidValueKind.Boolean, Boolean: true };
		if (Number(schema[exclusiveKey]) is { } other && (bound is not { } given || other * sign >= given * sign))
		{
			exclusive = true;
			return other;
		}

		return bound;
	}

	private static string? Count(MermaidValue schema, string least, string most, string one, string many)
	{
		var low = Number(schema[least]);
		var high = Number(schema[most]);
		if (low is 0)
		{
			low = null;
		}

		if (high is { } to)
		{
			var unit = to == 1 ? one : many;
			return low is not { } from ? $"≤ {JsNumber.ToString(to)} {unit}"
				: from == to ? $"{JsNumber.ToString(to)} {unit}"
				: $"{JsNumber.ToString(from)} to {JsNumber.ToString(to)} {unit}";
		}

		return low is { } count ? $"≥ {JsNumber.ToString(count)} {(count == 1 ? one : many)}" : null;
	}

	private static string Cut(string pattern)
	{
		if (pattern.Length <= MaxPattern)
		{
			return pattern;
		}

		var end = char.IsHighSurrogate(pattern[MaxPattern - 1]) ? MaxPattern - 1 : MaxPattern;
		return pattern.Substring(0, end) + "…";
	}

	private static void Add(StringBuilder text, string? part)
	{
		if (part is null)
		{
			return;
		}

		if (text.Length > 0)
		{
			text.Append(", ");
		}

		text.Append(part);
	}
}
