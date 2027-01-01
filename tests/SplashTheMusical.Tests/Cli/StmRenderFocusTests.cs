using System.Xml.Linq;
using SplashTheMusical.Tests.AsyncApi;
using SplashTheMusical.Tests.OpenApi;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm render</c> of an OpenAPI spec and an AsyncAPI document, and its <c>--focus</c>.</summary>
public class StmRenderFocusTests
{
	private const string Schema = "/plans/{id}/steps > POST > 201 > Step";

	[VerifyTest]
	[Row("plans.yaml")]
	[Row("plans.json")]
	public void ASpecFileWithNoKeywordLineDrawsItsPathsLevel(string name)
	{
		var spec = OpenApiCorpus.Source(name);
		var host = new MemoryHost { Files = { [name] = spec } };

		var code = Commands.StmCommand.Run(["render", name, "-o", "plans.svg"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		host.Files["plans.svg"].Should().Be(Mermaid.Default.RenderSvg(spec) + "\n");
		host.Files["plans.svg"].Should().Contain(">Paths</text>");
	}

	[VerifyTest]
	[Row("events.asyncapi.yaml", "shop.yaml")]
	[Row("asyncapi.json", "shop.json")]
	public void AnAsyncApiFileWithNoKeywordLineDrawsItsChannels(string file, string name)
	{
		var text = AsyncApiCorpus.Source(name);
		var host = new MemoryHost { Files = { [file] = text } };

		Commands.StmCommand.Run(["render", file, "-o", "channels.svg"], host).Should().Be(0);
		Commands.StmCommand.Run(["render", file, "--focus", "orderPlaced > countOrders > OrderPlaced > payload", "-o", "payload.svg"], host).Should().Be(0);

		host.Stderr.ToString().Should().BeEmpty();
		host.Files["channels.svg"].Should().Contain(">Channels</text>");
		host.Files["channels.svg"].Should().Contain(">receive</text>");
		host.Files["payload.svg"].Should().Contain(">customer</text>");
	}

	[VerifyTest]
	public void FocusDrawsTheLevelItNames()
	{
		var spec = OpenApiCorpus.Source("plans.yaml");
		var host = new MemoryHost { Files = { ["plans.yml"] = spec } };

		var code = Commands.StmCommand.Run(["render", "plans.yml", "--focus", Schema, "--attributes"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		host.Stdout.ToString().Should().Be(Mermaid.Default.RenderSvg(spec, new RenderOptions { Focus = Schema, Output = SvgOutput.Attributes }) + "\n");
		XDocument.Parse(host.Stdout.ToString()).Descendants().Where(e => (string?)e.Attribute("class") == "stm-level-title").Select(e => e.Value).Should().Equal(["Step"]);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelPrintsAWarningAndDrawsThePaths()
	{
		var spec = OpenApiCorpus.Source("plans.yaml");
		var host = new MemoryHost { Stdin = spec };

		var code = Commands.StmCommand.Run(["render", "--focus", "/plans > PUT"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().Be("warning: The focus '/plans > PUT' names no level, so the top level is shown. /plans has no row 'PUT'.\n");
		host.Stdout.ToString().Should().Be(Mermaid.Default.RenderSvg(spec) + "\n");
	}

	[VerifyTest]
	public void TheFocusOfTheConfigPrintsItsWarningToo()
	{
		var host = new MemoryHost { Stdin = "---\nconfig:\n  openapi:\n    focus: /nowhere\n---\n" + OpenApiCorpus.Source("plans.yaml") };

		var code = Commands.StmCommand.Run(["render"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().StartWith("warning: The focus '/nowhere' names no level");
	}

	[VerifyTest]
	public void FocusDoesNotApplyToADiagramThatIsNotASpec()
	{
		var host = new MemoryHost { Files = { ["flow.mmd"] = "flowchart LR\n  a --> b\n" } };

		var code = Commands.StmCommand.Run(["render", "flow.mmd", "--focus", "/plans"], host);

		code.Should().Be(1);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().Be("stm: flow.mmd is not drawn one level at a time, so --focus does not apply\n");
	}

	[VerifyTest]
	[Row("render --focus /a --focus /b", "stm: --focus is given twice")]
	[Row("render --focus", "stm: --focus needs a value")]
	[Row("format --focus /a", "stm: format has no option --focus")]
	public void AFocusOptionThatIsMisusedIsAUsageError(string args, string message)
	{
		var host = new MemoryHost { Stdin = OpenApiCorpus.Source("plans.yaml") };

		var code = Commands.StmCommand.Run(args.Split(' '), host);

		code.Should().Be(2);
		host.Stderr.ToString().Should().StartWith(message + "\n");
	}
}
