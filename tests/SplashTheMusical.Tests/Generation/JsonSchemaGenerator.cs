using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.JsonSchema;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random JSON Schemas of each draft, in JSON or as YAML in flow style, read by the parser as a host's text would be:
/// nested fields, tuples, combinators, conditions, constraints, booleans and <c>$ref</c>s to the definitions and to the
/// root. Some start with the keyword line, and some documents get a front matter title.
/// </summary>
internal static class JsonSchemaGenerator
{
	private static readonly string[] Drafts =
	[
		"http://json-schema.org/draft-04/schema#",
		"http://json-schema.org/draft-06/schema#",
		"http://json-schema.org/draft-07/schema#",
		"https://json-schema.org/draft/2019-09/schema",
		"https://json-schema.org/draft/2020-12/schema",
	];

	private static readonly string[] Fields = ["title", "author", "shelf", "a > b", "a/b~c", "$ref", "definitions", "ünï"];

	private static readonly Gen<string> Leaf =
		from text in GenText.Line
		from number in Gen.Int[0, 9]
		from which in Gen.Int[0, 11]
		select which switch
		{
			0 => "true",
			1 => "false",
			2 => "{\"$ref\": \"#/definitions/Book\"}",
			3 => "{\"$ref\": \"#\"}",
			4 => "{\"$ref\": \"#/definitions/Person\", \"description\": " + Quote(text) + "}",
			5 => "{\"type\": \"string\", \"maxLength\": " + number + ", \"description\": " + Quote(text) + "}",
			6 => "{\"type\": [\"integer\", \"null\"], \"minimum\": " + number + ", \"exclusiveMinimum\": true}",
			7 => "{\"const\": " + Quote(text) + "}",
			8 => "{\"enum\": [1, null, " + Quote(text) + "]}",
			9 => "{\"type\": \"string\", \"pattern\": " + Quote(text) + "}",
			10 => "{\"type\": \"array\", \"uniqueItems\": true}",
			_ => "{}",
		};

	private static readonly Gen<string> Schema = Nest(Nest(Leaf));

	private static readonly Gen<string> Text =
		from draft in Gen.OneOf(Drafts)
		from root in Object(Schema)
		from book in Object(Schema)
		from json in Gen.Bool
		from keyword in Gen.Bool
		select (keyword ? "jsonschema\n" : "") + Write(
			[
				("$schema", Quote(draft)),
				.. root,
				("definitions", "{\"Book\": " + Write(book) + ", \"Person\": {\"type\": \"object\", \"properties\": {\"books\": {\"items\": {\"$ref\": \"#/definitions/Book\"}}}}}"),
			],
			json);

	public static Gen<JsonSchemaDocument> Document { get; } =
		from text in Text
		from title in GenText.Line.OrNull()
		select Parse(text, title);

	private static JsonSchemaDocument Parse(string text, string? title)
	{
		var document = (JsonSchemaDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}

	private static Gen<string> Nest(Gen<string> inner) =>
		Gen.Frequency((2, inner), (1, Object(inner).Select(Write)));

	private static string Write(List<(string Key, string Value)> entries) => "{" + string.Join(", ", entries.Select(e => Quote(e.Key) + ": " + e.Value)) + "}";

	private static Gen<List<(string Key, string Value)>> Object(Gen<string> inner) =>
		from names in Gen.OneOf(Fields).HashSet[0, 3]
		from fields in inner.Array[names.Count]
		from parts in inner.Array[4]
		from keywords in Gen.OneOf("prefixItems", "allOf", "oneOf", "patternProperties", "if", "not", "additionalProperties", "dependentRequired").HashSet[0, 2]
		select Entries([.. names.Order(StringComparer.Ordinal).Zip(fields)], parts, [.. keywords.Order(StringComparer.Ordinal)]);

	private static List<(string Key, string Value)> Entries((string Name, string Schema)[] fields, string[] parts, string[] keywords)
	{
		var entries = new List<(string Key, string Value)>
		{
			("required", "[" + string.Join(", ", fields.Take(1).Select(f => Quote(f.Name))) + "]"),
			("properties", "{" + string.Join(", ", fields.Select(f => Quote(f.Name) + ": " + f.Schema)) + "}"),
		};
		foreach (var keyword in keywords)
		{
			entries.Add((keyword, keyword switch
			{
				"prefixItems" or "allOf" or "oneOf" => $"[{parts[0]}, {parts[1]}]",
				"patternProperties" => "{\"^x-\": " + parts[0] + "}",
				"dependentRequired" => "{\"title\": [\"author\"]}",
				_ => parts[0],
			}));
			if (keyword == "if")
			{
				entries.Add(("then", parts[2]));
				entries.Add(("else", parts[3]));
			}
		}

		return entries;
	}

	// The values are in flow style, which JSON and YAML read alike.
	private static string Write(List<(string Key, string Value)> entries, bool json) => json
		? "{\n" + string.Join(",\n", entries.Select(e => Quote(e.Key) + ": " + e.Value)) + "\n}\n"
		: string.Concat(entries.Select(e => e.Key + ": " + e.Value + "\n"));

	private static string Quote(string text)
	{
		var quoted = new StringBuilder("\"");
		foreach (var c in text)
		{
			_ = c switch
			{
				'"' => quoted.Append("\\\""),
				'\\' => quoted.Append("\\\\"),
				'\n' => quoted.Append("\\n"),
				'\t' => quoted.Append("\\t"),
				< ' ' => quoted.Append(CultureInfo.InvariantCulture, $"\\u{(int)c:x4}"),
				_ => quoted.Append(c),
			};
		}

		return quoted.Append('"').ToString();
	}
}
