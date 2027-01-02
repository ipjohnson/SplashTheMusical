using System.Globalization;
using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Figure;

/// <summary>A figure's <c>nest</c> and <c>blocks:</c>: what a read keeps, each problem, the order of the shared blocks, where <see cref="FigureNestPlacer"/> puts them, and the edges that <see cref="FigureNestRouter"/> draws between them.</summary>
public class FigureNestTests
{
	/// <summary>The least distance between the border of a block and what it holds.</summary>
	private const double Inset = 16;

	// Lines 1 to 12. The cases put their lines after it, under the second chain or with no indent.
	private const string Start = """
		figure A key
		role own = ask
		mark old: made long ago
		nest Who keeps it
		  Owner [own]: Lives upstairs.
		    Porter: At the desk.
		      key: Opens the door.
		      bell: Rings.
		nest Where it hangs
		  House [old]: Three floors.
		    Board: Behind the desk.
		      key

		""";

	private const string NotHere = "warning UnusedWords: 'outlives' is not drawn here, because only a block of a 'nest' sits in another one. Leave it out, and say it in the sentence.";
	private const string Elsewhere = "3:6: " + NotHere;

	/// <summary>The least distance in CIELAB between two fills that a reader tells apart side by side. About 2.3 is just noticeable.</summary>
	private const double LeastStep = 2.3;

	/// <summary>Long names, sentences and headings, and words that do not break.</summary>
	private const string Crowded = """
		figure
		role own = ask: a role
		mark registered letter: signed for
		nest Everything that somebody has written down about the thing, in the order in which they wrote it
		  A holder with a long name that does not fit on one line of its frame [own, registered letter]: Its sentence is long as well, and it says more than anybody wants to read about one holder.
		    Verwaltungsvorschriftenprüfungskommission: One word.
		    Another holder whose name is long: It holds one.
		      The thing in the middle with a name of many words
		    Rechtsschutzversicherungsgesellschaften: Holds two.
		      Donaudampfschifffahrtsgesellschaft: One.
		      B: Two.
		nest Short
		  C [registered letter]: Short.
		    D: Short.
		      E: Short.
		        F: Short.
		          The thing in the middle with a name of many words
		blocks:
		  The thing in the middle with a name of many words [registered letter]: It stands in both, and its words are as long as those of its holders.
		    A key of some length: A value of some length, which needs more than one line
		    note: A note that is long enough for two lines of a block of this width.
		  F:
		    Verwaltungsvorschriftenprüfung: 12

		""";

	/// <summary>The first chain holds A and C, and the second B and C, so the first order cuts the block Right.</summary>
	private const string Reordered = """
		figure
		nest
		  Left: L.
		    A: 1.
		    B: 2.
		    C: 3.
		nest
		  Right: R.
		    A
		    C
		  Other: O.
		    B

		""";

	private const string OneChain = """
		figure
		nest What is in it
		  Basket: Wicker.
		    Cool bag: Keeps for five hours.
		      Lemonade: Two bottles.
		      Cheese: Three kinds.
		      Grapes: Red.
		      Butter: Salted.
		    Blanket: Wool.
		    Roll: Linen.
		      Fork: Steel.
		  Umbrella: Just in case.

		""";

	/// <summary>Edges between outer frames, between inner ones, down the seam, across it, around the outside, and back into a frame.</summary>
	private const string Edged = """
		figure
		kind water = other: where the water goes
		nest Left
		  A: First holder.
		    a1: One.
		    B: Inner.
		      b1: Two.
		      S: Shared one.
		  C: Second holder.
		    c1: Three.
		    S2: Shared two.
		nest Right
		  X: Outer right.
		    x1: Four.
		    Y: Inner right.
		      S
		      y1: Five.
		  Z [end]: Last.
		    S2
		    z1 [end]: Six.
		  A -> X: both outer
		  water B -> Y: both inner
		  c1 <-> x1: far away
		  S -> S2: down the seam
		  a1 -> y1
		  fail z1 -> X: back up to the frame that holds four things and has a long text

		""";

	/// <summary>A block in both chains that holds some, with edges between those, out of it at each side, and to it.</summary>
	private const string EdgedShared = """
		figure
		nest Who
		  Owner: One person.
		    Box: Of wood.
		      Coin: Old.
		      Letter: Older.
		    Key: On a hook.
		  Guest: For a week.
		  Coin -> Key: is locked up with
		  Letter -> Guest: is for
		nest Where
		  House: Small.
		    Box
		    Hall: Dark.
		  Coin -> Letter: lies under
		  Letter -> Hall: is read there
		  Guest -> Box: looks for

		""";

	/// <summary>The sources with an edge.</summary>
	public static IEnumerable<(string Name, string Source)> EdgedFigures() =>
	[
		("allotment-shed", FigureCorpusTests.Source("allotment-shed")),
		("edged", Edged),
		("edged shared", EdgedShared),
		("edged chain", OneChain + "  Lemonade -> Cheese: goes with it\n  Fork -> Grapes: picks them up\n  Umbrella -> Blanket: covers\n  Lemonade -> Cheese\n"),
		("edged crowded", Crowded.Replace("nest Short\n", "  Donaudampfschifffahrtsgesellschaft -> Verwaltungsvorschriftenprüfungskommission: Rindfleischetikettierungsüberwachungsaufgabenübertragungsgesetz\nnest Short\n  fail F -> B: a text that is long enough for three lines of the width that an edge has here\n", StringComparison.Ordinal)),
		("every part", LookCases.FigureNest),
	];

	public static IEnumerable<(string Name, string Source)> Cases() =>
		FigureCorpusTests.Cases().Select(name => (Name: name, Source: FigureCorpusTests.Source(name))).Where(item => item.Source.Contains("\nnest", StringComparison.Ordinal));

	public static IEnumerable<(string Name, string Source)> Figures() =>
		Cases().Append(("crowded", Crowded)).Append(("reordered", Reordered)).Append(("one chain", OneChain)).Append(("every part", LookCases.FigureNest)).Append(("start", Start))
			.Append(("not together", "figure\nnest\n  a: A.\n    b: B.\nnest\n  c: C.\n    d: D.\n")).Append(("shared alone", "figure\nnest\n  a: A.\nnest\n  a\n"))
			.Concat(EdgedFigures().Where(item => item.Name.StartsWith("edged", StringComparison.Ordinal)));

	[VerifyTest]
	public void TheCorpusHasFourCases() => Cases().Select(item => item.Name).Should().Contain("tenant-project").And.Contain("street-market").And.Contain("photo-sorter").And.Contain("allotment-shed");

