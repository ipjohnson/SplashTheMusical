using CsCheck;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Tests.Cli;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Figure;

/// <summary><c>stm figure --from-flowchart</c>: what a flowchart's parts become, what it says it did not keep, and that its output parses.</summary>
public class FigureFromFlowchartTests
{
	private const string Pipeline = """
		---
		title: How a change is released
		---
		flowchart LR
		  subgraph ci [Continuous integration]
		    push["Pushed: A commit lands on the main branch."]
		    push --> build["Build: The compiler makes one package."]
		    build -->|package ready| test{Tests pass?}
		  end
		  test -->|yes| scan[Scan<br/>Looks for known holes in the packages.]
		  test -->|no| broken[Build broken]:::error
		  scan --> stage[Staging]:::runner
		  stage -->|coverage > 80%| prod[Production]:::done
		  stage -.->|smoke test failed| roll[Roll back]
		  roll --> stage
		  broken -->|fixed| push
		  any[any state] --> stop[Cancelled]
		  classDef error fill:#f00
		  classDef done fill:#0f0
		  classDef runner stroke:#333

		""";

	[VerifyTest]
	public void ABuildPipelineBecomesAFigureWithItsLongestChainAsThePathAndEachMissingSentenceNamed()
	{
		var (code, stdout, stderr) = Run(Pipeline);

		code.Should().Be(0);
		stdout.Should().Be("""
			figure How a change is released

			role done = good
			role error = fail
			mark runner: runner

			path:
			  Pushed: A commit lands on the main branch.
			  Build: The compiler makes one package.
			  > package ready
			  Tests pass?
			  > yes
			  Scan: Looks for known holes in the packages.
			  Staging [runner]
			  > coverage >80%
			  Production [end, done]

			right:
			  Build broken [error]
			  Roll back
			  Cancelled [end]
			  fail Tests pass? -> Build broken: no
			  fail Staging -> Roll back: smoke test failed
			  Roll back -> Staging
			  Build broken -> Pushed: fixed
			  any -> Cancelled

			notes:
			  Continuous integration: Pushed, Build, Tests pass?

			""");
		LineAssert.Equal(
			stderr.Split('\n'),
			"flow.mmd: warning MarkWithoutWords: The class 'runner' is a mark, and its words are its name. Write what it says of a block, 'mark runner: <what it says>', or make it a role with a tone, 'role runner = <tone>: <what it says>'.",
			"flow.mmd: warning NotKept: The subgraph 'Continuous integration' is not kept, because a figure with a main path has no groups. Its title and what it holds are in a note.",
			"flow.mmd: warning NotKept: The styles of classDef, style and linkStyle are not kept, because a figure holds no colour. Where a colour said something, say it with a role or a kind and its tone.",
			"<stdout>:11:3: warning NoSentence: The block 'Tests pass?' has no sentence. Say in one sentence what happens here.",
			"<stdout>:14:3: warning NoSentence: The block 'Staging' has no sentence. Say in one sentence what happens here.",
			"<stdout>:19:3: warning NoSentence: The block 'Build broken' has no sentence. Say in one sentence what happens here.",
			"<stdout>:20:3: warning NoSentence: The block 'Roll back' has no sentence. Say in one sentence what happens here.",
			"");
	}

