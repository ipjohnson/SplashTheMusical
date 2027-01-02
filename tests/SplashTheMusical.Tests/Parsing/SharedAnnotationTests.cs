using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>
/// The annotations of the whole diagram in the types whose parser reads none, as "What is read now" of
/// <c>docs/enhanced-diagrams.md</c> gives them.
/// </summary>
public class SharedAnnotationTests
{
	private const string FlowchartWords = "Its words are @view, @title, @subtitle, @source, @leftout, @look and @note.";

	// The parsers of the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey, the git graph, the treemap, the flowchart, the class diagram, the kanban board, the mindmap, the tree view, the Ishikawa diagram, the event model, the ZenUML diagram and the figure read their own, and the others are STM's own types, which take none.
	private static readonly string[] WithoutSharedWords = ["gantt", "sequence", "er", "xychart", "journey", "gitGraph", "treemap", "flowchart-v2", "flowchart-elk", "classDiagram", "kanban", "mindmap", "treeView", "ishikawa", "eventmodeling", "zenuml", "figure", "openapi", "asyncapi", "jsonschema", "data", "mockup"];

	[VerifyTest]
	public void EveryCoreModuleHasSharedWordsOrIsNamedHere() =>
		VerifyEquivalent(
			Mermaid.CoreModules.Select(m => m.DiagramType).Where(t => SharedAnnotations.WordsOf(t) is null).ToHashSet(),
			WithoutSharedWords.ToHashSet());

