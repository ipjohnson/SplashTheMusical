using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Schemas;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.JsonSchema;

public class JsonSchemaDetectionTests
{
	public static IEnumerable<string> Addresses()
	{
		foreach (var draft in new[] { "draft-04/schema", "draft-06/schema", "draft-07/schema", "draft/2019-09/schema", "draft/2020-12/schema", "schema" })
		{
			foreach (var scheme in new[] { "http", "https" })
			{
				yield return $"{scheme}://json-schema.org/{draft}";
				yield return $"{scheme}://json-schema.org/{draft}#";
			}
		}
	}

	[VerifyTest]
	[RowSource(nameof(Addresses))]
	public void ASchemaIsKnownByAnAddressOfJsonSchemaOrgInJsonAndInYaml(string address)
	{
		foreach (var source in new[]
		{
			$"{{\"$schema\": \"{address}\", \"type\": \"object\"}}",
			$"{{\n  \"title\": \"A {{ of\",\n  \"properties\": {{\"$schema\": {{}}}},\n  \"$schema\": \"{address}\"\n}}",
			$"$schema: {address}\ntype: object\n",
			$"$schema: '{address}'\ntype: object\n",
			$"# A comment\ntitle: Shelf\nproperties:\n  a: true\n\"$schema\": \"{address}\" # the draft\n",
		})
		{
			var document = Mermaid.Default.Parse(source);

			document.DiagramType.Should().Be("jsonschema");
			NotNull(document as JsonSchemaDocument).HasKeyword.Should().BeFalse();
		}
	}

	[VerifyTest]
	public void AnEscapedSlashOfJsonIsASlash() =>
		Mermaid.Default.Parse("{\"$schema\": \"http:\\/\\/json-schema.org\\/draft-07\\/schema#\"}").DiagramType.Should().Be("jsonschema");

	[VerifyTest]
	[Row("{\"$schema\": \"https://json.schemastore.org/tsconfig\", \"compilerOptions\": {}}")]
	[Row("{\"$schema\": \"./node_modules/tool/config.schema.json\"}")]
	[Row("{\"$schema\": \"https://json-schema.org.example.com/draft-07/schema#\"}")]
	[Row("{\"$schema\": \"https://example.com/json-schema.org/draft-07/schema#\"}")]
	[Row("{\"$schema\": \"json-schema.org/draft-07/schema#\"}")]
	[Row("{\"$schema\": 7, \"home\": \"http://json-schema.org/\"}")]
	[Row("{\"schema\": {\"$schema\": \"http://json-schema.org/draft-07/schema#\"}}")]
	[Row("{\"tools\": [{\"$schema\": \"http://json-schema.org/draft-07/schema#\"}]}")]
	[Row("{\"schema\": \"http://json-schema.org/draft-07/schema#\"}")]
	[Row("[{\"$schema\": \"http://json-schema.org/draft-07/schema#\"}]")]
	[Row("schema:\n  $schema: http://json-schema.org/draft-07/schema#\n")]
	[Row("$schema: https://tool.example/config.json\nsee: http://json-schema.org/\n")]
	[Row("a: 1\n---\n$schema: http://json-schema.org/draft-07/schema#\n")]
	public void ADocumentOfAnotherSchemaIsNoSchemaAndAFileOfItStaysADataDocument(string text)
	{
		JsonSchemaDetector.IsSchema(text, allowMarker: true).Should().BeFalse();
		Mermaid.Default.TryParse(text, out _, out _).Should().BeFalse();
		var format = text[0] is '{' or '[' ? "json" : "yaml";
		var file = "tool.config." + format;
		var host = new MemoryHost { Files = { [file] = text } };
		Commands.StmCommand.Run(["render", file, "-o", "a.svg"], host).Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		host.Files["a.svg"].Should().Be(Mermaid.Default.RenderSvg($"{format}\n{text}") + "\n");
		host.Files["a.svg"].Should().Contain(">root</text>");
	}

