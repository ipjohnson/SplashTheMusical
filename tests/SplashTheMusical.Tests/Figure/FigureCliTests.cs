using System.Text.Json.Nodes;
using SplashTheMusical.Conformance;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Tests.Cli;

namespace SplashTheMusical.Tests.Figure;

/// <summary><c>stm figure</c> prints the language on one page and the problems of a file, and the other commands read a <c>.figure</c> file.</summary>
public class FigureCliTests
{
	private const string Good = "figure Life of a loan\npath:\n  asked: The reader asks for a book.\n  > a copy is in\n  lent [end]\n";

	private const string Bare = "figure Life of a loan\npath:\n  asked: The reader asks for a book.\n  ready\n  lent [end]\n";

	private static readonly string Questions = FigureCorpusTests.Source("flat-dough");

	[VerifyTest]
	public void ReferencePrintsThePage()
	{
		Run("", "figure", "--reference").Should().Be((0, FigureReference.Text, ""));
	}

	[VerifyTest]
	public void CheckOfABlockWithNoSentenceNamesItsLineAndSaysToWriteOne()
	{
		Run(Bare, "figure", "--check", "a.figure").Should().Be(
			(0, "a.figure:4:3: warning NoSentence: The block 'ready' has no sentence. Say in one sentence what happens here.\n", ""));
	}

	[VerifyTest]
	public void CheckPrintsEveryProblemAndExitsWith1OnAnError()
	{
		var (code, stdout, stderr) = Run(Bare + "left:\n  ready -> lnt\n", "figure", "--check", "a.figure");

		(code, stderr).Should().Be((1, ""));
		LineAssert.Equal(
			stdout.Split('\n'),
			"a.figure:4:3: warning NoSentence: The block 'ready' has no sentence. Say in one sentence what happens here.",
			"a.figure:7:12: error UnknownBlock: The edge 'ready -> lnt' names no block 'lnt'. Did you mean 'lent'?",
			"");
	}

	[VerifyTest]
	public void CheckNamesTheQuestionWhoseOutcomeDoesNotExistAndTheNearestOutcome()
	{
		var source = Questions.Replace("No -> start again", "No -> start agian", StringComparison.Ordinal);

		Run(source, "figure", "--check", "a.figure").Should().Be(
			(1, "a.figure:16:11: error UnknownOutcome: The answer 'No' of the question 'Does a spoon of the yeast foam in warm water?' names no outcome 'start agian'. Did you mean 'start again'?\n", ""));
	}

	[VerifyTest]
	public void QuestionsAreCheckedAndFormattedAndDrawn()
	{
		Run(Questions, "figure", "--check", "a.figure").Should().Be((0, "", ""));
		var (code, svg, errors) = Run(Questions, "render", "a.figure");
		(code, errors, svg.StartsWith("<svg", StringComparison.Ordinal)).Should().Be((0, "", true));
		Run(Questions, "parse", "a.figure").Should().Be((0, "", ""));
		Run(Questions, "format", "a.figure").Should().Be((0, Questions, ""));
	}

	/// <summary>The check names each part that makes a render refuse the figure, and the other commands read it.</summary>
	[VerifyTest]
	public void APartOfLanesThatIsNotDrawnYetIsNamed()
	{
		var source = FigureCorpusTests.Source("poster-printers");

		Run(source, "figure", "--check", "a.figure").Should().Be(
			(0, string.Concat(new[] { ("41:1", "count"), ("45:1", "callout") }.Select(part =>
				$"a.figure:{part.Item1}: warning NotBuilt: STM reads and writes '{part.Item2}' and does not draw it yet, so it refuses to draw this figure. Leave it out where the picture is needed now.\n")), ""));
		Run(source, "render", "a.figure").Should().Be((1, "", "stm: STM parses and writes a figure with 'count' and 'callout' but does not draw it yet.\n"));
		Run(source, "parse", "a.figure").Should().Be((0, "", ""));
		Run(source.Replace(".. 17: 7 min", ".. 7: 7 min", StringComparison.Ordinal), "figure", "--check", "a.figure").Stdout.Should().StartWith(
			"a.figure:12:3: error TimeOrder: The span 'waits for printer C' ends at 7 min, before it starts at 10 min. Change one of them.\n");
	}

