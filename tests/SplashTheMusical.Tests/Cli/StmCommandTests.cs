using SplashTheMusical.Cli;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Cli;

public class StmCommandTests
{
	[VerifyTest]
	public void RenderWritesTheSvgOfStdinToStdout()
	{
		var (code, stdout, stderr) = Run("info", "render");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		SvgDocuments.Checked(stdout.TrimEnd('\n')).Should().Be(Mermaid.Default.RenderSvg("info"));
	}

	[VerifyTest]
	public void RenderReadsAFileAndWritesTheOutputFile()
	{
		var folder = Directory.CreateTempSubdirectory("stm-cli-").FullName;
		try
		{
			var input = Path.Combine(folder, "a.mmd");
			var output = Path.Combine(folder, "a.svg");
			File.WriteAllText(input, "info");

			var (code, stdout, _) = Run("", "render", input, "-o", output);

			code.Should().Be(0);
			stdout.Should().BeEmpty();
			File.ReadAllText(output).Should().Be(Mermaid.Default.RenderSvg("info") + "\n");
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[VerifyTest]
	public void TheThemeOptionOverridesTheThemeOfTheConfigFile()
	{
		var folder = Directory.CreateTempSubdirectory("stm-cli-").FullName;
		try
		{
			var config = Path.Combine(folder, "config.json");
			File.WriteAllText(config, """{ "theme": "forest", "fontFamily": "monospace" }""");
			var dark = Site(("theme", MermaidValue.FromString("dark")), ("fontFamily", MermaidValue.FromString("monospace")));
			var forest = Site(("theme", MermaidValue.FromString("forest")), ("fontFamily", MermaidValue.FromString("monospace")));

			Run("info", "render", "--config", config).Stdout.Should().Be(Render(forest));
			Run("info", "render", "--config", config, "--theme", "dark").Stdout.Should().Be(Render(dark));
			Run("info", "render", "--theme", "dark").Stdout.Should().Be(Render(Site(("theme", MermaidValue.FromString("dark")))));
			Render(dark).Should().NotBe(Render(forest));
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[VerifyTest]
	public void TheAttributesOptionWritesTheAttributeOutput()
	{
		const string Source = "flowchart LR\n  A --> B\n";
		var (code, stdout, stderr) = Run(Source, "render", "--attributes");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes }) + "\n");
		stdout.Should().NotContain("<style");
	}

	[VerifyTest]
	public void TheLookOptionDrawsInTheNamedLook()
	{
		const string Source = "flowchart LR\n  A --> B\n";
		var (code, stdout, stderr) = Run(Source, "render", "--look", "calm-dark", "--attributes");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mermaid.Default.RenderSvg(Source, new RenderOptions { Look = "calm-dark", Output = SvgOutput.Attributes }) + "\n");
	}

	[VerifyTest]
	public void AnUnknownLookIsRefused()
	{
		var (code, stdout, stderr) = Run("info", "render", "--look", "plaid");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Be("stm: no look is named 'plaid'\n");
	}

	[VerifyTest]
	public void AnUnknownThemeIsRefused()
	{
		var (code, stdout, stderr) = Run("info", "render", "--theme", "plaid");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Be("stm: no theme is named 'plaid'\n");
	}

