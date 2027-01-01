using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Schemas;

/// <summary>
/// The text of a document that holds schemas, read into one tree with the place of each value: YAML with
/// <see cref="YamlReader"/>, or JSON with <see cref="JsonReader"/> when it starts with <c>{</c>. It adds the errors a
/// type's reader finds, each at the line and column of the value it is about, and checks every <c>$ref</c>.
/// </summary>
/// <remarks>
/// A YAML document may hold anchors and aliases, and the text is one document, which may start with <c>---</c>.
/// </remarks>
internal sealed class SchemaSource
{
	private readonly DiagramParseContext _context;
	private readonly string _within;

	private SchemaSource(DiagramParseContext context, string text, bool isJson, MermaidValue root, YamlSpans spans, string within)
	{
		_context = context;
		_within = within;
		Text = text;
		IsJson = isJson;
		Root = root;
		Spans = spans;
	}

	/// <summary>The document's text, from where it starts to the end of the source.</summary>
	public string Text { get; }

	public bool IsJson { get; }

	public MermaidValue Root { get; }

	public YamlSpans Spans { get; }

	/// <summary>Reads the document of <paramref name="source"/> that starts at <paramref name="start"/>, or gives <c>null</c> with an error.</summary>
	/// <param name="name">What an error calls a document of the type at the start of a sentence, such as <c>An OpenAPI spec</c>.</param>
	/// <param name="within">What an error calls this document, such as <c>the spec</c>.</param>
	public static SchemaSource? Read(ReadOnlySpan<char> source, int start, DiagramParseContext context, string name, string within)
	{
		var guard = ResourceGuard.Start(source, context);
		start = Math.Min(start, source.Length);
		var text = source[start..];
		var (line, column) = TextPosition.Of(source, start);
		var spans = new YamlSpans();
		var isJson = StartsJson(text);
		var root = isJson
			? ReadJson(text, context, guard, line, column, spans)
			: ReadYaml(text, context, line, column, spans, name);
		return root is null ? null : new SchemaSource(context, text.ToString(), isJson, root, spans, within);
	}

	/// <summary>The errors <paramref name="context"/> holds so far, so a reader knows whether it added any.</summary>
	public static int CountErrors(DiagramParseContext context)
	{
		var count = 0;
		foreach (var diagnostic in context.DiagnosticList)
		{
			if (diagnostic.Severity == DiagnosticSeverity.Error)
			{
				count++;
			}
		}

		return count;
	}

	public void Error(string message, YamlSpan place) => Add(DiagnosticSeverity.Error, message, place);

	public void Warn(string message, YamlSpan place) => Add(DiagnosticSeverity.Warning, message, place);

	private void Add(DiagnosticSeverity severity, string message, YamlSpan place) =>
		_context.Add(new MermaidDiagnostic(severity, message, Math.Max(place.Line, 1), Math.Max(place.Column, 1)) { Length = Math.Max(place.Length, 1) });

	/// <summary>The place of the value of <paramref name="key"/> in <paramref name="mapping"/>, or of the root when it has no such key.</summary>
	public YamlSpan ValuePlace(MermaidValue mapping, string key)
	{
		var index = mapping.IndexOfKey(key);
		return index < 0 ? Spans.Root : Spans.Value(mapping, index);
	}

	/// <summary>
	/// Checks that every <c>$ref</c> of the document resolves with <paramref name="references"/>, except in examples and
	/// default values, which are data. A <c>$ref</c> to another file is an error that names it, because STM reads one text
	/// and fetches nothing.
	/// </summary>
	/// <param name="opaque">Whether a mapping's value of a key is text of another language, whose <c>$ref</c>s STM does not read.</param>
	public void CheckReferences(SchemaReferences references, Func<MermaidValue, string, bool>? opaque = null) => CheckReferences(Root, references, opaque, 0);

	private void CheckReferences(MermaidValue value, SchemaReferences references, Func<MermaidValue, string, bool>? opaque, int depth)
	{
		if (depth > _context.Limits.MaxRecursionDepth)
		{
			return;
		}

		if (value.Kind == MermaidValueKind.Sequence)
		{
			foreach (var item in value.Items)
			{
				CheckReferences(item, references, opaque, depth + 1);
			}

			return;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return;
		}

		_context.Checkpoint.Check();
		var index = 0;
		foreach (var (key, entry) in value.Entries)
		{
			if (key == "$ref" && entry.Kind == MermaidValueKind.String)
			{
				CheckReference(entry.String, references, Spans.Value(value, index));
			}
			else if (key is not ("example" or "examples" or "default" or "enum" or "const") && (opaque is null || !opaque(value, key)))
			{
				CheckReferences(entry, references, opaque, depth + 1);
			}

			index++;
		}
	}

	private void CheckReference(string reference, SchemaReferences references, YamlSpan place)
	{
		var hash = reference.IndexOf('#');
		if (hash != 0)
		{
			var file = hash < 0 ? reference : reference[..hash];
			Error($"The $ref '{reference}' refers to the file '{file}', and STM resolves a $ref only within {_within}.", place);
			return;
		}

		var target = references.Resolve(reference);
		if (target is null)
		{
			Error($"The $ref '{reference}' points to nothing in {_within}.", place);
		}
		else if (references.Deref(target) is null)
		{
			Error($"The $ref '{reference}' starts a chain of $ref that does not end.", place);
		}
	}

	private static bool StartsJson(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && text[at] is ' ' or '\t' or '\r' or '\n' or '﻿')
		{
			at++;
		}

		return at < text.Length && text[at] == '{';
	}

	private static MermaidValue? ReadYaml(ReadOnlySpan<char> text, DiagramParseContext context, int line, int column, YamlSpans spans, string name)
	{
		var documents = YamlReader.ReadDocuments(text, context.DiagnosticList, context.Limits, line, column, context.Checkpoint, spans, anchors: new YamlAnchors());
		if (documents is null)
		{
			return null;
		}

		if (documents.Count != 1)
		{
			var second = spans.Documents.Count > 1 ? spans.Documents[1] : new YamlSpan(line, column, 0);
			context.AddError($"{name} is one YAML document, and this text holds {documents.Count}.", second.Line, second.Column);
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
		if (ReadJsonNode(text, context, guard, line, column) is not { } node)
		{
			return null;
		}

		spans.Root = Span(node);
		return Convert(node, spans);
	}

	/// <summary>Reads <paramref name="text"/>, which starts at <paramref name="line"/> and <paramref name="column"/> of the source, as JSON, or gives <c>null</c> with an error. A key that repeats is a warning.</summary>
	public static JsonNode? ReadJsonNode(ReadOnlySpan<char> text, DiagramParseContext context, in ResourceGuard guard, int line, int column)
	{
		var problems = new List<JsonProblem>();
		var node = JsonReader.Read(text, problems, guard, line, column);
		foreach (var problem in problems)
		{
			var severity = problem.Kind == JsonProblemKind.Syntax ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
			context.Add(new MermaidDiagnostic(severity, problem.Message, problem.Line, problem.Column));
		}

		return node;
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
}
