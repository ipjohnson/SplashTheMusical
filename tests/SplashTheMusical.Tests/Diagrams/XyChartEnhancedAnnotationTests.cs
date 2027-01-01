using System.Globalization;
using System.Text;
using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The targets, the events, the callouts and the notes of an XY chart in the enhanced layout. Each drawing is checked as
/// those of <see cref="XyChartEnhancedTests"/> are, so <see cref="XyChartPicture.AnnotationProblems"/> holds the places.
/// </summary>
public class XyChartEnhancedAnnotationTests
{
	private const string Checkout = """
		%% @target 500: Under half a second
		%% @event Apr: The fraud check starts
		%% @event Jul: The fraud check moves to a queue
		xychart-beta
		    x-axis [Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep]
		    y-axis "ms" 0 --> 900
		    %% @callout max: Every order waited
		    %% @callout last
		    line "Web shop" [420, 450, 480, 610, 790, 840, 520, 410, 380]
		""";

	private static XyChartPicture Draw(string source) => XyChartEnhancedTests.Draw(source);

	[VerifyTest]
	public void ATargetIsADashedLineAtItsValueWithItsWordsAtItsEnd()
	{
		var picture = Draw(Checkout);

		var target = picture.Targets.Single();
		picture.ValueAt(target.Points[0].Y, false)!.Value.Should().BeInRange(499, 501);
		target.Points[0].X.Should().Be(picture.Grid[0].Points[0].X);
		picture.Root.Descendants().Single(e => (string?)e.Attribute("class") == "stm-xy-target").Attribute("stroke-dasharray").Should().NotBeNull();
		picture.Texts.Single(t => t.Name == "stm-xy-target-text").Left.Should().BeGreaterThan(picture.Lines[0].Points[^1].X);
		picture.Words("stm-xy-series").Should().Equal(["Web shop"]);
	}

	[VerifyTest]
	public void AnEventIsAThinLineAtItsPlaceWithItsWordsOverThePlot()
	{
		var picture = Draw(Checkout);

		picture.Events.Select(e => e.Points[^1].X).Should().Equal([picture.Lines[0].Points[3].X, picture.Lines[0].Points[6].X]);
		var words = picture.Texts.Where(t => t.Name == "stm-xy-event-text").ToList();
		words.Should().HaveCount(2);
		words.Max(w => w.Bottom).Should().BeLessThan(picture.Grid.Min(g => g.Points[0].Y));
		words[0].Right.Should().BeLessThan(words[1].Left);
	}

	[VerifyTest]
	public void ACalloutIsADotWithItsNumberAndItsText()
	{
		var picture = Draw(Checkout);

		picture.Dots.Select(d => (d.X, d.Y)).Should().Equal([picture.Lines[0].Points[5], picture.Lines[0].Points[8]]);
		picture.Words("stm-xy-called").Should().Equal(["840", "380"]);
		picture.Words("stm-xy-callout").Should().Equal(["Every order waited"]);
		picture.Word("Every order waited").Top.Should().BeGreaterThan(picture.Word("840").Top);
		picture.Marks.Should().Be(0);
	}

	[VerifyTest]
	public void EveryKindOfCalloutFindsItsValue()
	{
		const string Chart = "xychart\n  x-axis [a, b, \"max\", d, e]\n  %% @callout {0}\n  line [5, 9, 3, 9, 7]\n";
		foreach (var (place, index) in new[] { ("max", 1), ("min", 2), ("first", 0), ("last", 4), ("\"max\"", 2), ("d", 3) })
		{
			var picture = Draw(Chart.Replace("{0}", place, StringComparison.Ordinal));
			picture.Dots.Select(d => (d.X, d.Y)).Should().Equal([picture.Lines[0].Points[index]]);
		}

		var numbers = Draw("xychart\n  x-axis 10 --> 20\n  %% @callout 15: Half way\n  line [1, 2, 3]\n");
		numbers.Dots[0].X.Should().Be(numbers.Lines[0].Points[1].X);
		Draw("xychart\n  %% @callout 2\n  bar [1, 2, 3]\n").Dots.Should().HaveCount(1);
	}

	[VerifyTest]
	public void CalloutsOfOneValueShareItsDotAndItsNumber()
	{
		var picture = Draw("xychart\n  x-axis [a, b]\n  %% @callout max: The most\n  %% @callout last\n  %% @callout b: The end\n  line [1, 2]\n");

		picture.Dots.Should().HaveCount(1);
		picture.Words("stm-xy-called").Should().Equal(["2"]);
		picture.Words("stm-xy-callout").Should().Equal(["The most|The end"]);
	}

