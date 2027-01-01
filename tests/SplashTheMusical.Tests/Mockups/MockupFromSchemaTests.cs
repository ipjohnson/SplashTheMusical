using CsCheck;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.JsonSchema;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <see cref="Mockup.FromSchema"/>: a JSON Schema converts to the mockup of its form, which <c>stm mockup --check</c>
/// passes with no problem in a light and a dark look.
/// </summary>
public class MockupFromSchemaTests
{
	public static IEnumerable<string> Cases() => JsonSchemaCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheFormOfACasePassesTheCheckWithNoProblem(string name)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mockup = NotNull(Mockup.FromSchema(JsonSchemaCorpus.Source(name), diagnostics));
		var host = new MemoryHost { Files = { ["form.mockup"] = mockup } };

		var code = Commands.StmCommand.Run(["mockup", "--check", "form.mockup"], host);

		host.Stdout.ToString().Should().Be("");
		code.Should().Be(0);
		Problems(mockup).Should().BeEmpty();
		diagnostics.Should().HaveCount(name is "definitions.yaml" or "draft-2020-12.yaml" ? 1 : 0);
		Mockup.Default.Write(Mockup.Default.Parse(mockup)).Should().Be(mockup);
	}

	[VerifyTest]
	public void ARequiredEmailAnEnumABooleanAndANestedAddressAreAMarkedInputASelectACheckBoxAndATitledGroup()
	{
		var mockup = Convert("""
			{
			  "title": "Sign up",
			  "required": ["email"],
			  "properties": {
			    "email": { "type": "string", "format": "email", "description": "Where receipts go" },
			    "tier": { "enum": ["basic", "plus"] },
			    "news": { "type": "boolean" },
			    "shippingAddress": { "type": "object", "description": "For parcels", "properties": { "postal_code": { "type": "string" } } }
			  }
			}
			""");

		LineAssert.Equal(
			mockup.Split('\n'),
			"mockup",
			"body:",
			"  - form:",
			"      - header:",
			"          - h2: Sign up",
			"      - .field:",
			"          - label:",
			"              - Email",
			"              - span.fail: \"*\"",
			"          - input: { type: email }",
			"          - small.muted: Where receipts go",
			"      - .field:",
			"          - label: Tier",
			"          - select:",
			"              - option: \"\"",
			"              - option: basic",
			"              - option: plus",
			"      - .field:",
			"          - .row:",
			"              - input: { type: checkbox }",
			"              - label: News",
			"      - fieldset.panel:",
			"          - legend: Shipping address",
			"          - small.muted: For parcels",
			"          - .field:",
			"              - label: Postal code",
			"              - input:",
			"      - button.primary: Submit",
			"style: |",
			"  form { padding: 24px; gap: 16px }",
			"  .panel { margin: 0; gap: 16px }",
			"  .field { gap: 4px }",
			"  input, select { width: 100% }",
			"canvas: { width: 480 }",
			"");
	}

	[VerifyTest]
	[Row("{ type: string }", "input:")]
	[Row("true", "input:")]
	[Row("{}", "input:")]
	[Row("{ type: [integer, string] }", "input:")]
	[Row("{ type: string, format: idn-email }", "input: { type: email }")]
	[Row("{ type: string, format: date }", "input: { type: date }")]
	[Row("{ type: string, format: date-time }", "input:")]
	[Row("{ type: string, format: password }", "input: { type: password }")]
	[Row("{ type: string, format: uri }", "input: { type: url }")]
	[Row("{ type: [string, 'null'], format: phone }", "input: { type: tel }")]
	[Row("{ type: string, maxLength: 120 }", "input:")]
	[Row("{ type: string, maxLength: 121 }", "textarea:")]
	[Row("{ type: string, maxLength: 254, format: email }", "input: { type: email }")]
	[Row("{ type: string, maxLength: 254, pattern: '^.+@.+$' }", "input:")]
	[Row("{ type: number }", "input: { type: number }")]
	[Row("{ type: [integer, 'null'] }", "input: { type: number }")]
	[Row("{ anyOf: [{ type: 'null' }, { type: number }] }", "input: { type: number }")]
	[Row("{ allOf: [{ type: number }, { minimum: 1 }] }", "input: { type: number }")]
	[Row("{ type: object }", "textarea:")]
	[Row("{ const: NL }", "input: { value: NL }")]
	[Row("{ $ref: '#/$defs/Mail' }", "input: { type: email }")]
	public void AFieldHasTheControlOfItsSchema(string schema, string control)
	{
		var mockup = Convert($"properties:\n  x: {schema}\n$defs:\n  Mail: {{ type: string, format: email }}\n");

		mockup.Should().Contain($"  - .field:\n          - label: X\n          - {control}\n      - button.primary: Submit\n");
	}

	[VerifyTest]
	[Row("{ type: string, default: Ghent, examples: [Bruges] }", "{ value: Ghent }")]
	[Row("{ type: string, examples: [Bruges, Ghent] }", "{ value: Bruges }")]
	[Row("{ type: string, example: Bruges }", "{ value: Bruges }")]
	[Row("{ type: [string, 'null'], default: null, examples: [Bruges] }", null)]
	[Row("{ type: string, default: '' }", null)]
	[Row("{ type: string, default: { a: 1 } }", null)]
	[Row("{ type: number, default: 0 }", "{ value: 0, type: number }")]
	[Row("{ type: string, default: auto }", "{ value: \"auto \" }")]
	[Row("{ type: string, default: 'costs $price' }", "{ value: costs $$price }")]
	public void AControlShowsTheDefaultOrTheFirstExampleAndNothingElse(string schema, string? value)
	{
		var mockup = Convert($"properties:\n  x: {schema}\n");

		mockup.Should().Contain("- label: X\n          - input:" + (value is null ? "" : " " + value) + (value is null && schema.Contains("number", StringComparison.Ordinal) ? " { type: number }" : "") + "\n      - button");
	}

	[VerifyTest]
	public void AValueNamedAutoIsDrawnAsWrittenAndIsNotMadeUp()
	{
		var svg = Mockup.Default.RenderSvg(Convert("properties:\n  email: { type: string, default: auto }\n  total: { type: string, default: $total }\n"));

		svg.Should().Contain(">auto<");
		svg.Should().Contain(">$total<");
	}

	[VerifyTest]
	public void AValueOfAnObjectOrAnArrayReachesTheFieldsInsideIt()
	{
		var mockup = Convert("""
			properties:
			  address:
			    default: { city: Ghent }
			    examples: [{ street: Kouter 1, city: Bruges }]
			    properties:
			      street: { type: string }
			      city: { type: string, default: Antwerp }
			      country: { type: string, default: BE }
			  sizes: { type: array, items: { type: integer }, default: [30, 45] }
			  tier: { enum: [1, 2, 3], default: 2 }
			  first: { enum: [1, 2], default: 1 }
			  terms: { type: boolean, default: true }
			""");

		mockup.Should().Contain("- label: Street\n              - input: { value: Kouter 1 }\n");
		mockup.Should().Contain("- label: City\n              - input: { value: Ghent }\n");
		mockup.Should().Contain("- label: Country\n              - input: { value: BE }\n");
		mockup.Should().Contain("- label: Sizes\n          - .row:\n              - input.grow: { value: 30, type: number }\n              - button: Add\n");
		mockup.Should().Contain("- label: Tier\n          - select:\n              - option: 1\n              - option: { text: 2, selected: true }\n              - option: 3\n");
		mockup.Should().Contain("- label: First\n          - select:\n              - option: 1\n              - option: 2\n");
		mockup.Should().Contain("- input: { type: checkbox, checked: true }\n              - label: Terms\n");
	}

	[VerifyTest]
	public void AFieldIsLabelledByItsOwnTitleAndNotByThatOfTheSchemaItRefersTo()
	{
		var mockup = Convert("""
			properties:
			  home: { $ref: '#/$defs/Address' }
			  work: { $ref: '#/$defs/Address', title: Office address, description: Where you work }
			$defs:
			  Address: { title: An address, description: A place, type: object, properties: { street: { type: string } } }
			""");

		mockup.Should().Contain("- legend: Home\n          - small.muted: A place\n");
		mockup.Should().Contain("- legend: Office address\n          - small.muted: Where you work\n");
		mockup.Should().NotContain("An address");
	}

	[VerifyTest]
	public void AReadOnlyFieldAndOneThatIsNeverValidAreLeftOutAndARequiredOneWithNoSchemaIsNot()
	{
		var mockup = Convert("""
			required: [id, name, notes]
			properties:
			  id: { $ref: '#/$defs/Id' }
			  gone: false
			  name: { type: string }
			$defs:
			  Id: { type: string, readOnly: true }
			""");

		Labels(mockup).Should().Equal(["Name *", "Notes *"]);
	}

	[VerifyTest]
	public void TheFieldsOfAllOfAreOneForm()
	{
		var mockup = Convert("""
			allOf:
			  - $ref: '#/$defs/Base'
			  - required: [name]
			properties:
			  name: { title: Full name }
			  age: { type: integer }
			$defs:
			  Base: { properties: { name: { type: string, format: email } } }
			""");

		Labels(mockup).Should().Equal(["Full name *", "Age"]);
		mockup.Should().Contain("- input: { type: email }\n");
	}

	[VerifyTest]
	public void AnArrayIsOneItemAndAButtonThatNamesTheItem()
	{
		var mockup = Convert("""
			required: [lines]
			properties:
			  lines: { type: array, description: What you order, items: { $ref: '#/$defs/OrderLine' } }
			  notes: { type: array, items: { type: object, properties: { text: { type: string } } } }
			  tags: { type: array, items: { enum: [new, sale] } }
			  anything: { type: array }
			  place: { type: array, prefixItems: [{ type: integer, title: Aisle }, { type: string }] }
			$defs:
			  OrderLine: { type: object, properties: { product: { type: string } } }
			""");

		mockup.Should().Contain("""
			      - fieldset.panel:
			          - legend:
			              - Lines
			              - span.fail: "*"
			          - small.muted: What you order
			          - .field:
			              - label: Product
			              - input:
			          - .row:
			              - button: Add order line
			""".ReplaceLineEndings("\n"));
		mockup.Should().Contain("- .row:\n              - button: Add item\n");
		mockup.Should().Contain("- label: Tags\n          - .row:\n              - select.grow:\n                  - option: \"\"\n                  - option: new\n                  - option: sale\n              - button: Add\n");
		mockup.Should().Contain("- label: Anything\n          - .row:\n              - input.grow:\n              - button: Add\n");
		mockup.Should().Contain("- legend: Place\n          - .field:\n              - label: Aisle\n              - input: { type: number }\n          - .field:\n              - label: Item 2\n              - input:\n");
	}

	[VerifyTest]
	public void AOneOfIsASelectOfItsSchemasWithTheFieldsOfTheFirst()
	{
		var mockup = Convert("""
			properties:
			  shape:
			    oneOf:
			      - { title: A round table, required: [kind, radius], properties: { kind: { const: circle }, radius: { type: number } } }
			      - { title: A square table, properties: { kind: { const: square }, side: { type: number } } }
			  payment: { anyOf: [{ $ref: '#/$defs/BankCard' }, { type: string }] }
			  size: { oneOf: [{ type: integer }, { type: string }, { type: 'null' }] }
			$defs:
			  BankCard: { type: object, properties: { number: { type: string } } }
			""");

		Labels(mockup).Should().Equal(["Shape", "Kind *", "Radius *", "Payment", "Type", "Number", "Size"]);
		mockup.Should().Contain("- select:\n                  - option: A round table\n                  - option: A square table\n");
		mockup.Should().Contain("- select:\n                  - option: Bank card\n                  - option: Text\n");
		mockup.Should().Contain("- label: Size\n          - select:\n              - option: Number\n              - option: Text\n          - input: { type: number }\n");
	}

	[VerifyTest]
	public void AChoiceShowsTheSchemaThatTheValueMeetsAndRepeatsNoFieldAroundIt()
	{
		var mockup = Convert("""
			default: { kind: store, note: Ring twice }
			properties:
			  kind: { type: string }
			  note: { type: string }
			oneOf:
			  - { title: Home, properties: { kind: { const: home }, street: { type: string } } }
			  - { title: Store, required: [note, shop], properties: { kind: { const: store }, note: { maxLength: 9 }, shop: { type: string } } }
			""");

		Labels(mockup).Should().Equal(["Note *", "Kind", "Shop *"]);
		mockup.Should().Contain("- option: Home\n              - option: { text: Store, selected: true }\n");
		mockup.Should().Contain("- input: { value: Ring twice }\n");
	}

	[VerifyTest]
	[Row("required: [kind]", "", "Kind *", "Street")]
	[Row("required: [street]", "", "Kind", "Street *")]
	[Row("description: Home or store", "required: [kind], ", "Kind *", "Street")]
	[Row("discriminator: { propertyName: kind }\nrequired: [kind]", "", "Kind *", "Street")]
	public void TheSelectThatStandsForARequiredFieldIsMarked(string around, string inside, string select, string field)
	{
		var mockup = Convert($$"""
			{{around}}
			oneOf:
			  - { title: Home, {{inside}}properties: { kind: { const: home }, street: { type: string } } }
			  - { title: Store, {{inside}}properties: { kind: { const: store }, shop: { type: string } } }
			""");

		Labels(mockup).Should().Equal([select, field]);
	}

	[VerifyTest]
	[Row("{ type: string, title: How you get it }", "", "How you get it")]
	[Row("{ type: string, title: How you get it }", ", title: Delivery", "How you get it")]
	[Row("{ type: string }", ", title: Delivery", "Delivery")]
	[Row("{ $ref: '#/$defs/Kind' }", "", "Kind")]
	public void TheSelectThatStandsForAFieldHasItsTitle(string around, string inside, string label)
	{
		var mockup = Convert($$"""
			properties: { kind: {{around}} }
			oneOf:
			  - { title: Home, properties: { kind: { const: home{{inside}} }, street: { type: string } } }
			  - { title: Store, properties: { kind: { const: store{{inside}} } } }
			$defs:
			  Kind: { type: string, title: Kinds of delivery }
			""");

		Labels(mockup).Should().Equal([label, "Street"]);
	}

	[VerifyTest]
	[Row(", description: On weekdays", ", description: In a van", "To your door", "On weekdays")]
	[Row("", ", description: In a van", "To your door", "In a van")]
	[Row("", "", "To your door", "To your door")]
	public void TheSelectThatStandsForAFieldHasItsDescriptionBeforeThatOfTheChosenSchema(string around, string inside, string chosen, string help)
	{
		var mockup = Convert($$"""
			properties: { kind: { type: string{{around}} } }
			oneOf:
			  - { title: Home, description: {{chosen}}, properties: { kind: { const: home{{inside}} } } }
			  - { title: Store, properties: { kind: { const: store } } }
			""");

		mockup.Should().Contain($"              - option: Store\n          - small.muted: {help}\n");
		TextsOf(mockup, "small").Should().Equal([help]);
	}

	[VerifyTest]
	[Row("", "enum: [a, b], default: b", "Beta")]
	[Row("", "examples: [b, a]", "Beta")]
	[Row("", "default: a, examples: [b]", "Alpha")]
	[Row("default: { kind: a }", "default: b", "Alpha")]
	[Row("default: { size: 4 }", "default: b", "Beta")]
	[Row("discriminator: { propertyName: kind }", "default: b", "Beta")]
	[Row("", "default: c", "Alpha")]
	public void TheValueOfTheFieldThatASelectStandsForChoosesTheSchema(string around, string field, string chosen)
	{
		var mockup = Convert($$"""
			{{around}}
			properties: { kind: { {{field}} } }
			oneOf:
			  - { title: Alpha, properties: { kind: { const: a }, alpha: { type: string } } }
			  - { title: Beta, properties: { kind: { const: b }, beta: { type: string } } }
			""");

		Labels(mockup).Should().Equal(["Kind", chosen]);
		mockup.Contains("- option: { text: Beta, selected: true }\n").Should().Be(chosen == "Beta");
	}

	[VerifyTest]
	public void AFieldThatTheObjectAroundAChoiceRequiresIsMarkedAndDrawnOnce()
	{
		var mockup = Convert("""
			required: [kind, street, size, floor, note]
			oneOf:
			  - title: Home
			    required: [note]
			    properties: { kind: { const: home }, street: { type: string } }
			    oneOf:
			      - { title: A flat, properties: { size: { const: flat }, floor: { type: integer } } }
			      - { title: A house, properties: { size: { const: house } } }
			  - { title: Store, properties: { kind: { const: store } } }
			""");

		Labels(mockup).Should().Equal(["Kind *", "Street *", "Size *", "Floor *", "Note *"]);
	}

	[VerifyTest]
	[Row("{ const: true }", "{ type: checkbox }")]
	[Row("{ const: false }", "{ type: checkbox }")]
	[Row("{ const: true, default: true }", "{ type: checkbox, checked: true }")]
	public void ABooleanConstantIsACheckBoxThatOnlyAGivenValueChecks(string schema, string input) =>
		Convert($"properties:\n  terms: {schema}\n").Should().Contain($"- input: {input}\n              - label: Terms\n");

	[VerifyTest]
	public void AOneOfOfConstantsIsASelectOfTheirTitlesAndOneOfRequiredListsIsNoChoice()
	{
		var mockup = Convert("""
			properties:
			  state: { oneOf: [{ const: new, title: Brand new }, { const: used }], default: used }
			  phone: { type: string }
			  email: { type: string }
			anyOf: [{ required: [phone] }, { required: [email] }]
			""");

		Labels(mockup).Should().Equal(["State", "Phone", "Email"]);
		mockup.Should().Contain("- option: Brand new\n              - option: { text: used, selected: true }\n");
	}

	[VerifyTest]
	public void ASchemaThatContainsItselfIsAButtonThatNamesIt()
	{
		var mockup = Convert("""
			title: Folder
			properties:
			  name: { type: string }
			  parent: { $ref: '#' }
			  folders: { type: array, items: { $ref: '#' } }
			  owner: { anyOf: [{ $ref: '#/$defs/FamilyMember' }, { type: 'null' }] }
			$defs:
			  FamilyMember: { properties: { mother: { $ref: '#/$defs/FamilyMember' }, folder: { $ref: '#' } } }
			""");

		Labels(mockup).Should().Equal(["Name", "Parent", "Folders", "Owner", "Mother", "Folder"]);
		Buttons(mockup).Should().Equal(["Add folder", "Add folder", "Add family member", "Add folder", "Submit"]);
	}

	[VerifyTest]
	[Row("$ref: '#/$defs/A'\n$defs:\n  A: { oneOf: [{ $ref: '#/$defs/B' }, { type: string }] }\n  B: { oneOf: [{ $ref: '#/$defs/A' }, { type: string }] }\n")]
	[Row("$ref: '#/$defs/A'\n$defs:\n  A: { type: array, items: { $ref: '#/$defs/A' } }\n")]
	[Row("properties: { a: { $ref: '#/$defs/A' } }\n$defs:\n  A: { type: array, items: { $ref: '#/$defs/A' } }\n")]
	[Row("$ref: '#/$defs/A'\n$defs:\n  A: { allOf: [{ $ref: '#/$defs/A' }, { properties: { a: { $ref: '#/$defs/A' } } }] }\n")]
	[Row("$ref: '#/$defs/A'\n$defs:\n  A: { properties: { l: { $ref: '#/$defs/E' }, r: { $ref: '#/$defs/E' } } }\n  E: { oneOf: [{ $ref: '#/$defs/A' }, { type: number }] }\n")]
	[Row("$ref: '#/$defs/A'\n$defs:\n  A: { prefixItems: [{ $ref: '#/$defs/A' }, { $ref: '#/$defs/A' }], items: { $ref: '#/$defs/A' } }\n")]
	public void EveryKindOfCycleEnds(string schema) => Convert(schema).Length.Should().BeLessThan(2000);

	[VerifyTest]
	public void AMixinOfASchemaAndOfOneOfItsFieldsIsNoCycle()
	{
		var mockup = Convert("""
			allOf: [{ $ref: '#/$defs/Named' }, { properties: { owner: { allOf: [{ $ref: '#/$defs/Named' }, { properties: { age: { type: integer } } }] } } }]
			$defs:
			  Named: { properties: { name: { type: string } } }
			""");

		Labels(mockup).Should().Equal(["Name", "Owner", "Name", "Age"]);
	}

	[VerifyTest]
	public void TheFourthGroupDownIsAButton()
	{
		var schema = "{ type: string }";
		foreach (var name in (string[])["five", "four", "three", "two"])
		{
			schema = $"{{ properties: {{ {name}: {schema} }} }}";
		}

		var mockup = Convert($"properties:\n  one: {schema}\n");

		Labels(mockup).Should().Equal(["One", "Two", "Three", "Four"]);
		Buttons(mockup).Should().Equal(["Add four", "Submit"]);
	}

	[VerifyTest]
	public void ATextTooLongForItsBoxIsCutWithAnEllipsisAndALongValueIsInATextarea()
	{
		var mockup = Convert($$"""
			title: {{new string('W', 60)}}
			properties:
			  link: { type: string, format: uri, default: 'https://shop.example/{{new string('a', 90)}}', description: 'See https://shop.example/{{new string('b', 90)}} for more' }
			  note: { type: string, default: '{{string.Join(' ', Enumerable.Repeat("word", 30))}}' }
			  essay: { type: string, default: '{{string.Join(' ', Enumerable.Repeat("word", 300))}}' }
			""");

		mockup.Should().Contain("WWW…\n");
		mockup.Should().Contain("aaa…, type: url }");
		mockup.Should().Contain("bbb… for more\n");
		mockup.Should().Contain($"- textarea: {{ value: {string.Join(' ', Enumerable.Repeat("word", 30))} }}\n");
		mockup.Should().Contain("… }\n");
	}

	[VerifyTest]
	public void ARootThatDescribesNothingGivesTheFormOfItsDefinitionsWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var mockup = NotNull(Mockup.FromSchema("$defs:\n  Money: { properties: { amount: { type: number } } }\n  Note: { type: string }\n", diagnostics));

		Labels(mockup).Should().Equal(["Money", "Amount", "Note"]);
		diagnostics.ConvertAll(d => d.ToString()).Should().Equal(["1:1: warning: The root of the schema describes no value, so the form holds each of its named schemas. Give the root a $ref to one of them for the form of that one alone."]);
	}

	[VerifyTest]
	[Row("type: string\nformat: email\n", "input: { type: email }")]
	[Row("type: boolean\n", "input: { type: checkbox }")]
	[Row("enum: [a, b]\n", "select:")]
	[Row("type: array\nitems: { type: string }\n", "input.grow:")]
	[Row("oneOf: [{ type: string }, { type: number }]\n", "select:")]
	public void ARootThatIsNoObjectHasAForm(string schema, string control) => Convert(schema).Should().Contain($"- {control}\n");

	[VerifyTest]
	[Row("{}", "1:1: error: The root of the schema describes no value")]
	[Row("true", "1:1: error: The root of the schema describes no value")]
	[Row("type: object\n", "1:1: error: The root of the schema describes no value")]
	[Row("properties:\n  a: { $ref: '#/$defs/B' }\n", "2:14: error: The $ref '#/$defs/B' points to no schema in the document.")]
	[Row("[1, 2]", "1:1: error: A JSON Schema is an object of keywords")]
	[Row("{ \"type\": ", "1:")]
	[Row("", "1:1: error: ")]
	public void ASchemaWithNoFormGivesNullAndAnErrorAtItsPlace(string schema, string error)
	{
		var diagnostics = new List<MermaidDiagnostic>();

		Mockup.FromSchema(schema, diagnostics).Should().BeNull();

		diagnostics.FindAll(d => d.Severity == DiagnosticSeverity.Error).Should().NotBeEmpty();
		diagnostics[^1].ToString().Should().StartWith(error);
	}

	[VerifyTest]
	public void FrontMatterAndTheKeywordLineAreNotPartOfTheSchemaAndAProblemKeepsItsLine()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var mockup = NotNull(Mockup.FromSchema("---\ntitle: Shop\n---\n\njsonschema\nproperties:\n  a: { $ref: other.json }\n", diagnostics));

		Labels(mockup).Should().Equal(["A"]);
		Buttons(mockup).Should().Equal(["Add a", "Submit"]);
		(Single(diagnostics).Line, diagnostics[0].Severity).Should().Be((7, DiagnosticSeverity.Warning));
		Labels(Convert("---\nproperties:\n  b: { type: string }\n")).Should().Equal(["B"]);
	}

	[VerifyTest]
	public void TheCanvasTakesItsWidthAndTheTextsAreCutToIt()
	{
		var mockup = NotNull(Mockup.FromSchema("properties: { code: { type: string, format: uri, default: 'https://shop.example/orders' } }", [], 200));

		mockup.Should().Contain("canvas: { width: 200 }\n");
		mockup.Should().Contain("…, type: url }");
		Problems(mockup).Should().BeEmpty();
		Throws<ArgumentOutOfRangeException>(() => Mockup.FromSchema("type: string", [], 0));
	}

	[VerifyTest]
	public void AFormOfMoreElementsThanTheLimitIsRefused()
	{
		var fields = string.Join(", ", Enumerable.Range(0, 30).Select(i => $"f{i}: {{ $ref: '#/$defs/NEXT' }}"));
		var schema = $"properties: {{ {fields.Replace("NEXT", "A", StringComparison.Ordinal)} }}\n$defs:\n  A: {{ properties: {{ {fields.Replace("NEXT", "B", StringComparison.Ordinal)} }} }}\n  B: {{ properties: {{ {fields.Replace("NEXT", "C", StringComparison.Ordinal)} }} }}\n  C: {{ type: string }}\n";

		Throws<MermaidResourceLimitException>(() => Mockup.FromSchema(schema, [])).LimitName.Should().Be(nameof(ResourceLimits.MaxElements));
	}

	[VerifyTest]
	[Row("shippingAddress", "Shipping address")]
	[Row("postal_code", "Postal code")]
	[Row("first-name", "First name")]
	[Row("customerId", "Customer ID")]
	[Row("customerIDs", "Customer IDs")]
	[Row("URLPath", "URL path")]
	[Row("order.customer", "Order customer")]
	[Row("ISBN", "ISBN")]
	[Row("COUNTRY_CODE", "Country code")]
	[Row("DESCRIPTION", "Description")]
	[Row("last4", "Last4")]
	[Row("line2Text", "Line2 text")]
	[Row("$type", "Type")]
	[Row("X", "X")]
	[Row("öffnungsZeit", "Öffnungs zeit")]
	[Row("Full name", "Full name")]
	[Row("__", "__")]
	[Row("", "")]
	public void AFieldsNameIsItsWords(string name, string words) => MockupFormTexts.Words(name).Should().Be(words);

	[VerifyTest]
	public void TheFormOfAnyValidSchemaPassesTheCheck() =>
		JsonSchemaGenerator.Document.Sample(
			document =>
			{
				if (Mockup.FromSchema(RoundTripPropertyTests.Mermaid.Write(document), []) is { } mockup)
				{
					Problems(mockup).Should().BeEmpty(mockup);
				}
			},
			iter: 300);

	private static readonly Gen<string> Texts =
		from parts in Gen.OneOf("WWWWWWWW", "a", "iiiiiiiiiiiiiii", " ", " ", "$price", "auto", "https://shop.example/", "\u00e9\u4e2d\u6587", "\ud83d\udcda", ": ", "#", "- ", "\"", "…", "\n", "\n\n").Array[0, 40]
		select string.Concat(parts);

	[VerifyTest]
	public void AnyTextOfASchemaFitsItsBox() =>
		Gen.Select(Texts, Texts, Texts, Texts, Gen.OneOf("email", "date", "password", "none")).Sample(
			(label, help, value, name, format) =>
			{
				name = "n " + name;
				string Json(string text) => System.Text.Json.JsonSerializer.Serialize(text);
				var field = $$"""{ "title": {{Json(label)}}, "description": {{Json(help)}}, "default": {{Json(value)}}""";
				var typed = format == "none" ? "" : $", \"format\": \"{format}\"";
				var mockup = Convert($$"""
					{
					  "title": {{Json(label)}},
					  "description": {{Json(help)}},
					  "required": [{{Json(name)}}, "a"],
					  "properties": {
					    {{Json(name)}}: { "type": "object", "properties": { "a": {{field}}, "type": "string"{{typed}} }, "b": {{field}}, "type": "boolean" } } },
					    "a": { "type": "array", "items": {{field}}, "type": "string"{{typed}} } },
					    "b": { "enum": [{{Json(value)}}, {{Json(label)}}] },
					    "c": {{field}}, "oneOf": [{ "title": {{Json(name)}}, "type": "object", "properties": { "c": { "$ref": "#" } } }, { "type": "number" }] },
					    "d": {{field}}, "maxLength": 500 }
					  }
					}
					""");
			},
			iter: 300);

	private static string Convert(string schema)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mockup = Mockup.FromSchema(schema, diagnostics);
		diagnostics.Should().BeEmpty(string.Join('\n', diagnostics));
		Problems(NotNull(mockup)).Should().BeEmpty(mockup!);
		return mockup!;
	}

	/// <summary>The problems of a mockup in the default look and in a dark one.</summary>
	internal static List<string> Problems(string mockup)
	{
		if (!Mockup.Default.TryParse(mockup, out var document, out var problems))
		{
			return [.. problems.Select(p => p.ToString())];
		}

		var found = new List<MermaidDiagnostic>(problems);
		foreach (var theme in (string[])["default", "dark"])
		{
			document!.FrontMatterConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["theme"] = MermaidValue.FromString(theme) });
			Mockup.Default.Render(document, new RenderOptions { Diagnostics = found });
		}

		return found.ConvertAll(p => p.ToString());
	}

	/// <summary>The text of each label and legend, in the order they are drawn, with the mark of a required field.</summary>
	private static List<string> Labels(string mockup) => TextsOf(mockup, "label", "legend");

	private static List<string> Buttons(string mockup) => TextsOf(mockup, "button");

	private static List<string> TextsOf(string mockup, params string[] tags)
	{
		var texts = new List<string>();
		Walk(((MockupDocument)Mockup.Default.Parse(mockup)).Body);
		return texts;

		void Walk(List<MockupElement> elements)
		{
			foreach (var element in elements)
			{
				if (tags.Contains(element.Tag))
				{
					texts.Add(element.Text ?? string.Join(' ', NotNull(element.Runs).Select(r => r.Text ?? r.Element!.Text)));
				}

				Walk(element.Children);
			}
		}
	}
}
