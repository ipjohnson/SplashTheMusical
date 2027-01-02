using System.Globalization;
using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Figure;

/// <summary>Where <see cref="FigureLanePlacer"/> puts the lanes of a figure, and what a render draws of them.</summary>
public class FigureLanePlacesTests
{
	private const string Coffee = """
		figure
		time 08:00 .. 08:20, tick 5 min
		lane The line: Has ordered, and waits
		  Ada [wait] 08:02 .. 08:10
		  Ben [wait] 08:03 .. 08:12
		  at 08:10 -> The bar: Ada's turn
		  at 08:12 -> The bar: Ben's turn
		lane The bar: Two places
		  Left
		    Cleo 08:01 .. 08:10
		    Ada .. 08:13
		  Right
		    Dan 08:02 .. 08:12
		    Ben .. 08:16

		""";

	/// <summary>Long names and texts, a word that does not break, very short spans beside each other, and three lines at one time.</summary>
	private const string Crowded = """
		figure
		role late = ask: later than what was said
		mark signed for: Needs a name on paper
		time 2027-05-03 08:00 .. 2027-05-05 20:00
		lane The delivery company with its two vans and the depot at the edge of the town: Drives twice each day
		  first delivery attempt [late, signed for] 2027-05-03 10:00 .. 11:30: The driver rings three times and then leaves a card with the number of the depot.
		  parcel goes back to the depot for the night [late] 2027-05-03 18:00 .. 2027-05-04 09:00: It stands in a cage with the other parcels that need a signature.
		    Reason: The value is over 500, so the insurance asks for a name on paper
		    note: The cage is opened at nine
		  second attempt .. 10:15
		  sorted .. 10:20
		  loaded again [late] .. 10:25: By hand.
		  parked .. 10:30: At the gate.
		  fail at 2027-05-03 11:30 -> The reception: a card in the letter box says that a parcel could not be handed over
		  at 2027-05-04 10:15 -> The reception: the driver waits for Internationalisierungsbeauftragte to come down
		  at 2027-05-04 10:15 -> The cellar: a light goes on
		  at 2027-05-04 10:15: seen by nobody
		lane The reception
		  nobody is here because of the public holiday [wait] 2027-05-03 08:00 .. 2027-05-04 08:00
		  opening the letter box [late] 2027-05-04 08:05 .. 08:15: The card is found.
		  signing 2027-05-04 10:15 .. 10:20
		  using what was in the parcel 2027-05-04 10:30 ..
		  at 2027-05-04 12:00 -> The delivery company with its two vans and the depot at the edge of the town: a letter of thanks
		lane The cellar
		  at 2027-05-04 10:15 -> The reception: nobody is here
		  at 2027-05-05 20:00: the end

		""";

	/// <summary>Three panels with and without a break, long words in each place that has some, and a strip of many short parts.</summary>
	private const string CrowdedPanels = """
		figure
		role late = ask: later than what was said
		mark signed for: Needs a name on paper
		time 2027-05-03 08:00 .. 2027-05-05 20:00, tick 6 h
		strip What the recipient of the parcel sees on the page of the delivery company: Each line with its time
		  ordered 2027-05-03 08:00 .. 08:20: By telephone, because the page did not take the number of the house.
		  packed .. 08:25: By hand.
		  sealed [signed for] .. 08:30
		  on its way .. 10:00: In the first van.
		  not delivered [late] .. 2027-05-04 10:15: A card in the letter box says that it could not be handed over.
		    Reason: nobody was there
		  Internationalisierungsbeauftragte .. 10:20: signs for it.
		  delivered .. 2027-05-05 19:50
		  page is closed [late] .. 20:00: No one reads it after this.
		panels: The times at which somebody did something with the parcel
		  2027-05-03 08:00 .. 11:45: From the telephone call to the card in the letter box, with everything that the driver did
		  2027-05-03 11:45 .. 12:00, tick 5 min
		  break: nearly a whole day in which the parcel stood in a cage at the depot, and Internationalisierungsbeauftragte did not call
		  2027-05-04 10:00 .. 2027-05-05 12:00
		lane The delivery company: Drives twice each day
		  first delivery attempt [late, signed for] 2027-05-03 10:00 .. 11:30: The driver rings three times and then leaves a card.
		  waits for the evening [wait] .. 2027-05-04 09:00: In the cage.
		  second attempt 2027-05-04 10:05 .. 10:15
		  sorted .. 10:20
		  loaded again [late] .. 2027-05-05 13:00: By hand.
		  fail at 2027-05-03 11:30 -> The reception: a card in the letter box
		  at 2027-05-03 11:45 -> The reception: the door is shut
		  at 2027-05-04 10:15 -> The reception: the driver waits for Internationalisierungsbeauftragte
		  at 2027-05-04 08:00: seen in no panel
		lane The reception
		  Desk
		    nobody is here [wait] 2027-05-03 08:00 .. 11:45
		    a break .. 11:50: With a sandwich.
		    reading .. 2027-05-05 20:00: A long book.
		  Door: With a bell
		    open 2027-05-04 10:15 ..
		  at 2027-05-05 12:00: the end

		""";

