using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Levels;
using static SplashTheMusical.Tests.OpenApi.OpenApiLevelsTests;

namespace SplashTheMusical.Tests.AsyncApi;

/// <summary>AsyncAPI 2.x, read into the model of 3.x.</summary>
public class AsyncApiTwoTests
{
	private const string Head = "asyncapi: 2.6.0\n";

	/// <summary>
	/// The specification of 2.6 says that publish "defines the messages consumed by the application from the channel" and
	/// subscribe those "produced by the application and sent to the channel".
	/// </summary>
	[VerifyTest]
	[Row("publish", "receive")]
	[Row("subscribe", "send")]
	public void TheApplicationReceivesOnPublishAndSendsOnSubscribe(string written, string action)
	{
		var channel = Single(Read(Head + $"channels:\n  shop.orders:\n    {written}: {{}}\n").Channels);

		Single(channel.Operations).Action.Should().Be(action);
		channel.Address.Should().Be("shop.orders");
	}

	[VerifyTest]
	public void OneApiInBothVersionsDrawsTheSameChips()
	{
		var two = Chips("shop-2.yaml");
		var three = Chips("shop.yaml");

		// 2.x has no channel without an address.
		three.Remove("stockAnswers").Should().BeTrue();
		two.Should().Equal(three.ToList());
		two["shop.orders.{region}.placed"].Should().Be("send Green, receive Blue");
		two["shop.parcels.{parcelId}"].Should().Be("receive Blue");
		two["shop.stock.requests"].Should().Be("send Green");

		static SortedDictionary<string, string> Chips(string name) =>
			new(Tree(AsyncApiCorpus.Source(name)).Root.Rows.ToDictionary(r => r.Name, r => string.Join(", ", r.Chips.Select(c => $"{c.Text} {c.Tone}"))), StringComparer.Ordinal);
	}

	[VerifyTest]
	[Row("")]
	[Row(" > announceOrder")]
	[Row(" > announceOrder > OrderPlacedV1")]
	[Row(" > announceOrder > OrderPlacedV1 > payload > lines")]
	[Row(" > countOrders")]
	[Row(" > countOrders > OrderPlaced")]
	[Row(" > countOrders > OrderPlaced > payload > customer")]
	[Row(" > messages")]
	[Row(" > parameters")]
	public void OneApiInBothVersionsDrawsTheSameLevelsBelowAChannel(string below)
	{
		var two = Level(AsyncApiCorpus.Source("shop-2.yaml"), "shop.orders.{region}.placed" + below);
		var three = Level(AsyncApiCorpus.Source("shop.yaml"), "orderPlaced" + below);

		two.Title.Should().Be(three.Title);
		two.Note.Should().Be(three.Note);
		Describe(two.Rows).Should().Equal(Describe(three.Rows));
	}

	[VerifyTest]
	public void AnOperationWithoutAnIdIsNamedByItsWordInTheDocumentsOrder() =>
		Describe(Level(AsyncApiCorpus.Source("drill-2.yaml"), "ferry/bookings").Rows).Should().Equal([
			"publish chips receive type message preview Take a booking from the kiosk drills",
			"subscribe chips send type message 2 preview Answer the kiosk drills",
			"messages chips message message 2 preview 2 messages drills"]);

	[VerifyTest]
	public void TwoOperationsOfOneIdHaveNamesOfTheirOwn() =>
		Single(Read(Head + "channels:\n  c:\n    publish: { operationId: o }\n    subscribe: { operationId: o }\n").Channels)
			.Operations.Select(o => o.Name).Should().Equal(["o", "o 2"]);

	[VerifyTest]
	public void EachMessageOfAOneOfIsAMessage()
	{
		Describe(Level(AsyncApiCorpus.Source("drill-2.yaml"), "ferry/{line}/sailings > tellSailings").Rows).Should().Equal([
			"Departed type Sailing preview A ferry left the quay drills",
			"Cancelled type object preview A sailing does not leave drills",
			"Delayed type object preview A sailing leaves late drills"]);
	}

