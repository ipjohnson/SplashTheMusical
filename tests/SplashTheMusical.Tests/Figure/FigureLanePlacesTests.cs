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

	/// <summary>The figures of the corpus with lanes, without the parts that are not drawn yet, and two more.</summary>
	public static IEnumerable<(string Name, string Source)> Figures()
	{
		foreach (var name in FigureCorpusTests.Cases())
		{
			var source = FigureCorpusTests.Source(name);
			if (source.Contains("\nlane ", StringComparison.Ordinal))
			{
				yield return (name, Mermaid.Default.Write(Cleared((FigureDocument)Mermaid.Default.Parse(source))));
			}
		}

		yield return ("coffee", Coffee);
		yield return ("crowded", Crowded);
		yield return ("every part of lanes", LookCases.FigureLanes);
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
		Joined(outage).Should().Contain("the copy is gone: removing the copy of row 3 end -> nothing is free of row 2 end");
		Joined(outage).Should().Contain("nothing is free: nothing is free of row 2 start -> showing an error of row 1 start");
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

	private static FigureDocument Cleared(FigureDocument document)
	{
		(document.Strip, document.Panels) = (null, null);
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
		var moments = document.Lanes.SelectMany(lane => lane.Moments.Select(moment => (Lane: lane, Moment: moment))).ToList();
		places.Routes.Should().HaveCount(moments.Count);
		for (var i = 0; i < moments.Count; i++)
		{
			var (lane, moment) = moments[i];
			var line = places.Routes[i].Lines[0];
			void Hold(FigureLane at, FigurePoint end)
			{
				var near = at.Rows.SelectMany(row => row.Spans).Where(span => span.Start <= moment.Time && (span.End is not { } last || last >= moment.Time)).ToHashSet();
				var exact = near.Where(span => span.Start == moment.Time || span.End == moment.Time).ToHashSet();
				var mine = bars.Where(bar => (exact.Count > 0 ? exact : near).Contains(bar.Span)).ToList();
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
			lane.Moments.ForEach(moment => Hold(moment.Text, lane.Name.Text, shown));
			foreach (var span in lane.Rows.SelectMany(row => row.Spans))
			{
				var bar = Single(lanes.Bars, bar => ReferenceEquals(bar.Span, span));
				var said = bar.Labels.Select(label => Bare(FigureLayoutCheck.Text(label.Text))).ToList();
				foreach (var note in lanes.Notes.Where(note => Bare(FigureTexts.Plain(note.Heading)!) == Bare(span.Name)))
				{
					said.Add(Bare(span.Name));
					said.Add(Bare(FigureTexts.Plain(note.Text)!));
				}

				if (!said.Contains(Bare(span.Name)))
				{
					missing.Add($"the name '{span.Name}' is not shown");
				}

				Hold(span.Block.Sentence, span.Name, said);
				span.Block.Rows.ForEach(row => Hold(row.Heading is { } heading ? $"{heading}: {row.Text}" : row.Text, span.Name, said));
				span.Block.Notes.ForEach(note => Hold(note, span.Name, said));
			}
		}

		return missing;
	}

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
