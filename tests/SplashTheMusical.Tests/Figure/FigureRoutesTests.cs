using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Text;
using CsCheck;
using Sources = SplashTheMusical.Tests.Figure.FigurePlacesSources;

namespace SplashTheMusical.Tests.Figure;

/// <summary>The lines that <see cref="FigureRouter"/> draws over the places of a figure, and the texts beside them.</summary>
public class FigureRoutesTests
{
	/// <summary>A path of four blocks with two at each side, for the edges of a test.</summary>
	private const string Four = "figure\npath:\n  a: A.\n  b: B.\n  c: C.\n  d: D.\nleft:\n  p: P.\n  q: Q.\nright:\n  x: X.\n  y: Y.\n";

	/// <summary>The cases of the corpus with a path. <see cref="FigureTracksTests"/> has those with tracks.</summary>
	public static IEnumerable<(string Name, string Source)> Cases() =>
		FigureCorpusTests.Cases().Select(name => (Name: name, Source: FigureCorpusTests.Source(name))).Where(item => item.Source.Contains("\npath:", StringComparison.Ordinal));

	/// <summary>Every case of the corpus that has a path, with the path down and to the right.</summary>
	public static IEnumerable<(string Name, string Source)> BothWays() => Cases().Concat(Cases().Select(item => (item.Name + " turned", Turned(item.Source))));

	public static IEnumerable<(string Name, string Source)> OtherFigures() => FigurePlacesTests.Figures();

	[VerifyTest]
	[RowSource(nameof(BothWays))]
	public void ACaseOfTheCorpusHasNoFault(string name, string source)
	{
		var (document, places, warnings) = Route(source);

		AssertDrawn(name, document, places, warnings);
		warnings.Should().BeEmpty($"{name}: {string.Join('\n', warnings)}");
	}

	[VerifyTest]
	[RowSource(nameof(OtherFigures))]
	public void AFigureOfThePlacesTestsHasNoFault(string name, string source)
	{
		var (document, places, warnings) = Route(source);

		AssertDrawn(name, document, places, warnings);
		warnings.Should().BeEmpty($"{name}: {string.Join('\n', warnings)}");
	}

	/// <summary>Any figure the language can say. A text with no place is left out with a warning, and covers nothing.</summary>
	[VerifyTest]
	public void TheRulesHoldForRandomFigures() =>
		FigureGenerator.Document.Sample(
			document =>
			{
				var (places, warnings) = Route(document);
				AssertDrawn("random", document, places, warnings);
			},
			iter: 2000);

	[VerifyTest]
	[RowSource(nameof(BothWays))]
	public void TheSameSourceGivesTheSameLines(string name, string source) => Dump(Route(source).Places).Should().Be(Dump(Route(source).Places), name);

	/// <summary>A row of edges, what each route is made of, and the fewest gaps.</summary>
	[VerifyTest]
	[Row("right:b -> x: one", "1 line, 0 dots, 0 corners, arrows end", "two blocks whose heights overlap have one straight line")]
	[Row("right:b <-> x: both", "1 line, 0 dots, 0 corners, arrows both", "an edge in both directions has an arrow at each end")]
	[Row("right:b -> x: one|d -> x: two", "1 line, 0 dots, 0 corners, arrows end;1 line, 0 dots, 2 corners, arrows end", "a block further along needs a lane")]
	[Row("right:a, d -> x: both", "2 lines, 1 dots, 0 corners, arrows end", "sources that share a line join it at a dot")]
	[Row("right:b -> x, y: split", "2 lines, 1 dots, 0 corners, arrows end", "a line that splits leaves it at a dot")]
	[Row("right:b -> b: again", "1 line, 0 dots, 2 corners, arrows end", "a block that leads to itself has a loop")]
	[Row("right:b -> x|x -> y: on", "1 line, 0 dots, 0 corners, arrows end;1 line, 0 dots, 0 corners, arrows end", "neighbours in a column have a straight line")]
	public void ALineHasTheFormOfItsEdge(string edges, string expected, string why)
	{
		var (_, places, _) = Route(WithEdges(edges));

		string.Join(';', places.Routes.Select(Form)).Should().Be(expected, why);
	}