	[VerifyTest]
	[Row("a --> b --> c\na --> c", "a|b|c")]
	[Row("a --> c\na --> b --> c", "a|b|c")]
	[Row("a --> b --> c --> d\nc -->|again| b", "a|b|c|d")]
	// The start that is first in the source enters the loop in its middle.
	[Row("x --> c\na --> b --> c --> d\nc --> a\ns --> a", "s|a|b|c|d")]
	// A failure is not the usual way, however long it is.
	[Row("a --> b --> z\nb -->|failed| c --> d --> e --> f", "a|b|z")]
	[Row("a --> b\na -->|error| c --> d", "a|b")]
	[Row("a -->|no errors| b --> c\na --> d", "a|b|c")]
	[Row("a -->|failed| b --> c", "a|b|c")]
	// Only a failure leaves the last step: a retry, a rollback, and a rollback beside another end.
	[Row("a[Build] --> b[Test] --> c[Package] --> d[Deploy]\nb -->|failed| x[Report]\nd -->|failed| c", "Build|Test|Package|Deploy")]
	[Row("a[Checkout] --> b[Compile] --> c{Unit tests pass?}\nc -->|yes| d[Package] --> e[Deploy] --> f[Live]\nc -->|no| x[Notify the author]:::fail\nf -->|health check failed| y[Roll back] --> e", "Checkout|Compile|Unit tests pass?|Package|Deploy|Live")]
	[Row("a[Package] --x b[Archive]\na --> c[Deploy] --> d[Deploy 2]\nd -->|health check failed| e[Roll back] --> c", "Package|Deploy|Deploy 2")]
	// The last step leads back with an ordinary edge.
	[Row("a --> b --> c --> d\nb -->|failed| x\nd -->|next change| a2[Plan] --> b", "a|b|c|d|Plan")]
	[Row("a --> b --> c --> d\nb -->|failed| x\nd -->|again| c", "a|b|c|d")]
	// No block is an end, and no block is a start.
	[Row("a --> b --> c --> b", "a|b|c")]
	[Row("a --> b --> c --> a", "a|b|c")]
	[Row("a\nb", "a")]
	[Row("any state --> z\na", "z")]
	[Row("x\na --> b --> c --> a", "a|b|c")]
	[Row("a --> b\nc --> d", "a|b")]
	[Row("a ~~~ b --> c", "b|c")]
	public void ThePathIsTheLongestChainFromAStartToAnEnd(string statements, string path)
	{
		// An id holds no space, so the node that stands for any state is given its label here.
		var figure = Convert(statements.Replace("any state", "any[any state]", StringComparison.Ordinal)).Figure;

		Names(NotNull(figure.Path).Blocks).Should().Be(path);
	}

	[VerifyTest]
	[Row("Build: The compiler runs.", "Build", "The compiler runs.")]
	[Row("Step 1: Build", "Step 1: Build", null)]
	[Row("Build:<br>The compiler runs", "Build", "The compiler runs")]
	[Row("Build<br>The compiler runs", "Build", "The compiler runs")]
	[Row("Build<br>and test", "Build and test", null)]
	[Row("Build<br>(on two machines)", "Build (on two machines)", null)]
	[Row("At 8:30", "At 8:30", null)]
	[Row("fa:fa-box Pack #quot;it#quot;", "Pack 'it'", null)]
	[Row("`**Build**: the _compiler_ runs`", "Build", "the compiler runs")]
	[Row(" ", "a", null)]
	[Row("50 #37;#37;{ off", "50 %% { off", null)]
	public void ALabelBecomesANameAndASentence(string label, string name, string? sentence)
	{
		var block = NotNull(Convert($"a[\"{label}\"] --> z").Figure.Path).Blocks[0];

		(block.Display, block.Sentence).Should().Be((name, sentence));
	}

	[VerifyTest]
	public void AClassIsARoleWhereItsNameIsOneAndAMarkOtherwise()
	{
		var (figure, problems) = Convert("""
			a:::done --> b:::Blocked --> c:::wait --> d:::night_run --> z
			class a night_run
			class b active
			class z idle
			""");

		string.Join('|', figure.Roles.Select(role => $"{role.Name} {role.Tone}")).Should().Be("done Good|Blocked Fail|idle Muted");
		string.Join('|', figure.Marks.Select(mark => $"{mark.Name}: {mark.Words}")).Should().Be("night_run: night run");
		var blocks = NotNull(figure.Path).Blocks;
		(blocks[0].Role, blocks[0].Marks.Count, blocks[1].Role, blocks[2].Wait, blocks[2].Role).Should().Be(("done", 1, "Blocked", true, null));
		(blocks[4].Role, blocks[4].End).Should().Be(("idle", true));
		problems.Select(problem => problem.Message).Should().Contain("The class 'active' of 'b' is not kept, because a block has one role, and this one has 'Blocked'.");
	}

	[VerifyTest]
	public void ANodeGoesRightWhenAFailureLeadsToItAndLeftOtherwise()
	{
		var figure = Convert("""
			a --> b --> c --> d
			b -->|changes asked| again --> a
			b -->|build fails| mend --> tell[Tell the team]
			c --> show[Show an error message]
			c --> late:::failed
			mend --> c
			""").Figure;

		Names(NotNull(figure.Path).Blocks).Should().Be("a|b|c|d");
		Names(NotNull(figure.Left).Blocks).Should().Be("again");
		Names(NotNull(figure.Right).Blocks).Should().Be("mend|Tell the team|Show an error message|late");
		Edges(figure.Left!).Should().Be("b -> again: changes asked\nagain -> a");
		Edges(figure.Right!).Should().Be("""
			fail b -> mend: build fails
			mend -> Tell the team
			fail c -> Show an error message
			fail c -> late
			mend -> c
			""");

		// 'end' draws in the tone good, so a block that a failure leads to has it only beside a role.
		string.Join('|', figure.Right!.Blocks.Select(block => block.End)).Should().Be("False|False|False|True");
	}

