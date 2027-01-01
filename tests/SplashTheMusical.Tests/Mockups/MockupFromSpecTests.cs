using CsCheck;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.JsonSchema;
using SplashTheMusical.Tests.OpenApi;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <see cref="Mockup.FromSchema"/> with a focus: the form of a body or a schema of an OpenAPI spec, and of a schema
/// inside a JSON Schema.
/// </summary>
public class MockupFromSpecTests
{
	private const string Spec = "form-bodies.yaml";

	public static IEnumerable<string> Cases() => OpenApiCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachBodyThatTheErrorListsHasAFormWithNoProblem(string name)
	{
		var source = OpenApiCorpus.Source(name);

		var bodies = Bodies(source);

		foreach (var body in bodies)
		{
			Convert(source, body);
		}

		bodies.Distinct().Should().HaveCount(bodies.Count);
		if (name == "plans.yaml")
		{
			bodies.Should().Equal(Bodies(OpenApiCorpus.Source("plans.json")));
			bodies.Should().NotBeEmpty();
		}
	}

	[VerifyTest]
	public void EachBodyOfAnySpecHasAFormWithNoProblem() =>
		OpenApiGenerator.Document.Sample(
			document =>
			{
				var source = RoundTripPropertyTests.Mermaid.Write(document);
				foreach (var body in Bodies(source))
				{
					Convert(source, body);
				}
			},
			iter: 200);

	[VerifyTest]
	[Row("/orders > POST > body", "New order")]
	[Row("/orders > POST > body > application/json", "New order")]
	[Row("/orders > GET > 200 > Order", "New order")]
	[Row("/orders > POST > body > Order > address", "Address")]
	[Row("/orders/{id}/note > PUT > body", "Write a note on the order")]
	[Row("/orders/{id}/note > PUT > body > application/json", "Write a note on the order")]
	[Row("/orders/{id}/note > PUT > body > application/json > author", "Author")]
	[Row("/orders/{id}/payment > POST > body", "Payment")]
	[Row("/orders > GET > parameters > body", "Body")]
	[Row("/orders > POST > 201 > application/json", null)]
	public void TheHeadingIsTheTitleOrTheNameOfTheSchemaOrTheSummaryOfTheOperation(string focus, string? heading)
	{
		var mockup = Convert(OpenApiCorpus.Source(Spec), focus);

		if (heading is null)
		{
			mockup.Should().NotContain("h2");
		}
		else
		{
			mockup.Should().Contain($"- h2: {heading}\n");
		}
	}

	[VerifyTest]
	public void AnOperationWithNeitherASummaryNorANamedSchemaIsHeadedRequestBody() =>
		Convert(Body("application/json: { schema: { properties: { a: { type: string } } } }"), "/a > POST > body").Should().Contain("- h2: Request body\n");

	[VerifyTest]
	public void ABodyIsItsFirstMediaTypeThatHasASchema()
	{
		var source = OpenApiCorpus.Source(Spec);

		Convert(source, "/orders/{id}/note > PUT > body").Should().Be(Convert(source, "/orders/{id}/note > PUT > body > application/json"));
		var text = Convert(Body("text/plain: { schema: { type: string, maxLength: 500 } }, application/json: { schema: { type: number } }"), "/a > POST > body");
		text.Should().Contain("- textarea:\n");
		text.Should().NotContain("number");
	}

	[VerifyTest]
	public void AReadOnlyFieldIsLeftOutAndADiscriminatorIsTheSelectOfItsSchemas()
	{
		var source = OpenApiCorpus.Source(Spec);

		Convert(source, "/orders > POST > body").Should().NotContain("ID");
		var payment = Convert(source, "/orders/{id}/payment > POST > body");

		payment.Should().Contain("- Method\n              - span.fail: \"*\"\n          - select:\n              - option: Card payment\n              - option: Invoice payment\n");
		payment.Should().NotContain("- label: Method");
	}

	[VerifyTest]
	public void AParameterNamedBodyIsNotListedAsABody() =>
		Bodies(OpenApiCorpus.Source(Spec)).Should().Equal(["/orders/{id}/note > PUT > body", "/orders/{id}/payment > POST > body", "/orders > POST > body"]);

