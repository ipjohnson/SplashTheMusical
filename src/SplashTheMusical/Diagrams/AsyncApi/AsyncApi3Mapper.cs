using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>Maps an AsyncAPI 3.x document onto the model.</summary>
/// <remarks>
/// An operation names its channel with a <c>$ref</c> to one of <c>channels</c>, and its messages with <c>$ref</c>s to
/// messages of that channel. An operation without <c>messages</c> has all of its channel's, and <c>messages: []</c> is
/// none, as AsyncAPI 3.1 says of both.
/// </remarks>
internal sealed class AsyncApi3Mapper(DiagramParseContext context, SchemaSource text, SchemaReferences references) : AsyncApiMapper(context, text, references)
{
	private const string ChannelsPlace = "#/channels/";

	private readonly Dictionary<string, AsyncApiChannel> _channels = new(StringComparer.Ordinal);

	public override List<AsyncApiChannel> Channels()
	{
		var channels = new List<AsyncApiChannel>();
		foreach (var (name, value, _) in ChannelObjects())
		{
			Context.Checkpoint.Check();
			var address = SchemaValues.Text(value["address"]);
			var channel = new AsyncApiChannel(name, string.IsNullOrEmpty(address) ? null : address, value);
			foreach (var (key, message, _) in Objects(value, "messages", $"The messages of the channel '{name}' are", key => $"The message '{key}' of the channel '{name}' is a mapping, such as of its payload."))
			{
				channel.Messages.Add(Message(key, message));
			}

			foreach (var (key, parameter, _) in ParameterObjects(name, value))
			{
				channel.Parameters.Add(new AsyncApiParameter(key, parameter));
			}

			channels.Add(channel);
			_channels.Add(name, channel);
		}

		foreach (var (name, value, place) in Objects(Text.Root, "operations", "The operations of an AsyncAPI document are", name => $"The operation '{name}' is a mapping, such as of its action and channel."))
		{
			Context.Checkpoint.Check();
			Operation(name, value, place);
		}

		return channels;
	}

	private AsyncApiMessage Message(string name, MermaidValue value) =>
		new(name, new AsyncApiObject(References, value, traitsReplace: false), AsyncApiSchema.Of(References, value["payload"]));

	private void Operation(string name, MermaidValue value, YamlSpan place)
	{
		var action = SchemaValues.Text(value["action"]);
		if (action is not (AsyncApiOperation.Send or AsyncApiOperation.Receive))
		{
			Text.Error($"The action of the operation '{name}' is send or receive.", PlaceOf(value, "action", place));
			return;
		}

		if (Channel(value, $"the operation '{name}'", place) is not { } channel)
		{
			return;
		}

		var merged = new AsyncApiObject(References, value, traitsReplace: false);
		var reply = References.Deref(merged.Get("reply")) is { Kind: MermaidValueKind.Mapping } given ? Reply(name, given, place) : null;
		channel.Operations.Add(new AsyncApiOperation(name, action, merged, Messages(merged.Get("messages"), channel), reply));
	}

	private AsyncApiReply Reply(string name, MermaidValue value, YamlSpan place)
	{
		var channel = value["channel"] is null ? null : Channel(value, $"the reply of the operation '{name}'", place);
		var address = SchemaValues.Text(SchemaValues.Get(References.Deref(value["address"]), "location"));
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
			if (References.Deref(value["channel"]) is not { } target)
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

		Text.Error($"The channel of {owner} is a $ref to one of the document's channels, such as '#/channels/orders'.", PlaceOf(value, "channel", place));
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
			if (References.Deref(item) is not { Kind: MermaidValueKind.Mapping } value)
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
		value[key] is null ? otherwise : Text.ValuePlace(value, key);
}
