using SplashTheMusical.Diagrams.AsyncApi;

namespace SplashTheMusical.Tests.AsyncApi;

public class AsyncApiReaderTests
{
	private const string Head = "asyncapi: 3.0.0\n";

	private const string Orders = Head + "channels:\n  orders:\n    address: shop.orders\n    messages:\n      Placed: {}\n      Paid: {}\n";

	[VerifyTest]
	public void TheDocumentKeepsItsTextVersionAndInfo()
	{
		const string Text = Head + "info:\n  title: Shop\n  version: 1.2.0\n";
		var document = Read("---\ntitle: Drawn\n---\n" + Text);

		document.Text.Should().Be(Text);
		document.Version.Should().Be("3.0.0");
		document.ApiTitle.Should().Be("Shop");
		document.ApiVersion.Should().Be("1.2.0");
		document.Title.Should().Be("Drawn");
	}

	[VerifyTest]
	[Row("3.0", "3.0")]
	[Row("3.1", "3.1")]
	[Row("3.2.0-next", "3.2.0-next")]
	[Row("2", "2.0")]
	[Row("2.0", "2.0")]
	[Row("2.0.0", "2.0.0")]
	[Row("2.6", "2.6")]
	[Row("'2.6.0'", "2.6.0")]
	public void AnyMinorVersionOf2And3IsRead(string written, string version) => Read($"asyncapi: {written}\n").Version.Should().Be(version);

	[VerifyTest]
	[Row("1.2.0", "1.2.0")]
	[Row("20.0.0", "20.0.0")]
	[Row("30.0.0", "30.0.0")]
	[Row("~", "of no version")]
	public void AnotherVersionIsAnErrorAtItsValue(string written, string named)
	{
		var error = Error($"asyncapi: {written}\nchannels: 4\n");

		error.Message.Should().Be($"STM reads AsyncAPI 2.x and 3.x, and this document is asyncapi {named}.");
		(error.Line, error.Column).Should().Be((1, 11));
	}

	[VerifyTest]
	[Row("events.yaml#/channels/orders", "events.yaml")]
	[Row("./Order.json", "./Order.json")]
	public void AReferenceToAnotherFileIsAnErrorThatNamesIt(string reference, string file)
	{
		var error = Error(Head + $"channels:\n  orders:\n    messages:\n      Placed:\n        $ref: '{reference}'\n");

		error.Message.Should().Be($"The $ref '{reference}' refers to the file '{file}', and STM resolves a $ref only within the document.");
		(error.Line, error.Column).Should().Be((6, 15));
	}

	[VerifyTest]
	public void AReferenceInASchemaOfAnotherFormatIsNotRead() =>
		Read(Head + "channels:\n  orders:\n    messages:\n      Placed:\n        payload:\n          schemaFormat: application/vnd.apache.avro;version=1.9.0\n          schema:\n            $ref: order.avsc\n")
			.Model.Channels[0].Messages[0].Payload!.Format.Should().Be("application/vnd.apache.avro;version=1.9.0");

	[VerifyTest]
	public void AReferenceInASchemaOfJsonSchemaIsChecked() =>
		Error(Head + "channels:\n  orders:\n    messages:\n      Placed:\n        payload:\n          schemaFormat: application/schema+json;version=draft-07\n          schema:\n            $ref: order.json\n")
			.Message.Should().StartWith("The $ref 'order.json' refers to the file 'order.json'");

