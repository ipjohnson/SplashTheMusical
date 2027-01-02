using CsCheck;
using SplashTheMusical.Diagrams.State;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The notes of <c>docs/enhanced-diagrams.md</c> in a state diagram: where each goes, its warnings and the write.</summary>
public class StateAnnotationTests
{
	private const string Words = "Its words are @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with a note above each kind of statement.</summary>
	private const string Loan = """
		%% @subtitle A book on loan
		%% @note Two shelves: one of them is locked
		stateDiagram-v2
		  %% @note Where every book starts
		  [*] --> Shelf
		  %% @note Asks @ada for #35; 100%% of it
		  %% @note Closed on Monday
		  Shelf : On the shelf
		  %% @note A composite state
		  state Loan {
		    %% @note The direction of the loan
		    direction LR
		    %% @note A state inside
		    Out
		    %% @note The second region
		    --
		    %% @note A line inside
		    Due --> Late : after a week
		  }
		  %% @note One in nine
		  Shelf --> Loan : borrowed
		  %% @note A choice
		  state check <<choice>>
		  %% @note A label of its own
		  state "In repair" as Repair
		  %% @note Above Mermaid's own note
		  note right of Shelf : Ask at the desk
		  %% @note Above a style
		  style Shelf fill:#f9f
		  %% @note Above a class
		  class Shelf,Repair old
		  %% @note Above a link
		  click Shelf href "https://example.com"

		""";

