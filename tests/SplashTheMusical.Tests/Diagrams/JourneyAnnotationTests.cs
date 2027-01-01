using CsCheck;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on a user journey: where each goes, its warnings and the write.</summary>
public class JourneyAnnotationTests
{
	private const string Words = "Its words are @quote, @fix, @lane, @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with each word at each of its places.</summary>
	private const string Library = """
		%% @subtitle The form at the desk nearly loses the reader.
		%% @note Five people: one of them twice
		journey
		    title Joining the library
		    %% @note Before the first visit
		    section Find it
		    %% @quote It is open at 10:30; good: I work late #1
		    %% @lane Where: Map: on a phone
		    Look it up: 4: Dana
		    %% @note Ask @ada first
		    section Join
		    %% @quote They said "one minute".
		    %% @fix Ask for #35; less: a name & 100%% of it
		    %% @lane Where: Desk
		    %% @lane "Who, and: when": Sam, at noon
		    %% @note Quick: for some
		    Fill in the form : 1: Dana, Sam
		    Borrow a book: 5: Dana

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachAnnotationIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Library.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be("subtitle=The form at the desk nearly loses the reader. 1:4|note=Five people: one of them twice 2:4");
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(
			["note=Before the first visit 5:8",
			"quote=It is open at 10:30; good: I work late #1 7:8|lane=Where: Map: on a phone 8:8",
			"note=Ask @ada first 10:8",
			"quote=They said \"one minute\". 12:8|fix=Ask for #35; less: a name & 100%% of it 13:8|lane=Where: Desk 14:8|lane=\"Who, and: when\": Sam, at noon 15:8|note=Quick: for some 16:8",
			""]);
		Mermaid.Default.Write(document).Should().Be(Library.ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void TheWholeJourneysWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @fix in the front matter"
			---
			%% @source Five calls
			journey
			%% @note Above the title
			title Joining
			%% @note Above the accessibility title
			accTitle: Joining
			%% @note Above the description
			accDescr {
			  two

			  lines
			}
			%% @leftout The renewal
			%%{init: {"theme": "dark"}}%%
			%% @fix Ask for less
			Fill in the form: 1: Dana
			%% @subtitle Below the tasks
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=Five calls 4:4|note=Above the title 6:4|note=Above the accessibility title 8:4|note=Above the description 10:4|leftout=The renewal 16:4|subtitle=Below the tasks 20:4");
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["fix=Ask for less 18:4"]);
	}

	/// <summary>The lexer has rules of its own for <c>%</c> and <c>#</c>, whose lines are neither statements nor annotations.</summary>
	[VerifyTest]
	[Row("%% @fix x\n\n%% plain\nA: 1", "fix=x 2:4")]
	[Row("%% @fix x\n%%\nA: 1", "fix=x 2:4")]
	[Row("%% @fix x\n% one sign\n# a hash\nA: 1", "fix=x 2:4")]
	[Row("# a hash\n% one sign\n%%\n  %%@fix x  \nA: 1", "fix=x 5:5")]
	[Row("section S\nA%: 1\n%% @fix x\nB: 1", "//fix=x 4:4")]
	[Row("A: 1 %% @fix no\n%% @fix x\nB: 1", "/fix=x 3:4")]
	[Row("A: 1 # a hash\n%% @fix x\nB: 1", "/fix=x 3:4")]
	[Row("section\nS\n%% @fix x\nA: 1", "/fix=x 4:4")]
	[Row("%% @note x\nsection\nS\nA: 1", "note=x 2:4/")]
	[Row("accDescr { one } A: 1\n%% @fix x\nB: 1", "/fix=x 3:4")]
	[Row("A: 1\n%%{init: {}}%% %% @fix x\nB: 1", "/fix=x 3:19")]
	public void AnAnnotationStandsAboveTheNextStatement(string statements, string expected)
	{
		var (document, warnings) = Parse("journey\n" + statements + "\n");

		warnings.Should().BeEmpty();
		string.Join('/', document.Statements.Select(s => Text(s.Annotations))).Should().Be(expected);
	}

	[VerifyTest]
	[Row("%% @fxi Less", "4:4: warning: A user journey has no word '@fxi'. Did you mean '@fix'? " + Words)]
	[Row("%% @owner Ada", "4:4: warning: A user journey has no word '@owner'. " + Words)]
	[Row("%% @quote", "4:4: warning: '@quote' takes a text without quotation marks, and none is given.")]
	[Row("%% @quote \"Too long: really\"", "4:11: warning: '@quote' takes a text without quotation marks, and '\"Too long: really\"' is none.")]
	[Row("%% @quote “Too long”", "4:11: warning: '@quote' takes a text without quotation marks, and '“Too long”' is none.")]
	[Row("%% @fix", "4:4: warning: '@fix' takes a text, and none is given.")]
	[Row("%% @note", "4:4: warning: '@note' takes a text, and none is given.")]
	[Row("%% @lane", "4:4: warning: '@lane' takes a name, a colon and a text, and none is given.")]
	[Row("%% @lane Desk", "4:10: warning: '@lane' takes a name, a colon and a text, and 'Desk' is none.")]
	[Row("%% @lane Open 10:30", "4:10: warning: '@lane' takes a name, a colon and a text, and 'Open 10:30' is none.")]
	[Row("%% @lane Where:", "4:10: warning: '@lane' takes a name, a colon and a text, and 'Where:' is none.")]
	[Row("%% @lane : Desk", "4:10: warning: '@lane' takes a name, a colon and a text, and ': Desk' is none.")]
	[Row("%% @lane Who, when: Sam", "4:10: warning: '@lane' takes a name, a colon and a text, and 'Who, when: Sam' is none.")]
	[Row("%% @lane \"Where: Desk", "4:10: warning: '@lane' takes a name, a colon and a text, and '\"Where: Desk' is none.")]
	public void AProblemIsAWarningAndTheJourneyDrawsTheSame(string comment, string warning)
	{
		const string Before = "journey\nsection Join\nLook it up: 4: Dana\n";
		const string After = "Fill in the form: 1: Dana, Sam\n";

		var (document, warnings) = Parse(Before + comment + "\n" + After);

		warnings.Should().Equal([warning]);
		document.Statements[2].Annotations.Should().HaveCount(1);
		document.Statements[2].Annotations[0].Ignored.Should().BeTrue();
		Mermaid.Default.RenderSvg(Before + comment + "\n" + After).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("quote One", "quote Two", "'@quote' is given again on line 3, and the last one counts.")]
	[Row("fix One", "fix Two", "'@fix' is given again on line 3, and the last one counts.")]
	[Row("lane Where: Desk", "lane \"Where\": Door", "'@lane' names 'Where' again on line 3, and the last one counts.")]
	public void TheLastOfTwoCountsAndAWriteKeepsBoth(string first, string second, string warning)
	{
		var source = $"journey\n    %% @{first}\n    %% @{second}\n    Join: 1\n    %% @{first}\n    Leave: 2\n";

		var (document, warnings) = Parse(source);

		warnings.Should().Equal([$"2:8: warning: {warning}"]);
		document.Statements[0].Annotations.Select(a => a.Ignored).Should().Equal([true, false]);
		document.Statements[1].Annotations.Select(a => a.Ignored).Should().Equal([false]);
		Mermaid.Default.Write(document).Should().Be(source);
	}

	[VerifyTest]
	[Row("%% @quote Hm\njourney\nA: 1\n", "1:4: warning: '@quote' stands above a task, not above the keyword line.")]
	[Row("journey\n%% @fix Less\ntitle T\nA: 1\n", "2:4: warning: '@fix' stands above a task, not above a setting of the diagram.")]
	[Row("journey\n%% @lane Where: Desk\nsection S\nA: 1\n", "2:4: warning: '@lane' stands above a task, not above a section.")]
	[Row("journey\nA: 1\n%% @quote Hm\n", "3:4: warning: '@quote' has no statement under it.")]
	[Row("journey\nA: 1\n%% @fix Less: #1", "3:4: warning: '@fix' has no statement under it.")]
	[Row("journey\nA: 1\n%% @lane Where: Desk\n\n# a hash\n% one sign\n", "3:4: warning: '@lane' has no statement under it.")]
	[Row("journey\nA: 1\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("journey\n%% @note a %%{ }\nA: 1\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedAnnotationIsAWarning(string source, string warning) => Parse(source).Warnings.Should().Equal([warning]);

	/// <summary>Annotations between any lines of a journey, also inside a description, change none of its statements.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"journey", "title A day: #quot;long#quot;", "", "accTitle: T", "accDescr {", "one", "two", "}", "# a hash", "section", "Next", "  Make tea : 5: Me,  You",
			"% one sign", "section #35; S", "b: 2rem:", "c: 0x10: Me: more", "%%", "d:  : Me # hash",
		];
		string[] comments = ["%% @quote Yes: 5: Me", "  %% @fix Less #1; or #quot;", "%%@lane Where: 10:30", "%% @note section T", "%% @note } %", "%% @quote"];
		var plain = Statements(Parse(string.Join('\n', lines)).Document);
		plain.Should().HaveCount(7);

		Gen.Select(Gen.Int[0, lines.Length], Gen.Int[0, comments.Length - 1]).Array[1, 8].Sample(places =>
		{
			var commented = new List<string>();
			for (var i = 0; i <= lines.Length; i++)
			{
				commented.AddRange(places.Where(p => p.Item1 == i).Select(p => comments[p.Item2]));
				if (i < lines.Length)
				{
					commented.Add(lines[i]);
				}
			}

			var source = string.Join('\n', commented);
			Statements(Parse(source).Document).Should().Equal(plain, source);
		});
	}

	[VerifyTest]
	public void ALanesNameAndTextAreRead()
	{
		JourneyAnnotations.Lane("Where: Map: on a phone").Should().Be(("Where", "Map: on a phone"));
		JourneyAnnotations.Lane("\"Who, and: when\" :  Sam, at noon").Should().Be(("Who, and: when", "Sam, at noon"));
		JourneyAnnotations.Lane("Where:Desk").Should().BeNull();
		JourneyAnnotations.Lane("\"\": Desk").Should().BeNull();
	}

	[VerifyTest]
	[Row("Fix", "less", "a word with a capital")]
	[Row("fix", "", "an empty value")]
	[Row("fix", " less", "space before the value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("title", "Joining", "a word of the whole journey above a task")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		var document = new JourneyBuilder().Task("Join", 1).Build();
		document.Statements[0].Annotations = [new(word, value)];

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	public void AJourneyThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("journey\n%% @fxi Less\nA: 1\nB\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLineAndReadBack()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", "%", "#", ":", " @quote Hm: 5", " @lane a: #1", "@note x", " ", "\n", "\n", "\r\n", "\r", "\na: 1: Me", "\nsection", "\nsection S", "\ntitle T", "accDescr {", "}", "\u2028"];
		var parsed = 0;
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 20].Sample(
			parts =>
			{
				var source = "journey\n%% @fix Less\na: 1\n" + string.Concat(parts);
				if (!Mermaid.Default.TryParse(source, out var read, out _))
				{
					return;
				}

				_ = Interlocked.Increment(ref parsed);
				var document = (JourneyDocument)read!;
				var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
				foreach (var annotation in document.DiagramAnnotations.Concat(document.Statements.SelectMany(s => s.Annotations)))
				{
					lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
				}

				string written;
				try
				{
					written = Mermaid.Default.Write(document);
				}
				catch (ArgumentException)
				{
					// A name or a title can hold what the grammar has no way to write on one line, with an annotation or without.
					foreach (var statement in document.Statements)
					{
						statement.Annotations = [];
					}

					document.DiagramAnnotations = [];
					Throws<ArgumentException>(() => Mermaid.Default.Write(document));
					return;
				}

				Values((JourneyDocument)Mermaid.Default.Parse(written)).Should().Equal(Values(document), source);
			},
			iter: 20_000);

		parsed.Should().BeGreaterThan(1_000);
	}

	/// <summary>The annotations of the journey and then of each statement, without their places.</summary>
	private static List<string> Values(JourneyDocument document) =>
		[.. new[] { document.DiagramAnnotations }.Concat(document.Statements.Select(s => s.Annotations)).Select(list => string.Join('|', list.Select(a => $"{a.Word}={a.Value}")))];

	/// <summary>The texts of the journey and its statements, without the annotations.</summary>
	private static List<string> Statements(JourneyDocument document) =>
	[
		$"{document.DiagramTitle}|{document.AccessibilityTitle}|{document.AccessibilityDescription}",
		.. document.Statements.Select(s => s is JourneyTask task ? $"{task.Name}|{task.Score}|{string.Join(',', task.People)}" : $"section {((JourneySection)s).Name}"),
	];

	private static (JourneyDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((JourneyDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