	[VerifyTest]
	public void EveryTypeKeepsTheWordsOfTheWholeDiagramAndDrawsTheSame()
	{
		var problems = new List<string>();
		foreach (var type in Mermaid.CoreModules.Select(m => m.DiagramType).Except(WithoutSharedWords))
		{
			var plain = CancellationTests.Sources[type].TrimEnd('\n');
			var source = $"%% @note Whole\n{plain}\n  %% @source Below\n%% @look mermaid\n";
			var annotations = "%% @note Whole\n%% @source Below\n%% @look mermaid\n";

			var (document, warnings) = Parse(source);

			var written = Mermaid.Default.Write(document);
			var expected = annotations + Mermaid.Default.Write(Mermaid.Default.Parse(plain));
			var again = Parse(written);
			if (warnings.Count + again.Warnings.Count > 0)
			{
				problems.Add($"{type}: {string.Join('\n', warnings.Concat(again.Warnings))}");
			}

			if (written != expected || Mermaid.Default.Write(again.Document) != written)
			{
				problems.Add($"{type}: wrote\n{written}");
			}

			if (Mermaid.Default.RenderSvg(source) != Mermaid.Default.RenderSvg(plain))
			{
				problems.Add($"{type}: draws something else");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheWordsOfTheWholeDiagramAreKeptWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @title in the front matter"
			---
			%% @subtitle First
			%%{init: {"theme": "dark"}}%%
			%% @note Above the keyword
			flowchart TD
			    %% a plain comment
			    %% @leftout The queue
			    A --> B
			    %%{init: {
			      "look": "classic" } }%% %% @source The code
			    B --> C
			%% @look mermaid @view matrix
			""");

		warnings.Should().BeEmpty();
		Text(document).Should().Be("subtitle=First 4:4|note=Above the keyword 6:4|leftout=The queue 9:8|source=The code 12:34|look=mermaid 14:4|view=matrix 14:18");
	}

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachLineBreakEndsAnAnnotation(string newLine)
	{
		var (document, warnings) = Parse(string.Join(newLine, "%% @title T", "pie", "%% @note N", "\"a\" : 1", "%% @source S", ""));

		Text(document).Should().Be("title=T 1:4|source=S 5:4");
		warnings.Should().Equal(["3:4: warning: A pie chart does not keep '@note' above a statement yet, so a write leaves it out."]);
	}

	[VerifyTest]
	[Row("flowchart TD\n%% @titel T\nA --> B\n", "2:4: warning: A flowchart has no word '@titel'. Did you mean '@title'? " + FlowchartWords)]
	[Row("flowchart TD\n%% @owner Ada\nA --> B\n", "2:4: warning: A flowchart has no word '@owner'. " + FlowchartWords)]
	[Row("flowchart TD\n%% @note Hi\nA --> B\n", "2:4: warning: A flowchart does not keep '@note' above a statement yet, so a write leaves it out.")]
	[Row("flowchart TD\nA --> B\n%% @note Hi\n\n%% plain\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("flowchart TD\nA --> B\n%% @title\n", "3:4: warning: '@title' takes a text, and none is given.")]
	[Row("%% @look @title T\nflowchart TD\nA --> B\n", "1:4: warning: '@look' takes the name of a look, and none is given.", "%% @title T\n")]
	[Row("%% @title One\nflowchart TD\nA --> B\n%% @title Two\n", "1:4: warning: '@title' is given again on line 4, and the last one counts.", "%% @title Two\n")]
	[Row("%% @title a %%{ }\nflowchart TD\nA --> B\n", "1:11: warning: '@title' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AProblemIsAWarningAndTheDiagramDraws(string source, string warning, string drawn = "")
	{
		var (_, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		var plain = string.Join('\n', source.Split('\n').Where(line => !line.StartsWith("%%", StringComparison.Ordinal)));
		Mermaid.Default.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(drawn + plain));
	}

	/// <summary>The types with words of their own in <c>docs/enhanced-diagrams.md</c>, and those words.</summary>
	[VerifyTest]
	[Row("er", "about rows mark values group")]
	[Row("xychart", "target event callout")]
	[Row("journey", "quote fix lane")]
	[Row("gitGraph", "about date")]
	[Row("flowchart-v2", "view")]
	[Row("treemap", "view")]
	public void ATypesOwnWordIsNotCalledUnknown(string type, string words)
	{
		foreach (var word in words.Split(' '))
		{
			var plain = CancellationTests.Sources[type];
			var keyword = plain.IndexOf('\n', StringComparison.Ordinal) + 1;

			Parse($"%% @{word} x\n{plain}").Warnings.Where(w => w.Contains("has no word", StringComparison.Ordinal)).Should().BeEmpty(word);
			Parse(plain.Insert(keyword, $"%% @{word} x\n")).Warnings.Where(w => w.Contains("has no word", StringComparison.Ordinal)).Should().BeEmpty(word);
		}
	}

	[VerifyTest]
	public void AWriteKeepsAWordOfTheTypeThatIsAboutTheWholeDiagram()
	{
		var (document, warnings) = Parse("treemap\n%% @view bars\n\"Shop\"\n    \"Books\": 10\n");

		warnings.Should().BeEmpty();
		Mermaid.Default.Write(document).Should().StartWith("%% @view bars\ntreemap");
	}

	[VerifyTest]
	[Row("yaml\n%% @title T\n")]
	[Row("yaml\na: \"%% @title T\"\n")]
	public void StmsOwnTypesAreLeftAsTheyAre(string source)
	{
		if (Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			document!.DiagramAnnotations.Should().BeEmpty();
		}

		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Warning).Should().BeEmpty();
	}

	[VerifyTest]
	public void AnyMixOfCommentsDirectivesAndLineBreaksReadsBackAsItIsWritten()
	{
		string[] comments = ["%% @title Ada", "%%@subtitle b", "  %% @source s", "%% @leftout q", "%% @look a", "%% plain", "%%{init: {}}%%%% @source t"];
		string[] tails = [" @note x", " @look b", " @view", " %%{", " %%{ }", " %%{init: {}}%%", "%", "{", " \u2028 c", " "];
		var comment = Gen.Select(Gen.OneOf(comments), Gen.OneOf(tails).Array[0, 4], (start, rest) => start + string.Concat(rest));
		var line = Gen.Select(Gen.OneOf(comment, Gen.OneOf("A --> B", "", "%%{init: {}}%%")), Gen.OneOf("\n", "\r\n", "\r"), (text, end) => text + end);
		var parsed = 0;
		line.Array[0, 12].Sample(
			lines =>
			{
				var source = "%% @subtitle s\nflowchart TD\nA --> C\n" + string.Concat(lines);
				if (!Mermaid.Default.TryParse(source, out var document, out _))
				{
					return;
				}

				_ = Interlocked.Increment(ref parsed);

				var written = Mermaid.Default.Write(document!);
				var again = Mermaid.Default.Parse(written);
				again.DiagramAnnotations.Select(a => $"{a.Word}={a.Value}").Should().Equal(document!.DiagramAnnotations.Select(a => $"{a.Word}={a.Value}"), source);
				Mermaid.Default.Write(again).Should().Be(written, source);
			},
			iter: 10_000);

		parsed.Should().BeGreaterThan(3_000);
	}

	private static (MermaidDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics, RoundTripPropertyTests.WithoutDeadline))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return (document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(MermaidDocument document) =>
		string.Join('|', document.DiagramAnnotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}

/// <summary>A source with no annotation pays nothing for <see cref="SharedAnnotations"/>.</summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class SharedAnnotationAllocationTests
{
	[VerifyTest]
	[Row("flowchart TD\n  A --> B\n")]
	[Row("%% a comment\nflowchart TD\n  %% @2 is no word\n  A --> B\n  %% mail ada@example.org\n  %%\n")]
	public void ASourceWithNoAnnotationAllocatesNothing(string source)
	{
		var document = Mermaid.Default.Parse(source);
		var context = new DiagramParseContext("flowchart-v2", source.IndexOf("flowchart", StringComparison.Ordinal), ResourceLimits.Default, []);

		Allocations.Measure(() => FlowchartAnnotations.Read(source, context, (FlowchartDocument)document)).Should().Be(0);
		Allocations.Measure(() => SharedAnnotations.Read(source, context, document)).Should().Be(0);

		context.Diagnostics.Should().BeEmpty();
	}
}
