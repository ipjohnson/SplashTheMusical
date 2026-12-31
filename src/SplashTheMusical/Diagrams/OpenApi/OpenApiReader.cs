using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// Reads an OpenAPI 3.0 or 3.1 spec, in YAML with <see cref="YamlReader"/> or in JSON with <see cref="JsonReader"/>,
/// into an <see cref="OpenApiDocument"/>. It checks what the levels rely on: a mapping at the top, the version, the
/// paths and their operations, and that every <c>$ref</c> resolves within the spec.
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
		var guard = ResourceGuard.Start(source, context);
		var start = Math.Min(context.BodyStart, source.Length);
		var text = source[start..];
		var (line, column) = TextPosition.Of(source, start);
		var spans = new YamlSpans();
		var errors = CountErrors(context.DiagnosticList);
		var format = IsJson(text) ? OpenApiFormat.Json : OpenApiFormat.Yaml;
		var root = format == OpenApiFormat.Json
			? ReadJson(text, context, guard, line, column, spans)
			: ReadYaml(text, context, line, column, spans);
		if (root is null)
		{
			return null;
		}

		var reader = new Checker(context, spans, root);
		if (root.Kind != MermaidValueKind.Mapping)
		{
			reader.Error("An OpenAPI spec is a mapping of keys, such as openapi, info and paths, at its top.", spans.Root);
			return null;
		}

		var version = reader.Version(root);
		var info = SchemaValues.Get(root, "info");
		reader.Paths(root);
		reader.References(root, 0);
		if (version is null || CountErrors(context.DiagnosticList) > errors)
		{
			return null;
		}

		return new OpenApiDocument
		{
			Spec = text.ToString(),
			Format = format,
			Version = version,
			ApiTitle = SchemaValues.Text(SchemaValues.Get(info, "title")),
			ApiVersion = SchemaValues.Text(SchemaValues.Get(info, "version")),
			Root = root,
		};
	}

	private static int CountErrors(List<MermaidDiagnostic> diagnostics)
	{
		var count = 0;
		foreach (var diagnostic in diagnostics)
		{
			if (diagnostic.Severity == DiagnosticSeverity.Error)
			{
				count++;
			}
		}

		return count;
	}

	private static bool IsJson(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && text[at] is ' ' or '\t' or '\r' or '\n' or '﻿')
		{
			at++;
		}

		return at < text.Length && text[at] == '{';
	}

	private static MermaidValue? ReadYaml(ReadOnlySpan<char> text, DiagramParseContext context, int line, int column, YamlSpans spans)
	{
		var documents = YamlReader.ReadDocuments(text, context.DiagnosticList, context.Limits, line, column, context.Checkpoint, spans, anchors: new YamlAnchors());
		if (documents is null)
		{
			return null;
		}

		if (documents.Count != 1)
		{
			var second = spans.Documents.Count > 1 ? spans.Documents[1] : new YamlSpan(line, column, 0);
			context.AddError($"An OpenAPI spec is one YAML document, and this text holds {documents.Count}.", second.Line, second.Column);
			return null;
		}

		if (spans.Documents.Count > 0)
		{
			spans.Root = spans.Documents[0];
		}

		return documents[0];
	}

	private static MermaidValue? ReadJson(ReadOnlySpan<char> text, DiagramParseContext context, in ResourceGuard guard, int line, int column, YamlSpans spans)
	{
		var problems = new List<JsonProblem>();
		var node = JsonReader.Read(text, problems, guard, line, column);
		foreach (var problem in problems)
		{
			var severity = problem.Kind == JsonProblemKind.Syntax ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
			context.Add(new MermaidDiagnostic(severity, problem.Message, problem.Line, problem.Column));
		}

		if (node is null)
		{
			return null;
		}

		spans.Root = Span(node);
		return Convert(node, spans);
	}

	private static YamlSpan Span(JsonNode node) => new(node.Line, node.Column, node.Length);

	// A JSON value as the YAML reader gives one, with the place of each entry. A key that repeats keeps its first place
	// and its last value, as JSON.parse does.
	private static MermaidValue Convert(JsonNode node, YamlSpans spans)
	{
		switch (node.Kind)
		{
			case JsonKind.Object:
				{
					var entries = new OrderedDictionary<string, MermaidValue>(node.Members.Count, StringComparer.Ordinal);
					var places = new List<YamlSpan>(node.Members.Count * 2);
					foreach (var member in node.Members)
					{
						var value = Convert(member.Value, spans);
						var index = entries.IndexOf(member.Key);
						if (index >= 0)
						{
							entries[member.Key] = value;
							places[(2 * index) + 1] = Span(member.Value);
							continue;
						}

						entries.Add(member.Key, value);
						places.Add(new YamlSpan(member.Line, member.Column, member.Key.Length + 2));
						places.Add(Span(member.Value));
					}

					var mapping = MermaidValue.FromEntries(entries);
					spans.Add(mapping, places);
					return mapping;
				}

			case JsonKind.Array:
				{
					var items = new List<MermaidValue>(node.Items.Count);
					var places = new List<YamlSpan>(node.Items.Count);
					foreach (var item in node.Items)
					{
						items.Add(Convert(item, spans));
						places.Add(Span(item));
					}

					var sequence = MermaidValue.FromItems(items);
					spans.Add(sequence, places);
					return sequence;
				}

			case JsonKind.String:
				return MermaidValue.FromString(node.Text!);
			case JsonKind.Number:
				return MermaidValue.FromNumber(node.Number);
			case JsonKind.Boolean:
				return MermaidValue.FromBoolean(node.Boolean);
			default:
				return MermaidValue.Null;
		}
	}

	/// <summary>The checks of a spec read into a tree, each of which adds an error at the place of the value it is about.</summary>
	private sealed class Checker(DiagramParseContext context, YamlSpans spans, MermaidValue root)
	{
		private readonly SchemaReferences _references = new(root);

		public void Error(string message, YamlSpan place) =>
			context.AddError(message, Math.Max(place.Line, 1), Math.Max(place.Column, 1), Math.Max(place.Length, 1));

		/// <summary>The spec's version, 3.0 or 3.1 with any patch, or <c>null</c> with an error.</summary>
		public string? Version(MermaidValue root)
		{
			var value = root["openapi"];
			var place = ValuePlace(root, "openapi");
			if (value is null)
			{
				Error("An OpenAPI spec names its version with the key openapi, such as openapi: 3.1.0.", spans.Root);
				return null;
			}

			// A plain 3.0 or 3.1 in YAML is a number.
			var version = value.Kind == MermaidValueKind.Number ? JsNumber.ToString(value.Number) : SchemaValues.Text(value);
			if (version is "3" or "3.0" or "3.1" || (version is not null && (version.StartsWith("3.0.", StringComparison.Ordinal) || version.StartsWith("3.1.", StringComparison.Ordinal))))
			{
				return version == "3" ? "3.0" : version;
			}

			Error($"STM reads OpenAPI 3.0 and 3.1, and this spec is openapi {version ?? "of no version"}.", place);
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
				Error("The paths of an OpenAPI spec are a mapping of each path to its operations.", ValuePlace(root, "paths"));
				return;
			}

			var index = 0;
			foreach (var (path, item) in paths.Entries)
			{
				context.Checkpoint.Check();
				if (!path.StartsWith('/'))
				{
					Error($"A path of an OpenAPI spec starts with /, and '{path}' does not.", spans.Key(paths, index));
				}
				else if (item.Kind != MermaidValueKind.Mapping)
				{
					Error($"The path '{path}' is a mapping of its operations, such as get and post.", spans.Value(paths, index));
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
					Error($"The operation {key.ToUpperInvariant()} {path} is a mapping, such as of its summary and responses.", spans.Value(item, index));
				}

				index++;
			}
		}

		/// <summary>Checks every <c>$ref</c> under <paramref name="value"/>, except in examples and default values, which are data.</summary>
		public void References(MermaidValue value, int depth)
		{
			if (depth > context.Limits.MaxRecursionDepth)
			{
				return;
			}

			if (value.Kind == MermaidValueKind.Sequence)
			{
				foreach (var item in value.Items)
				{
					References(item, depth + 1);
				}

				return;
			}

			if (value.Kind != MermaidValueKind.Mapping)
			{
				return;
			}

			context.Checkpoint.Check();
			var index = 0;
			foreach (var (key, entry) in value.Entries)
			{
				if (key == "$ref" && entry.Kind == MermaidValueKind.String)
				{
					Reference(entry.String, spans.Value(value, index));
				}
				else if (key is not ("example" or "examples" or "default" or "enum" or "const"))
				{
					References(entry, depth + 1);
				}

				index++;
			}
		}

		private void Reference(string reference, YamlSpan place)
		{
			var hash = reference.IndexOf('#');
			if (hash != 0)
			{
				var file = hash < 0 ? reference : reference[..hash];
				Error($"The $ref '{reference}' refers to the file '{file}', and STM resolves a $ref only within the spec.", place);
				return;
			}

			var target = _references.Resolve(reference);
			if (target is null)
			{
				Error($"The $ref '{reference}' points to nothing in the spec.", place);
			}
			else if (_references.Deref(target) is null)
			{
				Error($"The $ref '{reference}' starts a chain of $ref that does not end.", place);
			}
		}

		private YamlSpan ValuePlace(MermaidValue mapping, string key)
		{
			var index = 0;
			foreach (var (entry, _) in mapping.Entries)
			{
				if (entry == key)
				{
					return spans.Value(mapping, index);
				}

				index++;
			}

			return spans.Root;
		}
	}
}
