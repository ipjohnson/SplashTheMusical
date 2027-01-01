using SplashTheMusical.Schemas;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.JsonSchema;

/// <summary>How the <c>$ref</c>s of a schema resolve in each draft, and the problems of those that do not.</summary>
public class JsonSchemaReferenceTests
{
	private const string Draft4 = "$schema: http://json-schema.org/draft-04/schema#\n";

	private const string Draft6 = "$schema: http://json-schema.org/draft-06/schema#\n";

	private const string Draft7 = "$schema: http://json-schema.org/draft-07/schema#\n";

	private const string Draft201909 = "$schema: https://json-schema.org/draft/2019-09/schema\n";

	private const string Draft202012 = "$schema: https://json-schema.org/draft/2020-12/schema\n";

	[VerifyTest]
	[Row(Draft7 + "properties: {a: {$ref: '#/definitions/A'}}\ndefinitions: {A: {type: string}}\n", "A")]
	[Row(Draft202012 + "properties: {a: {$ref: '#/%24defs/A'}}\n$defs: {A: {type: string}}\n", "A")]
	[Row(Draft202012 + "properties: {a: {$ref: '#/$defs/A~1B%20C'}}\n$defs: {A/B C: {type: string}}\n", "A/B C")]
	[Row(Draft4 + "id: http://shop.example/a.json\nproperties: {a: {$ref: 'http://shop.example/a.json#/definitions/A'}}\ndefinitions: {A: {type: string}}\n", "A")]
	[Row(Draft4 + "properties: {a: {$ref: '#one'}}\ndefinitions: {A: {id: '#one', type: string}}\n", "A")]
	[Row(Draft6 + "properties: {a: {$ref: '#one'}}\ndefinitions: {A: {$id: '#one', type: string}}\n", "A")]
	[Row(Draft7 + "$id: http://shop.example/x/root.json\nproperties: {a: {$ref: ../one.json}}\ndefinitions: {A: {$id: /one.json, type: string}}\n", "A")]
	[Row(Draft7 + "$id: http://shop.example/root.json\nproperties: {a: {$ref: 'other.json#one'}}\ndefinitions: {B: {$id: other.json, definitions: {A: {$id: '#one', type: string}}}}\n", "B.A")]
	[Row(Draft7 + "properties: {a: {$ref: 'urn:shop:a'}}\ndefinitions: {A: {$id: 'urn:shop:a', type: string}}\n", "A")]
	[Row(Draft201909 + "properties: {a: {$ref: '#one'}}\n$defs: {A: {$anchor: one, type: string}}\n", "A")]
	[Row(Draft202012 + "properties: {a: {$dynamicRef: '#one'}}\n$defs: {A: {$dynamicAnchor: one, type: string}}\n", "A")]
	[Row(Draft202012 + "$id: https://shop.example/s\nproperties: {a: {$ref: '/t#one'}}\n$defs: {A: {$id: t, $anchor: one, type: string}}\n", "A")]
	[Row("jsonschema\nproperties: {a: {$ref: '#/components/A'}}\ncomponents: {A: {type: string}}\n", "#/components/A")]
	public void AReferenceOpensTheSchemaItNamesInEachWayTheDraftsHave(string source, string name)
	{
		var tree = JsonSchemaCorpus.Tree(source);
		var row = tree.Root.Rows[0];

		row.Reference.Should().Be(name);
		LevelRowText.Describe(NotNull(tree.Open(row)).Rows).Should().Equal(["value type string"]);
	}