	[VerifyTest]
	public void APathWithASeparatorAndABodyOfTheRootPathAreListedAsAFocusThatNamesThem()
	{
		const string Operation = "{ post: { requestBody: { content: { application/json: { schema: { type: string } } } } } }";
		var source = $"openapi: 3.1.0\npaths:\n  /: {Operation}\n  /a>b: {Operation}\n";

		var bodies = Bodies(source);

		bodies.Should().Equal(["/a\\>b > POST > body", "POST > body"]);
		foreach (var body in bodies)
		{
			Convert(source, body);
		}
	}

	[VerifyTest]
	public void ASpecWithNoBodySaysSo()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		Mockup.FromSchema("openapi: 3.1.0\npaths: { /a: { get: { summary: Read } } }\n", diagnostics, focus: " ").Should().BeNull();

		Single(diagnostics).Message.Should().Be("An OpenAPI spec holds many schemas, so its form needs a focus that names a body or a schema. It has no body with a form.");
	}

	[VerifyTest]
	[Row("---\n")]
	[Row("---\ntitle: Shop\n---\n")]
	[Row("# The shop\n")]
	public void ASpecIsKnownAfterAMarkerFrontMatterOrAComment(string before) =>
		Convert(before + OpenApiCorpus.Source("plans.yaml"), "/plans > POST > body").Should().Contain("- form:\n");

	[VerifyTest]
	public void ASpecWhoseSchemasContainThemselvesGivesAFormThatEnds()
	{
		const string Source = """
			openapi: 3.0.3
			paths:
			  /pets:
			    post:
			      requestBody: { content: { application/json: { schema: { $ref: '#/components/schemas/Pet' } } } }
			components:
			  schemas:
			    Pet:
			      required: [kind]
			      properties: { kind: { type: string }, friend: { $ref: '#/components/schemas/Pet' } }
			      oneOf: [{ $ref: '#/components/schemas/Cat' }, { $ref: '#/components/schemas/Dog' }]
			      discriminator: { propertyName: kind }
			    Cat: { allOf: [{ $ref: '#/components/schemas/Pet' }, { properties: { lives: { type: integer } } }] }
			    Dog: { allOf: [{ $ref: '#/components/schemas/Pet' }, { properties: { tricks: { type: array, items: { type: string } } } }] }

			""";

		Convert(Source, "/pets > POST > body").Should().Contain("- option: Dog\n");
	}

	[VerifyTest]
	[Row("address", "Address")]
	[Row("$defs > Address", "Address")]
	public void AFocusNamesASchemaInsideAJsonSchemaAsRenderTakesIt(string focus, string heading) =>
		Convert(JsonSchemaCorpus.Source("user.schema.json"), focus).Should().Contain($"- h2: {heading}\n");

	[VerifyTest]
	public void AFocusedSchemaThatDescribesNoValueIsAnErrorAndNotTheFormOfTheDefinitions()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		Mockup.FromSchema("properties: { a: { type: object } }\n$defs: { Any: { type: object }, B: { type: string } }\n", diagnostics, focus: "$defs > Any").Should().BeNull();

		Single(diagnostics).ToString().Should().Be("error: The schema at '$defs > Any' describes no value, so it has no form.");
	}

	private static string Body(string content) =>
		$"openapi: 3.1.0\npaths: {{ /a: {{ post: {{ requestBody: {{ content: {{ {content} }} }} }} }} }}\n";

	/// <summary>The trails that the error of a spec without a focus lists, each of which names the level of a body.</summary>
	private static List<string> Bodies(string source)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		Mockup.FromSchema(source, diagnostics).Should().BeNull();
		var bodies = new List<string>();
		foreach (var line in Single(diagnostics).Message.Split('\n')[1..])
		{
			bodies.Add(line.Trim()[1..^1]);
		}

		var tree = OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse(source));
		foreach (var body in bodies)
		{
			NotNull(LevelTrail.TryResolve(tree, body, out _)).Level.CrumbText.Should().Be("body");
		}

		return bodies;
	}

	private static string Convert(string source, string focus)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mockup = Mockup.FromSchema(source, diagnostics, focus: focus);
		diagnostics.Should().BeEmpty(string.Join('\n', diagnostics));
		MockupFromSchemaTests.Problems(NotNull(mockup)).Should().BeEmpty(mockup!);
		return mockup!;
	}
}
