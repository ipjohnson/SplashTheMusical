using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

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
/// A schema's level lists its fields, as <see cref="SchemaLevels"/> maps them. A row that refers to a schema of
/// <c>components.schemas</c> opens the tree's definition of it, and an inline schema drills to a level of its own.
/// </para>
/// </remarks>
internal static class OpenApiLevels
{
	public const string PathsTitle = "Paths";

	private const string Body = "body";

	private const string BodyTitle = "Request body";

	private static readonly string[] Locations = BuildLocations();

	private static string[] BuildLocations() => ["path", "query", "header", "cookie"];

	public static LevelTree Build(OpenApiDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var mapper = new Mapper(new OpenApiSpec(document.Root));
		var root = mapper.PathTree(SchemaValues.Get(document.Root, "paths"));
		var note = document.ApiTitle is { } title ? document.ApiVersion is { } version ? $"{title} {version}" : title : null;
		var tree = new LevelTree(new Level { Title = PathsTitle, Note = note, Rows = mapper.PathRows(root) });
		mapper.Schemas.Define(tree);
		return tree;
	}

	/// <summary>The trails to the request bodies with a schema at and below <paramref name="from"/>, when it shows paths or an operation.</summary>
	public static List<LevelTrail> Bodies(LevelTrail from)
	{
		var bodies = new List<LevelTrail>();
		if (ShowsPaths(from, from.Depth))
		{
			AddBodies(from, bodies);
		}
		else if (ShowsPaths(from, from.Depth - 1))
		{
			AddBody(from, bodies);
		}

		return bodies;
	}

	/// <summary>
	/// What to call the schema of the level shown when the spec gives it no name: a body or its media type by the
	/// operation's summary, and any other by its crumb. A response's media type has only its type, so it gives <c>null</c>.
	/// </summary>
	public static string? NameOf(LevelTrail trail)
	{
		var depth = trail.Depth;
		var isMedia = trail.Level.Crumb is null && depth > 0 && trail.RowAt(depth - 1) is { Kind: LevelRowKind.Child } row && row.Name.Contains('/');
		if (isMedia)
		{
			depth--;
		}

		if (depth > 1 && !ShowsPaths(trail, depth - 1) && ShowsPaths(trail, depth - 2) && trail.RowAt(depth - 1).Name == Body)
		{
			return trail.LevelAt(depth - 1).Note ?? BodyTitle;
		}

		return isMedia ? null : trail.Level.CrumbText;
	}

	/// <summary>Whether the level at <paramref name="depth"/> lists paths and operations, as only a path's row <see cref="LevelRow.Continues"/>.</summary>
	private static bool ShowsPaths(LevelTrail trail, int depth) => depth == 0 || trail.RowAt(depth - 1).Continues;

	private static void AddBodies(LevelTrail paths, List<LevelTrail> bodies)
	{
		foreach (var row in paths.Level.Rows)
		{
			var below = paths.Drill(row)!;
			if (row.Continues)
			{
				AddBodies(below, bodies);
			}
			else
			{
				AddBody(below, bodies);
			}
		}
	}

	private static void AddBody(LevelTrail operation, List<LevelTrail> bodies)
	{
		foreach (var row in operation.Level.Rows)
		{
			if (row.Name == Body && operation.Drill(row) is { Level: { Schema: not null } } body)
			{
				bodies.Add(body);
			}
		}
	}

	private sealed class Mapper(OpenApiSpec spec)
	{
		public SchemaLevels Schemas { get; } = spec.Schemas;

