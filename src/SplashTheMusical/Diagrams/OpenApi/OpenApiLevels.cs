using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// Maps a spec onto a <see cref="LevelTree"/>: the path levels, each operation's level, its parameters, body and
/// responses, and a definition of each schema of <c>components.schemas</c>, which rows refer to by name.
/// </summary>
/// <remarks>
/// <para>
/// The top level, Paths, lists the first segments of the paths. A segment with no operations and one child merges into
/// its child, so <c>/teams/{id}/members</c> is one row. A path row shows its <c>{param}</c>s as pills, the methods of
/// its own operations as chips and a count such as <c>2 operations · 8 below</c>. A path's level lists the segments
/// below it, then its operations. A path row's key continues the focus segment of the row above it, so the focus
/// <c>/plans/{id}/steps</c> names the level of that path.
/// </para>
/// <para>
/// An operation row shows its method, its summary and its main response: the first 2xx, else <c>default</c>, else the
/// first. Its level lists the parameters, the body with its media types and one row per response. Error responses of
/// one class, 4xx or 5xx, that share one schema fold into one row, such as <c>4xx  400 404 422, one schema</c>, whose
/// level lists the codes. A body or response drills to its media types, and each media type refers to its schema.
/// </para>
/// <para>
/// A schema's level shows its name and description. Its fields are not drawn yet.
/// </para>
/// </remarks>
internal static class OpenApiLevels
{
	public const string PathsTitle = "Paths";

	private static readonly string[] Locations = BuildLocations();

	private static readonly string[] Combiners = BuildCombiners();

	private static string[] BuildLocations() => ["path", "query", "header", "cookie"];

	private static string[] BuildCombiners() => ["allOf", "oneOf", "anyOf"];

	public static LevelTree Build(OpenApiDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var mapper = new Mapper(new OpenApiSpec(document.Root));
		var root = mapper.PathTree(OpenApiSpec.Get(document.Root, "paths"));
		var note = document.ApiTitle is { } title ? document.ApiVersion is { } version ? $"{title} {version}" : title : null;
		var tree = new LevelTree(new Level { Title = PathsTitle, Note = note, Rows = mapper.PathRows(root) });
		if (OpenApiSpec.Get(OpenApiSpec.Get(document.Root, "components"), "schemas") is { Kind: MermaidValueKind.Mapping } schemas)
		{
			foreach (var (name, schema) in schemas.Entries)
			{
				tree.Define(name, () => mapper.SchemaLevel(name, schema));
			}
		}

		return tree;
	}

	private sealed class Mapper(OpenApiSpec spec)
	{
		private readonly HashSet<string> _schemas = SchemaNames(spec.Root);

		private static HashSet<string> SchemaNames(MermaidValue root)
		{
			var names = new HashSet<string>(StringComparer.Ordinal);
			if (OpenApiSpec.Get(OpenApiSpec.Get(root, "components"), "schemas") is { Kind: MermaidValueKind.Mapping } schemas)
			{
				foreach (var (name, _) in schemas.Entries)
				{
					names.Add(name);
				}
			}

			return names;
		}

		public PathNode PathTree(MermaidValue? paths)
		{
			var root = new PathNode("", "/");
			if (paths is not { Kind: MermaidValueKind.Mapping })
			{
				return root;
			}

			foreach (var (path, value) in paths.Entries)
			{
				if (spec.Deref(value) is not { Kind: MermaidValueKind.Mapping } item)
				{
					continue;
				}

				var node = root;
				var at = 0;
				while (at < path.Length)
				{
					var end = path.IndexOf('/', at);
					if (end < 0)
					{
						end = path.Length;
					}

					if (end > at)
					{
						node = node.Child(path[at..end]);
					}

					at = end + 1;
				}

				node.Item = item;
				foreach (var (key, operation) in item.Entries)
				{
					if (Array.IndexOf(OpenApiReader.Methods, key) >= 0 && operation.Kind == MermaidValueKind.Mapping)
					{
						node.Operations.Add(new Operation(key.ToUpperInvariant(), path, item, operation));
					}
				}
			}

			root.Count();
			return root;
		}

