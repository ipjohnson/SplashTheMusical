using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>Maps an AsyncAPI 2.x document onto the model that <see cref="AsyncApi3Mapper"/> fills from 3.x.</summary>
/// <remarks>
/// <para>
/// A channel's key is its address, and its operations are its <c>publish</c> and <c>subscribe</c>. Both words say what
/// others do on the channel, so the application receives on <c>publish</c> and sends on <c>subscribe</c>. AsyncAPI 2.6
/// calls the messages of <c>publish</c> "consumed by the application from the channel" and those of <c>subscribe</c>
/// "produced by the application and sent to the channel".
/// </para>
/// <para>
/// An operation has one <c>message</c>, or several in its <c>oneOf</c>, and the channel's messages are those of its
/// operations. A trait replaces what its object says, where in 3.x the object wins. The <c>schemaFormat</c> is the
/// message's, and says how its payload is written.
/// </para>
/// </remarks>
internal sealed class AsyncApi2Mapper(DiagramParseContext context, SchemaSource text, SchemaReferences references) : AsyncApiMapper(context, text, references)
{
	private const string MessagesPlace = "#/components/messages/";

	/// <summary>Whether <paramref name="key"/> of <paramref name="value"/> is a message's payload in a format whose words STM does not read.</summary>
	public static bool IsOtherPayload(SchemaReferences references, MermaidValue value, string key) =>
		key == "payload" && AsyncApiSchema.IsOtherFormat(FormatOf(new AsyncApiObject(references, value, traitsReplace: true)));

	public override List<AsyncApiChannel> Channels()
	{
		var channels = new List<AsyncApiChannel>();
		foreach (var (name, value, _) in ChannelObjects())
		{
			Context.Checkpoint.Check();
			var channel = new AsyncApiChannel(name, name, value);
			foreach (var (key, parameter, _) in ParameterObjects(name, value))
			{
				channel.Parameters.Add(new AsyncApiParameter(key, parameter, parameter["schema"]));
			}

			AddOperations(channel);
			channels.Add(channel);
		}

		return channels;
	}

	private void AddOperations(AsyncApiChannel channel)
	{
		var messages = new ChannelMessages(channel);
		var index = -1;
		foreach (var (key, entry) in channel.Value.Entries)
		{
			index++;
			if (key is not ("publish" or "subscribe") || References.Deref(entry) is not { } value)
			{
				continue;
			}

			if (value.Kind != MermaidValueKind.Mapping)
			{
				Text.Error($"The {key} operation of the channel '{channel.Name}' is a mapping, such as of its message.", Text.Spans.Value(channel.Value, index));
				continue;
			}

			var merged = new AsyncApiObject(References, value, traitsReplace: true);
			var name = TextOf(merged.Get("operationId")) ?? key;
			if (channel.Operations.Count > 0 && channel.Operations[0].Name == name)
			{
				name += " 2";
			}

			var action = key == "publish" ? AsyncApiOperation.Receive : AsyncApiOperation.Send;
			channel.Operations.Add(new AsyncApiOperation(name, action, merged, Messages(channel.Name, key, value, messages), reply: null));
		}
	}

	private List<AsyncApiMessage> Messages(string channel, string operation, MermaidValue value, ChannelMessages all)
	{
		var messages = new List<AsyncApiMessage>();
		if (value["message"] is not { } message || References.Deref(message) is not { } target)
		{
			return messages;
		}

		if (SchemaValues.Get(target, "oneOf") is not { } several)
		{
			if (Message(channel, operation, message, Text.ValuePlace(value, "message"), all) is { } one)
			{
				messages.Add(one);
			}

			return messages;
		}

		if (several.Kind != MermaidValueKind.Sequence)
		{
			Text.Error($"The oneOf of the {operation} operation of the channel '{channel}' is a list of messages.", Text.ValuePlace(target, "oneOf"));
			return messages;
		}

		var listed = new HashSet<AsyncApiMessage>();
		for (var i = 0; i < several.Items.Count; i++)
		{
			if (Message(channel, operation, several.Items[i], Text.Spans.Item(several, i), all) is { } one && listed.Add(one))
			{
				messages.Add(one);
			}
		}

		return messages;
	}

	private AsyncApiMessage? Message(string channel, string operation, MermaidValue item, YamlSpan place, ChannelMessages all)
	{
		Context.Checkpoint.Check();
		if (References.Deref(item) is not { } value)
		{
			return null;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			Text.Error($"A message of the {operation} operation of the channel '{channel}' is a mapping, such as of its payload.", place);
			return null;
		}

		var merged = new AsyncApiObject(References, value, traitsReplace: true);
		var name = NameOf(item, merged);
		return all.Find(SchemaReferences.RefOf(item), name, value)
			?? all.Add(SchemaReferences.RefOf(item), name, merged, AsyncApiSchema.Of(value["payload"], FormatOf(merged)));
	}

	// 3.x names a message by its key. The migration to 3.0 makes the messageId that key.
	private static string NameOf(MermaidValue item, AsyncApiObject message)
	{
		if (TextOf(message.Get("messageId")) is { } id)
		{
			return id;
		}

		if (SchemaReferences.RefOf(item) is { } reference && reference.StartsWith(MessagesPlace, StringComparison.Ordinal)
			&& reference.IndexOf('/', MessagesPlace.Length) < 0)
		{
			return SchemaReferences.Unescape(reference.AsSpan(MessagesPlace.Length));
		}

		return TextOf(message.Get("name")) ?? "message";
	}

	private static string? FormatOf(AsyncApiObject message) => TextOf(message.Get("schemaFormat"));

	private static string? TextOf(MermaidValue? value) => SchemaValues.Text(value) is { Length: > 0 } text ? text : null;

	/// <summary>The messages of one channel, where a message that both operations name is one message, and no two have one name.</summary>
	private sealed class ChannelMessages(AsyncApiChannel channel)
	{
		private readonly Dictionary<string, AsyncApiMessage> _named = new(StringComparer.Ordinal);
		private readonly Dictionary<string, AsyncApiMessage> _referred = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);

		public AsyncApiMessage? Find(string? reference, string name, MermaidValue value)
		{
			if (reference is not null && _referred.TryGetValue(reference, out var referred))
			{
				return referred;
			}

			return _named.TryGetValue(name, out var named) && ReferenceEquals(named.Value.Own, value) ? named : null;
		}

		public AsyncApiMessage Add(string? reference, string name, AsyncApiObject value, AsyncApiSchema? payload)
		{
			var free = name;
			while (_named.ContainsKey(free))
			{
				var count = _counts.TryGetValue(name, out var last) ? last + 1 : 2;
				_counts[name] = count;
				free = $"{name} {count}";
			}

			var message = new AsyncApiMessage(free, value, payload);
			_named.Add(free, message);
			if (reference is not null)
			{
				_referred[reference] = message;
			}

			channel.Messages.Add(message);
			return message;
		}
	}
}
