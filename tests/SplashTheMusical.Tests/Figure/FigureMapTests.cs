using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Figure;

/// <summary>A figure with a map: how its parts and its routes are read, each of its problems, and where its groups and its parts stand.</summary>
public class FigureMapTests
{
	// Lines 1 to 10. The cases put their lines after it, from line 11 on.
	private const string Start = """
		figure Where a key is cut
		role work = active: someone works on it
		mark form: Needs a form
		map:
		  The house: Three floors.
		    Desk [form]: The porter sits here.
		    Key box [store]: One of each key.
		  The shop: In town.
		    Bench [work]: The locksmith cuts here.
		    Patterns [folder]: A drawing of each key.

		""";

	private const string Route = "route A new key\n  Desk -> Bench: The porter brings the old key.\n";

	/// <summary>Names and sentences of many lines in parts and groups, with a word that is wider than a part.</summary>
	private static readonly string Crowded =
		"figure\nmark slow: It takes long\nmark night: At night too\nmark paper: On paper\nmap:\n"
		+ "  A group with a name that is longer than the one narrow part that stands under it here [slow, night, paper]: " + Words(38) + "\n    note: " + Words(30) + "\n    note: Another.\n"
		+ "    Part: " + Words(38) + "\n      note: " + Words(20) + "\n    Another part with a long name of its own [slow, night, paper, store]: " + Words(38) + "\n"
		+ "  Groups: In three.\n    Two: In two.\n      One: In one.\n        Donaudampfschifffahrtsgesellschaftskapitänsmütze [folder]: A word with no break.\n"
		+ "  Alone: It stands in no group.\n  Nowhere below Alone: No step comes here.\n"
		+ "route R\n  Part -> Donaudampfschifffahrtsgesellschaftskapitänsmütze: Goes.\n  Donaudampfschifffahrtsgesellschaftskapitänsmütze -> Alone: Goes on.\n"
		+ "route A Donaudampfschifffahrtsgesellschaftskapitänsmützenfabrik: " + Words(30) + "\n  Part -> Alone: Rechtsschutzversicherungsgesellschaften" + new string('m', 60) + " " + Words(38) + "\n"
		+ "blocks:\n  Part:\n    A heading of some length: " + Words(20) + "\n  Groups:\n    Verwaltungsvorschriftenprüfungskommission: " + Words(20) + "\n";

	public static IEnumerable<(string Name, string Source)> Cases() =>
		FigureCorpusTests.Cases().Select(name => (Name: name, Source: FigureCorpusTests.Source(name))).Where(item => item.Source.Contains("\nmap:", StringComparison.Ordinal));

	public static IEnumerable<(string Name, string Source)> Figures() =>
		Cases().Append(("crowded", Crowded)).Append(("every part of a map", LookCases.FigureMap)).Append(("the example of the reference", FigureReference.MapExample));

	public static IEnumerable<string> LookNames() => [.. StmLook.All.Select(look => look.Name), "stm", "mermaid"];

	/// <summary>The blocks of the groups and the parts of a map, a group before what it holds.</summary>
	internal static List<FigureBlock> Blocks(FigureMap? map)
	{
		static IEnumerable<FigureBlock> Of(List<FigureMapPart> parts) => parts.SelectMany(part => Of(part.Parts).Prepend(part.Block));
		return [.. Of(map?.Parts ?? [])];
	}

	[VerifyTest]
	public void TheStartOfTheCasesHasNoProblem() => FigureReaderTests.Parse(Start + Route).Problems.Should().BeEmpty();

	[VerifyTest]
	public void AMapKeepsWhatItsSourceSaid()
	{
		var figure = NotNull(FigureReaderTests.Parse(LookCases.FigureMap).Document);

		var map = NotNull(figure.Map);
		map.Heading.Should().Be("Who has what");
		Tree(map.Parts).Should().Be("The house(Ground floor(Desk, Key box), Office), The shop(Bench, Patterns), The cellar below The shop(Scrap bin), Van");
		var blocks = Blocks(map).ToDictionary(block => block.Display);
		blocks["Ground floor"].Notes.Should().Equal(["The door is `door 7`."]);
		blocks["Key box"].Notes.Should().Equal(["It is locked at night."]);
		blocks["The shop"].Role.Should().Be("away");
		(blocks["Patterns"].Shape, blocks["Patterns"].Marks.Count, blocks["Key box"].Shape, blocks["Desk"].Shape).Should().Be((FigureShape.Folder, 1, FigureShape.Store, FigureShape.Card));
		blocks["Van"].Sentence.Should().Be("Brings the blanks.");

		figure.Routes.Select(route => $"{route.Name}|{route.Words}|{route.Line}").Should().Equal(["A new key|From the desk and back|20", "The old key||24"]);
		figure.Routes[0].Steps.Select(step => $"{string.Join(" -> ", step.Stops.Select(stop => stop.Names[0]))}: {step.Text}").Should().Equal(
			["Desk -> Office: The porter asks.", "Desk -> Bench: The porter brings the old key.", "Bench -> Patterns -> Key box: The new key comes back."]);
	}

