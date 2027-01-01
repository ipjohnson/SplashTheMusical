using CsCheck;
using SplashTheMusical.Diagrams.AsyncApi;
using static SplashTheMusical.Tests.Generation.OpenApiGenerator;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random AsyncAPI 2.x and 3.x documents in YAML or JSON, read by the parser as a host's text would be. Those of 2.x have
/// channels with either operation or both, one message or a <c>oneOf</c>, and formats and traits on the message. Those of
/// 3.x have channels with and without an address, messages that are inline or a <c>$ref</c> to the components, payloads in each kind of schema
/// format, operations with traits, listed messages and replies, and documents that start with the YAML document marker
/// behind empty front matter. Some documents get a front matter title.
/// </summary>
internal static class AsyncApiGenerator
{
	private static readonly string[] Names = ["orders", "parcels", "stock", "ünï", "a/b", "messages", "reply"];

	private static readonly Gen<object> Payload = Gen.OneOf<object>(
		Gen.Const<object>(Map(("$ref", "#/components/schemas/Order"))),
		Gen.Const<object>(Map(("type", "array"), ("items", Map(("$ref", "#/components/schemas/Order"))))),
		Gen.Const<object>(Map(("type", "string"))),
		Gen.Const<object>(Map(("type", "object"), ("properties", Map(("id", Map(("type", "integer"))))))),
		Gen.Const<object>(Map(("schemaFormat", "application/vnd.apache.avro;version=1.9.0"), ("schema", Map(("$ref", "order.avsc"))))),
		Gen.Const<object>(Map(("schemaFormat", "application/schema+json;version=draft-07"), ("schema", Map(("type", "boolean"))))));

	private static readonly Gen<object> Message =
		from shared in Gen.Frequency((1, Gen.Const(true)), (3, Gen.Const(false)))
		from summary in GenText.Line.OrNull()
		from payload in OrNone(Payload)
		from traced in Gen.Bool
		select shared
			? Map(("$ref", "#/components/messages/Shared"))
			: Map(("summary", summary), ("payload", payload), ("traits", traced ? new List<object> { Map(("$ref", "#/components/messageTraits/Traced")) } : null));

	private static readonly Gen<object> Channel =
		from address in Gen.OneOf("shop.orders", "shop/{id}/orders", "").OrNull()
		from summary in GenText.Line.OrNull()
		from names in Gen.OneOf(Names).HashSet[0, 3]
		from messages in Message.Array[names.Count]
		select Map(
			("address", address),
			("summary", summary),
			("messages", Map([.. names.Order(StringComparer.Ordinal).Zip(messages, (name, message) => (name, (object?)message))])));

	private static readonly Gen<(string Action, int Channel, bool Lists, bool Replies, string? Summary)> Operation =
		from action in Gen.OneOf("send", "receive")
		from channel in Gen.Int[0, 100]
		from lists in Gen.Bool
		from replies in Gen.Bool
		from summary in GenText.Line.OrNull()
		select (action, channel, lists, replies, summary);

	private static readonly object Components = Map(
		("messages", Map(("Shared", Map(("summary", "Shared"), ("payload", Map(("$ref", "#/components/schemas/Order"))))))),
		("messageTraits", Map(("Traced", Map(("headers", Map(("type", "object"), ("properties", Map(("trace", Map(("type", "string"))))))))))),
		("schemas", Map(("Order", Map(("type", "object"), ("properties", Map(("id", Map(("type", "string"))), ("parent", Map(("$ref", "#/components/schemas/Order"))))))))));

	private static readonly Gen<object> TextOfThree =
		from version in Gen.OneOf<object>("3.0.0", "3.1.0", 3.1)
		from title in GenText.Line
		from names in Gen.OneOf(Names).HashSet[1, 5]
		from channels in Channel.Array[names.Count]
		from operations in Operation.List[0, 5]
		let ordered = names.Order(StringComparer.Ordinal).ToList()
		select Map(
			("asyncapi", version),
			("info", Map(("title", title), ("version", "1.0.0"))),
			("channels", Map([.. ordered.Zip(channels, (name, channel) => (name, (object?)channel))])),
			("operations", Map([.. operations.Select((o, i) => (i % 2 == 0 ? $"operation{i}" : Names[i], (object?)OperationOf(o, ordered)))])),
			("components", Components));

	private static readonly Gen<object> MessageOfTwo =
		from shared in Gen.Frequency((1, Gen.Const(true)), (3, Gen.Const(false)))
		from id in Gen.OneOf(Names).OrNull()
		from summary in GenText.Line.OrNull()
		from avro in Gen.Bool
		from traced in Gen.Bool
		select shared
			? Map(("$ref", "#/components/messages/Shared"))
			: Map(
				("messageId", id),
				("summary", summary),
				("schemaFormat", avro ? "application/vnd.apache.avro;version=1.9.0" : null),
				("payload", avro ? Map(("$ref", "order.avsc")) : Map(("$ref", "#/components/schemas/Order"))),
				("traits", traced ? new List<object> { Map(("$ref", "#/components/messageTraits/Traced")) } : null));

	private static readonly Gen<object> OperationOfTwo =
		from id in Gen.OneOf(Names).OrNull()
		from summary in GenText.Line.OrNull()
		from messages in MessageOfTwo.List[0, 3]
		from several in Gen.Bool
		select Map(
			("operationId", id),
			("summary", summary),
			("message", messages.Count == 0 ? null : messages.Count == 1 && !several ? messages[0] : Map(("oneOf", messages))));

	private static readonly Gen<object> ChannelOfTwo =
		from publish in OrNone(OperationOfTwo)
		from subscribe in OrNone(OperationOfTwo)
		from parameter in Gen.Bool
		select Map(
			("publish", publish),
			("subscribe", subscribe),
			("parameters", parameter ? Map(("id", Map(("schema", Map(("type", "integer")))))) : null));

	private static readonly Gen<object> TextOfTwo =
		from version in Gen.OneOf<object>("2.0.0", "2.6.0", 2.4)
		from title in GenText.Line
		from names in Gen.OneOf(Names).HashSet[1, 5]
		from channels in ChannelOfTwo.Array[names.Count]
		select Map(
			("asyncapi", version),
			("info", Map(("title", title), ("version", "1.0.0"))),
			("channels", Map([.. names.Order(StringComparer.Ordinal).Zip(channels, (name, channel) => (name, (object?)channel))])),
			("components", Components));

	private static object OperationOf((string Action, int Channel, bool Lists, bool Replies, string? Summary) operation, List<string> channels)
	{
		var channel = Map(("$ref", "#/channels/" + channels[operation.Channel % channels.Count].Replace("/", "~1", StringComparison.Ordinal)));
		return Map(
			("action", operation.Action),
			("summary", operation.Summary),
			("channel", channel),
			("messages", operation.Lists ? new List<object> { Map(("$ref", "#/components/messages/Shared")) } : null),
			("reply", operation.Replies ? Map(("channel", channel), ("address", Map(("location", "$message.header#/replyTo")))) : null));
	}

	public static Gen<AsyncApiDocument> Document { get; } =
		from text in Gen.OneOf(TextOfThree, TextOfTwo)
		from json in Gen.Bool
		from marker in Gen.Bool
		from title in GenText.Line.OrNull()
		select Parse(json ? Json(text) : (marker ? "---\n{}\n---\n---\n" : "") + Yaml(text), title);

	private static AsyncApiDocument Parse(string text, string? title)
	{
		var document = (AsyncApiDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
