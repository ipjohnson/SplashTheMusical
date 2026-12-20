using SplashTheMusical.Cli;
using SplashTheMusical.Conformance;

namespace SplashTheMusical.Tests.Mockups;

/// <summary><c>stm</c> reads a mockup only from a file named <c>.mockup</c>, because a mockup is not a Mermaid diagram.</summary>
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

	[VerifyTest]
	public void RenderRefusesAMockupInAMermaidFile()
	{
		var (code, stdout, stderr) = Run("plans.mmd", Source, "render");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Contain("No diagram type detected");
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
			"5:5: error UnknownTag: 'detials' is not a tag. The tags are div, p, h1, h2, h3, h4, h5, h6, header, nav, main, section, aside, footer, article, ul, ol, li, label, span, a, strong, em, small, button, input, select, textarea, img, icon, hr, table, tr, th, td, b, i, u, s, mark, kbd, code, blockquote, figure, figcaption, form, thead, tbody, tfoot, fieldset, legend, option, caption, progress, details, summary and dialog.",
			""]);
	}

	[VerifyTest]
	public void RenderPrintsAProblemTheCascadeFinds()
	{
		var (code, _, stderr) = Run("bad.mockup", "mockup\nstyle: |\n  p { color: var(--brand) }\nbody:\n  - p: x\n", "render");

		code.Should().Be(1);
		stderr.Should().Contain("'--brand' is not set");
	}

	private static (int Code, string Stdout, string Stderr) Run(string file, string source, string command)
	{
		var folder = Directory.CreateTempSubdirectory("stm-mockup-").FullName;
		try
		{
			var input = Path.Combine(folder, file);
			File.WriteAllText(input, source);
			using var stdout = new StringWriter();
			using var stderr = new StringWriter();
			var code = StmCommand.Run([command, input], () => new StringReader(""), stdout, stderr);
			return (code, stdout.ToString(), stderr.ToString());
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}
}