	[VerifyTest]
	public void ACalloutBelongsToTheSeriesUnderIt()
	{
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			var picture = Draw($"{type}\n  x-axis [a, b, c]\n  bar \"One\" [3, 2, 1]\n  %% @callout b: Here\n  bar \"Two\" [4, 5, -6]\n  %% @callout min\n  bar \"Three\" [4, 5, -6]\n  line \"Plan\" [4, 4, 4]\n");

			picture.Dots.Should().HaveCount(2);
			picture.Dots[0].Color.Should().Be(picture.Bar("bar:5").Stroke);
			picture.Words("stm-xy-called").Should().Equal(["5", "-6"]);
		}
	}

	[VerifyTest]
	public void AValueThatIsCalledOutIsNotWrittenTwice()
	{
		var picture = Draw(XyChartEnhancedTests.Config("showDataLabel: true") + "%% @event b: It rains\nxychart\n  x-axis [a, b, c]\n  %% @callout max\n  bar [30, 20, 40]\n");

		// The line of the event is interrupted by the value of its bar, and by nothing else.
		picture.Words("stm-xy-data").Should().Equal(["30", "20"]);
		picture.Words("stm-xy-called").Should().Equal(["40"]);
	}

	[VerifyTest]
	public void TheValueAxisHasRoomForATargetOutsideTheData()
	{
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			Draw($"%% @target 180: Far over\n%% @target -40: Far under\n{type}\n  x-axis [a, b]\n  bar [5, 9]\n").Targets.Should().HaveCount(2);
			Draw($"%% @target 180: Over the range\n{type}\n  x-axis [a, b]\n  y-axis 0 --> 100\n  line [5, 9]\n").Targets.Should().HaveCount(1);
			Draw($"%% @target 8: Turned round\n{type}\n  x-axis [a, b]\n  y-axis 10 --> 0\n  line [5, 9]\n").Targets.Should().HaveCount(1);
		}
	}

	[VerifyTest]
	public void AHorizontalChartHasItsEventsAtTheRightAndItsTargetsUnderTheRows()
	{
		var picture = Draw(Checkout.Replace("xychart-beta", "xychart-beta horizontal", StringComparison.Ordinal));

		var right = picture.Grid.Max(g => g.Points[0].X);
		picture.Texts.Where(t => t.Name == "stm-xy-event-text").Min(t => t.Left).Should().BeGreaterThan(right);
		picture.Texts.Single(t => t.Name == "stm-xy-target-text").Top.Should().BeGreaterThan(picture.Lines[0].Points[^1].Y);
		picture.Events.All(e => e.Points[0].Y == e.Points[1].Y).Should().BeTrue();
		picture.Targets.All(t => t.Points[0].X == t.Points[1].X).Should().BeTrue();
	}

	[VerifyTest]
	public void WordsThatWouldMeetMoveApart()
	{
		var targets = Draw("%% @target 50: Good\n%% @target 51: Better\n%% @target 52: Best\nxychart\n  x-axis [a, b]\n  line \"Cups\" [10, 51]\n");
		targets.Words("stm-xy-target-text").Should().HaveCount(3);
		targets.Marks.Should().Be(0);

		var events = Draw("%% @event b: It rains\n%% @event b: It stops\n%% @event c: The sun is out\nxychart\n  x-axis [a, b, c, d, e, f, g, h, i, j]\n  line [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]\n");
		events.Words("stm-xy-event-text").Should().HaveCount(3);
		events.Marks.Should().Be(0);
	}

	[VerifyTest]
	public void WordsWithoutRoomHaveANumberInTheOrderOfTheAxis()
	{
		var source = string.Concat(Enumerable.Range(1, 20).Reverse().Select(i => $"%% @event {i}: The lock at mile {i} is opened\n")) + $"xychart\n  line [{string.Join(", ", Enumerable.Range(1, 20))}]\n";
		var picture = Draw(source);

		picture.Marks.Should().BeGreaterThan(20);
		var frame = picture.Texts.Where(t => t.Name.StartsWith("stm-frame", StringComparison.Ordinal)).Select(t => string.Join(' ', t.Lines)).ToList();
		frame.Should().Contain("1");
		var places = frame.Where(f => int.TryParse(f, out _)).Select(f => int.Parse(f, CultureInfo.InvariantCulture)).ToList();
		places.Should().Equal(places.Order().ToList());

		var text = string.Join(' ', Enumerable.Repeat("a text that goes on and on", 12));
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			var longer = Draw($"%% @target 5: {text}\n%% @event b: {text}\n{type}\n  x-axis [a, b, c]\n  %% @callout b: {text} {text}\n  line [3, 6, 9]\n");
			longer.Words("stm-xy-target-text").Should().BeEmpty();
			longer.Words("stm-xy-event-text").Should().BeEmpty();
			longer.Marks.Should().BeGreaterThan(3);
		}
	}

	[VerifyTest]
	public void AnEventStandsAtAnyNumberOfTheAxis()
	{
		foreach (var type in new[] { "xychart", "xychart horizontal" })
		{
			foreach (var kind in new[] { "line", "bar" })
			{
				Draw($"%% @event 12.5: It rains\n{type}\n  x-axis 10 --> 20\n  {kind} [1, 2, 3]\n").Events.Should().HaveCount(1);
				Draw($"%% @event 12.5: It rains\n{type}\n  x-axis 20 --> 10\n  {kind} [1, 2, 3]\n").Events.Should().HaveCount(1);
				Draw($"%% @event 10: It rains\n{type}\n  x-axis 10 --> 10\n  {kind} [1, 2, 3]\n").Events.Should().HaveCount(1);
			}

			// The one value of a bar chart stands in the middle, so the axis has no place for another number.
			var alone = Draw($"%% @event 15: It rains\n{type}\n  x-axis 10 --> 20\n  bar [7]\n");
			alone.Events.Should().BeEmpty();
			alone.Words("stm-frame-note-heading").Should().Equal(["15"]);
		}
	}

	[VerifyTest]
	public void ANoteAboveASeriesStandsUnderTheChartWithItsName()
	{
		var picture = Draw("xychart\n  %% @note Counted by hand\n  x-axis \"Day\" [a, b]\n  %% @note The pump stood still on b.\n  line \"North\" [1, 2]\n  %% @note Source: The old log\n  line \"South\" [2, 1]\n");

		picture.Words("stm-frame-note-heading").Should().Equal(["Day", "North", "Source"]);
	}

	[VerifyTest]
	public void AnAnnotationWithAWarningDrawsNothing()
	{
		var picture = Draw("%% @target high: No number\n%% @event z: No category\nxychart\n  x-axis [a, b]\n  %% @callout z\n  %% @callout b\n  line [1]\n");

		(picture.Targets.Count + picture.Events.Count + picture.Dots.Count).Should().Be(0);

		// A document that no source was read into has had no check.
		var document = (XyChartDocument)new Mermaid().Parse("xychart\n  x-axis [a, b]\n  line [1]\n")!;
		document.DiagramAnnotations = [new("target", "high: No number"), new("target", "1e999: Too far"), new("event", "z: No category"), new("event", "a")];
		document.Statements[1].Annotations = [new("callout", "z"), new("callout", "b"), new("callout", "a:")];
		var host = XyChartEnhancedTests.HostOf(EnhancedXyChartLook.Instance);
		new XyChartPicture(host.RenderSvg(document)).Problems().Should().BeEmpty();
	}

	[VerifyTest]
	public void ASparklineWithACalloutHasItsNumber()
	{
		const string Spark = "xychart\n  {0}line [5000, 9000, 7500]\n";
		var config = XyChartEnhancedTests.Config("width: 200|height: 60");
		Draw(config + Spark.Replace("{0}", "%% @callout last\n  ", StringComparison.Ordinal)).Words("stm-xy-called").Should().Equal(["7500"]);
		Draw("%% @look enhanced-xychart\n" + Spark.Replace("{0}", "", StringComparison.Ordinal).Replace("xychart\n", "%%{init: {\"xyChart\": {\"width\": 200, \"height\": 60}}}%%\nxychart\n", StringComparison.Ordinal)).Texts.Should().BeEmpty();
	}

	[VerifyTest]
	public void EveryLookDrawsTheAnnotations()
	{
		foreach (var look in StmLook.All)
		{
			var host = XyChartEnhancedTests.HostOf(new EnhancedXyChartLook("enhanced-" + look.Name, look));
			XyChartEnhancedTests.Draw(Checkout + "\n    bar [100, 900, 200, 300, 600, 200, 700, 800, 900]\n", host, look.Background).Targets.Should().HaveCount(1, look.Name);
		}
	}

	/// <summary>The checks of <see cref="XyChartPicture"/> find a part that is moved off its value, or a text onto something.</summary>
	[VerifyTest]
	public void ThePictureTellsAPartThatIsNotInItsPlace()
	{
		var document = (XyChartDocument)new Mermaid().Parse(Checkout)!;
		var svg = XyChartEnhancedTests.HostOf(EnhancedXyChartLook.Instance).RenderSvg(document);
		var target = new XyChartPicture(svg).Targets[0].Points[0].Y;
		var point = new XyChartPicture(svg).Lines[0].Points[3];
		List<string> Moved(Action<XElement> move, string type)
		{
			var root = XDocument.Parse(svg);
			move(root.Descendants().First(e => (string?)e.Attribute("class") == type));
			var picture = new XyChartPicture(root.ToString(SaveOptions.DisableFormatting));
			return [.. picture.Problems(), .. picture.AnnotationProblems(document, XyChartDb.From(document, null))];
		}

		static void Shift(XElement element, string name, double by) =>
			element.SetAttributeValue(name, (double.Parse((string)element.Attribute(name)!, CultureInfo.InvariantCulture) + by).ToString(CultureInfo.InvariantCulture));
		static void ShiftPath(XElement path, double x, double y) => path.SetAttributeValue("d", string.Concat(((string)path.Attribute("d")!).Split(['M', 'L'], StringSplitOptions.RemoveEmptyEntries)
			.Select((p, i) => p.Split(',').Select(n => double.Parse(n, CultureInfo.InvariantCulture)).ToList() is var at ? string.Create(CultureInfo.InvariantCulture, $"{(i == 0 ? 'M' : 'L')}{at[0] + x},{at[1] + y}") : "")));
		static void Put(XElement text, double x, double y)
		{
			text.SetAttributeValue("x", x.ToString(CultureInfo.InvariantCulture));
			text.SetAttributeValue("y", y.ToString(CultureInfo.InvariantCulture));
		}

		Moved(_ => { }, "stm-xy-target").Should().BeEmpty();
		string.Join('\n', Moved(e => ShiftPath(e, 0, 5), "stm-xy-target")).Should().Contain("No line is at the target");
		string.Join('\n', Moved(e => ShiftPath(e, 5, 0), "stm-xy-event")).Should().Contain("No line is at the event");
		string.Join('\n', Moved(e => Shift(e, "cy", 5), "stm-xy-dot")).Should().Contain("No dot is at the callout");
		string.Join('\n', Moved(e => Shift(e, "cx", 5), "stm-xy-dot")).Should().Contain("No dot is at the callout");
		string.Join('\n', Moved(e => e.Remove(), "stm-xy-target-text")).Should().Contain("does not reach its words");
		string.Join('\n', Moved(e => Put(e, 200, target + 4), "stm-xy-target-text")).Should().Contain("is over stm-xy-target");
		string.Join('\n', Moved(e => Put(e, point.X, target + 50), "stm-xy-event-text")).Should().Contain("is over stm-xy-event");
		string.Join('\n', Moved(e => Put(e, point.X, point.Y), "stm-xy-called")).Should().Contain("is over line:1");
	}

	[VerifyTest]
	public void NoChartHasAnAnnotationOffItsPlaceOrOverSomething()
	{
		string[] texts = ["Now", "The bridge opens", "Every seat is taken on the morning boat", "A much longer text that says what happened, who saw it and what the harbour did about it in the weeks after that", "settlement_of_orders_of_the_whole_year_2031"];
		string[] names = ["Jan", "Harbour", "North district", "The reading room on the market square", "八月", "W"];
		Gen.Int[0, int.MaxValue].Sample(
			seed =>
			{
				var random = new Random(seed);
				string Text() => texts[random.Next(texts.Length)];
				string Number(double value) => value.ToString(CultureInfo.InvariantCulture);
				var count = random.Next(1, 25);
				var ranged = random.Next(3) == 0;
				var source = new StringBuilder(random.Next(4) == 0 ? XyChartEnhancedTests.Config("showDataLabel: true") : "");
				for (var i = random.Next(5); i > 0; i--)
				{
					source.Append(CultureInfo.InvariantCulture, $"%% @target {Number(random.Next(-100, 1200) / 2.0)}: {Text()}\n");
				}

				for (var i = random.Next(7); i > 0; i--)
				{
					source.Append(CultureInfo.InvariantCulture, $"%% @event {(ranged ? Number(random.Next(0, 501) / 2.0) : $"\"{names[0]} {random.Next(count)}\"")}: {Text()}\n");
				}

				source.Append(random.Next(2) == 0 ? "xychart\n" : "xychart horizontal\n");
				source.Append(ranged ? "  x-axis 0 --> 250\n" : $"  x-axis [{string.Join(", ", Enumerable.Range(0, count).Select(i => $"\"{names[i == 0 ? 0 : random.Next(names.Length)]} {i}\""))}]\n");
				source.Append(random.Next(3) == 0 ? "  y-axis \"Cups\" 0 --> 300\n" : "");
				for (var i = random.Next(1, 5); i > 0; i--)
				{
					foreach (var place in new[] { "max", "min", "first", "last" }.Where(_ => random.Next(3) == 0))
					{
						source.Append(CultureInfo.InvariantCulture, $"  %% @callout {place}{(random.Next(2) == 0 ? "" : ": " + Text())}\n");
					}

					source.Append(random.Next(2) == 0 ? "  bar " : "  line ").Append(random.Next(2) == 0 ? $"\"{names[random.Next(names.Length)]}\" " : "");
					source.Append('[').AppendJoin(", ", Enumerable.Range(0, count).Select(_ => Number(random.Next(-40, 900) / 2.0))).Append("]\n");
				}

				// A category that the chart does not have is a warning, and its event is not drawn.
				Draw(source.ToString());
			},
			iter: 300);
	}
}
