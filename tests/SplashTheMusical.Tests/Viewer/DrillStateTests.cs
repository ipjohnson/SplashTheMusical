using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class DrillStateTests
{
	// A level two below the top, on page 2 of 3 of its "all" filter, with a leaf and two rows that open a level.
	private static DiagramLevel Schema(int page = 1, int filter = 1) => new(
		"spec",
		"/plans > POST",
		[new DiagramCrumb("Paths", "", 2), new DiagramCrumb("/plans", "/plans", 0), new DiagramCrumb("POST", "/plans > POST", page)],
		[new DiagramLevelRow("id", null), new DiagramLevelRow("owner", "/plans > POST > owner"), new DiagramLevelRow("steps", "/plans > POST > steps")],
		[new DiagramLevelFilter("required", [0]), new DiagramLevelFilter("all", [0, 1, 2])],
		filter,
		page,
		3,
		8,
		640,
		360,
		28);

	private static DiagramLevel Top(int page = 0) => new("spec", "", [new DiagramCrumb("Paths", "", page)], [new DiagramLevelRow("/plans", "/plans")], [], -1, page, 3, 8, 640, 360, 28);

	[VerifyTest]
	public void AClickOnARowOpensItsLevelOnItsFirstPage()
	{
		var state = DrillState.From(Schema());

		var move = NotNull(state.Click("spec-row-2"));

		move.Should().Be(new DrillMove(DrillMoveKind.Down, "/plans > POST > steps", 0, null, 3));
		state.Click("spec-row-0").Should().BeNull();
		state.Opens(0).Should().BeFalse();
		state.Opens(2).Should().BeTrue();
		state.Opens(3).Should().BeFalse();
		state.Opens(-1).Should().BeFalse();
	}

	[VerifyTest]
	public void ARowWhoseFocusIsACrumbsGoesUpToItWithThePageAndFilterItShowed()
	{
		var plan = new DiagramLevel(
			"spec",
			"/plans > GET > Plan",
			[new DiagramCrumb("Paths", "", 0), new DiagramCrumb("/plans", "/plans", 0), new DiagramCrumb("GET", "/plans > GET", 0), new DiagramCrumb("Plan", "/plans > GET > Plan", 0)],
			[new DiagramLevelRow("steps", "/plans > GET > Plan > steps")],
			[new DiagramLevelFilter("required", [0]), new DiagramLevelFilter("all", [0])],
			0,
			0,
			1,
			8,
			640,
			360,
			28);
		var step = new DiagramLevel(
			"spec",
			"/plans > GET > Plan > steps",
			[.. plan.Crumbs, new DiagramCrumb("Step", "/plans > GET > Plan > steps", 0)],
			[new DiagramLevelRow("plan", "/plans > GET > Plan"), new DiagramLevelRow("next", null)],
			[],
			-1,
			0,
			1,
			8,
			640,
			360,
			28);
		var down = NotNull(DrillState.From(plan).Open(0));
		var state = DrillState.From(plan).Arrive(down, step);

		state.Click("spec-row-0").Should().Be(new DrillMove(DrillMoveKind.Up, "/plans > GET > Plan", 0, "required", 3));
		state.Open(1).Should().BeNull();
	}

	[VerifyTest]
	public void AClickOnACrumbGoesUpToItsLevel()
	{
		var state = DrillState.From(Schema());

		state.Click("spec-crumb-0").Should().Be(new DrillMove(DrillMoveKind.Up, "", 2, null, 0));
		state.Click("spec-crumb-1").Should().Be(new DrillMove(DrillMoveKind.Up, "/plans", 0, null, 1));
		state.Click("spec-crumb-2").Should().BeNull();
		state.ToCrumb(3).Should().BeNull();
		state.ToCrumb(-1).Should().BeNull();
	}

	[VerifyTest]
	public void BackGoesUpOneLevelAndNotPastTheTop()
	{
		DrillState.From(Schema()).Up().Should().Be(new DrillMove(DrillMoveKind.Up, "/plans", 0, null, 1));
		var top = DrillState.From(Top());
		top.CanGoUp.Should().BeFalse();
		top.Up().Should().BeNull();
	}

	[VerifyTest]
	public void ThePagerTurnsThePageWithTheSameFilterAndStopsAtEachEnd()
	{
		var state = DrillState.From(Schema());

		state.Click("spec-page-next").Should().Be(new DrillMove(DrillMoveKind.NextPage, "/plans > POST", 2, "all", 2));
		state.Click("spec-page-previous").Should().Be(new DrillMove(DrillMoveKind.PreviousPage, "/plans > POST", 0, "all", 2));
		DrillState.From(Schema(page: 2)).NextPage().Should().BeNull();
		DrillState.From(Schema(page: 0)).PreviousPage().Should().BeNull();
	}

	[VerifyTest]
	public void TheSwitchShowsAnotherFilterOnItsFirstPage()
	{
		var state = DrillState.From(Schema());

		state.Filter.Should().Be("all");
		state.Click("spec-filter-0").Should().Be(new DrillMove(DrillMoveKind.Switch, "/plans > POST", 0, "required", 2));
		state.ShowFilter(1).Should().BeNull();
		state.ShowFilter(2).Should().BeNull();
		DrillState.From(Top()).Filter.Should().BeNull();
		DrillState.From(Top()).ShowFilter(0).Should().BeNull();
	}

	[VerifyTest]
	[Row("other-row-1")]
	[Row("spec")]
	[Row("spec-")]
	[Row("spec-row-")]
	[Row("spec-row-1a")]
	[Row("spec-row--1")]
	[Row("spec-row-1234567890")]
	[Row("spec-rows-1")]
	[Row("spec-page")]
	[Row("spec-1")]
	public void AnIdThatNamesNoPartMovesNothing(string id) => DrillState.From(Schema()).Click(id).Should().BeNull();

	[VerifyTest]
	public void AMoveBackUpShowsThePageAndFilterTheLevelShowedOnTheWayDown()
	{
		var state = DrillState.From(Schema(page: 2, filter: 0));
		var down = NotNull(state.Open(1));
		var owner = new DiagramLevel(
			"spec",
			"/plans > POST > owner",
			[.. Schema().Crumbs, new DiagramCrumb("owner", "/plans > POST > owner", 0)],
			[],
			[],
			-1,
			0,
			1,
			8,
			640,
			360,
			28);

		var below = state.Arrive(down, owner);

		below.Depth.Should().Be(3);
		below.Stops[2].Should().Be(new DrillStop("/plans > POST", 2, "required"));
		below.Up().Should().Be(new DrillMove(DrillMoveKind.Up, "/plans > POST", 2, "required", 2));
		below.Up()!.Request(new ViewerRequest { Look = "neo" }).Should().Be(new ViewerRequest { Look = "neo", Focus = "/plans > POST", LevelPage = 2, LevelFilter = "required" });
	}

	[VerifyTest]
	public void ALevelTheMoveDidNotReachKeepsOnlyTheStopsAboveIt()
	{
		var state = DrillState.From(Schema());
		var down = NotNull(state.Open(2));

		var top = state.Arrive(down, Top());

		top.Depth.Should().Be(0);
		top.Stops.Should().BeEmpty();
	}

	[VerifyTest]
	public void AStopWhoseFocusIsNotItsCrumbsIsReplacedByTheCrumbsPage()
	{
		var state = new DrillState(Schema(), [new DrillStop("", 1, null), new DrillStop("/teams", 4, "all")]);

		state.Stops[0].Should().Be(new DrillStop("", 1, null));
		state.Stops[1].Should().Be(new DrillStop("/plans", 0, null));
		new DrillState(Schema(), [new DrillStop("/x", 1, null), new DrillStop("/plans", 4, null)]).Stops[1].Should().Be(new DrillStop("/plans", 0, null));
	}
}