	[VerifyTest]
	public void AStraightLineStandsInTheMiddleOfBothBlocks()
	{
		var (_, places, _) = Route(WithEdges("right:b -> x: one"));

		var line = Single(Single(places.Routes).Lines);
		line.Points.Should().HaveCount(2);
		line.Points[0].Y.Should().Be(places.Blocks["b"].Box.MiddleY);
		(line.Points[0].X, line.Points[1].X).Should().Be((places.Blocks["b"].Box.Right, places.Blocks["x"].Box.X));
	}

	/// <summary>The rows of a join have texts of their own, and one lane holds all of them.</summary>
	[VerifyTest]
	public void AJoinHasOneLaneAndTheEdgesThatLeaveIt()
	{
		var (_, places, _) = Route(WithEdges("right:join -> x: all\n    a: first\n    b: second\n    d: third\n    -> y: away"));

		var route = Single(places.Routes);
		route.Lines.SelectMany(line => line.Points.Zip(line.Points.Skip(1))).Where(part => part.First.X == part.Second.X && part.First.Y != part.Second.Y).Select(part => part.First.X).Distinct().Should().HaveCount(1);
		route.Dots.Should().HaveCount(3);
		route.Lines.Count(line => line.HasArrowAtEnd).Should().Be(2);
		string.Join('|', route.Chips.Select(chip => FigureLayoutCheck.Text(chip.Label.Text)).Order(StringComparer.Ordinal)).Should().Be("all|away|first|second|third");
		foreach (var (block, text) in new[] { ("a", "first"), ("b", "second"), ("d", "third") })
		{
			var chip = Single(route.Chips, chip => FigureLayoutCheck.Text(chip.Label.Text) == text);
			(chip.Box.X - places.Blocks[block].Box.Right).Should().BeLessThan(12, $"the text '{text}' stands where its edge starts");
		}
	}

	/// <summary>Two edges with parts of the path of their own have one place, so the channel gets no wider.</summary>
	[VerifyTest]
	public void LanesOfDifferentPartsOfThePathShareAPlace()
	{
		const string Long = "figure\npath:\n  a: A.\n  b: B.\n  c: C.\n  d: D.\n  e: E.\n  f: F.\nright:\n  b -> a\n  f -> e\n";
		var (_, places, _) = Route(Long);

		places.Routes.Select(route => route.Lines[0].Points[1].X).Distinct().Should().HaveCount(1);
		var (_, nested, _) = Route(Long.Replace("b -> a", "f -> a", StringComparison.Ordinal));
		nested.Routes.Select(route => route.Lines[0].Points[1].X).Distinct().Should().HaveCount(2);
		nested.Routes.SelectMany(route => route.Lines).SelectMany(line => line.Gaps).Should().BeEmpty("the shorter of two nested lines is inside the longer");
	}

	[VerifyTest]
	public void ANetOfOneColumnRunsOutsideIt()
	{
		var (_, places, _) = Route(WithEdges("left:b -> p|d -> q|a -> p|q, p -> p: round"));

		var column = places.Left.Min(block => block.Box.X);
		places.LeftOutside.Width.Should().BeGreaterThan(0);
		places.Routes[3].Lines.SelectMany(line => line.Points).Where(point => point.X > column).Should().BeEmpty();
		places.RightOutside.Width.Should().Be(0);
	}

	/// <summary>The line along the path has the gap, and the one that crosses it is whole.</summary>
	[VerifyTest]
	public void TheLowerOfTwoLinesHasAGapWhereTheyCross()
	{
		var (_, places, _) = Route(WithEdges("left:b -> p: one|d -> q|q -> a: two"));

		places.Routes[0].Lines[0].Gaps.Should().BeEmpty();
		var line = Single(places.Routes[2].Lines);
		var gap = Single(line.Gaps);
		var y = places.Routes[0].Lines[0].Points[0].Y;
		(Math.Min(gap.From.Y, gap.To.Y), Math.Max(gap.From.Y, gap.To.Y)).Should().Be((y - 4, y + 4));
		var pieces = line.Pieces();
		pieces.Should().HaveCount(2);
		pieces[0][0].Should().Be(line.Points[0]);
		pieces[1][^1].Should().Be(line.Points[^1]);
	}

