using CsCheck;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.Levels;

/// <summary>The outline rule of ipjohnson/SplashTheMusical#1177, whose points the tests name by their numbers.</summary>
public class LevelOutlineTests
{
	private static readonly string[] ShopTrails =
		["address", "orders", "orders > 0", "orders > 0 > items", "orders > 1", "orders > 139", "tags", "staff", "staff > ada", "staff > ada > role", "name", "nowhere", "orders > nowhere", ""];

	[VerifyTest]
	public void ABranchThatDoesNotFitEndsInARowThatCountsTheRest() =>
		Shows(Outline(Shop(), ["address", "orders"], 12), """
			  name
			  open
			– address
			    street
			    city
			– orders
			  › 0
			  › 1
			  › 2
			  › … 137 more
			› tags
			› staff
			""");

	[VerifyTest]
	public void WithoutAListTheRowsOpenInTheOrderOfTheDocument()
	{
		var outline = Outline(Shop(), null, 12);

		outline.OpenRows.Should().Equal(["address", "orders"]);
		Shows(outline, Text(Outline(Shop(), ["address", "orders"], 12)));
	}

	[VerifyTest]
	public void WithoutAListASmallDocumentShowsWholeAndEachIndentOpensBeforeTheNext()
	{
		var tree = new LevelTree(Level("root", Branch("a", Branch("b", Leaf("c"), Leaf("d"))), Branch("e", Leaf("f"))));

		var outline = Outline(tree, null, 12);

		outline.OpenRows.Should().Equal(["a", "e", "a > b"]);
		Shows(outline, """
			– a
			  – b
			      c
			      d
			– e
			    f
			""");
		Shows(Outline(tree, null, 4), """
			– a
			  › b
			– e
			    f
			""");
	}

	[VerifyTest]
	public void AnEmptyListOpensNoRow() =>
		Shows(Outline(Shop(), [], 12), """
			  name
			  open
			+ address
			+ orders
			+ tags
			+ staff
			""");

	[VerifyTest]
	public void ALevelWithNoRowsHasAnOutlineWithNone()
	{
		var outline = Outline(new LevelTree(Level("root")), null, 3);

		outline.Rows.Should().BeEmpty();
		outline.Page.Label.Should().Be("0 of 0");
	}

	[VerifyTest]
	public void TheListsOrderGivesTheRowsLeft()
	{
		var tree = new LevelTree(Level("root", Branch("a", Leaves(4)), Branch("b", Leaves(4))));

		Shows(Outline(tree, ["a", "b"], 8), """
			– a
			    0
			    1
			    2
			    3
			– b
			    0
			  › … 3 more
			""");
		Shows(Outline(tree, ["b", "a"], 8), """
			– a
			    0
			  › … 3 more
			– b
			    0
			    1
			    2
			    3
			""");
	}

	[VerifyTest]
	[Row(5, "› a")]
	[Row(6, "– a")]
	public void ARowNeedsTwoRowsLeftToOpen(int limit, string expected)
	{
		var tree = new LevelTree(Level("root", Branch("a", Leaves(5)), Leaf("b"), Leaf("c"), Leaf("d")));

		Text(Outline(tree, ["a"], limit)).Split('\n')[0].Should().Be(expected);
	}

	[VerifyTest]
	public void ARowWhoseLevelHasOneRowNeedsOneRowLeft()
	{
		var tree = new LevelTree(Level("root", Branch("one", Leaf("x")), Branch("two", Leaf("y"), Leaf("z"))));

		Shows(Outline(tree, [], 3), """
			+ one
			› two
			""");
		Shows(Outline(tree, ["two", "one"], 3), """
			– one
			    x
			› two
			""");
		Shows(Outline(tree, ["one"], 2), """
			› one
			› two
			""");
	}

	[VerifyTest]
	public void ALevelThatFillsTheRowsLeftHasNoRowThatCounts()
	{
		var tree = new LevelTree(Level("root", Branch("a", Leaves(3))));

		Shows(Outline(tree, ["a"], 4), """
			– a
			    0
			    1
			    2
			""");
		Shows(Outline(tree, ["a"], 3), """
			– a
			    0
			  › … 2 more
			""");
	}

	[VerifyTest]
	public void ARowThreeIndentsDeepNeverOpensInPlace()
	{
		var tree = new LevelTree(Level("root", Branch("a", Branch("b", Branch("c", Branch("d", Leaf("e")))))));

		var expected = """
			– a
			  – b
			    – c
			      › d
			""";
		Shows(Outline(tree, null, 20), expected);
		Shows(Outline(tree, ["a", "a > b", "a > b > c", "a > b > c > d"], 20), expected);
		Shows(Outline(tree, null, 20, "a"), """
			– b
			  – c
			    – d
			        e
			""");
	}

