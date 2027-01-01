using System.Text.Json;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using MemoryHost = SplashTheMusical.Tests.Cli.SharedStmCommandTests.MemoryHost;

namespace SplashTheMusical.Tests.Cli;

/// <summary>
/// docs/mockup.md's What a host gives a render, by the <c>stm</c> command: <c>--preset</c>, <c>--library</c>,
/// <c>--default-preset</c> and <c>--default-library</c> build a <see cref="MockupRegistry"/> from files, and
/// <c>stm mockup --components</c> lists its components.
/// </summary>
public class MockupRegistryCommandTests
{
	private const string App = """
		mockup
		components:
		  PlanCard:
		    props:
		      title:
		      steps: ""
		      status: info
		    body:
		      - .card:
		          class: $status
		          children:
		            - .row:
		                - h3: $title
		                - slot: actions
		            - p.muted: $steps
		            - slot:
		  Chip:
		    props:
		      text:
		    body:
		      - .chip: $text
		""";

	private const string Plans = """
		mockup
		use: [app]
		body:
		  - PlanCard:
		      title: Ship the editor
		      steps: 12 of 14
		      children:
		        - button: { slot: actions, text: Open }
		  - Chip: Blocked
		""";

	private const string Broken = "mockup\ncomponents:\n  Bad:\n    body:\n      - detials: x\n";

	/// <summary>A preset of wireframe's rules with a chip's colour of its own.</summary>
	private static readonly string Brand = "mockup\nstyle: |\n" + string.Join('\n', MockupPresets.WireframeText.Split('\n').Select(line => "  " + line)) + "\n  .chip { color: #abcdef }\n";

	private static MemoryHost Host() => new()
	{
		Files =
		{
			["plans.mockup"] = Plans,
			["loose.mockup"] = "mockup\nbody:\n  - Chip: Loose\n",
			["design/app.mockup"] = App,
			["design/bad.mockup"] = Broken,
			["design/brand.mockup"] = Brand,
			["flow.mmd"] = "flowchart LR\n  a --> b\n",
		},
	};

	[VerifyTest]
	public void RenderWithALibraryDrawsASourceThatUsesItsComponents()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["render", "plans.mockup", "--library", "app=design/app.mockup"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		var svg = host.Stdout.ToString();
		foreach (var text in (string[])[">Ship the editor</text>", ">12 of 14</text>", ">Open</text>", ">Blocked</text>"])
		{
			svg.Should().Contain(text);
		}
	}

