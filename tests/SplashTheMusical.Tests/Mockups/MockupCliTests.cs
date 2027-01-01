using SplashTheMusical.Cli;
using SplashTheMusical.Conformance;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <c>stm</c> reads a mockup only from a file named <c>.mockup</c>, because a mockup is not a Mermaid diagram.
/// <c>stm mockup</c> prints the format on one page and the problems of a file.
/// </summary>
public class MockupCliTests
{
	private const string Source = "mockup\nbody:\n  - h1: Plans\n  - button.primary: New plan\n";

	[VerifyTest]
	public void RenderDrawsAMockupFile()
	{
		var (code, stdout, stderr) = Run("plans.mockup", Source, "render");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Contain("aria-roledescription=\"mockup\"");
		stdout.Should().Contain(">New plan<");
	}

	private const string Stated = "mockup\nstates: [Empty, List, Dialog]\nbody:\n  - h1: Plans\n  - p: { text: Nothing yet, in: Empty }\n  - p: { text: Two plans, in: List }\n  - p: { text: New plan, in: Dialog }\n";

	[VerifyTest]
	public void RenderWithAStateDrawsThatStateAlone()
	{
		var (code, stdout, stderr) = Run("plans.mockup", Stated, "render", "--state", "Dialog");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Contain(">New plan<");
		stdout.Should().NotContain(">Nothing yet<");
		stdout.Should().NotContain(">Two plans<");
		stdout.Should().NotContain(">Dialog</text>");
	}

	[VerifyTest]
	public void RenderWithoutAStateDrawsEveryStateInARow()
	{
		var (code, stdout, _) = Run("plans.mockup", Stated, "render");

		code.Should().Be(0);
		foreach (var text in (string[])[">Nothing yet<", ">Two plans<", ">New plan<", ">Empty</text>", ">List</text>", ">Dialog</text>"])
		{
			stdout.Should().Contain(text);
		}
	}

	[VerifyTest]
	public void RenderRefusesAStateTheMockupDoesNotHave()
	{
		var (code, stdout, stderr) = Run("plans.mockup", Stated, "render", "--state", "Saved");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Be("stm: error UnknownState: 'Saved' is not a state. The states are Empty, List and Dialog.\n");
	}

	[VerifyTest]
	public void RenderRefusesAStateForAMermaidFile()
	{
		var (code, _, stderr) = Run("flow.mmd", "flowchart LR\n  a --> b\n", "render", "--state", "Dialog");

		code.Should().Be(1);
		stderr.Should().Contain("is not a .mockup file, so --state does not apply");
	}

	[VerifyTest]
	public void RenderDrawsAMockupInAMermaidFile()
	{
		var (code, stdout, stderr) = Run("plans.mmd", Source, "render");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Contain("aria-roledescription=\"mockup\"");
	}

	[VerifyTest]
	public void ParsePrintsTheSourceInItsCanonicalForm()
	{
		var (code, stdout, stderr) = Run(
			"plans.mockup",
			"mockup\ncanvas: {width: 720}\nstyle: |\n  .a { gap: 4px }\nbody:\n  - div.a:\n    - h1: 'Due: tomorrow'\n  - input: {placeholder: Name}\n",
			"parse");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		LineAssert.Equal(
			stdout.Split('\n'),
			"mockup",
			"body:",
			"  - .a:",
			"      - h1: \"Due: tomorrow\"",
			"  - input: { placeholder: Name }",
			"style: |",
			"  .a { gap: 4px }",
			"canvas: { width: 720 }",
			"");
	}

	[VerifyTest]
	public void ParsePrintsEachProblemWithItsPlace()
	{
		var (code, stdout, stderr) = Run("bad.mockup", "mockup\nstyle: |\n  .a { float: left }\nbody:\n  - detials: x\n", "parse");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Split('\n').Should().Equal(
			["3:8: error UnknownProperty: 'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.",
			"5:5: error UnknownTag: 'detials' is not a tag. The tags are div, p, h1, h2, h3, h4, h5, h6, pre, header, nav, main, section, aside, footer, article, ul, ol, li, label, span, a, strong, em, small, button, input, select, textarea, img, icon, hr, table, tr, th, td, b, i, u, s, mark, kbd, code, blockquote, figure, figcaption, form, thead, tbody, tfoot, fieldset, legend, option, caption, progress, details, summary and dialog.",
			""]);
	}

	[VerifyTest]
	public void RenderPrintsAProblemTheCascadeFinds()
	{
		var (code, _, stderr) = Run("bad.mockup", "mockup\nstyle: |\n  p { color: var(--brand) }\nbody:\n  - p: x\n", "render");

		code.Should().Be(1);
		stderr.Should().Contain("'--brand' is not set");
	}

