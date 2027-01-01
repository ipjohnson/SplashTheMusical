using System.Xml.Linq;
using SplashTheMusical.Tests.JsonSchema;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm render</c> of a JSON Schema file, by its content and by its ending.</summary>
public class StmRenderSchemaTests
{
	[VerifyTest]
	[Row("user.schema.json")]
	[Row("user.json")]
	public void ASchemaFileDrawsItsRootsFields(string file)
	{
		var svg = Render([file], file, JsonSchemaCorpus.Source("user.schema.json"));

		Texts(svg, "stm-level-title").Should().Equal(["User"]);
		Texts(svg, "stm-level-name").Should().Contain("email");
	}

	[VerifyTest]
	public void FocusDrawsTheLevelOfTheSchemaThatAFieldReferences()
	{
		var svg = Render(["user.schema.json", "--focus", "address"], "user.schema.json", JsonSchemaCorpus.Source("user.schema.json"));

		Texts(svg, "stm-level-title").Should().Equal(["Address"]);
		Texts(svg, "stm-level-crumb").Should().Equal(["User", "Address"]);
	}

	[VerifyTest]
	[Row("part.schema.json", "{\"title\": \"Part\", \"properties\": {\"name\": {\"type\": \"string\"}}}")]
	[Row("part.schema.yaml", "title: Part\nproperties:\n  name: { type: string }\n")]
	[Row("part.schema.yaml", "---\ntitle: Part\nproperties:\n  name: { type: string }\n")]
	[Row("part.yaml", "---\n$schema: https://json-schema.org/draft/2020-12/schema\ntitle: Part\nproperties:\n  name: { type: string }\n")]
	[Row("part.schema.json", "{\"title\": \"Part\", \"properties\": {\"name\": {\"$schema\": \"https://tool.example/c.json\"}}}")]
	[Row("part.schema.json", "jsonschema\n{\"$schema\": \"https://shop.example/meta.json\", \"title\": \"Part\", \"type\": \"string\"}")]
	public void AFileOfTheSchemaEndingAndOneThatStartsWithTheMarkerAreSchemas(string file, string text) =>
		Texts(Render([file], file, text), "stm-level-title").Should().Equal(["Part"]);

	[VerifyTest]
	[Row("tool.config.json", "{\"$schema\": \"https://tool.example/config.schema.json\", \"compiler\": {\"strict\": true}}")]
	[Row("tool.yaml", "$schema: https://tool.example/config.schema.json\ncompiler:\n  strict: true\n")]
	[Row("tool.schema.json", "{\"$schema\": \"https://tool.example/config.schema.json\", \"a\": {\"b\": 1}}")]
	[Row("tool.schema.json", "{\"a\": {\"b\": 1}, \"$schema\": \"./config.schema.json\"}")]
	[Row("tool.schema.yaml", "$schema: https://tool.example/c.json\ncompiler:\n  strict: true\n")]
	[Row("tool.schema.yaml", "---\ncompiler:\n  strict: true\n$schema: https://tool.example/c.json\n")]
	[Row("shop.schema.yml", "shop.settings:\n  type: config_object\n")]
	public void AConfigThatNamesTheSchemaOfItsToolIsADataDocument(string file, string text)
	{
		var host = new MemoryHost { Files = { [file] = text } };

		Commands.StmCommand.Run(["render", file], host).Should().Be(0);

		host.Stdout.ToString().Should().Be(Mermaid.Default.RenderSvg((file.EndsWith("json", StringComparison.Ordinal) ? "json\n" : "yaml\n") + text) + "\n");
	}

	[VerifyTest]
	public void AProblemOfAFileWithNoSchemaKeyHasItsOwnLine()
	{
		var host = new MemoryHost { Files = { ["part.schema.json"] = "{\n  \"properties\": {\n    \"a\": { \"$ref\": \"#/$defs/B\" }\n  }\n}\n" } };

		Commands.StmCommand.Run(["parse", "part.schema.json"], host).Should().Be(1);

		(host.Stdout.ToString() + host.Stderr).Should().Contain("3:20: error: The $ref '#/$defs/B' points to no schema in the document.");
	}

	private static XDocument Render(string[] args, string file, string text)
	{
		var host = new MemoryHost { Files = { [file] = text } };

		var code = Commands.StmCommand.Run(["render", .. args], host);

		host.Stderr.ToString().Should().BeEmpty();
		code.Should().Be(0);
		return XDocument.Parse(host.Stdout.ToString());
	}

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}
