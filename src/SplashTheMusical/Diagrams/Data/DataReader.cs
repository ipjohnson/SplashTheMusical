using System.Globalization;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Data;

/// <summary>A data document's tree: its root, and the anchored nodes that aliases refer to.</summary>
internal sealed class DataTree(DataNode root, IReadOnlyList<DataNode> definitions)
{
	public DataNode Root { get; } = root;

	/// <summary>The nodes with a <see cref="DataNode.Definition"/>, which a reference row opens.</summary>
	public IReadOnlyList<DataNode> Definitions { get; } = definitions;
}

/// <summary>
/// Reads a data document: its keyword line, then the document with the reader of its format, <see cref="JsonReader"/>,
/// <see cref="YamlReader"/> or <see cref="TomlReader"/>, mapped onto one tree of <see cref="DataNode"/>.
/// </summary>
internal static class DataReader
{
	public static DataDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var at = SkipIgnored(source, context.BodyStart);
		var rest = source[at..];
		DataFormat format;
		if (rest.StartsWith("json", StringComparison.Ordinal))
		{
			format = DataFormat.Json;
		}
		else if (rest.StartsWith("yaml", StringComparison.Ordinal))
		{
			format = DataFormat.Yaml;
		}
		else if (rest.StartsWith("toml", StringComparison.Ordinal))
		{
			format = DataFormat.Toml;
		}
		else
		{
			var (line, column) = TextPosition.Of(source, at);
			context.AddError("A data document starts with a keyword line: json, yaml or toml.", line, column);
			return null;
		}

		var end = at + 4;
		while (end < source.Length && source[end] is ' ' or '\t')
		{
			end++;
		}

		if (end < source.Length && source[end] is not ('\r' or '\n'))
		{
			var (line, column) = TextPosition.Of(source, end);
			context.AddError($"The keyword line holds only '{DataDocument.Keyword(format)}', and the document starts on the next line.", line, column, DiagramParseContext.TokenLength(source, end, 1));
			return null;
		}

		if (end < source.Length)
		{
			end += source[end] == '\r' && end + 1 < source.Length && source[end + 1] == '\n' ? 2 : 1;
		}

