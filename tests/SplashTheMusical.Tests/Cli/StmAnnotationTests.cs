using SplashTheMusical.Cli;

namespace SplashTheMusical.Tests.Cli;

/// <summary>What <c>stm format</c> and <c>stm parse</c> do with the annotations of a diagram and of its parts.</summary>
public class StmAnnotationTests
{
	[VerifyTest]
	[Row("flowchart TD\n%% @title T\nA --> B\n", "flowchart TB\n")]
	[Row("stateDiagram-v2\n%% @title T\n[*] --> A\n", "stateDiagram-v2\n")]
	[Row("classDiagram\n%% @title T\nA <|-- B\n", "classDiagram\n")]
	[Row("pie\n%% @title T\n\"a\" : 1\n", "pie\n")]
	public void FormatPrintsTheTitleAboveTheKeywordLine(string source, string keyword)
	{
		var (code, stdout, stderr) = Run(source, "format");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().StartWith("%% @title T\n" + keyword);
	}

	[VerifyTest]
	[Row("flowchart TB\n    A\n    B\n    %% @note N\n    A --> B\n")]
	[Row("stateDiagram-v2\n  %% @note N\n  A : The first\n")]
	[Row("requirementDiagram\n  %% @note N\n  element valve {\n    type: part\n  }\n")]
	public void FormatKeepsANoteAboveItsStatement(string source) => Run(source, "format").Should().Be((0, source, ""));

	[VerifyTest]
	[Row("%% @titel T", "2:4: warning: A flowchart has no word '@titel'. Did you mean '@title'? Its words are @view, @title, @subtitle, @source, @leftout, @look and @note.")]
	[Row("%% @note", "2:4: warning: '@note' takes a text, and none is given.")]
	public void ParseWarnsAndTheFlowchartRenders(string comment, string warning)
	{
		var source = $"flowchart TD\n{comment}\nA --> B\n";
		var (code, stdout, _) = Run(source, "parse");

		code.Should().Be(0);
		stdout.Should().StartWith(warning);
		Run(source, "render").Stdout.Should().Be(Run("flowchart TD\nA --> B\n", "render").Stdout);
	}

	[VerifyTest]
	public void TheSourcesLookIsDrawnUnlessTheLookOptionNamesOne()
	{
		const string Plain = "pie\n\"a\" : 1\n";
		const string Calm = "%% @look calm\n" + Plain;

		Run(Calm, "render").Should().Be(Run(Plain, "render", "--look", "calm"));
		Run(Calm, "render", "--look", "mermaid").Should().Be(Run(Plain, "render", "--look", "mermaid"));
		Run(Calm, "render", "--look", "stm").Should().Be(Run(Plain, "render"));
	}

	[VerifyTest]
	public void ALookNoOneKnowsIsAWarning()
	{
		var (code, stdout, stderr) = Run("%% @look plaid\npie\n\"a\" : 1\n", "render");

		code.Should().Be(0);
		stderr.Should().Be("1:10: warning: '@look' takes the name of a look, and no look is named 'plaid'.\n");
		stdout.Should().Be(Run("pie\n\"a\" : 1\n", "render").Stdout);
	}

	private static (int Code, string Stdout, string Stderr) Run(string stdin, params string[] args)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();
		var code = StmCommand.Run(args, () => new StringReader(stdin), stdout, stderr);
		return (code, stdout.ToString(), stderr.ToString());
	}
}
