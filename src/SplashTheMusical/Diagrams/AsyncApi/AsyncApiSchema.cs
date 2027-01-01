using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// A message's payload or headers: a schema, or an object of <c>schemaFormat</c> and <c>schema</c> that says which
/// language the schema is written in.
/// </summary>
internal sealed class AsyncApiSchema
{
	private const string FormatKey = "schemaFormat";

	private const string SchemaKey = "schema";

	private AsyncApiSchema(MermaidValue schema, string? format)
	{
		Schema = schema;
		Format = format;
	}

	/// <summary>The schema, or the <c>$ref</c> to it.</summary>
	public MermaidValue Schema { get; }

	/// <summary>The <c>schemaFormat</c> when the schema is not written in JSON Schema's words, or else <c>null</c>.</summary>
	public string? Format { get; }

	/// <summary>The schema of a payload or of headers, or <c>null</c> when the message has none.</summary>
	/// <param name="references">References whose <c>unwrap</c> is <see cref="Unwrap"/>.</param>
	public static AsyncApiSchema? Of(SchemaReferences references, MermaidValue? value)
	{
		if (value is null || value.Kind == MermaidValueKind.Null)
		{
			return null;
		}

		if (SchemaReferences.RefOf(value) is null)
		{
			// An object of a schema alone is in the default format, which is AsyncAPI's own.
			value = value[FormatKey] is null && value["type"] is null && value[SchemaKey] is { Kind: MermaidValueKind.Mapping } inner ? inner : Unwrap(value);
		}

		return new AsyncApiSchema(value, SchemaValues.Text(SchemaValues.Get(references.Deref(value), FormatKey)));
	}

	/// <summary>The payload of a message of 2.x, whose format the message names, or <c>null</c> when it has none.</summary>
	public static AsyncApiSchema? Of(MermaidValue? payload, string? format) =>
		payload is null || payload.Kind == MermaidValueKind.Null ? null : new AsyncApiSchema(payload, IsOtherFormat(format) ? format : null);

	/// <summary>
	/// The schema inside an object that names its format, when the format is one of JSON Schema's words. An object of
	/// another format gives a schema whose type is the format's name, which keeps its <c>schemaFormat</c>. Any other value
	/// is itself.
	/// </summary>
	public static MermaidValue Unwrap(MermaidValue value)
	{
		if (SchemaValues.Get(value, SchemaKey) is not { } schema || SchemaValues.Text(value[FormatKey]) is not { } format)
		{
			return value;
		}

		return IsOtherFormat(format)
			? MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
			{
				["type"] = MermaidValue.FromString(NameOf(format)),
				[FormatKey] = MermaidValue.FromString(format),
			})
			: schema;
	}

	/// <summary>Whether <paramref name="key"/> of <paramref name="value"/> is the schema of an object that names a format whose words STM does not read.</summary>
	public static bool IsOther(MermaidValue value, string key) =>
		key == SchemaKey && IsOtherFormat(SchemaValues.Text(value[FormatKey]));

	/// <summary>Whether <paramref name="format"/> is a <c>schemaFormat</c> whose words STM does not read.</summary>
	public static bool IsOtherFormat(string? format) => format is not null && !IsJsonSchema(format);

	/// <summary>A format's name, such as <c>Avro</c> for <c>application/vnd.apache.avro+json;version=1.9.0</c>, or its media type.</summary>
	public static string NameOf(string format)
	{
		var type = MediaType(format);
		return Base(type) switch
		{
			"application/vnd.apache.avro" => "Avro",
			"application/vnd.google.protobuf" => "Protobuf",
			"application/raml" => "RAML",
			_ => type,
		};
	}

	// The formats of AsyncAPI's table of schema formats whose schemas are JSON Schema's or extend it.
	private static bool IsJsonSchema(string format) =>
		Base(MediaType(format)) is "application/vnd.aai.asyncapi" or "application/schema" or "application/vnd.oai.openapi";

	private static string MediaType(string format)
	{
		var end = format.IndexOf(';');
		return (end < 0 ? format : format[..end]).Trim().ToLowerInvariant();
	}

	private static string Base(string type)
	{
		var end = type.IndexOf('+');
		return end < 0 ? type : type[..end];
	}
}