	[VerifyTest]
	public void AReadKeepsWhatTheSourceSaid()
	{
		var (document, problems) = FigureReaderTests.Parse("""
			figure
			role own = ask
			mark old: made long ago
			blocks:
			  `key 7` [old]: Opens the **front** door.
			    Cut: twice
			    note: One is lost.
			  Board:
			    Built: 1920
			nest: Who keeps it
			  Owner [own]: Lives upstairs.
			    "a, b" + c: Two names.
			    `key 7`
			  Nobody [end]
			nest
			  Board: Behind the desk.
			    `key 7`
			      tag: Blue.
			""");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		static string Written(List<FigureNested> blocks) => string.Join(", ", blocks.Select(nested => nested.Block.Display + (nested.Held.Count == 0 ? "" : $" ({Written(nested.Held)})")));
		string.Join('|', figure.Nests.Select(nest => $"{nest.Heading}: {Written(nest.Blocks)}")).Should().Be("Who keeps it: Owner (a, b + c, key 7), Nobody|: Board (key 7 (tag))");
		var key = figure.Nests[0].Blocks[0].Held[1].Block;
		ReferenceEquals(key, figure.Nests[1].Blocks[0].Held[0].Block).Should().BeTrue("one block stands in both chains");
		(key.Names[0].Code, key.Sentence, key.Rows[0].Heading, key.Rows[0].Text, key.Notes[0]).Should().Be((true, "Opens the **front** door.", "Cut", "twice", "One is lost."));
		key.Marks.Should().Equal(["old"]);
		figure.Nests[0].Blocks[0].Held[0].Block.Names.Should().HaveCount(2);
		(figure.Nests[0].Blocks[0].Block.Role, figure.Nests[0].Blocks[1].Block.End).Should().Be(("own", true));
		figure.Nests[1].Blocks[0].Block.Rows[0].Text.Should().Be("1920");
		RoundTripPropertyTests.AssertRoundTrips(figure);
	}

