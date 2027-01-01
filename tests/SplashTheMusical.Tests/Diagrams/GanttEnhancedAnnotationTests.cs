using CsCheck;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The annotations of a gantt chart in the enhanced layout. Every chart is drawn in both outputs, and
/// <see cref="GanttPicture.Problems"/> finds no fault in either.
/// </summary>
public class GanttEnhancedAnnotationTests
{
	private const string Dated = "gantt\n    dateFormat YYYY-MM-DD\n";

	private static readonly DateTimeOffset Outside = new(2030, 6, 1, 0, 0, 0, TimeSpan.Zero);

	// The look is locked, because a generated chart may name another one.
	private static readonly Mermaid Host = new(
		new MermaidOptions { Look = EnhancedGanttLook.Instance.Name, LockLook = true },
		looks: [EnhancedGanttLook.Instance, .. StmLook.All.Select(l => new EnhancedGanttLook("enhanced-" + l.Name, l))]);

	private static GanttPicture Draw(string source, string? look = null)
	{
		GanttPicture? picture = null;
		foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
		{
			picture = new GanttPicture(Host.RenderSvg(source, new RenderOptions { Now = Outside, Look = look, Output = output }));
			var problems = picture.Problems();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		return picture!;
	}

	private static List<string> Legend(GanttPicture picture) => picture.Words("stm-frame-legend");

	private static List<string> Values(GanttPicture picture) => picture.Words("stm-gantt-values");

	[VerifyTest]
	public void ATaskOf16DaysPlannedFor10SaysThatItIs6DaysOverPlan()
	{
		var picture = Draw(Dated + "    %% @planned 10d\n    Card payments :pay, 2027-01-18, 16d\n");

		Values(picture).Should().Equal(["6 days over plan"]);
		var (bar, plan) = (picture.Bar("pay"), picture.Plans.Single());
		(plan.Right - plan.Left).Should().BeInRange((bar.Right - bar.Left) * 0.61, (bar.Right - bar.Left) * 0.64);
		plan.Top.Should().BeLessThan(bar.Top);
		plan.Bottom.Should().BeGreaterThan(bar.Bottom);
		Legend(picture).Should().Equal(["Planned"]);
	}

	[VerifyTest]
	[Row("", "10d", "16d", "6 days over plan")]
	[Row("excludes weekends", "10d", "16d", "6 days over plan")]
	[Row("excludes weekends", "3w", "5d", "16 days under plan")]
	[Row("", "16d", "16d", "as planned")]
	[Row("", "15d", "16d", "1 day over plan")]
	[Row("", "36h", "2d", "12 hours over plan")]
	[Row("", "20h", "2d", "1 day 4 hours over plan")]
	[Row("", "2027-01-20", "4d", "2 days after plan")]
	[Row("", "2027-01-25", "4d", "3 days before plan")]
	[Row("", "2027-01-10", "4d", "12 days after plan")]
	[Row("excludes weekends", "2027-01-23", "5d", "as planned")]
	[Row("inclusiveEndDates", "2027-01-20", "2027-01-20", "as planned")]
	public void TheDifferenceToThePlanLeavesOutTheExcludedDays(string setting, string plan, string length, string expected)
	{
		var picture = Draw($"{Dated}    {setting}\n    %% @planned {plan}\n    Task :a, 2027-01-18, {length}\n");

		Values(picture).Should().Equal([expected]);
		picture.Plans.Should().HaveCount(1);
	}

	[VerifyTest]
	[Row("HH:mm", "09:00", "40m", "30m", "10 minutes over plan")]
	[Row("HH:mm", "09:00", "40m", "10:00", "20 minutes before plan")]
	[Row("DD/MM/YYYY", "04/01/2027", "4d", "06/01/2027", "2 days after plan")]
	[Row("YYYY-MM-DD HH:mm:ss", "2027-01-04 09:00:00", "90s", "1m", "30 seconds over plan")]
	[Row("x", "1000", "1250ms", "1000ms", "250 milliseconds over plan")]
	public void APlanIsReadInTheChartsDateFormat(string format, string start, string length, string plan, string expected) =>
		Values(Draw($"gantt\n    dateFormat {format}\n    %% @planned {plan}\n    Task :a, {start}, {length}\n")).Should().Equal([expected]);

	[VerifyTest]
	[Row("2027-02-10", "Feb 18, 8 days after plan")]
	[Row("2027-02-25", "Feb 18, 7 days before plan")]
	[Row("2027-02-18", "Feb 18, as planned")]
	public void AMilestoneHasItsPlannedPlace(string plan, string expected)
	{
		var picture = Draw($"{Dated}    Work :a, 2027-01-18, 2027-02-18\n    %% @planned {plan}\n    Open :milestone, m, after a, 0d\n");

		picture.Words("stm-gantt-date").Should().Equal([expected]);
		var (diamond, planned) = (picture.Bar("m"), picture.Plans.Single());
		planned.Middle.CompareTo(diamond.Middle).Should().Be(string.CompareOrdinal(plan, "2027-02-18") switch { < 0 => -1, > 0 => 1, _ => 0 });

		// The date is the milestone's, so it does not stand behind the plan's diamond.
		var date = picture.Texts.Single(t => t.Name == "stm-gantt-date");
		(date.Left < planned.Right || planned.Right < diamond.Left || planned.Middle == diamond.Middle).Should().BeTrue(date.ToString());
	}

	[VerifyTest]
	public void TheOwnersStandInAColumnBetweenTheNamesAndTheBars()
	{
		var picture = Draw(Dated + "    %% @owner Ada\n    Pages :a, 2027-01-04, 3d\n    Orders and their returns :b, after a, 3d\n    %% @owner The building company of the harbour\n    Roof :c, after b, 3d\n");

		picture.Words("stm-gantt-owner").Should().Equal(["Ada", "The building company|of the harbour"]);
		picture.Words("stm-gantt-head").Should().Contain("Owner");
		foreach (var owner in picture.Texts.Where(t => t.Name == "stm-gantt-owner"))
		{
			owner.Left.Should().BeGreaterThan(picture.Name("b").Right);
			owner.Right.Should().BeLessThan(picture.Bar("a").Left);
		}

		Draw(Dated + "    Pages :a, 2027-01-04, 3d\n").Words("stm-gantt-head").Should().NotContain("Owner");
	}

	[VerifyTest]
	[Row("45%", 0.45)]
	[Row("12.5%", 0.125)]
	[Row("100%", 1)]
	[Row("0%", 0)]
	public void TheProgressIsTheFilledPartOfTheBar(string progress, double part)
	{
		var picture = Draw($"{Dated}    %% @progress {progress}\n    Task :a, 2027-01-04, 10d\n");

		Values(picture).Should().Equal([progress]);
		var bar = picture.Bar("a");
		if (part == 0)
		{
			picture.Progress.Should().BeEmpty();
			Legend(picture).Should().BeEmpty();
			return;
		}

		var done = picture.Progress.Single();
		((done.Right - done.Left) / (bar.Right - bar.Left)).Should().BeInRange(part - 0.01, part + 0.01);
		Legend(picture).Should().Equal(["Progress"]);
	}

	[VerifyTest]
	public void TheFilledPartStandsOutFromTheRestAndTheBackgroundInEveryLook()
	{
		var tags = new[] { "", "active, ", "done, ", "crit, ", "crit, active, " };
		var source = Dated + string.Concat(tags.Select((t, i) => $"    %% @progress 50%\n    Task {i} :{t}t{i}, 2027-01-04, 9d\n"));
		foreach (var (look, prefix) in StmLook.All.Select(l => ("enhanced-" + l.Name, "")).Append((EnhancedGanttLook.Instance.Name, "---\nconfig:\n  theme: dark\n---\n")).Append((EnhancedGanttLook.Instance.Name, "")))
		{
			var picture = Draw(prefix + source, look);
			SchemeColor Color(string type, int i) =>
				SchemeColor.FromKhroma((string)picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == type).ElementAt(i).Attribute("fill")!);
			var background = SchemeColor.FromKhroma(prefix.Length > 0 ? "#333" : Background(look));
			for (var i = 0; i < tags.Length; i++)
			{
				var (done, left) = (Color("stm-gantt-progress", i), Color("stm-gantt-bar", i));
				SchemeColor.Contrast(done, background).Should().BeGreaterThan(SchemeColor.Contrast(left, background), $"{look} {tags[i]}{done.Hex} on {left.Hex}");
				SchemeColor.Contrast(done, left).Should().BeGreaterThan(1.5, $"{look} {tags[i]}{done.Hex} on {left.Hex}");
			}
		}
	}

