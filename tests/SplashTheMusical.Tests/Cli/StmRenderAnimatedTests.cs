using AwesomeAssertions;
using SplashTheMusical.Cli;
using SplashTheMusical.Tests.Animations;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm render --animated</c> and <c>--bundle</c>: the layered attribute output of an animated diagram.</summary>
public class StmRenderAnimatedTests
{
	[Test]
	public void AnimatedWritesTheBaseTheLayersAndTheManifestToTheFolder()
	{
		var source = Fixture("request-flow.mmd");
		var folder = Directory.CreateTempSubdirectory("stm-animated-").FullName;
		try
		{
			var output = Path.Combine(folder, "out");
			var (code, stdout, stderr) = Run("", "render", "--animated", source, "-o", output);

			code.Should().Be(0);
			stdout.Should().BeEmpty();
			stderr.Should().BeEmpty();
			var animated = Mermaid.Default.Render(File.ReadAllText(source)).Animation!;
			File.ReadAllText(Path.Combine(output, "base.svg")).Should().Be(animated.Base + "\n");
			File.ReadAllText(Path.Combine(output, "manifest.json")).Should().Be(animated.Manifest + "\n");
			foreach (var layer in animated.Layers)
			{
				File.ReadAllText(Path.Combine(output, layer.FileName)).Should().Be(layer.Svg + "\n");
			}

			Directory.GetFiles(output).Should().HaveCount(animated.Layers.Count + 2);
			ManifestRules.Differences(File.ReadAllText(Fixture("request-flow.manifest.json")), File.ReadAllText(Path.Combine(output, "manifest.json"))).Should().BeEmpty();
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[Test]
	public void BundleWritesOneDocumentToStdoutOrAFile()
	{
		var source = File.ReadAllText(Fixture("request-sequence.mmd"));
		var expected = Mermaid.Default.Render(source).Animation!.WriteBundle() + "\n";

		var (code, stdout, stderr) = Run(source, "render", "--bundle");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(expected);
		ManifestRules.Problems(stdout, bundle: true).Should().BeEmpty();

		var file = Path.GetTempFileName();
		try
		{
			Run(source, "render", "--animated", "--bundle", "-o", file).Code.Should().Be(0);
			File.ReadAllText(file).Should().Be(expected);
		}
		finally
		{
			File.Delete(file);
		}
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public void RenderWritesTheSvgOfAnAnimatedDiagram(bool attributes)
	{
		var source = File.ReadAllText(Fixture("request-flow.mmd"));
		var output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet;

		var (code, stdout, stderr) = Run(source, attributes ? ["render", "--attributes"] : ["render"]);

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output }) + "\n");
	}

	[Test]
	public void ADiagramThatDoesNotAnimateFails()
	{
		var (code, stdout, stderr) = Run("flowchart LR\n  A --> B\n", "render", "--bundle");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Contain("does not animate");
	}

	[Test]
	[Arguments("--animated")]
	[Arguments("--animated", "-o", "-")]
	[Arguments("--animated", "--animated", "-o", "folder")]
	[Arguments("--bundle", "--bundle")]
	public void AnimatedNeedsAFolderAndEachOptionOnce(params string[] options)
	{
		var (code, _, stderr) = Run("flowchart LR\n  A --> B\n", ["render", .. options]);

		code.Should().Be(2);
		stderr.Should().StartWith("stm: --").And.Contain("stm render --animated [input] -o folder");
	}

	[Test]
	public void TheUsageNamesTheAnimatedOutput()
	{
		StmCommand.Usage.Should().Contain("stm render --animated [input] -o folder");
		StmCommand.Usage.Should().Contain("stm render --bundle [input] [-o output]");
	}

	private static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Animation", name);

	private static (int Code, string Stdout, string Stderr) Run(string stdin, params string[] args)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();
		var code = StmCommand.Run(args, () => new StringReader(stdin), stdout, stderr);
		return (code, stdout.ToString(), stderr.ToString());
	}
}
