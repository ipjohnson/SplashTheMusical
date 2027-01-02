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

/// <summary>A figure's <c>nest</c> and <c>blocks:</c>: what a read keeps, each problem, the order of the shared blocks, and where <see cref="FigureNestPlacer"/> puts them.</summary>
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

	public static IEnumerable<(string Name, string Source)> Cases() =>
		FigureCorpusTests.Cases().Select(name => (Name: name, Source: FigureCorpusTests.Source(name))).Where(item => item.Source.Contains("\nnest", StringComparison.Ordinal));

	public static IEnumerable<(string Name, string Source)> Figures() =>
		Cases().Append(("crowded", Crowded)).Append(("reordered", Reordered)).Append(("one chain", OneChain)).Append(("every part", LookCases.FigureNest)).Append(("start", Start))
			.Append(("not together", "figure\nnest\n  a: A.\n    b: B.\nnest\n  c: C.\n    d: D.\n")).Append(("shared alone", "figure\nnest\n  a: A.\nnest\n  a\n"));

	[VerifyTest]
	public void TheCorpusHasTwoCases() => Cases().Select(item => item.Name).Should().Contain("tenant-project").And.Contain("street-market");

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
		var problems = FigureLayoutCheck.Problems(Place(source).Places);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheRulesHoldForRandomChains() =>
		FigureGenerator.Nests.Sample(
			document =>
			{
				var places = Place(document);
				var problems = Outside(document, places).Concat(FigureLayoutCheck.Problems(places)).ToList();
				problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{Mermaid.Default.Write(document)}");
			},
			iter: 2000);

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
	[Row("    key -> bell", "13:5: error MisplacedEdge: Blocks inside blocks have no edges. What sits in a block stands under it with more indent.")]
	[Row("key -> bell", "13:1: error UnknownKey: Blocks inside blocks have no edges. What sits in a block stands under it with more indent.")]
	[Row("    a + a: A.", "13:5: error DuplicateName: The block has the name 'a' twice.")]
	[Row("    a + bell: A.", "13:5: error DuplicateName: 'a + bell' joins names that are not one block, which 'bell' of line 8 is. Write the names of a block the same way wherever it stands.")]
	[Row("blocks:\n  kye: Text.", "14:3: error UnknownBlock: 'blocks:' says more about the blocks of the figure, and none has the name 'kye'. Did you mean 'key'?")]
	[Row("blocks:\n  zebra: Text.", "14:3: error UnknownBlock: 'blocks:' says more about the blocks of the figure, and none has the name 'zebra'. Write where the block stands first, and here what its line has no room for.")]
	[Row("blocks:\n  bell\n  bell", "15:3: error DuplicateName: 'bell' stands on line 14 of 'blocks:' already. Write both as one.")]
	[Row("blocks:\n  bell -> key", "14:3: error MisplacedEdge: 'blocks:' says more about one block on each line, and has no arrow: 'name [role, mark]: what it is'.")]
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

	private static (FigureDocument Document, FigurePlaces Places) Place(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		return (document, Place(document));
	}

	private static FigurePlaces Place(FigureDocument document) =>
		FigureNestPlacer.Place(document, new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited));
}