	/// <summary>An edge between the two sides crosses the path between two blocks, where the path is whole.</summary>
	[VerifyTest]
	public void AnEdgeBetweenTheSidesCrossesThePathInAHop()
	{
		var (_, places, _) = Route(WithEdges("left:b -> p|p -> x: over|c -> x"));

		var gap = Single(Single(places.Routes[1].Lines).Gaps);
		var hop = Single(places.Hops, hop => gap.From.Y > hop.Y1 && gap.From.Y < hop.Y2);
		((gap.From.X + gap.To.X) / 2).Should().Be(hop.X1);

		// With a text and a point on every hop there is no room, and the line runs around the path's end.
		const string Full = "figure\npath:\n  a: A.\n  > on from here > (r)\n  b: B.\nleft:\n  p: P.\n  a -> p\n  (r) -> p\nright:\n  x: X.\n  p -> x: around\n  (r) -> x\n";
		var (_, around, _) = Route(Turned(Full));
		around.Routes[2].Lines[0].Points.Max(point => point.X).Should().BeGreaterThan(around.End);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AnEdgeOfTheRowRunsUnderIt(bool right)
	{
		var source = "figure\nrow: Before\n" + string.Concat(Enumerable.Range(1, 6).Select(i => $"  r{i}: Step {i}.\n")) + "  note: A note.\n" + Four["figure\n".Length..].Replace("left:", "left: A heading", StringComparison.Ordinal)
			+ "  r2 -> x: gives up\n  p -> r5: again\n  r6 -> r1\n";
		var (document, places, warnings) = Route(right ? Turned(source) : source);

		AssertDrawn("row", document, places, warnings);
		warnings.Should().BeEmpty();
		places.Row.Select(block => block.Box.Y).Distinct().Should().HaveCount(1, "a row with an edge stays in one line");
		places.Routes[0].Lines[0].Points[0].Y.Should().Be(places.Blocks["r2"].Box.Bottom);
		places.Routes[1].Lines[0].Points[^1].Y.Should().Be(places.Blocks["r5"].Box.Bottom);
	}

	/// <summary>An edge that leads from a block of the row to the block itself has a place for each of its ends there.</summary>
	[VerifyTest]
	public void AnEdgeFromABlockOfTheRowToItselfHasTwoPlaces()
	{
		var (document, places, warnings) = Route(
			"figure\nrow: Before\n  r: R.\n  s: S.\npath:\n  a: A.\n  b: B.\nleft:\n  p: P.\n  s -> s, r\n  p -> s <-> p\n  r -> s <-> a\nright:\n  p -> s -> r\n");

		AssertDrawn("back", document, places, warnings);
		var line = places.Routes[0].Lines[0];
		line.Points[0].X.Should().NotBe(line.Points[^1].X);
	}

	/// <summary>A block of the row that a net both leaves and leads to has a place for each, and each line that joins another ends on it.</summary>
	[VerifyTest]
	[Row("path:\n  a: A.\n  b: B.\nright:\n  join -> r2: try again\n    r2: no reply\n    b: refused\n", "the net's lane stands under the block")]
	[Row("path:\n  a: Work on it all day and night.\nleft:\n  r2 <-> a\nright:\n  x: Done.\n  join -> r2\n    r2\n    r1\n  a -> r2 -> x\n  join -> r1\n    a\n    r2\n", "the lines of other edges stand where the ends want to be")]
	[Row("path:\n  a: Work on it all day long.\nleft:\n  r2 <-> a\n  r1 <-> r2\nright:\n  x: Done.\n  join -> r2\n    r2\n    r1\n  a -> r2 -> x\n  join -> r1\n    a\n    r2\n", "the figure of the seed cznQBaBpGP28 with short texts")]
	public void ABlockOfTheRowThatIsTwoEndsOfANetHasAPlaceForEach(string rest, string why)
	{
		var source = "figure\nrow:\n  r1: Ask.\n  r2: Wait.\n" + rest;
		foreach (var way in new[] { source, Turned(source) })
		{
			var (document, places, warnings) = Route(way);

			AssertDrawn(why, document, places, warnings);
			var block = places.Blocks["r2"].Box;
			var join = places.Routes.First(route => route.Edge is FigureJoin);
			join.Lines.SelectMany(line => new[] { line.Points[0], line.Points[^1] }).Where(point => point.Y == block.Bottom && point.X > block.X && point.X < block.Right)
				.Select(point => point.X).Distinct().Should().HaveCount(2, why);
		}
	}

	[VerifyTest]
	public void AStubIntoThePathHasADashedLine()
	{
		var (_, places, _) = Route(WithEdges("left:any -> c: start again"));

		var route = Single(places.Routes);
		route.IsDashed.Should().BeTrue();
		route.Chips.Should().BeEmpty("the sentence says the text");
		var line = Single(route.Lines);
		line.Points[0].X.Should().BeGreaterThan(places.Stubs[0].Sentences[0].Label.Box.Right);
		line.Points[^1].X.Should().Be(places.Blocks["c"].Box.X);
		line.HasArrowAtEnd.Should().BeTrue();
	}

	/// <summary>A line ends at the outline of a diamond and of a rounded corner, and not at the side of its box.</summary>
	[VerifyTest]
	public void ALineEndsAtTheOutline()
	{
		var (_, places, _) = Route("figure\npath:\n  a: A.\n  > (r)\n  b: B.\nright:\n  x: X.\n  (r) -> x: one\n  x -> (r): two\n");

		var diamond = NotNull(places.Points["r"].Diamond);
		foreach (var point in new[] { places.Routes[0].Lines[0].Points[0], places.Routes[1].Lines[0].Points[^1] })
		{
			(Math.Abs(point.X - diamond.MiddleX) + Math.Abs(point.Y - diamond.MiddleY)).Should().Be(diamond.Width / 2);
		}
	}

	/// <summary>A block and a point are as long as their lines need, so no two of them meet.</summary>
	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void ManyLinesAtOneBlockStandApart(bool right)
	{
		var source = "figure\npath:\n  a: A.\n  > (r)\n  b: B.\nright:\n" + string.Concat(Enumerable.Range(1, 9).Select(i => $"  x{i}: X.\n"))
			+ string.Concat(Enumerable.Range(1, 9).Select(i => $"  b -> x{i}\n  (r) -> x{i}\n"));
		var (document, places, warnings) = Route(right ? Turned(source) : source);

		AssertDrawn("many", document, places, warnings);
		NotNull(places.Points["r"].Diamond).Width.Should().BeGreaterThan(FigurePlacer.DiamondSize);
	}

	[VerifyTest]
	public void ATextThatFindsNoPlaceWidensTheChannel()
	{
		var (_, narrow, _) = Route(WithEdges("right:b -> x: no|d -> x"));
		var (_, wide, warnings) = Route(WithEdges("right:b -> x: a small misunderstanding|d -> x"));

		warnings.Should().BeEmpty();
		narrow.RightChannel.Width.Should().Be(FigurePlacer.LeastChannel);
		wide.RightChannel.Width.Should().BeGreaterThan(narrow.RightChannel.Width);
		Single(wide.Routes[0].Chips).Label.Text.Lines.Count.Should().Be(2);
	}

	/// <summary>More edges than texts have room between: the render names each edge whose text is left out.</summary>
	[VerifyTest]
	public void ATextWithNoPlaceIsLeftOutAndReported()
	{
		var edges = string.Join('|', Enumerable.Range(1, 9).Select(i => $"b -> x: reason number {i} of nine<br>on two lines<br>or on three"));
		var (document, places, warnings) = Route(WithEdges("right:" + edges));

		AssertDrawn("crowded", document, places, warnings);
		warnings.Should().NotBeEmpty();
		foreach (var warning in warnings)
		{
			(warning.Severity, warning.Code).Should().Be((DiagnosticSeverity.Warning, FigureProblems.NoRoomForText));
			warning.Message.Should().StartWith("The text of 'b -> x' is not drawn, because it has no place where it covers nothing: 'reason number ");
			warning.Line.Should().BeGreaterThan(13);
		}
	}

	[VerifyTest]
	public void ACancelledRenderStopsTheRouting()
	{
		var document = (FigureDocument)Mermaid.Default.Parse(Sources.OnlineOrder);
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => FigureRouter.Route(document, Context(document, [], source.Token)));
	}

