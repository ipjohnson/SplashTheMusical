using System.Text;
using System.Text.Json;
using SplashTheMusical.Commands;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Tests.Cli;

/// <summary>
/// The shared <see cref="Commands.StmCommand"/>, which the npm stm runs too, over a host that keeps what it is given in
/// memory, so the tests see each call the command makes of its host.
/// </summary>
public class SharedStmCommandTests
{
	private const string Flowchart = "flowchart LR\n  A --> B\n";

	[VerifyTest]
	public void RenderReadsTheFileAndWritesTheOutputThroughTheHost()
	{
		var host = new MemoryHost { Files = { ["a.mmd"] = Flowchart } };

		var code = Commands.StmCommand.Run(["render", "a.mmd", "-o", "a.svg", "--attributes"], host);

		code.Should().Be(0);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().BeEmpty();
		host.Files["a.svg"].Should().Be(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes }) + "\n");
	}

	[VerifyTest]
	public void APngGoesToTheHostWithTheScaleAndTheFonts()
	{
		var host = new MemoryHost { Stdin = Flowchart };

		var code = Commands.StmCommand.Run(["render", "-o", "a.png", "--font", "a.ttf", "--font", "b.ttf"], host);
		var scaled = Commands.StmCommand.Run(["render", "--png", "-o", "b", "--scale", "1.5"], host);

		code.Should().Be(0);
		scaled.Should().Be(0);
		host.Pngs.Should().HaveCount(2);
		host.Pngs[0].Path.Should().Be("a.png");
		host.Pngs[0].Svg.Should().Be(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes }));
		host.Pngs[0].Scale.Should().Be(Commands.StmCommand.DefaultScale);
		VerifyEquivalent(host.Pngs[0].Fonts, new[] { "a.ttf", "b.ttf" });
		host.Pngs[1].Path.Should().Be("b");
		host.Pngs[1].Scale.Should().Be(1.5);
		host.Pngs[1].Fonts.Should().BeEmpty();
	}

	[VerifyTest]
	public void APngTheHostRefusesPrintsItsReasonAndExitsWithOne()
	{
		var host = new MemoryHost { Stdin = Flowchart, PngRefusal = "The PNG is too large." };

		var code = Commands.StmCommand.Run(["render", "-o", "a.png"], host);

		code.Should().Be(1);
		host.Stderr.ToString().Should().Be("stm: The PNG is too large.\n");
	}

	[VerifyTest]
	[Row("animate")]
	[Row("mockup")]
	public void AnimateAndMockupGoToTheHostWithEveryArgument(string command)
	{
		var host = new MemoryHost();

		var code = Commands.StmCommand.Run([command, "--check", "a.mmd"], host);

		code.Should().Be(7);
		VerifyEquivalent(NotNull(host.Command), new[] { command, "--check", "a.mmd" });
	}

	[VerifyTest]
	public void AnAnimatedRenderGoesToTheHostWithTheInputsName()
	{
		var host = new MemoryHost { Stdin = Flowchart };

		var code = Commands.StmCommand.Run(["render", "--bundle"], host);

		code.Should().Be(7);
		host.Animated.Should().Be(("<stdin>", null, true));
	}

	[VerifyTest]
	public void AConfigFileThatIsNotJsonPrintsTheHostsMessageOfIt()
	{
		var host = new MemoryHost { Stdin = Flowchart, Files = { ["config.json"] = "{ x" } };

		var code = Commands.StmCommand.Run(["render", "--config", "config.json"], host);

		code.Should().Be(1);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().Be("stm: the host's message of the JSON\n");
	}

	[VerifyTest]
	public void TheVersionIsTheHosts()
	{
		var host = new MemoryHost();

		Commands.StmCommand.Run(["version"], host).Should().Be(0);

		host.Stdout.ToString().Should().Be($"stm 9.8.7\nmermaid.js {MermaidCompatibility.MermaidJsVersion}\n");
	}

	private sealed class MemoryHost : IStmHost
	{
		public string Stdin { get; init; } = "";

		public Dictionary<string, string> Files { get; } = [];

		public StringBuilder Stdout { get; } = new();

		public StringBuilder Stderr { get; } = new();

		public string? PngRefusal { get; init; }

		public List<(string Path, string Svg, double Scale, IReadOnlyList<string> Fonts)> Pngs { get; } = [];

		public IReadOnlyList<string>? Command { get; private set; }

		public (string Name, string? Output, bool Bundle)? Animated { get; private set; }

		public string Version => "9.8.7";

		public IIconProvider? Icons => null;

		public string ReadStdin() => Stdin;

		public string ReadText(string path) => Files[path];

		public byte[] ReadBytes(string path) => Encoding.UTF8.GetBytes(Files[path]);

		public void WriteText(string path, string text) => Files[path] = text;

		public void WriteStdout(string text) => Stdout.Append(text);

		public void WriteStderr(string text) => Stderr.Append(text);

		public string JsonMessage(JsonException exception) => "the host's message of the JSON";

		public string? WritePng(string path, string svg, double scale, IReadOnlyList<string> fonts)
		{
			Pngs.Add((path, svg, scale, [.. fonts]));
			return PngRefusal;
		}

		public int WriteAnimated(RenderedSvg rendered, string name, string? output, bool bundle)
		{
			Animated = (name, output, bundle);
			return 7;
		}

		public int RunCommand(IReadOnlyList<string> args)
		{
			Command = [.. args];
			return 7;
		}
	}
}