	/// <summary>A route that names no part is refused with the nearest name, and so is every other line that is not one of a map.</summary>
	[VerifyTest]
	[Row("route R\n  Desk -> Bensh: It goes.", "12:11: error UnknownBlock: The step 'Desk -> Bensh' names no part 'Bensh'. Did you mean 'Bench'?")]
	[Row("route R\n  Dsk -> Bench: It goes.", "12:3: error UnknownBlock: The step 'Dsk -> Bench' names no part 'Dsk'. Did you mean 'Desk'?")]
	[Row("route R\n  Desk -> zebra: It goes.", "12:11: error UnknownBlock: The step 'Desk -> zebra' names no part 'zebra'. Write a line for it in its group under 'map:': 'zebra: <what it does>'.")]
	[Row("route R\n  Desk -> The shop: It goes.", "12:11: error UnknownBlock: 'The shop' is a group, and a step goes from part to part. Name the one in it that the step reaches: 'Bench' or 'Patterns'.")]
	[Row("route R\n  Desk -> Desk: It stays.", "12:11: error InvalidLine: A step goes to another part, and this one stays at 'Desk'. Write what happens inside a part in the part's sentence, or in the text of the step that comes to it.")]
	[Row("route R\n  Desk <-> Bench: Both.", "12:8: error InvalidLine: A step goes one way. Write the way there and the way back as two steps, each 'part -> part: what happens'.")]
	[Row("route R\n  Desk, Bench -> Patterns: Both.", "12:3: error InvalidLine: A step goes from one part to one other, 'part -> part: what happens'. Write a step for each, or put a name that holds a comma in double quotes.")]
	[Row("route R\n  Desk + Bench -> Patterns: Both.", "12:10: error UnknownBlock: 'Desk' and 'Bench' are two parts, and a step goes through one after the other: 'Desk -> Bench'.")]
	[Row("route R\n  Desk -> : It goes.", "12:3: error InvalidLine: A step names a part at each side of its arrow. Write 'part -> part: what happens'.")]
	[Row("route R\n  Desk: The porter.", "12:3: error InvalidLine: A step of a route is written 'part -> part: what happens', with a space at each side of '->'. Write a part under 'map:'.")]
	[Row("route R\n  fail Desk -> Bench: It snaps.", "12:3: error InvalidLine: A step of a route has no kind. Leave 'fail' out, and say what went wrong in the step's text.")]
	[Row("route R\n  Desk -> Bench", "12:3: warning NoSentence: The step 'Desk -> Bench' has no sentence. Say after a colon what happens.")]
	[Row("route R", "11:1: error InvalidLine: The route 'R' has no step. Write each on an indented line, in order, 'part -> part: what happens'.")]
	[Row("route: From here\n  Desk -> Bench: It goes.", "11:1: error InvalidLine: The route has no name. Write 'route <name>: <what it shows>'.")]
	[Row("route R\n  Desk -> Bench: One.\nroute R\n  Bench -> Desk: Two.", "13:7: error DuplicateName: 'R' is the route of line 11 already. Give this route another name.")]
	[Row("", "4:1: error NoArrangement: The figure has no 'route', and the way through a map is what places its groups. Write 'route <name>: <what it shows>' with an indented line under it for each step, 'part -> part: what happens'. Write an 'architecture-beta' or a 'flowchart' when nothing goes through the parts.")]
	[Row("path:\n  a: A.", "11:1: error TwoArrangements: 'path' and the 'map' of line 4 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	[Row(Route + "table:\n  A: 1", "13:1: error TwoArrangements: 'table:' stands under a 'path:' or under tracks, and the 'map' of line 4 makes this a map, which has none. Write what a row says under the name of its part in 'blocks:'.")]
	[Row(Route + "blocks:\n  Dsk:\n    Made of: oak", "14:3: error UnknownBlock: 'blocks:' says more about the blocks of the figure, and none has the name 'Dsk'. Did you mean 'Desk'?")]
	[Row(Route + "blocks:\n  Desk: Of oak.", "14:3: error DuplicateLine: Line 6 gives 'Desk' its sentence already. Write them in one place.")]
	[Row(Route + "blocks:\n  Bench [work]:\n    Made of: oak", "14:3: error DuplicateLine: Line 9 gives 'Bench' its role and its marks already. Write them in one place.")]
	[Row(Route + "blocks:\n  The house [store]:\n    Built: 1920", "14:13: error InvalidLine: 'store' is the shape of a part, and 'The house' is a group, because parts stand under it. Leave 'store' out.")]
	[Row(Route + "blocks:\n  Desk -> Bench: It goes.", "14:3: error MisplacedEdge: 'blocks:' says more about one block on each line, and has no arrow: 'name [role, mark]: what it is'.")]
	[Row(Route + "role store = ask", "13:6: error DuplicateName: 'store' is a shape that every map has already. Give this role another name.")]
	[Row(Route + "Desk -> Bench: It goes.", "13:1: error UnknownKey: A step has an indent, and stands under the 'route' that it belongs to.")]
	public void EachProblemAfterTheMapSaysWhatToWrite(string lines, string problem) => Single(FigureReaderTests.Parse(Start + lines + "\n").Problems).Should().Be(problem);

	[VerifyTest]
	[Row("  Van below The shop: A van.", null)]
	[Row("  Van below The shp: A van.", "11:13: error UnknownBlock: 'Van' stands below no group 'The shp'. Did you mean 'The shop'?")]
	[Row("  Van below Bench: A van.", "11:13: error UnknownBlock: 'Bench' stands in a group, and 'below' names a group of the map itself. Name the one that 'Van' stands under.")]
	[Row("  Van below Van: A van.", "11:13: error InvalidLine: 'Van' stands below itself. Name the group that it stands under.")]
	[Row("  Van below Bus: A van.\n  Bus below Van: A bus.", "11:13: error InvalidLine: 'Van' stands below 'Bus', which stands below it. Leave one 'below' out.")]
	[Row("    Lathe below Bench: It turns.", "11:5: error InvalidLine: 'below' places a group of the map itself, and this line stands in 'The shop', whose parts stand in the order of their lines. Move the line, or write a name that holds ' below ' in double quotes.")]
	[Row("  \"Room below ground\": A room.", null)]
	[Row("    Desk: Another.", "11:5: error DuplicateName: The name 'Desk' is the block of line 6 already. A step could mean either, so give this block another name.")]
	[Row("    Lathe", "11:5: warning NoSentence: The part 'Lathe' has no sentence. Say in one sentence what it does.")]
	[Row("  Yard\n    Lathe: It turns.", "11:3: warning NoSentence: The group 'Yard' has no sentence. Say in one sentence what its parts have in common.")]
	[Row("    Desk -> Bench: It goes.", "11:5: error MisplacedEdge: The lines of a map are its groups and its parts. Write what goes from one part to another as a step under a 'route': 'part -> part: what happens'.")]
	[Row("    > it goes", "11:5: error InvalidLine: A hop stands between two blocks of 'path:'. Write a group or a part here: 'name [role, mark]: what it is'.")]
	[Row("    Lathe [stroe]: It turns.", "11:12: error UnknownRole: 'stroe' is neither a role nor a mark of this figure. Did you mean 'store'?")]
	[Row("    Lathe [store, folder]: It turns.", "11:19: error TwoRoles: A part has one shape, and this one has 'store' and 'folder'. Leave one of them out.")]
	[Row("    Lathe [store, end]: It turns.", "11:11: error TwoRoles: 'store' and 'end' each give a part its shape, and 'Lathe' has both. Leave one of them out.")]
	[Row("  Yard [store]: A yard.\n    Lathe: It turns.", "11:8: error InvalidLine: 'store' is the shape of a part, and 'Yard' is a group, because parts stand under it. Leave 'store' out, or give the lines under it the indent of this one.")]
	public void EachProblemInTheMapSaysWhatToWrite(string lines, string? problem) =>
		FigureReaderTests.Parse(Start + lines + "\n" + Route).Problems.Should().Equal(problem is null ? [] : [problem]);

	[VerifyTest]
	[Row("route R\n  a -> b: Goes.", "2:1: error NoArrangement: The figure has no 'map:', whose parts its routes go through. Write 'map:' with an indented line under it for each group, 'name [role, mark]: what it is', and its parts on lines with more indent under it.")]
	[Row("map:\nroute R\n  a -> b: Goes.", "2:1: error NoArrangement: 'map:' has no part. Write each group on an indented line, 'name [role, mark]: what it is', and its parts on lines with more indent under it.")]
	public void AMapWithNoPartIsRefusedOnce(string lines, string problem) => Single(FigureReaderTests.Parse("figure\n" + lines + "\n").Problems).Should().Be(problem);

	/// <summary><c>store</c> and <c>folder</c> are words of a map alone, so every other figure may name a role so.</summary>
	[VerifyTest]
	public void AnotherArrangementMayHaveARoleNamedStore() =>
		FigureReaderTests.Parse("figure\nrole store = active: in the shop\npath:\n  a [store]: A.\n  b: B.\n").Problems.Should().BeEmpty();

	[VerifyTest]
	public void AMapDeeperThanTheLimitIsRefused()
	{
		var source = "figure\nmap:\n" + string.Concat(Enumerable.Range(0, ResourceLimits.Default.MaxRecursionDepth + 1).Select(i => new string(' ', i + 1) + "p" + i + ": P.\n"));

		Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(source));
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void NothingCoversAnything(string name, string source)
	{
		var problems = FigureLayoutCheck.Problems(Layout(source));
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	/// <summary>The case the plan asks for: every sentence of four groups and fifteen parts is drawn whole in its own part, and no group stands over another.</summary>
	[VerifyTest]
	public void AMapOfFourGroupsAndFifteenPartsDrawsWithEverySentence()
	{
		var source = FigureCorpusTests.Source("weather-warning");
		var layout = Layout(source);
		var map = NotNull(layout.Places.Map);

		layout.Document.Map!.Parts.Count(part => part.IsGroup).Should().Be(4);
		layout.Document.Map.Parts.Should().HaveCount(4);
		map.Parts.Should().HaveCount(15);
		FigureLayoutCheck.Problems(layout).Should().BeEmpty();
		foreach (var (card, block) in map.Groups.Select(group => (group.Block.Card, group.Group.Block)).Concat(map.Parts.Select(part => (part.Card, part.Card.Block))))
		{
			card.Labels.Select(label => FigureLayoutCheck.Text(label.Text)).Should().Contain(FigureTexts.Plain(block.Sentence)!, block.Display);
			foreach (var label in card.Labels)
			{
				(label.Box.X >= 0 && label.Box.Y >= 0 && label.Box.Right <= card.Width && label.Box.Bottom <= card.Height).Should().BeTrue(block.Display);
			}
		}

		var words = string.Join(' ', XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Where(e => e.Name.LocalName == "tspan" || (e.Name.LocalName == "text" && !e.HasElements)).Select(e => e.Value.Trim()));
		foreach (var block in Blocks(layout.Document.Map))
		{
			words.Should().Contain(block.Sentence!);
		}
	}

	/// <summary>The shared check finds a group over another one and a part outside its group, so it can hold the rest.</summary>
	[VerifyTest]
	public void TheSharedCheckFindsAGroupOverAnother()
	{
		var places = Layout(FigureCorpusTests.Source("web-shop")).Places;
		var map = NotNull(places.Map);
		var at = map.Groups.FindIndex(group => group.Group.Block.Display == "The carrier");
		var (carrier, bank) = (map.Groups[at], map.Groups.Single(group => group.Group.Block.Display == "The bank"));
		map.Groups[at] = new FigurePlacedGroup(carrier.Group, new FigurePlacedBlock(carrier.Block.Card, bank.Block.Box.X + 20, bank.Block.Box.Y + 20), 0, carrier.Header);

		var problems = FigureLayoutCheck.Problems(places);

		problems.Should().Contain("the group 'The bank' covers 'The carrier'");
		problems.Should().Contain("'Label service' is not inside the group 'The carrier' and under its texts");
	}

	[VerifyTest]
	public void TheRoutePlacesTheGroupsOfTheWebShop()
	{
		var places = Layout(FigureCorpusTests.Source("web-shop")).Places;

		Columns(places).Should().Be("The customer | The shop | The bank, The carrier");

		// The steps between two groups run level.
		MiddleOf(places, "Web page").Should().Be(MiddleOf(places, "Web server"));
		MiddleOf(places, "Order service").Should().Be(MiddleOf(places, "Card service"));
		MiddleOf(places, "Label worker").Should().Be(MiddleOf(places, "Label service"));

		// What a group holds stands in one column in the order of the source.
		string[] inside = ["Web server", "Order service", "Queue", "Label worker", "Order store"];
		inside.Select(name => places.Blocks[name].Box.X).Distinct().Should().HaveCount(1);
		inside.Select(name => places.Blocks[name].Box.Y).Should().Equal(inside.Select(name => places.Blocks[name].Box.Y).Order());
	}

	[VerifyTest]
	public void AGroupBelowAnotherStandsStraightUnderIt()
	{
		var source = FigureCorpusTests.Source("concert-ticket");

		Columns(Layout(source).Places).Should().Be("The visitor, The hall | The ticket company | The card company, The band's agency");
		Columns(Layout(source.Replace(" below The visitor", "", StringComparison.Ordinal)).Places).Should().Be("The visitor | The ticket company | The card company, The hall, The band's agency");
	}

	/// <summary>Each of these gives the columns from left to right, with the groups of one from the top down.</summary>
	[VerifyTest]
	[Row("a -> b|b -> c", "", "A | B | C", "a chain")]
	[Row("a -> b|a -> c", "", "A | B, C", "two from one")]
	[Row("a -> b|b -> a|a -> c", "", "A | B, C", "a way back moves nothing")]
	[Row("a -> b;c -> a", "", "C | A | B", "a later route from a new group starts one to the left")]
	[Row("a -> b -> c", "", "A | B | C", "a step through several parts")]
	[Row("b -> c", "", "B, A | C", "a group that no step touches is the last of the first column")]
	[Row("a -> b|b -> c", "C below A", "A, C | B", "below")]
	[Row("a -> b|a -> c", "B below C", "A | C, B", "below one that is met later")]
	[Row("c -> b", "B below A", "C | A, B", "a step to the lower one of a stack gives both their column")]
	[Row("a -> b", "C below B", "A | B, C", "below one that is met, by one that is not")]
	public void TheStepsGiveEachGroupItsColumn(string routes, string below, string columns, string reason)
	{
		var source = "figure\nmap:\n" + string.Concat("ABC".Select(name => $"  {(below.StartsWith(name) ? below : name)}: A group.\n    {char.ToLowerInvariant(name)}: A part.\n"))
			+ string.Concat(routes.Split(';').Select((route, i) => $"route R{i}\n" + string.Concat(route.Split('|').Select(step => $"  {step}: Goes.\n"))));

		Columns(Layout(source).Places).Should().Be(columns, reason);
	}

	/// <summary>The steps of the first route count three times, so one of them outweighs two of a later route.</summary>
	[VerifyTest]
	public void TheFirstRouteRunsLevel()
	{
		const string Groups = "figure\nmap:\n  A: A group.\n    a: A part.\n    b: A part.\n    c: A part.\n  B: A group.\n    x: A part.\n    y: A part.\n";

		var first = Layout(Groups + "route R\n  a -> y: Goes.\nroute S\n  c -> x: Goes.\n  c -> x: Goes again.\n").Places;
		var turned = Layout(Groups + "route S\n  c -> x: Goes.\n  c -> x: Goes again.\nroute R\n  a -> y: Goes.\n").Places;

		MiddleOf(first, "a").Should().Be(MiddleOf(first, "y"));
		MiddleOf(turned, "c").Should().Be(MiddleOf(turned, "x"));
	}

	/// <summary>The lines that the routes will have run on a grid of 20, so the parts have their sides on it and the frames stand between two lines of it.</summary>
	[VerifyTest]
	public void ThePartsStandOnAGridAndTheFramesBetweenItsLines() =>
		FigureGenerator.Map.Sample(
			document =>
			{
				var map = NotNull(Layout(document).Places.Map);
				static double Off(double a, double b) => Math.Abs(Math.IEEERemainder(a - b, 20));
				var first = map.Parts[0].Box;
				map.Parts.Where(part => Off(part.Box.X, first.X) > 0.01 || Off(part.Box.Y, first.Y) > 0.01 || Off(part.Box.Width, 0) > 0.01 || Off(part.Box.Height, 0) > 0.01).Should().BeEmpty();
				map.Groups.Where(group => Off(group.Block.Box.X, first.X + 10) > 0.01 || Off(group.Block.Box.Y, first.Y + 10) > 0.01 || Off(group.Block.Box.Width, 0) > 0.01 || Off(group.Block.Box.Height, 0) > 0.01).Should().BeEmpty();
			},
			iter: 300);

	[VerifyTest]
	public void TheSameSourceGivesTheSamePlaces()
	{
		static string Dump(FigurePlaces places) => string.Join('|', places.Map!.Groups.Select(group => group.Block).Concat(places.Map.Parts).Select(block => $"{block.Card.Block.Display} {block.Box.X} {block.Box.Y} {block.Box.Width} {block.Box.Height}"));
		foreach (var (name, source) in Figures())
		{
			Dump(Layout(source).Places).Should().Be(Dump(Layout(source).Places), name);
		}
	}

	/// <summary>A line in <c>blocks:</c> gives a part or a group its rows, and what the line in the map left out.</summary>
	[VerifyTest]
	public void BlocksSayMoreAboutThePartsOfAMap()
	{
		const string Source = "figure\nrole work = active\nblocks:\n  Desk [store, work]: The porter sits here.\n    Open: until 6 pm\n    note: It is of oak.\n  The house:\n    Built: 1920\nmap:\n  The house: Three floors.\n    Desk\n      note: It is old.\n    Bench: In the yard.\nroute R\n  Desk -> Bench: Goes.\n";

		var (document, problems) = FigureReaderTests.Parse(Source);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var blocks = NotNull(document).Map!.Blocks().ToDictionary(block => block.Display);
		var desk = blocks["Desk"];
		(desk.Shape, desk.Role, desk.Sentence).Should().Be((FigureShape.Store, "work", "The porter sits here."));
		desk.Rows.Select(row => $"{row.Heading}: {row.Text}").Should().Equal(["Open: until 6 pm"]);
		desk.Notes.Should().Equal(["It is old.", "It is of oak."]);
		blocks["The house"].Rows.Should().HaveCount(1);
		RoundTripPropertyTests.AssertRoundTrips(document!);

		var map = Layout(document!).Places.Map!;
		map.Parts.Single(part => part.Card.Block == desk).Card.Labels.Select(label => FigureLayoutCheck.Text(label.Text)).Should().Equal(
			["Desk", "The porter sits here.", "Open: until 6 pm", "It is old.", "It is of oak."]);
		Single(map.Groups).Block.Card.Labels.Select(label => FigureLayoutCheck.Text(label.Text)).Should().Equal(["The house", "Three floors.", "Built: 1920"]);
		FigureLayoutCheck.Problems(Layout(document!)).Should().BeEmpty();
	}

	/// <summary>A refused map, or a part whose line was refused, is one problem and not one for each line of <c>blocks:</c>.</summary>
	[VerifyTest]
	[Row("figure\nroute R\n  a -> b: Goes.\nblocks:\n  a:\n    H: t\n")]
	[Row("figure\nmap:\n  join table: J.\n  a: A.\n  b: B.\nroute R\n  a -> b: Goes.\nblocks:\n  \"join table\":\n    H: t\n")]
	[Row("figure\nmap:\n  a [b: A.\n  c (d: C.\n  e: E.\n  f: F.\nroute R\n  e -> f: Goes.\nblocks:\n  zzzzzz:\n    H: t\n", 2)]
	public void ARefusedPartIsNotRefusedAgainInBlocks(string source, int errors = 1) =>
		FigureReaderTests.Parse(source).Problems.Where(problem => problem.Contains(" error ", StringComparison.Ordinal)).Should().HaveCount(errors);

	/// <summary>The numbers run through the routes, and a step that an earlier route has keeps that one's number.</summary>
	[VerifyTest]
	[Row("a -> b: 1|b -> c: 2;c -> a: 3", "1 1|2 2;3 3", "two routes that share nothing")]
	[Row("a -> b: 1|b -> c: 2;b -> c: other|c -> a: 3", "1 1|2 2;2 other|3 3", "a shared step with a sentence in each")]
	[Row("a -> b: 1;a -> b", "1 1;1 1", "a shared step with no sentence has the other's")]
	[Row("a -> b;a -> b: 1", "1 1;1 1", "the first too")]
	[Row("a -> b: 1;b -> a: 2", "1 1;2 2", "the way back is another step")]
	[Row("a -> b -> c: 1;a -> b: 2|b -> c: 3", "1 1;2 2|3 3", "so is a part of a longer one")]
	[Row("a -> b: 1|a -> b: 2;a -> b: 3|a -> b: 4|a -> b: 5", "1 1|2 2;1 3|2 4|3 5", "twice in one route is two steps")]
	[Row("a -> b: 1;x -> b: 2", "1 1;1 2", "either name of a part")]
	[Row("a -> b|b -> x -> c;b -> c", "1 From a + x to b|2 From b through a + x to c;3 From b to c", "a step that says nothing has its parts")]
	public void TheStepsAreNumberedThroughTheRoutes(string routes, string expected, string reason)
	{
		var source = "figure\nmap:\n  a + x: A.\n  b: B.\n  c: C.\n" + string.Concat(routes.Split(';').Select((route, i) => $"route R{i}\n" + string.Concat(route.Split('|').Select(step => $"  {step}\n"))));

		var map = Layout(source).Places.Map!;

		string.Join(';', map.Routes.Select(route => string.Join('|', route.Steps.Select(step => $"{step.Step.Number} {FigureLayoutCheck.Text(step.Label.Text)}")))).Should().Be(expected, reason);
	}

	[VerifyTest]
	public void AStepThatAnotherRouteGivesASentenceHasNoWarning()
	{
		FigureReaderTests.Parse(Start + Route + "route B\n  Desk -> Bench\n").Problems.Should().BeEmpty();
		FigureReaderTests.Parse(Start + "route B\n  Desk -> Bench\n" + Route).Problems.Should().BeEmpty();
		FigureReaderTests.Parse(Start + Route + "route B\n  Bench -> Desk\n").Problems.Should().HaveCount(1);
	}

	/// <summary>The sample of the first route is the widest and unbroken, and no two of six routes have one stroke.</summary>
	[VerifyTest]
	public void EachRouteHasAStrokeOfItsOwn()
	{
		var strokes = Enumerable.Range(0, 6).Select(FigureRouteStroke.Of).ToList();

		strokes[0].Dash.Should().BeNull();
		strokes.Skip(1).Where(stroke => stroke.Width >= strokes[0].Width || stroke.Dash is null).Should().BeEmpty();
		strokes.Select(stroke => stroke.Dash).Distinct().Should().HaveCount(6);
		FigureRouteStroke.Of(40).Dash.Should().NotBeNull();
		var samples = XDocument.Parse(Mermaid.Default.RenderSvg(FigureCorpusTests.Source("concert-ticket"))).Descendants().Where(e => (string?)e.Attribute("class") == "stm-figure-route-sample").ToList();
		samples.Select(sample => $"{(string?)sample.Attribute("stroke-width")} {(string?)sample.Attribute("stroke-dasharray")}").Should().Equal(strokes.Take(3).Select(stroke => $"{stroke.Width} {stroke.Dash}"));
	}

	[VerifyTest]
	public void TheColumnsStandSideBySideWhereTheMapHasRoomAndElseUnderOneAnother()
	{
		static string At(string source) => string.Join('|', Layout(source).Places.Map!.Routes.Select(route => $"{route.Sample.Points[0].X}").Zip(Layout(source).Places.Map!.Routes.Select(route => route.Heading.Y), (x, y) => $"{x} {y}"));
		var wide = Layout(FigureCorpusTests.Source("concert-ticket")).Places.Map!.Routes;
		wide.Select(route => route.Heading.Y).Distinct().Should().HaveCount(1);
		wide.Select(route => route.Sample.Points[0].X).Distinct().Should().HaveCount(3);

		const string Narrow = "figure\nmap:\n  a: A.\n  b below a: B.\nroute One\n  a -> b: Goes.\nroute Two\n  b -> a: Comes.\n";
		var narrow = Layout(Narrow).Places.Map!.Routes;
		narrow.Select(route => route.Sample.Points[0].X).Should().Equal([0.0, 0.0]);
		narrow[1].Heading.Y.Should().BeGreaterThan(narrow[0].Steps[^1].Label.Box.Bottom);
		At(Narrow).Should().Be(At(Narrow));
	}

	/// <summary>Notes, sources and what was left out stand under the last step.</summary>
	[VerifyTest]
	public void TheFramesTextsStandUnderTheSteps()
	{
		var layout = Layout(LookCases.FigureMap);
		var bottom = layout.Top + layout.Places.Map!.Routes.SelectMany(route => route.Steps).Max(step => step.Label.Box.Bottom);
		var under = layout.Frame.TextBoxes().Where(text => text.Y >= bottom).Select(text => text.Text).ToList();

		under.Should().Equal(["Spare keys", "One stays at the desk.", "Source: The notice at the desk", "Left out: The front door"]);
	}

	/// <summary>Every step stands under the map by its number with its whole sentence, readable on the look's background, in every look and both outputs.</summary>
	[VerifyTest]
	[RowSource(nameof(LookNames))]
	public void EachStepIsWrittenWholeAndReadable(string look)
	{
		foreach (var (name, source) in Figures())
		{
			var document = (FigureDocument)Mermaid.Default.Parse(source);
			var expected = FigureMapSteps.Of(document).SelectMany(route => route).Select(step => $"{step.Number} {FigureTexts.Plain(step.Text)}".Replace(" ", "", StringComparison.Ordinal)).ToList();
			var behind = SchemeColor.FromKhroma(Mermaid.Default.ResolveStyles("figure", new RenderOptions { Look = look }).Config.ThemeVariables!["background"]!.String!);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var steps = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look, Output = output }))).Descendants().Single(e => (string?)e.Attribute("class") == "stm-figure-steps");
				// The attribute output starts a group with an empty text.
				var texts = steps.Descendants().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).ToList();
				var numbers = texts.Where(e => (string?)e.Parent!.Attribute("class") == "stm-mark").ToList();
				var sentences = texts.Where(e => (string?)e.Attribute("class") == "stm-figure-step").ToList();