		/// <summary>The rows of a path's level: a row per segment below it, then a row per operation.</summary>
		public List<LevelRow> PathRows(PathNode node)
		{
			var rows = new List<LevelRow>(node.Children.Count + node.Operations.Count);
			foreach (var child in node.Children)
			{
				rows.Add(PathRow(child));
			}

			foreach (var operation in node.Operations)
			{
				rows.Add(OperationRow(operation));
			}

			return rows;
		}

		private LevelRow PathRow(PathNode first)
		{
			var joined = new StringBuilder(first.Segment);
			var end = first;
			while (end.Operations.Count == 0 && end.Children.Count == 1)
			{
				end = end.Children[0];
				joined.Append('/').Append(end.Segment);
			}

			var key = "/" + joined;
			var name = first.Segment.StartsWith('{') ? joined.ToString() : key;
			var chips = new List<LevelMark>();
			foreach (var operation in end.Operations)
			{
				var mark = new LevelMark(operation.Method, LevelTones.OfMethod(operation.Method));
				if (!chips.Contains(mark))
				{
					chips.Add(mark);
				}
			}

			return new LevelRow
			{
				Name = name,
				Key = key,
				Continues = true,
				Pills = Parameters(name),
				Chips = chips,
				Preview = Counts(end.Operations.Count, end.Total - end.Operations.Count),
				Child = () => new Level
				{
					Title = end.Path,
					Crumb = name,
					Note = OpenApiSpec.FirstLine(OpenApiSpec.Get(end.Item, "summary")) ?? OpenApiSpec.FirstLine(OpenApiSpec.Get(end.Item, "description")),
					Rows = PathRows(end),
				},
			};
		}

		// Each {param} of a path, once.
		private static List<string> Parameters(string path)
		{
			var pills = new List<string>();
			var at = 0;
			while (at < path.Length)
			{
				var open = path.IndexOf('{', at);
				var close = open < 0 ? -1 : path.IndexOf('}', open);
				if (close < 0)
				{
					break;
				}

				var pill = path[open..(close + 1)];
				if (!pills.Contains(pill))
				{
					pills.Add(pill);
				}

				at = close + 1;
			}

			return pills;
		}

		private static string? Counts(int own, int below)
		{
			if (own == 0 && below == 0)
			{
				return null;
			}

			var text = new StringBuilder();
			if (own > 0)
			{
				text.Append(own).Append(own == 1 ? " operation" : " operations");
			}

			if (below > 0)
			{
				text.Append(own > 0 ? " · " : "").Append(below).Append(" below");
			}

			return text.ToString();
		}

		private LevelRow OperationRow(Operation operation)
		{
			var responses = Responses(operation.Value);
			var main = MainResponse(responses);
			return new LevelRow
			{
				Name = operation.Method,
				Chips = [new LevelMark(operation.Method, LevelTones.OfMethod(operation.Method))],
				Badges = main is { } response ? [new LevelMark(response.Code, LevelTones.OfStatus(response.Code))] : [],
				Type = main is { } typed ? TypeOf(FirstSchema(typed.Value)) : null,
				Preview = Summary(operation.Value),
				Flags = Deprecated(operation.Value),
				Child = () => OperationLevel(operation),
			};
		}

		private static string? Summary(MermaidValue operation) =>
			OpenApiSpec.FirstLine(OpenApiSpec.Get(operation, "summary"))
			?? OpenApiSpec.FirstLine(OpenApiSpec.Get(operation, "operationId"))
			?? OpenApiSpec.FirstLine(OpenApiSpec.Get(operation, "description"));

		private static LevelRowFlags Deprecated(MermaidValue? value) =>
			OpenApiSpec.Get(value, "deprecated") is { Kind: MermaidValueKind.Boolean, Boolean: true } ? LevelRowFlags.Deprecated : LevelRowFlags.None;