	private static string Background(string look)
	{
		// The plate under a text is the background, and the grid goes through the percentage of one of these charts.
		var svg = Host.RenderSvg(Dated + "    Task :milestone, a, 2027-01-04, 0d\n    Other :b, 2027-01-01, 30d\n", new RenderOptions { Now = Outside, Look = look });
		return (string)new GanttPicture(svg).Root.Descendants().First(e => (string?)e.Attribute("class") == "stm-gantt-plate").Attribute("fill")!;
	}

	[VerifyTest]
	public void AWaitIsAHatchedBarWithWhatItWaitsFor()
	{
		static int Hatches(GanttPicture picture) => picture.Root.Descendants().Count(e => (string?)e.Attribute("class") == "stm-tone-hatch");
		var picture = Draw(Dated + "    %% @wait The bank tests our messages.\n    Approval :bank, 2027-01-04, 5d\n    Work :a, after bank, 20d\n");

		// One in the legend and one in the bar.
		Hatches(picture).Should().Be(2);
		picture.Words("stm-gantt-note").Should().Equal(["The bank tests our messages."]);
		Legend(picture).Should().Equal(["Task", "Waiting", "Starts after"]);

		// A milestone has no length to hatch.
		var milestone = Draw(Dated + "    %% @wait The bank\n    Approval :milestone, bank, 2027-01-04, 0d\n");
		Hatches(milestone).Should().Be(0);
		milestone.Words("stm-gantt-note").Should().Equal(["The bank"]);
		Legend(milestone).Should().Equal(["Milestone"]);
	}