	[VerifyTest]
	public void AnEdgeIsWrittenOnceAndOneWithTwoArrowheadsGoesBothWays()
	{
		var figure = Convert("""
			a <-->|talk| b --> c
			a --> b
			a --> a
			b <-.-> x
			c --- y --> z
			""").Figure;

		NotNull(figure.Path).Hops[0].Event.Should().Be("talk");
		Edges(NotNull(figure.Left)).Should().Be("""
			b -> a: talk
			a -> b
			a -> a
			b <-> x
			""");
	}

	[VerifyTest]
	[Row("(yes)", "yes")]
	[Row("(a) or (b)", "(a) or (b).")]
	[Row("> 80%", "more than 80%")]
	[Row(">= 80%", "at least 80%")]
	[Row("> next", "next")]
	[Row("a > b > c", "a >b >c")]
	[Row("(> 5)", "more than 5")]
	[Row("()", null)]
	public void TheTextOfAHopIsOneItsLineReadsAsAnEvent(string text, string? happening)
	{
		var (code, stdout, _) = Run($"flowchart\n  a -->|\"{text}\"| b\n");

		code.Should().Be(0);
		NotNull(NotNull(FigureReaderTests.Parse(stdout).Document).Path).Hops[0].Event.Should().Be(happening);
	}

	[VerifyTest]
	[Row("x[any state] --> z", "any -> z")]
	[Row("x[From every state] --> z & y", "any -> z\nany -> y")]
	[Row("x[\"(all states)\"] -->|close| z", "any -> z: close")]
	// An edge to a block that is no end, an edge into the node, and a name that only starts so.
	[Row("x[any state] --> z --> y", null)]
	[Row("x[any state] --> z\na --> x", null)]
	[Row("x[any customer] --> z", null)]
	public void ANodeThatStandsForAnyStateIsAny(string statements, string? edges)
	{
		var figure = Convert("a --> b --> c --> d\n" + statements).Figure;

		var any = figure.Right?.Edges.Where(edge => edge is FigureChain chain && chain.Stops[0].Ends[0].Kind == FigureEndKind.Any).ToList() ?? [];
		string.Join('\n', any.Select(FigureReaderTests.Text)).Should().Be(edges ?? "");
	}

	[VerifyTest]
	public void TwoNodesWithOneLabelGetTwoNames()
	{
		var (figure, problems) = Convert("a[Deploy] --> b[Deploy 2] --> c[Deploy] --> d[Deploy]");

		Names(NotNull(figure.Path).Blocks).Should().Be("Deploy|Deploy 2|Deploy 3|Deploy 4");
		string.Join('|', problems.Select(problem => problem.Code)).Should().Be("DuplicateName|DuplicateName");
	}

	[VerifyTest]
	public void ABuildPipelineWhoseLastStepIsRolledBackKeepsItsPathAndHasTheFailuresAtTheRight()
	{
		var (code, stdout, stderr) = Run("""
			flowchart LR
			  a[Checkout] --> b[Compile] --> c{Unit tests pass?}
			  c -->|yes| d[Package] --> e[Deploy] --> f[Live]
			  c -->|no| x[Notify the author]:::fail
			  f -->|health check failed| y[Roll back] --> e

			""");

		code.Should().Be(0);
		stdout.Should().Be("""
			figure

			role "fail" = fail

			path:
			  Checkout
			  Compile
			  Unit tests pass?
			  > yes
			  Package
			  Deploy
			  Live

			right:
			  Notify the author [end, "fail"]
			  Roll back
			  fail Unit tests pass? -> Notify the author: no
			  fail Live -> Roll back: health check failed
			  Roll back -> Deploy

			""");
		string.Join('|', stderr.Split('\n').Where(line => line.Contains("NoSentence", StringComparison.Ordinal)).Select(line => line.Split('\'')[1]))
			.Should().Be("Checkout|Compile|Unit tests pass?|Package|Deploy|Live|Roll back");
	}

	[VerifyTest]
	public void AWarningNamesABlockAsTheFigureDoes()
	{
		var (_, problems) = Convert("a[Deploy] --> b[Deploy] --- c\nclick b \"https://example.com\" \"Twice\"");

		var messages = string.Join('\n', problems.Select(problem => problem.Message));
		messages.Should().Contain("The link of 'Deploy 2' to https://example.com is not kept");
		messages.Should().Contain("The tooltip of 'Deploy 2', 'Twice', is not kept");
		messages.Should().Contain("The edge 'Deploy 2 -> c' had no arrowhead");
	}