	/// <summary>The criterion of the arrangement: each block stands inside the one that holds it, and one of two chains inside both.</summary>
	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void EachBlockStandsInsideTheBlockThatHoldsIt(string name, string source)
	{
		var (document, places) = Place(source);
		var problems = Outside(document, places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void ACaseHasNoFault(string name, string source)
	{
		var (document, places) = Place(source);
		var problems = FigureLayoutCheck.Problems(document, places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	/// <summary>A line or a text may be left out of a crowded figure with a warning, which is rare, and nothing else may be wrong.</summary>
	[VerifyTest]
	public void TheRulesHoldForRandomChains()
	{
		var (edges, leftOut) = (0, 0);
		FigureGenerator.Nests.Sample(
			document =>
			{
				var reports = new List<MermaidDiagnostic>();
				var places = Place(document, reports);
				var found = FigureLayoutCheck.Problems(document, places).ToLookup(FigureLayoutCheck.IsLeftOut);
				var problems = Outside(document, places).Concat(found[false]).ToList();
				problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{Mermaid.Default.Write(document)}");
				reports.Should().HaveCount(found[true].Count(), "what is left out is reported");
				_ = Interlocked.Add(ref edges, document.Nests.Sum(nest => nest.Edges.Count));
				_ = Interlocked.Add(ref leftOut, reports.Count);
			},
			iter: 2000);

		edges.Should().BeGreaterThan(1000);
		((double)leftOut / edges).Should().BeLessThan(0.02);
	}

	/// <summary>The criterion of an edge: its line goes from the one block to the other and crosses only the frames of one of them, and its text stands beside it.</summary>
	[VerifyTest]
	[RowSource(nameof(EdgedFigures))]
	public void EachEdgeIsDrawnWithItsText(string name, string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		var reports = new List<MermaidDiagnostic>();
		var places = Place(document, reports);
		var edges = document.Nests.SelectMany(nest => nest.Edges).ToList();

		reports.Should().BeEmpty(name);
		edges.Should().NotBeEmpty();
		places.Routes.Select(route => route.Edge).Should().Equal(edges);
		FigureLayoutCheck.Problems(document, places).Should().BeEmpty(name);
		foreach (var route in places.Routes)
		{
			var line = Single(route.Lines);
			(line.HasArrowAtStart, line.HasArrowAtEnd).Should().Be((((FigureChain)route.Edge).Stops[1].Both, true));
			foreach (var chip in route.Chips)
			{
				var nearest = line.Points.Skip(1).Select((to, i) => Away(chip.Box, line.Points[i], to)).Min();
				nearest.Should().BeLessThanOrEqualTo(8, "a text stands beside its own line");
			}
		}

		static double Away(FigureBox box, FigurePoint from, FigurePoint to) =>
			Math.Max(0, Math.Max(box.X - Math.Max(from.X, to.X), Math.Min(from.X, to.X) - box.Right)) + Math.Max(0, Math.Max(box.Y - Math.Max(from.Y, to.Y), Math.Min(from.Y, to.Y) - box.Bottom));
	}

	/// <summary>The check finds a line that crosses a frame of neither block, that misses its block, that runs along a border, and a text on one.</summary>
	[VerifyTest]
	public void TheCheckFindsALineInAFrameOfNeitherBlock()
	{
		const string Source = "figure\nnest\n  a: A.\n  F: F.\n    f: f.\n  b: B.\n  a -> b: goes\nnest\n  c: C.\n    a\n";
		var (document, places) = Place(Source);
		var (a, b) = (NotNull(places.Nest).Shared[0].Box, NotNull(places.Nest).Cards.Single(card => card.Card.Block.Display == "b").Box);
		var frame = NotNull(places.Nest).Frames.Single(item => item.Block.Display == "F").Box;
		FigureLayoutCheck.Problems(document, places).Should().BeEmpty();

		List<string> With(params FigurePoint[] points)
		{
			var route = places.Routes[0];
			route.Lines[0] = new FigureStroke([.. points], hasArrowAtStart: false, hasArrowAtEnd: true);
			return FigureLayoutCheck.Problems(document, places);
		}

		var x = frame.Right - 12;
		With(new(x, a.Bottom), new(x, b.Y)).Should().Contain("the line of 'a -> b' is in the frame of 'F', which holds neither of its blocks").And.Contain("the line of 'a -> b' crosses the border of 'F'");
		With(new(frame.Right + 4, a.Bottom), new(frame.Right + 4, b.Y)).Should().Contain("the line of 'a -> b' runs along the border of 'F'").And.Contain("the line of 'a -> b' does not end at the border of 'b'");
		places.Routes.Clear();
		FigureLayoutCheck.Problems(document, places).Should().Equal(["the line of 'a -> b' is not drawn"]);
	}

	/// <summary>A block has room for so many lines. The others are left out, and a warning names each.</summary>
	[VerifyTest]
	public void AnEdgeWithNoWayIsLeftOutWithAWarning()
	{
		var source = "figure\nnest\n  a: A.\n  b: B.\n" + string.Concat(Enumerable.Repeat("  a -> b\n", 90)) + "nest\n  c: C.\n    a\n";
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		var reports = new List<MermaidDiagnostic>();
		var places = Place(document, reports);

		places.Routes.Count.Should().BeGreaterThan(5);
		reports.Should().HaveCount(90 - places.Routes.Count);
		reports.All(report => report.Code == FigureProblems.NoRoomForEdge && report.Severity == DiagnosticSeverity.Warning && report.Line >= 5).Should().BeTrue();
		reports[0].Message.Should().Be("The edge from 'a' to 'b' is not drawn, because its line has no way that crosses no block and no text. Leave out an edge that says what another one says.");
		FigureLayoutCheck.Problems(document, places).All(problem => problem == "the line of 'a -> b' is not drawn").Should().BeTrue();
	}

	/// <summary>An edge that no parse gives has no picture, and says why.</summary>
	[VerifyTest]
	[Row("bell", "zebra")]
	[Row("bell", "Owner")]
	[Row("House", "key")]
	[Row("bell", "bell")]
	public void AnEdgeThatNoParseGivesIsRefused(string from, string to)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(Start);
		static FigureStop Stop(string name) => new([new FigureEnd(FigureEndKind.Block, [name])]);
		document.Nests[1].Edges.Add(new FigureChain { Stops = [Stop(from), Stop(to)] });

		Throws<ArgumentException>(() => Place(document));
	}

	/// <summary>A figure without an edge has no group for lines, and the gaps of one without them.</summary>
	[VerifyTest]
	public void AnEdgeAloneMakesRoomForLines()
	{
		static int Groups(string source) => XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Count(e => (string?)e.Attribute("class") == "stm-figure-lines");
		Groups(Start).Should().Be(0);
		Groups(Start + "  bell -> Board: rings\n").Should().Be(1);

		static double Gap(string source)
		{
			var nest = NotNull(Place(source).Places.Nest);
			return NotNull(nest.Seam) - nest.Cards.Single(card => card.Card.Block.Display == "bell").Box.Right;
		}

		Gap(Start).Should().Be(Inset);
		Gap(Start + "  bell -> Board: rings\n").Should().Be(24);
	}

	/// <summary>The check finds a block that is moved out of its holder, and names both.</summary>
	[VerifyTest]
	public void TheCheckFindsABlockOutsideItsHolder()
	{
		var (document, places) = Place(Start);
		var board = NotNull(places.Nest).Frames.Single(frame => frame.Block.Display == "Board");
		board.Box = new FigureBox(board.Box.X, board.Box.Y, board.Box.Width, board.Box.Height - 20);

		Outside(document, places).Should().Equal(["'key' stands outside 'Board'"]);
	}

	[VerifyTest]
	public void TheChainsCloseInFromTheLeftAndFromTheRight()
	{
		var (document, places) = Place(FigureCorpusTests.Source("tenant-project"));
		var nest = NotNull(places.Nest);
		var boxes = Boxes(nest);
		var seam = NotNull(nest.Seam);
		FigureBox Box(string name) => boxes[FigureChains.Blocks(document.Nests).Single(block => block.Display == name)];

		seam.Should().Be(places.Width / 2);
		(Box("Tenant").X, Box("Tenant").Right, Box("Workspace").X, Box("Workspace").Right).Should().Be((0, seam, Inset, seam));
		(Box("Region").X, Box("Region").Right, Box("Machine pool").X, Box("Machine pool").Right).Should().Be((seam, places.Width, seam, places.Width - Inset));
		Box("People").Right.Should().Be(seam - Inset);
		Box("Other tenants' projects").X.Should().Be(seam + Inset);
		(Box("Project").X + (Box("Project").Width / 2)).Should().Be(seam);
		Box("Tenant").Bottom.Should().Be(Box("Region").Bottom, "the outer frames end together");
		places.Labels.Select(label => (FigureLayoutCheck.Text(label.Text), label.X)).Should().Equal([("What the tenant holds", 0), ("What it may use", seam)]);
		Box("Project").Y.Should().BeGreaterThanOrEqualTo(Math.Max(Box("Shared files").Bottom, Box("Other tenants' projects").Bottom) + Inset, "a shared block waits for both halves");
	}

	[VerifyTest]
	public void BlocksOfOneParentStandBesideEachOtherWhereTwoHaveRoom()
	{
		var (_, places) = Place(OneChain);
		var cards = NotNull(places.Nest).Cards.ToDictionary(card => card.Card.Block.Display, card => card.Box);

		(cards["Lemonade"].Y, cards["Lemonade"].Height).Should().Be((cards["Cheese"].Y, cards["Cheese"].Height));
		cards["Cheese"].X.Should().Be(cards["Lemonade"].Right + Inset);
		cards["Butter"].Y.Should().BeGreaterThan(cards["Lemonade"].Bottom);
		NotNull(places.Nest).Seam.HasValue.Should().BeFalse();
		NotNull(places.Nest).Frames.All(frame => frame.Opening == FigureNestOpening.None).Should().BeTrue("one chain has closed frames");
	}

	/// <summary>The blocks of both chains stand in the order of the first one, unless that cuts a block of the second.</summary>
	[VerifyTest]
	public void TheSharedBlocksTakeTheFirstOrderThatCutsNoBlock()
	{
		Shared(Reordered).Should().Be("A, C, B");
		Shared(FigureCorpusTests.Source("street-market")).Should().Be("Bread stall, Soup kitchen, Pottery stall");
		static string Shared(string source)
		{
			var nest = NotNull(Place(source).Places.Nest);
			return string.Join(", ", nest.Shared.Select(block => (block.Box.Y, block.Card.Block.Display)).Concat(nest.Frames.Where(frame => frame.IsShared).Select(frame => (frame.Box.Y, frame.Block.Display))).OrderBy(block => block.Y).Select(block => block.Display));
		}
	}

	/// <summary>The order is the first of all orders that keep each block whole, as a search through every one of them finds it, and there is none when that finds none.</summary>
	[VerifyTest]
	public void TheOrderIsTheOneThatASearchOfAllFinds()
	{
		var (found, refused) = (0, 0);
		Check.Sample(
			Gen.Select(Gen.Int[2, 6], Gen.Int[0, 99].Array[40], Gen.Int[0, 99].Array[40]),
			(count, first, second) =>
			{
				var blocks = Enumerable.Range(0, count).Select(i => new FigureBlock { Names = [new FigureName($"{i}", false)] }).ToList();
				var nests = new List<FigureNest> { Chain(blocks, first), Chain(blocks, second) };
				var sets = new List<HashSet<FigureBlock>>();
				nests.ForEach(nest => Held(nest.Blocks, sets));
				var inFirst = FigureChains.Blocks([nests[0]]).Where(blocks.Contains).ToList();

				// An order of a tree's leaves may turn over what a holder has, so the first is by the first block that differs.
				var expected = Orders(inFirst).FirstOrDefault(order => sets.TrueForAll(set => Follow(order, set)));
				var order = FigureNestOrder.Of(nests[0], nests[1], FigureChains.Shared(nests), default, out var cut, out var held);

				_ = Interlocked.Increment(ref expected is null ? ref refused : ref found);
				(order is null).Should().Be(expected is null, "an order is given exactly when there is one");
				if (order is not null)
				{
					order.Should().Equal(NotNull(expected));
				}
				else
				{
					held.Should().HaveCount(Held([NotNull(cut)], []).Count);
				}
			},
			iter: 5000);

		found.Should().BeGreaterThan(500);
		refused.Should().BeGreaterThan(50);
	}

	/// <summary>An edge stands under either chain and names a block of any, one that a later line has too, and a write keeps it.</summary>
	[VerifyTest]
	public void AReadKeepsTheEdges()
	{
		var (document, problems) = FigureReaderTests.Parse("""
			figure
			kind water = other: where it goes
			nest
			  water tank + tub -> `bed 7`: a **hose**
			  Yard: Y.
			    tank + tub: T.
			    "fail safe": F.
			nest
			  Plot: P.
			    `bed 7`: B.
			  "fail safe" <-> Plot
			  fail Yard -> Plot: no path: a wall
			""");

		problems.Should().Equal(["8:1: warning NoSharedBlock: No block sits in both chains, so they do not meet. Write the name of the block that they have in common in both, or write two figures."]);
		var figure = NotNull(document);
		static string Written(FigureChain edge) => $"{edge.Kind}|{string.Join(" + ", edge.Stops[0].Ends[0].Names)}|{edge.Stops[1].Both}|{string.Join(" + ", edge.Stops[1].Ends[0].Names)}|{edge.Text}|{edge.Line}";
		figure.Nests[0].Edges.Select(Written).Should().Equal(["water|tank + tub|False|bed 7|a **hose**|4"]);
		figure.Nests[1].Edges.Select(Written).Should().Equal(["|fail safe|True|Plot||11", "fail|Yard|False|Plot|no path: a wall|12"]);
		RoundTripPropertyTests.AssertRoundTrips(figure);
	}

	/// <summary>A line whose block was refused is no second problem.</summary>
	[VerifyTest]
	public void AnEdgeToARefusedBlockIsNoSecondProblem() =>
		FigureReaderTests.Parse("figure\nnest\n  a [wrok]: A.\n  join table: J.\n  b: B.\n  a -> b\n  b -> \"join table\"\nnest\n  c: C.\n    b\n").Problems.Where(problem => problem.Contains(" error ", StringComparison.Ordinal)).Should().HaveCount(2);

	[VerifyTest]
	public void TheStartOfTheCasesHasNoProblem() => FigureReaderTests.Parse(Start).Problems.Should().BeEmpty();

	/// <summary>The criterion of the language: a block that would hold itself is refused with the blocks between it and itself.</summary>
	[VerifyTest]
	[Row("      a: A.\n        House", "14:9: error HoldsItself: 'House' would hold itself: House > Board > a > House. Leave one of these lines out, or give this block another name.")]
	[Row("    a: A.\n      a", "14:7: error HoldsItself: 'a' would hold itself: a > a. Leave one of these lines out, or give this block another name.")]
	[Row("        Porter", "13:9: error HoldsItself: 'Porter' would hold itself: Porter > key > Porter. Leave one of these lines out, or give this block another name.")]
	[Row("        a: A.\n          Owner", "14:11: error HoldsItself: 'Owner' would hold itself: Owner > Porter > key > a > Owner. Leave one of these lines out, or give this block another name.")]
	public void ABlockThatWouldHoldItselfIsRefusedWithTheChain(string lines, string problem)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		problems.Should().Equal([problem]);
	}

	[VerifyTest]
	[Row("    key", "13:5: error DuplicateName: 'key' stands on line 12 of this chain already, and a block sits in one place of a chain. Give this block another name, or write the other place in a second 'nest'.")]
	[Row("nest A third\n  a: A.", "13:1: error TooManyChains: A figure has two chains at most, which close in from the left and from the right, and this is another one. Write two figures, or make one chain a 'mark' of its blocks.")]
	[Row("      key: Again.", "13:7: error DuplicateName: 'key' stands on line 12 of this chain already, and a block sits in one place of a chain. Give this block another name, or write the other place in a second 'nest'.")]
	[Row("    bell: Loud.", "13:5: error DuplicateLine: Line 8 gives 'bell' its sentence already. Write them in one place.")]
	[Row("    bell [own]\nblocks:\n  bell [old]: Loud.", "15:3: error DuplicateLine: Line 13 gives 'bell' its role and its marks already. Write them in one place.|15:3: error DuplicateLine: Line 8 gives 'bell' its sentence already. Write them in one place.")]
	[Row("    a [wrok]: A.", "13:8: error UnknownRole: 'wrok' is neither a role nor a mark of this figure. Define it with no indent: 'role wrok = <tone>: <what it says>' or 'mark wrok: <what it says>'.")]
	[Row("    note: A note.", "13:5: error InvalidIndent: A line under a block of a chain is a block inside it. Write a note under the block's name in 'blocks:'.")]
	[Row("    bell -> Board", "13:5: error MisplacedEdge: An edge stands under its 'nest' with the indent of the outermost blocks, and this one has more: 'from -> to: what happens'.")]
	[Row("bell -> Board", "13:1: error UnknownKey: An edge has an indent, and stands under a 'nest' with the indent of its outermost blocks.")]
	[Row("  bell -> key, Board: rings", "13:3: error InvalidLine: An edge of a 'nest' joins two blocks, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  bell -> key -> Board", "13:3: error InvalidLine: An edge of a 'nest' joins two blocks, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  fail join -> key: rings\n    bell: twice", "13:8: error InvalidLine: An edge of a 'nest' joins two blocks, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  any -> key", "13:3: error InvalidLine: An edge of a 'nest' joins two blocks, 'from -> to: what happens'. Write each on a line of its own, and with no 'join' and no 'any'.")]
	[Row("  bell -> ", "13:3: error InvalidLine: An edge names a block at each side of its arrow. Write 'from -> to: what happens'.")]
	[Row("  bell -> (key)", "13:11: error UnknownPoint: The edge 'bell -> (key)' names no point '(key)'. A point stands on a hop of the path: '> what happens > (key)'.")]
	[Row("  bell -> kye", "13:11: error UnknownBlock: The edge 'bell -> kye' names no block 'kye'. Did you mean 'key'?")]
	[Row("  bell -> zebra", "13:11: error UnknownBlock: The edge 'bell -> zebra' names no block 'zebra'. Write a line for it under a 'nest': 'zebra: <what it is>'.")]
	[Row("  blue bell -> key", "13:3: error UnknownKind: 'blue' is not a kind of this figure. The kinds are flow, fail and act. Write one of them, or define it with no indent: 'kind blue = <tone>: <what it says>'.")]
	[Row("  bell -> bell: rings", "13:3: error InvalidLine: The edge starts and ends at 'bell', and an edge of a 'nest' joins two blocks. Say what the block does to itself in its sentence.")]
	[Row("  Owner -> bell: hears", "13:3: error EdgeToHolder: 'Owner' holds 'bell', and its frame says so already. Leave the edge out, or write one from 'bell' to a block outside 'Owner'.")]
	[Row("  fail bell <-> Porter", "13:8: error EdgeToHolder: 'Porter' holds 'bell', and its frame says so already. Leave the edge out, or write one from 'bell' to a block outside 'Porter'.")]
	[Row("      tag: Blue.\n  tag -> House", "14:3: error EdgeToHolder: 'House' holds 'tag', and its frame says so already. Leave the edge out, or write one from 'tag' to a block outside 'House'.")]
	[Row("  bell -> Board\n    note: Loud.", "14:5: error InvalidIndent: The line has more indent than an edge that is not a 'join' above it, which takes no lines. Give both the same indent.")]
	[Row("    a + a: A.", "13:5: error DuplicateName: The block has the name 'a' twice.")]
	[Row("    a + bell: A.", "13:5: error DuplicateName: 'a + bell' joins names that are not one block, which 'bell' of line 8 is. Write the names of a block the same way wherever it stands.")]
	[Row("    a [outlives, outlives]: A.", "13:18: error TwoRoles: 'outlives' stands twice in the brackets.")]
	[Row("    a [outlive]: A.", "13:8: error UnknownRole: 'outlive' is neither a role nor a mark of this figure. Did you mean 'outlives'?")]
	[Row("role outlives = ask", "13:6: error DuplicateName: 'outlives' says in every 'nest' already that a block outlives the one that holds it. Give this role another name.")]
	[Row("mark outlives: stays", "13:6: error DuplicateName: 'outlives' says in every 'nest' already that a block outlives the one that holds it. Give this mark another name.")]
	[Row("    bell [outlives]\nblocks:\n  bell [old]", "15:3: error DuplicateLine: Line 13 gives 'bell' its role and its marks already. Write them in one place.")]
	[Row("blocks:\n  kye: Text.", "14:3: error UnknownBlock: 'blocks:' says more about the blocks of the figure, and none has the name 'kye'. Did you mean 'key'?")]
	[Row("blocks:\n  zebra: Text.", "14:3: error UnknownBlock: 'blocks:' says more about the blocks of the figure, and none has the name 'zebra'. Write where the block stands first, and here what its line has no room for.")]
	[Row("blocks:\n  bell\n  bell", "15:3: error DuplicateName: 'bell' stands on line 14 of 'blocks:' already. Write both as one.")]
	[Row("blocks:\n  bell -> key", "14:3: error MisplacedEdge: 'blocks:' says more about one block on each line, and has no arrow: 'name [role, mark]: what it is'. An edge stands under a 'nest'.")]
	[Row("blocks:\n  note: Text.", "14:3: error InvalidIndent: A note about a block has more indent than the block's name, and stands on a line under it.")]
	[Row("blocks: More\n  bell", "13:9: error InvalidLine: 'blocks:' has no text. Write the name of each block on an indented line under it.")]
	[Row("table:\n  Cut: twice", "13:1: error TwoArrangements: 'table:' stands under a 'path:' or under tracks, and the 'nest' of line 4 makes this a figure of blocks inside blocks. Write what a row says under the name of its block in 'blocks:'.")]
	[Row("path:\n  a: A.", "13:1: error TwoArrangements: 'path' and the 'nest' of line 4 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	public void AnErrorStopsARenderAndSaysWhatToWrite(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		string.Join('|', problems.Where(problem => problem.Contains(" error ", StringComparison.Ordinal))).Should().Be(expected);
	}

	[VerifyTest]
	[Row("nest", "2:1: error NoArrangement: 'nest' has no block. Write each on an indented line, 'name [role, mark]: what it is', and what sits in it on lines with more indent under it.")]
	[Row("nest\n  a -> b", "2:1: error NoArrangement: 'nest' has no block. Write each on an indented line, 'name [role, mark]: what it is', and what sits in it on lines with more indent under it.|3:3: error UnknownBlock: The edge 'a -> b' names no block 'a'. Write a line for it under a 'nest': 'a: <what it is>'.|3:8: error UnknownBlock: The edge 'a -> b' names no block 'b'. Write a line for it under a 'nest': 'b: <what it is>'.")]
	[Row("nest:heading\n  a: A.", "2:1: error InvalidLine: Write 'nest <heading>', with a space after the word.")]
	[Row("nest\n  a: A.", "2:1: warning OneChain: The figure has one chain, which is a tree. Write a 'treeView-beta' or a 'mindmap' for it, or a second 'nest' for the other things that one of its blocks sits in.")]
	[Row("nest\n  a: A.\nnest\n  b: B.", "4:1: warning NoSharedBlock: No block sits in both chains, so they do not meet. Write the name of the block that they have in common in both, or write two figures.")]
	[Row("nest\n  a: A.\n    c\nnest\n  b [end]\n    c", "4:5: warning NoSentence: The block 'c' has no sentence. Say in one sentence what it is, here or under its name in 'blocks:'.")]
	[Row("path:\n  a: A.\nblocks:\n  a:\n    H: t", "4:1: error TwoArrangements: 'blocks:' goes with 'map:' and with 'nest', and the 'path' of line 2 makes this another figure. Write 'Heading: text' on indented lines under the block itself.")]
	[Row("nest\n  a: A.\n    s: S.\n      x: X.\nnest\n  b: B.\n    s\n    x", "9:5: error TwoHolders: 'x' sits in 's' on line 5 and in 'b' here. 's' sits in both chains already, and so does all that is in it. Write 'x' in one chain alone, or under the same block in both.")]
	[Row("nest\n  A: 1.\n    a: a.\n    b: b.\n  B: 2.\n    c: c.\n    d: d.\nnest\n  C: 3.\n    a\n    c\n  D: 4.\n    b\n    d", "13:3: error TangledChains: 'D' holds 'b' and 'd', and no order of the blocks in both chains keeps it whole with every other block that holds two of them. Leave one of these blocks out of a chain, or write two figures.")]
	public void AFigureThatLacksAPartSaysSo(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\n{lines}\n");

		string.Join('|', problems).Should().Be(expected);
		(document is null).Should().Be(expected.Contains(" error ", StringComparison.Ordinal));
	}

	/// <summary>A block that outlives its holder says so on a line of a chain or under <c>blocks:</c>, and a write keeps the word.</summary>
	[VerifyTest]
	[Row("    Chest [outlives]: Oak.", "", "Chest")]
	[Row("    Chest [old, outlives]: Oak.\n      Lid: Flat.", "", "Chest")]
	[Row("", "  key [outlives]:\n    Cut: twice", "key")]
	public void ABlockMayOutliveTheOneThatHoldsIt(string line, string detail, string name)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + line + "\nblocks:\n  Board:\n    Built: 1920\n" + detail + "\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		FigureChains.Outliving(figure.Nests).Select(block => block.Display).Should().Equal([name]);
		RoundTripPropertyTests.AssertRoundTrips(figure);
	}

	/// <summary>The word is not drawn on a block that nothing holds or in another arrangement, and a write keeps it there too.</summary>
	[VerifyTest]
	[Row("nest\n  a [outlives]: A.\n    c: C.\nnest\n  b: B.\n    c", "3:6: warning UnusedWords: 'outlives' is not drawn, because 'a' sits in no block that it could outlive. Leave it out, or write the block under the one that holds it.")]
	[Row("path:\n  a [outlives]: A.\n  b: B.", Elsewhere)]
	[Row("outcomes:\n  a [outlives]: A.\nquestions:\n  Is it?\n    Yes -> a", Elsewhere)]
	[Row("stages:\n  a\n  b\ntrack T: t.\n  a\n  b\ntrack U: u.\n  a [outlives]: A.", "9:6: " + NotHere)]
	[Row("time 0 .. 9 min\nlane L: l.\n  a [outlives] 1 .. 2: A.", "4:6: " + NotHere)]
	[Row("map:\n  a [outlives]: A.\n  b: B.\nroute R: r.\n  a -> b: goes", Elsewhere)]
	public void AWordThatIsNotDrawnIsAWarning(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse($"figure\n{lines}\n");

		string.Join('|', problems).Should().Be(expected);
		RoundTripPropertyTests.AssertRoundTrips(NotNull(document));
	}

	/// <summary>A figure of another arrangement may have a role or a mark with the name.</summary>
	[VerifyTest]
	[Row("role outlives = ask")]
	[Row("mark outlives: stays")]
	public void AnotherArrangementMayDefineTheWord(string definition) =>
		FigureReaderTests.Parse($"figure\n{definition}\npath:\n  a [outlives]: A.\n  b: B.\n").Problems.Should().BeEmpty();

	/// <summary>Each block that outlives its holder is dashed, whatever it is drawn as, no other one is, and the legend says what it means.</summary>
	[VerifyTest]
	public void ABlockThatOutlivesItsHolderHasADashedOutlineInEveryLook()
	{
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var picture = new FigureNestPicture(DiagramTonesTests.Host.RenderSvg(LookCases.FigureNest, options with { Output = output }), "#ffffff");

				picture.Shapes.Where(shape => shape.IsDashed).Select(shape => $"{shape.Class} {shape.Name}").Order(StringComparer.Ordinal).Should()
					.Equal(["stm-figure-card Safe", "stm-figure-card key 7", "stm-figure-frame Drawer", "stm-figure-frame Porter", "stm-figure-shared Key ring"], $"{look} {output}");
				picture.Legend.Should().Contain("Dashed outline: outlives the block that holds it", look);
			}
		}

		new FigureNestPicture(Mermaid.Default.RenderSvg(Start), "#ffffff").Legend.Should().NotContain("outlives");
		new FigureNestPicture(Mermaid.Default.RenderSvg(Start + "  fail bell -> Board: rings\n"), "#ffffff").Legend.Should().Contain("Fail: something went wrong", "an edge's kind is in the legend");
		new FigureNestPicture(Mermaid.Default.RenderSvg(LookCases.FigureNest.Replace(", outlives]", "]", StringComparison.Ordinal).Replace(" [outlives]", "", StringComparison.Ordinal)), "#ffffff").Shapes.Where(shape => shape.IsDashed).Should().BeEmpty();
	}