	[VerifyTest]
	[Row("json\n{\"$schema\": \"http://json-schema.org/draft-07/schema#\"}")]
	[Row("json\n{\n\"$schema\": \"http://json-schema.org/draft-07/schema#\"\n}")]
	[Row("yaml\n$schema: http://json-schema.org/draft-07/schema#\n")]
	public void TheKeywordLineOfADataDocumentDecides(string source) => Mermaid.Default.Parse(source).DiagramType.Should().Be("data");

	[VerifyTest]
	[Row("jsonschema\n{\"type\": \"object\"}")]
	[Row("jsonschema \t\r\ntype: object\r\n")]
	[Row("%% A comment\njsonschema\ntype: object\n")]
	[Row("---\ntitle: Shelf\n---\njsonschema\ntype: object\n")]
	[Row("jsonschema\n---\ntype: object\n")]
	[Row("jsonschema\n$schema: https://shop.example/meta.json\n")]
	[Row("jsonschema\ntrue\n")]
	public void TheKeywordLineMakesAnyDocumentASchema(string source)
	{
		var document = Mermaid.Default.Parse(source);

		NotNull(document as JsonSchemaDocument).HasKeyword.Should().BeTrue();
		JsonSchemaModule.Instance.Detect("jsonschema\ntype: object\n").Should().BeTrue();
		JsonSchemaModule.Instance.Detect("jsonschemas\n").Should().BeFalse();
	}

	[VerifyTest]
	public void AnOpenApiSpecWithASchemaKeyIsASpec() =>
		Mermaid.Default.Parse("{\"$schema\": \"http://json-schema.org/draft-07/schema#\", \"openapi\": \"3.1.0\", \"paths\": {}}").DiagramType.Should().Be("openapi");

	[VerifyTest]
	public void ASchemaThatStartsWithTheDocumentMarkerNeedsFrontMatterOrTheKeyword()
	{
		const string Schema = "---\ntitle: Shelf\n$schema: http://json-schema.org/draft-07/schema#\n";

		Mermaid.Default.TryParse(Schema, out _, out var diagnostics).Should().BeFalse();
		Mermaid.Default.Parse("---\n{}\n---\n" + Schema).DiagramType.Should().Be("jsonschema");

		Single(diagnostics).Message.Should().Be("A JSON Schema that starts with --- needs front matter or the keyword line jsonschema before it, because a first --- starts the front matter.");
	}

	[VerifyTest]
	[Row("http://json-schema.org/draft-04/schema#", "Draft4")]
	[Row("http://json-schema.org/draft-06/schema#", "Draft6")]
	[Row("https://json-schema.org/draft-07/schema", "Draft7")]
	[Row("http://json-schema.org/draft-07/hyper-schema#", "Draft7")]
	[Row("https://json-schema.org/draft/2019-09/schema", "Draft201909")]
	[Row("https://json-schema.org/draft/2020-12/schema", "Draft202012")]
	[Row("http://json-schema.org/schema#", "Draft202012")]
	public void TheSchemaNamesItsDraft(string address, string draft)
	{
		Mermaid.Default.TryParse($"{{\"$schema\": \"{address}\"}}", out var document, out var diagnostics).Should().BeTrue();

		diagnostics.Should().BeEmpty();
		NotNull(document as JsonSchemaDocument).Schema.Draft.ToString().Should().Be(draft);
	}

	[VerifyTest]
	public void ADraftThatStmDoesNotReadIsAWarningAtItsPlace()
	{
		Mermaid.Default.TryParse("{\n  \"$schema\": \"http://json-schema.org/draft-03/schema#\"\n}", out var document, out var diagnostics).Should().BeTrue();

		NotNull(document as JsonSchemaDocument).Schema.Draft.Should().Be(SchemaDraft.Draft202012);
		var warning = Single(diagnostics);
		warning.ToString().Should().Be("2:14: warning: STM reads the drafts 4, 6, 7, 2019-09 and 2020-12 of JSON Schema, and reads 'http://json-schema.org/draft-03/schema#' as draft 2020-12.");
	}
}