	[VerifyTest]
	public void ANoteAboveAStatementIsANoteWithTheNameOfItsPart()
	{
		var (figure, _) = Convert("%% @note Open from nine.\na[Front desk]\n%% @note Twice: At noon and at six.\na -->|by cart| b\n%% @note Three people work here.\nsubgraph s [Back room]\nb\nend");

		string.Join('\n', figure.Notes.Select(note => $"{note.Heading} / {note.Text}")).Should().Be(
			"Front desk / Open from nine.\nTwice / At noon and at six.\nBack room / Three people work here.\nBack room / b");
	}

	[VerifyTest]
	public void ASubgraphIsANoteAndAnEdgeOfOneEndsAtItsFirstOrLastBlock()
	{
		var (figure, problems) = Convert("""
			subgraph one [Build: two jobs]
			  a --> b
			end
			subgraph two
			  subgraph three [Inner]
			    d
			  end
			  c --> d
			end
			subgraph four [Later]
			end
			one -->|then| two
			two --> four
			one --> one
			""");

		Names(NotNull(figure.Path).Blocks).Should().Be("a|b|c|d|Later");
		string.Join('\n', figure.Notes.Select(note => $"{note.Heading} / {note.Text}")).Should().Be("Build / two jobs: a, b\nInner / d\ntwo / c, Inner");
		problems.Select(problem => problem.Message).Should().Contain("The edge 'Build: two jobs -> two' joins a subgraph, which a figure has no block for. It is 'b -> c' in the figure. Check that it is what the edge meant.");
		problems.Select(problem => problem.Message).Should().Contain("The edge 'Build: two jobs -> Build: two jobs' is not kept, because it joins a subgraph to itself.");
	}

	[VerifyTest]
	public void TheFrameOfTheFlowchartIsKept()
	{
		var (code, stdout, stderr) = Run("""
			---
			title: Front matter
			config:
			  theme: dark
			---
			%% @title How it is made
			%% @subtitle One oven.
			%% @source The recipe book
			%% @leftout The washing up
			%% @note Why so long: the dough rests.
			%% @look midnight
			flowchart TD
			  a[Mix: Flour meets water.] --> b[Bake]
			  click a "https://example.com/mix" "How to mix"

			""");

		code.Should().Be(0);
		stdout.Should().Be("""
			%% @look midnight
			figure How it is made
			subtitle: One oven.

			path:
			  Mix: Flour meets water.
			  Bake [end]

			notes:
			  Why so long: the dough rests.

			source: The recipe book
			leftout: The washing up

			""");
		LineAssert.Equal(
			stderr.Split('\n'),
			"flow.mmd: warning NotKept: The config of the front matter and of the directives is not kept, because it says how the flowchart is drawn.",
			"flow.mmd: warning NotKept: The link of 'Mix' to https://example.com/mix is not kept, because a block has none. Name the page in a 'source:' line if a reader should go there.",
			"flow.mmd: warning NotKept: The tooltip of 'Mix', 'How to mix', is not kept. Write it as the block's sentence or as a 'note:' under it.",
			"");
	}

	[VerifyTest]
	public void TheAccessibilityTextIsTheTitleAndTheSubtitleOfAFlowchartWithNoOther()
	{
		var figure = Convert("accTitle: How it is made\naccDescr: One oven.\na --> b").Figure;

		(figure.FigureTitle, figure.Subtitle).Should().Be(("How it is made", "One oven."));
	}

	[VerifyTest]
	public void ASourceThatIsNoFlowchartExitsWith1AndPrintsNoFigure()
	{
		Run("pie\n  \"a\": 1\n").Should().Be(
			(1, "", "stm: flow.mmd is the diagram type 'pie' and not a flowchart. A flowchart's first line after its front matter is 'flowchart' and a direction.\n"));
		Run("flowchart TD\n").Should().Be(
			(1, "", "flow.mmd: error NoArrangement: The flowchart has no node, and a figure's path needs a block.\n"));
		var (code, stdout, stderr) = Run("flowchart TD\n  a --> [\n");
		(code, stdout).Should().Be((1, ""));
		stderr.Should().StartWith("flow.mmd:2:");
	}

