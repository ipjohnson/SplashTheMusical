using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SplashTheMusical.Animations;
using SplashTheMusical.Commands;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Animations;

namespace SplashTheMusical.Tests.Cli;

/// <summary>
/// The shared <see cref="Commands.StmCommand"/>, which the npm stm runs too, over a host that keeps what it is given in
/// memory, so the tests see each call the command makes of its host.
/// </summary>
public class SharedStmCommandTests
{
	private const string Flowchart = "flowchart LR\n  A --> B\n";

	private const string Broken = "---\nanimation:\n  steps:\n    - show: [A, Bee]\n---\nflowchart LR\n  A --> B\n";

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
	public void AnimateReadsTheInputThroughTheHostAndPrintsItsProblems()
	{
		var host = new MemoryHost { Files = { ["a.mmd"] = Broken } };

		var code = Commands.StmCommand.Run(["animate", "--check", "a.mmd"], host);
		var json = new MemoryHost { Stdin = Broken };
		var jsonCode = Commands.StmCommand.Run(["animate", "--check", "--json"], json);

		code.Should().Be(1);
		host.Stdout.ToString().Should().StartWith("a.mmd:4:17: error STM-A001: 'Bee' names no node");
		host.Stdout.ToString().Should().EndWith("Its nodes are A and B\n");
		host.Stderr.ToString().Should().BeEmpty();
		jsonCode.Should().Be(1);
		var problem = NotNull(JsonNode.Parse(json.Stdout.ToString())).AsArray().Single()!;
		problem["code"]!.GetValue<string>().Should().Be("UnknownTarget");
		problem["line"]!.GetValue<int>().Should().Be(4);
		problem["column"]!.GetValue<int>().Should().Be(17);
	}

