using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on a <c>.json</c>, <c>.yaml</c>, <c>.yml</c> or <c>.toml</c> file, which it reads as a data document.</summary>
public class StmDataFileTests
{
	[VerifyTest]
	[Row("a.toml", "toml", "[package]\nname = \"splash\"\n")]
	[Row("a.json", "json", "{\"name\": \"splash\"}\n")]
	[Row("a.yaml", "yaml", "name: splash\n")]
	[Row("A.YML", "yaml", "---\nname: splash\n")]
	public void RenderOfADataFileDrawsItAsADataDocumentOfItsFormat(string file, string keyword, string text)
	{
		var host = new MemoryHost { Files = { [file] = text } };

		var code = Commands.StmCommand.Run(["render", file, "-o", "a.svg"], host);

		code.Should().Be(0, host.Stderr.ToString());
		host.Stderr.ToString().Should().BeEmpty();
		host.Files["a.svg"].Should().Be(Mermaid.Default.RenderSvg(keyword + "\n" + text) + "\n");
	}

	[VerifyTest]
	public void AFileWhoseFirstLineIsAKeywordIsReadAsItIs()
	{
		var host = new MemoryHost { Files = { ["a.json"] = "yaml\nname: splash\n" } };

		Commands.StmCommand.Run(["render", "a.json", "-o", "a.svg"], host).Should().Be(0);

		host.Files["a.svg"].Should().Be(Mermaid.Default.RenderSvg("yaml\nname: splash\n") + "\n");
	}

	[VerifyTest]
	public void AnotherFileIsNotADataDocument()
	{
		var host = new MemoryHost { Files = { ["a.mmd"] = "{\"name\": \"splash\"}\n" }, Stdin = "{}" };

		Commands.StmCommand.Run(["render", "a.mmd"], host).Should().Be(1);
		Commands.StmCommand.Run(["render"], host).Should().Be(1);
	}

	[VerifyTest]
	public void AProblemNamesItsLineInTheFile()
	{
		var host = new MemoryHost { Files = { ["a.json"] = "{\n  \"a\": 1,\n  \"b\" 2\n}\n" } };

		var code = Commands.StmCommand.Run(["parse", "a.json"], host);

		code.Should().Be(1);
		host.Stdout.ToString().Should().StartWith("3:7: error: ");
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelIsPrintedAsAWarning()
	{
		var host = new MemoryHost { Files = { ["a.yaml"] = "a: 1\n", ["c.json"] = "{\"data\": {\"focus\": \"missing\"}}" } };

		Commands.StmCommand.Run(["render", "a.yaml", "-o", "a.svg", "--config", "c.json"], host).Should().Be(0);
		Commands.StmCommand.Run(["render", "a.yaml", "-o", "b.svg"], host).Should().Be(0);

		host.Stderr.ToString().Should().Be("warning: The focus 'missing' names no level, so the top level is shown. root has no row 'missing'.\n");
	}

	[VerifyTest]
	public void FormatWritesTheFileBackWithoutTheKeywordLine()
	{
		var host = new MemoryHost { Files = { ["a.toml"] = "# kept\r\na = 1\r\n" } };

		Commands.StmCommand.Run(["format", "a.toml", "-o", "b.toml"], host).Should().Be(0);

		host.Files["b.toml"].Should().Be("# kept\na = 1\n");
	}
}
