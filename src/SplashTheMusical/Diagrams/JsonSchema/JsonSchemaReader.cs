using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.JsonSchema;

/// <summary>
/// Reads a JSON Schema, in YAML or JSON as <see cref="SchemaSource"/> reads it, into a <see cref="JsonSchemaDocument"/>
/// whose references <see cref="SchemaResolver"/> has resolved. It does not check a schema against its draft's
/// meta-schema: a keyword whose value has the wrong kind is taken as missing.
/// </summary>
internal static class JsonSchemaReader
{
	private const string NoSchema = "A JSON Schema is an object of keywords, such as type and properties, or true or false.";

	public static JsonSchemaDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = Math.Min(context.BodyStart, source.Length);
		var hasKeyword = JsonSchemaDocument.StartsWithType(source[start..]);
		if (hasKeyword)
		{
			start = AfterKeywordLine(source, start + JsonSchemaDocument.Type.Length, context);
			if (start < 0)
			{
				return null;
			}

			if (source[start..].IsWhiteSpace())
			{
				var (line, column) = TextPosition.Of(source, start);
				context.AddError(NoSchema, line, column);
				return null;
			}
		}

		var errors = SchemaSource.CountErrors(context);
		if (SchemaSource.Read(source, start, context, "A JSON Schema", "the schema") is not { } read)
		{
			return null;
		}

		if (read.Root.Kind is not (MermaidValueKind.Mapping or MermaidValueKind.Boolean))
		{
			read.Error(NoSchema, read.Spans.Root);
			return null;
		}

		var schema = SchemaResolver.Resolve(read, DraftOf(read), context.Checkpoint);
		return SchemaSource.CountErrors(context) > errors ? null : new JsonSchemaDocument { Text = read.Text, HasKeyword = hasKeyword, Schema = schema };
	}

	/// <summary>The offset of the line after the keyword line, or -1 with an error when the line holds more than the keyword.</summary>
	private static int AfterKeywordLine(ReadOnlySpan<char> source, int at, DiagramParseContext context)
	{
		while (at < source.Length && source[at] is ' ' or '\t')
		{
			at++;
		}

		if (at == source.Length)
		{
			return at;
		}

		if (source[at] is not ('\r' or '\n'))
		{
			var (line, column) = TextPosition.Of(source, at);
			context.AddError("The keyword line holds only 'jsonschema', and the schema starts on the next line.", line, column, DiagramParseContext.TokenLength(source, at, 1));
			return -1;
		}

		return at + (source[at] == '\r' && at + 1 < source.Length && source[at + 1] == '\n' ? 2 : 1);
	}

	/// <summary>The draft that the root's <c>$schema</c> names. A draft of json-schema.org that STM does not read is a warning.</summary>
	private static SchemaDraft DraftOf(SchemaSource read)
	{
		if (SchemaValues.Get(read.Root, JsonSchemaDetector.Key) is not { Kind: MermaidValueKind.String } address)
		{
			return SchemaDraft.Draft202012;
		}

		var text = address.String;
		if (text.Contains("/draft-04/", StringComparison.Ordinal))
		{
			return SchemaDraft.Draft4;
		}

		if (text.Contains("/draft-06/", StringComparison.Ordinal))
		{
			return SchemaDraft.Draft6;
		}

		if (text.Contains("/draft-07/", StringComparison.Ordinal))
		{
			return SchemaDraft.Draft7;
		}

		if (text.Contains("/2019-09/", StringComparison.Ordinal))
		{
			return SchemaDraft.Draft201909;
		}

		// The address http://json-schema.org/schema# is the latest draft's.
		if (JsonSchemaDetector.IsAddress(text) && text.Contains("draft", StringComparison.Ordinal) && !text.Contains("/2020-12/", StringComparison.Ordinal))
		{
			read.Warn($"STM reads the drafts 4, 6, 7, 2019-09 and 2020-12 of JSON Schema, and reads '{text}' as draft 2020-12.", read.ValuePlace(read.Root, JsonSchemaDetector.Key));
		}

		return SchemaDraft.Draft202012;
	}
}
