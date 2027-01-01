using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// Maps the channels of an AsyncAPI document onto a <see cref="LevelTree"/>: a level of each channel, operation, reply
/// and message, and a definition of each schema of <c>components.schemas</c>, which rows refer to by name.
/// </summary>
/// <remarks>
/// <para>
/// The top level, Channels, has a row per channel with its address, each <c>{param}</c> as a pill, a chip of each action
/// its operations have and a count such as <c>1 operation · 2 messages</c>. The row's key is the channel's name in the
/// document, so a focus does not change with an address. A channel without an address shows its name and the badge
/// <c>no address</c>.
/// </para>
/// <para>
/// A channel's level lists its operations, then its messages and its parameters, each a row that opens a list. An
/// operation's level lists its messages and its reply, and a message's level its payload, headers, content type and
/// correlation id. The payload and the headers refer to their schema or drill to an inline one, as
/// <see cref="SchemaLevels"/> maps them. One in another schema format shows the format's name and opens nothing.
/// </para>
/// </remarks>
internal static class AsyncApiLevels
{
	public const string ChannelsTitle = "Channels";

	private const string SchemasPlace = "#/components/schemas";

	public static LevelTree Build(AsyncApiDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var mapper = new Mapper(document.Model);
		var rows = new List<LevelRow>(document.Model.Channels.Count);
		foreach (var channel in document.Model.Channels)
		{
			rows.Add(mapper.ChannelRow(channel));
		}

		var note = document.ApiTitle is { } title ? document.ApiVersion is { } version ? $"{title} {version}" : title : null;
		var tree = new LevelTree(new Level { Title = ChannelsTitle, Note = note, Rows = rows });
		mapper.Schemas.Define(tree);
		return tree;
	}

	private sealed class Mapper(AsyncApiModel model)
	{
		public SchemaLevels Schemas { get; } =
			new(model.References, new SchemaNames(model.References, [SchemasPlace]), [SchemaFilter.Required(), SchemaFilter.All()]);

		public LevelRow ChannelRow(AsyncApiChannel channel)
		{
			var chips = new List<LevelMark>(2);
			foreach (var operation in channel.Operations)
			{
				if (!chips.Exists(c => c.Text == operation.Action))
				{
					chips.Add(ActionMark(operation));
				}
			}

			return new LevelRow
			{
				Name = channel.Label,
				Key = channel.Name,
				Pills = LevelPills.Of(channel.Label),
				Chips = chips,
				KeepsChips = true,
				Badges = channel.Address is null ? [new LevelMark("no address", LevelTone.Grey)] : [],
				Preview = Counts(channel),
				Child = () => ChannelLevel(channel),
			};
		}

		// Send is green as a POST is, and receive is blue as a GET is.
		private static LevelMark ActionMark(AsyncApiOperation operation) =>
			new(operation.Action, operation.Action == AsyncApiOperation.Send ? LevelTone.Green : LevelTone.Blue);

		private static string? Counts(AsyncApiChannel channel)
		{
			var operations = channel.Operations.Count > 0 ? Count(channel.Operations.Count, "operation") : null;
			var messages = channel.Messages.Count > 0 ? Count(channel.Messages.Count, "message") : null;
			return operations is not null && messages is not null ? $"{operations} · {messages}" : operations ?? messages;
		}

		private static string Count(int count, string what) => count == 1 ? $"1 {what}" : $"{count} {what}s";

		private Level ChannelLevel(AsyncApiChannel channel)
		{
			var rows = new List<LevelRow>(channel.Operations.Count + 2);
			foreach (var operation in channel.Operations)
			{
				rows.Add(OperationRow(channel, operation));
			}

			if (channel.Messages.Count > 0)
			{
				var names = new List<LevelMark>(channel.Messages.Count);
				foreach (var message in channel.Messages)
				{
					names.Add(new LevelMark(message.Name));
				}

				rows.Add(new LevelRow
				{
					Name = "messages",
					Key = FreeKey(rows, "messages"),
					Chips = names,
					Preview = Count(names.Count, "message"),
					Child = () => new Level { Title = "Messages", Crumb = "messages", Rows = MessageRows(channel.Messages) },
				});
			}

			if (channel.Parameters.Count > 0)
			{
				var names = new List<LevelMark>(channel.Parameters.Count);
				foreach (var parameter in channel.Parameters)
				{
					names.Add(new LevelMark(parameter.Name));
				}

				rows.Add(new LevelRow
				{
					Name = "parameters",
					Key = FreeKey(rows, "parameters"),
					Chips = names,
					Preview = Count(names.Count, "parameter"),
					Child = () => new Level { Title = "Parameters", Crumb = "parameters", Rows = ParameterRows(channel.Parameters) },
				});
			}

			return new Level
			{
				Title = channel.Label,
				Note = SchemaValues.FirstLine(channel.Value["summary"]) ?? SchemaValues.FirstLine(channel.Value["title"]) ?? SchemaValues.FirstLine(channel.Value["description"]),
				Rows = rows,
			};
		}

		// The key of a row of the type's own beside rows the document names, or null when no row has its name.
		private static string? FreeKey(List<LevelRow> rows, string name)
		{
			var key = name;
			for (var i = 2; rows.Exists(r => r.TrailKey == key); i++)
			{
				key = $"{name} {i}";
			}

			return key == name ? null : key;
		}

		private LevelRow OperationRow(AsyncApiChannel channel, AsyncApiOperation operation) => new()
		{
			Name = operation.Name,
			Chips = [ActionMark(operation)],
			Badges = operation.Reply is null ? [] : [new LevelMark("reply")],
			Type = OnlyName(operation.Messages),
			Preview = operation.Value.Summary(),
			Child = () => OperationLevel(channel, operation),
		};

