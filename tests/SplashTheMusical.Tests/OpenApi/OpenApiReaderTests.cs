using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Tests.OpenApi;

public class OpenApiReaderTests
{
	private const string Info = "info:\n  title: Plans\n  version: 1.2.0\n";

	[VerifyTest]
	public void TheDocumentKeepsTheSpecItsFormatAndItsInfo()
	{
		const string Spec = "openapi: 3.1.0\n" + Info + "paths: {}\n";
		var document = Read("---\ntitle: Drawn\n---\n" + Spec);

		document.Spec.Should().Be(Spec);
		document.Format.Should().Be(OpenApiFormat.Yaml);
		document.Version.Should().Be("3.1.0");
		document.ApiTitle.Should().Be("Plans");
		document.ApiVersion.Should().Be("1.2.0");
		document.Title.Should().Be("Drawn");
		Read("{\"openapi\": \"3.0.3\", \"info\": {\"title\": \"Plans\", \"version\": 2}}").Format.Should().Be(OpenApiFormat.Json);
	}

	[VerifyTest]
	[Row("3.0", "3.0")]
	[Row("3.1", "3.1")]
	[Row("3.0.0", "3.0.0")]
	[Row("\"3.1.1\"", "3.1.1")]
	public void TheVersionIs30Or31WithAnyPatch(string written, string version) =>
		Read($"openapi: {written}\n" + Info).Version.Should().Be(version);

	[VerifyTest]
	[Row("2.0", "2", 10)]
	[Row("\"3.2.0\"", "3.2.0", 10)]
	[Row("4.0.0", "4.0.0", 10)]
	[Row("~", "of no version", 10)]
	public void AnotherVersionIsAnErrorAtItsValue(string written, string named, int column)
	{
		var error = Error($"openapi: {written}\n" + Info);

		error.Message.Should().Be($"STM reads OpenAPI 3.0 and 3.1, and this spec is openapi {named}.");
		(error.Line, error.Column).Should().Be((1, column));
	}

	[VerifyTest]
	[Row("common.yaml#/components/schemas/Error", "common.yaml")]
	[Row("https://example.com/specs/common.json", "https://example.com/specs/common.json")]
	[Row("./schemas/Error.yaml", "./schemas/Error.yaml")]
	public void AReferenceToAnotherFileIsAnErrorThatNamesIt(string reference, string file)
	{
		var error = Error("openapi: 3.1.0\n" + Info + $"paths:\n  /plans:\n    get:\n      responses:\n        '400':\n          $ref: '{reference}'\n");

		error.Message.Should().Be($"The $ref '{reference}' refers to the file '{file}', and STM resolves a $ref only within the spec.");
		(error.Line, error.Column).Should().Be((10, 17));
	}

	[VerifyTest]
	public void AReferenceToNothingIsAnError()
	{
		var error = Error("{\"openapi\": \"3.1.0\",\n \"components\": {\"schemas\": {\"Plan\": {\"$ref\": \"#/components/schemas/Nope\"}}}}");

		error.Message.Should().Be("The $ref '#/components/schemas/Nope' points to nothing in the spec.");
		(error.Line, error.Column).Should().Be((2, 46));
	}