		private Level OperationLevel(Operation operation)
		{
			var rows = new List<LevelRow>();
			var parameters = ParametersOf(operation);
			if (parameters.Count > 0)
			{
				rows.Add(ParametersRow(parameters));
			}

			if (spec.Deref(OpenApiSpec.Get(operation.Value, "requestBody")) is { Kind: MermaidValueKind.Mapping } body)
			{
				rows.Add(BodyRow(body));
			}

			rows.AddRange(ResponseRows(Responses(operation.Value)));
			return new Level
			{
				Title = $"{operation.Method} {operation.Path}",
				Crumb = operation.Method,
				Note = Summary(operation.Value),
				Rows = rows,
			};
		}

		// The path item's parameters, then the operation's, which replace one of the same name and location.
		private List<MermaidValue> ParametersOf(Operation operation)
		{
			var parameters = new List<MermaidValue>();
			AddParameters(parameters, OpenApiSpec.Get(operation.Item, "parameters"));
			AddParameters(parameters, OpenApiSpec.Get(operation.Value, "parameters"));
			return parameters;
		}

		private void AddParameters(List<MermaidValue> parameters, MermaidValue? list)
		{
			if (list is not { Kind: MermaidValueKind.Sequence })
			{
				return;
			}

			foreach (var item in list.Items)
			{
				if (spec.Deref(item) is not { Kind: MermaidValueKind.Mapping } parameter
					|| OpenApiSpec.Text(parameter["name"]) is not { } name
					|| OpenApiSpec.Text(parameter["in"]) is not { } location)
				{
					continue;
				}

				var index = parameters.FindIndex(p => OpenApiSpec.Text(p["name"]) == name && OpenApiSpec.Text(p["in"]) == location);
				if (index >= 0)
				{
					parameters[index] = parameter;
				}
				else
				{
					parameters.Add(parameter);
				}
			}
		}

		private LevelRow ParametersRow(List<MermaidValue> parameters)
		{
			var counts = new int[Locations.Length];
			var chips = new List<LevelMark>(parameters.Count);
			foreach (var parameter in parameters)
			{
				var index = Array.IndexOf(Locations, OpenApiSpec.Text(parameter["in"]));
				if (index >= 0)
				{
					counts[index]++;
				}

				chips.Add(new LevelMark(OpenApiSpec.Text(parameter["name"])!));
			}

			var preview = new StringBuilder();
			for (var i = 0; i < Locations.Length; i++)
			{
				if (counts[i] > 0)
				{
					preview.Append(preview.Length > 0 ? ", " : "").Append(counts[i]).Append(' ').Append(Locations[i]);
				}
			}

			return new LevelRow
			{
				Name = "parameters",
				Chips = chips,
				Preview = preview.ToString(),
				Child = () =>
				{
					var rows = new List<LevelRow>(parameters.Count);
					foreach (var parameter in parameters)
					{
						rows.Add(ParameterRow(parameter));
					}

					return new Level { Title = "Parameters", Crumb = "parameters", Rows = rows };
				},
			};
		}

		private LevelRow ParameterRow(MermaidValue parameter)
		{
			var name = OpenApiSpec.Text(parameter["name"])!;
			var location = OpenApiSpec.Text(parameter["in"])!;
			var schema = parameter["schema"] ?? FirstSchema(parameter);
			var flags = Deprecated(parameter);
			if (parameter["required"] is { Kind: MermaidValueKind.Boolean, Boolean: true })
			{
				flags |= LevelRowFlags.Required;
			}

			return new LevelRow
			{
				Name = name,
				Badges = name == location ? [] : [new LevelMark(location)],
				Type = TypeOf(schema),
				Preview = OpenApiSpec.FirstLine(parameter["description"]),
				Flags = flags,
				Reference = SchemaOf(schema),
			};
		}