	[VerifyTest]
	public void WithoutAnInputItReadsStdin()
	{
		var host = new SharedStmCommandTests.MemoryHost { Stdin = "flowchart\n  a --- b\n" };

		Commands.StmCommand.Run(["figure", "--from-flowchart"], host).Should().Be(0);

		host.Stdout.ToString().Should().Be("figure\n\npath:\n  a\n  b [end]\n");
		host.Stderr.ToString().Should().Be("""
			<stdin>: warning NotKept: The edge 'a -> b' had no arrowhead, and a figure's edge has one. Check that it points the right way.
			<stdout>:4:3: warning NoSentence: The block 'a' has no sentence. Say in one sentence what happens here.

			""");
	}

	/// <summary>Every flowchart of the corpus that parses, held to what <see cref="AssertConverts"/> says.</summary>
	[VerifyTest]
	public void EveryFlowchartOfTheCorpusConvertsIntoAFigureThatParses()
	{
		var converted = 0;
		foreach (var file in Directory.GetFiles(Repository.Resolve("corpus/flowchart"), "*.mmd"))
		{
			if (Mermaid.Default.TryParse(File.ReadAllText(file), out var document, out _) && document is FlowchartDocument { Nodes.Count: > 0 } flowchart)
			{
				AssertConverts(flowchart, Path.GetFileName(file));
				converted++;
			}
		}

		converted.Should().BeGreaterThan(100);
	}

	[VerifyTest]
	public void AnyFlowchartConvertsIntoAFigureThatParses() =>
		FlowchartGenerator.Document.Where(document => document.Nodes.Count > 0).Sample(document => AssertConverts(document, "a generated flowchart"), iter: 300);

	/// <summary>The figure parses, has each node as a block, and gives each block with no sentence its warning.</summary>
	private static void AssertConverts(FlowchartDocument flowchart, string name)
	{
		var figure = NotNull(FigureFromFlowchart.Convert(flowchart, []));
		var source = Mermaid.Default.Write(figure);
		_ = Mermaid.Default.TryParse(source, out var parsed, out var problems);
		var errors = problems.Where(problem => problem.Severity == DiagnosticSeverity.Error || problem.Code == FigureProblems.UnusedWords);
		errors.Should().BeEmpty($"{name}: {string.Join('\n', errors)}\n{source}");

		var read = (FigureDocument)NotNull(parsed);
		DocumentDump.FirstDifference(DocumentDump.Lines(figure), DocumentDump.Lines(read)).Should().BeNull($"{name} reads back as it was written:\n{source}");
		var blocks = (List<FigureBlock>)[.. NotNull(read.Path).Blocks, .. read.Left?.Blocks ?? [], .. read.Right?.Blocks ?? []];
		problems.Count(problem => problem.Code == FigureProblems.NoSentence).Should().Be(blocks.Count(block => block.Sentence is null && !block.End), name);

		// A node that stands for any state is the one node that is no block.
		var groups = flowchart.Subgraphs.Select(group => group.Id).ToHashSet(StringComparer.Ordinal);
		var nodes = flowchart.Nodes.Count(node => !groups.Contains(node.Id)) + flowchart.Subgraphs.Count(group => group.Nodes.Count == 0);
		var hasAny = (read.Right?.Edges ?? []).OfType<FigureChain>().Any(chain => chain.Stops[0].Ends[0].Kind == FigureEndKind.Any);
		(hasAny ? blocks.Count < nodes : blocks.Count == nodes).Should().BeTrue($"{name} has {nodes} nodes and {blocks.Count} blocks");
	}

	private static (FigureDocument Figure, List<MermaidDiagnostic> Problems) Convert(string statements)
	{
		var problems = new List<MermaidDiagnostic>();
		var flowchart = (FlowchartDocument)Mermaid.Default.Parse("flowchart TD\n" + statements + "\n");
		return (NotNull(FigureFromFlowchart.Convert(flowchart, problems)), problems);
	}

	private static string Names(List<FigureBlock> blocks) => string.Join('|', blocks.Select(block => block.Display));

	private static string Edges(FigureSide side) => string.Join('\n', side.Edges.Select(FigureReaderTests.Text));

	private static (int Code, string Stdout, string Stderr) Run(string source)
	{
		var host = new SharedStmCommandTests.MemoryHost { Files = { ["flow.mmd"] = source } };
		var code = Commands.StmCommand.Run(["figure", "--from-flowchart", "flow.mmd"], host);
		return (code, host.Stdout.ToString(), host.Stderr.ToString());
	}
}
