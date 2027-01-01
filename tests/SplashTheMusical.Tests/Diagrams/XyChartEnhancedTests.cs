using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of an XY chart without annotations, which <see cref="XyChartEnhancedAnnotationTests"/> covers. Every
/// chart is drawn in both outputs, and <see cref="XyChartPicture.Problems"/>, <see cref="XyChartPicture.ValueProblems"/> and
/// <see cref="XyChartPicture.AnnotationProblems"/> find no fault in either. The corpus runs in the conformance project.
/// </summary>
public class XyChartEnhancedTests
{
	private const string Checkout = """
		xychart-beta
		    title "Time to check out"
		    x-axis [Jan, Feb, Mar, Apr, May, Jun]
		    y-axis "ms" 0 --> 900
		    line "Web shop" [420, 450, 480, 610, 790, 840]
		    line "App" [380, 400, 410, 430, 500, 520]
		""";

	internal static Mermaid Host { get; } = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	internal static Mermaid HostOf(IDiagramLook look) =>
		new(new MermaidOptions { Look = look.Name, Limits = ResourceLimits.Unlimited });

	/// <summary>Draws the chart in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	internal static XyChartPicture Draw(string source, Mermaid? host = null, string background = "#ffffff")
	{
		host ??= Host;
		var document = (XyChartDocument)host.Parse(source)!;
		var db = XyChartDb.From(document, source.Contains("chartOrientation: horizontal", StringComparison.Ordinal) ? "horizontal" : null);
		var pictures = new List<XyChartPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new XyChartPicture(host.RenderSvg(document, new RenderOptions { Output = output }), background);
			var problems = picture.Problems().Concat(picture.ValueProblems(db)).Concat(picture.AnnotationProblems(document, db)).ToList();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Texts.Select(t => t.Name).Should().Equal(pictures[0].Texts.Select(t => t.Name).ToList());
		return pictures[0];
	}

	internal static string Config(string config) => $"---\nconfig:\n  xyChart:\n{string.Concat(config.Split('|').Select(line => $"    {line}\n"))}---\n";

	private static string Numbers(int count, Func<int, double> value) =>
		string.Join(", ", Enumerable.Range(0, count).Select(i => Math.Round(value(i), 1).ToString(CultureInfo.InvariantCulture)));

	private static string Names(int count, string name) => string.Join(", ", Enumerable.Range(1, count).Select(i => $"\"{name} {i}\""));

	private static Gen<string> OneOf(params string[] words) => Gen.Int[0, words.Length - 1].Select(i => words[i]);

	[VerifyTest]
	[Row("")]
	[Row("---\nanimation: build\n---\n")]
	public void TheDefaultIsTheEnhancedLayoutAndTheLookMermaidIsTheWayBack(string before)
	{
		var source = before + Checkout;
		var mermaid = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" });
		mermaid.Should().Contain("class=\"left-axis\"");
		mermaid.Should().NotContain("stm-xy");

		var plain = Mermaid.Default.RenderSvg(source);
		plain.Should().Contain("class=\"stm-xy-line\"");
		plain.Should().NotContain("class=\"left-axis\"");
		Mermaid.Default.RenderSvg($"{before}%% @look mermaid\n{Checkout}").Should().Be(mermaid);
	}

	[VerifyTest]
	public void ALineHasItsNameAtItsEndInItsColour()
	{
		var picture = Draw(Checkout);

		picture.Words("stm-xy-series").Should().Equal(["Web shop", "App"]);
		picture.Words("stm-frame-legend").Should().BeEmpty();
		picture.Words("stm-frame-title").Should().Equal(["Time to check out"]);
		foreach (var (name, line) in new[] { ("Web shop", picture.Lines[0]), ("App", picture.Lines[1]) })
		{
			var (word, end) = (picture.Word(name), line.Points[^1]);
			word.Left.Should().BeInRange(end.X + 5, end.X + 40, name);
			((word.Top + word.Bottom) / 2).Should().BeInRange(end.Y - 2, end.Y + 2, name);
		}

		picture.Word("Web shop").Color.Should().NotBe(picture.Word("App").Color);
	}

