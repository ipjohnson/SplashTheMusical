using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Levels;
using static SplashTheMusical.Tests.OpenApi.OpenApiLevelsTests;

namespace SplashTheMusical.Tests.AsyncApi;

public class AsyncApiLevelsTests
{
	[VerifyTest]
	public void TheChannelsLevelShowsAddressesAndKeepsTheNamesAsKeys()
	{
		var root = Tree("shop.yaml").Root;

		root.Title.Should().Be("Channels");
		root.Note.Should().Be("Shop events 1.4.0");
		Describe(root.Rows).Should().Equal([
			"shop.orders.{region}.placed key orderPlaced pills {region} chips send receive preview 2 operations · 2 messages drills",
			"shop.parcels.{parcelId} key parcelMoved pills {parcelId} chips receive preview 1 operation · 1 message drills",
			"shop.stock.requests key stockRequests chips send preview 1 operation · 1 message drills",
			"stockAnswers key stockAnswers badges no address preview 1 message drills",
			"shop.prices.changed key priceChanged preview 1 message drills"]);
		root.Rows[0].Chips.Select(c => c.Tone).Should().Equal([LevelTone.Green, LevelTone.Blue]);
	}

	[VerifyTest]
	public void AChannelListsItsOperationsMessagesAndParameters()
	{
		var level = Focus("shop.yaml", "orderPlaced");

		level.Title.Should().Be("shop.orders.{region}.placed");
		level.Note.Should().Be("Every order a customer places");
		Describe(level.Rows).Should().Equal([
			"announceOrder chips send type 2 messages preview Tell the warehouse of a new order drills",
			"countOrders chips receive type OrderPlaced preview Count the orders of the day drills",
			"messages chips OrderPlaced OrderPlacedV1 preview 2 messages drills",
			"parameters chips region preview 1 parameter drills"]);
		Describe(Focus("shop.yaml", "orderPlaced > parameters").Rows).Should().Equal(["region chips north south west type string preview The region the order ships to"]);
		Describe(Focus("shop.yaml", "parcelMoved > parameters").Rows).Should().Equal(["parcelId type string preview The parcel · $message.payload#/id"]);
	}

	[VerifyTest]
	public void AChannelWithNoOperationOpensToItsMessages() =>
		Describe(Focus("shop.yaml", "priceChanged > messages").Rows).Should().Equal(["PriceChanged type Price preview A price changed drills"]);

	[VerifyTest]
	public void AnOperationListsItsMessagesAndItsReply()
	{
		var level = Focus("shop.yaml", "stockRequests > askStock");

		level.Title.Should().Be("send shop.stock.requests");
		level.CrumbText.Should().Be("askStock");
		level.Note.Should().Be("Ask the stock before the order is paid");
		Describe(level.Rows).Should().Equal([
			"StockQuestion type object preview Asks how many of an article are left drills",
			"reply type StockAnswer preview stockAnswers drills"]);
		Focus("shop.yaml", "stockRequests").Rows[0].Badges.Single().Text.Should().Be("reply");
		Describe(Focus("shop.yaml", "stockRequests > askStock > reply").Rows).Should().Equal([
			"StockAnswer type integer drills",
			"channel preview stockAnswers",
			"address preview $message.header#/replyTo"]);
	}

	[VerifyTest]
	public void AnOperationTakesTheSummaryOfItsTrait() =>
		Focus("shop.yaml", "parcelMoved > followParcel").Note.Should().Be("Follow each parcel on the map");

	[VerifyTest]
	public void AMessageListsItsPayloadHeadersContentTypeAndCorrelationId()
	{
		var level = Focus("shop.yaml", "orderPlaced > countOrders > OrderPlaced");

		level.Note.Should().Be("A customer placed an order");
		Describe(level.Rows).Should().Equal([
			"payload type Order preview An order of one customer refers to Order",
			"headers type object drills",
			"content type badges default preview application/json",
			"correlation id preview $message.header#/traceId"]);
		Describe(Focus("shop.yaml", "orderPlaced > messages > OrderPlacedV1").Rows).Should().Equal([
			"payload type object drills",
			"content type preview application/vnd.shop.v1+json"]);
		Describe(Focus("shop.yaml", "stockRequests > messages > StockQuestion").Rows)[3].Should().Be("correlation id preview $message.header#/correlationId · The id the answer repeats");
	}

	[VerifyTest]
	public void TheHeadersOfATraitJoinTheMessagesOwn()
	{
		var level = Focus("shop.yaml", "orderPlaced > countOrders > OrderPlaced > headers");

		level.Title.Should().Be("OrderPlaced.headers");
		Describe(level.Rows).Should().Equal([
			"traceId type string <uuid>",
			"source chips till site type string preview The till or the site"]);
	}