	[VerifyTest]
	public void AReferenceOpensInPlaceAndOneToALevelOnItsWayGoesUp()
	{
		var tree = Plans();

		var outline = Outline(tree, ["plan", "plan > steps"], 20);

		Shows(outline, """
			– plan
			    title
			  – steps
			      name
			    ↑ plan
			    ↑ next
			  missing
			""");
		var up = outline.Rows[4];
		up.Parent.Up(up.Parent.DepthOf(up.Row!)).Focus().Should().Be("plan");
		up.Trail.Should().Be("plan > steps > plan");
		Shows(Outline(tree, ["plan > steps > plan", "plan", "plan > steps", "plan > steps > next"], 20), Text(outline));
	}

	[VerifyTest]
	public void AReferenceToALevelAboveTheTopGoesUpAndOneToTheTopHasNoMark()
	{
		var tree = Plans();

		Shows(Outline(tree, null, 20, "plan > steps"), """
			  name
			↑ plan
			  next
			""");
		Shows(Outline(tree, null, 20, "plan"), """
			  title
			– steps
			    name
			    plan
			  ↑ next
			""");
	}

	[VerifyTest]
	public void AReferenceToTheRootGoesUpFromBelowIt()
	{
		var tree = new LevelTree(Level("Node", Branch("child", Leaf("x"), new LevelRow { Name = "parent", Reference = "Node" })), "Node");

		Shows(Outline(tree, null, 9, "child"), """
			  x
			↑ parent
			""");
		Shows(Outline(tree, null, 9), """
			– child
			    x
			    parent
			""");
	}

	[VerifyTest]
	public void TwoReferencesToOneLevelOpenApart()
	{
		var tree = new LevelTree(Level("root", new LevelRow { Name = "web", Reference = "&base" }, new LevelRow { Name = "worker", Reference = "&base" }));
		tree.Define("&base", () => Level("&base", Branch("log", Leaf("driver"))));

		Shows(Outline(tree, ["worker", "worker > log", "web"], 20), """
			– web
			  + log
			– worker
			  – log
			      driver
			""");
	}

	[VerifyTest]
	public void ATopThatFillsTheFramePagesAndItsRowsDrill()
	{
		var tree = Long(20);

		var first = Outline(tree, ["0", "1"], 8);
		Shows(first, """
			› 0
			› 1
			› 2
			› 3
			› 4
			› 5
			› 6
			› 7
			""");
		first.Page.Label.Should().Be("1–8 of 20");
		first.OpenRows.Should().Equal(["0", "1"]);
		Outline(tree, null, 8).OpenRows.Should().BeEmpty();
	}

	[VerifyTest]
	public void ALastPageWithRowsLeftOpensThem()
	{
		var outline = Outline(Long(20), ["1", "18"], 8, page: 9);

		Shows(outline, """
			+ 16
			+ 17
			– 18
			    x
			    y
			+ 19
			""");
		outline.Page.Label.Should().Be("17–20 of 20");
		Outline(Long(20), ["1", "18"], 8, page: -1).Page.Index.Should().Be(0);
	}

	[VerifyTest]
	public void ARowUnderAClosedOneWaitsForIt()
	{
		var tree = Shop();
		var before = Outline(tree, ["staff", "staff > ada"], 20);
		var closed = Outline(tree, ["staff > ada"], 20);

		Shows(closed, Text(Outline(tree, [], 20)));
		closed.OpenRows.Should().Equal(["staff > ada"]);
		Shows(Outline(tree, ["staff > ada", "staff"], 20), Text(before));
	}

	[VerifyTest]
	public void ARowOfTheListThatNamesNoRowShownChangesNothing()
	{
		var tree = Shop();

		var list = new[] { "nowhere", "", "address > ", "name", "name > x", "address", "address", "orders > nowhere", "address > street > x", "orders > 139" };
		Shows(Outline(tree, list, 12), Text(Outline(tree, ["address"], 12)));
		// The row is in the part of its level that the … row counts.
		Shows(Outline(tree, ["orders", "orders > 139"], 12), Text(Outline(tree, ["orders"], 12)));
	}