	[VerifyTest]
	public void LanesAreCheckedAndFormattedAndDrawn()
	{
		var source = FigureCorpusTests.Source("late-ferry");

		Run(source, "figure", "--check", "a.figure").Should().Be((0, "", ""));
		Run(source, "render", "a.figure").Stdout.Should().Contain("stm-figure-lane");
		Run(Run(source, "format", "a.figure").Stdout, "render", "a.figure").Should().Be(Run(source, "render", "a.figure"));

		var panels = FigureCorpusTests.Source("office-lift");
		Run(panels, "figure", "--check", "a.figure").Should().Be((0, "", ""));
		Run(panels, "render", "a.figure").Stdout.Should().Contain("stm-figure-shade");
	}

	/// <summary>A map is drawn without the lines of its routes, which the check and the render say.</summary>
	[VerifyTest]
	public void AMapIsCheckedAndFormattedAndDrawn()
	{
		var map = FigureCorpusTests.Source("web-shop");
		const string Warning = "20:1: warning NotBuilt: STM draws the parts of a map and writes the steps of its routes under them, and does not draw the lines of the steps yet. Write a 'flowchart' where a reader needs to see the way now.\n";

		Run(map, "figure", "--check", "a.figure").Should().Be((0, "a.figure:" + Warning, ""));
		Run(map.Replace("-> Queue", "-> Quue", StringComparison.Ordinal), "figure", "--check", "a.figure").Should().Be(
			(1, "a.figure:25:20: error UnknownBlock: The step 'Order service -> Quue' names no part 'Quue'. Did you mean 'Queue'?\n", ""));
		var (code, svg, errors) = Run(map, "render", "a.figure");
		(code, errors, svg.StartsWith("<svg", StringComparison.Ordinal)).Should().Be((0, Warning, true));
		Run(map, "parse", "a.figure").Should().Be((0, "", ""));
		Run(map, "format", "a.figure").Stderr.Should().Be("");
	}

	/// <summary>The check gives the warnings of the drawing too.</summary>
	[VerifyTest]
	public void CheckSaysThatAFigureIsTooWide()
	{
		var source = "figure\noutcomes:\n" + string.Concat(Enumerable.Range(0, 30).Select(i => $"  place {i}: There.\n")) + "questions:\n  Which?\n"
			+ string.Concat(Enumerable.Range(0, 30).Select(i => $"    Answer {i} -> place {i}\n"));

		var (code, stdout, _) = Run(source, "figure", "--check", "a.figure");

		code.Should().Be(0);
		stdout.Should().StartWith("a.figure:33:1: warning TooWide: The figure is ");
	}

	[VerifyTest]
	public void CheckWithJsonPrintsTheProblemsAsAnArray()
	{
		var (code, stdout, _) = Run(Bare, "figure", "--check", "--json", "a.figure");

		code.Should().Be(0);
		var problem = NotNull(Single(NotNull(JsonNode.Parse(stdout)).AsArray().ToList()));
		(problem["code"]!.GetValue<string>(), problem["severity"]!.GetValue<string>(), problem["line"]!.GetValue<int>(), problem["column"]!.GetValue<int>())
			.Should().Be(("NoSentence", "warning", 4, 3));
		Run(Good, "figure", "--check", "--json", "a.figure").Stdout.Should().Be("[]\n");
	}

	[VerifyTest]
	public void CheckOfAFigureWithNoProblemPrintsNothingAndReadsStdin()
	{
		Run(Good, "figure", "--check", "a.figure").Should().Be((0, "", ""));
		var host = new SharedStmCommandTests.MemoryHost { Stdin = Bare };

		Commands.StmCommand.Run(["figure", "--check", "-"], host).Should().Be(0);

		host.Stdout.ToString().Should().StartWith("<stdin>:4:3: warning NoSentence: ");
	}

