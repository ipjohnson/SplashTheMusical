using SplashTheMusical.Diagrams.AsyncApi;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Tests.AsyncApi;

public class AsyncApiDetectionTests
{
	private const string Rest = "info:\n  title: Shop\n  version: 1.0.0\nchannels: {}\n";

	[VerifyTest]
	[Row("asyncapi: 3.0.0\n" + Rest)]
	[Row("# The shop's events\n\nasyncapi: '3.1.0'\n" + Rest)]
	[Row("asyncapi: 2.6.0\n" + Rest)]
	[Row("'asyncapi': 3.0.0\n" + Rest)]
	[Row("%%{init: {\"theme\": \"dark\"}}%%\nasyncapi: 3.0.0\n" + Rest)]
	[Row("{\"asyncapi\": \"3.0.0\", \"info\": {\"title\": \"Shop\", \"version\": \"1\"}}")]
	[Row("{\n  \"info\": {\"title\": \"Shop {\\\"x\\\"} [\"},\n  \"asyncapi\": \"3.0.0\"\n}")]
	[Row("---\ntitle: Shop\n---\nasyncapi: 3.0.0\n" + Rest)]
	[Row("---\n{}\n---\n---\nasyncapi: 3.0.0\n" + Rest)]
	public void ADocumentIsKnownByItsFirstKeyOrByAJsonObjectWithTheKey(string source)
	{
		var document = Mermaid.Default.Parse(source);

		document.DiagramType.Should().Be("asyncapi");
		NotNull(document as AsyncApiDocument).ApiTitle.Should().StartWith("Shop");
	}

	[VerifyTest]
	[Row("channels: {}\nasyncapi: 3.0.0\n")]
	[Row("asyncapi_version: 3.0.0\n")]
	[Row("asyncapi:3.0.0\n")]
	[Row("{\"info\": {\"asyncapi\": \"3.0.0\"}}")]
	public void TextWhoseFirstKeyIsNotAsyncapiIsNoDocument(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		Single(diagnostics).Message.Should().StartWith("No diagram type detected");
	}

	[VerifyTest]
	public void ADocumentThatStartsWithTheDocumentMarkerNeedsFrontMatter()
	{
		Mermaid.Default.TryParse("---\nasyncapi: 3.0.0\n" + Rest, out _, out var diagnostics).Should().BeFalse();

		Single(diagnostics).Message.Should().Be("An AsyncAPI document that starts with --- needs front matter before it, because a first --- starts the front matter. Put ---, {} and --- on three lines before the document.");
	}

	[VerifyTest]
	public void TheModuleIsOneOfTheCores()
	{
		Mermaid.CoreModules.Should().Contain(AsyncApiModule.Instance);
		AsyncApiModule.Instance.Detect("asyncapi: 3.0.0\n").Should().BeTrue();
		AsyncApiModule.Instance.Detect("openapi: 3.0.0\n").Should().BeFalse();
		Mermaid.Default.Parse("architecture-beta\n  group api(cloud)[API]\n").DiagramType.Should().Be("architecture");
	}

	[VerifyTest]
	[Row("title: A\n$schema: https://json-schema.org/x\n", 17)]
	[Row("# c\n\"$schema\" : x\n", 15)]
	[Row("{\"title\": \"A\", \"$schema\": \"x\"}", 25)]
	[Row("a:\n  $schema: x\n", -1)]
	[Row("a: 1\n---\n$schema: x\n", -1)]
	[Row("a: 1\n...\n$schema: x\n", -1)]
	[Row("---\n$schema: x\n", -1)]
	public void ValueOfFindsAKeyAnywhereAtTheTopOfADocument(string text, int offset) =>
		DocumentKey.ValueOf(text, "$schema", allowMarker: false).Should().Be(offset);
}