	[VerifyTest]
	public void AReferenceToAFieldsSchemaAndTheFieldOpenOneLevel()
	{
		var tree = JsonSchemaCorpus.Tree("jsonschema\nproperties: {home: {properties: {street: {type: string}, near: {$ref: '#/properties/home'}}}, work: {$ref: '#/properties/home'}}\n");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["home type object refers to home", "work type home refers to home"]);
		var home = JsonSchemaCorpus.Trail(tree, "home");
		home.DepthOf(home.Level.Rows[1]).Should().Be(home.Depth);
	}

	[VerifyTest]
	public void AnAnchorOfDraft4IsNoneInALaterDraft() =>
		Problems(Draft7 + "properties: {a: {$ref: '#one'}}\ndefinitions: {A: {id: '#one', type: string}}\n")
			.Should().Equal(["2:24: error: The $ref '#one' points to no schema in the document."]);

	[VerifyTest]
	public void APointerInASchemaWithAnIdMayStartAtTheDocumentsRoot()
	{
		var tree = JsonSchemaCorpus.Tree(Draft7 + "properties: {a: {$ref: '#/definitions/A'}}\ndefinitions: {A: {$id: /a, properties: {b: {$ref: '#/definitions/B'}}}, B: {type: string}}\n");

		LevelRowText.Describe(JsonSchemaCorpus.Trail(tree, "a").Level.Rows).Should().Equal(["b type B refers to B"]);
	}

	[VerifyTest]
	[Row(Draft4)]
	[Row(Draft6)]
	[Row(Draft7)]
	public void DraftsBefore201909IgnoreTheKeywordsBesideARef(string draft)
	{
		var tree = JsonSchemaCorpus.Tree(draft + "properties: {a: {$ref: '#/definitions/A', description: Mine, minLength: 3, deprecated: true, required: [c], properties: {c: true}}}\ndefinitions: {A: {properties: {b: true}}}\n");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["a type A preview Mine refers to A", "definitions preview 1 schema drills"]);
	}

	[VerifyTest]
	[Row(Draft201909)]
	[Row(Draft202012)]
	public void FromDraft201909TheKeywordsBesideARefApply(string draft)
	{
		var tree = JsonSchemaCorpus.Tree(draft + "properties: {a: {$ref: '#/$defs/A', minLength: 3, deprecated: true}, b: {allOf: [{properties: {d: true}}], $ref: '#/$defs/A', required: [c], properties: {c: true}}}\n$defs: {A: {properties: {b: true}}}\n");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["a type A preview ≥ 3 chars deprecated refers to A", "b type object drills", "$defs preview 1 schema drills"]);
		LevelRowText.Describe(JsonSchemaCorpus.Trail(tree, "b").Level.Rows).Should().Equal(["and key A type A refers to A", "d type any", "c type any required"]);
	}

	[VerifyTest]
	public void ARootThatIsAReferenceShowsTheSchemaItNames()
	{
		var tree = JsonSchemaCorpus.Tree(Draft7 + "$ref: '#/definitions/A'\ndefinitions: {A: {properties: {next: {$ref: '#/definitions/A'}, all: {$ref: '#'}}}}\n");

		(tree.Root.Title, tree.RootName).Should().Be(("A", "A"));
		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["next type A refers to A", "all type A refers to A", "definitions preview 1 schema drills"]);
	}

	[VerifyTest]
	[Row("title: Shelf\n", "Shelf", "Shelf")]
	[Row("$id: https://shop.example/schemas/order.schema.json#\n", "order", "order")]
	[Row("$id: https://shop.example/\n", "root", "root")]
	[Row("title: A\n$defs: {A: {type: string}}\n", "A", "#")]
	public void TheRootHasItsTitleOrTheFileOfItsId(string head, string title, string name)
	{
		var tree = JsonSchemaCorpus.Tree($"jsonschema\n{head}properties: {{again: {{$ref: '#'}}}}\n");

		(tree.Root.Title, tree.RootName).Should().Be((title, name));
		LevelRowText.Describe(tree.Root.Rows)[0].Should().Be($"again type {name} refers to {name}");
	}

	[VerifyTest]
	public void AReferenceOutOfTheDocumentIsAWarningWithABadgeOnItsRow()
	{
		const string Source = "jsonschema\nproperties:\n  a: {$ref: common.json#/$defs/Money}\n  b: {type: array, items: {$ref: 'http://json-schema.org/draft-07/schema#'}}\n$defs:\n  C: {$ref: other.json}\n";
		var tree = JsonSchemaCorpus.Tree(
			Source,
			"3:13: warning: The $ref 'common.json#/$defs/Money' refers to 'common.json', which is not in this document, so its row opens nothing.",
			"4:34: warning: The $ref 'http://json-schema.org/draft-07/schema#' refers to 'http://json-schema.org/draft-07/schema', which is not in this document, so its row opens nothing.",
			"6:13: warning: The $ref 'other.json' refers to 'other.json', which is not in this document, so its row opens nothing.");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["a badges external type Money", "b badges external type schema[]", "$defs preview 1 schema drills"]);
		LevelRowText.Describe(JsonSchemaCorpus.Trail(tree, "$defs > C").Level.Rows).Should().Equal(["value badges external type other.json"]);
	}

	[VerifyTest]
	[Row("$ref: '#/$defs/Gone'", "3:13: error: The $ref '#/$defs/Gone' points to no schema in the document.")]
	[Row("$ref: '#gone'", "3:13: error: The $ref '#gone' points to no schema in the document.")]
	[Row("$ref: '#/title'", "3:13: error: The $ref '#/title' points to no schema in the document.")]
	[Row("$ref: '#/$defs/Loop'", "3:13: error: The $ref '#/$defs/Loop' starts a chain of $ref that does not end.")]
	public void AReferenceToNothingAndAChainWithNoEndAreErrors(string field, string problem) =>
		Problems($"jsonschema\nproperties:\n  a: {{{field}}}\ntitle: Shelf\n$defs: {{Loop: {{$ref: '#/$defs/Loop'}}}}\n")[0].Should().Be(problem);

	[VerifyTest]
	public void DataThatLooksLikeAReferenceIsNone()
	{
		var tree = JsonSchemaCorpus.Tree("jsonschema\nproperties: {a: {default: {$ref: gone}, examples: [{$ref: gone}], enum: [{$ref: gone}]}, $ref: {type: string}, default: {$ref: '#/$defs/A'}}\nx-note: {$ref: gone.json}\n$defs: {A: {type: string}}\n");

		LevelRowText.Describe(tree.Root.Rows).Should().Equal(["a chips …", "$ref type string", "default type A refers to A", "$defs preview 1 schema drills"]);
	}

	[VerifyTest]
	[Row("jsonschema\n[1]\n", "2:1: error: A JSON Schema is an object of keywords, such as type and properties, or true or false.")]
	[Row("jsonschema\n", "2:1: error: A JSON Schema is an object of keywords, such as type and properties, or true or false.")]
	[Row("jsonschema type: string\n", "1:12: error: The keyword line holds only 'jsonschema', and the schema starts on the next line.")]
	[Row("jsonschema\na: 1\n---\nb: 2\n", "4:1: error: A JSON Schema is one YAML document, and this text holds 2.")]
	public void ADocumentThatIsNoSchemaIsAnErrorAtItsPlace(string source, string problem) => Problems(source).Should().Equal([problem]);

	[VerifyTest]
	public void AProblemOfTheJsonHasItsPlaceInTheSource() =>
		Problems("jsonschema\n{\n  \"type\": object\n}\n")[0].Should().StartWith("3:11: error: ");

	[VerifyTest]
	[Row("http://a.example/b/c/d?q", "g", "http://a.example/b/c/g")]
	[Row("http://a.example/b/c/d?q", "./g/.", "http://a.example/b/c/g/")]
	[Row("http://a.example/b/c/d?q", "../../../g", "http://a.example/g")]
	[Row("http://a.example/b/c/d?q", "..", "http://a.example/b/")]
	[Row("http://a.example/b/c/d?q", "/g", "http://a.example/g")]
	[Row("http://a.example/b/c/d?q", "//g", "http://g")]
	[Row("http://a.example/b/c/d?q", "?y", "http://a.example/b/c/d?y")]
	[Row("http://a.example/b/c/d?q", "urn:x:y", "urn:x:y")]
	[Row("http://a.example", "g", "http://a.example/g")]
	[Row("", "a/../b.json", "b.json")]
	[Row("a/b.json", "c.json", "a/c.json")]
	public void AUriResolvesAgainstItsBaseAsRfc3986Says(string from, string reference, string uri) => SchemaUri.Resolve(from, reference).Should().Be(uri);

	private static List<string> Problems(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeFalse();
		document.Should().BeNull();
		return [.. diagnostics.Select(d => d.ToString())];
	}
}
