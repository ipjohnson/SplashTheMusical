using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Tests.Diagrams;

public class JourneyParserTests
{
	[VerifyTest]
	public void ReadsTheTitleSectionsAndTasks()
	{
		var document = Parse("""
			journey
			    title My working day
			    section Go to work
			      Make tea: 5: Me
			      Do work: 1: Me, Cat
			    section Go home
			      Sit down: 5: Me
			""");

		(document.DiagramType, document.DiagramTitle).Should().Be(("journey", "My working day"));
		document.Statements.Select(Line).Should().Equal(
			["section Go to work",
			"task Make tea|5|Me",
			"task Do work|1|Me,Cat",
			"section Go home",
			"task Sit down|5|Me"]);
	}

	[VerifyTest]
	public void SplitsTheDataAsAddTaskDoes()
	{
		var document = Parse("journey\nb: 5:\nc: 3:Bob , Charlie\nd: 5: Me: extra\ne : 2rem\nf: : x\ng:  4 \n");

		document.Statements.Select(Line).Should().Equal(
			["task b|5|",
			"task c|3|Bob,Charlie",
			"task d|5|Me",
			"task e |2rem",
			"task f||x",
			"task g|4"]);
		((JourneyTask)document.Statements[0]).People.Should().Equal([""]);
		((JourneyTask)document.Statements[5]).People.Should().BeEmpty();
	}

	[VerifyTest]
	public void KeepsTheTextAfterTheKeywordAndOneCharacter()
	{
		var document = Parse("journey\ntitle  Web\nsection\nGo\nsection  Two \ntitle\nLast\n");

		document.DiagramTitle.Should().Be("Last");
		document.Statements.Select(Line).Should().Equal(["section Go", "section  Two "]);
	}

	[VerifyTest]
	public void ReadsKeywordsInAnyCaseAndSkipsComments()
	{
		var document = Parse("JOURNEY\n%% a comment\nTITLE T\nSection S\nx%% the rest of a line that starts with one character\n%x a comment too\na: 1 # a comment\n");

		document.DiagramTitle.Should().Be("T");
		document.Statements.Select(Line).Should().Equal(["section S", "task a|1"]);
	}

	[VerifyTest]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("journey\naccTitle:  The title \naccDescr {\n  line one\n  line two\n}section S\n");

		document.AccessibilityTitle.Should().Be("The title");
		document.AccessibilityDescription.Should().Be("line one\n  line two");
		document.Statements.Select(Line).Should().Equal(["section S"]);
	}

	[VerifyTest]
	public void KeepsEntityCodesAsWritten()
	{
		var document = Parse("journey\ntitle A #quot;B#quot;\nsection #35; and #quot;\nTask #9829;: 5: #amp;, b\n");

		document.DiagramTitle.Should().Be("A #quot;B#quot;");
		document.Statements.Select(Line).Should().Equal(["section #35; and #quot;", "task Task #9829;|5|#amp;,b"]);
	}

	[VerifyTest]
	public void NeedsNoLineBreakBetweenStatements()
	{
		var document = Parse("journey title T\n");

		document.DiagramTitle.Should().Be("T");
	}

	[VerifyTest]
	public void ReadsJourneyAsAWordOnly()
	{
		var document = Parse("journey-x: 1\n");

		document.Statements.Select(Line).Should().Equal(["task -x|1"]);
	}

	[VerifyTest]
	[Row("journey\na\n", "a name without data")]
	[Row("journey\na:\n", "a colon without data")]
	[Row("journey\na: 1; b: 2\n", "a semicolon")]
	[Row("journeys\n", "a longer word than journey")]
	[Row("journey_x: 1\n", "journey with a word character after it")]
	[Row("journey\nsection\n", "a section without a name")]
	[Row("journey\ntitle \n", "a title without text")]
	[Row("journey\nsection a: 1\n", "data after a section")]
	[Row("journey section S a: 1\n", "a section that runs to the data")]
	[Row("journey\naccDescr {\n x\n", "a description without its brace")]
	[Row("title T\n", "no journey keyword")]
	public void RefusesWhatMermaidRefuses(string source, string reason)
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var document = JourneyParser.Parse(source, new DiagramParseContext("journey", 0, ResourceLimits.Default, diagnostics));

		document.Should().BeNull(reason);
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().ContainSingle();
	}

	[VerifyTest]
	public void AcceptsAnEmptyJourney() => Parse("journey").Statements.Should().BeEmpty();

	[VerifyTest]
	public void GivesTheFrontMatterTitleASeparatePlace()
	{
		var document = (JourneyDocument)Mermaid.Default.Parse("---\ntitle: Front\n---\njourney\nsection S\n");

		(document.Title, document.DiagramTitle).Should().Be(("Front", null));
	}

	private static JourneyDocument Parse(string source)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var document = JourneyParser.Parse(source, new DiagramParseContext("journey", 0, ResourceLimits.Default, diagnostics));
		diagnostics.Should().BeEmpty();
		return document!;
	}

	private static string Line(JourneyStatement statement) => statement switch
	{
		JourneySection section => $"section {section.Name}",
		JourneyTask { People.Count: 0 } task => $"task {task.Name}|{task.Score}",
		JourneyTask task => $"task {task.Name}|{task.Score}|{string.Join(',', task.People)}",
		_ => "other",
	};
}