	[VerifyTest]
	public void ATrailIsReadAsAFocus()
	{
		var tree = new LevelTree(Level("root", Branch("a>b", Branch("c\\d", Leaf("x"))), new LevelRow { Name = "web", Reference = "&base" }));
		tree.Define("&base", () => Level("&base", Leaf("port")));

		var outline = Outline(tree, null, 20);

		outline.OpenRows.Should().Equal(["a\\>b", "web", "a\\>b > c\\\\d"]);
		Shows(Outline(tree, outline.OpenRows, 20), Text(outline));
		Shows(Outline(tree, [" a\\>b>c\\\\d ", " a\\>b", "&base"], 20), Text(outline));

		// The list of an outline writes the trail of a row shown as the row does, and leaves any other as it was.
		Outline(tree, [" a\\>b>c\\\\d ", " a\\>b", "&base", "&base", "nowhere "], 20).OpenRows.Should().Equal(["a\\>b > c\\\\d", "a\\>b", "web", "web", "nowhere "]);
		Outline(tree, ["&base", " a\\>b>c\\\\d "], 20).OpenRows.Should().Equal(["web", " a\\>b>c\\\\d "]);
		Outline(tree, ["&base", " a\\>b "], 3).OpenRows.Should().Equal(["web", "a\\>b"]);
	}

	[VerifyTest]
	public void ATrailsSegmentGoesOnThroughTheRowsThatContinueIt()
	{
		var tree = new LevelTree(Level("Paths", new LevelRow
		{
			Name = "/plans",
			Continues = true,
			Child = () => Level("/plans", new LevelRow { Name = "/{id}", Continues = true, Child = () => Level("/{id}", Leaf("GET")) }),
		}));

		var outline = Outline(tree, null, 20);

		outline.OpenRows.Should().Equal(["/plans", "/plans/{id}"]);
		Shows(Outline(tree, outline.OpenRows, 20), Text(outline));
	}

	[VerifyTest]
	public void ARowThatNoTrailNamesDoesNotOpenInPlace()
	{
		var tree = new LevelTree(Level("root", Branch("a", Leaf("first")), Branch("a", Leaf("second")), new LevelRow { Name = "blank", Key = "", Child = () => Level("blank", Leaf("third")) }));

		Shows(Outline(tree, null, 20), """
			– a
			    first
			› a
			› blank
			""");
		Shows(Outline(tree, ["a", ""], 20), Text(Outline(tree, null, 20)));
	}

	[VerifyTest]
	public void TheTrailsOfAnOutlineBelowTheRootStartAtTheRoot()
	{
		var outline = Outline(Shop(), ["orders > 0", "address", "orders > 1 > items"], 8, "orders > 1");

		Shows(outline, """
			  id
			– items
			    0
			""");
		outline.Rows.Select(r => r.Trail).Should().Equal(["orders > 1 > id", "orders > 1 > items", "orders > 1 > items > 0"]);
		Outline(Shop(), ["orders"], 8).Rows[^3].Trail.Should().Be("orders");
	}

	[VerifyTest]
	public void OnlyALevelWhoseRowsAreShownIsBuilt()
	{
		static Level Fail() => throw new InvalidOperationException("The level of a closed row was built.");
		var tree = new LevelTree(Level(
			"root",
			new LevelRow { Name = "closed", LevelRows = 10_000, Child = Fail },
			new LevelRow { Name = "base", LevelRows = 10_000, Reference = "&base" },
			Branch("open", new LevelRow { Name = "below", LevelRows = 2, Child = Fail })));
		tree.Define("&base", Fail);

		Shows(Outline(tree, ["open", "closed > 1"], 9), """
			+ closed
			+ base
			– open
			  + below
			""");
		// One row is left, and LevelRows gives the number of rows a level has without building it.
		Shows(Outline(tree, ["open", "closed"], 5), """
			› closed
			› base
			– open
			  › below
			""");
	}

	[VerifyTest]
	public void AnOutlineNeverShowsMoreThanItsLimitAndItsCountsAreRight()
	{
		var tree = Shop();
		for (var limit = 1; limit <= 40; limit++)
		{
			foreach (var focus in new string?[] { null, "orders", "staff" })
			{
				foreach (var list in new string[]?[] { null, [], ["orders"], ["staff", "staff > ada", "orders", "orders > 0", "orders > 1"], ShopTrails })
				{
					Problems(tree, focus, 0, list, limit).Should().BeEmpty();
				}
			}
		}
	}