	[VerifyTest]
	public void ParsePrintsTheDiagnosticsAndFailsOnAnError()
	{
		Run("info", "parse").Should().Be((0, "", ""));

		var (code, stdout, stderr) = Run("notADiagram", "parse");

		code.Should().Be(1);
		stderr.Should().BeEmpty();
		Mermaid.Default.TryParse("notADiagram", out _, out var diagnostics).Should().BeFalse();
		stdout.Should().Be(string.Concat(diagnostics.Select(d => d + "\n")));
		stdout.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void RenderPrintsTheDiagnosticsToStderrWhenTheSourceDoesNotParse()
	{
		var (code, stdout, stderr) = Run("notADiagram", "render");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void FormatWritesTheParsedDiagramBack()
	{
		const string Source = "---\ntitle: T\n---\ninfo";

		Run(Source, "format").Should().Be((0, Mermaid.Default.Write(Mermaid.Default.Parse(Source)), ""));
	}

	[VerifyTest]
	public void FormatWritesAFlowchartInTheCanonicalForm() =>
		Run("graph LR;A-->B[Next];", "format").Should().Be((0, "graph LR\n    A\n    B[Next]\n    A --> B\n", ""));

	[VerifyTest]
	public void VersionPrintsTheStmAndMermaidJsVersions()
	{
		var (code, stdout, _) = Run("", "version");

		code.Should().Be(0);
		stdout.Split('\n')[1].Should().Be("mermaid.js 12.3.0");
		stdout.Should().StartWith("stm ");
	}

	[VerifyTest]
	[Row(new string[0], "")]
	[Row(new[] { "draw" }, "stm: unknown command 'draw'\n")]
	[Row(new[] { "render", "-o" }, "stm: -o needs a value\n")]
	[Row(new[] { "render", "--theme", "dark", "--theme", "dark" }, "stm: --theme is given twice\n")]
	[Row(new[] { "parse", "--theme", "dark" }, "stm: parse has no option --theme\n")]
	[Row(new[] { "format", "--attributes" }, "stm: format has no option --attributes\n")]
	[Row(new[] { "render", "--attributes", "--attributes" }, "stm: --attributes is given twice\n")]
	[Row(new[] { "format", "a.mmd", "b.mmd" }, "stm: format takes one input\n")]
	[Row(new[] { "version", "x" }, "stm: version takes no arguments\n")]
	[Row(new[] { "animate" }, "stm: animate needs --expand, --resolve or --check\n")]
	[Row(new[] { "animate", "--expand", "--check" }, "stm: animate takes one of --expand, --resolve and --check\n")]
	[Row(new[] { "animate", "--resolve", "--json" }, "stm: --json applies only to animate --check\n")]
	[Row(new[] { "animate", "--check", "-o", "x" }, "stm: animate has no option -o\n")]
	[Row(new[] { "animate", "--check", "a.mmd", "b.mmd" }, "stm: animate takes one input\n")]
	public void AUsageErrorPrintsTheUsage(string[] args, string message)
	{
		var (code, stdout, stderr) = Run("info", args);

		code.Should().Be(2);
		stdout.Should().BeEmpty();
		stderr.Should().Be(message + StmCommand.Usage.ReplaceLineEndings("\n") + "\n");
	}

	[VerifyTest]
	public void FormatKeepsAnAnnotationAboveItsTask()
	{
		var (code, stdout, stderr) = Run("gantt\n%% @owner Ada\nPages :2027-01-04, 8d\n", "format");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be("gantt\n  %% @owner Ada\n  Pages :2027-01-04, 8d\n");
	}

	[VerifyTest]
	public void ParseWarnsOfAnUnknownAnnotationAndTheChartRenders()
	{
		const string Source = "gantt\n%% @ownr Ada\nPages :2027-01-04, 8d\n";
		var (code, stdout, _) = Run(Source, "parse");

		code.Should().Be(0);
		stdout.Should().StartWith("2:4: warning: A gantt chart has no word '@ownr'. Did you mean '@owner'? Its words are @owner, ");
		Run(Source, "render").Stdout.Should().Be(Run("gantt\nPages :2027-01-04, 8d\n", "render").Stdout);
	}

	private static (int Code, string Stdout, string Stderr) Run(string stdin, params string[] args)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();
		var code = StmCommand.Run(args, () => new StringReader(stdin), stdout, stderr);
		return (code, stdout.ToString(), stderr.ToString());
	}

	private static MermaidValue Site(params (string Key, MermaidValue Value)[] entries) =>
		MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(entries.Select(e => KeyValuePair.Create(e.Key, e.Value))));

	private static string Render(MermaidValue site) => new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg("info") + "\n";
}
