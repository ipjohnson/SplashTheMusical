using CsCheck;
using SplashTheMusical.Diagrams.Requirement;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The notes of <c>docs/enhanced-diagrams.md</c> in a requirement diagram: where each goes, its warnings and the write.</summary>
public class RequirementAnnotationTests
{
	private const string Words = "Its words are @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with a note above each kind of statement.</summary>
	private const string Greenhouse = """
		%% @subtitle What keeps the beds wet
		%% @note Two houses: one of them is old
		requirementDiagram
		  %% @note Set by the gardener
		  requirement water {
		    id: 1
		    text: the beds stay wet
		    risk: high
		    verifymethod: test
		  }
		  %% @note Ask @ada for #35; 100%% of it
		  %% @note In direction TB; it opens at night
		  element valve {
		    type: part
		  }
		  %% @note One in nine fails
		  valve - satisfies -> water
		  %% @note Above a style
		  style water fill:#f9f
		  %% @note Above a class
		  class valve,water old

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachNoteIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Greenhouse.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be("subtitle=What keeps the beds wet 1:4|note=Two houses: one of them is old 2:4");
		document.Statements.Select(s => $"{s.GetType().Name} {Text(s.Annotations)}").Should().Equal(
			["RequirementDefinition note=Set by the gardener 4:6",
			"RequirementElement note=Ask @ada for #35; 100%% of it 11:6|note=In direction TB; it opens at night 12:6",
			"RequirementRelationship note=One in nine fails 16:6",
			"RequirementStyle note=Above a style 18:6",
			"RequirementClassAssignment note=Above a class 20:6"]);
		Mermaid.Default.Write(document).Should().Be(Greenhouse);
	}

	/// <summary>A field draws no part that a number can stand at, so a note above one is about its requirement.</summary>
	[VerifyTest]
	public void ANoteAboveAFieldIsAboutTheRequirementOrTheElement()
	{
		var (document, warnings) = Parse("requirementDiagram\n%% @note First\nrequirement water {\n%% @note Second\nid: 1\n%% @note Third\ntext: wet\n}\nelement valve {\n%% @note Fourth\ntype: part\n}\n");

		warnings.Should().BeEmpty();
		document.Statements.Select(s => Text(s.Annotations, places: false)).Should().Equal(["note=First|note=Second|note=Third", "note=Fourth"]);
		var written = Mermaid.Default.Write(document);
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("%% @note x\n\n%% plain\nelement a {\n}", "note=x")]
	[Row("%%@note x  \n%%\nelement a {\n}", "note=x")]
	[Row("%%{init: {}}%% %% @note x\nelement a {\n}", "note=x")]
	[Row("element a {\n}\n%% @note x\na:::old", "/note=x")]
	[Row("element a {\n}\nelement b {\n}\n%% @note x\na <- copies - b", "//note=x")]
	public void ANoteStandsAboveTheNextStatement(string statements, string expected)
	{
		var (document, warnings) = Parse("requirementDiagram\n" + statements + "\n");

		warnings.Should().BeEmpty();
		string.Join('/', document.Statements.Select(s => Text(s.Annotations, places: false))).Should().Be(expected);
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			%% @source The handbook
			requirementDiagram
			%% @note Above the direction
			direction LR
			%% @note Above the accessibility title
			accTitle: The beds
			%% @note Above the description
			accDescr {
			  two
			  lines
			}
			%% @note Above a style's definition
			classDef old fill:#f9f
			element valve {
			  %% @leftout The price
			  %% @title The beds
			  type: part
			}
			%% @subtitle Below the boxes
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=The handbook 1:4|note=Above the direction 3:4|note=Above the accessibility title 5:4|note=Above the description 7:4|note=Above a style's definition 12:4|leftout=The price 15:6|title=The beds 16:6|subtitle=Below the boxes 19:4");
		document.Statements.SelectMany(s => s.Annotations).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("%% @noet Less", "4:4: warning: A requirement diagram has no word '@noet'. Did you mean '@note'? " + Words)]
	[Row("%% @owner Ada", "4:4: warning: A requirement diagram has no word '@owner'. " + Words)]
	[Row("%% @note", "4:4: warning: '@note' takes a text, and none is given.")]
	public void AProblemIsAWarningAndTheDiagramDrawsTheSame(string comment, string warning)
	{
		const string Before = "requirementDiagram\nelement a {\n}\n";
		const string After = "element b {\n}\n";

		var (document, warnings) = Parse(Before + comment + "\n" + After);

		warnings.Should().Equal([warning]);
		Mermaid.Default.RenderSvg(Before + comment + "\n" + After).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("requirementDiagram\nelement a {\n}\n%% @note Late\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("requirementDiagram\nelement a {\ntype: part\n%% @note Late\n}\nelement b {\n}\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("requirementDiagram\n%% @note a %%{ }\nelement a {\n}\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedNoteIsAWarning(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		_ = Parse(Mermaid.Default.Write(document));
	}

	/// <summary>Comments between any lines of a requirement diagram change none of its statements.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"requirementDiagram", "direction LR", "accTitle: T", "accDescr {", "one", "}", "requirement a {", "id: 1", "text: \"two words\"", "}", "element b:::old {", "type: part", "docref: page 2", "}",
			"b - satisfies -> a", "a <- traces - b", "style a fill:#fff", "classDef old fill:#f00", "class a,b old",
		];
		string[] comments = ["%% @note Yes: 5", "  %% @note Less #1; or #quot;", "%%@note element d {", "%% @title direction TB", "%% @note } %", "%% @note"];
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
	[Row("title", "The beds", "a word of the whole diagram above a statement")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		RequirementDocument document = new() { Statements = { new RequirementElement("a") { Annotations = [new(word, value)] } } };
		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	public void RefusesANoteAboveASettingOfTheWholeDiagram()
	{
		MermaidAnnotation[] note = [new("note", "Less")];
		RequirementStatement[] settings = [new RequirementDirection("LR") { Annotations = note }, new RequirementClassDefinition(["old"], ["fill:#f9f"]) { Annotations = note }];
		foreach (var setting in settings)
		{
			Throws<ArgumentException>(() => Mermaid.Default.Write(new RequirementDocument { Statements = { setting } })).Message.Should().Contain("DiagramAnnotations");
		}
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("requirementDiagram\n%% @noet Less\nelement a {\n}\nelement b {\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	/// <summary>The document as a write gives it without its annotations.</summary>
	private static string Statements(RequirementDocument document)
	{
		document.DiagramAnnotations = [];
		document.Statements.ForEach(s => s.Annotations = []);
		return Mermaid.Default.Write(document);
	}

	private static (RequirementDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((RequirementDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations, bool places = true) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value}{(places ? $" {a.Line}:{a.Column}" : "")}"));
}