	[VerifyTest]
	public void MockupReferencePrintsTheReference()
	{
		var (code, stdout, stderr) = Run(["mockup", "--reference"]);

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mockup.Reference);
	}

	[VerifyTest]
	public void MockupCheckPrintsEachErrorWithItsFileLineColumnAndCodeAndExitsWith1()
	{
		var (code, stdout, stderr) = Run("bad.mockup", "mockup\nstyle: |\n  .a { float: left }\nbody:\n  - p: { colspan: 2 }\n", "mockup", "--check");

		code.Should().Be(1);
		stderr.Should().BeEmpty();
		Problems(stdout, "bad.mockup").Should().Equal(
			["bad.mockup:3:8: error UnknownProperty: 'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.",
			"bad.mockup:5:10: error InvalidElement: 'colspan' is an attribute of th and td, and not of 'p'."]);
	}

	[VerifyTest]
	public void MockupCheckPrintsTheWarningsOfTheRenderAndExitsWith0()
	{
		var (code, stdout, _) = Run(
			"warn.mockup",
			"mockup\npreset: none\nstyle: |\n  .unused { color: red }\n  .n { width: 40px; white-space: nowrap }\nbody:\n  - .n: Delete version 1\n  - icon: nope:nothing\n",
			"mockup",
			"--check");

		code.Should().Be(0);
		Problems(stdout, "warn.mockup").Select(line => line[..line.IndexOf(": ", line.IndexOf(" warning ", StringComparison.Ordinal), StringComparison.Ordinal)])
			.Should().Equal(["warn.mockup:7:5: warning TextCut", "warn.mockup:4:3: warning UnmatchedRule", "warn.mockup:8:5: warning UnknownIcon"]);
	}

	[VerifyTest]
	public void MockupCheckPrintsAProblemTheCascadeFinds()
	{
		var (code, stdout, _) = Run("bad.mockup", "mockup\nstyle: |\n  p { color: var(--brand) }\nbody:\n  - p: x\n", "mockup", "--check");

		code.Should().Be(1);
		Single(Problems(stdout, "bad.mockup")).Should().StartWith("bad.mockup:3:7: error InvalidValue: The custom property '--brand' is not set.");
	}

	[VerifyTest]
	public void MockupCheckWithJsonPrintsTheProblemsAsAnArray()
	{
		var (code, stdout, _) = Run("bad.mockup", "mockup\nbody:\n  - detials: x\n", "mockup", "--check", "--json");

		code.Should().Be(1);
		using var json = System.Text.Json.JsonDocument.Parse(stdout);
		var problem = Single(json.RootElement.EnumerateArray().ToList());
		(problem.GetProperty("code").GetString(), problem.GetProperty("severity").GetString(), problem.GetProperty("line").GetInt32(), problem.GetProperty("column").GetInt32())
			.Should().Be(("UnknownTag", "error", 3, 5));
		problem.GetProperty("message").GetString().Should().StartWith("'detials' is not a tag.");
	}

	[VerifyTest]
	public void MockupCheckOfAFileWithNoProblemPrintsNothing()
	{
		var (code, stdout, stderr) = Run("good.mockup", Source, "mockup", "--check");

		(code, stdout, stderr).Should().Be((0, "", ""));
	}

	[VerifyTest]
	public void MockupCheckReadsStdin()
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();

		var code = StmCommand.Run(["mockup", "--check"], () => new StringReader("mockup\nbody:\n  - detials: x\n"), stdout, stderr);

		code.Should().Be(1);
		stdout.ToString().Should().StartWith("<stdin>:3:5: error UnknownTag: ");
	}

	[VerifyTest]
	public void MockupCheckRefusesADiagramOfAnotherType()
	{
		var (code, stdout, stderr) = Run("flow.mmd", "flowchart LR\n  a --> b\n", "mockup", "--check");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Contain("is the diagram type 'flowchart-v2' and not a mockup.");
	}

	[VerifyTest]
	public void MockupCheckGivesASourceWithNoKeywordItsProblem()
	{
		var (code, stdout, _) = Run("empty.mockup", "body:\n  - p: x\n", "mockup", "--check");

		code.Should().Be(1);
		stdout.Should().Contain(": error ");
	}

	[VerifyTest]
	public void MockupCheckReportsASourcePastMaxElements()
	{
		var source = "mockup\nbody:\n" + string.Concat(Enumerable.Repeat("  - hr:\n", ResourceLimits.Default.MaxElements + 1));

		var (code, stdout, _) = Run("big.mockup", source, "mockup", "--check");

		code.Should().Be(1);
		stdout.Should().Contain($":{ResourceLimits.Default.MaxElements + 3}:5: error LimitExceeded: Resource limit exceeded. MaxElements");
	}

	[VerifyTest]
	[Row("mockup needs --reference, --check, --components, --from-html or --from-schema", "mockup")]
	[Row("mockup --reference takes no input", "mockup --reference plans.mockup")]
	[Row("--json applies only to mockup --check and --components", "mockup --reference --json")]
	[Row("mockup takes one of --reference, --check, --components, --from-html and --from-schema", "mockup --reference --check")]
	[Row("mockup has no option --png", "mockup --check --png")]
	[Row("mockup takes one input", "mockup --check a.mockup b.mockup")]
	public void MockupRefusesAMistakeInItsArguments(string error, string args)
	{
		var (code, stdout, stderr) = Run(args.Split(' '));

		code.Should().Be(2);
		stdout.Should().BeEmpty();
		stderr.Should().StartWith($"stm: {error}\n");
	}

	[VerifyTest]
	public void MockupCheckOfAMissingFileExitsWith1()
	{
		var (code, _, stderr) = Run(["mockup", "--check", Path.Combine(Path.GetTempPath(), "stm-no-such-file.mockup")]);

		code.Should().Be(1);
		stderr.Should().StartWith("stm: ");
	}

	/// <summary>Each line of the output from the file's name on, without the folder before it.</summary>
	private static string[] Problems(string stdout, string file) =>
		[.. stdout.TrimEnd('\n').Split('\n').Select(line => line[line.IndexOf(file, StringComparison.Ordinal)..])];

	/// <summary>Runs <c>stm</c> with <paramref name="args"/> and the path of a file of <paramref name="source"/> after them.</summary>
	private const string Signed = "mockup\ndata:\n  user: { name: Pat Doe, email: pat@example.com }\nbody:\n  - p: $user.name\n  - input: { value: $user.email }\n";

	[VerifyTest]
	public void RenderWithDataDrawsTheSetFromTheFileWithoutAnEditToTheSource()
	{
		var folder = Directory.CreateTempSubdirectory("stm-mockup-").FullName;
		try
		{
			var input = Path.Combine(folder, "signed.mockup");
			File.WriteAllText(input, Signed);
			File.WriteAllText(Path.Combine(folder, "user.json"), "{ \"name\": \"Ana Ruiz\", \"email\": \"ana@example.com\" }\n");

			var (code, stdout, stderr) = Run(["render", input, "--data", $"user={Path.Combine(folder, "user.json")}", "--data", $"team={Path.Combine(folder, "user.json")}"]);

			code.Should().Be(0);
			stdout.Should().Contain(">Ana Ruiz</text>");
			stdout.Should().Contain(">ana@example.com</text>");
			stdout.Should().NotContain("Pat Doe");
			stderr.Should().Be("warning UnknownSet: The host gives the set 'team', and the source has no set of that name, so it draws nothing. The sets are user.\n");
			File.ReadAllText(input).Should().Be(Signed);
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[VerifyTest]
	[Row("user", "--data needs a set's name and a file, such as --data user=user.json, not 'user'")]
	[Row("=user.json", "--data needs a set's name and a file, such as --data user=user.json, not '=user.json'")]
	[Row("user=", "--data needs a set's name and a file, such as --data user=user.json, not 'user='")]
	public void RenderRefusesDataThatIsNotANameAndAFile(string given, string error)
	{
		var (code, _, stderr) = Run("signed.mockup", Signed, "render", "--data", given);

		code.Should().Be(2);
		stderr.Should().StartWith($"stm: {error}\n");
	}

	[VerifyTest]
	public void RenderRefusesASetGivenTwiceAndDataForAFileThatIsNotAMockup()
	{
		Run("signed.mockup", Signed, "render", "--data", "user=a.json", "--data", "user=b.json").Stderr.Should().StartWith("stm: --data gives the set 'user' twice\n");
		var (code, _, stderr) = Run("flow.mmd", "flowchart LR\n  a --> b\n", "render", "--data", "user=a.json");

		code.Should().Be(1);
		stderr.Should().Contain("is not a .mockup file, so --data does not apply");
	}

	private static (int Code, string Stdout, string Stderr) Run(string file, string source, params string[] args)
	{
		var folder = Directory.CreateTempSubdirectory("stm-mockup-").FullName;
		try
		{
			var input = Path.Combine(folder, file);
			File.WriteAllText(input, source);
			return Run([.. args, input]);
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	private static (int Code, string Stdout, string Stderr) Run(string[] args)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();
		var code = StmCommand.Run(args, () => new StringReader(""), stdout, stderr);
		return (code, stdout.ToString(), stderr.ToString());
	}
}