	[VerifyTest]
	public void RenderWithoutTheLibraryRefusesTheSourceThatUsesIt()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["render", "plans.mockup"], host);

		code.Should().Be(1);
		host.Stderr.ToString().Should().StartWith("2:7: error UnknownLibrary: 'app' is not a library.");
	}

	[VerifyTest]
	public void ADefaultLibraryReachesASourceWithoutUseAndADefaultPresetStylesASourceThatNamesNone()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(
			["render", "loose.mockup", "--library", "app=design/app.mockup", "--default-library", "app", "--preset", "brand=design/brand.mockup", "--default-preset", "brand"],
			host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		host.Stdout.ToString().Should().Contain("fill=\"rgb(171,205,239)\">Loose</text>");
	}

	[VerifyTest]
	public void AProblemOfALibraryIsPrintedWithItsPathLineAndColumn()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["render", "plans.mockup", "--library", "app=design/app.mockup", "--library", "bad=design/bad.mockup"], host);

		code.Should().Be(1);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().StartWith("design/bad.mockup:5:9: error UnknownTag: 'detials' is not a tag.");
	}

	[VerifyTest]
	public void ADefaultPresetTheRegistryDoesNotHaveIsAProblemOfTheBuild()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["mockup", "--components", "--default-preset", "brand"], host);

		code.Should().Be(1);
		host.Stderr.ToString().Should().Be("error UnknownPreset: The default preset 'brand' is not a preset of the registry. The presets are wireframe, clean and none.\n");
	}

	[VerifyTest]
	public void AFileOptionOfAMermaidFileDoesNotApply()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["render", "flow.mmd", "--library", "app=design/app.mockup"], host);

		code.Should().Be(1);
		host.Stderr.ToString().Should().Be("stm: flow.mmd is not a .mockup file, so --library does not apply\n");
	}

	[VerifyTest]
	public void ParseTakesTheLibraryToPrintTheCanonicalForm()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["parse", "plans.mockup", "--library", "app=design/app.mockup"], host);

		code.Should().Be(0);
		host.Stdout.ToString().Should().StartWith("mockup\n");
		host.Stdout.ToString().Should().Contain("PlanCard");
	}

	[VerifyTest]
	public void MockupComponentsListsEachComponentWithItsPropsDefaultsAndSlots()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["mockup", "--components", "--library", "app=design/app.mockup"], host);

		code.Should().Be(0);
		host.Stderr.ToString().Should().BeEmpty();
		var printed = host.Stdout.ToString();
		LineAssert.Equal(
			printed[printed.IndexOf("PlanCard, library app", StringComparison.Ordinal)..].Split('\n'),
			"PlanCard, library app",
			"  prop title, required",
			"  prop steps = \"\"",
			"  prop status = \"info\"",
			"  slot actions",
			"  takes children",
			"",
			"Chip, library app",
			"  prop text, required",
			"");
	}

	[VerifyTest]
	public void MockupComponentsWithJsonPrintsTheComponentsAsAnArray()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["mockup", "--components", "--json", "--library", "app=design/app.mockup"], host);

		code.Should().Be(0);
		using var json = JsonDocument.Parse(host.Stdout.ToString());
		var components = json.RootElement.EnumerateArray().Where(c => c.GetProperty("library").GetString() != "standard").ToList();
		components.Select(c => (c.GetProperty("name").GetString(), c.GetProperty("library").GetString())).Should().Equal([("PlanCard", "app"), ("Chip", "app")]);
		var card = components[0];
		card.GetProperty("props").EnumerateArray().Select(p => (p.GetProperty("name").GetString(), p.GetProperty("default").ValueKind == JsonValueKind.Null ? null : p.GetProperty("default").GetString()))
			.Should().Equal([("title", null), ("steps", ""), ("status", "info")]);
		card.GetProperty("slots").EnumerateArray().Select(s => s.GetString()).Should().Equal(["actions"]);
		card.GetProperty("children").GetBoolean().Should().BeTrue();
		components[1].GetProperty("children").GetBoolean().Should().BeFalse();
	}

	[VerifyTest]
	public void MockupComponentsWithoutLibrariesListsTheBuiltInOnes()
	{
		var host = Host();

		var code = Commands.StmCommand.Run(["mockup", "--components"], host);

		(code, host.Stderr.ToString()).Should().Be((0, ""));
		var printed = host.Stdout.ToString();
		printed.Should().StartWith("AppBar, library standard\n  prop text = \"\"\n");
		printed.Should().Contain("\nListItem, library standard\n  prop text, required\n");
		printed.Should().NotContain("library app");
	}

	[VerifyTest]
	public void MockupCheckTakesTheLibraryAndPrintsAProblemOfItAtItsPath()
	{
		var host = Host();

		Commands.StmCommand.Run(["mockup", "--check", "plans.mockup", "--library", "app=design/app.mockup"], host).Should().Be(0);
		host.Stdout.ToString().Should().BeEmpty();
		var code = Commands.StmCommand.Run(["mockup", "--check", "plans.mockup", "--json", "--library", "app=design/app.mockup", "--library", "bad=design/bad.mockup"], host);

		code.Should().Be(1);
		host.Stderr.ToString().Should().BeEmpty();
		using var json = JsonDocument.Parse(host.Stdout.ToString());
		var problem = Single(json.RootElement.EnumerateArray().ToList());
		(problem.GetProperty("code").GetString(), problem.GetProperty("file").GetString(), problem.GetProperty("line").GetInt32(), problem.GetProperty("column").GetInt32())
			.Should().Be(("UnknownTag", "design/bad.mockup", 5, 9));
		host.Stdout.Clear();
		Commands.StmCommand.Run(["mockup", "--check", "plans.mockup", "--library", "app=design/app.mockup", "--library", "bad=design/bad.mockup"], host).Should().Be(1);
		host.Stdout.ToString().Should().StartWith("design/bad.mockup:5:9: error UnknownTag: ");
	}

	[VerifyTest]
	[Row("render plans.mockup --library app", "--library needs a name and a file, such as --library app=design/app.mockup, not 'app'")]
	[Row("render plans.mockup --preset =a.mockup", "--preset needs a name and a file, such as --preset app=design/app.mockup, not '=a.mockup'")]
	[Row("render plans.mockup --library app=a.mockup --library app=b.mockup", "--library gives the library 'app' twice")]
	[Row("render plans.mockup --default-library app --default-library app", "--default-library gives the library 'app' twice")]
	[Row("render plans.mockup --default-preset a --default-preset b", "--default-preset is given twice")]
	[Row("render plans.mockup --library", "--library needs a value")]
	[Row("mockup --components plans.mockup", "mockup --components takes no input")]
	[Row("mockup --reference --library app=a.mockup", "--library does not apply to mockup --reference")]
	[Row("mockup --reference --json", "--json applies only to mockup --check and --components")]
	[Row("mockup --components --check", "mockup takes one of --reference, --check, --components, --from-html and --from-schema")]
	[Row("mockup", "mockup needs --reference, --check, --components, --from-html or --from-schema")]
	public void AMistakeInTheFileOptionsIsAUsageError(string args, string message)
	{
		var host = Host();

		var code = Commands.StmCommand.Run(args.Split(' '), host);

		code.Should().Be(2);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().Be($"stm: {message}\n" + Commands.StmCommand.UsageText);
	}
}
