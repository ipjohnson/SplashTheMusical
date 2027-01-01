using CsCheck;
using SplashTheMusical.Diagrams.Sequence;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on a sequence diagram: where each goes, its warnings and the write.</summary>
public class SequenceAnnotationTests
{
	private const string Words = "Its words are @about, @phase, @took, @wait, @fail, @retry, @ok, @title, @subtitle, @source, @leftout, @look and @note.";

	[VerifyTest]
	public void AnAnnotationReachesTheStatementUnderIt()
	{
		var (document, warnings) = Parse("""
			sequenceDiagram
			    %% @note The front of the shop
			    box Front
			        %% @about Takes orders
			        participant A
			        %% @note Gone at night
			        actor B
			    end
			    %% @about The bank
			    create participant C
			    %% @phase Ask
			    %% @took 24 ms @retry @fail
			    A->>C: Hello
			    %% @note Over both
			    Note over A,C: Here
			    %% @phase Repeat
			    loop Each day
			        %% @wait The night
			        A->>C: Again
			    end
			    alt Yes
			    %% @note Rare
			    else No
			        %% @ok
			        link->>A: Done
			    end
			    %% @note Works
			    activate A
			    %% @note Where to read on
			    link A: Wiki @ https://example.com/w
			    %% @note Closed
			    destroy C
			    A-xC: Bye
			""");

		warnings.Should().BeEmpty();
		document.DiagramAnnotations.Should().BeEmpty();
		Dump(document.Statements).Should().Equal(
			[
				"SequenceBox note=The front of the shop 2:8",
				"SequenceParticipant about=Takes orders 4:12",
				"SequenceParticipant note=Gone at night 6:12",
				"SequenceParticipant about=The bank 9:8",
				"SequenceMessage phase=Ask 11:8|took=24 ms 12:8|retry= 12:20|fail= 12:27",
				"SequenceNote note=Over both 14:8",
				"SequenceBlock phase=Repeat 16:8",
				"SequenceMessage wait=The night 18:12",
				"SequenceBlock ",
				"section note=Rare 22:8",
				"SequenceMessage ok= 24:12",
				"SequenceActivation note=Works 27:8",
				"SequenceActorData note=Where to read on 29:8",
				"SequenceDestroy note=Closed 31:8",
				"SequenceMessage ",
			]);
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			%% @subtitle Two cards
			%% @note The times are in UTC.
			sequenceDiagram
			    %% @note A note above a setting
			    title The sale
			    %% @note Numbers
			    autonumber
			    loop Each
			        A->>B: Hello
			        %% @source The log
			    end
			    %% @leftout The mail
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"subtitle=Two cards 1:4|note=The times are in UTC. 2:4|note=A note above a setting 4:8|note=Numbers 6:8|source=The log 10:12|leftout=The mail 12:8");
		Dump(document.Statements).All(l => l.EndsWith(' ')).Should().BeTrue("no statement has an annotation");
	}

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void LinesAreCountedPastBlankLinesDirectivesAndDescriptions(string newLine)
	{
		var (document, warnings) = Parse(string.Join(
			newLine,
			"  sequenceDiagram",
			"",
			"accDescr {",
			"  two",
			"",
			"  lines",
			"}",
			"%%{init: {",
			"  \"theme\": \"dark\" } }%% %% @took 1 s",
			"A->>B: One",
			"%%",
			"%%{init: {}}%% B->>A: Two; B->>A: Three",
			"%%@took 2 s",
			"A->>B: Four"));

		warnings.Should().BeEmpty();
		Dump(document.Statements).Should().Equal(["SequenceMessage took=1 s 9:28", "SequenceMessage ", "SequenceMessage ", "SequenceMessage took=2 s 13:3"]);
	}

	[VerifyTest]
	[Row("%% @tok 24 ms", "2:4: warning: A sequence diagram has no word '@tok'. Did you mean '@took'? " + Words)]
	[Row("%% @owner Ada", "2:4: warning: A sequence diagram has no word '@owner'. " + Words)]
	[Row("%% @took long", "2:10: warning: '@took' takes a number with ms, s, min, h or d, such as 24 ms, and 'long' is none.")]
	[Row("%% @took 24", "2:10: warning: '@took' takes a number with ms, s, min, h or d, such as 24 ms, and '24' is none.")]
	[Row("%% @took -2 s", "2:10: warning: '@took' takes a number with ms, s, min, h or d, such as 24 ms, and '-2 s' is none.")]
	[Row("%% @took @ok", "2:4: warning: '@took' takes a number with ms, s, min, h or d, such as 24 ms, and none is given.")]
	[Row("%% @fail badly", "2:10: warning: '@fail' takes no value, and 'badly' is one.")]
	[Row("%% @wait", "2:4: warning: '@wait' takes a text, and none is given.")]
	[Row("%% @took 1 s\n%% @took 2 s", "2:4: warning: '@took' is given again on line 3, and the last one counts.")]
	[Row("%% @took 1 s\n%% @took soon", "3:10: warning: '@took' takes a number with ms, s, min, h or d, such as 24 ms, and 'soon' is none.")]
	[Row("%% @fail @retry @ok", "2:4: warning: '@fail' does not stand with '@ok' above one message, and the last one counts.")]
	[Row("%% @ok\n%% @fail", "2:4: warning: '@ok' does not stand with '@fail' above one message, and the last one counts.")]
	[Row("%% @about A shop", "2:4: warning: '@about' stands above a participant, not above a message.")]
	public void AProblemIsAWarningAndTheDiagramDraws(string comment, string warning)
	{
		var source = $"sequenceDiagram\n{comment}\nA->>B: Hello\n";

		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		document.Statements[0].Annotations.Count(a => a.Ignored).Should().Be(1);
		var mermaid = new RenderOptions { Look = "mermaid" };
		Mermaid.Default.RenderSvg(source, mermaid).Should().Be(Mermaid.Default.RenderSvg("sequenceDiagram\nA->>B: Hello\n", mermaid));
	}

	[VerifyTest]
	[Row("%% @took 1 s\nparticipant A\n", "2:4: warning: '@took' stands above a message, not above a participant.")]
	[Row("%% @fail\nNote over A: n\n", "2:4: warning: '@fail' stands above a message, not above a note.")]
	[Row("%% @wait x\nloop\nA->>B: 1\nend\n", "2:4: warning: '@wait' stands above a message, not above a block.")]
	[Row("%% @phase x\nbox\nparticipant A\nend\n", "2:4: warning: '@phase' stands above a message or a block, not above another statement.")]
	[Row("%% @phase x\nautonumber\n", "2:4: warning: '@phase' stands above a message or a block, not above a setting of the diagram.")]
	[Row("alt\nA->>B: 1\n%% @phase x\nelse\nend\n", "4:4: warning: '@phase' stands above a message or a block, not above a branch of a block.")]
	[Row("loop\nA->>B: 1\n%% @note x\nend\nA->>B: 2\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("box\nparticipant A\n%% @note x\nend\nA->>B: 2\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("A->>B: 1\n%% @took 1 s\n", "3:4: warning: '@took' has no statement under it.")]
	public void AMisplacedAnnotationIsAWarning(string body, string warning)
	{
		var (document, warnings) = Parse("sequenceDiagram\n" + body);

		warnings.Should().Equal([warning]);
		Parse(Mermaid.Default.Write(document)).Warnings.Should().HaveCount(warning.Contains("no statement", StringComparison.Ordinal) ? 0 : 1);
	}

	[VerifyTest]
	[Row("loop Every day\n%% @phase x\nA->>B: 1\nend", "loop Every day", 3)]
	[Row("opt\n%% @phase x\nA->>B: 1\nend", "opt", 3)]
	[Row("par_over Both\nA->>B: 1\nand Later\n%% @phase x\nA->>B: 1\nend", "par_over Both", 5)]
	[Row("rect rgb(0, 0, 255)\n%% @phase x\nA->>B: 1\nend", "rect rgb(0, 0, 255)", 3)]
	[Row("alt Open\nA->>B: 1\nelse Shut\nloop Until ten\n%% @phase x\nA->>B: 1\nend\nend", "alt Open", 6)]
	[Row("critical Connect\n%% @phase x\nloop Until ten\nA->>B: 1\nend\nend", "critical Connect", 3)]
	public void APhaseThatWouldCutABlockIsAWarningThatNamesIt(string block, string name, int line)
	{
		var (document, warnings) = Parse($"sequenceDiagram\n{block}\n%% @phase After\nA->>B: 2\n");

		warnings.Should().Equal([$"{line}:4: warning: '@phase' would cut the block '{name}'. A phase starts above a block or after it."]);
		document.Statements[1].Annotations[0].Ignored.Should().BeFalse();
	}

	[VerifyTest]
	[Row("24 ms", 24)]
	[Row("24ms", 24)]
	[Row("1.5 s", 1500)]
	[Row("2  min", 120_000)]
	[Row("3 h", 10_800_000)]
	[Row("0.5d", 43_200_000)]
	[Row("0 ms", 0)]
	public void ATimeIsANumberWithItsUnit(string value, double milliseconds)
	{
		var (document, warnings) = Parse($"sequenceDiagram\n%% @took {value}\nA->>B: 1\n");

		warnings.Should().BeEmpty();
		var details = SequenceDetails.Of(document.Statements[0].Annotations)!;
		details.Took.Should().Be(milliseconds);
		details.TookText.Should().Be(string.Join(' ', value.Replace("ms", " ms", StringComparison.Ordinal).Replace("d", " d", StringComparison.Ordinal).Split(' ', StringSplitOptions.RemoveEmptyEntries)));
	}

	[VerifyTest]
	[Row("1,5 s")]
	[Row("1. s")]
	[Row(".5 s")]
	[Row("1.2.3 s")]
	[Row("s")]
	[Row("2 seconds")]
	[Row("2 S")]
	[Row("1e3 ms")]
	public void AnotherFormOfATimeIsRefused(string value) =>
		Parse($"sequenceDiagram\n%% @took {value}\nA->>B: 1\n").Warnings.Should().HaveCount(1);

	[VerifyTest]
	public void ATimeTooLargeForANumberIsRefused() =>
		Parse($"sequenceDiagram\n%% @took {new string('9', 400)} d\nA->>B: 1\n").Warnings.Should().HaveCount(1);

	[VerifyTest]
	public void AWriteKeepsEachAnnotationAboveItsStatement()
	{
		var (document, _) = Parse("""
			sequenceDiagram
			%% @source The log
			title Sale
			%% @note The shop's own
			box Front
			%% @about Takes orders
			participant A
			end
			%% @took 24ms
			%% @fail   @retry
			%% @note It is style: x:#1; here
			%% @tok 5 ms
			A->>B: Hello
			%% @phase Choose
			alt Yes
			%% @phase In a block
			A->>B: 1
			%% @note Rare
			else No
			B->>A: 2
			%% @subtitle Two cards
			end
			""");

		var written = Mermaid.Default.Write(document);

		written.Should().Be("""
			%% @source The log
			%% @subtitle Two cards
			sequenceDiagram
			  title Sale
			  %% @note The shop's own
			  box transparent Front
			    %% @about Takes orders
			    participant A
			  end
			  %% @took 24ms @fail @retry
			  %% @note It is style: x:#1; here
			  %% @tok 5 ms
			  A->>B: Hello
			  %% @phase Choose
			  alt Yes
			    %% @phase In a block
			    A->>B: 1
			  %% @note Rare
			  else No
			    B->>A: 2
			  end

			""".Replace("\r", "", StringComparison.Ordinal));
		Mermaid.Default.Write(Mermaid.Default.Parse(written)).Should().Be(written);
	}

	[VerifyTest]
	[Row("took", "", "an empty value")]
	[Row("took", "1 s @ok", "a short value with another word in it")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("subtitle", "Text", "a word of the whole diagram above a message")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		var message = new SequenceMessage("A", "B") { Annotations = [new(word, value)] };
		var section = new SequenceBlock(SequenceBlockKind.Alt) { Sections = [new SequenceBlockSection { Annotations = [new(word, value)] }] };
		foreach (var statement in new SequenceStatement[] { message, section })
		{
			Action write = () => Mermaid.Default.Write(new SequenceDocument { Statements = [statement] });
			write.Should().Throw<ArgumentException>(reason);
		}
	}

	[VerifyTest]
	public void RefusesAnAnnotationOfAnAutonumber()
	{
		Action write = () => Mermaid.Default.Write(new SequenceDocument { Statements = [new SequenceAutonumber { Annotations = [new("note", "x")] }] });

		write.Should().Throw<ArgumentException>();
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("sequenceDiagram\n%% @tok 1 s\nA->>B: 1\nA->>\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLine()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", "%", " @took 1 s", "@note x", " ", "\n", "\r\n", "\r", "\nA->>B: 1", "\nloop x", "\nend", "\nalt", "\nelse y", ";", "accDescr {", "}", "\u2028"];
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 24].Sample(
			parts =>
			{
				var source = "sequenceDiagram\n%% @took 2 s\nA->>B: 0\n" + string.Concat(parts);
				if (Mermaid.Default.TryParse(source, out var document, out _))
				{
					var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
					foreach (var annotation in document!.DiagramAnnotations.Concat(All(((SequenceDocument)document).Statements)))
					{
						lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
					}
				}
			},
			iter: 10_000);
	}

	private static IEnumerable<MermaidAnnotation> All(IEnumerable<SequenceStatement> statements) => statements.SelectMany(s => s.Annotations.Concat(
		s is SequenceBlock block ? All(block.Statements).Concat(block.Sections.SelectMany(p => p.Annotations.Concat(All(p.Statements)))) : []));

	private static List<string> Dump(IEnumerable<SequenceStatement> statements)
	{
		var lines = new List<string>();
		foreach (var statement in statements)
		{
			lines.Add($"{statement.GetType().Name} {Text(statement.Annotations)}");
			if (statement is SequenceBox box)
			{
				lines.AddRange(Dump(box.Statements));
			}
			else if (statement is SequenceBlock block)
			{
				lines.AddRange(Dump(block.Statements));
				foreach (var section in block.Sections)
				{
					lines.Add($"section {Text(section.Annotations)}");
					lines.AddRange(Dump(section.Statements));
				}
			}
		}

		return lines;
	}

	private static (SequenceDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(string.Join('\n', diagnostics));
		}

		return ((SequenceDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