	[VerifyTest]
	public void ANoteStandsBesideItsBarThenUnderItThenAsANumber()
	{
		const string Long = "The floor has to dry before the boards are laid, which the weather decides and nobody in the team can speed up, so the days here are a guess that moves again when the rain goes on for longer than it did last year.";
		var picture = Draw(Dated + $"    %% @note It is small.\n    %% @note Second: It has a line of its own.\n    %% @note Third: {Long}\n    Task :a, 2027-01-04, 5d\n    Long :b, 2027-01-04, 30d\n");

		var bar = picture.Bar("a");
		var notes = picture.Texts.Where(t => t.Name == "stm-gantt-note").ToList();
		notes.Select(n => n.Lines[0]).Should().Equal(["It is small.", "Second: It has a line of its own."]);
		notes[0].Left.Should().BeGreaterThan(bar.Right);
		notes[0].Top.Should().BeLessThan(bar.Bottom);
		notes[1].Top.Should().BeGreaterThan(bar.Bottom);
		notes[1].Bottom.Should().BeLessThan(picture.Bar("b").Top);

		// The number in the picture and the one before its text.
		picture.Numbers.Should().Equal([1, 1]);
		picture.Words("stm-frame-note-heading").Should().Equal(["Third"]);
		string.Join(' ', picture.Words("stm-frame-note")).Should().Be(Long);
	}