		var firstLine = TextPosition.Of(source, end).Line;
		var text = source[end..];
		var tree = ReadTree(format, text, firstLine, context.Limits, context.Checkpoint, context.DiagnosticList);
		return tree is null ? null : new DataDocument { Format = format, Text = Normalize(text), Tree = tree };
	}

	/// <summary>
	/// The tree of <paramref name="text"/>, a document of <paramref name="format"/> whose first line is line
	/// <paramref name="firstLine"/> of the diagram, or <c>null</c> with an error in <paramref name="diagnostics"/>.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The document nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>, or its aliases repeat too many nodes.</exception>
	public static DataTree? ReadTree(DataFormat format, ReadOnlySpan<char> text, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics) => format switch
	{
		DataFormat.Json => ReadJson(text, firstLine, limits, checkpoint, diagnostics),
		DataFormat.Yaml => ReadYaml(text, firstLine, limits, checkpoint, diagnostics),
		_ => ReadToml(text, firstLine, limits, checkpoint, diagnostics),
	};

	/// <summary>The space, the <c>%%</c> comments and the directives before the keyword, as the detector skips them.</summary>
	private static int SkipIgnored(ReadOnlySpan<char> source, int at)
	{
		while (true)
		{
			while (at < source.Length && PreambleParser.IsSpace(source[at]))
			{
				at++;
			}

			if (!source[at..].StartsWith("%%", StringComparison.Ordinal))
			{
				return at;
			}

			var directive = DirectiveReader.MatchLength(source[at..]);
			if (directive > 0)
			{
				at += directive;
				continue;
			}

			var lineEnd = source[at..].IndexOfAny('\r', '\n');
			if (lineEnd < 0)
			{
				return source.Length;
			}

			at += lineEnd + 1;
		}
	}

	/// <summary><paramref name="text"/> with each line ending in LF, the last one too.</summary>
	private static string Normalize(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return "";
		}

		var builder = new StringBuilder(text.Length + 1);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (c == '\r')
			{
				builder.Append('\n');
				if (i + 1 < text.Length && text[i + 1] == '\n')
				{
					i++;
				}
			}
			else
			{
				builder.Append(c);
			}
		}

		if (builder[^1] != '\n')
		{
			builder.Append('\n');
		}

		return builder.ToString();
	}

	private static DataTree? ReadJson(ReadOnlySpan<char> text, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics)
	{
		var problems = new List<JsonProblem>();
		var root = JsonReader.Read(text, problems, limits, checkpoint, firstLine);
		foreach (var problem in problems)
		{
			var severity = problem.Kind == JsonProblemKind.Syntax ? DiagnosticSeverity.Error : DiagnosticSeverity.Warning;
			diagnostics.Add(new MermaidDiagnostic(severity, problem.Message, problem.Line, problem.Column));
		}

		return root is null ? null : new DataTree(FromJson(root, checkpoint), []);
	}

	private static DataNode FromJson(JsonNode node, Checkpoint checkpoint)
	{
		switch (node.Kind)
		{
			case JsonKind.Object:
				{
					checkpoint.Check();
					var entries = new List<DataEntry>(node.Members.Count);
					foreach (var member in node.Members)
					{
						entries.Add(new DataEntry(member.Key, FromJson(member.Value, checkpoint)));
					}

					return DataNode.Map("object", entries);
				}

			case JsonKind.Array:
				{
					checkpoint.Check();
					var items = new List<DataEntry>(node.Items.Count);
					for (var i = 0; i < node.Items.Count; i++)
					{
						items.Add(new DataEntry(Index(i), FromJson(node.Items[i], checkpoint)));
					}

					return DataNode.List("array", items);
				}

			case JsonKind.String:
				return DataNode.Scalar("string", node.Text!, isString: true);
			case JsonKind.Number:
				return DataNode.Scalar("number", node.Text!);
			case JsonKind.Boolean:
				return DataNode.Scalar("boolean", node.Boolean ? "true" : "false");
			default:
				return DataNode.Scalar("null", "null");
		}
	}

	private static DataTree? ReadYaml(ReadOnlySpan<char> text, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics)
	{
		var anchors = new YamlAnchors();
		var documents = YamlReader.ReadDocuments(text, diagnostics, limits, firstLine, 1, checkpoint, anchors: anchors);
		if (documents is null)
		{
			return null;
		}

		var yaml = new YamlMapping(anchors, checkpoint);
		DataNode root;
		if (documents.Count == 1)
		{
			root = yaml.Root(documents[0], 0);
		}
		else
		{
			var entries = new List<DataEntry>(documents.Count);
			for (var i = 0; i < documents.Count; i++)
			{
				entries.Add(new DataEntry(Index(i), yaml.Root(documents[i], i)));
			}

			root = DataNode.Documents(entries);
		}

		return new DataTree(root, yaml.Definitions);
	}

	/// <summary>Maps a YAML document onto <see cref="DataNode"/>, with an alias as a node that refers to its anchor's.</summary>
	private sealed class YamlMapping(YamlAnchors anchors, Checkpoint checkpoint)
	{
		private readonly Dictionary<YamlAnchor, DataNode> _anchored = [];
		private readonly Dictionary<string, int> _names = new(StringComparer.Ordinal);
		private readonly bool _marked = anchors.Anchors.Count > 0;

		public List<DataNode> Definitions { get; } = [];

		public DataNode Root(MermaidValue value, int document)
		{
			var node = Node(value);
			if (_marked && anchors.RootAnchor(document) is { } anchor)
			{
				Anchor(node, anchor);
			}

			return node;
		}

		private DataNode Node(MermaidValue value)
		{
			switch (value.Kind)
			{
				case MermaidValueKind.Mapping:
					{
						checkpoint.Check();
						var entries = new List<DataEntry>(value.Entries.Count);
						var index = 0;
						foreach (var (key, item) in value.Entries)
						{
							entries.Add(new DataEntry(key, Entry(value, index, item)));
							index++;
						}

						return DataNode.Map("mapping", entries);
					}

				case MermaidValueKind.Sequence:
					{
						checkpoint.Check();
						var items = new List<DataEntry>(value.Items.Count);
						for (var i = 0; i < value.Items.Count; i++)
						{
							items.Add(new DataEntry(Index(i), Entry(value, i, value.Items[i])));
						}

						return DataNode.List("sequence", items);
					}

				case MermaidValueKind.String:
					return DataNode.Scalar("string", value.String, isString: true);
				case MermaidValueKind.Number:
					return DataNode.Scalar("number", YamlNumber(value.Number));
				case MermaidValueKind.Boolean:
					return DataNode.Scalar("boolean", value.Boolean ? "true" : "false");
				default:
					return DataNode.Scalar("null", "null");
			}
		}

		private DataNode Entry(MermaidValue collection, int index, MermaidValue item)
		{
			if (!_marked)
			{
				return Node(item);
			}

			if (anchors.Alias(collection, index) is { } alias)
			{
				var target = _anchored.TryGetValue(alias.Anchor, out var anchored) ? anchored : Node(item);
				if (target.Opens && target.Definition is null)
				{
					target.Definition = UniqueName(alias.Anchor.Name);
					Definitions.Add(target);
				}

				return DataNode.Alias(alias.Anchor.Name, target);
			}

			var node = Node(item);
			if (anchors.Anchor(collection, index) is { } anchor)
			{
				Anchor(node, anchor);
			}

			return node;
		}

		private void Anchor(DataNode node, YamlAnchor anchor)
		{
			node.Anchor = anchor.Name;
			_anchored[anchor] = node;
		}

		// An anchor's name may be given again later in a document, and again in each document of a stream.
		private string UniqueName(string anchor)
		{
			var name = "&" + anchor;
			var seen = _names.GetValueOrDefault(name);
			_names[name] = seen + 1;
			return seen == 0 ? name : $"{name} ({Index(seen + 1)})";
		}
	}

	private static string YamlNumber(double value) =>
		double.IsNaN(value) ? ".nan" : double.IsPositiveInfinity(value) ? ".inf" : double.IsNegativeInfinity(value) ? "-.inf" : JsNumber.ToString(value);

	private static DataTree? ReadToml(ReadOnlySpan<char> text, int firstLine, ResourceLimits limits, Checkpoint checkpoint, List<MermaidDiagnostic> diagnostics)
	{
		var root = TomlReader.Read(text, diagnostics, limits, firstLine, 1, checkpoint);
		return root is null ? null : new DataTree(FromToml(root, checkpoint), []);
	}

	private static DataNode FromToml(TomlValue value, Checkpoint checkpoint)
	{
		switch (value.Kind)
		{
			case TomlValueKind.Table:
				{
					checkpoint.Check();
					var count = value.Entries.Count;
					var entries = new List<DataEntry>(count);
					for (var i = 0; i < count; i++)
					{
						var (key, item) = value.EntryAt(i);
						entries.Add(new DataEntry(key, FromToml(item, checkpoint)));
					}

					return DataNode.Map(value.TypeName, entries);
				}

			case TomlValueKind.Array:
				{
					checkpoint.Check();
					var items = new List<DataEntry>(value.Items.Count);
					for (var i = 0; i < value.Items.Count; i++)
					{
						items.Add(new DataEntry(Index(i), FromToml(value.Items[i], checkpoint)));
					}

					return DataNode.List(value.TypeName, items);
				}

			case TomlValueKind.String:
				return DataNode.Scalar(value.TypeName, value.Text, isString: true);
			case TomlValueKind.Integer:
				return DataNode.Scalar(value.TypeName, value.Integer.ToString(CultureInfo.InvariantCulture));
			case TomlValueKind.Float:
				return DataNode.Scalar(value.TypeName, TomlFloat(value.Float));
			case TomlValueKind.Boolean:
				return DataNode.Scalar(value.TypeName, value.Boolean ? "true" : "false");
			default:
				return DataNode.Scalar(value.TypeName, value.Text);
		}
	}

	/// <summary>A float as TOML writes it: <c>nan</c>, <c>inf</c> and <c>-inf</c>, and a whole number with <c>.0</c>.</summary>
	private static string TomlFloat(double value)
	{
		if (double.IsNaN(value))
		{
			return "nan";
		}

		if (double.IsInfinity(value))
		{
			return value > 0 ? "inf" : "-inf";
		}

		var text = JsNumber.ToString(value);
		return text.AsSpan().IndexOfAny('.', 'e') < 0 ? text + ".0" : text;
	}

	private static string Index(int index) => index.ToString(CultureInfo.InvariantCulture);
}
