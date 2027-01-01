using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.JsonSchema;

/// <summary>The rows of the levels of the cases of <c>corpus/jsonschema</c>, and of small schemas for what no case has.</summary>
public class JsonSchemaLevelsTests
{
	[VerifyTest]
	public void TheTopLevelListsTheRootsFieldsThenTheDefinitions()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("user.schema.json"));

		(tree.Root.Title, tree.Root.Note).Should().Be(("User", "A customer of the shop"));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"id type string <uuid> required readOnly",
			"email type string <email> preview ≤ 254 chars · Where receipts go required",
			"name type string preview 1 to 80 chars nullable",
			"password type string preview ≥ 12 chars writeOnly",
			"address type Address required refers to Address",
			"tier chips basic plus business preview What the customer pays for",
			"points type integer preview ≥ 0 · Earned with each order",
			"fax type string deprecated",
			"cards type Card[] preview ≤ 5 items refers to Card",
			"settings type object drills",
			"$defs preview 2 schemas drills"]);
		Rows(tree, "$defs").Should().Equal([
			"Address type object preview Where orders are sent refers to Address",
			"Card type object refers to Card"]);
		tree.Root.Filters.Select(f => f.Name).Should().Equal(["required", "all"]);
		tree.Root.RowsOf(0).Select(r => r.Name).Should().Equal(["id", "email", "address", "$defs"]);
	}

	[VerifyTest]
	public void AReferenceOpensTheSchemaItNames()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("user.schema.json"));
		var address = JsonSchemaCorpus.Trail(tree, "address");

		(address.Level.Title, address.Level.Note).Should().Be(("Address", "Where orders are sent"));
		ReferenceEquals(address.Level, JsonSchemaCorpus.Trail(tree, "cards > billing").Level).Should().BeTrue();
		ReferenceEquals(address.Level, JsonSchemaCorpus.Trail(tree, "$defs > Address").Level).Should().BeTrue();
	}

	[VerifyTest]
	public void ASchemaThatReferencesItselfThroughTwoOthersGoesBackUp()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("cycle.json"));
		var author = JsonSchemaCorpus.Trail(tree, "books > author");

		string.Join(" › ", author.Crumbs()).Should().Be("Shelf › Book › Author");
		LevelRowText.Describe(author.Level.Rows).Should().Equal([
			"name type string",
			"favourite type Shelf nullable refers to Shelf",
			"books type Book[] refers to Book"]);
		author.DepthOf(author.Level.Rows[1]).Should().Be(0);
		author.DepthOf(author.Level.Rows[2]).Should().Be(1);
		ReferenceEquals(JsonSchemaCorpus.Trail(tree, "books > author > favourite").Level, tree.Root).Should().BeTrue();
		var book = author.Up(1);
		book.DepthOf(book.Level.Rows[2]).Should().Be(book.Depth);
	}

	[VerifyTest]
	public void ARowThatGoesUpToTheTopHasItsFocusForAViewer()
	{
		var level = NotNull(Mermaid.Default.Level(Mermaid.Default.Parse(JsonSchemaCorpus.Source("cycle.json")), new RenderOptions { Focus = "books > author" }));

		level.Rows.Select(r => r.Focus).Should().Equal([null, "", "books"]);
		level.Crumbs.Select(c => c.Text).Should().Equal(["Shelf", "Book", "Author"]);
	}

	[VerifyTest]
	public void Draft4sKeywordsReadAsTheLaterDraftsWriteThem()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("draft-04.json"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"isbn type isbn required refers to isbn",
			"title type string required",
			"price type number preview > 0, ≤ 500",
			"shelf type [integer, string] preview The floor, then the case drills",
			"author type person refers to person",
			"borrower type person preview needs due · Who has it now refers to person",
			"due type string <date-time>",
			"if due key if due type object drills",
			"definitions preview 2 schemas drills"]);
		Rows(tree, "shelf").Should().Equal(["0 type integer preview ≥ 0", "1 type string", "items type string"]);
		Rows(tree, "author").Should().Equal(["name type string", "books type Book[] refers to Book"]);
		var author = JsonSchemaCorpus.Trail(tree, "author");
		author.DepthOf(author.Level.Rows[1]).Should().Be(0);
	}

	[VerifyTest]
	public void Draft7sConditionsAreRowsWithWhatTheyAsk()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("draft-07.yaml"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"amount type number preview > 0, multiple of 0.01 required",
			"method chips card transfer cash required",
			"country chips NL",
			"card type Card refers to Card",
			"if key if type object preview method = card drills",
			"then key then preview requires card drills",
			"else key else preview without card drills",
			"if key if 2 type object preview method = transfer drills",
			"then key then 2 type object drills",
			"definitions preview 1 schema drills"]);
		Rows(tree, "then").Should().Equal(["card required"]);
		Rows(tree, "then 2").Should().Equal(["account type string preview /^NL[0-9]{2}[A-Z]{4}[0-9]{10}$/ required"]);
	}

	[VerifyTest]
	public void Draft201909sKeywordsBesideARefMakeALevelOfTheirOwn()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("draft-2019-09.json"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"number type integer",
			"lines type line[] preview ≥ 1 item refers to line",
			"delivery type object drills",
			"invoice type address preview Where the bill goes, when it is not the delivery address refers to address",
			"voucher type string preview needs discount",
			"discount type number preview 0 to 100",
			"replaces type Order refers to Order",
			"unevaluatedProperties type string",
			"gift preview needs message",
			"if invoice key if invoice type object drills",
			"$defs preview 2 schemas drills"]);
		Rows(tree, "delivery").Should().Equal(["and key address type address refers to address", "note type string preview ≤ 200 chars", "street required"]);
		Rows(tree, "delivery > address").Should().Equal(["street type string", "country chips BE DE NL type address.country refers to address.country"]);
		LevelTrail.Top(tree).DepthOf(tree.Root.Rows[6]).Should().Be(0);
	}

	[VerifyTest]
	public void Draft202012sTuplesPatternsAndBooleanSchemasHaveRows()
	{
		var tree = JsonSchemaCorpus.Tree(
			JsonSchemaCorpus.Source("draft-2020-12.yaml"),
			"30:21: warning: The $ref 'https://supplier.example/schemas/supplier.json' refers to 'https://supplier.example/schemas/supplier.json', which is not in this document, so its row opens nothing.");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"position type [number, number] drills",
			"size type integer | string",
			"tags chips new sale last type string[] preview unique drills",
			"anything type any",
			"retired type never",
			"shape type oneOf drills",
			"supplier badges external type supplier.json",
			"code type string drills",
			"/^x-/ type any preview Notes of the shop's own",
			"/^price_[a-z]{3}$/ type number preview ≥ 0",
			"additionalProperties type object drills",
			"propertyNames type any preview ≤ 40 chars"]);
		Rows(tree, "position").Should().Equal(["0 type number preview From the left", "1 type number preview From the floor", "items type never"]);
		Rows(tree, "tags").Should().Equal(["value type string[] preview unique", "items chips new sale last type string", "contains chips new"]);
		Rows(tree, "shape").Should().Equal([
			"or key or 1 type object preview kind = circle · A round table drills",
			"or key or 2 type object preview kind = square · A square table drills"]);
		Rows(tree, "code").Should().Equal(["value type string", "not key not chips none unknown"]);
	}

	[VerifyTest]
	public void ARootThatHoldsOnlyDefinitionsListsThem()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("definitions.yaml"));

		(tree.Root.Title, tree.Root.Note).Should().Be(("common", "The parts that the library's other schemas share"));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"Isbn type string preview /^97[89][0-9]{10}$/ · The number on the back of a book refers to Isbn",
			"Language chips de en fr nl refers to Language",
			"Count type integer preview ≥ 0 refers to Count",
			"Money type object refers to Money",
			"Range type [integer, integer] refers to Range",
			"Name type string preview 1 to 80 chars refers to Name",
			"Person type object refers to Person",
			"Contact type anyOf refers to Contact",
			"Fine type allOf refers to Fine",
			"Extra type any refers to Extra"]);
		Rows(tree, "Count").Should().Equal(["value type integer preview ≥ 0"]);
		Rows(tree, "Extra").Should().Equal(["value type any"]);
		Rows(tree, "Language").Should().Equal(["de", "en", "fr", "nl"]);
	}

	[VerifyTest]
	[Row("type: [string, 'null']", "a type string nullable")]
	[Row("type: ['null']", "a type null")]
	[Row("type: 'null'", "a type null")]
	[Row("type: [string, array], items: {type: integer}", "a type string | integer[]")]
	[Row("type: array, items: {type: [string, integer]}", "a type (string | integer)[]")]
	[Row("type: array, items: {type: [string, 'null']}", "a type (string | null)[]")]
	[Row("items: {type: string}", "a type string[]")]
	[Row("type: array", "a type any[]")]
	[Row("type: array, items: true", "a type any[]")]
	[Row("type: object", "a type object")]
	[Row("additionalProperties: {type: string}", "a type object drills")]
	[Row("additionalProperties: false", "a type any")]
	[Row("enum: [1, null, two, {b: 1}]", "a chips 1 null two …")]
	[Row("minimum: 1, maximum: 1", "a type any preview = 1")]
	[Row("minimum: -5, maximum: 10.5", "a type any preview -5 to 10.5")]
	[Row("minimum: 5, exclusiveMinimum: 3", "a type any preview ≥ 5")]
	[Row("maximum: 5, exclusiveMaximum: 3", "a type any preview < 3")]
	[Row("maximum: 5, exclusiveMaximum: false", "a type any preview ≤ 5")]
	[Row("exclusiveMinimum: true", "a type any")]
	[Row("minLength: 0, maxLength: 1", "a type any preview ≤ 1 char")]
	[Row("minProperties: 1, maxProperties: 3", "a type any preview 1 to 3 fields")]
	[Row("minItems: 2, maxItems: 2, uniqueItems: true", "a type any preview 2 items, unique")]
	[Row("minLength: two, pattern: 3", "a type any")]
	[Row("pattern: '0123456789012345678901234567890123456789'", "a type any preview /01234567890123456789012345678901…/ drills")]
	[Row("title: The name", "a type any preview The name")]
	[Row("oneOf: [{const: a, title: First}, {type: 'null'}]", "a chips a preview First nullable")]
	[Row("anyOf: [{required: [b]}, {required: [c]}]", "a type anyOf drills")]
	[Row("then: {required: [b]}", "a type any")]
	[Row("frobnicate: {type: string}", "a type any")]
	public void AFieldShowsItsTypeAndItsConstraintsInShortForm(string schema, string row) =>
		LevelRowText.Describe(JsonSchemaCorpus.Tree($"jsonschema\nproperties: {{a: {{{schema}}}}}\n").Root.Rows).Should().Equal([row]);

	[VerifyTest]
	[Row("true", "value type any")]
	[Row("false", "value type never")]
	[Row("{}", "value type any")]
	[Row("type: string\nmaxLength: 3", "value type string preview ≤ 3 chars")]
	[Row("type: string\nformat: date", "value type string <date>")]
	[Row("const: 3", "3")]
	[Row("type: array\nitems: {type: string}", "items type string")]
	public void ASchemaThatDescribesNoFieldsHasARowForItsValue(string schema, string row) =>
		LevelRowText.Describe(JsonSchemaCorpus.Tree($"jsonschema\n{schema}\n").Root.Rows).Should().Equal([row]);

	[VerifyTest]
	public void AMemberThatIsOneValueShowsIt()
	{
		var tree = JsonSchemaCorpus.Tree("jsonschema\nproperties: {a: {oneOf: [{const: 1, title: Low}, {const: 2, title: High}]}}\n");

		Rows(tree, "a").Should().Equal(["or key or 1 chips 1 preview Low", "or key or 2 chips 2 preview High"]);
	}

	[VerifyTest]
	public void AFieldNamedAsTheDefinitionsLeavesBothInReach()
	{
		var tree = JsonSchemaCorpus.Tree("jsonschema\nproperties: {definitions: {properties: {a: true}}}\ndefinitions: {B: {type: string}}\n");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["definitions type object drills", "definitions key #/definitions preview 1 schema drills"]);
		Rows(tree, "definitions").Should().Equal(["a type any"]);
		Rows(tree, "#/definitions").Should().Equal(["B type string refers to B"]);
	}

	[VerifyTest]
	public void ASchemaMayHoldBothPlacesOfDefinitions()
	{
		LevelRowText.Describe(JsonSchemaCorpus.Tree("jsonschema\n$defs: {A: {type: string}}\ndefinitions: {A: {type: integer}}\n").Root.Rows).Should().Equal([
			"A type string refers to A",
			"A type integer refers to #/definitions/A"]);
		LevelRowText.Describe(JsonSchemaCorpus.Tree("jsonschema\nproperties: {a: true}\n$defs: {A: {type: string}}\ndefinitions: {A: {type: integer}}\n").Root.Rows).Should().Equal([
			"a type any",
			"$defs preview 1 schema drills",
			"definitions preview 1 schema drills"]);
	}

	private static List<string> Rows(LevelTree tree, string focus) => LevelRowText.Describe(JsonSchemaCorpus.Trail(tree, focus).Level.Rows);
}