				numbers.Zip(sentences, (number, sentence) => (number.Value + sentence.Value).Replace(" ", "", StringComparison.Ordinal)).Should().Equal(expected, $"{name} in {look}");
				texts.Count(e => (string?)e.Attribute("class") == "stm-figure-route").Should().Be(document.Routes.Count);
				foreach (var text in texts)
				{
					var on = numbers.Contains(text) ? SchemeColor.FromKhroma((string)text.Parent!.Elements().Single(e => e.Name.LocalName == "rect").Attribute("fill")!) : behind;
					SchemeColor.Contrast(SchemeColor.FromKhroma((string)text.Attribute("fill")!), on).Should().BeGreaterThanOrEqualTo(4.5, $"'{text.Value}' of {name} in {look}");
				}
			}
		}
	}

	[VerifyTest]
	public void TheStepsOfARandomMapCoverNothingAndAreWhole() =>
		FigureGenerator.Map.Sample(
			document =>
			{
				var layout = Layout(document);
				var problems = FigureLayoutCheck.Problems(layout);
				problems.Should().BeEmpty($"{string.Join('\n', problems)}");
				static string Joined(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));
				var routes = layout.Places.Map!.Routes;
				foreach (var (route, placed) in document.Routes.Zip(routes))
				{
					Joined(FigureLayoutCheck.Text(placed.Heading.Text)).Should().Be(Joined(route.Name + (route.Words is null ? "" : ":" + FigureTexts.Plain(route.Words))));
					foreach (var (step, at) in route.Steps.Zip(placed.Steps).Where(pair => pair.First.Text is not null))
					{
						Joined(FigureLayoutCheck.Text(at.Label.Text)).Should().Be(Joined(FigureTexts.Plain(step.Text) ?? ""));
					}
				}

				routes.Select(route => route.Steps.Count).Should().Equal(document.Routes.Select(route => route.Steps.Count));
			},
			iter: 1000);

	/// <summary>STM does not draw the lines of the routes yet, and a render and a check say so at the first one.</summary>
	[VerifyTest]
	public void ARenderSaysThatTheLinesAreNotDrawn()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		Mermaid.Default.RenderSvg(Start + Route, new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, FigureProblems.NotBuilt, 11, 1));
		warning.Message.Should().Be("STM draws the parts of a map and writes the steps of its routes under them, and does not draw the lines of the steps yet. Write a 'flowchart' where a reader needs to see the way now.");
	}

	[VerifyTest]
	public void TheLegendNamesTheShapesThatTheMapUses()
	{
		static string Legend(string source) => string.Join('|', XDocument.Parse(Mermaid.Default.RenderSvg(source)).Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-legend" && e.Name.LocalName == "text").Select(e => e.Value));

		Legend(Start + Route).Should().Be("Work: someone works on it|Store: things are kept here|Folder: files are kept here|Needs a form");
		Legend("figure\nrole own = good\nmap:\n  A [own]: A.\n    a: A.\n  b: B.\nroute R\n  a -> b: Goes.\n").Should().Be("Own");
	}

	/// <summary>A store and a folder are paths, which stand in the box of their part, and a group is a frame behind its parts.</summary>
	[VerifyTest]
	public void EachShapeIsDrawn()
	{
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(LookCases.FigureMap));
		int Count(string @class) => svg.Descendants().Count(e => (string?)e.Attribute("class") == @class);

		// One of each is in the legend.
		(Count("stm-figure-store"), Count("stm-figure-store-rim"), Count("stm-figure-folder")).Should().Be((2, 2, 2));
		(Count("stm-figure-frame"), Count("stm-figure-card")).Should().Be((4, 5));
		var order = svg.Descendants().Select(e => (string?)e.Attribute("class")).Where(@class => @class is "stm-figure-frame" or "stm-figure-card").ToList();
		order.LastIndexOf("stm-figure-frame").Should().BeLessThan(order.IndexOf("stm-figure-card"));
	}

	/// <summary>The cards, a group and a group in it have three fills in every look, so each stands out from what is behind it.</summary>
	[VerifyTest]
	public void AGroupInAGroupAndItsCardsHaveFillsOfTheirOwn()
	{
		foreach (var look in StmLook.All)
		{
			var svg = XDocument.Parse(Mermaid.Default.RenderSvg(FigureCorpusTests.Source("web-shop"), new RenderOptions { Look = look.Name }));
			var fills = svg.Descendants().Where(e => (string?)e.Attribute("class") is "stm-figure-frame" or "stm-figure-card").Select(e => SchemeColor.Parse((string)e.Attribute("fill")!, "fill")).Distinct().ToList();

			fills.Should().HaveCount(3, look.Name);
			foreach (var (a, b) in fills.SelectMany((a, i) => fills.Skip(i + 1).Select(b => (a, b))))
			{
				(Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B)).Should().BeGreaterThan(8, $"{a.Hex} and {b.Hex} in {look.Name}");
			}
		}
	}

	private static string Words(int count) => string.Join(' ', Enumerable.Range(0, count).Select(i => i % 5 == 4 ? "words" : "of")) + ".";

	private static string Tree(List<FigureMapPart> parts) =>
		string.Join(", ", parts.Select(part => part.Block.Display + (part.Below is { } below ? " below " + below : "") + (part.IsGroup ? $"({Tree(part.Parts)})" : "")));

	private static double MiddleOf(FigurePlaces places, string part) => places.Blocks[part].Box.MiddleY;

	/// <summary>The groups of the map itself in their columns.</summary>
	private static string Columns(FigurePlaces places) =>
		string.Join(" | ", places.Map!.Groups.Where(group => group.Depth == 0).GroupBy(group => group.Block.Box.MiddleX).OrderBy(column => column.Key)
			.Select(column => string.Join(", ", column.OrderBy(group => group.Block.Box.Y).Select(group => group.Group.Block.Display))));

	private static FigureLayout Layout(string source) => Layout((FigureDocument)Mermaid.Default.Parse(source));

	private static FigureLayout Layout(FigureDocument document) => FigureLayoutStep.Run(
		document,
		new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited));
}
