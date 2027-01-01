using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// Reads an AsyncAPI 3.x document, in YAML or JSON as <see cref="SchemaSource"/> reads it, into the
/// <see cref="AsyncApiModel"/> of an <see cref="AsyncApiDocument"/>. It checks what the levels rely on: a mapping at the
/// top, the version, the channels and their messages, the action and channel of each operation, and that every
/// <c>$ref</c> resolves within the document.
/// </summary>
/// <remarks>
/// <para>
/// In 3.x an operation names its channel with a <c>$ref</c> to one of <c>channels</c>, and its messages with
/// <c>$ref</c>s to messages of that channel. An operation without <c>messages</c> has all of its channel's, and
/// <c>messages: []</c> is none, as AsyncAPI 3.1 says of both.
/// </para>
/// <para>
/// A <c>$ref</c> to another file is an error that names it, because STM reads one text and fetches nothing. The schema
/// of an object whose <c>schemaFormat</c> is another language's, such as Avro, is not read, and neither are its
/// <c>$ref</c>s.
/// </para>
/// </remarks>
internal static class AsyncApiReader
{
	private const string ChannelsPlace = "#/channels/";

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

		var references = new SchemaReferences(root, through: true, unwrap: AsyncApiSchema.Unwrap);
		text.CheckReferences(references, AsyncApiSchema.IsOther);
		var channels = new Mapper(context, text, references).Channels();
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

	/// <summary>The document's version, 3 with any minor version, or <c>null</c> with an error.</summary>
	private static string? Version(SchemaSource text)
	{
		// A plain 3.0 in YAML is a number.
		var version = SchemaValues.Text(text.Root["asyncapi"]);
		if (version == "3" || (version is not null && version.StartsWith("3.", StringComparison.Ordinal)))
		{
			return version == "3" ? "3.0" : version;
		}

		text.Error($"STM reads AsyncAPI 3.x, and this document is asyncapi {version ?? "of no version"}.", text.ValuePlace(text.Root, "asyncapi"));
		return null;
	}

	/// <summary>Maps a 3.x document onto the model, and adds an error at the place of each value of the wrong shape.</summary>
	private sealed class Mapper(DiagramParseContext context, SchemaSource text, SchemaReferences references)
	{
		private readonly Dictionary<string, AsyncApiChannel> _channels = new(StringComparer.Ordinal);

		public List<AsyncApiChannel> Channels()
		{
			var channels = new List<AsyncApiChannel>();
			foreach (var (name, value, place) in Objects(text.Root, "channels", "The channels of an AsyncAPI document are", name => $"The channel '{name}' is a mapping, such as of its address and messages."))
			{
				context.Checkpoint.Check();
				var address = SchemaValues.Text(value["address"]);
				var channel = new AsyncApiChannel(name, string.IsNullOrEmpty(address) ? null : address, value);
				foreach (var (key, message, _) in Objects(value, "messages", $"The messages of the channel '{name}' are", key => $"The message '{key}' of the channel '{name}' is a mapping, such as of its payload."))
				{
					channel.Messages.Add(Message(key, message));
				}

				foreach (var (key, parameter, _) in Objects(value, "parameters", $"The parameters of the channel '{name}' are", key => $"The parameter '{key}' of the channel '{name}' is a mapping, such as of its description."))
				{
					channel.Parameters.Add(new AsyncApiParameter(key, parameter));
				}

				channels.Add(channel);
				_channels.Add(name, channel);
			}

			foreach (var (name, value, place) in Objects(text.Root, "operations", "The operations of an AsyncAPI document are", name => $"The operation '{name}' is a mapping, such as of its action and channel."))
			{
				context.Checkpoint.Check();
				Operation(name, value, place);
			}

			return channels;
		}