		private LevelRow BodyRow(MermaidValue body)
		{
			var content = OpenApiSpec.Get(body, "content");
			var media = new StringBuilder();
			if (content is { Kind: MermaidValueKind.Mapping })
			{
				foreach (var (type, _) in content.Entries)
				{
					media.Append(media.Length > 0 ? ", " : "").Append(type);
				}
			}

			var required = body["required"] is { Kind: MermaidValueKind.Boolean, Boolean: true };
			return new LevelRow
			{
				Name = "body",
				Type = TypeOf(FirstSchema(body)),
				Preview = media.Length > 0 ? media.ToString() : null,
				Flags = required ? LevelRowFlags.Required : LevelRowFlags.None,
				Child = HasContent(body) ? () => new Level
				{
					Title = "Request body",
					Crumb = "body",
					Note = OpenApiSpec.FirstLine(body["description"]),
					Rows = MediaRows(content),
				} : null,
			};
		}

		private List<Response> Responses(MermaidValue operation)
		{
			var responses = new List<Response>();
			if (OpenApiSpec.Get(operation, "responses") is not { Kind: MermaidValueKind.Mapping } map)
			{
				return responses;
			}

			foreach (var (code, value) in map.Entries)
			{
				if (spec.Deref(value) is { Kind: MermaidValueKind.Mapping } response)
				{
					responses.Add(new Response(code, response, OpenApiSpec.RefOf(value)));
				}
			}

			return responses;
		}

		private static Response? MainResponse(List<Response> responses)
		{
			foreach (var response in responses)
			{
				if (response.Code.StartsWith('2'))
				{
					return response;
				}
			}

			foreach (var response in responses)
			{
				if (response.Code == "default")
				{
					return response;
				}
			}

			return responses.Count > 0 ? responses[0] : null;
		}

		/// <summary>One row per response, where the error responses of a class that share a schema are one row.</summary>
		private List<LevelRow> ResponseRows(List<Response> responses)
		{
			// The responses of each class, 4xx or 5xx, by their schema.
			var groups = new Dictionary<string, List<Response>>(StringComparer.Ordinal);
			var keys = new string?[responses.Count];
			for (var i = 0; i < responses.Count; i++)
			{
				var response = responses[i];
				if (ErrorClass(response.Code) is not { } errorClass || Signature(response) is not { } signature)
				{
					continue;
				}

				var key = errorClass + "\n" + signature;
				keys[i] = key;
				if (!groups.TryGetValue(key, out var members))
				{
					members = [];
					groups[key] = members;
				}

				members.Add(response);
			}

			var folds = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var (key, members) in groups)
			{
				if (members.Count > 1)
				{
					var errorClass = key[..3];
					folds[errorClass] = folds.GetValueOrDefault(errorClass) + 1;
				}
			}

			var rows = new List<LevelRow>(responses.Count);
			var written = new HashSet<string>(StringComparer.Ordinal);
			for (var i = 0; i < responses.Count; i++)
			{
				if (keys[i] is { } key && groups[key] is { Count: > 1 } members)
				{
					if (written.Add(key))
					{
						rows.Add(FoldRow(key[..3], members, folds[key[..3]] > 1));
					}

					continue;
				}

				rows.Add(ResponseRow(responses[i]));
			}

			return rows;
		}

		private static string? ErrorClass(string code) =>
			code.Length == 3 && code[0] is '4' or '5' && char.IsAsciiDigit(code[1]) && char.IsAsciiDigit(code[2]) ? code[0] + "xx" : null;

		// What two responses that fold share: the same response object, or the same schema of each media type.
		private static string? Signature(Response response)
		{
			if (response.Ref is { } shared)
			{
				return "response " + shared;
			}

			if (OpenApiSpec.Get(response.Value, "content") is not { Kind: MermaidValueKind.Mapping } content || content.Entries.Count == 0)
			{
				return null;
			}

			var signature = new StringBuilder();
			foreach (var (type, media) in content.Entries)
			{
				var schema = OpenApiSpec.Get(media, "schema");
				var reference = OpenApiSpec.RefOf(schema);
				if (reference is null && OpenApiSpec.Text(OpenApiSpec.Get(schema, "type")) == "array")
				{
					reference = OpenApiSpec.RefOf(OpenApiSpec.Get(schema, "items")) is { } items ? "[]" + items : null;
				}

				if (reference is null)
				{
					return null;
				}

				signature.Append(type).Append(' ').Append(reference).Append('\n');
			}

			return signature.ToString();
		}