	[VerifyTest]
	public void APayloadOpensItsSchemaAndTheSchemasSwitchHasNoSides()
	{
		var level = Focus("shop.yaml", "orderPlaced > countOrders > OrderPlaced > payload");

		level.Filters.Select(f => f.Name).Should().Equal(["required", "all"]);
		Describe(level.Rows)[1].Should().Be("customer type Customer required refers to Customer");
		Focus("shop.yaml", "orderPlaced > countOrders > OrderPlaced > Order > lines > price").Title.Should().Be("Price");
	}

	[VerifyTest]
	[Row("LoanStarted", "payload type Avro preview application/vnd.apache.avro+json;version=1.9.0")]
	[Row("LoanEnded", "payload type Avro preview application/vnd.apache.avro+yaml;version=1.9.0")]
	[Row("LoanExtended", "payload type Avro preview application/vnd.apache.avro;version=1.9.0")]
	[Row("LoanLost", "payload type Protobuf preview application/vnd.google.protobuf;version=3")]
	[Row("LoanNoted", "payload type application/x.library-card-of-the-reading-room preview version=7")]
	[Row("LoanCounted", "payload type object drills")]
	[Row("LoanListed", "payload type Loan refers to Loan")]
	[Row("LoanTold", "payload type string")]
	[Row("LoanRung", "content type preview text/plain")]
	public void APayloadInAnotherFormatShowsItsNameAndOpensNothing(string message, string row) =>
		Describe(Focus("formats.yaml", $"loans > messages > {message}").Rows).Should().Equal([row]);

	[VerifyTest]
	public void ASchemaOfTheComponentsInItsOwnFormatOpensToItsFieldsAndADiscriminatorIsAName()
	{
		Describe(Focus("formats.yaml", "loans > messages > LoanListed > payload").Rows).Should().Equal(["item type Item required refers to Item"]);
		Describe(Focus("formats.yaml", "loans > messages > LoanListed > payload > item").Rows).Should().Equal([
			"or key Book badges kind: Book type Book refers to Book",
			"or key Film badges kind: Film type Film refers to Film",
			"kind badges discriminator type string"]);
	}

	[VerifyTest]
	public void ANameOfTheDocumentThatIsARowsOwnKeepsItsKey()
	{
		var tree = AsyncApiLevels.Build((AsyncApiDocument)Mermaid.Default.Parse("""
			asyncapi: 3.0.0
			channels:
			  c:
			    messages:
			      reply: { payload: { type: object } }
			operations:
			  messages:
			    action: send
			    channel: { $ref: '#/channels/c' }
			    reply: { channel: { $ref: '#/channels/c' } }

			"""));

		LevelTrail.Resolve(tree, "c", null).Level.Rows.Select(r => r.TrailKey).Should().Equal(["messages", "messages 2"]);
		LevelTrail.Resolve(tree, "c > messages", null).Level.Rows.Select(r => r.TrailKey).Should().Equal(["reply", "reply 2"]);
		LevelTrail.Resolve(tree, "c > messages > reply 2", null).Level.Title.Should().Be("Reply");
	}

	[VerifyTest]
	public void TwoListedMessagesOfOneNameHaveKeysOfTheirOwn()
	{
		var tree = AsyncApiLevels.Build((AsyncApiDocument)Mermaid.Default.Parse("""
			asyncapi: 3.0.0
			channels:
			  c: { messages: { M: { summary: Of the channel } } }
			operations:
			  o:
			    action: send
			    channel: { $ref: '#/channels/c' }
			    messages:
			      - $ref: '#/channels/c/messages/M'
			      - $ref: '#/components/messages/M'
			      - payload: { type: string }
			components:
			  messages: { M: { summary: Of the components } }

			"""));

		Describe(LevelTrail.Resolve(tree, "c > o", null).Level.Rows).Should().Equal([
			"M preview Of the channel drills", "M 2 preview Of the components drills", "message type string drills"]);
	}

	[VerifyTest]
	public void ADocumentWithNoChannelsHasAnEmptyLevel() =>
		AsyncApiLevels.Build((AsyncApiDocument)Mermaid.Default.Parse("asyncapi: 3.0.0\n")).Root.Rows.Should().BeEmpty();

	[VerifyTest]
	public void TheJsonTwinGivesTheSameLevels()
	{
		var yaml = new List<string>();
		var json = new List<string>();
		Walk(LevelTrail.Top(Tree("shop.yaml")), 6, yaml);
		Walk(LevelTrail.Top(Tree("shop.json")), 6, json);

		json.Should().Equal(yaml);
	}

	[VerifyTest]
	public void EveryTrailReadsBackFromItsFocus()
	{
		var problems = new List<string>();
		foreach (var name in AsyncApiCorpus.Cases().Where(n => n != "long-lists.yaml"))
		{
			CheckFocus(LevelTrail.Top(Tree(name)), 7, problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static LevelTree Tree(string name) => AsyncApiLevels.Build((AsyncApiDocument)Mermaid.Default.Parse(AsyncApiCorpus.Source(name)));

	private static Level Focus(string name, string focus)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(Tree(name), focus, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return trail.Level;
	}
}