		public PathNode PathTree(MermaidValue? paths)
		{
			var root = new PathNode("", "/");
			if (paths is not { Kind: MermaidValueKind.Mapping })
			{
				return root;
			}

			foreach (var (path, value) in paths.Entries)
			{
				if (spec.References.Deref(value) is not { Kind: MermaidValueKind.Mapping } item)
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
				if (!Holds(chips, mark))
				{
					chips.Add(mark);
				}
			}

			return new LevelRow
			{
				Name = name,
				Key = key,
				Continues = true,
				Pills = LevelPills.Of(name),
				Chips = chips,
				Preview = Counts(end.Operations.Count, end.Total - end.Operations.Count),
				Child = () => new Level
				{
					Title = end.Path,
					Crumb = name,
					Note = SchemaValues.FirstLine(SchemaValues.Get(end.Item, "summary")) ?? SchemaValues.FirstLine(SchemaValues.Get(end.Item, "description")),
					Rows = PathRows(end),
				},
			};
		}

		private static bool Holds(List<LevelMark> chips, LevelMark mark)
		{
			foreach (var chip in chips)
			{
				if (chip.Text == mark.Text && chip.Tone == mark.Tone)
				{
					return true;
				}
			}

			return false;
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
				Type = main is { } typed ? Schemas.TypeOf(FirstSchema(typed.Value)) : null,
				Preview = Summary(operation.Value),
				Flags = Deprecated(operation.Value),
				Child = () => OperationLevel(operation),
			};
		}

		private static string? Summary(MermaidValue operation) =>
			SchemaValues.FirstLine(SchemaValues.Get(operation, "summary"))
			?? SchemaValues.FirstLine(SchemaValues.Get(operation, "operationId"))
			?? SchemaValues.FirstLine(SchemaValues.Get(operation, "description"));

		private static LevelRowFlags Deprecated(MermaidValue? value) =>
			SchemaValues.Get(value, "deprecated") is { Kind: MermaidValueKind.Boolean, Boolean: true } ? LevelRowFlags.Deprecated : LevelRowFlags.None;

		private Level OperationLevel(Operation operation)
		{
			var rows = new List<LevelRow>();
			var parameters = ParametersOf(operation);
			if (parameters.Count > 0)
			{
				rows.Add(ParametersRow(parameters));
			}

			if (spec.References.Deref(SchemaValues.Get(operation.Value, "requestBody")) is { Kind: MermaidValueKind.Mapping } body)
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
			AddParameters(parameters, SchemaValues.Get(operation.Item, "parameters"));
			AddParameters(parameters, SchemaValues.Get(operation.Value, "parameters"));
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
				if (spec.References.Deref(item) is not { Kind: MermaidValueKind.Mapping } parameter
					|| SchemaValues.Text(parameter["name"]) is not { } name
					|| SchemaValues.Text(parameter["in"]) is not { } location)
				{
					continue;
				}

				var index = parameters.FindIndex(p => SchemaValues.Text(p["name"]) == name && SchemaValues.Text(p["in"]) == location);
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
				var index = Array.IndexOf(Locations, SchemaValues.Text(parameter["in"]));
				if (index >= 0)
				{
					counts[index]++;
				}

				chips.Add(new LevelMark(SchemaValues.Text(parameter["name"])!));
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
			var name = SchemaValues.Text(parameter["name"])!;
			var location = SchemaValues.Text(parameter["in"])!;
			var schema = parameter["schema"] ?? FirstSchema(parameter);
			var reference = Schemas.SchemaOf(schema);
			var flags = Deprecated(parameter);
			if (parameter["required"] is { Kind: MermaidValueKind.Boolean, Boolean: true })
			{
				flags |= LevelRowFlags.Required;
			}

			return new LevelRow
			{
				Name = name,
				Badges = name == location ? [] : [new LevelMark(location)],
				Type = Schemas.TypeOf(schema),
				Preview = SchemaValues.FirstLine(parameter["description"]),
				Flags = flags,
				Reference = reference,
				Child = reference is null && Schemas.IsStructured(schema) ? () => Schemas.Inline(name, null, schema) : null,
			};
		}

