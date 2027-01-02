using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Figure;

/// <summary>A figure's <c>stages:</c>, <c>track</c> and <c>table:</c>: what a read keeps, each problem, and where <see cref="FigureTrackPlacer"/> puts them.</summary>
public class FigureTracksTests
{
	// Lines 1 to 17. The cases put their lines after it, under the second track, from line 18 on.
	private const string Start = """
		figure Two ways
		role work = active
		stages:
		  Before
		    packed
		    collected
		  sorted
		  carried
		  handed over
		track One: The long way.
		  packed [work]
		  collected
		  sorted
		  carried
		  handed over [end]
		track Two: The short way.
		  packed as boxed up

		""";

	/// <summary>Long names, long words, lines that cross, and something beside two stages, one of them an end.</summary>
	private const string Crowded = """
		figure
		role work = active: a role
		mark registered letter: signed for
		kind refund = other: money goes back
		stages: What an application has to pass before it is over
		  The preliminary administrative examination: Everything before anyone decides
		    received and registered in the incoming correspondence: With a stamp
		    completeness examination
		  Decision
		    Verwaltungsvorschriftenprüfung: A word that does not break
		    decided by the committee
		  archived
		track The ordinary procedure with every examination: It goes through every office.
		  received and registered in the incoming correspondence [work, registered letter]: The clerk writes the day, the hour and the number of pages down.
		    Takes: a day
		    note: The register is open on Tuesdays.
		  completeness examination [work]: The clerk counts the forms.
		  beside completeness examination as waiting for missing documents [wait, registered letter]: The applicant has thirty days to send them, and after that the application is refused.
		  Verwaltungsvorschriftenprüfung [work]: Three offices read it.
		  decided by the committee as decided by seven members: In public.
		  archived [end]: For thirty years.
		  fail decided by seven members -> received and registered in the incoming correspondence: the committee wants new plans
		  fail Verwaltungsvorschriftenprüfung -> completeness examination: a form is out of date
		  refund archived -> Verwaltungsvorschriftenprüfung: too much was paid
		  decided by seven members -> completeness examination: adjourned, and at most four times
		  completeness examination -> completeness examination: counted again by a colleague
		  completeness examination -> archived: nobody wants it any more
		track Simplified: No committee.
		  completeness examination: A machine counts.
		  beside completeness examination as refused [end]: No letter follows.
		  decided by the committee as approved by the computer
		table: The comparison in words, with a heading that is long
		  How long the whole procedure takes: Between four and nine months | `a minute` and **no more**

		""";

	public static IEnumerable<(string Name, string Source)> Cases() =>
		FigureCorpusTests.Cases().Select(name => (Name: name, Source: FigureCorpusTests.Source(name))).Where(item => item.Source.Contains("\ntrack ", StringComparison.Ordinal));

	public static IEnumerable<(string Name, string Source)> Figures() => Cases().Append(("crowded", Crowded));