	/// <summary>The shared check finds each fault that is put into a layout without one, and names both parts.</summary>
	[VerifyTest]
	public void TheSharedCheckNamesBothPartsOfAFault()
	{
		static FigureRoute Line(params (double X, double Y)[] points)
		{
			var route = new FigureRoute(new FigureChain { Stops = [new FigureStop([new FigureEnd(FigureEndKind.Block, ["m"])]), new FigureStop([new FigureEnd(FigureEndKind.Block, ["n"])])] }, false);
			route.Lines.Add(new FigureStroke(points.Select(point => new FigurePoint(point.X, point.Y)).ToList(), false, true));
			return route;
		}

		List<string> Problems(Action<FigurePlaces> change)
		{
			var (_, places, _) = Route(WithEdges("right:b -> x: one"));
			FigureLayoutCheck.Problems(places).Should().BeEmpty();
			change(places);
			return FigureLayoutCheck.Problems(places);
		}

		var (_, sound, _) = Route(WithEdges("right:b -> x: one"));
		var (b, x, chip) = (sound.Blocks["b"].Box, sound.Blocks["x"].Box, Single(sound.Routes[0].Chips));
		FigureChip Moved(double left, double top) => new(new FigureLabel(chip.Label.Text, left + 5, top + 1), new FigureBox(left, top, chip.Box.Width, chip.Box.Height), null);

		Problems(places => places.Routes[0].Chips.Add(chip)).Should().Contain("the text 'one' covers the text 'one'");
		Problems(places => places.Routes[0].Chips.Add(Moved(b.X, b.Y))).Should().Contain("the text 'one' covers the block 'b'");
		Problems(places => places.Routes[0].Chips.Add(Moved(b.Right + 10, b.MiddleY - 8))).Should().Contain("the text 'one' covers the line of 'b -> x'");
		Problems(places => places.Routes[0].Chips.Add(Moved(-3, 0))).Should().Contain("the text 'one' is off the canvas");
		Problems(places => places.Routes.Add(Line((b.X - 9, b.Y + 9), (x.X, b.Y + 9)))).Should().Contain("the line of 'm -> n' runs through the block 'b'");
		Problems(places => places.Routes.Add(Line((b.Right, b.MiddleY), (x.X, b.MiddleY)))).Should().Contain("the line of 'b -> x' runs along the line of 'm -> n'");
		Problems(places => places.Routes.Add(Line((b.Right + 60, b.Y), (b.Right + 60, b.Bottom)))).Should().Contain("the line of 'b -> x' crosses the line of 'm -> n' with no gap between them");
		Problems(places => places.Routes.Add(Line((b.Right + 9, b.Y), (b.Right + 20, b.Y + 9)))).Should().Contain("the line of 'm -> n' is neither level nor upright");

		// The gap at the end of the upright line leaves a piece of no length on the level one.
		Problems(places =>
		{
			var (middle, upright) = (b.Right + 60, Line((b.Right + 60, b.Y), (b.Right + 60, b.MiddleY)));
			upright.Lines[0].Gaps.Add(new FigureGap(0, new(middle, b.MiddleY - 4), new(middle, b.MiddleY)));
			places.Routes.Clear();
			places.Routes.AddRange([Line((b.Right, b.MiddleY), (x.X, b.MiddleY)), upright]);
		}).Should().BeEmpty();
	}

