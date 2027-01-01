using CsCheck;
using SplashTheMusical.Diagrams.Gantt;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on a gantt chart: where each goes, its warnings and the write.</summary>
public class GanttAnnotationTests
{
	private const string Words = "Its words are @owner, @progress, @planned, @wait, @asof, @title, @subtitle, @source, @leftout, @look and @note.";

	[VerifyTest]
	public void AnAnnotationReachesTheStatementUnderIt()
	{
		var (document, warnings) = Parse("""
			gantt
			    dateFormat YYYY-MM-DD
			    %% @note Two people.
			    section Build
			    %% @owner Mei @progress 10% @planned 10d
			    %% a plain comment

			    %% @note Ask @ada first
			    Card payments :active, pay, 2027-01-18, 16d
			    Approval :after pay, 5d
			    %% @note The bank's page
			    click pay href "https://example.com"
			""");

		warnings.Should().BeEmpty();
		document.DiagramAnnotations.Should().BeEmpty();
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(
			["note=Two people. 3:8",
			"owner=Mei 5:8|progress=10% 5:19|planned=10d 5:33|note=Ask @ada first 8:8",
			"",
			"note=The bank's page 11:8"]);
	}

	[VerifyTest]
	public void TheWholeChartsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @owner in the front matter"
			---
			%% @subtitle The opening moves.
			%%{init: {"theme": "dark"}}%%
			%% @note All dates are working days.
			gantt
			    %% @note A note above a setting
			    dateFormat YYYY-MM-DD
			    %% @asof 2027-01-27
			    Pages :2027-01-04, 8d
			    %% @source The team's plan
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"subtitle=The opening moves. 4:4|note=All dates are working days. 6:4|note=A note above a setting 8:8|asof=2027-01-27 10:8|source=The team's plan 12:8");
		document.Statements.Should().ContainSingle();
		document.Statements[0].Annotations.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void LinesAreCountedPastBlankLinesDirectivesAndDescriptions(string newLine)
	{
		var source = string.Join(
			newLine,
			"  gantt",
			"",
			"accDescr {",
			"  two",
			"",
			"  lines",
			"}",
			"%%{init: {",
			"  \"theme\": \"dark\" } }%% %% @owner Ada",
			"A :2027-01-04, 1d",
			"%%",
			"%%{init: {}}%% B :1d",
			"%%@owner Mei",
			"C :1d");

		var (document, warnings) = Parse(source);

		warnings.Should().BeEmpty();
		document.Statements.Select(s => $"{((GanttTask)s).Name}{Text(s.Annotations)}").Should().Equal(["A owner=Ada 9:28", "B ", "C owner=Mei 13:3"]);
	}

	[VerifyTest]
	public void TheFirstOfTwoStatementsOnALineTakesTheAnnotation()
	{
		var (document, _) = Parse("gantt\n%% @note First\na :x, 2024-01-01, 1d;b :2d\n");

		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["note=First 2:4", ""]);
	}

	[VerifyTest]
	[Row("%% @ownr Ada", "3:4: warning: A gantt chart has no word '@ownr'. Did you mean '@owner'? " + Words)]
	[Row("%% @lanes UA SP", "3:4: warning: A gantt chart has no word '@lanes'. " + Words)]
	[Row("%% @progress half", "3:14: warning: '@progress' takes a percentage from 0% to 100%, and 'half' is none.")]
	[Row("%% @progress 101%", "3:14: warning: '@progress' takes a percentage from 0% to 100%, and '101%' is none.")]
	[Row("%% @owner @progress 5%", "3:4: warning: '@owner' takes a name, and none is given.")]
	[Row("%% @note", "3:4: warning: '@note' takes a text, and none is given.")]
	[Row("%% @planned soon", "3:13: warning: '@planned' takes a duration such as 10d or a date in the chart's dateFormat, and 'soon' is none.")]
	[Row("%% @planned 2027-02-02", "3:13: warning: '@planned' takes a duration such as 10d or a date in the chart's dateFormat, and '2027-02-02' is none.")]
	[Row("%% @asof 2027-01-27", "3:10: warning: '@asof' takes a date in the chart's dateFormat, and '2027-01-27' is none.")]
	[Row("%% @owner Ada\n%% @owner Mei", "3:4: warning: '@owner' is given again on line 4, and the last one counts.")]
	public void AProblemIsAWarningAndTheChartDraws(string comment, string warning)
	{
		var source = $"gantt\nsection S\n{comment}\nPages :04/01/2027, 8d\ndateFormat DD/MM/YYYY\n";

		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		document.DiagramAnnotations.Concat(document.Statements[1].Annotations).Count(a => a.Ignored).Should().Be(1);
		var plain = $"gantt\nsection S\nPages :04/01/2027, 8d\ndateFormat DD/MM/YYYY\n";
		Mermaid.Default.RenderSvg(source).Should().Contain("stm-gantt-bar");
		var mermaid = new RenderOptions { Look = "mermaid" };
		Mermaid.Default.RenderSvg(source, mermaid).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
	}

	[VerifyTest]
	[Row("gantt\n%% @owner Ada\nsection S\n", "2:4: warning: '@owner' stands above a task, not above a section.")]
	[Row("gantt\n%% @wait The bank\ndateFormat YYYY\n", "2:4: warning: '@wait' stands above a task, not above a setting of the diagram.")]
	[Row("%% @progress 5%\ngantt\n", "1:4: warning: '@progress' stands above a task, not above the keyword line.")]
	[Row("gantt\na :2024-01-01, 1d\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("gantt\n%% @note a %%{ }\na :2024-01-01, 1d\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	[Row("gantt\na :vert, 2024-01-01, 1d\n%% @owner Ada\nb :vert, 2024-01-01, 1d\n", "3:4: warning: '@owner' stands above a task with a bar, not above a 'vert' task, which is a line.")]
	[Row("gantt\n%% @planned 3d\na :crit, milestone, 2024-01-01, 1d\n", "2:4: warning: '@planned' above a milestone takes a date in the chart's dateFormat, and '3d' is a duration.")]
	public void AMisplacedAnnotationIsAWarning(string source, string warning) => Parse(source).Warnings.Should().Equal([warning]);

	[VerifyTest]
	[Row("dateFormat DD/MM/YYYY", "02/02/2027")]
	[Row("dateFormat MM-DD", "02-29")]
	[Row("dateFormat HH:mm", "17:30")]
	[Row("dateFormat X", "1800000000")]
	[Row("title No format", "2027-02-02")]
	[Row("title A duration", "2.5w")]
	public void APlanIsADurationOrADateOfTheChart(string setting, string plan) =>
		Parse($"gantt\n%% @planned {plan}\na :1d\n{setting}\n").Warnings.Should().BeEmpty();

	[VerifyTest]
	[Row("%% @Owner Ada")]
	[Row("%% @owner: Ada")]
	[Row("%% @ada, please check")]
	[Row("%% by @owner Ada")]
	[Row("%%% @owner Ada")]
	public void AnotherFormIsAPlainComment(string comment)
	{
		var (document, warnings) = Parse($"gantt\n{comment}\na :2024-01-01, 1d\n%% @owner Mei\nb :1d\n");

		warnings.Should().BeEmpty();
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["", "owner=Mei 4:4"]);
	}

	[VerifyTest]
	public void AWriteKeepsEachAnnotationAboveItsStatement()
	{
		var (document, _) = Parse("""
			---
			title: Shop
			---
			gantt
			%% @source The plan
			%%   @asof   2027-01-27
			dateFormat YYYY-MM-DD
			%% @owner Mei
			%% @progress 10%   @planned 10d
			%% @note The bank changed its format.
			%% @wait The bank
			Pay :pay, 2027-01-18, 16d
			%% @ownr Ada
			section Open
			""");

		var written = Mermaid.Default.Write(document);

		written.Should().Be("""
			---
			title: Shop
			---
			%% @source The plan
			%% @asof 2027-01-27
			gantt
			  dateFormat YYYY-MM-DD
			  %% @owner Mei @progress 10% @planned 10d
			  %% @note The bank changed its format.
			  %% @wait The bank
			  Pay :pay, 2027-01-18, 16d
			  %% @ownr Ada
			  section Open

			""".Replace("\r", "", StringComparison.Ordinal));
		Mermaid.Default.Write(Mermaid.Default.Parse(written)).Should().Be(written);
	}

	[VerifyTest]
	[Row("Owner", "Ada", "a word with a capital")]
	[Row("owner", "", "an empty value")]
	[Row("owner", " Ada", "space before the value")]
	[Row("owner", "Ada @progress 10%", "a short value with another word in it")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("subtitle", "Text", "a word of the whole chart above a task")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		var document = new GanttDocument { Statements = [new GanttTask("a", "1d") { Annotations = [new(word, value)] }] };

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	public void AChartThatDoesNotParseStillReportsItsError()
	{
		Action parse = () => Mermaid.Default.Parse("gantt\n%% @ownr Ada\na :1d\nb :\n");

		parse.Should().Throw<MermaidParseException>();
		Mermaid.Default.TryParse("gantt\n%% @ownr Ada\na :1d\nb :\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLine()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", "%", " @owner Ada", "@note x", " ", "\n", "\r\n", "\r", "\na :1d", "\nsection S", "accDescr {", "}", "\u2028"];
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 24].Sample(
			parts =>
			{
				var source = "gantt\n%% @owner Mei\na :2024-01-01, 1d\n" + string.Concat(parts);
				if (Mermaid.Default.TryParse(source, out var document, out _))
				{
					var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
					foreach (var annotation in document!.DiagramAnnotations.Concat(((GanttDocument)document).Statements.SelectMany(s => s.Annotations)))
					{
						lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
					}
				}
			},
			iter: 20_000);
	}

	private static (GanttDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(string.Join('\n', diagnostics));
		}

		return ((GanttDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