	[VerifyTest]
	public void TheNumbersFollowTheReadingOrder()
	{
		const string Note = "A sentence that is far too long for a place in the chart, because it goes on and on about things that nobody needs to know while they look at the picture, and then it says all of them again.";
		var picture = Draw(Dated + $"""
			    %% @note S1 {Note}
			    section One
			    %% @note T1 {Note}
			    First :a, 2027-01-04, 5d
			    %% @note V {Note}
			    Freeze :vert, v, 2027-01-08, 0d
			    %% @note S2
			    %% @note S3
			    section Two
			    %% @note T2 {Note}
			    Second :b, after a, 5d
			    %% @note C {Note}
			    click b href "https://example.com"
			""");

		picture.Numbers.Should().Equal([1, 2, 3, 4, 5, 6, 7, 1, 2, 3, 4, 5, 6, 7]);
		string[] names = ["V", "S1", "T1", "S2", "S3", "T2", "C"];
		picture.Words("stm-frame-note").Select(t => t.Split(' ')[0]).Where(names.Contains).Should().Equal(names);
	}

	[VerifyTest]
	public void ANoteOfNoDrawnStatementStandsUnderThePicture()
	{
		var picture = Draw(Dated + "    %% @note Empty: No task is in it.\n    section Later\n    section Now\n    Task :a, 2027-01-04, 5d\n    %% @note Nobody\n    click b href \"https://example.com\"\n    %% @note The end\n    section Last\n");

		picture.Words("stm-frame-note-heading").Should().Equal(["Empty"]);
		picture.Words("stm-frame-note").Should().Equal(["No task is in it.", "Nobody", "The end"]);
		picture.Numbers.Should().BeEmpty();
	}

	[VerifyTest]
	public void ASectionsNoteStandsInTheSectionsRow()
	{
		var picture = Draw(Dated + "    %% @note Two people.\n    section Build\n    Task :a, 2027-01-04, 5d\n    %% @note One<br/>Two\n    section Open\n    Other :b, 2027-01-04, 5d\n");

		var note = picture.Texts.Single(t => t.Name == "stm-gantt-note");
		note.Lines.Should().Equal(["Two people."]);
		note.Bottom.Should().BeLessThan(picture.Bar("a").Top);

		// A note of two lines has no room in the row.
		picture.Numbers.Should().Equal([1, 1]);
	}

	[VerifyTest]
	public void TheDayOfTheStateTakesThePlaceOfToday()
	{
		const string Body = "    Task :a, 2027-01-04, 10d\n";
		var picture = Draw("%% @asof 2027-01-08\n" + Dated + Body);
		picture.Words("stm-gantt-marker").Should().Equal(["As of Jan 8"]);
		picture.Markers.Should().HaveCount(1);

		// mermaid.js's own line is often off in a chart of the past, and the day is given by the author.
		Draw("%% @asof 2027-01-08\n" + Dated + "    todayMarker off\n" + Body).Words("stm-gantt-marker").Should().Equal(["As of Jan 8"]);

		// A day outside the tasks makes the clock longer.
		var later = Draw("%% @asof 2027-01-24\n" + Dated + Body);
		later.Words("stm-gantt-marker").Should().Equal(["As of Jan 24"]);
		later.Markers[0].Left.Should().BeGreaterThan(later.Bar("a").Right);
	}

	[VerifyTest]
	public void TheFrameHoldsTheWordsOfTheWholeChart()
	{
		var picture = Draw("""
			%% @title The title of this picture
			%% @subtitle What to see
			%% @source The plan
			%% @source The calendar
			%% @leftout The costs
			%% @note Lengths: In days.
			%% @note It starts at 10:30
			gantt
			    title Mermaid's own title
			    dateFormat YYYY-MM-DD
			    Task :a, 2027-01-04, 10d
			""");

		picture.Texts.Where(t => t.Name.StartsWith("stm-frame", StringComparison.Ordinal)).Select(t => $"{t.Name["stm-frame-".Length..]}: {t.Lines[0]}").Should().Equal(
			["title: The title of this picture", "subtitle: What to see", "note-heading: Lengths", "note: In days.", "note: It starts at 10:30", "source: Source: The plan; The calendar", "left-out: Left out: The costs"]);
		Draw("gantt\n    title Mermaid's own title\n").Words("stm-frame-title").Should().Equal(["Mermaid's own title"]);
	}