	/// <summary>Holds a layout to the shared check, and its lines to the edges: each has its arrows and texts, and no line has a loose end.</summary>
	private static void AssertDrawn(string name, FigureDocument document, FigurePlaces places, List<MermaidDiagnostic> warnings)
	{
		var problems = FigureLayoutCheck.Problems(places);
		var nets = new FigureNets(document, default).Nets;
		if (places.Routes.Count != nets.Count)
		{
			problems.Add($"{places.Routes.Count} of {nets.Count} nets have a line");
		}

		foreach (var (route, net) in places.Routes.Zip(nets))
		{
			var arrows = route.Lines.Sum(line => (line.HasArrowAtStart ? 1 : 0) + (line.HasArrowAtEnd ? 1 : 0));
			if (arrows != net.Terms.Count(term => term.HasArrow))
			{
				problems.Add($"the edge at {net.Edge.Line} has {arrows} arrows");
			}

			if (route.Lines.Count != net.Terms.Count - 1 || route.Dots.Count != net.Terms.Count - 2)
			{
				problems.Add($"the edge at {net.Edge.Line} has {route.Lines.Count} lines and {route.Dots.Count} dots for {net.Terms.Count} ends");
			}

			var ends = route.Lines.SelectMany(line => new[] { line.Points[0], line.Points[^1] }).Where(point => !route.Dots.Contains(point)).ToList();
			if (ends.Distinct().Count() != net.Terms.Count)
			{
				problems.Add($"the edge at {net.Edge.Line} has {ends.Distinct().Count()} places for {net.Terms.Count} ends");
			}

			// Each line but the first has one end at a dot, and every dot is on another line of the route.
			foreach (var dot in route.Dots)
			{
				if (route.Lines.Count(line => line.Points.Zip(line.Points.Skip(1)).Any(part => IsOn(dot, part.First, part.Second))) < 2)
				{
					problems.Add($"the edge at {net.Edge.Line} has a dot where no line joins another");
				}
			}
		}

		var (texts, chips) = (nets.Sum(net => net.Texts.Count), places.Routes.Sum(route => route.Chips.Count));
		if (chips + warnings.Count != texts)
		{
			problems.Add($"{chips} of {texts} texts are drawn and {warnings.Count} are reported");
		}

		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	private static bool IsOn(FigurePoint point, FigurePoint from, FigurePoint to) =>
		point.X >= Math.Min(from.X, to.X) && point.X <= Math.Max(from.X, to.X) && point.Y >= Math.Min(from.Y, to.Y) && point.Y <= Math.Max(from.Y, to.Y);

	private static string Form(FigureRoute route)
	{
		var line = route.Lines[0];
		var arrows = (line.HasArrowAtStart, line.HasArrowAtEnd) switch { (true, true) => "both", (true, false) => "start", (false, true) => "end", _ => "none" };
		return $"{route.Lines.Count} line{(route.Lines.Count == 1 ? "" : "s")}, {route.Dots.Count} dots, {line.Points.Count - 2} corners, arrows {arrows}";
	}

	/// <summary><see cref="Four"/> with the edges, which bars divide, under a side.</summary>
	private static string WithEdges(string edges)
	{
		var colon = edges.IndexOf(':', StringComparison.Ordinal);
		var lines = string.Concat(edges[(colon + 1)..].Split('|').Select(edge => $"  {edge}\n"));
		return edges.StartsWith("left", StringComparison.Ordinal) ? Four.Replace("right:\n", lines + "right:\n", StringComparison.Ordinal) : Four + lines;
	}

	/// <summary>The source with its path the other way.</summary>
	private static string Turned(string source) =>
		source.Contains("\ndirection: right", StringComparison.Ordinal) ? source.Replace("\ndirection: right", "", StringComparison.Ordinal) : Sources.ToTheRight(source);

	private static (FigureDocument Document, FigurePlaces Places, List<MermaidDiagnostic> Warnings) Route(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		var (places, warnings) = Route(document);
		return (document, places, warnings);
	}

	private static (FigurePlaces Places, List<MermaidDiagnostic> Warnings) Route(FigureDocument document)
	{
		var warnings = new List<MermaidDiagnostic>();
		return (FigureRouter.Route(document, Context(document, warnings)), warnings);
	}

	private static DiagramRenderContext Context(FigureDocument document, List<MermaidDiagnostic> warnings, CancellationToken cancellationToken = default) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, diagnostics: warnings, cancellationToken: cancellationToken);

	/// <summary>Every line and text as text.</summary>
	private static string Dump(FigurePlaces places) =>
		string.Join('\n', places.Routes.Select(route =>
			string.Join(' ', route.Lines.SelectMany(line => line.Points.Concat(line.Gaps.SelectMany(gap => new[] { gap.From, gap.To }))).Concat(route.Dots).Select(point => FormattableString.Invariant($"{point.X:R},{point.Y:R}")))
			+ string.Concat(route.Chips.Select(chip => FormattableString.Invariant($" {FigureLayoutCheck.Text(chip.Label.Text)} {chip.Box.X:R},{chip.Box.Y:R}")))));
}
