using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// Reads an OpenAPI 3.0 or 3.1 spec, in YAML or JSON as <see cref="SchemaSource"/> reads it, into an
/// <see cref="OpenApiDocument"/>. It checks what the levels rely on: a mapping at the top, the version, the paths and
/// their operations, and that every <c>$ref</c> resolves within the spec.
/// </summary>
/// <remarks>
/// A <c>$ref</c> to another file, such as <c>common.yaml#/components/schemas/Error</c>, is an error that names it,
/// because STM reads one text and fetches nothing. A YAML spec may hold anchors and aliases, and one document, which may
/// start with <c>---</c>. Each error is placed at the line and column of the value it is about.
/// </remarks>
internal static class OpenApiReader
{
	/// <summary>The fields of a path item that hold an operation, in the order of the OpenAPI specification.</summary>
	public static readonly string[] Methods = BuildMethods();

	private static string[] BuildMethods() => ["get", "put", "post", "delete", "options", "head", "patch", "trace"];

	public static OpenApiDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var errors = SchemaSource.CountErrors(context);
		if (SchemaSource.Read(source, context.BodyStart, context, "An OpenAPI spec", "the spec") is not { } spec)
		{
			return null;
		}

		var root = spec.Root;
		if (root.Kind != MermaidValueKind.Mapping)
		{
			spec.Error("An OpenAPI spec is a mapping of keys, such as openapi, info and paths, at its top.", spec.Spans.Root);
			return null;
		}

		var reader = new Checker(context, spec);
		var version = reader.Version(root);
		var info = SchemaValues.Get(root, "info");
		reader.Paths(root);
		spec.CheckReferences(new SchemaReferences(root));
		if (version is null || SchemaSource.CountErrors(context) > errors)
		{
			return null;
		}

		return new OpenApiDocument
		{
			Spec = spec.Text,
			Format = spec.IsJson ? OpenApiFormat.Json : OpenApiFormat.Yaml,
			Version = version,
			ApiTitle = SchemaValues.Text(SchemaValues.Get(info, "title")),
			ApiVersion = SchemaValues.Text(SchemaValues.Get(info, "version")),
			Root = root,
		};
	}

	/// <summary>The checks of a spec read into a tree, each of which adds an error at the place of the value it is about.</summary>
	private sealed class Checker(DiagramParseContext context, SchemaSource spec)
	{
		/// <summary>The spec's version, 3.0 or 3.1 with any patch, or <c>null</c> with an error.</summary>
		public string? Version(MermaidValue root)
		{
			var value = root["openapi"];
			var place = spec.ValuePlace(root, "openapi");
			if (value is null)
			{
				spec.Error("An OpenAPI spec names its version with the key openapi, such as openapi: 3.1.0.", spec.Spans.Root);
				return null;
			}

			// A plain 3.0 or 3.1 in YAML is a number.
			var version = value.Kind == MermaidValueKind.Number ? JsNumber.ToString(value.Number) : SchemaValues.Text(value);
			if (version is "3" or "3.0" or "3.1" || (version is not null && (version.StartsWith("3.0.", StringComparison.Ordinal) || version.StartsWith("3.1.", StringComparison.Ordinal))))
			{
				return version == "3" ? "3.0" : version;
			}

			spec.Error($"STM reads OpenAPI 3.0 and 3.1, and this spec is openapi {version ?? "of no version"}.", place);
			return null;
		}

		public void Paths(MermaidValue root)
		{
			var paths = root["paths"];
			if (paths is null || paths.Kind == MermaidValueKind.Null)
			{
				return;
			}

			if (paths.Kind != MermaidValueKind.Mapping)
			{
				spec.Error("The paths of an OpenAPI spec are a mapping of each path to its operations.", spec.ValuePlace(root, "paths"));
				return;
			}

			var index = 0;
			foreach (var (path, item) in paths.Entries)
			{
				context.Checkpoint.Check();
				if (!path.StartsWith('/'))
				{
					spec.Error($"A path of an OpenAPI spec starts with /, and '{path}' does not.", spec.Spans.Key(paths, index));
				}
				else if (item.Kind != MermaidValueKind.Mapping)
				{
					spec.Error($"The path '{path}' is a mapping of its operations, such as get and post.", spec.Spans.Value(paths, index));
				}
				else
				{
					Operations(path, item);
				}

				index++;
			}
		}

		private void Operations(string path, MermaidValue item)
		{
			var index = 0;
			foreach (var (key, operation) in item.Entries)
			{
				if (Array.IndexOf(Methods, key) >= 0 && operation.Kind != MermaidValueKind.Mapping)
				{
					spec.Error($"The operation {key.ToUpperInvariant()} {path} is a mapping, such as of its summary and responses.", spec.Spans.Value(item, index));
				}

				index++;
			}
		}
	}
}
