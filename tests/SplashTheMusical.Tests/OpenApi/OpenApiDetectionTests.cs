using SplashTheMusical.Diagrams.OpenApi;

namespace SplashTheMusical.Tests.OpenApi;

public class OpenApiDetectionTests
{
	private const string Rest = "info:\n  title: Plans\n  version: 1.0.0\npaths: {}\n";

	[VerifyTest]
	[Row("openapi: 3.1.0\n" + Rest)]
	[Row("# The plans API\n\n# by the plans team\nopenapi: 3.0.3\n" + Rest)]
	[Row("'openapi': 3.1.0\n" + Rest)]
	[Row("\"openapi\" : 3.1.0\n" + Rest)]
	[Row("﻿openapi: 3.1.0\n" + Rest)]
	[Row("%%{init: {\"theme\": \"dark\"}}%%\nopenapi: 3.1.0\n" + Rest)]
	[Row("{\"openapi\": \"3.1.0\", \"info\": {\"title\": \"Plans\", \"version\": \"1\"}, \"paths\": {}}")]
	[Row("{\n  \"info\": {\"title\": \"Plans {\\\"x\\\"} [\", \"version\": \"1\"},\n  \"paths\": {},\n  \"openapi\": \"3.1.0\"\n}")]
	[Row("---\ntitle: Plans\n---\nopenapi: 3.1.0\n" + Rest)]
	[Row("---\n{}\n---\n---\nopenapi: 3.1.0\n" + Rest)]
	public void ASpecIsKnownByItsFirstKeyOrByAJsonObjectWithTheKey(string source)
	{
		var document = Mermaid.Default.Parse(source);

		document.DiagramType.Should().Be("openapi");
		NotNull(document as OpenApiDocument).Version.Should().StartWith("3.");
	}

	[VerifyTest]
	[Row("components: {}\nopenapi: 3.1.0\n")]
	[Row("openapi_version: 3.1.0\n")]
	[Row("openapi:3.1.0\n")]
	[Row("{\"info\": {\"openapi\": \"3.1.0\"}, \"paths\": {}}")]
	[Row("{\"swagger\": \"2.0\"}")]
	[Row("swagger: \"2.0\"\n")]
	public void TextWhoseFirstKeyIsNotOpenapiIsNoSpec(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		Single(diagnostics).Message.Should().StartWith("No diagram type detected");
	}

	[VerifyTest]
	public void ASpecThatStartsWithTheDocumentMarkerNeedsFrontMatter()
	{
		Mermaid.Default.TryParse("---\nopenapi: 3.1.0\n" + Rest, out _, out var diagnostics).Should().BeFalse();

		var error = Single(diagnostics);
		error.Message.Should().Be("An OpenAPI spec that starts with --- needs front matter before it, because a first --- starts the front matter. Put ---, {} and --- on three lines before the spec.");
		(error.Line, error.Column).Should().Be((1, 1));
	}

	[VerifyTest]
	public void TheKeywordsOfC4InASpecDoNotMakeItAC4Diagram() =>
		Mermaid.Default.Parse("openapi: 3.1.0\ninfo:\n  title: A C4Container of plans\n  version: 1.0.0\n").DiagramType.Should().Be("openapi");

	[VerifyTest]
	public void MermaidDiagramsAreDetectedAsBefore()
	{
		Mermaid.Default.Parse("pie\n  \"a\" : 1\n").DiagramType.Should().Be("pie");
		Mermaid.Default.TryParse("---\ntitle: x\n---\n---\npie\n", out _, out var diagnostics).Should().BeFalse();
		Single(diagnostics).Message.Should().StartWith("Diagrams beginning with --- are not valid.");
	}

	[VerifyTest]
	public void TheModuleDetectsASpecForAMermaidThatIsGivenIt()
	{
		OpenApiModule.Instance.Detect("openapi: 3.1.0\n").Should().BeTrue();
		OpenApiModule.Instance.Detect("{\"openapi\": \"3.1.0\"}").Should().BeTrue();
		OpenApiModule.Instance.Detect("---\nopenapi: 3.1.0\n").Should().BeFalse();
		OpenApiModule.Instance.Detect("pie\n").Should().BeFalse();
	}
}