	[VerifyTest]
	public void AReadKeepsWhatTheSourceSaid()
	{
		var (document, problems) = FigureReaderTests.Parse("""
			figure
			mark cold: In the cold
			table: In words
			  It takes: 1 day | `a | b` | 2|3
			track One: First.
			  fail sent as post -> in: no one is home, 2 times at most
			  in [cold]: Comes in.
			    Takes: a day
			    note: Or two.
			  beside in as parked [wait]: No room.
			  "sent as post" as `post`: Goes out.
			track `two`: Second.
			  out
			track Three: Third.
			  in
			  out
			  out -> in
			stages: What they pass
			  in: The door
			  Later: After noon
			    "sent as post"
			    out
			""");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		figure.Stages!.Heading.Should().Be("What they pass");
		string.Join('|', figure.Stages.Stages.Select(stage => $"{stage.Name.Text}: {stage.Words} ({string.Join(", ", stage.Stages.Select(held => held.Name.Text))})")).Should().Be("in: The door ()|Later: After noon (sent as post, out)");
		string.Join('|', figure.Tracks.Select(track => $"{track.Name.Text} {track.Name.Code}: {track.Sentence}")).Should().Be("One False: First.|two True: Second.|Three False: Third.");

		var one = figure.Tracks[0];
		string.Join('|', one.Stations.Select(station => $"{station.Stage} = {station.Block.Display}: {station.Block.Sentence}")).Should().Be("in = in: Comes in.|sent as post = post: Goes out.");
		one.Stations[0].Block.Marks.Should().Equal(["cold"]);
		(one.Stations[0].Block.Rows[0].Heading, one.Stations[0].Block.Notes[0]).Should().Be(("Takes", "Or two."));
		(one.Stations[0].Beside!.Display, one.Stations[0].Beside!.Wait, one.Stations[0].Beside!.Sentence).Should().Be(("parked", true, "No room."));
		one.Stations[1].Block.Names[0].Code.Should().BeTrue();
		(one.Edges[0].Kind, one.Edges[0].Text).Should().Be(("fail", "no one is home, 2 times at most"));
		figure.Table!.Heading.Should().Be("In words");
		figure.Table.Rows[0].Cells.Should().Equal(["1 day", "`a | b`", "2|3"]);
		RoundTripPropertyTests.AssertRoundTrips(figure);
	}

	/// <summary>The criterion of the arrangement: along a row, a track has the stage, or its thin line passes it, or it has ended.</summary>
	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ARowShowsWhichTracksHaveTheStageAndWhichPassItBy(string name, string source)
	{
		var (document, places) = Place(source);
		var tracks = NotNull(places.Tracks);
		var placed = tracks.Stations.ToDictionary(station => station.Card.Block, station => station.Box);
		foreach (var stage in document.Stages!.InOrder().Select(stage => stage.Name.Text))
		{
			var label = places.Labels.First(label => label.Text.Kind == FigureTextKind.Stage && FigureLayoutCheck.Text(label.Text) == stage).Box;
			var inRow = document.Tracks.SelectMany(track => track.Stations).Where(station => station.Stage == stage).Select(station => placed[station.Block]).ToList();
			inRow.Select(box => (box.Y, box.Height)).Distinct().Should().HaveCount(1, $"{name}: {stage} is one row");
			label.MiddleY.Should().BeInRange(inRow[0].Y, inRow[0].Bottom, $"{name}: {stage} is named in its row");
			for (var i = 0; i < document.Tracks.Count; i++)
			{
				var track = document.Tracks[i];
				var header = tracks.Headers[i];
				var thin = tracks.Lines.Count(line => line.Passes && IsIn(line.Stroke, header) && line.Stroke.Points[0].Y < inRow[0].Y && line.Stroke.Points[1].Y > inRow[0].Bottom);
				var has = track.Stations.Exists(station => station.Stage == stage);
				var hasEnded = !has && track.Stations[^1].Block.End && placed[track.Stations[^1].Block].Y < inRow[0].Y;
				thin.Should().Be(has || hasEnded ? 0 : 1, $"{name}: {stage} in {track.Name.Text}");
			}
		}
	}

