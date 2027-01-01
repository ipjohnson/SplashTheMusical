using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;
using static SplashTheMusical.Tests.GraphQL.GraphQLCorpus;

namespace SplashTheMusical.Tests.GraphQL;

/// <summary>The rows of the levels of the cases of <c>corpus/graphql</c>, and of small schemas for what no case has.</summary>
public class GraphQLLevelsTests
{
	[VerifyTest]
	public void TheTopLevelListsTheOperationsAndThenTheTypesByKind()
	{
		var tree = Tree(Source("shop.graphql"));

		(tree.Root.Title, tree.Root.Note).Should().Be(("Schema", "The shop's API."));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"Query type query preview 6 fields · What the shop can be asked refers to Query",
			"Mutation type mutation preview 2 fields refers to Mutation",
			"Subscription type subscription preview 1 field refers to Subscription",
			"Order type type preview 8 fields · An order of the shop refers to Order",
			"OrderLine type type preview 3 fields refers to OrderLine",
			"Customer type type preview 4 fields · Someone who buys refers to Customer",
			"Product type type preview 3 fields refers to Product",
			"Money type type preview 2 fields refers to Money",
			"Node type interface preview 1 field · Anything with an id refers to Node",
			"SearchResult type union preview 3 types refers to SearchResult",
			"OrderInput type input preview 3 fields · What to place an order with refers to OrderInput",
			"OrderLineInput type input preview 2 fields refers to OrderLineInput",
			"OrderFilter type input preview 3 fields refers to OrderFilter",
			"OrderStatus type enum preview 4 values · How far an order is refers to OrderStatus",
			"Currency type enum preview 3 values refers to Currency",
			"DateTime type scalar preview A moment, as RFC 3339 writes it refers to DateTime"]);
	}

	[VerifyTest]
	public void AFieldWithArgumentsOpensThemAndTheTypeItReturns()
	{
		var tree = Tree(Source("shop.graphql"));

		var order = Trail(tree, "Query > order");
		(order.Level.Title, order.Level.CrumbText, order.Level.Note).Should().Be(("Query.order", "order", "One order, by the number on its receipt"));
		LevelRowText.Describe(order.Level.Rows).Should().Equal(["id type ID!", "returns type Order refers to Order"]);
		Trail(tree, "Query > order > returns").Level.Title.Should().Be("Order");
		Trail(tree, "Query > order > Order").Level.Title.Should().Be("Order");
		Rows(tree, "Query > orders").Should().Equal([
			"first type Int preview = 10",
			"after type String",
			"status chips OPEN PAID SENT LOST type OrderStatus preview = OPEN refers to OrderStatus",
			"filter type OrderFilter refers to OrderFilter",
			"returns type [Order!]! refers to Order"]);
	}

	[VerifyTest]
	public void ATypeListsItsFieldsAndAFieldWithoutArgumentsOpensItsType()
	{
		var tree = Tree(Source("shop.graphql"));

		Rows(tree, "Order").Should().Equal([
			"id type ID! preview The number on the receipt",
			"placedAt type DateTime! refers to DateTime",
			"customer type Customer! refers to Customer",
			"lines type [OrderLine!]! refers to OrderLine",
			"status chips OPEN PAID SENT LOST type OrderStatus! refers to OrderStatus",
			"total chips currency type Money! drills",
			"note type String preview Deprecated: No longer supported deprecated",
			"reference type String preview Deprecated: Use id, which never changes deprecated",
			"implements Node type interface preview 1 field · Anything with an id refers to Node"]);
		Trail(tree, "Order > customer").Level.Title.Should().Be("Customer");
		Rows(tree, "Mutation").Should().Equal([
			"placeOrder chips input type Order! drills",
			"cancelOrder chips id reason type Order preview Deprecated: Use closeOrder · Takes an order back, unless it was sent deprecated drills"]);
		Trail(tree, "Mutation > cancelOrder").Level.Note.Should().Be("Deprecated: Use closeOrder · Takes an order back, unless it was sent");
	}

	[VerifyTest]
	public void EachOtherKindListsWhatItHolds()
	{
		var tree = Tree(Source("shop.graphql"));

		Rows(tree, "Node").Should().Equal([
			"id type ID!",
			"implemented by Order type type preview 8 fields · An order of the shop refers to Order",
			"implemented by Customer type type preview 4 fields · Someone who buys refers to Customer",
			"implemented by Product type type preview 3 fields refers to Product"]);
		Rows(tree, "SearchResult").Should().Equal([
			"Order type type preview 8 fields · An order of the shop refers to Order",
			"Customer type type preview 4 fields · Someone who buys refers to Customer",
			"Product type type preview 3 fields refers to Product"]);
		Rows(tree, "OrderStatus").Should().Equal(["OPEN preview Not paid yet", "PAID", "SENT", "LOST preview Deprecated: Use SENT deprecated"]);
		Rows(tree, "OrderFilter").Should().Equal([
			"status chips OPEN PAID SENT LOST type [OrderStatus!] preview = [OPEN, PAID] refers to OrderStatus",
			"and type [OrderFilter!] preview Each of these holds too refers to OrderFilter",
			"not type OrderFilter refers to OrderFilter"]);
		Rows(tree, "DateTime").Should().Equal(["@specifiedBy preview url: \"https://www.rfc-editor.org/rfc/rfc3339\""]);
	}

	[VerifyTest]
	public void TheSchemaNamesTheOperationsAndEachExtensionIsMerged()
	{
		var tree = Tree(Source("library.graphql"));

		tree.Root.Note.Should().Be("@link(url: \"https://library.example/rules/v1\") @audited");
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"Catalogue type query preview 1 field · Everything on the shelves refers to Catalogue",
			"Desk type mutation preview 1 field refers to Desk",
			"Book type type preview 4 fields · A book of the library refers to Book",
			"Map type type preview 2 fields refers to Map",
			"Shelf type type preview 2 fields refers to Shelf",
			"Loan type type preview 3 fields refers to Loan",
			"Query type type preview 1 field · The name of an ordinary type here, because the schema names no such operation refers to Query",
			"Lendable type interface preview 1 field refers to Lendable",
			"Shelved type interface preview 2 fields refers to Shelved",
			"Item type union preview 2 types refers to Item",
			"LoanInput type input preview 2 fields refers to LoanInput",
			"Room type enum preview 3 values refers to Room",
			"Level type enum preview 2 values refers to Level",
			"Day type scalar refers to Day",
			"Anything type scalar",
			"@audited type directive preview 2 arguments · Writes each use to the log refers to @audited",
			"@link type directive preview 1 argument refers to @link",
			"@key type directive preview 1 argument refers to @key"]);
		Trail(tree, "Book").Level.Note.Should().Be("A book of the library · @key(fields: \"isbn\")");
		Rows(tree, "Book").Should().Equal([
			"isbn type String!",
			"title type String!",
			"loans chips returns type [Loan!]! drills",
			"shelf type Shelf! refers to Shelf",
			"implements Lendable type interface preview 1 field refers to Lendable",
			"implements Shelved type interface preview 2 fields refers to Shelved"]);
		Rows(tree, "Shelved").Should().Equal([
			"title type String!",
			"shelf type Shelf! refers to Shelf",
			"implements Lendable type interface preview 1 field refers to Lendable",
			"implemented by Book type type preview 4 fields · A book of the library refers to Book",
			"implemented by Map type type preview 2 fields refers to Map"]);
		Rows(tree, "Item").Should().HaveCount(2);
		Rows(tree, "Room").Should().Equal(["ATTIC", "CELLAR", "HALL preview Where the maps are"]);
		Trail(tree, "LoanInput").Level.Note.Should().Be("@oneOf");
		Rows(tree, "LoanInput").Should().Equal(["isbn type String", "shelf type Int"]);
		Rows(tree, "Day").Should().Equal(["@specifiedBy preview url: \"https://library.example/day\""]);
		Trail(tree, "@audited").Level.Note.Should().Be("repeatable · Writes each use to the log");
		Rows(tree, "@audited").Should().Equal([
			"by type [String!] preview = [\"desk\"] · Whom to tell",
			"level chips LOW HIGH type Level preview = LOW refers to Level",
			"on SCHEMA",
			"on OBJECT",
			"on FIELD_DEFINITION",
			"on ENUM"]);
	}

	[VerifyTest]
	public void AnArgumentNamedReturnsKeepsItsNameAndTheReturnTypeGetsAKeyOfItsOwn()
	{
		var tree = Tree("graphql\ntype Query { loans(returns: Filter): Loan }\ninput Filter { a: Int }\ntype Loan { b: Int }");

		Rows(tree, "Query > loans").Should().Equal(["returns type Filter refers to Filter", "returns key returns Loan type Loan refers to Loan"]);
		var loans = Trail(tree, "Query > loans");
		loans.Level.Rows.Select(r => Trail(tree, loans.FocusThrough(r)).Level.Title).Should().Equal(["Filter", "Loan"]);
	}

	[VerifyTest]
	public void TypesThatNameEachOtherNeverDeepenTheTrail()
	{
		var tree = Tree(Source("shop.graphql"));
		var trail = Trail(tree, "Query > order > returns > customer > orders");

		trail.Crumbs().Should().Equal(["Schema", "Query", "order", "Order", "Customer", "orders"]);
		trail.DepthOf(trail.Level.Rows[^1]).Should().Be(3);
		var line = Trail(tree, "Order > lines");
		line.DepthOf(line.Level.Rows[2]).Should().Be(1);
	}

	/// <summary>
	/// Every way a viewer can walk down two types that name each other, one through a field with arguments, ends. A type
	/// is on a trail once, and the level of a field's arguments stands once after its type.
	/// </summary>
	[VerifyTest]
	public void EveryWalkOfAViewerEndsWithEachTypeOnceOnItsTrail()
	{
		var tree = Tree("graphql\ntype Query { a(x: I): A }\ntype A { b: B bs(first: Int): [B] a: A }\ntype B implements N { a: A as(x: I): [A!] n: N u: U }\ninterface N { b(x: I): B }\nunion U = A | B\ninput I { i: I }");
		var deepest = 0;

		Walk(LevelTrail.Top(tree));

		deepest.Should().Be(8, "the longest trail has Query, A, B, N and the input, and the arguments of three fields");
		void Walk(LevelTrail trail)
		{
			deepest = Math.Max(deepest, trail.Depth);
			var types = Enumerable.Range(0, trail.Depth).Select(d => trail.RowAt(d).Reference).OfType<string>().ToList();
			types.Should().HaveCount(types.Distinct().Count());
			foreach (var row in trail.Level.Rows)
			{
				if (trail.DepthOf(row) < 0 && trail.Drill(row) is { } down)
				{
					Walk(down);
				}
			}
		}
	}

	[VerifyTest]
	public void ANameWithNoDefinitionIsAWarningAndABadgeOnEachOfItsRows()
	{
		var tree = Tree(
			Source("split.graphql"),
			"3:13: warning: The type 'Query' is extended and not defined in this source, so only what it is extended with is drawn.",
			"4:28: warning: The type 'Kitchen' is not defined in this source, so a row of it opens nothing.",
			"5:9: warning: The type 'Cook' is not defined in this source, so a row of it opens nothing.",
			"8:24: warning: The type 'Dish' is not defined in this source, so a row of it opens nothing.",
			"11:15: warning: The type 'Unit' is not defined in this source, so a row of it opens nothing.",
			"14:25: warning: The type 'Drink' is not defined in this source, so a row of it opens nothing.");

		Rows(tree, "Query").Should().Equal(["recipe chips id kitchen type Recipe drills", "cook badges not defined type Cook"]);
		Rows(tree, "Query > recipe").Should().Equal(["id type ID!", "kitchen badges not defined type Kitchen", "returns type Recipe refers to Recipe"]);
		Rows(tree, "Recipe").Should().Equal([
			"title type String!",
			"cook badges not defined type Cook!",
			"steps chips unit type [Step!]! drills",
			"implements Dish badges not defined"]);
		Rows(tree, "Course").Should().Equal(["Recipe type type preview 3 fields refers to Recipe", "Drink badges not defined"]);
	}

	[VerifyTest]
	public void AFieldWithArgumentsAndAnOperationMayReturnATypeWithNoDefinition()
	{
		var tree = Tree(
			"graphql\nschema { query: Q mutation: M }\ntype Q { a(b: Int): Far }",
			"2:29: warning: The type 'M' is not defined in this source, so a row of it opens nothing.",
			"3:21: warning: The type 'Far' is not defined in this source, so a row of it opens nothing.");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["Q type query preview 1 field refers to Q", "M badges not defined type mutation"]);
		Rows(tree, "Q").Should().Equal(["a chips b badges not defined type Far drills"]);
		Rows(tree, "Q > a").Should().Equal(["b type Int", "returns badges not defined type Far"]);
	}

	[VerifyTest]
	[Row("type Query { a: __Type b: Boolean c: Float }\nextend scalar ID @a", "Query|ID")]
	[Row("extend schema @link(url: \"a\")\ntype Query { a: Int }\ntype Mutation { a: Int }", "Query|Mutation")]
	[Row("extend schema { query: Mutation }\ntype Query { a: Int }\ntype Mutation { a: Int }", "Mutation|Mutation|Query")]
	[Row("schema { mutation: A query: A }\ntype A { a: Int }", "A|A")]
	[Row("directive @Query on OBJECT\ntype Query { a: Int }\nscalar Mutation", "Query|Mutation|@Query")]
	[Row("# nothing\nscalar A", "A")]
	public void TheRowsOfTheTopLevelAre(string schema, string names) =>
		Tree("graphql\n" + schema).Root.Rows.Select(r => r.Name).Should().Equal(names.Split('|'));

	[VerifyTest]
	public void WhatIsThereTwiceIsAWarningAndDrawnOnce()
	{
		var tree = Tree(
			"graphql\n"
				+ "type A implements N & N { a(x: Int, x: ID): Int a: ID }\n"
				+ "type A { z: Int }\n"
				+ "extend enum A { B }\n"
				+ "extend type A { a: Int b: Int }\n"
				+ "interface N { a: Int }\n"
				+ "union U = A | A\n"
				+ "enum E { B B }\n"
				+ "directive @d(x: Int x: ID) on ENUM\n"
				+ "directive @d on ENUM\n"
				+ "schema { query: A query: N }\n"
				+ "schema { query: N }",
			"2:23: warning: The interface 'N' of 'A' is already there, so this one is not drawn.",
			"2:37: warning: The argument 'x' of 'a' is already there, so this one is not drawn.",
			"2:49: warning: The field 'a' of 'A' is already there, so this one is not drawn.",
			"3:6: warning: The type 'A' is already defined above, so this definition is not drawn.",
			"4:13: warning: 'A' is defined with the keyword 'type' and not 'enum', so this extension is not drawn.",
			"5:17: warning: The field 'a' of 'A' is already there, so this one is not drawn.",
			"7:15: warning: The type 'A' of 'U' is already there, so this one is not drawn.",
			"8:12: warning: The value 'B' of 'E' is already there, so this one is not drawn.",
			"10:12: warning: The directive '@d' is already defined above, so this definition is not drawn.",
			"9:21: warning: The argument 'x' of '@d' is already there, so this one is not drawn.",
			"11:19: warning: The operation 'query' of the schema is already there, so this one is not drawn.",
			"12:1: warning: The schema is already defined above, so this definition is not drawn.");

		LevelRowText.Describe(tree.Root.Rows)[0].Should().StartWith("A type query");
		Rows(tree, "A").Should().Equal(["a chips x type Int drills", "b type Int", "implements N type interface preview 1 field refers to N"]);
		Rows(tree, "A > a").Should().Equal(["x type Int", "returns type Int"]);
		Rows(tree, "U").Should().HaveCount(1);
		Rows(tree, "E").Should().Equal(["B"]);
		Rows(tree, "@d").Should().Equal(["x type Int", "on ENUM"]);
	}

	[VerifyTest]
	[Row("@a", "badges @a")]
	[Row("@a(b: 1)", "badges @a(b: 1)")]
	[Row("@a(b: \"longer than a badge\")", "badges @a(…)")]
	[Row("@aNameThatIsLongerThanABadge", "badges @aNameThatIsLongerThanAB…")]
	[Row("@aNameThatIsLongerThanABadge(b: 1)", "badges @aNameThatIsLongerTha…(…)")]
	[Row("@a @deprecated(why: 1) @b", "badges @a @b preview Deprecated: No longer supported deprecated")]
	[Row("@deprecated(reason: \"\"\"\n  Use b.\n  It is new.\n\"\"\")", "preview Deprecated: Use b. deprecated")]
	[Row("@deprecated(reason: \"\")", "preview Deprecated: No longer supported deprecated")]
	public void ADirectiveOfAValueReadsAs(string directives, string row) =>
		LevelRowText.Describe(Trail(Tree($"graphql\nenum E {{ V {directives} }}"), "E").Level.Rows).Should().Equal(["V " + row]);

	[VerifyTest]
	public void AChipWithTheTextOfItsRowsNameDoesNotStandInForIt()
	{
		var tree = Tree("graphql\ntype A { b(b: E c: Int): Int d(E: E): Int }\nenum E { E F }");

		Rows(tree, "A").Should().Equal(["b chips b: c type Int drills", "d chips E type Int drills"]);
		Rows(tree, "A > d").Should().Equal(["E type E refers to E", "returns type Int"]);
		Rows(tree, "A > b")[0].Should().Be("b chips E F type E refers to E");
	}

	[VerifyTest]
	public void ALongDefaultIsCutAndNoSurrogateIsSplit()
	{
		string PreviewOf(string text) => NotNull(Trail(Tree($"graphql\ninput A {{ a: String = \"{text}\" }}"), "A").Level.Rows[0].Preview);

		PreviewOf(new string('a', 300)).Should().Be("= \"" + new string('a', 119) + "…");
		PreviewOf(new string('a', 118) + "😀😀").Should().Be("= \"" + new string('a', 118) + "…");
	}
}