	[VerifyTest]
	public void AMessageIsNamedByItsIdThenItsKeyThenItsName()
	{
		var channel = Single(Read(Head + """
			channels:
			  c:
			    publish:
			      message:
			        oneOf:
			          - $ref: '#/components/messages/Keyed'
			          - $ref: '#/components/messages/a~1b'
			          - { messageId: Id, name: Name }
			          - { messageId: '', name: Name }
			          - {}
			          - {}
			          - messageId: message 2
			          - {}
			          - $ref: '#/channels/d/subscribe/message'
			  d:
			    subscribe:
			      message: { summary: Of d }
			components:
			  messages:
			    Keyed: { messageId: Given, name: Name }
			    a/b: { name: Name }

			""").Channels.Take(1));

		channel.Messages.Select(m => m.Name).Should().Equal(["Given", "a/b", "Id", "Name", "message", "message 2", "message 2 2", "message 3", "message 4"]);
	}

	[VerifyTest]
	public void AMessageOfBothOperationsIsOneOfTheChannels()
	{
		var channel = Single(Read(Head + """
			channels:
			  c:
			    publish:
			      message:
			        oneOf:
			          - $ref: '#/components/messages/M'
			          - $ref: '#/components/messages/M'
			          - payload: { type: string }
			    subscribe:
			      message:
			        $ref: '#/components/messages/M'
			components:
			  messages: { M: {} }

			""").Channels);

		channel.Messages.Select(m => m.Name).Should().Equal(["M", "message"]);
		channel.Operations.Select(o => string.Join(' ', o.Messages.Select(m => m.Name))).Should().Equal(["M message", "M"]);
	}

	[VerifyTest]
	public void AnOperationWithNoMessageHasNone() =>
		Single(Single(Read(Head + "channels:\n  c:\n    publish: { summary: Nothing yet }\n").Channels).Operations).Messages.Should().BeEmpty();

	[VerifyTest]
	public void ATraitReplacesWhatItsObjectSays()
	{
		var channel = Single(Read(Head + """
			channels:
			  c:
			    publish:
			      summary: Own
			      traits:
			        - { operationId: fromTrait, summary: First }
			        - summary: Second
			      message:
			        title: Own
			        description: Own
			        headers:
			          properties:
			            a: { type: string }
			        traits:
			          - description: ~
			            title: Trait
			            headers:
			              properties:
			                a: { type: integer }
			                b: { type: integer }

			""").Channels);

		var operation = Single(channel.Operations);
		operation.Name.Should().Be("fromTrait");
		operation.Value.Summary().Should().Be("Second");
		var message = Single(channel.Messages).Value;
		message.Get("title")!.String.Should().Be("Trait");
		message.Get("description").Should().BeNull();
		var fields = message.Get("headers")!["properties"]!;
		fields.Entries.Keys.Should().Equal(["a", "b"]);
		fields["a"]!["type"]!.String.Should().Be("integer");
	}

	[VerifyTest]
	public void AFormatOfAMessageIsItsPayloadsAndNotItsHeaders()
	{
		var source = AsyncApiCorpus.Source("drill-2.yaml");

		Describe(Level(source, "ferry/positions > followFerries > Position").Rows).Should().Equal([
			"payload type Avro preview application/vnd.apache.avro+json;version=1.9.0",
			"headers type object drills",
			"content type preview avro/binary"]);
		Describe(Level(source, "ferry/positions > followFerries > Position > headers").Rows).Should().Equal(["ferry type string"]);
	}

	[VerifyTest]
	[Row("application/vnd.aai.asyncapi+yaml;version=2.6.0")]
	[Row("application/schema+json;version=draft-07")]
	[Row("application/vnd.oai.openapi;version=3.0.0")]
	public void APayloadInJsonSchemasWordsOpens(string format) =>
		Describe(Level(Head + $"channels:\n  c:\n    publish:\n      message:\n        schemaFormat: {format}\n        payload: {{ type: object, properties: {{ id: {{ type: string }} }} }}\n", "c > publish > message > payload").Rows)
			.Should().Equal(["id type string"]);

	[VerifyTest]
	public void AnObjectOfSchemaAndFormatIsAPayloadOfItsOwnIn2()
	{
		var payload = Single(Single(Read(Head + "channels:\n  c:\n    publish:\n      message:\n        payload: { schema: { type: string }, schemaFormat: application/vnd.apache.avro }\n").Channels).Messages).Payload!;

		payload.Format.Should().BeNull();
		payload.Schema["schema"].Should().NotBeNull();
	}

	[VerifyTest]
	public void AFormatOfATraitCoversThePayloadsReferences() =>
		Single(Single(Read(Head + "channels:\n  c:\n    publish:\n      message:\n        payload: { $ref: order.avsc }\n        traits:\n          - schemaFormat: application/vnd.apache.avro;version=1.9.0\n").Channels).Messages)
			.Payload!.Format.Should().Be("application/vnd.apache.avro;version=1.9.0");

