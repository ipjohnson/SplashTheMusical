using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a gantt chart without annotations. Every chart is drawn in both outputs, and
/// <see cref="GanttPicture.Problems"/> finds no fault in either. The corpus runs in the conformance project.
/// </summary>
public class GanttEnhancedTests
{
	private const string Plan = """
		gantt
		    title The new shop
		    dateFormat YYYY-MM-DD
		    excludes weekends
		    section Plan
		        Agree on the scope :done, scope, 2027-01-04, 3d
		        Draw the pages     :active, pages, after scope, 5d
		    section Build
		        Build the pages    :build, after pages, 8d
		        Take payments      :crit, pay, after pages, 10d
		    section Open
		        Opening            :milestone, open, after build pay, 0d
		""";

	/// <summary>A day outside every chart here, so no line for today is drawn.</summary>
	private static readonly DateTimeOffset Outside = Day(2030, 6, 1);

	private static readonly Mermaid Host = Mermaid.Default;

	private static DateTimeOffset Day(int year, int month, int day, int hour = 0) => new(year, month, day, hour, 0, 0, TimeSpan.Zero);

	/// <summary>Draws the chart in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	private static GanttPicture Draw(string source, DateTimeOffset? now = null, string? look = null)
	{
		var options = new RenderOptions { Now = now ?? Outside, Look = look };
		var picture = new GanttPicture(Host.RenderSvg(source, options));
		var attributes = new GanttPicture(Host.RenderSvg(source, options with { Output = SvgOutput.Attributes }));
		foreach (var drawn in new[] { picture, attributes })
		{
			var problems = drawn.Problems();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		attributes.Texts.Select(t => t.Name).Should().Equal(picture.Texts.Select(t => t.Name).ToList());
		attributes.Bars.Select(b => b.Id).Should().Equal(picture.Bars.Select(b => b.Id).ToList());
		return picture;
	}

	private static string Dated(string body, string config = "") => $"{config}gantt\n    dateFormat YYYY-MM-DD\n{body}";

	[VerifyTest]
	public void NamesStandInAColumnAtTheLeftOfEveryBar()
	{
		var picture = Draw(Plan);

		picture.Words("stm-gantt-section").Should().Equal(["Plan", "Build", "Open"]);
		picture.Words("stm-gantt-task").Should().Equal(["Agree on the scope", "Draw the pages", "Build the pages", "Take payments", "Opening"]);
		var left = picture.Bars.Min(b => b.Left);
		foreach (var name in picture.Texts.Where(t => t.Name is "stm-gantt-task" or "stm-gantt-section"))
		{
			name.Right.Should().BeLessThan(left, name.ToString());
		}

		foreach (var id in new[] { "scope", "pages", "build", "pay", "open" })
		{
			var (bar, name) = (picture.Bar(id), picture.Name(id));
			((bar.Top + bar.Bottom) / 2).Should().BeInRange(name.Top, name.Bottom, id);
		}
	}

	[VerifyTest]
	public void BarsStandOnOneClockUnderMonthsAndDays()
	{
		var picture = Draw(Plan);

		picture.Words("stm-gantt-head").Should().Equal(["January 2027"]);
		var days = picture.Words("stm-gantt-tick");
		days.Should().HaveCount(picture.Words("stm-gantt-tick").Distinct().Count());
		days[0].Should().Be("4");
		var (scope, pages) = (picture.Bar("scope"), picture.Bar("pages"));
		var day = (scope.Right - scope.Left + 1) / 3;

		// The bars end inside their outline, half a unit from the time's place.
		(pages.Left - scope.Left).Should().BeInRange((3 * day) - 1, (3 * day) + 1);

		// The five days of the pages have a weekend between them.
		(pages.Right - pages.Left).Should().BeInRange((7 * day) - 2, (7 * day) + 1);
	}

	[VerifyTest]
	public void AChartWithoutSectionsHasNoIndentAndNoLegend()
	{
		var picture = Draw(Dated("    First :a, 2027-01-04, 3d\n    Second :b, 2027-01-05, 3d\n"));

		picture.Words("stm-gantt-section").Should().BeEmpty();
		picture.Texts.Where(t => t.Name.StartsWith("stm-frame", StringComparison.Ordinal)).Should().BeEmpty();
		picture.Name("a").Left.Should().BeInRange(0, 17);
		picture.Bars.Should().HaveCount(2);
	}

	[VerifyTest]
	public void ALongNameWrapsInItsColumnAndWidensNoBar()
	{
		const string Name = "Move every order of the last ten years from the old shop to the new one and check the sums of each month";
		var picture = Draw(Dated($"    section {Name}\n    {Name} :a, 2027-01-04, 3d\n    Short :b, after a, 3d\n"));

		foreach (var text in picture.Texts.Where(t => t.Name is "stm-gantt-section" || t.Id == "mermaid-a-text"))
		{
			text.Lines.Count.Should().BeGreaterThan(1);
			string.Join(' ', text.Lines).Should().Be(Name);
			(text.Right - text.Left).Should().BeLessThan(221);
		}

		picture.Width.Should().Be(784);
		(picture.Bar("b").Top - picture.Bar("a").Bottom).Should().BeGreaterThan(16);
	}

	[VerifyTest]
	public void AWordWiderThanTheColumnIsBroken()
	{
		var word = string.Concat(Enumerable.Repeat("settlement_of_orders_", 8));
		var picture = Draw(Dated($"    {word} :a, 2027-01-04, 3d\n"));

		var name = picture.Name("a");
		string.Concat(name.Lines).Should().Be(word);
		name.Right.Should().BeLessThan(picture.Bar("a").Left);

		// A name with underscores that is not that wide keeps its line.
		Draw(Dated("    release_candidate_for_the_harbour :a, 2027-01-04, 3d\n")).Name("a").Lines.Should().HaveCount(1);
	}

	[VerifyTest]
	public void ExcludedDaysAreBandsBehindTheRows()
	{
		var picture = Draw(Plan);

		picture.Bands.Should().HaveCount(3);
		picture.Words("stm-frame-legend").Should().Contain("Excluded days");
		var (first, build) = (picture.Bands[0], picture.Bar("pages"));
		first.Left.Should().BeGreaterThan(build.Left);
		first.Right.Should().BeLessThan(build.Right);

		var one = Draw(Dated("    excludes 2027-01-06\n    Task :a, 2027-01-04, 3d\n"));
		one.Bands.Should().HaveCount(1);
		Draw(Dated("    Task :a, 2027-01-04, 3d\n")).Bands.Should().BeEmpty();

		// The weekends of a year are too narrow to see, and the chart's legend does not name what it does not show.
		var year = Draw(Dated("    excludes weekends\n    Task :a, 2027-01-04, 250d\n"));
		year.Bands.Should().BeEmpty();
		year.Words("stm-frame-legend").Should().NotContain("Excluded days");
	}

	[VerifyTest]
	public void AMilestoneIsADiamondWithItsDate()
	{
		var picture = Draw(Plan);

		picture.Bar("open").Name.Should().Be("stm-gantt-milestone");
		picture.Words("stm-gantt-date").Should().Equal(["Jan 28"]);
		var date = picture.Texts.Single(t => t.Name == "stm-gantt-date");
		date.Left.Should().BeGreaterThan(picture.Bar("open").Right);
		picture.Words("stm-frame-legend").Should().Contain("Milestone");
	}

	[VerifyTest]
	[Row("YYYY-MM-DD", "2027-01-04", "2028-03-01", "Mar 1, 2028")]
	[Row("YYYY-MM-DD HH:mm", "2027-01-04 09:00", "2027-01-04 14:30", "14:30")]
	[Row("YYYY-MM-DD HH:mm", "2027-01-04 09:00", "2027-01-06 14:30", "Jan 6, 14:30")]
	[Row("HH:mm", "09:00", "14:30", "14:30")]
	[Row("YYYY", "2021", "2027", "2027")]
	public void ADateSaysOnlyWhatTheSourceGives(string format, string start, string milestone, string expected)
	{
		var picture = Draw($"gantt\n    dateFormat {format}\n    Work :a, {start}, {milestone}\n    Ready :milestone, m, {milestone}, 0d\n");

		picture.Words("stm-gantt-date").Should().Equal([expected]);
	}

	[VerifyTest]
	public void AChartOfHoursWithoutADayNamesNoDay()
	{
		var timed = Draw("gantt\n    dateFormat HH:mm\n    Work :a, 09:00, 2h\n");
		timed.Words("stm-gantt-head").Should().BeEmpty();
		timed.Words("stm-gantt-tick").Should().Contain("09:00");

		Draw("gantt\n    dateFormat YYYY-MM-DD HH:mm\n    Work :a, 2027-01-04 09:00, 2h\n")
			.Words("stm-gantt-head").Should().Equal(["Monday, January 4, 2027"]);
	}

	[VerifyTest]
	public void ACriticalTaskHasASignAndALegendEntry()
	{
		static int Signs(GanttPicture picture) => picture.Root.Descendants().Count(e => e.Name.LocalName == "circle");
		var picture = Draw(Plan);

		// One beside the name, and one in the legend.
		Signs(picture).Should().Be(2);
		picture.Words("stm-frame-legend").Should().Equal(["Done", "Active", "Task", "Critical", "Milestone", "Starts after", "Excluded days"]);
		Signs(Draw(Plan.Replace(":crit, ", ":", StringComparison.Ordinal))).Should().Be(0);
	}

	[VerifyTest]
	public void AWaitingTaskHasALineFromTheOthersEnd()
	{
		var picture = Draw(Plan);

		// The opening waits for two tasks, and each of the other three lines is one "after".
		picture.Waits.Should().HaveCount(5);
		var (scope, pages) = (picture.Bar("scope"), picture.Bar("pages"));
		var (from, to) = (picture.Waits[0][0], picture.Waits[0][^1]);
		from.X.Should().BeInRange(scope.Left, scope.Right + 1);
		from.Y.Should().BeInRange(scope.Bottom - 1, scope.Bottom + 1);
		to.X.Should().BeInRange(pages.Left - 6, pages.Right);
		to.Y.Should().BeInRange(pages.Top - 6, pages.Bottom);

		// A task that names one that is not there starts today, as in mermaid.js, and has no line.
		Draw(Dated("    Task :a, 2027-01-04, 3d\n    Other :b, after nobody, 1d\n"), Day(2027, 1, 5)).Waits.Should().BeEmpty();
		Draw(Dated("    Task :a, 2027-01-04, 3d\n    Other :b, 2027-01-07, 1d\n")).Waits.Should().BeEmpty();
	}

	[VerifyTest]
	public void AWaitingLineReachesATaskAboveAndOneThatOverlaps()
	{
		var picture = Draw(Dated(
			"    Above :above, after below, 2d\n    Below :below, 2027-01-04, 3d\n    Late :milestone, late, after below, 0d\n"
			+ "    After the milestone :next, after late, 2d\n    Same row :far, after above, 9d\n"));

		picture.Waits.Should().HaveCount(4);
		picture.Waits[0][^1].Y.Should().BeLessThan(picture.Waits[0][0].Y);
	}

	[VerifyTest]
	public void UntilEndsABarAtTheOthersStart()
	{
		var picture = Draw(Dated("    Open the doors :open, 2027-01-11, 2d\n    Prepare :prepare, 2027-01-04, until open\n"));

		picture.Bar("prepare").Right.Should().BeInRange(picture.Bar("open").Left - 1.1, picture.Bar("open").Left);
		picture.Waits.Should().BeEmpty();
	}

	[VerifyTest]
	public void MarkersWithTextsSideBySideStandInLanes()
	{
		var picture = Draw(Dated(
			"    Work :a, 2027-01-04, 20d\n    Freeze of the whole code :vert, v1, 2027-01-10, 0d\n    Review of it by the team :vert, v2, 2027-01-11, 0d\n"
			+ "    Opening for everybody in the harbour and the town :vert, v3, 2027-01-24, 0d\n"));

		picture.Markers.Should().HaveCount(3);
		picture.Bars.Should().HaveCount(1);
		picture.Markers.Select(m => m.Top).Distinct().Should().HaveCount(2);
		foreach (var marker in picture.Markers)
		{
			marker.Bottom.Should().BeGreaterThan(picture.Bar("a").Bottom);
			var text = picture.Texts.Single(t => t.Id == marker.Id + "-text");
			text.Left.Should().BeInRange(marker.Left, marker.Left + 6);
		}
	}

	[VerifyTest]
	public void AMarkerThatEverySectionRepeatsIsDrawnOnce()
	{
		var picture = Draw(Dated(
			"    section A\n    Work :a, 2027-01-04, 20d\n    Freeze :vert, v1, 2027-01-10, 0d\n    section B\n    More :b, 2027-01-04, 9d\n    Freeze :vert, v2, 2027-01-10, 0d\n"));

		picture.Words("stm-gantt-marker").Should().Equal(["Freeze"]);
		picture.Markers.Should().HaveCount(1);
	}

	[VerifyTest]
	public void TodayIsALineWithItsDate()
	{
		var picture = Draw(Plan, Day(2027, 1, 13));
		picture.Words("stm-gantt-marker").Should().Equal(["Today, Jan 13"]);
		picture.Markers.Single().Name.Should().Be("stm-gantt-today");

		Draw("gantt\n    dateFormat HH:mm\n    Work :a, 09:00, 4h\n", Day(2027, 1, 13, 10)).Words("stm-gantt-marker").Should().Equal(["Now, 10:00"]);
		Draw(Plan, Day(2027, 3, 13)).Markers.Should().BeEmpty();
		Draw(Plan.Replace("excludes weekends", "todayMarker off", StringComparison.Ordinal), Day(2027, 1, 13)).Markers.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheStyleOfTheTodayMarkerIsKeptInBothOutputs()
	{
		var source = Plan.Replace("excludes weekends", "todayMarker stroke-width:5px,stroke:#0f0", StringComparison.Ordinal);
		var options = new RenderOptions { Now = Day(2027, 1, 13) };
		Draw(source, options.Now).Markers.Should().HaveCount(1);

		Host.RenderSvg(source, options).Should().Contain("#mermaid line.stm-style-0{stroke-width:5px;stroke:rgb(0, 255, 0);}");
		var line = new GanttPicture(Host.RenderSvg(source, options with { Output = SvgOutput.Attributes })).Root.Descendants().Single(e => e.Name.LocalName == "line");
		((string?)line.Attribute("stroke-width")).Should().StartWith("5");
		((string?)line.Attribute("stroke")).Should().Be("#00ff00");
	}

	[VerifyTest]
	public void CompactModePacksTheTasksOfASection()
	{
		const string Body = """
			    section Kitchen
			        Order the parts for it :parts, 2027-01-04, 1d
			        Fit                    :crit, fit, 2027-01-20, 9d
			        Paint the walls        :paint, 2027-01-05, 12d
			        Handover               :milestone, hand, 2027-01-29, 0d
			    section Garden
			        Dig                    :dig, 2027-01-04, 9d
			""";
		var rows = Draw(Dated(Body));
		foreach (var picture in new[] { Draw(Dated(Body, "---\ndisplayMode: compact\n---\n")), Draw(Dated(Body, "---\nconfig:\n  gantt:\n    displayMode: compact\n---\n")) })
		{
			picture.Height.Should().BeLessThan(rows.Height);
			picture.Words("stm-gantt-section").Should().Equal(["Kitchen", "Garden"]);

			// The short task's name stands beside its bar, and the long one's in it.
			picture.Name("parts").Left.Should().BeGreaterThan(picture.Bar("parts").Right);
			picture.Name("paint").Left.Should().BeGreaterThan(picture.Bar("paint").Left);
			picture.Name("paint").Right.Should().BeLessThan(picture.Bar("paint").Right);
			picture.Bar("paint").Top.Should().NotBe(picture.Bar("parts").Top);

			// A critical bar's outline is thicker, so the two are compared by their middles.
			(picture.Bar("fit").Top + picture.Bar("fit").Bottom).Should().Be(picture.Bar("parts").Top + picture.Bar("parts").Bottom);
			for (var i = 0; i < picture.Bars.Count; i++)
			{
				picture.Bars.Skip(i + 1).Any(picture.Bars[i].Meets).Should().BeFalse(picture.Bars[i].ToString());
			}
		}
	}

	[VerifyTest]
	public void ATopAxisRepeatsTheClockUnderTheRows()
	{
		var plain = Draw(Plan);
		var both = Draw("---\nconfig:\n  gantt:\n    topAxis: true\n---\n" + Plan);

		both.Words("stm-gantt-tick").Should().Equal([.. plain.Words("stm-gantt-tick"), .. plain.Words("stm-gantt-tick")]);
		both.Height.Should().BeGreaterThan(plain.Height);
		both.Texts.Last(t => t.Name == "stm-gantt-tick").Top.Should().BeGreaterThan(both.Bars.Max(b => b.Bottom));
	}

	[VerifyTest]
	public void TheAuthorsIntervalAndFormatSetTheTicks()
	{
		Draw(Dated("    tickInterval 1week\n    weekday monday\n    Work :a, 2027-01-04, 30d\n"))
			.Words("stm-gantt-tick").Should().Equal(["4", "11", "18", "25", "1"]);
		var formatted = Draw(Dated("    axisFormat %d/%m\n    tickInterval 1week\n    weekday monday\n    Work :a, 2027-01-04, 20d\n"));
		formatted.Words("stm-gantt-tick").Should().Equal(["04/01", "11/01", "18/01"]);

		// A label on each day has no room and one a week leaves two, so every second day has one.
		Draw(Dated("    axisFormat %d/%m\n    Work :a, 2027-01-04, 24d\n"))
			.Words("stm-gantt-tick").Should().Equal(["04/01", "06/01", "08/01", "10/01", "12/01", "14/01", "16/01", "18/01", "20/01", "22/01", "24/01", "26/01"]);

		// A label for each of 200 days has no room, so some days have none.
		Draw(Dated("    axisFormat %Y-%m-%d\n    tickInterval 1day\n    Work :a, 2027-01-04, 200d\n"))
			.Words("stm-gantt-tick").Count.Should().BeInRange(2, 12);

		// The year on each of the days of one week says nothing.
		Draw(Dated("    axisFormat %Y\n    Work :a, 2027-01-04, 5d\n")).Words("stm-gantt-tick").Should().Equal(["4", "5", "6", "7", "8"]);
	}

	[VerifyTest]
	[Row("x", "1000", "1250", "ms")]
	[Row("YYYY-MM-DD HH:mm:ss", "2027-01-04 09:00:00", "2027-01-04 09:00:40", "seconds")]
	[Row("YYYY-MM-DD HH:mm", "2027-01-04 09:00", "2027-01-04 09:12", "minutes")]
	[Row("YYYY-MM-DD", "2027-01-04", "2027-01-05", "a day")]
	[Row("YYYY-MM-DD", "2027-01-04", "2027-01-04", "a moment")]
	[Row("YYYY-MM-DD", "2001-01-04", "2031-01-05", "years")]
	[Row("YYYY-MM-DD", "0102-01-04", "2031-01-05", "centuries")]
	public void EverySpanHasAClockWithLabels(string format, string start, string end, string span)
	{
		var picture = Draw($"gantt\n    dateFormat {format}\n    Work :a, {start}, {end}\n");

		var ticks = picture.Words("stm-gantt-tick");
		ticks.Count.Should().BeInRange(1, 40, span);
		ticks.Should().HaveCount(ticks.Distinct().Count(), span);
		picture.Bar("a").Right.Should().BeGreaterThan(picture.Bar("a").Left, span);
	}

	[VerifyTest]
	public void HundredsOfTasksKeepTheirRowsAndRepeatTheClock()
	{
		var source = new StringBuilder("gantt\n    dateFormat YYYY-MM-DD\n");
		for (var i = 0; i < 300; i++)
		{
			if (i % 25 == 0)
			{
				source.Append(CultureInfo.InvariantCulture, $"    section Stage {(i / 25) + 1}\n");
			}

			source.Append(CultureInfo.InvariantCulture, $"    Task number {i} :t{i}, {(i == 0 ? "2027-01-04" : $"after t{i - 1}")}, 1d\n");
		}

		var picture = Draw(source.ToString());
		picture.Bars.Should().HaveCount(300);
		picture.Bars.Select(b => b.Top).Distinct().Should().HaveCount(300);
		picture.Waits.Should().HaveCount(299);
		picture.Texts.Last(t => t.Name == "stm-gantt-tick").Top.Should().BeGreaterThan(picture.Bars[^1].Bottom);
	}

	[VerifyTest]
	public void AChartWithNoTaskDrawsItsTitle()
	{
		Draw("gantt\n    title Nothing yet\n").Texts.Select(t => t.Lines[0]).Should().Equal(["Nothing yet"]);
		Draw("gantt\n").Texts.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheConfigsWidthIsTheChartsWidth()
	{
		Draw("---\nconfig:\n  gantt:\n    useWidth: 1200\n---\n" + Plan).Width.Should().Be(1200);

		// A page too narrow for the names and a clock gives way.
		Draw("---\nconfig:\n  gantt:\n    useWidth: 200\n---\n" + Plan).Width.Should().BeGreaterThan(400);

		var fixedSize = Draw("---\nconfig:\n  gantt:\n    useMaxWidth: false\n---\n" + Plan);
		((string?)fixedSize.Root.Attribute("width")).Should().Be("784");
		((string?)fixedSize.Root.Attribute("height")).Should().Be(fixedSize.Height.ToString(CultureInfo.InvariantCulture));
		Draw(Plan).Root.Attribute("height").Should().BeNull();
	}

	[VerifyTest]
	public void EveryLookAndThemeDraws()
	{
		foreach (var look in StmLook.All)
		{
			Draw(Plan, Day(2027, 1, 13), look.Name).Bars.Should().HaveCount(5, look.Name);
		}

		foreach (var theme in new[] { "dark", "forest", "neutral", "base" })
		{
			Draw($"---\nconfig:\n  theme: {theme}\n---\n" + Plan, Day(2027, 1, 13)).Bars.Should().HaveCount(5, theme);
		}
	}

	[VerifyTest]
	public void TextOnTheCanvasIsReadableInADarkTheme()
	{
		var picture = Draw("---\nconfig:\n  theme: dark\n---\n" + Plan, Day(2027, 1, 13));
		var background = SchemeColor.FromKhroma("#333");
		foreach (var text in picture.Root.Descendants().Where(e => e.Name.LocalName == "text" && ((string?)e.Attribute("class"))?.StartsWith("stm-gantt", StringComparison.Ordinal) == true))
		{
			SchemeColor.Contrast(SchemeColor.FromKhroma((string)text.Attribute("fill")!), background).Should().BeGreaterThanOrEqualTo(4.5, text.Value);
		}
	}

	[VerifyTest]
	public void AnAnimatedSourceStillDraws()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var rendered = Host.Render("---\nanimation: auto\n---\n" + Plan, new RenderOptions { Now = Outside, Output = output });
			new GanttPicture(rendered.Svg).Bars.Should().HaveCount(5);
		}
	}

	[VerifyTest]
	public void TheDefaultIsTheEnhancedLayoutAndTheLookMermaidIsTheWayBack()
	{
		var options = new RenderOptions { Now = Outside };
		var mermaid = Mermaid.Default.RenderSvg(Plan, options with { Look = "mermaid" });
		mermaid.Should().Contain("class=\" taskText");
		mermaid.Should().NotContain("stm-gantt-");

		var plain = Mermaid.Default.RenderSvg(Plan, options);
		plain.Should().Contain("stm-gantt-bar");
		plain.Should().NotContain("class=\" taskText");
		Mermaid.Default.RenderSvg("%% @look mermaid\n" + Plan, options).Should().Be(mermaid);
	}

	[VerifyTest]
	[Row("gantt\n    dateFormat YYYY-MM-DD\n    Task :a, not a date, 3d\n")]
	[Row("gantt\n    dateFormat YYYY-MM-DD\n    Task :a, 2027-01-04, 3d\n    Other :b, 2027-99-99, 1d\n")]
	public void AChartThatMermaidRefusesIsRefused(string source)
	{
		var options = new RenderOptions { Now = Outside };
		var expected = Throws<MermaidParseException>(() => Host.RenderSvg(source, options with { Look = "mermaid" }));

		Throws<MermaidParseException>(() => Host.RenderSvg(source, options)).Message.Should().Be(expected.Message);
	}

	[VerifyTest]
	public void ACancelledRenderStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();
		Throws<OperationCanceledException>(() => Host.RenderSvg(Plan, new RenderOptions { Now = Outside }, source.Token));
	}

	[VerifyTest]
	public void TheClockStandsWithoutAnyTask()
	{
		var (start, end) = (JsDate.Utc(2027, 0, 4), JsDate.Utc(2027, 0, 14));
		var clock = GanttClock.Of(start, end, 50, 500, new GanttDates("YYYY-MM-DD", [start, end]), new FontSpec("arial", 11), TextMeasurer.Default, Checkpoint.Start(ResourceLimits.Unlimited, CancellationToken.None));

		(clock.X(start), clock.X(end), clock.X((start + end) / 2)).Should().Be((50, 550, 300));
		clock.Ticks.Where(t => t.Label is not null).Select(t => t.Label!).Should().Equal(["4", "5", "6", "7", "8", "9", "10", "11", "12", "13"]);
		clock.Heads.Single().Label.Should().Be("January 2027");
		clock.Bands(day => GanttTimeFormat.Format("%u", day) is "6" or "7", Checkpoint.Start(ResourceLimits.Unlimited, CancellationToken.None)).Should().Equal([(300, 400)]);
	}
}