	[VerifyTest]
	public void AChainOfReferencesThatDoesNotEndIsAnError()
	{
		Mermaid.Default.TryParse("openapi: 3.1.0\ncomponents:\n  schemas:\n    A:\n      $ref: '#/components/schemas/B'\n    B:\n      $ref: '#/components/schemas/A'\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => $"{d.Line}:{d.Column} {d.Message}").Should().Equal([
			"5:13 The $ref '#/components/schemas/B' starts a chain of $ref that does not end.",
			"7:13 The $ref '#/components/schemas/A' starts a chain of $ref that does not end."]);
	}

	[VerifyTest]
	public void ReferencesResolveThroughEscapesAndAliases()
	{
		var document = Read(
			"openapi: 3.1.0\n" + Info +
			"paths:\n  /a~b/{id}:\n    get:\n      responses:\n        '200': &ok\n          description: Fine\n    put:\n      responses:\n        '200': *ok\n" +
			"components:\n  schemas:\n    a/b:\n      $ref: '#/paths/~1a~0b~1%7Bid%7D/get'\n");
		var references = new SchemaReferences(document.Root);

		SchemaValues.Text(SchemaValues.Get(references.Resolve("#/components/schemas/a~1b"), "$ref")).Should().Be("#/paths/~1a~0b~1%7Bid%7D/get");
		references.Deref(references.Resolve("#/components/schemas/a~1b"))!["responses"].Should().NotBeNull();
		references.Resolve("#/paths/~1a~0b~1%7Bid%7D/put/responses/200/description")!.String.Should().Be("Fine");
	}

	[VerifyTest]
	public void AReferenceInAnExampleIsData() =>
		Read("openapi: 3.1.0\ncomponents:\n  schemas:\n    Ref:\n      type: object\n      example:\n        $ref: other.yaml\n").Version.Should().Be("3.1.0");

	[VerifyTest]
	[Row("openapi: 3.1.0\npaths: [a, b]\n", "The paths of an OpenAPI spec are a mapping of each path to its operations.", 2, 8)]
	[Row("openapi: 3.1.0\npaths:\n  plans:\n    get: {}\n", "A path of an OpenAPI spec starts with /, and 'plans' does not.", 3, 3)]
	[Row("openapi: 3.1.0\npaths:\n  /plans: 4\n", "The path '/plans' is a mapping of its operations, such as get and post.", 3, 11)]
	[Row("openapi: 3.1.0\npaths:\n  /plans:\n    post: Add a plan\n", "The operation POST /plans is a mapping, such as of its summary and responses.", 4, 11)]
	[Row("openapi: 3.1.0\n---\nopenapi: 3.0.0\n", "An OpenAPI spec is one YAML document, and this text holds 2.", 3, 1)]
	[Row("{\"openapi\": \"3.1.0\",\n  \"paths\": {,}}", "Expected a string key.", 2, 13)]
	public void ASpecOfTheWrongShapeIsAnErrorAtItsPlace(string source, string message, int line, int column)
	{
		var error = Error(source);

		error.Message.Should().Be(message);
		(error.Line, error.Column).Should().Be((line, column));
	}

	[VerifyTest]
	public void APlaceCountsTheFrontMatterAndDirectivesBeforeTheSpec() =>
		Error("---\ntitle: Plans\n---\n%%{init: {}}%%\nopenapi: 2.0\n").Line.Should().Be(5);

	[VerifyTest]
	public void ARepeatedJsonKeyIsAWarningAndTheLastValueIsKept()
	{
		Mermaid.Default.TryParse("{\"openapi\": \"3.1.0\", \"info\": {\"title\": \"A\", \"title\": \"B\"}}", out var document, out var diagnostics).Should().BeTrue();

		Single(diagnostics).Severity.Should().Be(DiagnosticSeverity.Warning);
		NotNull(document as OpenApiDocument).ApiTitle.Should().Be("B");
	}

	[VerifyTest]
	[Row("openapi: 3.1.0\n" + Info)]
	[Row("{\"openapi\": \"3.1.0\"}\n")]
	public void TheWriterWritesTheSpecAsItIs(string source) =>
		Mermaid.Default.Write(Mermaid.Default.Parse(source)).Should().Be(source);

	[VerifyTest]
	public void TheWriterPutsFrontMatterBeforeASpecThatStartsWithTheMarker()
	{
		var document = Mermaid.Default.Parse("---\n# no title\n---\n---\nopenapi: 3.1.0\n" + Info);

		var written = Mermaid.Default.Write(document);

		written.Should().Be("---\n{}\n---\n---\nopenapi: 3.1.0\n" + Info);
		((OpenApiDocument)Mermaid.Default.Parse(written)).Spec.Should().Be(((OpenApiDocument)document).Spec);
		document.Title = "Plans";
		Mermaid.Default.Write(document).Should().Be("---\ntitle: Plans\n---\n---\nopenapi: 3.1.0\n" + Info);
	}

	private static OpenApiDocument Read(string source) => (OpenApiDocument)Mermaid.Default.Parse(source);

	private static MermaidDiagnostic Error(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		return Single(diagnostics);
	}
}