		private LevelRow FoldRow(string errorClass, List<Response> members, bool severalOfClass)
		{
			var codes = new StringBuilder();
			foreach (var member in members)
			{
				codes.Append(codes.Length > 0 ? " " : "").Append(member.Code);
			}

			var type = TypeOf(FirstSchema(members[0].Value));
			return new LevelRow
			{
				Name = errorClass,
				Key = severalOfClass && type is not null ? $"{errorClass} {type}" : null,
				Badges = [new LevelMark(errorClass, LevelTones.OfStatus(members[0].Code))],
				Type = type,
				Preview = $"{codes}, one schema",
				Child = () =>
				{
					var rows = new List<LevelRow>(members.Count);
					foreach (var member in members)
					{
						rows.Add(ResponseRow(member));
					}

					return new Level { Title = errorClass, Note = $"The responses {codes}, which share one schema", Rows = rows };
				},
			};
		}

		private LevelRow ResponseRow(Response response) => new()
		{
			Name = response.Code,
			Badges = [new LevelMark(response.Code, LevelTones.OfStatus(response.Code))],
			Type = TypeOf(FirstSchema(response.Value)),
			Preview = OpenApiSpec.FirstLine(response.Value["description"]),
			Child = HasContent(response.Value) ? () => new Level
			{
				Title = response.Code,
				Note = OpenApiSpec.FirstLine(response.Value["description"]),
				Rows = MediaRows(response.Value["content"]),
			} : null,
		};

		private static bool HasContent(MermaidValue value) => OpenApiSpec.Get(value, "content") is { Kind: MermaidValueKind.Mapping } content && content.Entries.Count > 0;

		/// <summary>A row per media type, which refers to its schema or drills to an inline one.</summary>
		private List<LevelRow> MediaRows(MermaidValue? content)
		{
			var rows = new List<LevelRow>();
			if (content is not { Kind: MermaidValueKind.Mapping })
			{
				return rows;
			}

			foreach (var (type, media) in content.Entries)
			{
				var schema = OpenApiSpec.Get(media, "schema");
				var reference = SchemaOf(schema);
				var typeText = TypeOf(schema);
				rows.Add(new LevelRow
				{
					Name = type,
					Type = typeText,
					Reference = reference,
					Child = reference is null && IsStructured(schema) ? () => new Level
					{
						Title = typeText ?? "schema",
						Note = OpenApiSpec.FirstLine(OpenApiSpec.Get(schema, "description")),
					} : null,
				});
			}

			return rows;
		}

		/// <summary>The schema of the first media type of a body, response or parameter, or <c>null</c>.</summary>
		private static MermaidValue? FirstSchema(MermaidValue value)
		{
			if (OpenApiSpec.Get(value, "content") is { Kind: MermaidValueKind.Mapping } content)
			{
				foreach (var (_, media) in content.Entries)
				{
					return OpenApiSpec.Get(media, "schema");
				}
			}

			return null;
		}

		/// <summary>The name of the schema a row refers to: the schema's own, or its items' for an array.</summary>
		private string? SchemaOf(MermaidValue? schema)
		{
			var name = OpenApiSpec.SchemaName(schema);
			if (name is null && OpenApiSpec.Text(OpenApiSpec.Get(schema, "type")) == "array")
			{
				name = OpenApiSpec.SchemaName(OpenApiSpec.Get(schema, "items"));
			}

			return name is not null && _schemas.Contains(name) ? name : null;
		}

		private bool IsStructured(MermaidValue? schema)
		{
			var resolved = spec.Deref(schema);
			if (resolved is not { Kind: MermaidValueKind.Mapping })
			{
				return false;
			}

			if (resolved["properties"] is not null || resolved["allOf"] is not null || resolved["oneOf"] is not null || resolved["anyOf"] is not null)
			{
				return true;
			}

			return TypeName(resolved) switch
			{
				"object" => true,
				"array" => IsStructured(resolved["items"]),
				_ => false,
			};
		}