	/// <summary>
	/// The contrast of what is drawn, in every look: a text on the fill it lies on, and an outline and a sign on what is at
	/// each side of them. The line of an edge is held to every fill it runs over, and its text to the one it lies on.
	/// </summary>
	[VerifyTest]
	public void TextOutlinesAndSignsKeepTheirContrastInEveryLook()
	{
		var problems = new List<string>();
		var sources = Cases().Append(("every part", LookCases.FigureNest)).Append(("edged", Edged)).Concat(Enum.GetValues<DiagramTone>().Select(tone => ($"deep {tone}", Deep(tone)))).ToList();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var background = Colors(options).Background;
			foreach (var (name, source) in sources)
			{
				var picture = new FigureNestPicture(DiagramTonesTests.Host.RenderSvg(source, options), background);
				picture.Signs.Should().NotBeEmpty($"{name} in {look}");
				(picture.Lines > 0).Should().Be(source.Contains(" -> ", StringComparison.Ordinal), $"the lines of {name} in {look} are measured");
				problems.AddRange(picture.LowContrasts().Select(problem => $"{name} in {look}: {problem}").Distinct());
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(40))}");
	}

	/// <summary>The measure finds a text, an outline and a sign that are too faint, and names each.</summary>
	[VerifyTest]
	public void TheMeasureFindsWhatIsTooFaint()
	{
		const string Svg = """
			<svg xmlns="http://www.w3.org/2000/svg"><g class="stm-figure-blocks">
			<rect class="stm-figure-frame" x="0" y="0" width="200" height="100" fill="#ffffff" stroke="#cccccc" stroke-width="2"/>
			<g class="stm-figure-block" transform="translate(10, 10)"><g class="stm-tone-sign" transform="translate(150, 10)"><circle r="6" fill="#dddddd"/></g><text x="0" y="12" fill="#999999">House</text></g>
			</g></svg>
			""";

		new FigureNestPicture(Svg, "#ffffff").LowContrasts().Select(problem => problem.Split(':')[0]).Distinct().Should().Equal(["text 'House'", "outline of 'House'", "sign of 'House'"]);
	}

	/// <summary>Each level of a tone differs from the one around it, and is further from the background, in every look.</summary>
	[VerifyTest]
	public void EachLevelOfAToneDiffersFromTheOneAroundIt()
	{
		var problems = new List<string>();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var colors = Colors(options);
			foreach (var tone in Enum.GetValues<DiagramTone>())
			{
				var around = colors.Background;
				for (var level = 0; level < FigureColors.FrameLevels + 4; level++)
				{
					var fill = colors.FrameFill(tone, level);
					Check(fill, around, $"level {level} and what is around it");
					if (level < FigureColors.FrameLevels && FigureNestPicture.Distance(fill, colors.Background) <= FigureNestPicture.Distance(around, colors.Background))
					{
						problems.Add($"{look} {tone}: level {level} is no further from the background than the level around it");
					}

					around = fill;
				}

				void Check(string a, string b, string what)
				{
					if (FigureNestPicture.Distance(a, b) < LeastStep)
					{
						problems.Add(string.Create(CultureInfo.InvariantCulture, $"{look} {tone}: {what} are {FigureNestPicture.Distance(a, b):0.00} apart"));
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(60))}");
	}

	/// <summary>A card in a frame of its own tone stands out from it, at every level and in every look.</summary>
	[VerifyTest]
	public void ACardStandsOutFromAFrameOfItsTone()
	{
		var problems = new List<string>();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var background = Colors(options).Background;
			foreach (var tone in Enum.GetValues<DiagramTone>())
			{
				var source = $"figure\nrole own = {FigureSyntax.WordOf(tone)}\nnest\n" + string.Concat(Enumerable.Range(0, FigureColors.FrameLevels).Select(i => $"{new string(' ', (i + 1) * 2)}b{i} [own]: B.\n{new string(' ', (i + 2) * 2)}c{i} [own]: C.\n"));
				var shapes = new FigureNestPicture(DiagramTonesTests.Host.RenderSvg(source, options), background).Shapes.Where(shape => shape.Class == "stm-figure-card").ToList();
				shapes.Should().HaveCount(FigureColors.FrameLevels);
				problems.AddRange(shapes.Where(shape => FigureNestPicture.Distance(shape.Fill, shape.Around[0]) < LeastStep)
					.Select(shape => string.Create(CultureInfo.InvariantCulture, $"{look} {tone}: {shape.Name} is {FigureNestPicture.Distance(shape.Fill, shape.Around[0]):0.00} from its frame")));
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(60))}");
	}

	/// <summary>A refused block is one problem, and not one for each line that names it or sits in it.</summary>
	[VerifyTest]
	public void ABlockWithARefusedNameIsOneProblem() =>
		FigureReaderTests.Parse("figure\nnest\n  join table: J.\n    a: A.\n    b\nnest\n  c: C.\n    a\nblocks:\n  b: B.\n  \"join table\":\n    H: t\n").Problems.Where(problem => problem.Contains(" error ", StringComparison.Ordinal)).Should().HaveCount(1);

	[VerifyTest]
	public void ChainsAreAsDeepAsTheLimitAndNoDeeper()
	{
		string Deep(int depth) => "figure\nnest\n" + string.Concat(Enumerable.Range(0, depth).Select(i => $"{new string(' ', (i + 1) * 2)}b{i}: B.\n")) + $"nest\n  c: C.\n    b{depth - 1}\n";
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 20 } });

		mermaid.RenderSvg(Deep(20)).Should().Contain("b19");
		var thrown = Throws<MermaidResourceLimitException>(() => mermaid.Parse(Deep(21)));
		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
		var (document, places) = Place(Deep(20));
		Outside(document, places).Should().BeEmpty();
	}

	/// <summary>A reader of any lines gives a document or an error, and a document is written, read back and placed.</summary>
	[VerifyTest]
	public void AnyMixOfLinesIsReadOrRefused()
	{
		string[] heads = ["nest", "nest: h", "nest Where", "blocks:", "notes:", ""];
		string[] parts = ["a", "b", "c d", "\"", "\"b -> c\"", " + ", " -> ", "fail ", "k", ": ", ":", "[w, m]", "[end]", "note: ", "`", "`c`", " ", ",", "%%", "> "];
		var line = Gen.Select(Gen.Int[0, 4], Gen.OneOf(heads), Gen.OneOf(parts).Array[1, 3], (indent, head, rest) => indent == 0 ? head : new string(' ', indent * 2) + string.Concat(rest));
		var read = 0;
		Check.Sample(
			line.Array[0, 7],
			lines =>
			{
				var source = "figure t\nrole w = ask\nmark m: yes\nnest\n  one: 1.\n    two: 2.\n" + string.Concat(lines.Select(l => l + "\n"));
				var (document, problems) = FigureReaderTests.Parse(source);
				(document is null).Should().Be(problems.Exists(p => p.Contains(" error ", StringComparison.Ordinal)), source);
				if (document is not null)
				{
					_ = Interlocked.Increment(ref read);
					RoundTripPropertyTests.AssertRoundTrips(document);
					Outside(document, Place(document)).Should().BeEmpty(source);
				}
			},
			iter: 20_000);

		read.Should().BeGreaterThan(200);
	}

	[VerifyTest]
	public void AWriteSaysEachBlockOnce()
	{
		var document = (FigureDocument)Mermaid.Default.Parse(FigureCorpusTests.Source("street-market"));
		var written = Mermaid.Default.Write(document);

		written.Split("Three bakers take turns.").Should().HaveCount(2);
		written.Should().Contain("\n  Soup kitchen [trader, wind]: A tent with two stoves.\n    Needs: three sockets and the tap\n");
		written.Should().Contain("\nnest Where it stands\n");
		written.Should().Contain("\n      Soup kitchen\n        Gas bottles: Two, chained to a post.\n");
	}

	/// <summary>A document that no parse gives has no picture, and says why.</summary>
	[VerifyTest]
	public void ChainsThatHaveNoPlaceAreRefused()
	{
		var document = (FigureDocument)Mermaid.Default.Parse(Start);
		document.Nests.Add(new FigureNest());

		Throws<ArgumentException>(() => Place(document));
	}

	/// <summary>The blocks of both chains have the strongest outline, and a frame is open where the chains meet.</summary>
	[VerifyTest]
	public void ABlockOfBothChainsHasTheStrongestOutline()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = XDocument.Parse(Mermaid.Default.RenderSvg(FigureCorpusTests.Source("street-market"), new RenderOptions { Output = output }));
			var shapes = svg.Descendants().Where(e => (string?)e.Attribute("class") is "stm-figure-card" or "stm-figure-frame" or "stm-figure-shared").ToList();
			var widths = shapes.ConvertAll(e => (double)e.Attribute("stroke-width")!);

			widths.Count(width => width == widths.Max()).Should().Be(3);
			shapes.Count(e => e.Name.LocalName == "path").Should().Be(6, "two outer frames and two in each of them hold a shared block");
			shapes.Where(e => e.Name.LocalName == "path").All(e => !((string)e.Attribute("d")!).Contains('Z', StringComparison.Ordinal)).Should().BeTrue();
		}
	}

	/// <summary>
	/// Each block whose box is not inside the one that holds it, with <see cref="Inset"/> around it. In a half, a block of both
	/// chains is held to the part of it that stands there, and no border is asked for at the seam.
	/// </summary>
	private static List<string> Outside(FigureDocument document, FigurePlaces places)
	{
		var nest = NotNull(places.Nest);
		var boxes = Boxes(nest);
		var problems = new List<string>();
		boxes.Should().HaveCount(FigureChains.Blocks(document.Nests).Count, "each block stands once");
		for (var i = 0; i < document.Nests.Count; i++)
		{
			var (left, right) = nest.Seam is { } seam ? i == 0 ? (0, seam) : (seam, places.Width) : (0, places.Width);
			void Visit(List<FigureNested> blocks, FigureBlock? holder)
			{
				foreach (var nested in blocks)
				{
					var box = boxes[nested.Block];
					var (from, to) = (Math.Max(box.X, left), Math.Min(box.Right, right));
					if (from >= to)
					{
						problems.Add($"'{nested.Block.Display}' stands in the other chain's half");
					}
					else if (holder is not null)
					{
						var around = boxes[holder];
						var (atLeft, atRight) = (from == left && nest.Seam == left ? 0 : Inset, to == right && nest.Seam == right ? 0 : Inset);
						if (from < around.X + atLeft || to > around.Right - atRight || box.Y <= around.Y || box.Bottom > around.Bottom - Inset)
						{
							problems.Add($"'{nested.Block.Display}' stands outside '{holder.Display}'");
						}
					}

					Visit(nested.Held, nested.Block);
				}
			}

			Visit(document.Nests[i].Blocks, null);
		}

		return problems;
	}

	private static Dictionary<FigureBlock, FigureBox> Boxes(FigureNestPlaces nest) =>
		nest.Cards.Concat(nest.Shared).Select(block => (block.Card.Block, block.Box)).Concat(nest.Frames.Select(frame => (frame.Block, frame.Box))).ToDictionary(item => item.Block, item => item.Box);

	/// <summary>A chain of up to four holders, which hold each other or not, over the blocks in an order of its own.</summary>
	private static FigureNest Chain(List<FigureBlock> blocks, int[] picks)
	{
		var nest = new FigureNest();
		var holders = new List<List<FigureNested>> { nest.Blocks };
		for (var i = 0; i < 4; i++)
		{
			var holder = new FigureNested(new FigureBlock { Names = [new FigureName("h", false)] }, 0, 0);
			holders[picks[i] % holders.Count].Add(holder);
			holders.Add(holder.Held);
		}

		foreach (var (block, i) in blocks.Select((block, i) => (block, i)).OrderBy(item => picks[10 + item.i]))
		{
			holders[picks[20 + i] % holders.Count].Add(new FigureNested(block, 0, 0));
		}

		return nest;
	}

	/// <summary>The shared blocks in some blocks, which are those with a name of their own. Adds those of each holder.</summary>
	private static HashSet<FigureBlock> Held(List<FigureNested> blocks, List<HashSet<FigureBlock>> sets)
	{
		var all = new HashSet<FigureBlock>();
		foreach (var nested in blocks)
		{
			var held = Held(nested.Held, sets);
			if (nested.Block.Display != "h")
			{
				_ = held.Add(nested.Block);
			}

			sets.Add(held);
			all.UnionWith(held);
		}

		return all;
	}

	private static bool Follow(List<FigureBlock> order, HashSet<FigureBlock> set) =>
		set.Count == 0 || order.FindLastIndex(set.Contains) - order.FindIndex(set.Contains) == set.Count - 1;

	/// <summary>Every order of the blocks, by the first block that differs.</summary>
	private static IEnumerable<List<FigureBlock>> Orders(List<FigureBlock> blocks) =>
		blocks.Count == 0 ? [[]] : blocks.SelectMany(first => Orders([.. blocks.Where(block => block != first)]).Select(rest => (List<FigureBlock>)[first, .. rest]));

	/// <summary>Frames of one tone as deep as each level has a fill of its own and one more, with a card of the tone in the last.</summary>
	private static string Deep(DiagramTone tone) =>
		$"figure\nrole own = {FigureSyntax.WordOf(tone)}\nrole other = {(tone == DiagramTone.Fail ? "ask" : "fail")}\nmark m: a mark\nnest\n"
		+ string.Concat(Enumerable.Range(0, FigureColors.FrameLevels + 2).Select(i => $"{new string(' ', (i + 1) * 2)}b{i} [own, m]: B.\n"))
		+ $"{new string(' ', (FigureColors.FrameLevels + 3) * 2)}x [other]: X.\nnest\n  c: C.\n    b{FigureColors.FrameLevels + 1}\n  y: Y.\n"
		+ "  x -> y: out of all of them\n  y -> b0: to the outermost\n  act x -> y: again\n  b0 -> y: from the outermost\n";

	private static FigureColors Colors(RenderOptions options)
	{
		var styles = DiagramTonesTests.Host.ResolveStyles("figure", options);
		var context = new DiagramRenderContext(styles, "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, false, null, default);
		return FigureColors.Of(context, DiagramTones.Of(context));
	}

	private static (FigureDocument Document, FigurePlaces Places) Place(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		return (document, Place(document));
	}

	private static FigurePlaces Place(FigureDocument document, List<MermaidDiagnostic>? reports = null) =>
		FigureNestRouter.Route(document, new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, diagnostics: reports));
}