	[VerifyTest]
	[Row("payload: { $ref: order.json }", "")]
	[Row("headers: { $ref: order.json }", "schemaFormat: application/vnd.apache.avro;version=1.9.0")]
	public void AReferenceToAFileOutsideSuchAPayloadIsAnError(string written, string format) =>
		Error(Head + $"channels:\n  c:\n    publish:\n      message:\n        {written}\n        {format}\n").Message.Should().StartWith("The $ref 'order.json' refers to the file 'order.json'");

	[VerifyTest]
	public void AParameterShowsItsSchemasTypeAndValues()
	{
		Describe(Level(AsyncApiCorpus.Source("drill-2.yaml"), "ferry/{line}/sailings > parameters").Rows).Should().Equal([
			"line chips north island type Line preview The line the ferry sails refers to Line"]);
		Describe(Level(Head + """
			channels:
			  a/{b}/{c}/{d}/{e}:
			    parameters:
			      b: { schema: { type: integer, enum: [1, 2] }, location: $message.payload#/b }
			      c: { description: No schema }
			      d: { schema: { type: object, properties: { id: { type: string } } } }
			      e: { schema: {} }

			""", "a/{b}/{c}/{d}/{e} > parameters").Rows).Should().Equal([
			"b chips 1 2 type integer preview $message.payload#/b",
			"c type string preview No schema",
			"d type object drills",
			"e type any"]);
	}

	[VerifyTest]
	public void AChannelMayBeAReference() =>
		Describe(Level(AsyncApiCorpus.Source("shop-2.yaml"), "shop.parcels.{parcelId}").Rows).Should().Equal([
			"followParcel chips receive type ParcelMoved preview Follow each parcel on the map drills",
			"messages chips ParcelMoved preview 1 message drills",
			"parameters chips parcelId preview 1 parameter drills"]);

	[VerifyTest]
	[Row("channels:\n  c: 4\n", "The channel 'c' is a mapping, such as of its address and messages.", 3, 6)]
	[Row("channels:\n  c:\n    publish: 4\n", "The publish operation of the channel 'c' is a mapping, such as of its message.", 4, 14)]
	[Row("channels:\n  c:\n    description: C\n    subscribe:\n", "The subscribe operation of the channel 'c' is a mapping, such as of its message.", 5, 15)]
	[Row("channels:\n  c:\n    publish:\n      message: M\n", "A message of the publish operation of the channel 'c' is a mapping, such as of its payload.", 5, 16)]
	[Row("channels:\n  c:\n    publish:\n      message:\n        oneOf: M\n", "The oneOf of the publish operation of the channel 'c' is a list of messages.", 6, 16)]
	[Row("channels:\n  c:\n    publish:\n      message:\n        oneOf: [{}, M]\n", "A message of the publish operation of the channel 'c' is a mapping, such as of its payload.", 6, 21)]
	[Row("channels:\n  c:\n    publish:\n      message:\n        $ref: '#/components/messages/M'\n", "The $ref '#/components/messages/M' points to nothing in the document.", 6, 15)]
	[Row("channels:\n  c:\n    parameters: [id]\n", "The parameters of the channel 'c' are a mapping of each name to its object.", 4, 17)]
	public void ADocumentOfTheWrongShapeIsAnErrorAtItsPlace(string body, string message, int line, int column)
	{
		var error = Error(Head + body);

		error.Message.Should().Be(message);
		(error.Line, error.Column).Should().Be((line, column));
	}

	/// <summary>A search of the free name from the start for each message would take minutes here.</summary>
	[VerifyTest]
	public void ManyMessagesWithoutANameAreReadInOnePass()
	{
		var source = Head + "channels:\n  c:\n    publish:\n      message:\n        oneOf: [\n" + string.Concat(Enumerable.Repeat("          " + string.Concat(Enumerable.Repeat("{},", 1_000)) + "\n", 100)) + "          {}]\n";

		Single(Read(source).Channels).Messages[^1].Name.Should().Be("message 100001");
	}

	private static AsyncApiModel Read(string source) =>
		((AsyncApiDocument)Mermaid.Default.Parse(source, new ParseOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } })).Model;

	private static LevelTree Tree(string source) => AsyncApiLevels.Build((AsyncApiDocument)Mermaid.Default.Parse(source));

	private static Level Level(string source, string focus)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(Tree(source), focus, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return trail.Level;
	}

	private static MermaidDiagnostic Error(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		return Single(diagnostics);
	}
}