		/// <summary>
		/// The type a row shows for a schema: a referred schema's name, an array as its items' type and <c>[]</c>, a
		/// primitive's type, <c>allOf</c>, <c>oneOf</c> or <c>anyOf</c>, or <c>object</c>.
		/// </summary>
		public string? TypeOf(MermaidValue? schema) => TypeOf(schema, 0);

		private string? TypeOf(MermaidValue? schema, int depth)
		{
			if (schema is null || depth > OpenApiSpec.MaxHops)
			{
				return null;
			}

			if (OpenApiSpec.RefOf(schema) is { } reference)
			{
				return OpenApiSpec.SchemaName(schema) ?? LastToken(reference);
			}

			if (schema.Kind != MermaidValueKind.Mapping)
			{
				return null;
			}

			var type = TypeName(schema);
			if (type == "array")
			{
				return (TypeOf(schema["items"], depth + 1) ?? "any") + "[]";
			}

			if (type is not null)
			{
				return type;
			}

			foreach (var combiner in Combiners)
			{
				if (schema[combiner] is { Kind: MermaidValueKind.Sequence } parts)
				{
					return parts.Items.Count == 1 ? TypeOf(parts.Items[0], depth + 1) : combiner;
				}
			}

			return schema["properties"] is not null ? "object" : null;
		}

		// The schema's type, the first that is not null where 3.1 gives a list.
		private static string? TypeName(MermaidValue schema)
		{
			var type = schema["type"];
			if (type is { Kind: MermaidValueKind.Sequence })
			{
				foreach (var item in type.Items)
				{
					if (OpenApiSpec.Text(item) is { } name && name != "null")
					{
						return name;
					}
				}

				return null;
			}

			return OpenApiSpec.Text(type);
		}

		private static string LastToken(string reference)
		{
			var slash = reference.LastIndexOf('/');
			return slash >= 0 && slash < reference.Length - 1 ? reference[(slash + 1)..] : reference;
		}

		public Level SchemaLevel(string name, MermaidValue schema) => new()
		{
			Title = name,
			Note = OpenApiSpec.FirstLine(OpenApiSpec.Get(spec.Deref(schema), "description")),
		};
	}

	/// <summary>One segment of the paths, with the segments below it and the operations of the path that ends at it.</summary>
	private sealed class PathNode(string segment, string path)
	{
		public string Segment { get; } = segment;

		/// <summary>The path from the top to this segment, such as <c>/plans/{id}</c>.</summary>
		public string Path { get; } = path;

		public List<PathNode> Children { get; } = [];

		public List<Operation> Operations { get; } = [];

		/// <summary>The path item of the path that ends here, or <c>null</c>.</summary>
		public MermaidValue? Item { get; set; }

		/// <summary>The operations at and below this segment, which <see cref="Count"/> sets.</summary>
		public int Total { get; private set; }

		public PathNode Child(string segment)
		{
			foreach (var child in Children)
			{
				if (child.Segment == segment)
				{
					return child;
				}
			}

			var made = new PathNode(segment, Path.Length > 1 ? Path + "/" + segment : "/" + segment);
			Children.Add(made);
			return made;
		}

		public int Count()
		{
			var total = Operations.Count;
			foreach (var child in Children)
			{
				total += child.Count();
			}

			Total = total;
			return total;
		}
	}

	/// <param name="Method">The method in capitals, such as <c>POST</c>.</param>
	/// <param name="Path">The path as the spec writes it.</param>
	private sealed record Operation(string Method, string Path, MermaidValue Item, MermaidValue Value);

	/// <param name="Ref">The <c>$ref</c> the spec wrote in place of the response, or <c>null</c>.</param>
	private sealed record Response(string Code, MermaidValue Value, string? Ref);
}
