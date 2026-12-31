using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.OpenApi;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random OpenAPI specs in YAML or JSON, read by the parser as a host's text would be: paths of literal and
/// <c>{param}</c> segments, operations with summaries of <see cref="GenText.Line"/> text, parameters, bodies and
/// responses that are inline or a <c>$ref</c> to the components, and specs that start with the YAML document marker
/// behind empty front matter. Some documents get a front matter title.
/// </summary>
internal static class OpenApiGenerator
{
	private static readonly string[] Segments = ["plans", "{id}", "steps", "teams", "members", "{key}", "v1", "ünï"];

	private static readonly string[] Methods = ["get", "put", "post", "delete", "patch"];

	private static readonly string[] Codes = ["200", "201", "204", "400", "404", "422", "500", "default"];

	private static readonly Gen<string> Path = Gen.OneOf(Segments).List[1, 3].Select(s => "/" + string.Join('/', s));

	private static readonly Gen<object> Schema = Gen.OneOf<object>(
		Gen.Const<object>(Map(("$ref", "#/components/schemas/Plan"))),
		Gen.Const<object>(Map(("type", "array"), ("items", Map(("$ref", "#/components/schemas/Plan"))))),
		Gen.Const<object>(Map(("type", "string"))),
		Gen.Const<object>(Map(("type", "object"), ("properties", Map(("id", Map(("type", "integer"))))))));

	private static readonly Gen<object> Response =
		from shared in Gen.Frequency((1, Gen.Const(true)), (2, Gen.Const(false)))
		from description in GenText.Line
		from schema in OrNone(Schema)
		select shared
			? Map(("$ref", "#/components/responses/Problem"))
			: Map(("description", description), ("content", schema is null ? null : Map(("application/json", Map(("schema", schema))))));

	private static readonly Gen<object> Operation =
		from summary in GenText.Line.OrNull()
		from deprecated in Gen.Bool
		from parameters in Gen.OneOf("limit", "status", "q").List[0, 2]
		from body in OrNone(Schema)
		from codes in Gen.OneOf(Codes).HashSet[1, 4]
		from responses in Response.Array[codes.Count]
		select Map(
			("summary", summary),
			("deprecated", deprecated ? true : null),
			("parameters", parameters.Count == 0 ? null : parameters.Distinct().Select(p => (object)Map(("name", p), ("in", "query"), ("schema", Map(("type", "string"))))).ToList()),
			("requestBody", body is null ? null : Map(("content", Map(("application/json", Map(("schema", body))))))),
			("responses", Map([.. codes.Order(StringComparer.Ordinal).Zip(responses, (code, response) => (code, (object?)response))])));

	private static readonly Gen<object> Item =
		from methods in Gen.OneOf(Methods).HashSet[1, 3]
		from operations in Operation.Array[methods.Count]
		select Map([.. methods.Order(StringComparer.Ordinal).Zip(operations, (method, operation) => (method, (object?)operation))]);

	private static readonly object Problem = Map(
		("description", "A problem"),
		("content", Map(("application/problem+json", Map(("schema", Map(("$ref", "#/components/schemas/Problem"))))))));

	private static readonly object Titled = Map(("type", "object"), ("properties", Map(("title", Map(("type", "string"))))));

	private static readonly object PlanFields = Map(
		("id", Map(("type", "string"), ("readOnly", true))),
		("parent", Map(("$ref", "#/components/schemas/Plan"))),
		("state", Map(("type", "string"), ("nullable", true), ("enum", new List<object> { "open", "closed" }))),
		("steps", Map(("type", "array"), ("items", Titled))));

	private static readonly object Schemas = Map(
		("Plan", Map(("type", "object"), ("required", new List<object> { "id" }), ("properties", PlanFields))),
		("Problem", Map(
			("oneOf", new List<object> { Map(("$ref", "#/components/schemas/Plan")), Titled }),
			("discriminator", Map(("propertyName", "kind"))))));

	private static readonly object Components = Map(("responses", Map(("Problem", Problem))), ("schemas", Schemas));

	private static readonly Gen<object> Spec =
		from version in Gen.OneOf<object>("3.0.3", "3.1.0", 3.1)
		from title in GenText.Line
		from paths in Path.HashSet[0, 5]
		from items in Item.Array[paths.Count]
		select Map(
			("openapi", version),
			("info", Map(("title", title), ("version", "1.0.0"))),
			("paths", Map([.. paths.Order(StringComparer.Ordinal).Zip(items, (path, item) => (path, (object?)item))])),
			("components", Components));

	public static Gen<OpenApiDocument> Document { get; } =
		from spec in Spec
		from format in Gen.OneOf(OpenApiFormat.Yaml, OpenApiFormat.Json)
		from marker in Gen.Bool
		from title in GenText.Line.OrNull()
		select Parse(format == OpenApiFormat.Json ? Json(spec) : (marker ? "---\n{}\n---\n---\n" : "") + Yaml(spec), title);

	private static OpenApiDocument Parse(string text, string? title)
	{
		var document = (OpenApiDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}

	internal static Gen<object?> OrNone(Gen<object> gen) => Gen.Frequency((1, Gen.Const((object?)null)), (2, gen.Select(v => (object?)v)));

	internal static object Map(params (string Key, object? Value)[] entries) => entries.Where(e => e.Value is not null).ToList();

	internal static string Yaml(object spec)
	{
		var text = new StringBuilder();
		WriteYaml(text, spec, 0);
		return text.ToString();
	}

	private static void WriteYaml(StringBuilder text, object value, int indent)
	{
		var pad = new string(' ', indent);
		switch (value)
		{
			case List<(string Key, object? Value)> map:
				foreach (var (key, entry) in map)
				{
					text.Append(pad).Append(Quote(key)).Append(':');
					if (entry is List<(string, object?)> { Count: > 0 } or List<object> { Count: > 0 })
					{
						text.Append('\n');
						WriteYaml(text, entry, indent + 2);
					}
					else
					{
						text.Append(' ').Append(Scalar(entry!)).Append('\n');
					}
				}

				break;
			case List<object> items:
				foreach (var item in items)
				{
					text.Append(pad).Append("-\n");
					WriteYaml(text, item, indent + 2);
				}

				break;
		}
	}

	private static string Scalar(object value) => value switch
	{
		string s => Quote(s),
		bool b => b ? "true" : "false",
		double d => d.ToString(CultureInfo.InvariantCulture),
		List<(string, object?)> => "{}",
		List<object> => "[]",
		_ => throw new ArgumentException($"No scalar of {value.GetType()}"),
	};

	internal static string Json(object value) => value switch
	{
		List<(string Key, object? Value)> map => "{" + string.Join(",\n", map.Select(e => Quote(e.Key) + ": " + Json(e.Value!))) + "}",
		List<object> items => "[" + string.Join(", ", items.Select(Json)) + "]",
		_ => Scalar(value),
	};

	// A double-quoted string, which JSON and YAML read alike.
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
