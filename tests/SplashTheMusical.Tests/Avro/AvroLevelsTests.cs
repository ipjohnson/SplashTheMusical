using SplashTheMusical.Tests.Levels;
using static SplashTheMusical.Tests.Avro.AvroCorpus;

namespace SplashTheMusical.Tests.Avro;

/// <summary>The rows of the levels of the cases of <c>corpus/avro</c>, and of small schemas for what no case has.</summary>
public class AvroLevelsTests
{
	[VerifyTest]
	public void ARecordListsItsFields()
	{
		var tree = Tree(Source("order.avsc"));

		(tree.Root.Title, tree.Root.CrumbText, tree.Root.Note).Should().Be(("shop.orders.Order", "Order", "An order of the shop · alias: Purchase"));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"id type string <uuid> preview The number on the receipt",
			"placedAt badges order: descending type long <timestamp-millis>",
			"customer type shop.people.Customer refers to shop.people.Customer",
			"lines type Line[] refers to shop.orders.Line",
			"status chips OPEN PAID SENT CLOSED type Status preview = \"OPEN\" refers to shop.orders.Status",
			"payment type string | Card | Voucher preview = null · A note, a card or a voucher nullable drills",
			"labels badges order: ignore type map<string> preview = {}",
			"previous chips OPEN PAID SENT CLOSED badges aliases: before, old type Status preview = null nullable refers to shop.orders.Status",
			"checksum type Checksum preview 32 bytes refers to shop.orders.Checksum",
			"giftTo type shop.people.Customer preview = null nullable refers to shop.people.Customer"]);
	}

	[VerifyTest]
	public void AFieldOfANamedTypeOpensItByItsNameAndNamespace()
	{
		var tree = Tree(Source("order.avsc"));

		Rows(tree, "customer").Should().Equal(["name type string", "email badges alias: mail type string preview = null · Where the receipt goes nullable"]);
		ReferenceEquals(Trail(tree, "giftTo").Level, Trail(tree, "customer").Level).Should().BeTrue();
		ReferenceEquals(Trail(tree, "shop.people.Customer").Level, Trail(tree, "customer").Level).Should().BeTrue();
		Rows(tree, "lines").Should().Equal([
			"product type string",
			"quantity type int preview = 1",
			"price type bytes <decimal(10, 2)>",
			"order type Order preview = null nullable refers to shop.orders.Order"]);
		Rows(tree, "status").Should().Equal(["OPEN badges default", "PAID", "SENT", "CLOSED"]);
		Rows(tree, "checksum").Should().Equal(["size preview 32 bytes"]);
	}

	[VerifyTest]
	public void AUnionListsItsMembers()
	{
		var tree = Tree(Source("order.avsc"));

		var payment = Trail(tree, "payment");
		(payment.Level.Title, payment.Level.CrumbText).Should().Be(("Order.payment", "payment"));
		LevelRowText.Describe(payment.Level.Rows).Should().Equal([
			"null key null",
			"string key string",
			"Card key Card type record preview A card, by its last digits refers to shop.orders.Card",
			"Voucher key Voucher type fixed preview 16 bytes refers to shop.orders.Voucher"]);
		Rows(tree, "payment > Card").Should().Equal(["digits type string"]);
	}

	[VerifyTest]
	public void ARecordThatNamesItselfOrTheOneAroundItGoesBackUp()
	{
		var tree = Tree(Source("category.avsc"));
		var shelf = Trail(tree, "shelf");

		LevelRowText.Describe(shelf.Level.Rows).Should().Equal([
			"number type int",
			"category type Category refers to Category",
			"next type Shelf preview = null nullable refers to Shelf"]);
		shelf.DepthOf(shelf.Level.Rows[1]).Should().Be(0);
		shelf.DepthOf(shelf.Level.Rows[2]).Should().Be(1);
		var top = shelf.Up(0);
		top.DepthOf(top.Level.Rows[1]).Should().Be(0);
		top.DepthOf(top.Level.Rows[2]).Should().Be(0);
	}

	[VerifyTest]
	public void ANameIsLookedUpInTheNamespaceAroundIt()
	{
		var tree = Tree(Source("names.avsc"));

		tree.Root.Title.Should().Be("library.Loan");
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"book type Book refers to library.Book",
			"returnTo type library.rooms.Place refers to library.rooms.Place",
			"kind chips NOVEL ATLAS type Kind refers to library.Kind",
			"room chips OPEN CLOSED type library.rooms.Kind refers to library.rooms.Kind",
			"stamp type Stamp preview 1 byte refers to Stamp",
			"second type Book refers to library.Book"]);
		Rows(tree, "book > shelf").Should().Equal(["floor type int", "kind chips OPEN CLOSED type Kind refers to library.rooms.Kind"]);
	}

	[VerifyTest]
	public void TheRootMayBeAUnionAListAnEnumAMapAFixedTypeOrAPrimitive()
	{
		var events = Tree(Source("events.avsc"));
		events.Root.Title.Should().Be("union");
		LevelRowText.Describe(events.Root.Rows).Should().Equal([
			"shop.events.OrderPlaced key shop.events.OrderPlaced type record preview Sent when a customer pays refers to shop.events.OrderPlaced",
			"shop.events.OrderCancelled key shop.events.OrderCancelled type record refers to shop.events.OrderCancelled",
			"Heartbeat key Heartbeat chips ALIVE type enum refers to Heartbeat",
			"shop.events.OrderPlaced[] key array refers to shop.events.OrderPlaced",
			"map<int | string> key map drills",
			"long <timestamp-micros> key long",
			"null key null"]);
		Rows(events, "map").Should().Equal(["int key int", "string key string"]);
		Rows(events, "shop.events.OrderCancelled > refund").Should().Equal(["amount type long", "currency type string preview = \"EUR\""]);

		LevelRowText.Describe(Tree(Source("list.avsc")).Root.Rows).Should().Equal(["items type garden.Reading nullable refers to garden.Reading"]);
		var country = Tree(Source("country.avsc")).Root;
		(country.Title, country.Note, country.Rows.Count).Should().Be(("shop.Country", "Where the shop sends orders · aliases: Land, shop.old.Country", 14));
		LevelRowText.Describe(Tree("avro\n{\"type\": \"map\", \"values\": \"long\"}").Root.Rows).Should().Equal(["values type long"]);
		LevelRowText.Describe(Tree("avro\n\"string\"").Root.Rows).Should().Equal(["value type string"]);
		LevelRowText.Describe(Tree("avro\n{\"type\": \"fixed\", \"name\": \"Span\", \"size\": 12, \"logicalType\": \"duration\"}").Root.Rows)
			.Should().Equal(["size preview 12 bytes", "logical type preview duration"]);
	}

	[VerifyTest]
	[Row("{\"type\": \"array\", \"items\": [\"null\", \"int\"]}", "f type (null | int)[]")]
	[Row("{\"type\": \"array\", \"items\": {\"type\": \"map\", \"values\": \"int\"}}", "f type map<int>[]")]
	[Row("[\"null\", {\"type\": \"array\", \"items\": \"int\"}]", "f type int[] nullable")]
	[Row("[\"int\"]", "f type int drills")]
	[Row("[\"null\"]", "f type union nullable drills")]
	[Row("[]", "f type union drills")]
	[Row("{\"type\": \"bytes\", \"logicalType\": \"decimal\", \"precision\": 4}", "f type bytes <decimal(4, 0)>")]
	[Row("{\"type\": \"bytes\", \"logicalType\": \"decimal\", \"precision\": 2, \"scale\": 4}", "f type bytes")]
	[Row("{\"type\": \"bytes\", \"logicalType\": \"decimal\"}", "f type bytes")]
	[Row("{\"type\": \"string\", \"logicalType\": \"house-number\"}", "f type string <house-number>")]
	public void ATypeReadsAs(string type, string row) =>
		LevelRowText.Describe(Tree($"avro\n{{\"type\": \"record\", \"name\": \"R\", \"fields\": [{{\"name\": \"f\", \"type\": {type}}}]}}").Root.Rows).Should().Equal([row]);

	[VerifyTest]
	public void ADefaultIsOnOneLineAsTheSchemaWritesIt()
	{
		var rows = LevelRowText.Describe(Tree(Source("long-rows.avsc")).Root.Rows);

		rows[3].Should().Contain("preview = { \"reminders\": [1, 7], \"language\": [\"en\"] }");
		rows[9].Should().Contain("preview = -9223372036854775808");
		var long_ = Tree("avro\n{\"type\": \"record\", \"name\": \"R\", \"fields\": [{\"name\": \"f\", \"type\": \"string\", \"default\": \"" + new string('a', 500) + "\"}]}").Root.Rows[0].Preview;
		long_.Should().Be("= \"" + new string('a', 119) + "…");
	}
}