	[VerifyTest]
	[Row("stateDiagram-v2", "\n")]
	[Row("stateDiagram-v2", "\r\n")]
	[Row("stateDiagram-v2", "\r")]
	[Row("stateDiagram", "\n")]
	public void EachNoteIsKeptAboveItsStatementThroughAWrite(string keyword, string newLine)
	{
		var source = Loan.Replace("stateDiagram-v2", keyword, StringComparison.Ordinal);
		var (document, warnings) = Parse(source.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be("subtitle=A book on loan 1:4|note=Two shelves: one of them is locked 2:4");
		All(document.Statements).Select(s => $"{s.GetType().Name} {Text(s.Annotations)}").Should().Equal(
			["StateTransition note=Where every book starts 4:6",
			"StateDeclaration note=Asks @ada for #35; 100%% of it 6:6|note=Closed on Monday 7:6",
			"StateBlock note=A composite state 9:6",
			"StateDirection note=The direction of the loan 11:8",
			"StateDeclaration note=A state inside 13:8",
			"StateDivider note=The second region 15:8",
			"StateTransition note=A line inside 17:8",
			"StateTransition note=One in nine 20:6",
			"StateBlock note=A choice 22:6",
			"StateBlock note=A label of its own 24:6",
			"StateNote note=Above Mermaid's own note 26:6",
			"StateStyle note=Above a style 28:6",
			"StateClassAssignment note=Above a class 30:6",
			"StateClick note=Above a link 32:6"]);
		Mermaid.Default.Write(document).Should().Be(source);
	}

	[VerifyTest]
	[Row("%% @note x\n\n%% plain\nA", "note=x")]
	[Row("%%@note x  \n%%\nA", "note=x")]
	[Row("%%{init: {}}%% %% @note x\nA", "note=x")]
	[Row("state A {\nB\n}\n%% @note x\nC", "//note=x")]
	[Row("A --> B\n%% @note x\nB --> A", "/note=x")]
	[Row("A\n\n\n%% @note x\n\n\n  B", "/note=x")]
	[Row("note right of A\nline\nend note\n%% @note x\nA", "/note=x")]
	public void ANoteStandsAboveTheNextStatement(string statements, string expected)
	{
		var (document, warnings) = Parse("stateDiagram-v2\n" + statements + "\n");

		warnings.Should().BeEmpty();
		string.Join('/', All(document.Statements).Select(s => Text(s.Annotations, places: false))).Should().Be(expected);
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @note in the front matter"
			---
			%% @source The handbook
			stateDiagram-v2
			%% @note Above the direction
			direction LR
			%% @note Above the accessibility title
			accTitle: The loan
			%% @note Above the description
			accDescr {
			  two
			  lines
			}
			%% @note Above a style's definition
			classDef old fill:#f9f
			%% @note Above the scale
			scale 200 width
			%% @note Above the empty description
			hide empty description
			%%{init: {"theme": "dark"}}%%
			state A {
			  %% @leftout The price
			  %% @title The loan
			  B
			}
			%% @subtitle Below the states
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=The handbook 4:4|note=Above the direction 6:4|note=Above the accessibility title 8:4|note=Above the description 10:4|note=Above a style's definition 15:4|note=Above the scale 17:4|note=Above the empty description 19:4|leftout=The price 23:6|title=The loan 24:6|subtitle=Below the states 27:4");
		All(document.Statements).SelectMany(s => s.Annotations).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("%% @noet Less", "3:4: warning: A state diagram has no word '@noet'. Did you mean '@note'? " + Words)]
	[Row("%% @owner Ada", "3:4: warning: A state diagram has no word '@owner'. " + Words)]
	[Row("%% @note", "3:4: warning: '@note' takes a text, and none is given.")]
	public void AProblemIsAWarningAndTheDiagramDrawsTheSame(string comment, string warning)
	{
		const string Before = "stateDiagram-v2\nA --> B\n";
		const string After = "B --> C\n";

		var (document, warnings) = Parse(Before + comment + "\n" + After);

		warnings.Should().Equal([warning]);
		Mermaid.Default.RenderSvg(Before + comment + "\n" + After).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("stateDiagram-v2\nA\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("stateDiagram-v2\nstate S {\nA\n%% @note Late\n}\nB\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("stateDiagram-v2\n%% @note a %%{ }\nA\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedNoteIsAWarning(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		_ = Parse(Mermaid.Default.Write(document));
	}

	/// <summary>Comments between any lines of a state diagram change none of its statements.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"stateDiagram-v2", "direction LR", "accTitle: T", "accDescr {", "one", "}", "[*] --> A", "A : The first", "state G {", "direction TB", "B --> C : goes", "--", "D", "}",
			"state \"A name\" as E", "state F <<fork>>", "note left of A : Yes", "classDef old fill:#fff", "class A,B old", "style A fill:#f00", "G --> [*]",
		];
		string[] comments = ["%% @note Yes: 5", "  %% @note Less #1; or #quot;", "%%@note A --> B", "%% @title state S", "%% @note } %", "%% @note"];
		var plain = Statements(Parse(string.Join('\n', lines)).Document);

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
			Statements(Parse(source).Document).Should().Be(plain, source);
		});
	}

	[VerifyTest]
	[Row("Note", "less", "a word with a capital")]
	[Row("note", "", "an empty value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("title", "The loan", "a word of the whole diagram above a statement")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		StateDocument document = new() { Statements = { new StateDeclaration(new StateRef("A")) { Annotations = [new(word, value)] } } };
		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	public void RefusesANoteAboveASettingOfTheWholeDiagram()
	{
		MermaidAnnotation[] note = [new("note", "Less")];
		StateStatement[] settings =
		[
			new StateDirection("LR") { Annotations = note },
			new StateClassDefinition("old", "fill:#f9f") { Annotations = note },
			new StateScale("200") { Annotations = note },
			new StateHideEmptyDescription { Annotations = note },
			new StateFloatingNote("Yes", "N") { Annotations = note },
		];
		foreach (var setting in settings)
		{
			Throws<ArgumentException>(() => Mermaid.Default.Write(new StateDocument { Statements = { setting } })).Message.Should().Contain("DiagramAnnotations");
		}

		var inside = new StateDocument { Statements = { new StateBlock("G") { Statements = [new StateDirection("LR") { Annotations = note }] } } };
		Mermaid.Default.Write(inside).Should().Contain("    %% @note Less\n    direction LR\n");
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("stateDiagram-v2\n%% @noet Less\nA\nstate B {\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	private static IEnumerable<StateStatement> All(List<StateStatement> statements) =>
		statements.SelectMany(s => s is StateBlock { Statements: { } inner } ? [s, .. All(inner)] : new[] { s });

	/// <summary>The document as a write gives it without its annotations.</summary>
	private static string Statements(StateDocument document)
	{
		document.DiagramAnnotations = [];
		foreach (var statement in All(document.Statements))
		{
			statement.Annotations = [];
		}

		return Mermaid.Default.Write(document);
	}

	private static (StateDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((StateDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations, bool places = true) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value}{(places ? $" {a.Line}:{a.Column}" : "")}"));
}