	[VerifyTest]
	public void NamesOfLinesThatEndTogetherMoveApartInTheOrderOfTheLines()
	{
		var names = new[] { "Anna", "Berta of the long way round the island", "Carla", "Dora", "Emma" };
		var picture = Draw($"xychart\n  x-axis [Mon, Tue]\n{string.Concat(names.Select((n, i) => $"  line \"{n}\" [{i * 30}, {100 - i}]\n"))}");

		var words = picture.Texts.Where(t => t.Name == "stm-xy-series").OrderBy(t => t.Top).Select(t => string.Join(' ', t.Lines)).ToList();
		words.Should().Equal(names.ToList());
		picture.Leaders.Count.Should().BeGreaterThan(2);
		picture.Lines.Select(l => l.Stroke).Distinct().Should().HaveCount(5);
	}

	[VerifyTest]
	public void TwentyNamesBesideAPlotMakeItTaller()
	{
		var picture = Draw($"xychart\n  x-axis [Mon, Tue]\n{string.Concat(Enumerable.Range(1, 40).Select(i => $"  line \"Ferry {i}\" [{i}, 50]\n"))}");

		picture.Words("stm-xy-series").Should().HaveCount(40);
		picture.Height.Should().BeGreaterThan(600);
	}

	[VerifyTest]
	public void TheLinesOfSeveralSeriesHaveDifferentMarkers()
	{
		var picture = Draw("xychart\n  line [1, 2, 3]\n  line [2, 3, 4]\n  line [3, 4, 5]\n  line [4, 5, 6]\n  line [5, 6, 7]\n  line [6, 7, 8]\n");

		picture.Markers.Should().HaveCount(18);
		picture.Markers.Select(m => m.Shape).Distinct().Should().HaveCount(6);
		picture.Words("stm-xy-series").Should().BeEmpty();
		picture.Words("stm-frame-legend").Should().BeEmpty();
	}

	[VerifyTest]
	public void BarsOfSeveralSeriesStandBesideEachOtherWithALegend()
	{
		var picture = Draw("""
			xychart
			  x-axis [North, South]
			  bar "Adults" [12, 45]
			  bar "Children" [9, 31]
			  bar "Guests" [3, 8]
			  bar "Crew" [2, 2]
			  line "Plan" [10, 30]
			""");

		picture.Bars.Should().HaveCount(8);
		picture.Words("stm-frame-legend").Should().Equal(["Adults", "Children", "Guests", "Crew"]);
		picture.Words("stm-xy-series").Should().Equal(["Plan"]);
		var bars = new[] { "bar:1", "bar:3", "bar:5", "bar:7" }.Select(picture.Bar).ToList();
		for (var i = 1; i < bars.Count; i++)
		{
			bars[i].Left.Should().BeInRange(bars[i - 1].Right, bars[i - 1].Right + 4);
		}

		// Each is told from the others without its colour: a full one, an outline, diagonal lines and level lines.
		(bars[0].Stroke is null).Should().BeTrue();
		bars.Skip(1).All(b => b.Stroke is not null && b.Stroke != b.Fill).Should().BeTrue();
		picture.Root.Descendants().Count(e => (string?)e.Attribute("class") == "stm-tone-hatch").Should().Be(3);
		picture.Root.Descendants().Count(e => (string?)e.Attribute("class") == "stm-series-stripes").Should().BeInRange(2, 3);
	}

	[VerifyTest]
	public void AChartOfOneSeriesHasNoLegend()
	{
		var bar = Draw("xychart\n  x-axis [North, South]\n  y-axis \"Visitors\"\n  bar \"Adults\" [12, 45]\n");
		bar.Words("stm-frame-legend").Should().BeEmpty();
		bar.Words("stm-xy-series").Should().Equal(["Adults"]);
		bar.Word("Adults").Bottom.Should().BeLessThan(bar.Grid.Min(g => g.Points[0].Y));

		Draw("xychart\n  x-axis [North, South]\n  line \"Adults\" [12, 45]\n").Words("stm-frame-legend").Should().BeEmpty();
		Draw("xychart\n  x-axis [North, South]\n  bar [12, 45]\n").Words("stm-xy-series").Should().BeEmpty();
	}

	[VerifyTest]
	public void ALineThatEndsEarlyHasItsNameInTheLegend()
	{
		var picture = Draw("xychart\n  x-axis [Mon, Tue, Wed]\n  line \"Done\" [1, 2]\n  line \"Plan\" [1, 2, 3]\n");

		picture.Words("stm-frame-legend").Should().Equal(["Done"]);
		picture.Words("stm-xy-series").Should().Equal(["Plan"]);
	}

	[VerifyTest]
	public void TheValueAxisHasRoundSteps()
	{
		Draw("xychart\n  line [3, 97]\n").Words("stm-xy-value").Should().Equal(["0", "20", "40", "60", "80", "100"]);
		Draw("xychart\n  line [0.106972, 0.053961]\n").Words("stm-xy-value").Should().Equal(["0.05", "0.06", "0.07", "0.08", "0.09", "0.10", "0.11"]);
		Draw("xychart\n  bar [1644570, 6786251]\n").Words("stm-xy-value").Should().Contain("2,000,000");
		Draw("xychart\n  x-axis 2000 --> 2030\n  line [1, 2]\n").Words("stm-xy-name").Should().Contain("2010");
	}

	[VerifyTest]
	public void BarsStartAtZeroAndALineNeedNot()
	{
		Draw("xychart\n  bar [95, 97]\n").Words("stm-xy-value")[0].Should().Be("0");
		Draw("xychart\n  line [95, 97]\n").Words("stm-xy-value")[0].Should().Be("95.00");
	}

	[VerifyTest]
	public void TheSourcesRangeIsKeptAndGrowsForAValueOutsideIt()
	{
		var kept = Draw("xychart\n  x-axis [a, b]\n  y-axis 4000 --> 11000\n  bar [5000, 11000]\n");
		kept.Words("stm-xy-value")[0].Should().Be("4,000");
		kept.Words("stm-xy-value")[^1].Should().Be("11,000");

		var grown = Draw("xychart\n  x-axis [a, b]\n  y-axis 4000 --> 11000\n  line [500, 11000]\n");
		grown.Words("stm-xy-value")[0].Should().Be("0");
		grown.Words("stm-xy-value")[^1].Should().Be("11,000");

		// A range from high to low turns the axis round.
		var turned = Draw("xychart\n  x-axis [a, b]\n  y-axis 10 --> 0\n  line [1, 9]\n");
		turned.Lines[0].Points[1].Y.Should().BeGreaterThan(turned.Lines[0].Points[0].Y);
	}

	[VerifyTest]
	public void BarsUnderZeroHangFromIt()
	{
		var picture = Draw("xychart\n  x-axis [a, b, c]\n  bar [-12, 8, 0]\n");

		var zero = picture.Baselines.Single().Points[0].Y;
		picture.ValueAt(zero, false)!.Value.Should().BeInRange(-0.01, 0.01);
		picture.Bar("bar:1").Top.Should().BeInRange(zero - 0.1, zero + 0.1);
		picture.Bar("bar:2").Bottom.Should().BeInRange(zero - 0.1, zero + 0.1);

		// A zero is a thin bar on the line, so it is told from a missing value.
		(picture.Bar("bar:3").Bottom - picture.Bar("bar:3").Top).Should().BeInRange(1, 2);
		Draw("xychart\n  x-axis [a, b, c]\n  bar [-12, 8]\n").Bars.Should().HaveCount(2);
		Draw("xychart\n  x-axis [a, b]\n  bar [-12, -8]\n").Words("stm-xy-value")[^1].Should().Be("0");
	}

	[VerifyTest]
	public void LongNamesWrapTurnOrThinOut()
	{
		var wrapped = Draw("xychart\n  x-axis [\"The harbour branch with the reading room\", \"Main library on the market square\", Archive]\n  bar [1, 2, 3]\n");
		wrapped.Texts.Where(t => t.Name == "stm-xy-name").All(t => t.Angle == 0).Should().BeTrue();
		wrapped.Words("stm-xy-name")[0].Replace('|', ' ').Should().Be("The harbour branch with the reading room");

		var turned = Draw($"xychart\n  x-axis [{Names(20, "Branch number")}]\n  bar [{Numbers(20, i => i)}]\n");
		turned.Texts.Where(t => t.Name == "stm-xy-name").All(t => t.Angle == -45).Should().BeTrue();
		turned.Words("stm-xy-name").Should().HaveCount(20);

		var upright = Draw($"xychart\n  x-axis [{Names(32, "Branch number")}]\n  bar [{Numbers(32, i => i)}]\n");
		upright.Texts.Where(t => t.Name == "stm-xy-name").All(t => t.Angle == -90).Should().BeTrue();
		upright.Words("stm-xy-name").Should().HaveCount(32);

		var thin = Draw($"xychart\n  x-axis [{Names(200, "Day")}]\n  line [{Numbers(200, i => i)}]\n");
		var names = thin.Words("stm-xy-name");
		names.Count.Should().BeInRange(8, 40);
		names[0].Should().Be("Day 1");
		var every = int.Parse(names[1][4..], CultureInfo.InvariantCulture) - 1;
		names.Should().Equal(Enumerable.Range(0, names.Count).Select(i => $"Day {1 + (i * every)}").ToList());
	}

	[VerifyTest]
	public void TheConfigsRotationTurnsTheNames()
	{
		foreach (var angle in new[] { 30, -60, 90, 5 })
		{
			var picture = Draw(Config($"xAxis:|  labelRotation: {angle}") + $"xychart\n  x-axis [{Names(12, "Month")}]\n  bar [{Numbers(12, i => i)}]\n");
			picture.Texts.Where(t => t.Name == "stm-xy-name").All(t => t.Angle == angle).Should().BeTrue($"{angle}");
		}

		Draw(Config("xAxis:|  labelRotation: 120") + "xychart\n  x-axis [a, b]\n  bar [1, 2]\n").Texts.All(t => t.Angle == 0).Should().BeTrue();
	}

	[VerifyTest]
	public void AWordWiderThanItsRoomIsBrokenAndNotCut()
	{
		var word = string.Concat(Enumerable.Repeat("settlement_of_orders_", 8));
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			var picture = Draw($"{type}\n  x-axis [{word}, {word}b, {word}c, {word}d, {word}e, {word}f]\n  line \"{word}\" [1, 2, 3, 4, 5, 6]\n");
			picture.Words("stm-xy-name")[0].Replace("|", "", StringComparison.Ordinal).Should().Be(word);
			picture.Words("stm-xy-series")[0].Replace("|", "", StringComparison.Ordinal).Should().Be(word);
		}
	}

	[VerifyTest]
	public void HundredsOfBarsWidenTheChart()
	{
		var picture = Draw($"xychart\n  bar [{Numbers(300, i => 50 + (40 * Math.Sin(i / 9.0)))}]\n");

		picture.Bars.Should().HaveCount(300);
		picture.Width.Should().BeGreaterThan(1000);
		picture.Bars.Min(b => b.Right - b.Left).Should().BeGreaterThan(2.9);
		Draw(Config("showDataLabel: true") + $"xychart\n  bar [{Numbers(300, i => 50 + (40 * Math.Sin(i / 9.0)))}]\n").Bars.Should().HaveCount(300);
	}

	[VerifyTest]
	public void HundredsOfPointsKeepTheChartsSizeAndTheLinesApart()
	{
		var picture = Draw($"xychart\n  x-axis \"Minute\" 0 --> 300\n  line \"North\" [{Numbers(300, i => 50 + (20 * Math.Sin(i / 9.0)))}]\n  line \"South\" [{Numbers(300, i => 50 + (20 * Math.Cos(i / 9.0)))}]\n");

		picture.Width.Should().Be(700);
		picture.Lines.Select(l => l.Points.Count).Should().Equal([300, 300]);
		picture.Markers.Count.Should().BeInRange(20, 80);
		picture.Markers.Select(m => m.Shape).Distinct().Should().HaveCount(2);
	}

	[VerifyTest]
	public void OneValueIsDrawn()
	{
		Draw("xychart\n  line [7]\n").Markers.Should().HaveCount(1);
		Draw("xychart\n  line \"Cups\" [7]\n").Words("stm-xy-series").Should().Equal(["Cups"]);
		Draw("xychart\n  bar [7]\n").Bars.Should().HaveCount(1);
		Draw("xychart\n  x-axis [Today]\n  line [0]\n").Markers.Should().HaveCount(1);
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			Draw($"{type}\n  x-axis 0 --> 250\n  line [7]\n").Words("stm-xy-name")[^1].Should().Be("250");
			Draw($"{type}\n  x-axis 0 --> 250\n  bar [7]\n").Words("stm-xy-name").Should().Equal(["0"]);
		}

		Draw("xychart\n  x-axis 0 --> 0\n  line \"Dirac\" [0, 0.5, 1]\n  bar [1, 2, 3]\n").Bars.Should().HaveCount(3);
	}

	[VerifyTest]
	public void AHorizontalChartHasItsNamesAtTheLeftAndItsValuesUnderTheRows()
	{
		var picture = Draw("""
			xychart horizontal
			  title "Books read"
			  x-axis "Reader" [Ada, "Bo who reads on the train every day and writes about it", Cy]
			  y-axis "Books"
			  bar "Fiction" [12, 4, 0]
			  bar "Other" [3, 8, 14]
			  line "Goal" [10, 10, 12]
			""");

		var left = picture.Bars.Min(b => b.Left);
		var rows = picture.Texts.Where(t => t.Name == "stm-xy-name").ToList();
		rows.Should().HaveCount(3);
		rows.All(r => r.Right < left).Should().BeTrue();
		(picture.Bar("bar:2").Top > picture.Bar("bar:1").Bottom).Should().BeTrue();
		picture.Texts.Where(t => t.Name == "stm-xy-value").Min(t => t.Top).Should().BeGreaterThan(picture.Bars.Max(b => b.Bottom));
		picture.Word("Goal").Top.Should().BeGreaterThan(picture.Lines[0].Points[^1].Y);
		picture.Words("stm-frame-legend").Should().Equal(["Fiction", "Other"]);
	}

	[VerifyTest]
	public void AHorizontalChartGrowsWithItsRows()
	{
		var picture = Draw($"xychart horizontal\n  x-axis [{Names(60, "Day")}]\n  bar [{Numbers(60, i => i)}]\n");
		picture.Words("stm-xy-name").Should().HaveCount(60);

		// The values stand over tall rows too.
		picture.Words("stm-xy-value").Count.Should().Be(2 * picture.Grid.Count);

		Draw($"xychart horizontal\n  x-axis [{Names(300, "Day")}]\n  bar [{Numbers(300, i => i)}]\n").Bars.Should().HaveCount(300);
		Draw("xychart horizontal\n  line [1, 2, 3]\n").Words("stm-xy-name").Should().Equal(["1", "2", "3"]);
	}

	[VerifyTest]
	public void HorizontalLinesWithoutRoomForTheirNamesHaveALegend()
	{
		var picture = Draw($"xychart horizontal\n  x-axis [a, b]\n{string.Concat(Enumerable.Range(1, 9).Select(i => $"  line \"The ferry to island number {i}\" [1, {i}]\n"))}");

		picture.Words("stm-frame-legend").Should().HaveCount(9);
		picture.Words("stm-xy-series").Should().BeEmpty();
	}

	[VerifyTest]
	public void EveryBarHasItsOwnValueWhenTheConfigAsks()
	{
		const string Bars = "xychart\n  x-axis [a, b, c]\n  bar \"One\" [12, 45, 0.5]\n  bar \"Two\" [-9, 31, 7]\n  line \"Plan\" [12, 45, 3]\n";
		Draw(Bars).Words("stm-xy-data").Should().BeEmpty();
		var inside = Draw(Config("showDataLabel: true") + Bars);
		inside.Words("stm-xy-data").Should().Equal(["12", "45", "0.5", "-9", "31", "7"]);
		var outside = Draw(Config("showDataLabel: true|showDataLabelOutsideBar: true") + Bars);
		outside.Words("stm-xy-data").Should().HaveCount(6);
		outside.Word("31").Bottom.Should().BeLessThan(outside.Bar("bar:5").Top);
		Draw(Config("showDataLabel: true|chartOrientation: horizontal") + Bars).Words("stm-xy-data").Should().HaveCount(6);
	}

	[VerifyTest]
	public void TheTextOfAPointStandsInAFreePlaceNearIt()
	{
		var picture = Draw("""
			xychart
			  x-axis [Q1, Q2, Q3, Q4]
			  bar [25, 45, 72, 90]
			  line [25 "New crane", 45 "A strike of three weeks in May", 72, 90 "Record"]
			  line [50 "Plan agreed", 55, 60 "Half way", 65]
			""");

		picture.Words("stm-xy-point").Should().HaveCount(5);
		picture.Marks.Should().Be(0);
	}

	[VerifyTest]
	public void APointsTextWithoutAFreePlaceHasANumber()
	{
		var picture = Draw($"xychart\n  line [{string.Join(", ", Enumerable.Range(0, 120).Select(i => $"{i * 37 % 100} \"Reading number {i} of the gauge in the harbour\""))}]\n");

		// Each number stands in the chart and before its text under it.
		picture.Marks.Should().BeGreaterThan(0);
		(picture.Words("stm-xy-point").Count + (picture.Marks / 2)).Should().Be(120);
	}

	[VerifyTest]
	public void TheConfigGivesTheSizeAndHidesParts()
	{
		var wide = Draw(Config("width: 1100|height: 400") + Checkout);
		(wide.Width, wide.Height).Should().Be((1100, 400));
		Draw(Config("width: 200|height: 60") + Checkout).Words("stm-xy-name").Count.Should().BeGreaterThan(1);

		var bare = Draw(Config("showTitle: false|showLegend: false|xAxis:|  showLabel: false|yAxis:|  showLabel: false|  showTitle: false") + Checkout);
		bare.Texts.Should().BeEmpty();
		(bare.Width, bare.Height).Should().Be((700, 500));

		var spark = Draw(Config("width: 200|height: 20") + "xychart\n  line [5000, 9000, 7500]\n");
		(spark.Width, spark.Height).Should().Be((200, 20));
		spark.Texts.Should().BeEmpty();
		spark.Grid.Should().BeEmpty();

		Draw(Config("xAxis:|  showAxisLine: false|  showTick: false") + Checkout).Baselines.Should().BeEmpty();
		Draw(Config("xAxis:|  showTitle: false|  showTick: false") + "xychart\n  x-axis \"Month\" [a, b]\n  line [1, 2]\n").Words("stm-xy-title").Should().BeEmpty();
	}

	[VerifyTest]
	public void AnAuthorsColoursAreKeptWhereTheyCanBeRead()
	{
		static string Themed(string chart) => $"---\nconfig:\n  themeVariables:\n    xyChart:\n{chart}---\nxychart\n  x-axis [a, b]\n  y-axis \"Cups\"\n  bar [1, 2]\n  line [2, 1]\n  line [3, 1]\n";
		var given = Draw(Themed("      plotColorPalette: \"#000080, #00ff00\"\n"));
		given.Bars[0].Fill.Should().Be("#000080");
		given.Lines[0].Stroke.Should().NotBe("#00ff00");
		given.Lines.Select(l => l.Stroke).Should().NotContain("#000080");

		var night = Draw(Themed("      backgroundColor: \"#101820\"\n      xAxisLabelColor: \"#202020\"\n      yAxisTitleColor: \"#ffcc00\"\n"));
		night.Word("Cups").Color.Should().Be("#ffcc00");
		Draw(Themed("      backgroundColor: transparent\n      plotColorPalette: \"no colour\"\n")).Bars.Should().HaveCount(2);
	}

	[VerifyTest]
	public void EveryLookAndThemeDraws()
	{
		const string Mixed = "xychart\n  title \"Kilns\"\n  x-axis [a, b, c]\n  bar \"One\" [1, 2, 3]\n  bar \"Two\" [3, 2, 1]\n  line \"Goal\" [2 \"Agreed\", 2, 2]\n  line \"Most\" [4, 4, 4]\n";
		foreach (var look in StmLook.All)
		{
			Draw(Mixed, HostOf(look), look.Background).Bars.Should().HaveCount(6, look.Name);
		}

		foreach (var (theme, background) in new[] { ("default", "#ffffff"), ("dark", "#333333"), ("forest", "#ffffff"), ("neutral", "#ffffff"), ("base", "#f4f4f4"), ("neo", "#ffffff"), ("redux", "#ffffff") })
		{
			var picture = Draw($"---\nconfig:\n  theme: {theme}\n---\n{Mixed}", null, background);
			picture.Bars.Select(b => b.Stroke ?? b.Fill).Concat(picture.Lines.Select(l => l.Stroke)).Distinct().Should().HaveCount(4, theme);
		}
	}

	/// <summary>A theme that the source names has a page of its own, which the chart draws, and the host's theme has the host's.</summary>
	[VerifyTest]
	[Row("stm", "dark", "#333333")]
	[Row("studio", "dark", "#333333")]
	[Row("midnight", "forest", "#ffffff")]
	[Row("stm", "forest", null)]
	public void AThemeOfTheSourceBringsItsBackground(string look, string theme, string? background)
	{
		string? Ground(string source, MermaidValue? site = null)
		{
			var svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look, SiteConfig = site });
			return (string?)new XyChartPicture(svg, background ?? "#ffffff").Root.Descendants().FirstOrDefault(e => (string?)e.Attribute("class") == "stm-xy-background")?.Attribute("fill");
		}

		Ground($"---\nconfig:\n  theme: {theme}\n---\n{Checkout}").Should().Be(background);
		Ground(Checkout).Should().BeNull();
		Ground(Checkout, TestLook.Mapping(("theme", MermaidValue.FromString(theme)))).Should().BeNull();
	}

	[VerifyTest]
	public void TheTallestBarOfASparklineIsAsHighAsTheChart()
	{
		var picture = Draw(Config("width: 200|height: 20|xAxis:|  showLabel: false|yAxis:|  showLabel: false") + "xychart\n  bar [5000, 11000, 8000]\n");

		picture.Texts.Should().BeEmpty();
		(picture.Bars[1].Bottom - picture.Bars[1].Top).Should().BeGreaterThan(14);
		((picture.Bars[0].Bottom - picture.Bars[0].Top) / (picture.Bars[1].Bottom - picture.Bars[1].Top)).Should().BeInRange(0.4, 0.5);
	}

	[VerifyTest]
	public void TheCommentsOfTheWholeDiagramStandInTheFrame()
	{
		var picture = Draw("%% @subtitle The app is faster.\n%% @source The shop's own log\n" + Checkout);

		picture.Words("stm-frame-subtitle").Should().Equal(["The app is faster."]);
		picture.Words("stm-frame-source").Should().Equal(["Source: The shop's own log"]);
	}

	[VerifyTest]
	public void NumbersOfEverySizeDraw()
	{
		foreach (var values in new[] { "1e10, 2", "0.000001, 0.000003", "100000000000000000000000, 5", "1000000000, 1000000001", "-5, -5", "0, 0", "99999999999999999999, -99999999999999999999" })
		{
			foreach (var kind in new[] { "bar", "line" })
			{
				var source = $"xychart\n  {kind} [{values}]\n";
				if (Host.TryParse(source, out _, out _))
				{
					Draw(source);
					Draw(source.Replace("xychart", "xychart horizontal", StringComparison.Ordinal));
				}
			}
		}
	}

	[VerifyTest]
	public void AnAxisThatStandsAfterItsSeriesNamesItsValues()
	{
		var picture = Draw("xychart\n  line \"Cups\" [1, 2, 3]\n  x-axis [a, b, c]\n");

		picture.Words("stm-xy-name").Should().Equal(["a", "b", "c"]);
		picture.Lines[0].Points.Select(p => p.X).Distinct().Should().HaveCount(3);
	}

	[VerifyTest]
	public void NoChartHasATextCutOrOverSomething()
	{
		var word = OneOf("Jan", "Harbour", "North district", "The reading room on the market square", "settlement_of_orders_of_the_year", "八月", "W");
		var value = Gen.Frequency((6, Gen.Int[-40, 900].Select(i => i / 2.0)), (3, Gen.Int[1, 40].Select(i => (double)i)), (1, Gen.Const(0.0)));
		var plots = Gen.Select(Gen.Bool, OneOf("", "App", "A series with a rather long name"), value.Array[1, 30], Gen.Bool).Array[1, 5];
		Gen.Select(plots, word.Array[1, 30], Gen.Int[0, 3], Gen.Bool, Gen.Int[0, 3]).Sample(
			chart =>
			{
				var (series, names, axis, horizontal, labels) = chart;
				var source = new System.Text.StringBuilder(labels == 0 ? Config("showDataLabel: true") : "").Append("xychart").Append(horizontal ? " horizontal\n" : "\n");
				source.Append(axis switch
				{
					0 => $"  x-axis \"Place\" [{string.Join(", ", names.Select(n => $"\"{n}\""))}]\n",
					1 => "  x-axis 0 --> 250\n",
					2 => $"  x-axis [{string.Join(", ", names.Select(n => $"\"{n}\""))}]\n  y-axis \"Cups\" -10 --> 300\n",
					_ => "",
				});
				foreach (var (isBar, name, values, labelled) in series)
				{
					source.Append(isBar ? "  bar " : "  line ").Append(name.Length > 0 ? $"\"{name}\" " : "").Append('[');
					source.AppendJoin(", ", values.Select((v, i) => v.ToString(CultureInfo.InvariantCulture) + (labelled && !isBar && i % 4 == 0 ? $" \"{names[i % names.Length]}\"" : "")));
					source.Append("]\n");
				}

				Draw(source.ToString());
			},
			iter: 300);
	}
}
