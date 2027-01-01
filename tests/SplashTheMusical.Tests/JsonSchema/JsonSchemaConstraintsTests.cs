using System.Xml.Linq;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Levels;

namespace SplashTheMusical.Tests.JsonSchema;

/// <summary>The level a field opens when its row has no room for its constraints, and the constraints of an array's items.</summary>
public class JsonSchemaConstraintsTests
{
	private const string Email = "^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$";

	[VerifyTest]
	public void OnlyAFieldWhoseConstraintsAreCutOpensALevel()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("constraints.yaml"));

		LevelRowText.Describe(tree.Root.Rows).Should().Equal([
			"code type string preview ≥ 10 chars, /^(?:NL|BE|DE)-[0-9]{4}-(?:[A-Z]{…/ · Printed under the bar code required drills",
			"weight type number preview > 0, ≤ 30 · In kilograms required",
			"tags type string[] preview ≤ 5 items, each ≤ 64 chars",
			"routes type string[] preview unique, each /^(?:north|south|east|west)-depot…/ · The depots on the way drills",
			"email type string preview ≤ 254 chars, /^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:…/ drills",
			"confirmationCodeOfTheDepotThatReceivesTheParcel type string <uri-reference> preview 7 to 12 chars, /^[A-Z]{3}-[0-9]{3,8}$/ drills",
			"slot type Slot refers to Slot",
			"reference type Slot preview /^(?:morning|afternoon|evening)-[…/ drills",
			"sender type oneOf drills",
			"$defs preview 1 schema drills"]);
	}

	[VerifyTest]
	public void TheLevelOfACutFieldShowsItsConstraintsWhole()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("constraints.yaml"));
		var code = JsonSchemaCorpus.Trail(tree, "code");

		(code.Level.Title, code.Level.Note).Should().Be(("Parcel.code", "Printed under the bar code"));
		string.Join(" › ", code.Crumbs()).Should().Be("Parcel › code");
		Rows(tree, "code").Should().Equal(["value type string preview ≥ 10 chars, /^(?:NL|BE|DE)-[0-9]{4}-(?:[A-Z]{2}[0-9]{6}|X[0-9]{8})$/"]);
		Rows(tree, "confirmationCodeOfTheDepotThatReceivesTheParcel").Should().Equal(["value type string <uri-reference> preview 7 to 12 chars, /^[A-Z]{3}-[0-9]{3,8}$/"]);
		Rows(tree, "Slot").Should().Equal(["value type string preview /^(?:morning|afternoon|evening|night)-(?:mon|tue|wed|thu|fri|sat|sun)$/"]);
	}

	[VerifyTest]
	public void APatternTooLongForARowRunsOverSeveral()
	{
		var rows = JsonSchemaCorpus.Trail(JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("constraints.yaml")), "email").Level.Rows;

		rows.Select(r => r.Name).Should().Equal(["value", "maxLength", "pattern", ""]);
		rows[1].Preview.Should().Be("254");
		string.Concat(rows.Skip(2).Select(r => r.Preview)).Should().Be(Email);
	}

	[VerifyTest]
	public void TheConstraintsOfAnArraysItemsFollowItsOwn()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("constraints.yaml"));

		Rows(tree, "routes").Should().Equal([
			"value type string[] preview unique",
			"items type string preview /^(?:north|south|east|west)-depot-[0-9]{1,3}$/"]);
	}

	[VerifyTest]
	[Row("type: array, items: {type: integer, minimum: 1, maximum: 100}", "a type integer[] preview each 1 to 100")]
	[Row("type: array, maxItems: 3, items: {type: array, maxItems: 2, items: {type: string, maxLength: 9}}", "a type string[][] preview ≤ 3 items, each ≤ 2 items, each ≤ 9 chars")]
	[Row("type: array, items: {type: array, items: {type: string, maxLength: 9}}", "a type string[][] preview each ≤ 9 chars")]
	[Row("type: array, items: {oneOf: [{type: string, maxLength: 9}, {type: 'null'}]}", "a type (string | null)[] preview each ≤ 9 chars drills")]
	[Row("type: array, items: {type: object, minProperties: 1, properties: {b: true}}", "a type object[] preview each ≥ 1 field drills")]
	[Row("type: array, prefixItems: [{type: string}], items: {maxLength: 9}", "a type [string] drills")]
	[Row("type: array, items: true", "a type any[]")]
	[Row("allOf: [{type: string, maxLength: 9}]", "a type string preview ≤ 9 chars")]
	public void AnArraysRowShowsWhatEachItemTakes(string schema, string row) =>
		LevelRowText.Describe(JsonSchemaCorpus.Tree($"jsonschema\nproperties: {{a: {{{schema}}}}}\n").Root.Rows).Should().Equal([row]);

	[VerifyTest]
	public void AnArrayOfAReferencedSchemaLeavesItsConstraintsToThatSchemasLevel()
	{
		var tree = JsonSchemaCorpus.Tree("jsonschema\nproperties: {a: {type: array, maxItems: 2, items: {$ref: '#/$defs/B'}}}\n$defs: {B: {type: string, maxLength: 9}}\n");

		LevelRowText.Describe(tree.Root.Rows)[0].Should().Be("a type B[] preview ≤ 2 items refers to B");
		Rows(tree, "B").Should().Equal(["value type string preview ≤ 9 chars"]);
	}

	[VerifyTest]
	public void APatternBesideARefHasALevelOfTheTwo()
	{
		var tree = JsonSchemaCorpus.Tree(JsonSchemaCorpus.Source("constraints.yaml"));

		Rows(tree, "reference").Should().Equal(["value type Slot preview /^(?:morning|afternoon|evening)-[0-9]{2}$/", "and key Slot type Slot refers to Slot"]);
		LevelRowText.Describe(JsonSchemaCorpus.Tree("jsonschema\n$schema: http://json-schema.org/draft-07/schema#\nproperties: {a: {$ref: '#/definitions/B', pattern: '0123456789012345678901234567890123456789'}}\ndefinitions: {B: {type: string}}\n").Root.Rows)[0]
			.Should().Be("a type B refers to B");
	}

	[VerifyTest]
	public void AMemberAndAConditionWhoseConstraintsAreCutOpenALevel()
	{
		const string Pattern = "^(?:one|two|three|four|five|six|seven)$";
		var tree = JsonSchemaCorpus.Tree($"jsonschema\nproperties: {{a: {{oneOf: [{{type: string, pattern: '{Pattern}'}}, {{type: integer}}]}}, b: {{type: string, not: {{pattern: '{Pattern}'}}}}}}\n");

		Rows(tree, "a").Should().Equal(["or key or 1 type string preview /^(?:one|two|three|four|five|six|…/ drills", "or key or 2 type integer"]);
		Rows(tree, "a > or 1").Should().Equal([$"value type string preview /{Pattern}/"]);
		Rows(tree, "b > not").Should().Equal([$"value type any preview /{Pattern}/"]);
	}

	[VerifyTest]
	public void APatternOfASchemaWithFieldsOrValuesIsOnItsLevel()
	{
		const string Pattern = "^(?:one|two|three|four|five|six|seven)$";
		var tree = JsonSchemaCorpus.Tree(
			$"jsonschema\nproperties:\n  a: {{type: [string, object], pattern: '{Pattern}', properties: {{b: true}}}}\n"
			+ $"  c: {{enum: [one, two], pattern: '{Pattern}'}}\n"
			+ $"  d: {{type: array, items: {{type: [string, object], pattern: '{Pattern}', properties: {{b: true}}}}}}\n");

		Rows(tree, "a").Should().Equal([$"value type string | object preview /{Pattern}/", "b type any"]);
		Rows(tree, "c").Should().Equal([$"value preview /{Pattern}/", "one", "two"]);
		Rows(tree, "d > items").Should().Equal([$"value type string | object preview /{Pattern}/", "b type any"]);
	}

	[VerifyTest]
	public void TheFieldsAFieldNeedsAreRowsOfItsLevelWhenItsRowCutsThem()
	{
		var names = Enumerable.Range(1, 20).Select(i => $"fieldNumber{i}").ToList();
		var needs = string.Join(", ", names);
		var tree = JsonSchemaCorpus.Tree($"jsonschema\nproperties: {{a: {{type: string, maxLength: 3}}}}\ndependentRequired: {{a: [{needs}], b: [{needs}], c: [d]}}\n");

		tree.Root.Rows.Select(r => (r.Name, tree.Opens(r))).Should().Equal([("a", true), ("b", true), ("c", false)]);
		Rows(tree, "a").Should().Equal(["value type string preview ≤ 3 chars", .. names.Select(n => "needs preview " + n)]);
		Rows(tree, "b").Should().Equal(names.Select(n => "needs preview " + n));
	}

	[VerifyTest]
	[Row(240)]
	[Row(300)]
	[Row(420)]
	[Row(640)]
	[Row(1200)]
	public void ARowOpensALevelExactlyWhenTheDrawingCutsItsConstraints(int width)
	{
		var document = Mermaid.Default.Parse(
			$"---\nconfig:\n  jsonschema: {{ width: {width}, height: 2000, rows: 60 }}\n---\njsonschema\nrequired: [aaa3, aa7]\nproperties:\n"
			+ string.Concat(Enumerable.Range(1, 40).Select(i =>
				$"  {new string('a', i % 5)}{i}: {{ type: {(i % 3 == 0 ? "[string, 'null']" : "string")}, {(i % 4 == 0 ? "format: date-time, " : "")}{(i % 7 == 0 ? "readOnly: true, writeOnly: true, " : "")}"
				+ $"{(i % 9 == 0 ? "enum: [one, two], " : "")}{(i % 2 == 0 ? "description: Some words, " : "")}minLength: {i}, pattern: '{new string('m', i % 32)}' }}\n")));
		var level = NotNull(Mermaid.Default.Level(document));
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(document));
		var problems = new List<string>();
		var opened = 0;
		for (var i = 0; i < level.Rows.Count; i++)
		{
			var number = i + 1;
			var constraints = $"≥ {number} {(number == 1 ? "char" : "chars")}, /{new string('m', number % 32)}/";
			var row = svg.Descendants().Single(e => (string?)e.Attribute("id") == $"{level.SvgId}-row-{i}");
			var drawn = row.Descendants().FirstOrDefault(e => (string?)e.Attribute("class") == "stm-level-preview")?.Value ?? "";
			var opens = level.Rows[i].Focus is not null;
			opened += opens ? 1 : 0;
			if (!opens && !drawn.StartsWith(constraints, StringComparison.Ordinal))
			{
				problems.Add($"{level.Rows[i].Name} draws '{drawn}' of '{constraints}' and opens nothing.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		opened.Should().BeLessThan(width >= 640 ? 1 : level.Rows.Count + 1);
	}

	[VerifyTest]
	[Row(240)]
	[Row(640)]
	public void NoRowOfALongPatternIsCutInTheFrameOfTheConfig(int width)
	{
		var pattern = string.Concat(Enumerable.Range(0, 40).Select(i => $"(?:W{i} m@|[A-Z]{{{i}}})"));
		var document = Mermaid.Default.Parse($"---\nconfig:\n  jsonschema: {{ width: {width}, height: 3000, rows: 100 }}\n---\njsonschema\nproperties: {{a: {{type: string, pattern: '{pattern}'}}}}\n");

		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(document, new RenderOptions { Focus = "a" }));

		string.Concat(svg.Descendants().Where(e => (string?)e.Attribute("class") == "stm-level-preview").Select(e => e.Value)).Should().Be(pattern);
	}

	[VerifyTest]
	public void AStepDrillsToALevelThatOnlyTheFrameOfTheConfigNeeds()
	{
		const string Schema = "jsonschema\nproperties: {reference: {type: string, minLength: 3, pattern: '^[A-Z]{3}-[0-9]{3,8}$'}}\n";
		string Source(int width) => $"---\nconfig:\n  jsonschema: {{ width: {width} }}\nanimation:\n  steps:\n    - drill: reference\n---\n{Schema}";

		NotNull(Mermaid.Default.Parse(Source(260)).Animation).Problems.Should().BeEmpty();
		NotNull(Mermaid.Default.Parse(Source(640)).Animation).Problems.Should().HaveCount(1);
		Mermaid.Default.Render(Mermaid.Default.Parse(Source(260))).IsAnimated.Should().BeTrue();
	}

	[VerifyTest]
	[Row("a b", 3)]
	[Row("mmmmmmmmmm mmmmmmmmmm", 30)]
	[Row("😀😀😀😀😀😀😀😀😀😀", 30)]
	[Row("          ", 3)]
	public void LinesPartATextWithoutLosingACharacter(string unit, int times)
	{
		var text = string.Concat(Enumerable.Repeat(unit, times));
		var lines = LevelRenderer.Lines("pattern", text, new LevelFrame(240, 360, 8));

		string.Concat(lines).Should().Be(text);
		foreach (var line in lines)
		{
			char.IsLowSurrogate(line[0]).Should().BeFalse();
			char.IsHighSurrogate(line[^1]).Should().BeFalse();
		}
	}

	private static List<string> Rows(LevelTree tree, string focus) => LevelRowText.Describe(JsonSchemaCorpus.Trail(tree, focus).Level.Rows);
}
