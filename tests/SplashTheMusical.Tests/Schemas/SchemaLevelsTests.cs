using SplashTheMusical.Levels;
using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.Schemas;

/// <summary>The levels of a schema that is in no OpenAPI spec: a library's loan, with its named schemas under <c>$defs</c>.</summary>
public class SchemaLevelsTests
{
	private const string Loan = """
		description: One loan of a library
		type: object
		required: [book, item]
		properties:
		  book:
		    $ref: '#/$defs/Book'
		  item:
		    $ref: '#/$defs/Item'
		  due:
		    type: string
		    format: date
		    readOnly: true
		  notes:
		    type: array
		    items:
		      type: object
		      properties:
		        text:
		          type: string
		$defs:
		  Book:
		    type: object
		    required: [title]
		    properties:
		      title:
		        type: string
		      author:
		        oneOf:
		          - $ref: '#/$defs/Author'
		          - type: 'null'
		  Author:
		    type: object
		    properties:
		      name:
		        type: string
		      books:
		        type: array
		        items:
		          $ref: '#/$defs/Book'
		      mentor:
		        $ref: '#/$defs/Author'
		  Item:
		    oneOf:
		      - $ref: '#/$defs/Disc'
		      - $ref: '#/$defs/Map~1Chart'
		      - $ref: '#/$defs/Game'
		    discriminator:
		      propertyName: kind
		      mapping:
		        cd: '#/$defs/Disc'
		        dvd: Disc
		        map: '#/$defs/Map~1Chart'
		  Disc:
		    type: object
		  Map/Chart:
		    type: object
		  Game:
		    type: object
		""";

	[VerifyTest]
	public void ASchemaMapsOntoALevelWhoseFieldsReferToTheSchemasUnderDefs()
	{
		var tree = Tree(Loan, "#/$defs");

		tree.Root.Note.Should().Be("One loan of a library");
		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"book type Book required refers to Book",
			"item type Item required refers to Item",
			"due type string <date> readOnly",
			"notes type object[] drills"]);
		LevelRowText.Describe(NotNull(tree.Definition("Book")).Rows).Should().Equal([
			"title type string required",
			"author type Author nullable refers to Author"]);
	}

	[VerifyTest]
	public void ReferencesUnderDefsOpenEachOtherAndStepBackUpOnACycle()
	{
		var tree = Tree(Loan, "#/$defs");
		var book = Drill(LevelTrail.Top(tree), "book");
		var author = Drill(book, "author");

		string.Join(" › ", author.Crumbs()).Should().Be("Loan › Book › Author");
		ReferenceEquals(author.Level, tree.Definition("Author")).Should().BeTrue();
		author.DepthOf(Row(author, "books")).Should().Be(1);
		author.DepthOf(Row(author, "mentor")).Should().Be(author.Depth);
		book.DepthOf(Row(book, "author")).Should().Be(-1);
		ReferenceEquals(author.Up(1).Level, Drill(author, "books").Level).Should().BeTrue();
	}

	[VerifyTest]
	[Row("components: {schemas: ", "}", "#/components/schemas")]
	[Row("$defs: ", "", "#/$defs")]
	[Row("definitions: ", "", "#/definitions")]
	public void EachPlaceOfNamedSchemasIsReachedByItsReferences(string before, string after, string place)
	{
		var tree = Tree($"properties: {{next: {{$ref: '{place}/Page'}}}}\n{before}{{Page: {{properties: {{next: {{$ref: '{place}/Page'}}}}}}}}{after}\n", place);

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["next type Page refers to Page"]);
		LevelRowText.Describe(NotNull(tree.Definition("Page")).Rows).Should().Equal(["next type Page refers to Page"]);
	}

	[VerifyTest]
	public void ASchemaOfALaterPlaceWithATakenKeyIsNamedWithItsPlace()
	{
		var tree = Tree(
			"properties: {a: {$ref: '#/$defs/Page'}, b: {$ref: '#/definitions/Page'}, c: {$ref: '#/definitions/Shelf'}}\n"
			+ "$defs: {Page: {type: string}}\ndefinitions: {Page: {type: integer}, Shelf: {type: object}}\n",
			"#/$defs", "#/definitions");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"a type Page refers to Page",
			"b type #/definitions/Page refers to #/definitions/Page",
			"c type Shelf refers to Shelf"]);
		LevelRowText.Describe(NotNull(tree.Definition("Page")).Rows).Should().Equal(["value type string"]);
		LevelRowText.Describe(NotNull(tree.Definition("#/definitions/Page")).Rows).Should().Equal(["value type integer"]);
	}

	[VerifyTest]
	public void AReferenceToASchemaOfNoPlaceDrillsToItsLevel()
	{
		var tree = Tree("properties: {page: {$ref: '#/parts/Page'}, gone: {$ref: '#/$defs/Gone'}}\nparts: {Page: {properties: {text: {type: string}}}}\n$defs: {}\n", "#/$defs", "#/definitions");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["page type Page drills", "gone type Gone"]);
		LevelRowText.Describe(Drill(LevelTrail.Top(tree), "page").Level.Rows).Should().Equal(["text type string"]);
	}

	[VerifyTest]
	public void ADiscriminatorsMappingNamesSchemasAsAReferenceDoes() =>
		LevelRowText.Describe(NotNull(Tree(Loan, "#/$defs").Definition("Item")).Rows).Should().Equal([
			"or key Disc badges kind: cd, dvd type Disc refers to Disc",
			"or key Map/Chart badges kind: map type Map/Chart refers to Map/Chart",
			"or key Game badges kind: Game type Game refers to Game"]);

	[VerifyTest]
	public void TheSwitchHasTheFiltersOfTheCallerAndShowsAllFirst()
	{
		var plain = Tree(Loan, "#/$defs").Root;
		var written = Root(Loan, [new SchemaFilter("written", without: LevelRowFlags.ReadOnly), SchemaFilter.Required(), SchemaFilter.All()]);
		var required = Root(Loan, [SchemaFilter.Required()]);

		plain.Filters.Select(f => f.Name).Should().Equal(["required", "all"]);
		plain.DefaultFilter.Should().Be(1);
		plain.RowsOf(0).Select(r => r.Name).Should().Equal(["book", "item"]);
		plain.RowsOf(1).Should().HaveCount(4);
		written.DefaultFilter.Should().Be(2);
		written.RowsOf(0).Select(r => r.Name).Should().Equal(["book", "item", "notes"]);
		required.DefaultFilter.Should().Be(0);
		Root(Loan, []).Filters.Should().BeEmpty();
	}

	private static LevelTree Tree(string source, params string[] places)
	{
		var root = Read(source);
		var references = new SchemaReferences(root);
		var levels = new SchemaLevels(references, new SchemaNames(references, places), [SchemaFilter.Required(), SchemaFilter.All()]);
		var tree = new LevelTree(levels.Inline("Loan", null, root));
		levels.Define(tree);
		return tree;
	}

	private static Level Root(string source, IReadOnlyList<SchemaFilter> filters)
	{
		var root = Read(source);
		var references = new SchemaReferences(root);
		return new SchemaLevels(references, new SchemaNames(references, ["#/$defs"]), filters).Inline("Loan", null, root);
	}

	private static MermaidValue Read(string source)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var root = YamlReader.Read(source, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		NotNull(root);
		return root!;
	}

	private static LevelRow Row(LevelTrail trail, string name) => trail.Level.Rows.Single(r => r.Name == name);

	private static LevelTrail Drill(LevelTrail trail, string name)
	{
		var next = trail.Drill(Row(trail, name));
		NotNull(next);
		return next!;
	}
}