	[VerifyTest]
	public void AnyListKeepsToTheLimitAndGivesTheSameOutlineAgain()
	{
		var tree = Shop();
		string?[] tops = [null, "orders", "staff", "orders > 1"];
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 13], Gen.Int[0, tops.Length - 1], Gen.Int[0, ShopTrails.Length - 1].Array[0, 8]).Sample(
			(limit, page, top, list) => Problems(tree, tops[top], page, [.. list.Select(i => ShopTrails[i])], limit).Should().BeEmpty());
	}

	[VerifyTest]
	public void ALimitBelowOneThrows() =>
		Throws<ArgumentOutOfRangeException>(() => Outline(Shop(), null, 0));

	/// <summary>What is wrong with the outline of a list, by the rule's points 1 to 5, or an empty text.</summary>
	private static string Problems(LevelTree tree, string? focus, int page, IReadOnlyList<string>? list, int limit)
	{
		var outline = Outline(tree, list, limit, focus, page);
		var problems = new List<string>();
		if (outline.Rows.Count > limit)
		{
			problems.Add($"{outline.Rows.Count} rows of {limit}");
		}

		if (Text(Outline(tree, outline.OpenRows, limit, focus, page)) != Text(outline))
		{
			problems.Add("the outline's own list gives another outline");
		}

		foreach (var row in outline.Rows)
		{
			var shown = outline.Rows.Count(r => r.Row is not null && r.Parent.Focus() == row.Parent.Focus());
			if (row.Row is null && (row.Rest != row.Parent.Level.Rows.Count - shown || row.Rest < 1 || row.Mark != LevelOutlineMark.Drill))
			{
				problems.Add($"{row.Trail} counts {row.Rest}");
			}

			if (row.Mark != LevelOutlineMark.Open)
			{
				continue;
			}

			// A click adds the row to the end of the list, which opens it and closes nothing.
			var clicked = Outline(tree, [.. outline.OpenRows, row.Trail], limit, focus, page);
			if (clicked.Rows.Single(r => r.Row is not null && r.Trail == row.Trail).Mark != LevelOutlineMark.Close)
			{
				problems.Add($"{row.Trail} has + and does not open");
			}

			var closed = outline.Rows.Where(r => r.Mark == LevelOutlineMark.Close).Select(r => r.Trail).Except(clicked.Rows.Where(r => r.Mark == LevelOutlineMark.Close).Select(r => r.Trail)).ToList();
			if (closed.Count > 0)
			{
				problems.Add($"{row.Trail} closes {string.Join(", ", closed)}");
			}
		}

		return problems.Count == 0 ? "" : $"limit {limit}, page {page}, focus '{focus}', list [{string.Join(", ", list ?? ["(none)"])}]: {string.Join("; ", problems)}\n{Text(outline)}";
	}

	private static LevelOutline Outline(LevelTree tree, IReadOnlyList<string>? openRows, int limit, string? focus = null, int page = 0)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var top = LevelTrail.Resolve(tree, focus, diagnostics);
		diagnostics.Should().BeEmpty();
		return LevelOutline.Of(top, page, openRows, limit);
	}

	private static void Shows(LevelOutline outline, string expected) => Text(outline).Should().Be(expected.ReplaceLineEndings("\n"));

	private static string Text(LevelOutline outline) => string.Join('\n', outline.Rows.Select(row =>
		new string(' ', 2 * row.Indent) + Mark(row.Mark) + " " + (row.Row?.Name ?? $"… {row.Rest} more")));

	private static string Mark(LevelOutlineMark mark) => mark switch
	{
		LevelOutlineMark.Open => "+",
		LevelOutlineMark.Close => "–",
		LevelOutlineMark.Drill => "›",
		LevelOutlineMark.Up => "↑",
		_ => " ",
	};

	// The document of the issue's picture, with four rows of depth under staff.
	private static LevelTree Shop() => new(Level(
		"root",
		Leaf("name"),
		Leaf("open"),
		Branch("address", Leaf("street"), Leaf("city")),
		new LevelRow { Name = "orders", LevelRows = 140, Child = () => Level("orders", [.. Enumerable.Range(0, 140).Select(i => Branch($"{i}", Leaf("id"), Branch("items", Leaf("0"))))]) },
		Branch("tags", Leaf("0"), Leaf("1")),
		Branch("staff", Branch("ada", Branch("role", Branch("since", Leaf("year"), Leaf("month")))), Branch("ben", Leaf("role")))));

	private static LevelTree Long(int rows) => new(Level("root", [.. Enumerable.Range(0, rows).Select(i => Branch($"{i}", Leaf("x"), Leaf("y")))]));

	// Two definitions that refer to each other, and one of them to itself.
	private static LevelTree Plans()
	{
		var tree = new LevelTree(Level("root", new LevelRow { Name = "plan", Reference = "Plan" }, new LevelRow { Name = "missing", Reference = "Missing" }));
		tree.Define("Plan", () => Level("Plan", Leaf("title"), new LevelRow { Name = "steps", Reference = "Step" }));
		tree.Define("Step", () => Level("Step", Leaf("name"), new LevelRow { Name = "plan", Reference = "Plan" }, new LevelRow { Name = "next", Reference = "Step" }));
		return tree;
	}

	private static Level Level(string title, params LevelRow[] rows) => new() { Title = title, Rows = rows };

	private static LevelRow Leaf(string name) => new() { Name = name };

	private static LevelRow Branch(string name, params LevelRow[] rows) => new() { Name = name, Child = () => Level(name, rows) };

	private static LevelRow[] Leaves(int count) => [.. Enumerable.Range(0, count).Select(i => Leaf($"{i}"))];
}