		/// <summary>
		/// The entries of the mapping <paramref name="key"/> of <paramref name="parent"/>, each through its <c>$ref</c> and
		/// with the place of its value. A value that is no mapping is an error, and is left out.
		/// </summary>
		/// <param name="what">The start of the error of a value that is no mapping of names.</param>
		private List<(string Name, MermaidValue Value, YamlSpan Place)> Objects(MermaidValue parent, string key, string what, Func<string, string> problem)
		{
			var objects = new List<(string Name, MermaidValue Value, YamlSpan Place)>();
			var map = references.Deref(parent[key]);
			if (map is null || map.Kind == MermaidValueKind.Null)
			{
				return objects;
			}

			if (map.Kind != MermaidValueKind.Mapping)
			{
				text.Error($"{what} a mapping of each name to its object.", text.ValuePlace(parent, key));
				return objects;
			}

			var index = 0;
			foreach (var (name, entry) in map.Entries)
			{
				var place = text.Spans.Value(map, index++);

				// CheckReferences has added the error of a $ref that resolves to nothing.
				if (references.Deref(entry) is not { } value)
				{
					continue;
				}

				if (value.Kind == MermaidValueKind.Mapping)
				{
					objects.Add((name, value, place));
				}
				else
				{
					text.Error(problem(name), place);
				}
			}

			return objects;
		}

		private AsyncApiMessage Message(string name, MermaidValue value) =>
			new(name, new AsyncApiObject(references, value), AsyncApiSchema.Of(references, value["payload"]));

		private void Operation(string name, MermaidValue value, YamlSpan place)
		{
			var action = SchemaValues.Text(value["action"]);
			if (action is not (AsyncApiOperation.Send or AsyncApiOperation.Receive))
			{
				text.Error($"The action of the operation '{name}' is send or receive.", PlaceOf(value, "action", place));
				return;
			}

			if (Channel(value, $"the operation '{name}'", place) is not { } channel)
			{
				return;
			}

			var merged = new AsyncApiObject(references, value);
			var reply = references.Deref(merged.Get("reply")) is { Kind: MermaidValueKind.Mapping } given ? Reply(name, given, place) : null;
			channel.Operations.Add(new AsyncApiOperation(name, action, merged, Messages(merged.Get("messages"), channel), reply));
		}

		private AsyncApiReply Reply(string name, MermaidValue value, YamlSpan place)
		{
			var channel = value["channel"] is null ? null : Channel(value, $"the reply of the operation '{name}'", place);
			var address = SchemaValues.Text(SchemaValues.Get(references.Deref(value["address"]), "location"));
			return new AsyncApiReply(address, channel, Messages(value["messages"], channel));
		}

		/// <summary>The channel that the <c>$ref</c> of <paramref name="value"/>'s <c>channel</c> names, or <c>null</c> with an error.</summary>
		private AsyncApiChannel? Channel(MermaidValue value, string owner, YamlSpan place)
		{
			var reference = SchemaReferences.RefOf(value["channel"]);
			if (reference is not null)
			{
				if (reference.StartsWith(ChannelsPlace, StringComparison.Ordinal)
					&& _channels.TryGetValue(SchemaReferences.Unescape(reference.AsSpan(ChannelsPlace.Length)), out var named))
				{
					return named;
				}

				// CheckReferences has added the error of a $ref that resolves to nothing.
				if (references.Deref(value["channel"]) is not { } target)
				{
					return null;
				}

				// A channel of components that one of the channels is a $ref to.
				foreach (var (_, channel) in _channels)
				{
					if (ReferenceEquals(channel.Value, target))
					{
						return channel;
					}
				}
			}

			text.Error($"The channel of {owner} is a $ref to one of the document's channels, such as '#/channels/orders'.", PlaceOf(value, "channel", place));
			return null;
		}

		/// <summary>The messages a list of <c>$ref</c>s names, or all of <paramref name="channel"/>'s without a list.</summary>
		private List<AsyncApiMessage> Messages(MermaidValue? list, AsyncApiChannel? channel)
		{
			if (list is not { Kind: MermaidValueKind.Sequence })
			{
				return channel?.Messages ?? [];
			}

			var messages = new List<AsyncApiMessage>(list.Items.Count);
			var names = new HashSet<string>(StringComparer.Ordinal);
			foreach (var item in list.Items)
			{
				if (references.Deref(item) is not { Kind: MermaidValueKind.Mapping } value)
				{
					continue;
				}

				var reference = SchemaReferences.RefOf(item);
				var name = reference is not null
					? SchemaReferences.Unescape(reference.AsSpan(reference.LastIndexOf('/') + 1))
					: SchemaValues.Text(value["name"]) ?? "message";
				if (!names.Add(name))
				{
					name = $"{name} {messages.Count + 1}";
					names.Add(name);
				}

				messages.Add(Message(name, value));
			}

			return messages;
		}

		private YamlSpan PlaceOf(MermaidValue value, string key, YamlSpan otherwise) =>
			value[key] is null ? otherwise : text.ValuePlace(value, key);
	}
}