	[VerifyTest]
	public void TheLegendNamesOnlyWhatTheChartUses()
	{
		const string Tasks = "    Task :a, 2027-01-04, 5d\n    Other :b, 2027-01-04, 9d\n";
		Legend(Draw(Dated + "    %% @owner Ada\n    %% @note Small\n" + Tasks)).Should().BeEmpty();
		Legend(Draw(Dated + "    %% @progress 5% @planned 4d\n" + Tasks)).Should().Equal(["Progress", "Planned"]);
		Legend(Draw(Dated + "    %% @progress 5% @planned 4d\n    Done :done, a, 2027-01-04, 5d\n")).Should().Equal(["Done", "Progress", "Planned"]);

		// A refused value draws nothing, so the legend has no entry for it.
		Legend(Draw(Dated + "    %% @progress half @planned soon\n" + Tasks)).Should().BeEmpty();
	}

	[VerifyTest]
	public void ACompactChartWritesTheDetailsBesideTheBarAndNumbersItsNotes()
	{
		var picture = Draw("---\ndisplayMode: compact\n---\n" + Dated + """
			    section One
			    %% @owner Ada @progress 50% @planned 2d
			    %% @note It rained.
			    Dig :crit, a, 2027-01-04, 9d
			    Plant :b, after a, 9d
			    %% @owner Raj @planned 2027-01-20
			    Open :milestone, m, after b, 0d
			""");

		Values(picture).Should().Equal(["Ada, 50%, 7 days over plan"]);
		picture.Words("stm-gantt-date").Should().Equal(["Raj, Jan 22, 2 days after plan"]);
		picture.Words("stm-gantt-owner").Should().BeEmpty();
		picture.Numbers.Should().Equal([1, 1]);

		// The name leaves the bar to its progress.
		picture.Name("a").Left.Should().BeGreaterThan(picture.Bar("a").Right);
		picture.Name("b").Left.Should().BeLessThan(picture.Bar("b").Right);
	}

	[VerifyTest]
	public void AnAnnotationWithAWarningDrawsNothing()
	{
		const string Plain = Dated + "    Task :a, 2027-01-04, 5d\n    Line :vert, v, 2027-01-06, 0d\n    Day :milestone, m, 2027-01-08, 0d\n";
		var options = new RenderOptions { Now = Outside };
		var plain = Host.RenderSvg(Plain, options);

		Host.RenderSvg(Plain.Replace("    Line", "    %% @owner Ada @progress 5%\n    Line", StringComparison.Ordinal), options).Should().Be(plain);
		Host.RenderSvg(Plain.Replace("    Day", "    %% @planned 3d\n    Day", StringComparison.Ordinal), options).Should().Be(plain);
		Host.RenderSvg(Plain.Replace("    Task", "    %% @ownr Ada\n    Task", StringComparison.Ordinal), options).Should().Be(plain);
		Host.RenderSvg("%% @asof soon\n" + Plain, options).Should().Be(plain);
	}

	[VerifyTest]
	public void AnAnnotationThatNoParseCheckedDoesNotStopTheDrawing()
	{
		var document = (GanttDocument)Host.Parse(Dated + "    Task :a, 2027-01-04, 5d\n");
		document.Statements[0].Annotations = [new("progress", "half"), new("planned", "soon"), new("owner"), new("note"), new("other", "x")];
		document.DiagramAnnotations = [new("asof", "soon"), new("subtitle")];

		var picture = new GanttPicture(Host.RenderSvg(document, new RenderOptions { Now = Outside }));
		picture.Texts.Where(t => t.Name.StartsWith("stm-frame", StringComparison.Ordinal) || t.Name is "stm-gantt-values" or "stm-gantt-note").Should().BeEmpty();
	}

	[VerifyTest]
	[AllowNoChecks]
	public void EveryGeneratedChartDraws() =>
		GanttGenerator.Document.Sample(document =>
		{
			foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
			{
				_ = new GanttPicture(Host.RenderSvg(document, new RenderOptions { Now = Outside, Output = output }));
			}
		}, iter: 300);
}