	/// <summary>A line between two stages of a track that it has one after the other is heavy, and every other one is thin.</summary>
	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ALineIsThinWhereItPassesAStage(string name, string source)
	{
		var (document, places) = Place(source);
		var order = document.Stages!.InOrder().ConvertAll(stage => stage.Name.Text);
		var lines = new Queue<FigureTrackLine>(places.Tracks!.Lines);
		foreach (var track in document.Tracks)
		{
			var before = -1;
			foreach (var at in track.Stations.Select(station => order.IndexOf(station.Stage)))
			{
				lines.Dequeue().Passes.Should().Be(at != before + 1, $"{name}: {track.Name.Text} to {order[at]}");
				before = at;
			}

			if (before < order.Count - 1 && !track.Stations[^1].Block.End)
			{
				lines.Dequeue().Stroke.HasArrowAtEnd.Should().BeFalse($"{name}: {track.Name.Text} goes on past the last stages");
			}
		}

		lines.Should().BeEmpty(name);
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ATrackIsAColumnAndTheTableUsesIt(string name, string source)
	{
		var (document, places) = Place(source);
		var tracks = NotNull(places.Tracks);
		tracks.Headers.Should().HaveCount(document.Tracks.Count);
		for (var i = 0; i < document.Tracks.Count; i++)
		{
			var header = tracks.Headers[i];
			var blocks = tracks.Stations.Where(station => document.Tracks[i].Stations.Exists(own => own.Block == station.Card.Block)).ToList();
			blocks.Select(block => (block.Box.X, block.Box.Width)).Distinct().Should().HaveCount(1, $"{name}: the blocks of a track stand over each other");
			blocks[0].Box.X.Should().BeGreaterThanOrEqualTo(header.X);
			blocks[0].Box.Right.Should().BeLessThanOrEqualTo(header.Right);
			places.Labels.Count(label => label.Text.Kind == FigureTextKind.Cell && label.X > header.X && label.X < header.Right).Should().Be(document.Table?.Rows.Count ?? 0, name);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void AGroupIsABandAcrossTheTracks(string name, string source)
	{
		var (document, places) = Place(source);
		var tracks = NotNull(places.Tracks);
		tracks.Bands.Select(band => (band.X, band.Width)).Distinct().Should().Equal([(0, places.Width)], name);
		foreach (var group in document.Stages!.Stages.Where(stage => stage.Stages.Count > 0))
		{
			var held = group.Stages.ConvertAll(stage => stage.Name.Text).ToHashSet();
			var boxes = document.Tracks.SelectMany(track => track.Stations).Where(station => held.Contains(station.Stage)).Select(station => tracks.Stations.Single(placed => placed.Card.Block == station.Block).Box).ToList();
			tracks.Bands.Count(band => boxes.TrueForAll(box => box.Y > band.Y && box.Bottom < band.Bottom)).Should().Be(1, $"{name}: {group.Name.Text}");
		}
	}

	[VerifyTest]
	public void AWayBackRunsAtTheLeftInItsTone()
	{
		var (_, places) = Place(FigureCorpusTests.Source("parcel-ways"));
		var route = Single(places.Routes);
		var stroke = Single(route.Lines);
		var block = places.Tracks!.Stations[0].Box;

		route.Edge.Kind.Should().Be("fail");
		stroke.Points.Max(point => point.X).Should().Be(block.X);
		stroke.Points[0].Y.Should().BeGreaterThan(stroke.Points[^1].Y, "it goes back up");
		FigureLayoutCheck.Text(Single(route.Chips).Label.Text).Should().Be("no one is home, 2 times at most");
		Single(route.Chips).Box.Right.Should().BeLessThan(stroke.Points[1].X);
	}

	/// <summary>A wait comes back to its stage, and an end does not.</summary>
	[VerifyTest]
	public void ABlockBesideAStageStandsOffTheLine()
	{
		var (_, places) = Place(Crowded);
		var tracks = NotNull(places.Tracks);
		tracks.Ways.Select(way => way.HasArrowAtStart).Should().Equal([true, false]);
		foreach (var way in tracks.Ways)
		{
			tracks.Stations.Count(station => station.Box.Right == way.Points[0].X && station.Box.Y < way.Points[0].Y && station.Box.Bottom > way.Points[0].Y).Should().Be(1);
			tracks.Stations.Count(station => station.Box.X == way.Points[1].X && station.Box.Y < way.Points[1].Y && station.Box.Bottom > way.Points[1].Y).Should().Be(1);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ACaseHasNoFaultAndNoTextIsLeftOut(string name, string source)
	{
		var (document, places, warnings) = Place((FigureDocument)Mermaid.Default.Parse(source));

		var problems = FigureLayoutCheck.Problems(places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
		warnings.Should().BeEmpty($"{name}: {string.Join('\n', warnings)}");
		places.Routes.Sum(route => route.Chips.Count).Should().Be(document.Tracks.Sum(track => track.Edges.Count(edge => edge.Text is not null)), name);
	}

	[VerifyTest]
	public void TheRulesHoldForRandomTracks() =>
		FigureGenerator.Tracks.Sample(
			document =>
			{
				var (_, places, warnings) = Place(document);
				var problems = FigureLayoutCheck.Problems(places);
				problems.Should().BeEmpty($"{string.Join('\n', problems)}");
				var texts = document.Tracks.Sum(track => track.Edges.Count(edge => !string.IsNullOrWhiteSpace(FigureTexts.Plain(edge.Text))));
				(places.Routes.Sum(route => route.Chips.Count) + warnings.Count).Should().Be(texts, $"a text is drawn or a warning names it in\n{Mermaid.Default.Write(document)}");
			},
			iter: 2000);

	[VerifyTest]
	public void TheLegendSaysWhatAThinLineIsWhereOneIsDrawn()
	{
		Legend(FigureCorpusTests.Source("parcel-ways")).Should().Be(
			"Shop: the shop works|Carrier: the carrier works|Customer: the customer acts|Fail: something went wrong|Thin line: the track does not have this stage");
		Legend("figure\nstages:\n  a\n  b\ntrack One: 1.\n  a\n  b\ntrack Two: 2.\n  a\n  b [end]\n").Should().Be("End: nothing follows");
	}

	[VerifyTest]
	public void TheStartOfTheCasesHasNoProblem() => FigureReaderTests.Parse(Start).Problems.Should().BeEmpty();

	/// <summary>The criterion of the language: a stage that does not exist is refused with the nearest one.</summary>
	[VerifyTest]
	public void AStageThatDoesNotExistIsRefusedWithTheNearestOne()
	{
		var (document, problems) = FigureReaderTests.Parse(Start + "  sortd [work]\n");

		document.Should().BeNull();
		problems.Should().Equal(["18:3: error UnknownStage: The track 'Two' names no stage 'sortd'. Did you mean 'sorted'?"]);
	}

	[VerifyTest]
	[Row("  waiting", "18:3: error UnknownStage: The track 'Two' names no stage 'waiting'. The stages are packed, collected, sorted, carried and handed over. Write one of them, with the track's own name after it, '<stage> as waiting', or add a line for it under 'stages:'.")]
	[Row("  zebra as horse", "18:3: error UnknownStage: The track 'Two' names no stage 'zebra'. The stages are packed, collected, sorted, carried and handed over. Write one of them, or add a line for it under 'stages:'.")]
	[Row("  Before", "18:3: error UnknownStage: 'Before' is a group of stages. Name the one that the track 'Two' has: packed or collected.")]
	[Row("  packed", "18:3: error DuplicateName: The track 'Two' has the stage 'packed' already, on line 17. Write what stands beside it as 'beside packed as <name>: <why it stands there>'.")]
	[Row("  sorted\n  collected", "19:3: error StageOrder: 'collected' stands before 'sorted' in 'stages:', and after it in this track. A track passes the stages in their order. Write a way back as an edge: 'sorted -> collected: <what happens>'.")]
	[Row("  sorted as carried", "18:3: error DuplicateName: 'carried' names another stage already. Give 'sorted' another name in this track.")]
	[Row("  sorted as boxed up", "18:3: error DuplicateName: 'boxed up' names another stage already. Give 'sorted' another name in this track.")]
	[Row("  sorted [wrok]", "18:11: error UnknownRole: 'wrok' is neither a role nor a mark of this figure. Did you mean 'work'?")]
	[Row("  fail safe: no", "18:3: error NameNeedsQuotes: 'fail' is a kind, and a kind starts an edge. Write the stage in double quotes: \"fail safe\".")]
	[Row("  > on", "18:3: error InvalidLine: A track has no hops, because it goes from each of its stages to the next. Write a stage here: 'stage [role, mark]: what happens there'.")]
	[Row("  note: Text", "18:3: error InvalidIndent: A note about a stage of a track has more indent than the stage, and stands on a line under it.")]
	[Row("  sorted\n    a -> b: c", "19:5: error MisplacedEdge: The edge has more indent than the block above it, so it would be a row of that block. Write it under its 'track' with the indent of the stages there.")]
	[Row("  beside packed: why", "18:10: error InvalidLine: What stands beside a stage has a name of its own. Write 'beside packed as <name> [role]: <why it stands there>'.")]
	[Row("  beside", "18:3: error InvalidLine: The line names no stage. Write 'beside <stage> as <name> [role]: <why it stands there>', or write a stage named beside in double quotes.")]
	[Row("  beside sorted as held: why", "18:10: error UnknownStage: The track 'Two' does not have the stage 'sorted', so nothing stands beside it.")]
	[Row("  beside packed as sorted: why", "18:10: error DuplicateName: 'sorted' is the name of a stage already. Give what stands beside 'packed' another name.")]
	[Row("  beside packed as held: why\n  beside packed as parked: why", "19:10: error DuplicateName: 'held' stands beside 'packed' already, on line 18. One block stands beside a stage, so write both as one.")]
	[Row("  sorted\n  sorted -> packd: lost", "19:13: error UnknownStage: The edge 'sorted -> packd' names no stage 'packd' of the track 'Two'. Did you mean 'packed'?")]
	[Row("  sorted\n  sorted -> zebra: lost", "19:13: error UnknownStage: The edge 'sorted -> zebra' names no stage 'zebra' of the track 'Two'. Its stages are packed and sorted.")]
	[Row("  sorted\n  sorted -> carried: lost", "19:13: error UnknownStage: The track 'Two' does not have the stage 'carried', so 'sorted -> carried' does not reach it. Name a stage that it has, or write a line for this one.")]
	[Row("  beside packed as held: why\n  held -> packed: done", "19:3: error UnknownStage: 'held' stands beside 'packed', and goes back to it. Write the edge with 'packed' in its place.")]
	[Row("  sorted\n  boxed up -> sorted: on", "19:3: error InvalidLine: The track goes from 'boxed up' to 'sorted' by itself, because that is its next stage. Leave the edge out, and write what happens in the sentence of a stage.")]
	[Row("  sorted\n  weekly sorted -> packed", "19:3: error UnknownKind: 'weekly' is not a kind of this figure. The kinds are flow, fail and act. Write one of them, or define it with no indent: 'kind weekly = <tone>: <what it says>'.")]
	[Row("  sorted\n  any -> packed", "19:3: error InvalidLine: An edge of a track joins two of its stages with one arrow, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  sorted\n  sorted <-> packed", "19:3: error InvalidLine: An edge of a track joins two of its stages with one arrow, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  sorted\n  sorted -> : x", "19:3: error InvalidLine: An edge of a track joins two of its stages with one arrow, 'from -> to: what happens'. This one names nothing at a side of its arrow.")]
	[Row("track One: Again.\n  packed", "18:7: error DuplicateName: 'One' is the track of line 10 already. Give this track another name.")]
	[Row("track: A.\n  packed", "18:1: error InvalidLine: The track has no name. Write 'track <name>: <one sentence>'.")]
	[Row("track Three: A.", "18:1: error InvalidLine: The track 'Three' has no stage. Write each that it has on an indented line, 'stage [role, mark]: what happens there'.")]
	[Row("track Three: A.\n  beside packed as held: why\n  packed -> sorted: back", "18:1: error InvalidLine: The track 'Three' has no stage. Write each that it has on an indented line, 'stage [role, mark]: what happens there'.")]
	[Row("table:\n  It takes: a day", "19:3: error TableCells: The row 'It takes' has 1 cell, and the figure has 2 tracks. Write one for each, with ' | ' between them: One | Two.")]
	[Row("table:\n  It takes: 1 | 2 | 3", "19:3: error TableCells: The row 'It takes' has 3 cells, and the figure has 2 tracks. Write one for each, with ' | ' between them: One | Two.")]
	[Row("table:\n  It takes: 1 |", "19:3: error InvalidLine: Cell 2 of the row 'It takes' is empty. Write what holds there, such as 'none'.")]
	[Row("table:\n  1 | 2", "19:3: error InvalidLine: A row of the table starts with what it compares: 'It takes: 1 day | 2 days'.")]
	[Row("table: In words", "18:1: error InvalidLine: 'table:' has no row. Write each on an indented line, 'Heading: cell | cell', with a cell for each track, or leave the line out.")]
	[Row("stages:\n  a", "18:1: error DuplicateLine: A figure has one 'stages:', and it is on line 3. Write both as one.")]
	[Row("table:\n  It takes: 1 | 2\npath:\n  a: 1", "20:1: error TwoArrangements: 'path' and the 'stages' of line 3 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	[Row("path:\n  a: 1", "18:1: error TwoArrangements: 'path' and the 'stages' of line 3 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	[Row("packed -> sorted", "18:1: error UnknownKey: An edge has an indent, and stands under the 'track' whose stages it joins.")]
	public void AnErrorStopsARenderAndSaysWhatToWrite(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		problems.Where(p => p.Contains(" error ", StringComparison.Ordinal)).Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("stages:", "2:1: error NoArrangement: 'stages:' has no stage. Write each on an indented line, in order, 'name: what the stage is'.")]
	[Row("stages:\n  a [work]", "3:5: error InvalidLine: A stage has no role and no mark. Write them where a track has the stage: 'stage [role, mark]: what happens there'.")]
	[Row("stages:\n  a\n  a", "4:3: error DuplicateName: The name 'a' is the stage of line 3 already. Give this stage another name.")]
	[Row("stages:\n  b\n    a\n  a", "5:3: error DuplicateName: The name 'a' is the stage of line 4 already. Give this stage another name.")]
	[Row("stages:\n  a\n  G\n    b\n      c", "6:7: error InvalidIndent: A group holds stages and no other group. Give this line the indent of the stage above it.")]
	[Row("stages:\n  a\n  a -> b", "4:3: error MisplacedEdge: The stages follow each other in the order of their lines. Write an edge under the 'track' that goes its way.")]
	[Row("stages:\n  a\n  at night", "4:3: error NameNeedsQuotes: 'at' starts a line of its own kind. Give the stage another name, or write \"at night\" in double quotes here and in its tracks.")]
	public void AnErrorOfAStageSaysWhatToWrite(string stages, string problem)
	{
		var problems = FigureReaderTests.Parse($"figure\n{stages}\ntrack One: 1.\n  a\ntrack Two: 2.\n  a\n").Problems;

		problems.Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("stages:\n  a", "2:1: error NoArrangement: The figure has no 'track', which passes its stages. Write 'track <name>: <one sentence>' for each process, with an indented line under it for each stage that it has, 'stage [role, mark]: what happens there'.")]
	[Row("track One: 1.\n  a", "2:1: error NoArrangement: The figure has no 'stages:', which its tracks pass. Write 'stages:' with an indented line under it for each, in order, 'name: what the stage is'.")]
	[Row("stages:\n  a\n  b\ntrack One: 1.\n  a\n  b", "5:1: warning OneTrack: The figure has one track, and tracks compare processes. Write a 'path:' for one process.")]
	[Row("stages:\n  a\n  b\ntrack One: 1.\n  a\ntrack Two\n  a", "4:3: warning Unreached: No track has the stage 'b'. Write it in a track, or leave it out.|7:1: warning NoSentence: The track 'Two' has no sentence. Say in one sentence what this process is.")]
	[Row("stages:\n  a\ntrack One: 1.\n  a\n  beside a as held [wait]\ntrack Two: 2.\n  a", "6:3: warning NoSentence: The block 'held' has no sentence. Say in one sentence why it stands beside 'a'.")]
	[Row("direction: right\npoint: a rule\nstages:\n  a\ntrack One: 1.\n  a\ntrack Two: 2.\n  a", "2:1: warning UnusedWords: Only a path has a direction, and this figure has none. Leave the line out.|3:1: warning UnusedWords: The legend has no entry for 'point:', because only a path has points. Leave the line out.")]
	public void AFigureThatLacksAPartSaysSo(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\n{lines}\n");

		string.Join('|', problems).Should().Be(expected);
		(document is null).Should().Be(expected.Contains(" error ", StringComparison.Ordinal));
	}

	/// <summary>A refused stage is one problem, and not one for each track that has it.</summary>
	[VerifyTest]
	public void AStageWithARefusedNameIsOneProblem() =>
		FigureReaderTests.Parse("figure\nstages:\n  a\n  join table\ntrack One: 1.\n  a\n  \"join table\"\n  \"join table\" -> a: back\ntrack Two: 2.\n  a\n").Problems.Should().HaveCount(1);

	/// <summary>A reader of any lines gives a document or an error, and a document is written and read back.</summary>
	[VerifyTest]
	public void AnyMixOfLinesIsReadOrRefused()
	{
		string[] heads = ["stages:", "track t: T.", "track a", "table:", "table: h", "notes:", "", "path:"];
		string[] parts = ["a", "b", "c d", "\"", "\"b as c\"", " as ", " as x", "beside ", " -> ", "fail ", "k ", ": ", ":", " | ", "|", "[w, m]", "[end]", "note: ", "`", "`c`", " ", ",", "%%"];
		var line = Gen.Select(Gen.Int[0, 3], Gen.OneOf(heads), Gen.OneOf(parts).Array[1, 5], (indent, head, rest) => indent == 0 ? head : new string(' ', indent * 2) + string.Concat(rest));
		var read = 0;
		Check.Sample(
			Gen.Select(line.Array[0, 3], line.Array[0, 5]),
			(stages, lines) =>
			{
				var source = "figure t\nrole w = ask\nmark m: yes\nkind k = other\nstages:\n  a\n  b\n  \"b as c\"\n" + string.Concat(stages.Select(l => l + "\n")) + "track one: 1.\n  a\n  b as q\n" + string.Concat(lines.Select(l => l + "\n"));
				var (document, problems) = FigureReaderTests.Parse(source);
				(document is null).Should().Be(problems.Exists(p => p.Contains(" error ", StringComparison.Ordinal)), source);
				if (document is not null)
				{
					_ = Interlocked.Increment(ref read);
					RoundTripPropertyTests.AssertRoundTrips(document);
				}
			},
			iter: 20_000);

		read.Should().BeGreaterThan(200);
	}

	[VerifyTest]
	public void AWriteRefusesATableThatWouldReadWithOtherCells()
	{
		var document = NotNull(FigureReaderTests.Parse(Start + "table:\n  It takes: 1 | 2\n").Document);
		document.Table!.Rows[0].Cells[0] = "1 | 1";

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	private static bool IsIn(FigureStroke stroke, FigureBox header) => stroke.Points[0].X > header.X && stroke.Points[0].X < header.Right;

	private static (FigureDocument Document, FigurePlaces Places) Place(string source)
	{
		var (document, places, _) = Place((FigureDocument)Mermaid.Default.Parse(source));
		return (document, places);
	}

	private static (FigureDocument Document, FigurePlaces Places, List<MermaidDiagnostic> Warnings) Place(FigureDocument document)
	{
		var warnings = new List<MermaidDiagnostic>();
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, diagnostics: warnings);
		return (document, FigureTrackPlacer.Place(document, NotNull(document.Stages), context), warnings);
	}

	private static string Legend(string source) => string.Join('|', XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-legend").Select(e => e.Value));
}