	[VerifyTest]
	[Row("path:\n  asked: The reader asks.\n")]
	[Row("Figure Life of a loan\npath:\n  asked: The reader asks.\n")]
	[Row("```figure\nfigure Life of a loan\n```\n")]
	[Row("")]
	public void CheckOfASourceWithoutTheKeywordSaysToWriteIt(string source)
	{
		Run(source, "figure", "--check", "a.figure").Should().Be(
			(1, "a.figure:1:1: error NoKeyword: The source does not start with the keyword 'figure'. Write 'figure <title>' as its first line, in lower case and with no fence around the source.\n", ""));
	}

	[VerifyTest]
	public void CheckRefusesADiagramOfAnotherType()
	{
		var (code, stdout, stderr) = Run("flowchart LR\n  a --> b\n", "figure", "--check", "a.mmd");

		(code, stdout).Should().Be((1, ""));
		stderr.Should().Be("stm: a.mmd is the diagram type 'flowchart-v2' and not a figure. A figure's first line after its front matter is 'figure' and its title.\n");
	}

	[VerifyTest]
	public void CheckReportsASourcePastMaxElements()
	{
		var source = "figure\npath:\n" + string.Concat(Enumerable.Range(0, ResourceLimits.Default.MaxElements + 1).Select(i => $"  b{i}: A block.\n"));

		var (code, stdout, _) = Run(source, "figure", "--check", "a.figure");

		code.Should().Be(1);
		stdout.Should().StartWith($"a.figure:{ResourceLimits.Default.MaxElements + 3}:3: error LimitExceeded: Resource limit exceeded. MaxElements");
	}

	[VerifyTest]
	public void ParseFormatAndRenderTakeAFigureFile()
	{
		Run(Bare, "parse", "a.figure").Should().Be((0, "4:3: warning NoSentence: The block 'ready' has no sentence. Say in one sentence what happens here.\n", ""));
		Run(Good, "format", "a.figure").Should().Be((0, Mermaid.Default.Write(Mermaid.Default.Parse(Good)), ""));
		Run(Good, "render", "a.figure").Should().Be((0, Mermaid.Default.RenderSvg(Good) + "\n", ""));
	}

	/// <summary>A text the layout leaves out is a warning of the render, which both commands print once, after the parse's.</summary>
	[VerifyTest]
	public void RenderAndCheckPrintATextThatIsNotDrawn()
	{
		var source = Bare + "right:\n  away: It is away.\n" + string.Concat(Enumerable.Range(1, 9).Select(i => $"  ready -> away: reason number {i} of nine<br>on two lines<br>or on three\n"));
		const string Parsed = "a.figure:4:3: warning NoSentence: The block 'ready' has no sentence. Say in one sentence what happens here.\n";

		var (checkCode, problems, checkErrors) = Run(source, "figure", "--check", "a.figure");
		var (renderCode, svg, warnings) = Run(source, "render", "a.figure");

		(checkCode, checkErrors, renderCode).Should().Be((0, "", 0));
		svg.Should().StartWith("<svg ");
		problems.Should().StartWith(Parsed);
		problems.Should().Contain(" warning NoRoomForText: The text of 'ready -> away' is not drawn, because it has no place where it covers nothing: 'reason number ");
		LineAssert.Equal(warnings.Split('\n'), [.. problems.Replace("a.figure:", "", StringComparison.Ordinal).Split('\n')]);
		Run(source.Replace("ready -> away", "ready -> awy", StringComparison.Ordinal), "figure", "--check", "a.figure").Stdout.Should().NotContain("NoRoomForText", "a figure with an error is not drawn");
	}

	/// <summary>Runs the shared command with <paramref name="source"/> as the text of its last argument's file.</summary>
	private static (int Code, string Stdout, string Stderr) Run(string source, params string[] args)
	{
		var host = new SharedStmCommandTests.MemoryHost { Files = { [args[^1]] = source } };
		var code = Commands.StmCommand.Run(args, host);
		return (code, host.Stdout.ToString(), host.Stderr.ToString());
	}
}
