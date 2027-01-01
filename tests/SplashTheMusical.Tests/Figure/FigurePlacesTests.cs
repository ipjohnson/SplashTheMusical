using System.Text;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Text;
using Sources = SplashTheMusical.Tests.Figure.FigurePlacesSources;

namespace SplashTheMusical.Tests.Figure;

/// <summary>The rules that <see cref="FigurePlacer"/> places a figure by, which <c>docs/figure.md</c> gives under The layout.</summary>
public class FigurePlacesTests
{
	private const double Slack = 0.01;

	public static IEnumerable<(string Name, string Source)> Figures()
	{
		foreach (var (name, source) in new[]
		{
			("pull request", Sources.PullRequest),
			("online order", Sources.OnlineOrder),
			("ten rows", Sources.TenRows),
			("both sides of a point", Sources.BothSidesOfAPoint),
			("no sides", Sources.NoSides),
			("foot", Sources.Foot),
			("one block", "figure\npath:\n  alone: Nothing else happens.\n"),
			("a point with no event", "figure\npath:\n  a: A.\n  > (changes-requested)\n  b: B.\nright:\n  c: C.\n  (changes-requested) -> c\n"),
			("2 blocks", Sources.Long(2)),
			("20 blocks", Sources.Long(20)),
			("no left", Sources.PullRequest[..Sources.PullRequest.IndexOf("left:", StringComparison.Ordinal)] + Sources.PullRequest[Sources.PullRequest.IndexOf("right:", StringComparison.Ordinal)..]),
			("no right", Sources.PullRequest[..Sources.PullRequest.IndexOf("right:", StringComparison.Ordinal)]),
		})
		{
			yield return (name, source);
			yield return (name + " to the right", Sources.ToTheRight(source));
		}
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ThePathIsStraightAndNothingTouches(string name, string source) => AssertPlaced(name, Parse(source), Place(source));

	/// <summary>Any figure the language can say, also one that a check would warn of.</summary>
	[VerifyTest]
	public void TheRulesHoldForRandomFigures() =>
		FigureGenerator.Document.Sample(document => AssertPlaced("random", document, new FigurePlacer(document, Context(document)).Place()), iter: 2000);

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void TheSameSourceGivesTheSamePlaces(string name, string source) => Dump(Place(source)).Should().Be(Dump(Place(source)), name);

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void ABlockStandsAtItsWishWhenNothingIsInItsWay(bool right)
	{
		var places = Place(right ? Sources.ToTheRight(Sources.PullRequest) : Sources.PullRequest);

		Middle(places, "changes-requested").Should().Be(Middle(places, "review"));
		Middle(places, "conflicted").Should().Be(Middle(places, "queued"));
		Middle(places, "failing").Should().Be(Middle(places, "checks"), "it is joined to checks and merging, and the first of the two is the nearer");

		var order = Place(right ? Sources.ToTheRight(Sources.OnlineOrder) : Sources.OnlineOrder);
		Middle(order, "payment problem").Should().Be(Middle(order, order.Points["payment check"].Diamond!.Value));
	}

	/// <summary>A state after each block of the path in turn: what is above it stays, what is below it moves, and the sides go along.</summary>
	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AnAddedStateMovesTheOnesBelowItAndTheSideBlocksGoWithTheirs(bool right)
	{
		var source = right ? Sources.ToTheRight(Sources.PullRequest) : Sources.PullRequest;
		var before = Place(source);
		string[] states = ["draft", "checks", "review", "queued", "merging"];
		(string Side, string Path)[] joined = [("changes-requested", "review"), ("conflicted", "queued"), ("failing", "checks")];
		for (var i = 0; i < states.Length; i++)
		{
			var line = source.IndexOf($"\n  {states[i]}", StringComparison.Ordinal) + 1;
			var end = source.IndexOf('\n', line) + 1;
			var after = Place(source.Insert(end, "  added [work]: The author looks once more.\n"));

			var moved = Middle(after, "merged") - Middle(before, "merged");
			moved.Should().BeGreaterThan(40);
			for (var j = 0; j < states.Length; j++)
			{
				(Middle(after, states[j]) - Middle(before, states[j])).Should().Be(j <= i ? 0 : moved, $"{states[j]} with a state after {states[i]}");
			}

			foreach (var (side, path) in joined)
			{
				Middle(after, side).Should().Be(Middle(after, path), $"{side} with a state after {states[i]}");
			}
		}
	}

	/// <summary>Blocks that want one place share the way to it, and each still overlaps the block it is joined to or stands next to one that does.</summary>
	[VerifyTest]
	public void BlocksThatWantOnePlaceStandAroundIt()
	{
		var places = Place(Sources.OnlineOrder);

		var (restock, substitute) = (places.Blocks["restock"].Box, places.Blocks["substitute"].Box);
		(substitute.Y - restock.Bottom).Should().Be(FigurePlacer.SideGap);
		((restock.Y + substitute.Bottom) / 2).Should().Be(Middle(places, "picking"));
		string.Join('|', places.Left.Select(b => b.Card.Block.Display)).Should().Be("restock|substitute|parcel shop|second try");
		string.Join('|', places.Right.Select(b => b.Card.Block.Display)).Should().Be("payment problem|support case|lost|returning|refunded|cancelled");
	}

	[VerifyTest]
	[Row("c -> x\n  x -> a", "c", "an edge from the path pulls harder than one back to it")]
	[Row("x -> a", "a", "an edge back to the path places a block that no other does")]
	[Row("a, b, c -> x", "b", "the one in the middle of three")]
	[Row("a, d -> x", "a", "the first of two")]
	[Row("x <-> c\n  x -> a", "c", "an edge with two arrows comes from the path too")]
	[Row("join -> x\n    b: one\n    c: two\n    d: three", "c", "the rows of a join each pull")]
	[Row("join -> y\n    c: one\n    -> x: another", "c", "an edge that leaves a join comes from the sources of the join")]
	[Row("c -> y\n  y -> x", "c", "a block takes the wish of the one that leads to it")]
	[Row("x -> y\n  c -> y", "c", "or of the one it leads to")]
	[Row("a -> y\n  d -> z\n  y, z -> x", "d", "the furthest along of those that lead to it")]
	[Row("c -> y -> x", "c", "a chain is two edges")]
	public void ABlockIsPlacedByTheEdgesThatTouchIt(string edges, string beside, string why)
	{
		var source = $"figure\npath:\n  a: A.\n  b: B.\n  c: C.\n  d: D.\nleft:\n  y: Y.\n  z: Z.\nright:\n  x: X.\n  {edges}\n";

		Middle(Place(source), "x").Should().Be(Middle(Place(source), beside), why);
	}

	[VerifyTest]
	public void ABlockThatNoEdgePlacesStandsAtTheFoot()
	{
		var places = Place(Sources.PullRequest);
		var closed = places.Blocks["closed"].Box;
		closed.Bottom.Should().Be(places.Blocks["merged"].Box.Bottom);

		var stub = Single(places.Stubs);
		var sentence = Single(stub.Sentences).Label;
		Text(sentence.Text).Should().Be("close: from any state that has not ended");
		stub.X.Should().Be(closed.MiddleX);
		stub.Y2.Should().Be(closed.Y);
		stub.Y1.Should().BeLessThan(stub.Y2);
		sentence.Box.Bottom.Should().BeLessThanOrEqualTo(stub.Y1);

		var order = Place(Sources.OnlineOrder);
		order.Blocks["cancelled"].Box.Y.Should().BeGreaterThan(order.Blocks["refunded"].Box.Bottom);
		Text(Single(Single(order.Stubs).Sentences).Label.Text).Should().Be("the customer cancels: from placed, paid, picking, restock, substitute and payment problem");
	}

	[VerifyTest]
	public void TheStubOfABlockUnderAPathToTheRightStandsUnderIt()
	{
		var places = Place(Sources.ToTheRight(Sources.PullRequest));
		var closed = places.Blocks["closed"].Box;
		var stub = Single(places.Stubs);

		closed.Right.Should().Be(places.Blocks["merged"].Box.Right);
		stub.Y2.Should().Be(closed.Bottom);
		stub.Y1.Should().BeGreaterThan(stub.Y2);
		Single(stub.Sentences).Label.Y.Should().BeGreaterThanOrEqualTo(stub.Y1);
	}

	/// <summary>Two short ends share the column's width and start at one height. A block with a row has the width for itself.</summary>
	[VerifyTest]
	public void ShortBlocksAtTheFootStandSideBySide()
	{
		var places = Place(Sources.Foot);
		var (lost, sold, kept) = (places.Blocks["lost"].Box, places.Blocks["sold"].Box, places.Blocks["kept aside"].Box);

		sold.Y.Should().Be(lost.Y);
		sold.X.Should().BeGreaterThan(lost.Right);
		lost.X.Should().Be(kept.X);
		sold.Right.Should().Be(kept.Right);
		kept.Y.Should().BeGreaterThan(Math.Max(lost.Bottom, sold.Bottom));
		kept.Bottom.Should().Be(places.Blocks["closed"].Box.Bottom);
	}

	[VerifyTest]
	[Row("a, b, c -> x: stop", false)]
	[Row("a, b, c, d -> x: stop", true)]
	[Row("a, b, c, d <-> x: stop", false)]
	[Row("any -> x: stop", true)]
	[Row("join -> x\n    a: 1\n    b: 2\n    c: 3\n    d: 4", false)]
	public void AnEdgeFromMoreThanThreeIsAStub(string edge, bool stub)
	{
		var places = Place($"figure\npath:\n  a: A.\n  b: B.\n  c: C.\n  d: D.\nright:\n  x: X.\n  {edge}\n");

		places.Stubs.Should().HaveCount(stub ? 1 : 0);
	}

	/// <summary>The sentence of a stub into the path stands at the height of its target, in the column of its side.</summary>
	[VerifyTest]
	public void AStubIntoThePathStandsBesideItsTarget()
	{
		var places = Place("figure\npath:\n  a: A.\n  `b c`: B.\n  c: C.\n  d: D.\nleft:\n  any -> c: start again\nright:\n  x: X.\n  a, `b c`, c, x -> d\n");

		places.Stubs.Should().HaveCount(2);
		var (again, last) = (places.Stubs[0], places.Stubs[1]);
		var label = Single(again.Sentences).Label;
		again.Y1.Should().Be(again.Y2);
		Math.Abs(label.Box.MiddleY - Middle(places, "c")).Should().BeLessThan(4);
		label.Box.Right.Should().Be(places.LeftChannel.X);
		label.Anchor.Should().Be(FigureAnchor.End);
		var runs = Single(last.Sentences).Label.Text.Lines.SelectMany(line => line.Runs).ToList();
		string.Concat(runs.Where(run => run.Code).Select(run => run.Text)).Should().Be("b c");
		Text(Single(last.Sentences).Label.Text).Should().Be("From a, b c, c and x");
	}

	/// <summary>An edge at each side of a point leaves the name no room beside the diamond.</summary>
	[VerifyTest]
	public void ThePointsNameStandsWhereNoEdgeLeaves()
	{
		var left = Place(Sources.OnlineOrder).Points["payment check"];
		left.Name!.Box.Right.Should().BeLessThan(left.Diamond!.Value.X);
		var right = Place(Sources.OnlineOrder).Points["address check"];
		right.Name!.Box.X.Should().BeGreaterThan(right.Diamond!.Value.Right);
		var both = Single(Place(Sources.BothSidesOfAPoint).Hops);
		both.Name!.Y.Should().BeGreaterThanOrEqualTo(both.Diamond!.Value.Bottom);
		both.Name.Text.Lines.Count.Should().BeGreaterThan(1);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AWiderChannelMovesNoBlockAlongThePath(bool right)
	{
		var source = right ? Sources.ToTheRight(Sources.PullRequest) : Sources.PullRequest;
		var document = Parse(source);
		var placer = new FigurePlacer(document, Context(document));
		var narrow = placer.Place();
		var wide = placer.Place(201, 40);

		(right ? wide.LeftChannel.Height : wide.LeftChannel.Width).Should().Be(208);
		(right ? wide.RightChannel.Height : wide.RightChannel.Width).Should().Be(40);
		foreach (var (name, block) in narrow.Blocks)
		{
			Middle(wide, name).Should().Be(right ? block.Box.MiddleX : block.Box.MiddleY, name);
		}

		AssertPlaced("wide", document, wide);
		Dump(placer.Place()).Should().Be(Dump(narrow));
	}

	[VerifyTest]
	public void ALongRowGoesOnInASecondLine()
	{
		var places = Place("figure\nrow: Before\n" + string.Concat(Enumerable.Range(1, 6).Select(i => $"  r{i}: Step {i}.\n")) + "  note: Nothing is fixed yet.\npath:\n  a: A.\n  b: B.\n");

		places.Row.Select(block => block.Box.Y).Distinct().Should().HaveCount(2);
		places.Row[4].Box.X.Should().Be(places.Row[0].Box.X);
		places.Path[0].Box.Y.Should().BeGreaterThan(places.Row[5].Box.Bottom);
		Math.Abs(places.Path[0].Box.MiddleX - (places.Width / 2)).Should().BeLessThanOrEqualTo(4, "the path stands in the middle under a wider row");
	}

	[VerifyTest]
	public void ACardHoldsItsNameSentenceRowsMarksAndSign()
	{
		var places = Place("""
			figure
			role work = active: runs
			mark a mark with a long name: One.
			mark m: Two.
			path:
			  `first` [work, m]: Runs **now** with `code`.
			    Needs: a key
			    note: Seldom.
			  a name that leaves no room for its marks [m, a mark with a long name]: Two.
			  last [end]: Done.
			""");

		var first = places.Blocks["first"].Card;
		string.Join('|', first.Labels.Select(label => $"{label.Text.Kind} {Text(label.Text)}")).Should().Be("Name first|Sentence Runs now with code.|Row Needs: a key|Note Seldom.");
		first.Labels[0].Text.Lines[0].Runs[0].Code.Should().BeTrue();
		string.Join('|', first.Labels[1].Text.Lines[0].Runs.Select(run => $"{run.Text}{(run.Bold ? " bold" : "")}{(run.Code ? " code" : "")}")).Should().Be("Runs |now  bold|with |code code|.");
		first.Labels[2].Text.Lines[0].Runs[0].Bold.Should().BeTrue();
		first.SignBox.Width.Should().BeGreaterThan(0);
		first.Number.Should().Be(1);
		Single(first.Marks).Box.MiddleY.Should().Be(first.SignBox.MiddleY);

		var second = places.Path[1].Card;
		second.SignBox.Width.Should().Be(0);
		second.Marks.Should().HaveCount(2);
		second.Marks[0].Box.Y.Should().BeGreaterThan(second.Labels[0].Box.Bottom);
		places.Blocks["last"].Card.Radius.Should().BeGreaterThan(first.Radius);
	}

	[VerifyTest]
	[Row("a `b` c", "a |b code| c")]
	[Row("**a b**", "a b bold")]
	[Row("**a `b`**", "a  bold|b bold code")]
	[Row("2 ** 3", "2 ** 3")]
	[Row("**a `b** c`", "**a |b** c code")]
	[Row("it's ` one", "it's ` one")]
	[Row("``", "``")]
	[Row("****", "****")]
	[Row("a<br>b", "a|\n|b")]
	public void CodeAndBoldWordsAreRuns(string text, string runs) =>
		string.Join('|', FigureTexts.Runs(text).Select(run => $"{run.Text}{(run.Bold ? " bold" : "")}{(run.Code ? " code" : "")}")).Should().Be(runs);

	[VerifyTest]
	public void AWordThatIsTooWideIsBroken()
	{
		var texts = new FigureTexts(TextMeasurer.Default, "sans-serif", default);
		var word = new string('m', 40) + "\U0001F600" + new string('w', 40);

		var lines = texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs($"a {word}`code` b<br>c"), 100);

		lines.Width.Should().BeLessThanOrEqualTo(100);
		string.Concat(lines.Lines.SelectMany(line => line.Runs).Select(run => run.Text)).Replace(" ", "", StringComparison.Ordinal).Should().Be($"a{word}codebc");
		lines.Lines.Where(line => char.IsLowSurrogate(line.Runs[0].Text[0])).Should().BeEmpty();
		Text(new FigureLines(FigureTextKind.Sentence, [lines.Lines[^1]], 1)).Should().Be("c");
		texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs("mm"), 1).Lines.Should().HaveCount(2);
		texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs("  "), 100).Lines.Should().BeEmpty();
	}

	[VerifyTest]
	public void ThePackedTopsAreTheNearestToTheWishes()
	{
		FigurePlacer.Pack([], [], []).Should().BeEmpty();
		FigurePlacer.Pack([40, 200], [1, 1], [64, 64]).Should().Equal([40.0, 200.0]);
		FigurePlacer.Pack([100, 100], [1, 1], [64, 64]).Should().Equal([56.0, 144.0]);
		FigurePlacer.Pack([100, 100], [10, 1], [64, 64]).Should().Equal([92.0, 180.0]);
		FigurePlacer.Pack([-40, 0], [1, 1], [64, 64]).Should().Equal([0.0, 88.0]);

		var gen =
			from count in Gen.Int[1, 8]
			from wishes in Gen.Int[-20, 200].Array[count]
			from weights in Gen.Int[1, 30].Array[count]
			from sizes in Gen.Int[1, 30].Array[count]
			from others in Gen.Int[0, 100].Array[count].Array[20]
			select (wishes.Order().Select(w => 4.0 * w).ToArray(), weights.Select(w => (double)w).ToArray(), sizes.Select(s => 8.0 * s).ToArray(), others);
		gen.Sample(sample =>
		{
			var (wishes, weights, sizes, others) = sample;
			var tops = FigurePlacer.Pack(wishes, weights, sizes);
			double Cost(double[] at) => at.Select((top, i) => weights[i] * (top - wishes[i]) * (top - wishes[i])).Sum();
			for (var i = 0; i < tops.Length; i++)
			{
				(tops[i] % 4).Should().Be(0);
				tops[i].Should().BeGreaterThanOrEqualTo(i == 0 ? 0 : tops[i - 1] + sizes[i - 1] + FigurePlacer.SideGap);
			}

			// The grid moves a run of blocks by 2 at most from where the sum is least.
			var least = Cost(tops) - (4 * weights.Sum());
			foreach (var gaps in others)
			{
				var other = new double[tops.Length];
				for (var i = 0; i < other.Length; i++)
				{
					other[i] = Math.Max((4 * gaps[i]) - 40, 0);
					other[i] = i == 0 ? other[i] : other[i - 1] + sizes[i - 1] + FigurePlacer.SideGap + other[i];
				}

				least.Should().BeLessThanOrEqualTo(Cost(other) + Slack);
			}
		});
	}

	[VerifyTest]
	public void ACancelledRenderStopsThePlacing()
	{
		var document = Parse(Sources.OnlineOrder);
		using var source = new CancellationTokenSource();
		source.Cancel();
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, cancellationToken: source.Token);

		Throws<OperationCanceledException>(() => new FigurePlacer(document, context));
	}

	private static void AssertPlaced(string name, FigureDocument document, FigurePlaces places)
	{
		var problems = new List<string>();
		var right = places.Direction == FigureDirection.Right;
		var path = places.Path;
		path.Should().HaveCount(document.Path!.Blocks.Count, name);
		places.Hops.Should().HaveCount(path.Count - 1, name);
		places.Left.Should().HaveCount(document.Left?.Blocks.Count ?? 0, name);
		places.Right.Should().HaveCount(document.Right?.Blocks.Count ?? 0, name);
		places.Row.Should().HaveCount(document.Row?.Blocks.Count ?? 0, name);
		for (var i = 0; i < path.Count; i++)
		{
			var (box, first) = (path[i].Box, path[0].Box);
			if (right ? box.MiddleY != first.MiddleY : box.MiddleX != first.MiddleX)
			{
				problems.Add($"{Name(path[i])} is not on the line of the path");
			}

			if (box.Width != first.Width)
			{
				problems.Add($"{Name(path[i])} has a width of its own");
			}

			if (i + 1 < path.Count)
			{
				var (hop, next) = (places.Hops[i], path[i + 1].Box);
				var joined = right
					? hop.X1 == box.Right && hop.X2 == next.X && hop.Y1 == box.MiddleY && hop.Y2 == hop.Y1
					: hop.Y1 == box.Bottom && hop.Y2 == next.Y && hop.X1 == box.MiddleX && hop.X2 == hop.X1;
				if (!joined || (right ? hop.X2 <= hop.X1 : hop.Y2 <= hop.Y1))
				{
					problems.Add($"the hop after {Name(path[i])} does not join it to the next");
				}

				if (hop.Diamond is { } diamond && (right ? diamond.MiddleY != hop.Y1 : diamond.MiddleX != hop.X1))
				{
					problems.Add($"the point after {Name(path[i])} is not on its hop");
				}
			}
		}

		var blocks = places.Row.Concat(path).Concat(places.Left).Concat(places.Right).ToList();
		var parts = new List<(string Name, FigureBox Box)>();
		foreach (var block in blocks)
		{
			var box = block.Box;
			if (box.X % 4 != 0 || box.Y % 4 != 0)
			{
				problems.Add($"{Name(block)} is not on the grid: {box.X}, {box.Y}");
			}

			// One more at each side, because blocks do not touch.
			parts.Add((Name(block), new FigureBox(box.X - 1, box.Y - 1, box.Width + 2, box.Height + 2)));
			AssertCard(block, problems);
		}

		void Add(string part, FigureLabel? label)
		{
			if (label is not null)
			{
				parts.Add(($"{part} '{Text(label.Text)}'", label.Box));
			}
		}

		foreach (var hop in places.Hops)
		{
			Add("the event", hop.Event);
			Add("the point", hop.Name);
			if (hop.Diamond is { } diamond)
			{
				parts.Add(("the diamond", diamond));
			}
		}

		foreach (var stub in places.Stubs)
		{
			foreach (var sentence in stub.Sentences)
			{
				Add("the stub", sentence.Label);
			}
		}

		foreach (var label in places.Labels)
		{
			Add("the label", label);
		}

		parts.Add(("the left channel", places.LeftChannel));
		parts.Add(("the right channel", places.RightChannel));
		for (var i = 0; i < parts.Count; i++)
		{
			var box = parts[i].Box;
			if (box.X < -1 - Slack || box.Y < -1 - Slack || box.Right > places.Width + 1 + Slack || box.Bottom > places.Height + 1 + Slack)
			{
				problems.Add($"{parts[i].Name} is off the picture");
			}

			for (var j = i + 1; j < parts.Count; j++)
			{
				// A channel starts at the edge of a block.
				var edge = j >= parts.Count - 2 ? 1 + Slack : Slack;
				if (Overlap(box, parts[j].Box, edge))
				{
					problems.Add($"{parts[i].Name} and {parts[j].Name} overlap");
				}
			}

			foreach (var hop in places.Hops)
			{
				var line = new FigureBox(hop.X1, hop.Y1, hop.X2 - hop.X1, hop.Y2 - hop.Y1);
				if (i >= blocks.Count && parts[i].Name != "the diamond" && box.Width > 0 && box.X < line.Right + 1 && box.Right > line.X - 1 && box.Y < line.Bottom + 1 && box.Bottom > line.Y - 1)
				{
					problems.Add($"{parts[i].Name} covers a line of the path");
				}
			}
		}

		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	private static void AssertCard(FigurePlacedBlock block, List<string> problems)
	{
		var card = block.Card;
		var parts = card.Labels.Select(label => (Name: $"'{Text(label.Text)}'", label.Box)).ToList();
		parts.AddRange(card.Marks.Select(mark => ($"the mark {mark.Name}", mark.Box)));
		parts.Add(("the sign", card.SignBox));
		parts.Add(("the number", card.NumberBox));
		for (var i = 0; i < parts.Count; i++)
		{
			var box = parts[i].Box;
			if (box.X < 0 || box.Y < 0 || box.Right > card.Width + Slack || box.Bottom > card.Height + Slack)
			{
				problems.Add($"{parts[i].Name} stands out of {Name(block)}");
			}

			for (var j = i + 1; j < parts.Count; j++)
			{
				if (Overlap(box, parts[j].Box, Slack))
				{
					problems.Add($"{parts[i].Name} and {parts[j].Name} overlap in {Name(block)}");
				}
			}
		}

		foreach (var mark in card.Marks)
		{
			var (box, text) = (mark.Box, mark.Label.Box);
			if (text.X < box.X || text.Right > box.Right || text.Y < box.Y || text.Bottom > box.Bottom)
			{
				problems.Add($"the name of the mark {mark.Name} stands out of it");
			}
		}
	}

	private static bool Overlap(FigureBox a, FigureBox b, double slack) =>
		a.Width > 0 && b.Width > 0 && a.X < b.Right - slack && b.X < a.Right - slack && a.Y < b.Bottom - slack && b.Y < a.Bottom - slack;

	private static string Name(FigurePlacedBlock block) => block.Card.Block.Display;

	private static string Text(FigureLines text) => string.Join(' ', text.Lines.Select(line => string.Concat(line.Runs.Select(run => run.Text))));

	private static double Middle(FigurePlaces places, string block) => Middle(places, places.Blocks[block].Box);

	private static double Middle(FigurePlaces places, FigureBox box) => places.Direction == FigureDirection.Right ? box.MiddleX : box.MiddleY;

	private static FigurePlaces Place(string source)
	{
		var document = Parse(source);
		return new FigurePlacer(document, Context(document)).Place();
	}

	private static FigureDocument Parse(string source) => (FigureDocument)Mermaid.Default.Parse(source);

	private static DiagramRenderContext Context(FigureDocument document) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited);

	/// <summary>Every place as text.</summary>
	private static string Dump(FigurePlaces places)
	{
		var text = new StringBuilder();
		void Box(string name, FigureBox box) => text.Append(name).Append(FormattableString.Invariant($" {box.X:R} {box.Y:R} {box.Width:R} {box.Height:R}\n"));
		void Label(FigureLabel? label)
		{
			if (label is not null)
			{
				Box(string.Join('/', label.Text.Lines.Select(line => string.Concat(line.Runs.Select(run => run.Text)))), label.Box);
			}
		}

		Box("picture", new FigureBox(0, 0, places.Width, places.Height));
		Box("left", places.LeftChannel);
		Box("right", places.RightChannel);
		foreach (var block in places.Row.Concat(places.Path).Concat(places.Left).Concat(places.Right))
		{
			Box(Name(block), block.Box);
			block.Card.Labels.ForEach(Label);
			block.Card.Marks.ForEach(mark => Box(mark.Name, mark.Box));
			Box("sign", block.Card.SignBox);
		}

		foreach (var hop in places.Hops)
		{
			Box("hop", new FigureBox(hop.X1, hop.Y1, hop.X2 - hop.X1, hop.Y2 - hop.Y1));
			Box("diamond", hop.Diamond ?? default);
			Label(hop.Event);
			Label(hop.Name);
		}

		foreach (var stub in places.Stubs)
		{
			Box("stub", new FigureBox(stub.X, stub.Y1, 0, stub.Y2 - stub.Y1));
			stub.Sentences.ForEach(sentence => Label(sentence.Label));
		}

		places.Labels.ForEach(Label);
		return text.ToString();
	}
}
