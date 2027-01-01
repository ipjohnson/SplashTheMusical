using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// Reads an AsyncAPI 2.x or 3.x document, in YAML or JSON as <see cref="SchemaSource"/> reads it, into the
/// <see cref="AsyncApiModel"/> of an <see cref="AsyncApiDocument"/>. It checks what the levels rely on: a mapping at the
/// top, the version, the channels and their messages, the action and channel of each operation, and that every
/// <c>$ref</c> resolves within the document.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="AsyncApi2Mapper"/> and <see cref="AsyncApi3Mapper"/> map the two major versions onto one model, which does
/// not show the version.
/// </para>
/// <para>
/// A <c>$ref</c> to another file is an error that names it, because STM reads one text and fetches nothing. The schema
/// of an object whose <c>schemaFormat</c> is another language's, such as Avro, is not read, and neither are its
/// <c>$ref</c>s.
/// </para>
/// </remarks>
internal static class AsyncApiReader
{
	public static AsyncApiDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var errors = SchemaSource.CountErrors(context);
		if (SchemaSource.Read(source, context.BodyStart, context, "An AsyncAPI document", "the document") is not { } text)
		{
			return null;
		}

		var root = text.Root;
		if (root.Kind != MermaidValueKind.Mapping)
		{
			text.Error("An AsyncAPI document is a mapping of keys, such as asyncapi, info and channels, at its top.", text.Spans.Root);
			return null;
		}

		if (Version(text) is not { } version)
		{
			return null;
		}

		// Only 3.x wraps a schema in an object that names its format.
		var isTwo = version[0] == '2';
		var references = new SchemaReferences(root, through: true, unwrap: isTwo ? null : AsyncApiSchema.Unwrap);
		text.CheckReferences(references, isTwo ? (value, key) => AsyncApi2Mapper.IsOtherPayload(references, value, key) : AsyncApiSchema.IsOther);
		AsyncApiMapper mapper = isTwo ? new AsyncApi2Mapper(context, text, references) : new AsyncApi3Mapper(context, text, references);
		var channels = mapper.Channels();
		if (SchemaSource.CountErrors(context) > errors)
		{
			return null;
		}

		var info = SchemaValues.Get(root, "info");
		return new AsyncApiDocument
		{
			Text = text.Text,
			Version = version,
			ApiTitle = SchemaValues.Text(SchemaValues.Get(info, "title")),
			ApiVersion = SchemaValues.Text(SchemaValues.Get(info, "version")),
			Model = new AsyncApiModel(references, channels, SchemaValues.Text(root["defaultContentType"])),
		};
	}

	/// <summary>The document's version, 2 or 3 with any minor version, or <c>null</c> with an error.</summary>
	private static string? Version(SchemaSource text)
	{
		// A plain 2.0 or 3.0 in YAML is a number.
		var version = SchemaValues.Text(text.Root["asyncapi"]);
		if (version is "2" or "3")
		{
			return version + ".0";
		}

		if (version is not null && (version.StartsWith("2.", StringComparison.Ordinal) || version.StartsWith("3.", StringComparison.Ordinal)))
		{
			return version;
		}

		text.Error($"STM reads AsyncAPI 2.x and 3.x, and this document is asyncapi {version ?? "of no version"}.", text.ValuePlace(text.Root, "asyncapi"));
		return null;
	}
}