	[VerifyTest]
	public void AnimateResolveWritesEachDateAsDotNetsDateTime()
	{
		const string Gantt = "---\nanimation:\n  steps:\n    - sweep: 1899-12-31\n    - sweep: \"1969-12-31 23:59:58\"\n    - sweep: 2000-02-29\n"
			+ "    - sweep: \"2100-03-01 13:45:07\"\n---\ngantt\n  dateFormat YYYY-MM-DD HH:mm:ss\n  section A\n  Old :a1, 1899-12-01 00:00:00, 75000d\n";
		var host = new MemoryHost { Stdin = Gantt };

		var code = Commands.StmCommand.Run(["animate", "--resolve"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		var times = new List<string>();
		foreach (var key in NotNull(Mermaid.Default.Parse(Gantt).Animation).Tracks.Single().Keyframes)
		{
			times.Add(DateTime.UnixEpoch.AddMilliseconds(((AnimationDate)key.Value).Time).ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture));
		}

		var written = new List<string>();
		foreach (var key in NotNull(JsonNode.Parse(host.Stdout.ToString()))["tracks"]![0]!["keys"]!.AsArray())
		{
			written.Add(key!["v"]!.GetValue<string>());
		}

		times.Should().HaveCount(5);
		VerifyEquivalent(written, times);
	}

	[VerifyTest]
	[Row("animate", "animate needs --expand, --resolve or --check")]
	[Row("animate --expand --check", "animate takes one of --expand, --resolve and --check")]
	[Row("animate --expand --json", "--json applies only to animate --check")]
	[Row("animate --check a b", "animate takes one input")]
	[Row("mockup --check --json --json", "--json is given twice")]
	[Row("mockup --reference a.mockup", "mockup --reference takes no input")]
	[Row("mockup --plain", "mockup has no option --plain")]
	[Row("figure", "figure needs --reference, --check or --from-flowchart")]
	[Row("figure --reference --check", "figure takes one of --reference, --check and --from-flowchart")]
	[Row("figure --reference a.figure", "figure --reference takes no input")]
	[Row("figure --reference --json", "--json applies only to figure --check")]
	[Row("figure --from-flowchart --json", "--json applies only to figure --check")]
	[Row("figure --check --json --json", "--json is given twice")]
	[Row("figure --check a.figure b.figure", "figure takes one input")]
	[Row("figure --plain", "figure has no option --plain")]
	public void AUsageErrorOfAnimateMockupOrFigurePrintsTheUsage(string args, string message)
	{
		var host = new MemoryHost();

		var code = Commands.StmCommand.Run(args.Split(' '), host);

		code.Should().Be(2);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().Be($"stm: {message}\n" + Commands.StmCommand.UsageText);
	}

	[VerifyTest]
	public void MockupReferenceAndCheckGoThroughTheHost()
	{
		var host = new MemoryHost { Files = { ["bad.mockup"] = "mockup\nbody:\n  - detials: x\n" } };

		Commands.StmCommand.Run(["mockup", "--reference"], host).Should().Be(0);
		var reference = host.Stdout.ToString();
		host.Stdout.Clear();
		var code = Commands.StmCommand.Run(["mockup", "--check", "bad.mockup"], host);

		reference.Should().Be(Mockup.Reference);
		code.Should().Be(1);
		host.Stdout.ToString().Should().StartWith("bad.mockup:3:5: error UnknownTag: ");
		host.Stderr.ToString().Should().BeEmpty();
	}

	[VerifyTest]
	public void AnAnimatedRenderMakesItsFoldersAndWritesItsFilesThroughTheHost()
	{
		var source = AnimationModelTests.Source(AnimationEndingTests.Block, AnimationEndingTests.Body);
		var host = new MemoryHost { Stdin = source };

		var code = Commands.StmCommand.Run(["render", "--animated", "-o", "out/"], host);

		code.Should().Be(0);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().BeEmpty();
		var animated = NotNull(Mermaid.Default.Render(source, new RenderOptions { Output = SvgOutput.Attributes }).Animation);
		var other = NotNull(animated.Endings[1].Svg);
		VerifyEquivalent(host.Folders, new[] { "out/", "out/ending-1" });
		var expected = new Dictionary<string, string>
		{
			["out/base.svg"] = animated.Base + "\n",
			["out/manifest.json"] = animated.Manifest + "\n",
			["out/ending-1/base.svg"] = other.Base + "\n",
			["out/ending-1/manifest.json"] = other.Manifest + "\n",
		};
		foreach (var layer in animated.Layers)
		{
			expected["out/" + layer.FileName] = layer.Svg + "\n";
		}

		foreach (var layer in other.Layers)
		{
			expected["out/ending-1/" + layer.FileName] = layer.Svg + "\n";
		}

		VerifyEquivalent(host.Files.Keys.ToHashSet(), expected.Keys.ToHashSet());
		foreach (var (path, text) in expected)
		{
			host.Files[path].Should().Be(text, path);
		}
	}

	[VerifyTest]
	public void ABundleGoesToStdoutAndADiagramThatDoesNotAnimateIsRefused()
	{
		var source = AnimationModelTests.Source(AnimationEndingTests.Block, AnimationEndingTests.Body);
		var host = new MemoryHost { Stdin = source };
		var still = new MemoryHost { Files = { ["a.mmd"] = Flowchart } };

		var code = Commands.StmCommand.Run(["render", "--bundle"], host);
		var stillCode = Commands.StmCommand.Run(["render", "--bundle", "a.mmd", "-o", "a.json"], still);

		code.Should().Be(0);
		host.Stdout.ToString().Should().Be(NotNull(Mermaid.Default.Render(source, new RenderOptions { Output = SvgOutput.Attributes }).Animation).WriteBundle() + "\n");
		stillCode.Should().Be(1);
		still.Stderr.ToString().Should().Be("stm: a.mmd does not animate: it has no animation block or edge animation, or nothing in them plays\n");
		still.Files.Keys.Should().Equal(["a.mmd"]);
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

	internal sealed class MemoryHost : IStmHost
	{
		public string Stdin { get; init; } = "";

		public Dictionary<string, string> Files { get; } = [];

		public StringBuilder Stdout { get; } = new();

		public StringBuilder Stderr { get; } = new();

		public string? PngRefusal { get; init; }

		public List<(string Path, string Svg, double Scale, IReadOnlyList<string> Fonts)> Pngs { get; } = [];

		public List<string> Folders { get; } = [];

		public string Version => "9.8.7";

		public IIconProvider? Icons => null;

		public string ReadStdin() => Stdin;

		public string ReadText(string path) => Files[path];

		public byte[] ReadBytes(string path) => Encoding.UTF8.GetBytes(Files[path]);

		public void WriteText(string path, string text) => Files[path] = text;

		public void CreateFolder(string path) => Folders.Add(path);

		public void WriteStdout(string text) => Stdout.Append(text);

		public void WriteStderr(string text) => Stderr.Append(text);

		public string JsonMessage(JsonException exception) => "the host's message of the JSON";

		public string? WritePng(string path, string svg, double scale, IReadOnlyList<string> fonts)
		{
			Pngs.Add((path, svg, scale, [.. fonts]));
			return PngRefusal;
		}
	}
}