		// The type of an operation or a reply: its message's name, or how many it has.
		private static string? OnlyName(IReadOnlyList<AsyncApiMessage> messages) =>
			messages.Count == 0 ? null : messages.Count == 1 ? messages[0].Name : Count(messages.Count, "message");

		private Level OperationLevel(AsyncApiChannel channel, AsyncApiOperation operation)
		{
			var rows = MessageRows(operation.Messages);
			if (operation.Reply is { } reply)
			{
				rows.Add(new LevelRow
				{
					Name = "reply",
					Key = FreeKey(rows, "reply"),
					Type = OnlyName(reply.Messages),
					Preview = reply.Channel?.Label ?? reply.Address,
					Child = () => ReplyLevel(reply),
				});
			}

			return new Level
			{
				Title = $"{operation.Action} {channel.Label}",
				Crumb = operation.Name,
				Note = operation.Value.Summary(),
				Rows = rows,
			};
		}

		private Level ReplyLevel(AsyncApiReply reply)
		{
			var rows = MessageRows(reply.Messages);
			if (reply.Channel is { } channel)
			{
				rows.Add(new LevelRow { Name = "channel", Preview = channel.Label });
			}

			if (reply.Address is { } address)
			{
				rows.Add(new LevelRow { Name = "address", Preview = address });
			}

			return new Level { Title = "Reply", Crumb = "reply", Rows = rows };
		}

		private List<LevelRow> MessageRows(IReadOnlyList<AsyncApiMessage> messages)
		{
			var rows = new List<LevelRow>(messages.Count + 2);
			foreach (var message in messages)
			{
				rows.Add(new LevelRow
				{
					Name = message.Name,
					Type = message.Payload is { } payload ? TypeOf(payload) : null,
					Preview = message.Value.Summary(),
					Child = () => MessageLevel(message),
				});
			}

			return rows;
		}

		private List<LevelRow> ParameterRows(List<AsyncApiParameter> parameters)
		{
			var rows = new List<LevelRow>(parameters.Count);
			foreach (var parameter in parameters)
			{
				var chips = new List<LevelMark>();
				var schema = parameter.Schema;
				if (SchemaValues.Get(schema is null ? parameter.Value : model.References.Deref(schema), "enum") is { Kind: MermaidValueKind.Sequence } values)
				{
					foreach (var value in values.Items)
					{
						chips.Add(new LevelMark(SchemaValues.Text(value) ?? "…"));
					}
				}

				var reference = Schemas.SchemaOf(schema);
				rows.Add(new LevelRow
				{
					Name = parameter.Name,
					Chips = chips,
					Type = schema is null ? "string" : Schemas.TypeOf(schema) ?? "any",
					Preview = Joined(SchemaValues.FirstLine(parameter.Value["description"]), SchemaValues.FirstLine(parameter.Value["location"])),
					Reference = reference,
					Child = reference is null && Schemas.IsStructured(schema) ? () => Schemas.Inline(parameter.Name, null, schema) : null,
				});
			}

			return rows;
		}

		private static string? Joined(string? first, string? second) =>
			first is not null && second is not null ? $"{first} · {second}" : first ?? second;

		private Level MessageLevel(AsyncApiMessage message)
		{
			var rows = new List<LevelRow>(4);
			if (message.Payload is { } payload)
			{
				rows.Add(SchemaRow(message, "payload", payload));
			}

			if (AsyncApiSchema.Of(model.References, message.Value.Get("headers")) is { } headers)
			{
				rows.Add(SchemaRow(message, "headers", headers));
			}

			if (SchemaValues.FirstLine(message.Value.Get("contentType")) is { } contentType)
			{
				rows.Add(new LevelRow { Name = "content type", Preview = contentType });
			}
			else if (model.DefaultContentType is { } standard)
			{
				rows.Add(new LevelRow { Name = "content type", Badges = [new LevelMark("default", LevelTone.Grey)], Preview = standard });
			}

			if (model.References.Deref(message.Value.Get("correlationId")) is { Kind: MermaidValueKind.Mapping } correlation)
			{
				rows.Add(new LevelRow
				{
					Name = "correlation id",
					Preview = Joined(SchemaValues.FirstLine(correlation["location"]), SchemaValues.FirstLine(correlation["description"])),
				});
			}

			return new Level { Title = message.Name, Note = message.Value.Summary(), Rows = rows };
		}

		private string TypeOf(AsyncApiSchema schema) =>
			schema.Format is { } format ? AsyncApiSchema.NameOf(format) : Schemas.TypeOf(schema.Schema) ?? "any";

		private LevelRow SchemaRow(AsyncApiMessage message, string name, AsyncApiSchema schema)
		{
			if (schema.Format is { } format)
			{
				// A format STM has no name for is its type, so only its parameters are left to show.
				var type = TypeOf(schema);
				var preview = format.StartsWith(type, StringComparison.OrdinalIgnoreCase) ? format[type.Length..].TrimStart(';', ' ') : format;
				return new LevelRow { Name = name, Type = type, Preview = preview };
			}

			var reference = Schemas.SchemaOf(schema.Schema);
			return new LevelRow
			{
				Name = name,
				Type = TypeOf(schema),
				Preview = SchemaValues.FirstLine(SchemaValues.Get(model.References.Deref(schema.Schema), "description")),
				Reference = reference,
				Child = reference is null && Schemas.IsStructured(schema.Schema) ? () => Schemas.Inline($"{message.Name}.{name}", name, schema.Schema) : null,
			};
		}
	}
}