	/// <summary>The figures of the corpus with lanes, without the parts that are not drawn yet, and some more.</summary>
	public static IEnumerable<(string Name, string Source)> Figures()
	{
		foreach (var name in FigureCorpusTests.Cases())
		{
			var source = FigureCorpusTests.Source(name);
			if (source.Contains("\nlane ", StringComparison.Ordinal))
			{
				var document = Cleared((FigureDocument)Mermaid.Default.Parse(source));
				yield return (name, Mermaid.Default.Write(document));
				if (document.Panels is not null)
				{
					document.Panels = null;
					yield return ($"{name} without its panels", Mermaid.Default.Write(document));
				}
			}
		}

		yield return ("coffee", Coffee);
		yield return ("crowded", Crowded);
		yield return ("every part of lanes", LookCases.FigureLanes);
		yield return ("every part of panels", LookCases.FigurePanels);
		yield return ("crowded panels", CrowdedPanels);
	}

	/// <summary>Random figures of lanes, without the parts that are not drawn yet.</summary>
	internal static Gen<FigureDocument> Drawn { get; } = FigureGenerator.Lanes.Select(Cleared);

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void NothingCoversAnotherPart(string name, string source)
	{
		var problems = FigureLayoutCheck.Problems(Place(source).Places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ALineJoinsWhatEndedOrStartedAtItsTime(string name, string source)
	{
		var (document, places) = Place(source);
		var problems = EndsOffTheirBars(document, places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void EverythingTheSourceSaysIsInTheLanesOrUnderThem(string name, string source)
	{
		var (document, places) = Place(source);
		var problems = LeftOut(document, places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void RandomLanesCoverNothingLeaveNothingOutAndJoinTheirBars() =>
		Drawn.Sample(
			document =>
			{
				var (_, places) = Place(document);
				List<string> problems = [.. FigureLayoutCheck.Problems(places), .. LeftOut(document, places), .. EndsOffTheirBars(document, places)];
				problems.Should().BeEmpty($"{Mermaid.Default.Write(document)}\n{string.Join('\n', problems)}");
			},
			iter: 1500);

	/// <summary>The criterion of the lanes: the arrow leaves the bar that ended and reaches the one that started, or the one that it stopped.</summary>
	[VerifyTest]
	public void AnArrowShowsWhatOneLaneStartedOrStoppedInAnother()
	{
		var (_, places) = Place(Coffee);
		Joined(places).Should().Equal(["Ada's turn: Ada of row 1 end -> Ada of row 3 start", "Ben's turn: Ben of row 2 end -> Ben of row 4 start"]);

		var (_, outage) = Place(Figures().First(figure => figure.Name == "night-outage").Source);
		Joined(outage).Should().Contain("the copy is gone: removing the copy of row 4 end -> nothing is free of row 3 end");
		Joined(outage).Should().Contain("nothing is free: nothing is free of row 3 start -> showing an error of row 2 start");
	}

	[VerifyTest]
	public void TheBarsStandToScaleOnTheClock()
	{
		var (_, places) = Place(Coffee);
		var lanes = NotNull(places.Lanes);
		var (left, right) = (lanes.Grid[0].Points[0].X, lanes.Grid[1].Points[0].X);
		var start = TimeSpan.FromHours(8).TotalMilliseconds;
		double X(double time) => left + ((time - start) / TimeSpan.FromMinutes(5).TotalMilliseconds * (right - left));

		lanes.Bars.Should().HaveCount(6);
		foreach (var bar in lanes.Bars)
		{
			bar.Box.X.Should().BeApproximately(X(bar.Span.Start), 0.01, bar.Span.Name);
			bar.Box.Right.Should().BeApproximately(X(NotNull(bar.Span.End)), 0.01, bar.Span.Name);
		}
	}

	[VerifyTest]
	[Row("08:00 .. 08:20, tick 5 min", "08:00|08:05|08:10|08:15")]
	[Row("08:00 .. 08:20:30, tick 10 min", "08:00|08:10")]
	[Row("0 .. 10 min", "0 min|1 min|2 min|3 min|4 min|5 min|6 min|7 min|8 min|9 min")]
	[Row("0 .. 90 s, tick 30 s", "0 s|30 s|60 s")]
	[Row("2027-05-03 12:00 .. 2027-05-04 12:00, tick 6 h", "Monday, May 3, 2027|Tuesday, May 4, 2027|12:00|18:00|00:00|06:00")]
	public void TheClockHasTheTicksOfTheSource(string time, string labels)
	{
		var (_, places) = Place($"figure\ntime {time}\nlane A\n  note: one\n  at {time[..time.IndexOf(" ..", StringComparison.Ordinal)]}: now\n");

		string.Join('|', places.Labels.Where(label => label.Text.Kind is FigureTextKind.Tick or FigureTextKind.ClockHead).OrderByDescending(label => label.Text.Kind).ThenBy(label => label.X).Select(label => FigureLayoutCheck.Text(label.Text))).Should().Be(labels);
	}

	/// <summary>A text stands in its bar, or beside it, or as a number with the text under the picture.</summary>
	[VerifyTest]
	public void ATextStandsInItsBarOrBesideItOrUnderThePicture()
	{
		const string Source = "figure\nrole work = active\ntime 0 .. 100 min, tick 10 min\nlane A\n  Row\n    long enough 0 .. 50: It has room.\n    short 50 .. 52: It stands beside.\n    b 80 .. 81\n    a name without room [work] 81 .. 82: Nowhere to stand.\n    c 82 .. 83\n    last 83 .. 100\n";
		var (_, places) = Place(Source);
		var lanes = NotNull(places.Lanes);
		var bars = lanes.Bars.ToDictionary(bar => bar.Span.Name);

		(bars["long enough"].HoldsName, bars["long enough"].HoldsWords).Should().Be((true, true));
		(bars["short"].HoldsName, bars["short"].HoldsWords).Should().Be((false, false));
		bars["short"].Labels.Should().HaveCount(2);
		bars["short"].Labels[0].X.Should().BeInRange(bars["short"].Box.Right, bars["b"].Box.X);
		bars["a name without room"].Labels.Should().BeEmpty();
		var note = Single(lanes.Notes, note => note.Heading == "a name without room");
		note.Text.Should().Be("work, 81 min to 82 min<br/>Nowhere to stand.");
		var number = lanes.Numbers[lanes.Notes.IndexOf(note)];
		Math.Abs(number.Box.MiddleX - bars["a name without room"].Box.MiddleX).Should().BeLessThan(number.Box.Width * 1.5);

		Texts(Source).Should().Contain("Nowhere to stand.");
	}

	[VerifyTest]
	public void SpansThatOverlapHaveRowsOfTheirOwnAndOneThatFollowsStaysInItsRow()
	{
		var (_, places) = Place("figure\ntime 0 .. 30 min\nlane A\n  one 0 .. 10\n  two 5 .. 15\n  three .. 25\n  four 20 .. 30\n  five 28 .. 30\n");
		var tops = NotNull(places.Lanes).Bars.ToDictionary(bar => bar.Span.Name, bar => bar.Box.Y);

		tops["two"].Should().BeGreaterThan(tops["one"]);
		tops["three"].Should().Be(tops["two"]);
		tops["four"].Should().Be(tops["one"]);
		tops["five"].Should().NotBe(tops["four"]);
	}

	[VerifyTest]
	public void AnOpenEndIsTornAndAWaitIsHatched()
	{
		const string Closed = "figure\ntime 0 .. 30 min\nlane A\n  one 0 .. 10\n  two 12 .. 30\n";
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			int Paths(string source, string @class) => XDocument.Parse(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output }))
				.Descendants().Count(e => e.Name.LocalName == "path" && (string?)e.Attribute("class") == @class);

			(Paths(Closed, "stm-figure-bar"), Paths(Closed, "stm-figure-lane"), Paths(Closed, "stm-tone-hatch"), Paths(Closed, "stm-legend-torn")).Should().Be((0, 0, 0, 0));
			var open = Closed.Replace(".. 30\n", "..\n", StringComparison.Ordinal);
			(Paths(open, "stm-figure-bar"), Paths(open, "stm-figure-lane"), Paths(open, "stm-legend-torn")).Should().Be((1, 0, 1));
			var endless = Closed.Replace("0 .. 30 min", "0 min ..", StringComparison.Ordinal);
			(Paths(endless, "stm-figure-bar"), Paths(endless, "stm-figure-lane"), Paths(endless, "stm-legend-torn")).Should().Be((0, 1, 1));

			// The bar and its entry in the legend.
			Paths(Closed.Replace("two", "two [wait]", StringComparison.Ordinal), "stm-tone-hatch").Should().Be(2);
		}

		var (_, places) = Place(Closed.Replace(".. 30\n", "..\n", StringComparison.Ordinal));
		var lanes = NotNull(places.Lanes);
		lanes.Bars[1].Box.Right.Should().BeGreaterThan(lanes.Grid.Max(line => line.Points[0].X));
	}

	[VerifyTest]
	public void TheLegendHoldsWhatTheLanesUse()
	{
		Legend(LookCases.FigureLanes).Should().Be(
			"Work: someone works on it|Wait: nothing happens until something else does|Needs a form|Fail: something went wrong|Torn edge: runs on past the end of the picture");

		// A wait with a role of its own is hatched in that role's tone.
		Legend("figure\nrole late = ask\nrole spare = good\ntime 0 .. 9 min\nlane A\n  a [late, wait] 1 .. 8\n").Should().Be("Late|Wait: nothing happens until something else does");
		Legend("figure\ntime 0 .. 9 min\nlane A\n  a 1 .. 8\n").Should().Be("");
	}

	/// <summary>A lane with moments alone, a moment with no text and one at each end of the clock.</summary>
	[VerifyTest]
	public void ALaneNeedsNoSpan()
	{
		var (document, places) = Place("figure\ntime 0 .. 30 min\nlane A\n  at 0 -> B\n  at 30: the end of a long day\n  at 15\nlane B\n  at 30 -> A: a word\n");

		FigureLayoutCheck.Problems(places).Should().BeEmpty();
		LeftOut(document, places).Should().BeEmpty();
		NotNull(places.Lanes).Moments.Should().HaveCount(2);
		places.Routes.Count(route => route.Lines[0].HasArrowAtEnd).Should().Be(2);
	}

	/// <summary>The criterion of the panels: the strip is the whole day to scale, and each of the two minutes has a scale of its own.</summary>
	[VerifyTest]
	public void ADayWithTwoBusyMinutesIsToScaleAndOpensThem()
	{
		var (document, places) = Place(FigureCorpusTests.Source("office-lift"));
		var lanes = NotNull(places.Lanes);
		static double At(string time) => TimeSpan.Parse(time, CultureInfo.InvariantCulture).TotalMilliseconds;

		// The strip: 12 hours in one scale, in which the busy minutes are as thin as a line.
		var strip = lanes.Bars.Where(bar => NotNull(document.Strip).Spans.Contains(bar.Span)).ToList();
		strip.Should().HaveCount(5);
		var scale = (strip[4].Box.Right - strip[0].Box.X) / (At("19:00") - At("07:00"));
		strip[2].Box.Right.Should().BeApproximately(strip[0].Box.X + (scale * (At("17:30") - At("07:00"))), 0.01);
		strip[1].Box.Width.Should().BeInRange(1, 4);

		// The panels: each of them draws its two minutes over 60 times as wide.
		lanes.Headers.Should().HaveCount(2);
		foreach (var (from, to) in new[] { ("08:58:20", "08:58:55"), ("17:30:40", "17:31:20") })
		{
			var bar = Single(lanes.Bars, bar => bar.Span.Start == At(from) && bar.Span.End == At(to));
			(bar.Box.Width / (At(to) - At(from))).Should().BeGreaterThan(60 * scale);
		}

		// The marks of a change: the shade from each part of the strip to its panel, and the time between the two.
		lanes.Shades.Should().HaveCount(2);
		for (var i = 0; i < 2; i++)
		{
			var (shade, header) = (lanes.Shades[i], lanes.Headers[i]);
			var busy = strip[(2 * i) + 1].Box;
			((shade.FromLeft + shade.FromRight) / 2).Should().BeApproximately(busy.X + (scale * At("00:01")), 1);
			(shade.ToLeft, shade.ToRight, shade.Bottom).Should().Be((header.X, header.Right, header.Y));
			shade.Top.Should().BeGreaterThan(busy.Bottom);
		}

		lanes.Seams.Should().HaveCount(1);
		lanes.Seams[0].X.Should().BeInRange(lanes.Headers[0].Right, lanes.Headers[1].X);
		var texts = places.Labels.Where(label => label.X > lanes.Headers[0].Right && label.Box.Right < lanes.Headers[1].X && label.Y > lanes.Headers[0].Y).Select(label => FigureLayoutCheck.Text(label.Text)).ToList();
		texts.Should().Equal(["09:00 to 17:30", "8 h 30 min in which nobody waits long"]);
		places.Labels.Select(label => FigureLayoutCheck.Text(label.Text)).Count(text => text.StartsWith("08:58 to 09:00, 2 min, ", StringComparison.Ordinal) && text.EndsWith(" times as wide as above", StringComparison.Ordinal)).Should().Be(1);
	}

	/// <summary>Two panels with no time between them have a zigzag where their scales differ, and none where one scale goes on.</summary>
	[VerifyTest]
	[Row("0 .. 10|10 .. 30", 1)]
	[Row("0 .. 15|15 .. 30", 0)]
	[Row("0 .. 10|break: nothing|20 .. 30", 1)]
	[Row("0 .. 10", 0)]
	public void AZigzagStandsWhereTheClockChanges(string panels, int zigzags)
	{
		var source = $"figure\ntime 0 .. 30 min\npanels:\n  {panels.Replace("|", "\n  ", StringComparison.Ordinal)}\nlane A\n  a 1 .. 9\n  b 21 .. 29\n";
		var (_, places) = Place(source);

		NotNull(places.Lanes).Seams.Should().HaveCount(zigzags);
		places.Labels.Exists(label => FigureLayoutCheck.Text(label.Text) == "the scale changes").Should().Be(panels.Contains("|10", StringComparison.Ordinal));
		Legend(source).Contains("Zigzag: time is left out or the scale changes", StringComparison.Ordinal).Should().Be(zigzags > 0);
	}

	[VerifyTest]
	public void AStripWithoutPanelsStandsOnTheClockOfTheLanes()
	{
		var (_, places) = Place("figure\ntime 0 .. 30 min, tick 5 min\nstrip The order\n  waits [wait] 10 .. 20\n  is made .. 25\nlane A\n  one 10 .. 20\n  two 20 .. 25\n");
		var lanes = NotNull(places.Lanes);
		var bars = lanes.Bars.ToDictionary(bar => bar.Span.Name, bar => bar.Box);

		(bars["waits"].X, bars["waits"].Right, bars["is made"].Right).Should().Be((bars["one"].X, bars["one"].Right, bars["two"].Right));
		bars["waits"].Bottom.Should().BeLessThan(bars["one"].Y);
		(lanes.Shades.Count, lanes.Lenses.Count, lanes.Headers.Count, lanes.Seams.Count).Should().Be((0, 0, 0, 0));
		places.Labels.Count(label => label.Text.Kind == FigureTextKind.Tick).Should().Be(6);
	}

	/// <summary>A strip may be a close look at a part of a panel. The shade then leads to that part alone.</summary>
	[VerifyTest]
	public void AShadeJoinsTheTimesThatTheStripAndAPanelShare()
	{
		var (_, places) = Place("figure\ntime 0 .. 60 min\nstrip The order\n  waits [wait] 5 .. 10\npanels:\n  0 .. 20\n  break: nothing\n  40 .. 60\nlane A\n  one 5 .. 10\n  two 41 .. 50\n");
		var lanes = NotNull(places.Lanes);
		var (strip, one) = (lanes.Bars[0].Box, lanes.Bars[1].Box);

		var shade = Single(lanes.Shades);
		(shade.FromLeft, shade.FromRight, shade.ToLeft, shade.ToRight).Should().Be((strip.X, strip.Right, one.X, one.Right));
		strip.Width.Should().BeGreaterThan(one.Width);
	}

	/// <summary>A span that several panels show has a bar with its name in each, torn where it goes on, and its words once.</summary>
	[VerifyTest]
	public void ASpanIsTornAtTheEdgeOfAPanelAndSaysItsWordsOnce()
	{
		const string Source = "figure\ntime 0 .. 60 min\npanels:\n  0 .. 20\n  break: nothing\n  40 .. 60\nlane A\n  long 10 .. 50: It goes on.\n  whole 0 .. 9\nlane B\n  hidden 25 .. 30\n  fail at 30: nobody sees it\n  at 15: seen\n";
		var (_, places) = Place(Source);
		var lanes = NotNull(places.Lanes);
		var pieces = lanes.Bars.Where(bar => bar.Span.Name == "long").ToList();

		pieces.Select(bar => (bar.IsTornAtStart, bar.IsTornAtEnd)).Should().Equal([(false, true), (true, false)]);
		pieces.Select(bar => bar.Box.Y).Distinct().Should().HaveCount(1);
		pieces.Count(bar => bar.Labels.Exists(label => label.Text.Kind == FigureTextKind.Sentence)).Should().Be(1);
		(pieces[0].Box.Right, pieces[1].Box.X).Should().Be((lanes.Headers[0].Right, lanes.Headers[1].X));
		lanes.Bars.Should().HaveCount(3);
		lanes.Moments.Should().HaveCount(1);

		// Nothing in the picture fails, so the legend does not explain it.
		Legend(Source).Should().Be("Torn edge: goes on past its panel|Zigzag: time is left out or the scale changes");
	}

	/// <summary>Spans that are thinner than a line are drawn wider, and a row of them at the end of a panel stays in it.</summary>
	[VerifyTest]
	[Row("panels:\n  0 .. 20\n  break: nothing\n  40 .. 60\n")]
	[Row("")]
	public void ManyShortSpansAtTheEndStayInTheirPanel(string panels)
	{
		var end = panels.Length > 0 ? 20 : 60;
		var spans = string.Concat(Enumerable.Range(0, 20).Select(i => string.Create(CultureInfo.InvariantCulture, $"    \"{i}\" .. {end - 0.19 + (i * 0.01):0.00}\n")));
		var (_, places) = Place($"figure\ntime 0 .. 60 min\n{panels}lane A\n  Row\n    long 0 .. {(end - 0.2).ToString(CultureInfo.InvariantCulture)}\n{spans}");

		NotNull(places.Lanes).Bars.Should().HaveCount(21);
		FigureLayoutCheck.Problems(places).Should().BeEmpty();
	}

	/// <summary>At the time where one panel ends and the next starts, a line stands in the one where it meets its bars.</summary>
	[VerifyTest]
	[Row("one 5 .. 20", "two 10 .. 20", 0)]
	[Row("one 20 .. 30", "two 20 .. 30", 1)]
	public void AMomentBetweenTwoPanelsStandsWithItsBars(string first, string second, int panel)
	{
		var (_, places) = Place($"figure\ntime 0 .. 60 min\npanels:\n  0 .. 20\n  20 .. 60\nlane A\n  {first}\n  at 20 -> B: a word\nlane B\n  {second}\n");
		var header = NotNull(places.Lanes).Headers[panel];

		Single(places.Routes).Lines[0].Points[0].X.Should().BeInRange(header.X, header.Right);
	}

	/// <summary>The words of a part stand in it, or over it at a line, or under the picture when many short ones are beside each other.</summary>
	[VerifyTest]
	public void TheWordsOfAPartOfTheStripStandInItOrOverItOrUnderThePicture()
	{
		var shorts = string.Concat(Enumerable.Range(0, 20).Select(i => $"  \"part {i}\" .. {51 + i}: Too short for its words.\n"));
		var source = $"figure\ntime 0 .. 1000 min\nstrip The day\n  first part 0 .. 400: It has room.\n  second 400 .. 405: 5 min\n  third part .. 900\nlane A\n  one 0 .. 1000\n";
		var (_, places) = Place(source);
		var bars = NotNull(places.Lanes).Bars.ToDictionary(bar => bar.Span.Name);

		(bars["first part"].HoldsName, bars["first part"].HoldsWords).Should().Be((true, true));
		(bars["second"].HoldsName, bars["second"].HoldsWords).Should().Be((false, false));
		bars["second"].Labels.Should().HaveCount(2);
		bars["second"].Labels.TrueForAll(label => label.Box.Bottom < bars["second"].Box.Y).Should().BeTrue();
		var flag = Single(NotNull(places.Lanes).Flags);
		flag.Points[0].X.Should().BeInRange(bars["second"].Box.X, bars["second"].Box.Right);
		flag.Points[1].Y.Should().Be(bars["second"].Box.Y);

		var (document, many) = Place(source.Replace("  first part 0 .. 400: It has room.\n", "  first 0 .. 50\n" + shorts, StringComparison.Ordinal));
		NotNull(many.Lanes).Notes.Should().NotBeEmpty();
		FigureLayoutCheck.Problems(many).Should().BeEmpty();
		LeftOut(document, many).Should().BeEmpty();
	}

	private static FigureDocument Cleared(FigureDocument document)
	{
		document.Counts.Clear();
		document.Callouts.Clear();
		return document;
	}

	/// <summary>The routes of the moments with both their ends, as the row and the end of the bar that each meets.</summary>
	private static List<string> Joined(FigurePlaces places)
	{
		var bars = NotNull(places.Lanes).Bars;
		var rows = bars.Select(bar => bar.Box.MiddleY).Distinct().Order().ToList();
		string At(FigurePoint point, bool endFirst)
		{
			// Where two bars meet, the line leaves the one that ended and reaches the one that started.
			var near = bars.Where(bar => bar.Box.Y == point.Y || bar.Box.Bottom == point.Y).ToList();
			var (ended, started) = (near.Find(bar => Math.Abs(bar.Box.Right - point.X) < 1), near.Find(bar => Math.Abs(bar.Box.X - point.X) < 1));
			var isEnd = ended is not null && (endFirst || started is null);
			var bar = (isEnd ? ended : started) ?? near.First(bar => bar.Box.X < point.X && bar.Box.Right > point.X);
			return string.Create(CultureInfo.InvariantCulture, $"{bar.Span.Name} of row {rows.IndexOf(bar.Box.MiddleY) + 1} {(isEnd ? "end" : started is null ? "while it runs" : "start")}");
		}

		return [.. places.Routes.Where(route => route.Lines[0].HasArrowAtEnd).Select(route => $"{route.Edge.Text}: {At(route.Lines[0].Points[0], endFirst: true)} -> {At(route.Lines[0].Points[1], endFirst: false)}")];
	}

	/// <summary>The ends of lines that meet no bar although one of their lane ends, starts or runs at their time.</summary>
	private static List<string> EndsOffTheirBars(FigureDocument document, FigurePlaces places)
	{
		var problems = new List<string>();
		var bars = NotNull(places.Lanes).Bars;
		var moments = document.Lanes.SelectMany(lane => lane.Moments.Select(moment => (Lane: lane, Moment: moment))).Where(at => IsShown(document, at.Moment.Time, at.Moment.Time, isSpan: false)).ToList();
		places.Routes.Should().HaveCount(moments.Count);
		for (var i = 0; i < moments.Count; i++)
		{
			var (lane, moment) = moments[i];
			var line = places.Routes[i].Lines[0];
			void Hold(FigureLane at, FigurePoint end)
			{
				var near = at.Rows.SelectMany(row => row.Spans).Where(span => span.Start <= moment.Time && (span.End is not { } last || last >= moment.Time)).ToHashSet();

				// Where two panels meet, the line stands in one of them and meets the bars of that one.
				var panel = NotNull(places.Lanes).Headers.Find(header => header.X <= line.Points[0].X && header.Right >= line.Points[0].X);
				var drawn = bars.Where(bar => near.Contains(bar.Span) && (panel.Width == 0 || (bar.Box.X >= panel.X && bar.Box.Right <= panel.Right))).ToList();
				var exact = drawn.Where(bar => bar.Span.Start == moment.Time || bar.Span.End == moment.Time).ToList();
				var mine = exact.Count > 0 ? exact : drawn;
				if (mine.Count > 0 && !mine.Exists(bar => bar.Box.Y == end.Y || bar.Box.Bottom == end.Y))
				{
					problems.Add($"the line of '{moment.Text}' at {moment.Time} ends off the bars of '{at.Name.Text}'");
				}
			}

			if (moment.Target is { } target)
			{
				Hold(lane, line.Points[0]);
				Hold(document.Lanes.First(other => other.Name.Text == target), line.Points[1]);
			}
		}

		return problems;
	}

	/// <summary>The names and the texts that are neither in the lanes nor under them.</summary>
	private static List<string> LeftOut(FigureDocument document, FigurePlaces places)
	{
		var lanes = NotNull(places.Lanes);
		var shown = places.Labels.Select(label => FigureLayoutCheck.Text(label.Text))
			.Concat(places.Routes.SelectMany(route => route.Chips).Select(chip => FigureLayoutCheck.Text(chip.Label.Text)))
			.Select(Bare).ToList();
		var missing = new List<string>();
		void Hold(string? text, string within, List<string> places)
		{
			if (FigureTexts.Plain(text) is { } plain && !string.IsNullOrWhiteSpace(plain) && !places.Exists(shown => shown.Contains(Bare(plain), StringComparison.Ordinal)))
			{
				missing.Add($"'{plain}' of {within} is not shown");
			}
		}

		foreach (var lane in document.Lanes)
		{
			Hold(lane.Sentence, lane.Name.Text, shown);
			lane.Notes.ForEach(note => Hold(note, lane.Name.Text, shown));
			lane.Rows.ForEach(row => Hold(row.Words, lane.Name.Text, shown));
			lane.Moments.Where(moment => IsShown(document, moment.Time, moment.Time, isSpan: false)).ToList().ForEach(moment => Hold(moment.Text, lane.Name.Text, shown));
			lane.Rows.SelectMany(row => row.Spans).Where(span => IsShown(document, span.Start, span.End ?? double.PositiveInfinity, isSpan: true)).ToList().ForEach(HoldSpan);
		}

		void HoldSpan(FigureSpan span)
		{
			var bars = lanes.Bars.Where(bar => ReferenceEquals(bar.Span, span)).ToList();
			bars.Should().NotBeEmpty(span.Name);
			var said = bars.SelectMany(bar => bar.Labels).Select(label => Bare(FigureLayoutCheck.Text(label.Text))).ToList();
			var notes = lanes.Notes.Where(note => Bare(FigureTexts.Plain(note.Heading)!) == Bare(span.Name)).ToList();
			notes.ForEach(note => said.Add(Bare(FigureTexts.Plain(note.Text)!)));
			if (notes.Count == 0 && !bars.TrueForAll(bar => bar.Labels.Exists(label => label.Text.Kind == FigureTextKind.Span)))
			{
				missing.Add($"the name '{span.Name}' is not shown at each of its bars");
			}

			Hold(span.Block.Sentence, span.Name, said);
			span.Block.Rows.ForEach(row => Hold(row.Heading is { } heading ? $"{heading}: {row.Text}" : row.Text, span.Name, said));
			span.Block.Notes.ForEach(note => Hold(note, span.Name, said));
		}

		if (document.Strip is { } strip)
		{
			Hold(strip.Name.Text, "the strip", shown);
			Hold(strip.Sentence, "the strip", shown);
			strip.Spans.ForEach(HoldSpan);
		}

		Hold(document.Panels?.Heading, "the panels", shown);
		foreach (var panel in document.Panels?.Panels ?? [])
		{
			Hold(panel.Words, "a panel", shown);
			Hold(panel.Break, "a break", shown);
		}

		return missing;
	}

	/// <summary>Whether a panel shows a span or a moment, which each does in a figure without panels.</summary>
	private static bool IsShown(FigureDocument document, double start, double end, bool isSpan) =>
		document.Panels is not { } panels || panels.Panels.Exists(panel => isSpan ? start < panel.End && end > panel.Start : start <= panel.End && end >= panel.Start);

	/// <summary>A text without its spaces, and without the signs of code and bold words, which a heading and its text may pair in two ways.</summary>
	private static string Bare(string text) => string.Concat(text.Where(character => !char.IsWhiteSpace(character) && character is not '`' and not '*'));

	private static List<string> Texts(string source) => [.. XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Where(e => e.Name.LocalName == "text").Select(e => e.Value)];

	private static (FigureDocument Document, FigurePlaces Places) Place(string source) => Place((FigureDocument)Mermaid.Default.Parse(source));

	private static (FigureDocument Document, FigurePlaces Places) Place(FigureDocument document)
	{
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited);
		return (document, FigureLanePlacer.Place(document, NotNull(document.Clock), context));
	}

	private static string Legend(string source) => string.Join('|', XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-legend").Select(e => e.Value));
}