		private LevelRow BodyRow(MermaidValue body)
		{
			var content = SchemaValues.Get(body, "content");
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
				Name = Body,
				Type = Schemas.TypeOf(FirstSchema(body)),
				Preview = media.Length > 0 ? media.ToString() : null,
				Flags = required ? LevelRowFlags.Required : LevelRowFlags.None,
				Child = HasContent(body) ? () => new Level
				{
					Title = BodyTitle,
					Crumb = Body,
					Note = SchemaValues.FirstLine(body["description"]),
					Rows = MediaRows(content),
					Schema = BodySchema(content!),
				} : null,
			};
		}

		private static MermaidValue? BodySchema(MermaidValue content)
		{
			foreach (var (_, media) in content.Entries)
			{
				if (SchemaValues.Get(media, "schema") is { } schema)
				{
					return schema;
				}
			}

			return null;
		}

		private List<Response> Responses(MermaidValue operation)
		{
			var responses = new List<Response>();
			if (SchemaValues.Get(operation, "responses") is not { Kind: MermaidValueKind.Mapping } map)
			{
				return responses;
			}

			foreach (var (code, value) in map.Entries)
			{
				if (spec.References.Deref(value) is { Kind: MermaidValueKind.Mapping } response)
				{
					responses.Add(new Response(code, response, SchemaReferences.RefOf(value)));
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

			if (SchemaValues.Get(response.Value, "content") is not { Kind: MermaidValueKind.Mapping } content || content.Entries.Count == 0)
			{
				return null;
			}

			var signature = new StringBuilder();
			foreach (var (type, media) in content.Entries)
			{
				var schema = SchemaValues.Get(media, "schema");
				var reference = SchemaReferences.RefOf(schema);
				if (reference is null && SchemaValues.Text(SchemaValues.Get(schema, "type")) == "array")
				{
					reference = SchemaReferences.RefOf(SchemaValues.Get(schema, "items")) is { } items ? "[]" + items : null;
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

			var type = Schemas.TypeOf(FirstSchema(members[0].Value));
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
			Type = Schemas.TypeOf(FirstSchema(response.Value)),
			Preview = SchemaValues.FirstLine(response.Value["description"]),
			Child = HasContent(response.Value) ? () => new Level
			{
				Title = response.Code,
				Note = SchemaValues.FirstLine(response.Value["description"]),
				Rows = MediaRows(response.Value["content"]),
			} : null,
		};

		private static bool HasContent(MermaidValue value) => SchemaValues.Get(value, "content") is { Kind: MermaidValueKind.Mapping } content && content.Entries.Count > 0;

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
				var schema = SchemaValues.Get(media, "schema");
				var reference = Schemas.SchemaOf(schema);
				var typeText = Schemas.TypeOf(schema);
				rows.Add(new LevelRow
				{
					Name = type,
					Type = typeText,
					Reference = reference,
					Child = reference is null && Schemas.IsStructured(schema) ? () => Schemas.Inline(typeText ?? "schema", null, schema) : null,
				});
			}

			return rows;
		}

		/// <summary>The schema of the first media type of a body, response or parameter, or <c>null</c>.</summary>
		private static MermaidValue? FirstSchema(MermaidValue value)
		{
			if (SchemaValues.Get(value, "content") is { Kind: MermaidValueKind.Mapping } content)
			{
				foreach (var (_, media) in content.Entries)
				{
					return SchemaValues.Get(media, "schema");
				}
			}

			return null;
		}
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

	private sealed class Operation(string method, string path, MermaidValue item, MermaidValue value)
	{
		/// <summary>The method in capitals, such as <c>POST</c>.</summary>
		public string Method { get; } = method;

		/// <summary>The path as the spec writes it.</summary>
		public string Path { get; } = path;

		public MermaidValue Item { get; } = item;

		public MermaidValue Value { get; } = value;
	}

	private sealed class Response(string code, MermaidValue value, string? @ref)
	{
		public string Code { get; } = code;

		public MermaidValue Value { get; } = value;

		/// <summary>The <c>$ref</c> the spec wrote in place of the response, or <c>null</c>.</summary>
		public string? Ref { get; } = @ref;
	}
}