	[VerifyTest]
	[Row("asyncapi: 3.0.0\nchannels: [a]\n", "The channels of an AsyncAPI document are a mapping of each name to its object.", 2, 11)]
	[Row("asyncapi: 3.0.0\nchannels:\n  orders: 4\n", "The channel 'orders' is a mapping, such as of its address and messages.", 3, 11)]
	[Row("asyncapi: 3.0.0\nchannels:\n  orders:\n    messages: Placed\n", "The messages of the channel 'orders' are a mapping of each name to its object.", 4, 15)]
	[Row("asyncapi: 3.0.0\nchannels:\n  orders:\n    messages:\n      Placed: x\n", "The message 'Placed' of the channel 'orders' is a mapping, such as of its payload.", 5, 15)]
	[Row("asyncapi: 3.0.0\nchannels:\n  orders:\n    parameters:\n      id: x\n", "The parameter 'id' of the channel 'orders' is a mapping, such as of its description.", 5, 11)]
	[Row("asyncapi: 3.0.0\noperations: 1\n", "The operations of an AsyncAPI document are a mapping of each name to its object.", 2, 13)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch: x\n", "The operation 'watch' is a mapping, such as of its action and channel.", 3, 10)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch:\n    action: publish\n", "The action of the operation 'watch' is send or receive.", 4, 13)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch:\n    title: Watch\n", "The action of the operation 'watch' is send or receive.", 4, 5)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch:\n    action: send\n", "The channel of the operation 'watch' is a $ref to one of the document's channels, such as '#/channels/orders'.", 4, 5)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch:\n    action: send\n    channel: orders\n", "The channel of the operation 'watch' is a $ref to one of the document's channels, such as '#/channels/orders'.", 5, 14)]
	[Row("asyncapi: 3.0.0\noperations:\n  watch:\n    action: send\n    channel:\n      $ref: '#/channels/orders'\n", "The $ref '#/channels/orders' points to nothing in the document.", 6, 13)]
	[Row("asyncapi: 3.0.0\n---\nasyncapi: 3.0.0\n", "An AsyncAPI document is one YAML document, and this text holds 2.", 3, 1)]
	[Row("{\"asyncapi\": \"3.0.0\",\n  \"channels\": {,}}", "Expected a string key.", 2, 16)]
	public void ADocumentOfTheWrongShapeIsAnErrorAtItsPlace(string source, string message, int line, int column)
	{
		var error = Error(source);

		error.Message.Should().Be(message);
		(error.Line, error.Column).Should().Be((line, column));
	}

	[VerifyTest]
	public void TheChannelOfAReplyIsCheckedToo() =>
		Error(Orders + "operations:\n  ask:\n    action: send\n    channel: { $ref: '#/channels/orders' }\n    reply:\n      channel: { $ref: '#/info' }\ninfo: {}\n")
			.Message.Should().StartWith("The channel of the reply of the operation 'ask' is a $ref to one of the document's channels");

	[VerifyTest]
	public void AnOperationWithoutMessagesHasItsChannelsAndAnEmptyListIsNone()
	{
		var operations = Read(Orders + """
			operations:
			  all: { action: send, channel: { $ref: '#/channels/orders' } }
			  none: { action: send, channel: { $ref: '#/channels/orders' }, messages: [] }
			  one:
			    action: receive
			    channel: { $ref: '#/channels/orders' }
			    messages: [{ $ref: '#/channels/orders/messages/Paid' }]

			""").Model.Channels[0].Operations;

		operations.Select(o => $"{o.Name} {o.Action} {string.Join(',', o.Messages.Select(m => m.Name))}").Should().Equal(["all send Placed,Paid", "none send ", "one receive Paid"]);
	}

	[VerifyTest]
	public void APointerPassesThroughAChannelThatIsAReference()
	{
		var channel = Read(Head + """
			channels:
			  orders:
			    $ref: '#/components/channels/orders'
			operations:
			  watch:
			    action: receive
			    channel: { $ref: '#/channels/orders' }
			    messages: [{ $ref: '#/channels/orders/messages/Placed' }]
			  announce:
			    action: send
			    channel: { $ref: '#/components/channels/orders' }
			components:
			  channels:
			    orders:
			      address: shop.orders
			      messages:
			        Placed: { summary: An order }

			""").Model.Channels.Single();

		channel.Address.Should().Be("shop.orders");
		channel.Operations.Select(o => o.Name).Should().Equal(["watch", "announce"]);
		channel.Operations[0].Messages.Single().Value.Summary().Should().Be("An order");
	}

	[VerifyTest]
	public void AReferenceThroughItselfAndAForkOfThemEnd()
	{
		Error(Head + "channels:\n  a:\n    $ref: '#/channels/a/b'\n").Message.Should().Be("The $ref '#/channels/a/b' points to nothing in the document.");

		// Each link passes through the next one twice, which would double the work at every link without a shared limit.
		var links = string.Concat(Enumerable.Range(0, 60).Select(i => $"  l{i}:\n    $ref: '#/x-links/l{i + 1}/q/q'\n"));
		Mermaid.Default.TryParse(Head + "x-links:\n" + links + "  l60: {}\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Count.Should().Be(60);
	}

	[VerifyTest]
	public void TraitsMergeInTheirOrderUnderTheObject()
	{
		var message = Read(Head + """
			channels:
			  orders:
			    messages:
			      Placed:
			        title: Own
			        headers:
			          type: object
			          properties:
			            a: { type: string }
			        traits:
			          - title: First
			            summary: First
			            contentType: text/plain
			            description: Dropped by the next
			            headers:
			              type: object
			              properties:
			                a: { type: integer, description: Of the trait }
			                b: { type: integer }
			          - $ref: '#/components/messageTraits/second'
			components:
			  messageTraits:
			    second:
			      summary: Second
			      description: ~

			""").Model.Channels[0].Messages[0].Value;

		message.Get("title")!.String.Should().Be("Own");
		message.Get("summary")!.String.Should().Be("Second");
		message.Get("contentType")!.String.Should().Be("text/plain");
		message.Get("description").Should().BeNull();
		message.Get("correlationId").Should().BeNull();
		var fields = message.Get("headers")!["properties"]!;
		fields.Entries.Keys.Should().Equal(["a", "b"]);
		fields["a"]!["type"]!.String.Should().Be("string");
		fields["a"]!["description"]!.String.Should().Be("Of the trait");
	}

	[VerifyTest]
	public void ATraitThatIsAReferenceDoesNotReplaceTheObjectsOwnHeaders()
	{
		var headers = Read(Head + """
			channels:
			  orders:
			    messages:
			      Placed:
			        headers:
			          properties:
			            own: { type: string }
			        traits:
			          - headers: { $ref: '#/components/schemas/Trace' }
			components:
			  schemas:
			    Trace:
			      type: object
			      properties:
			        trace: { type: string }

			""").Model.Channels[0].Messages[0].Value.Get("headers")!;

		headers["$ref"].Should().BeNull();
		headers["properties"]!.Entries.Keys.Should().Equal(["trace", "own"]);
	}

	[VerifyTest]
	[Row("application/vnd.apache.avro+json;version=1.9.0", "Avro")]
	[Row("application/vnd.google.protobuf;version=3", "Protobuf")]
	[Row("application/raml+yaml;version=1.0", "RAML")]
	[Row("Application/X-Own+Cbor ; v=2", "application/x-own+cbor")]
	public void AFormatHasANameOrItsMediaType(string format, string name) => AsyncApiSchema.NameOf(format).Should().Be(name);

	[VerifyTest]
	public void ASourceOverTheLimitsIsRefused()
	{
		Throws<MermaidResourceLimitException>(() => Parse(ResourceLimits.Default with { MaxInputLength = 20 })).LimitName.Should().Be("MaxInputLength");
		Throws<MermaidResourceLimitException>(() => Parse(ResourceLimits.Default with { MaxRecursionDepth = 2 })).LimitName.Should().Be("MaxRecursionDepth");

		static MermaidDocument Parse(ResourceLimits limits) => Mermaid.Default.Parse(Orders, new ParseOptions { Limits = limits });
	}

	[VerifyTest]
	public void TheWriterPutsFrontMatterBeforeADocumentThatStartsWithTheMarker()
	{
		var document = Mermaid.Default.Parse("---\n# no title\n---\n---\n" + Orders);

		Mermaid.Default.Write(document).Should().Be("---\n{}\n---\n---\n" + Orders);
	}

	private static AsyncApiDocument Read(string source) => (AsyncApiDocument)Mermaid.Default.Parse(source);

	private static MermaidDiagnostic Error(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		return Single(diagnostics);
	}
}
