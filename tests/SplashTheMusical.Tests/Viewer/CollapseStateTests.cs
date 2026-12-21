using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class CollapseStateTests
{
	private static readonly CollapseGroup[] Shop =
	[
		new("commerce", null),
		new("ordering", "commerce"),
		new("catalogue", "commerce"),
		new("platform", null),
	];

	[VerifyTest]
	public void TheClosedIdsAreInTheOrderOfTheGroupsWhateverOrderTheyWereClosedIn()
	{
		var one = new CollapseState(Shop, []).Close("platform").Close("ordering");
		var other = new CollapseState(Shop, []).Close("ordering").Close("platform");

		VerifyEquivalent(one.Closed, new[] { "ordering", "platform" });
		VerifyEquivalent(other.Closed, one.Closed);
	}

	[VerifyTest]
	public void OpeningTwoGroupsGivesTheSameStateInEitherOrder()
	{
		var closed = new CollapseState(Shop, []).CloseAll();

		var one = closed.Open("commerce").Open("platform");
		var other = closed.Open("platform").Open("commerce");

		VerifyEquivalent(one.Closed, new[] { "ordering", "catalogue" });
		VerifyEquivalent(other.Closed, one.Closed);
	}

	[VerifyTest]
	public void ClosingAndOpeningAGroupKeepsTheStateOfTheGroupsInsideIt()
	{
		var state = new CollapseState(Shop, ["ordering"]);

		var again = state.Toggle("commerce").Toggle("commerce");

		VerifyEquivalent(state.Toggle("commerce").Closed, new[] { "commerce", "ordering" });
		VerifyEquivalent(again.Closed, new[] { "ordering" });
	}

	[VerifyTest]
	public void OpeningAGroupOpensTheGroupsThatHoldIt()
	{
		var state = new CollapseState(Shop, []).CloseAll().Open("catalogue");

		VerifyEquivalent(state.Closed, new[] { "ordering", "platform" });
		state.IsShown("catalogue").Should().BeTrue();
	}

	[VerifyTest]
	public void AGroupInsideAClosedGroupIsNotShownAndIsHiddenByTheOutermostClosedOne()
	{
		CollapseGroup[] nested = [new("a", null), new("b", "a"), new("c", "b")];
		var state = new CollapseState(nested, ["a", "b"]);

		state.IsShown("a").Should().BeTrue();
		state.IsShown("c").Should().BeFalse();
		state.HiddenBy("c").Should().Be("a");
		state.HiddenBy("a").Should().BeNull();
	}

	[VerifyTest]
	public void AnIdThatNamesNoGroupChangesNothing()
	{
		var state = new CollapseState(Shop, ["missing", "platform"]);

		VerifyEquivalent(state.Closed, new[] { "platform" });
		state.Open("missing").Should().BeSameAs(state);
		state.Close("missing").Should().BeSameAs(state);
		state.Close("platform").Should().BeSameAs(state);
		state.Has("missing").Should().BeFalse();
		state.IsShown("missing").Should().BeFalse();
	}

	[VerifyTest]
	public void AParentThatLoopsDoesNotHang()
	{
		CollapseGroup[] loop = [new("a", "b"), new("b", "a")];
		var state = new CollapseState(loop, ["a"]);

		VerifyEquivalent(state.Open("b").Closed, Array.Empty<string>());
		state.HiddenBy("b").Should().Be("a");
	}

	[VerifyTest]
	public void TheStateOfADiagramsGroupsClosesTheOnesARenderDrawsCollapsed()
	{
		var groups = Mermaid.Default.Groups("flowchart LR\n  subgraph shop [Shop]\n    orders --> db\n    subgraph inner [Inner]\n      x --> y\n    end\n  end\n  gateway --> orders\n  shop@{ view: collapsed }\n");

		var state = CollapseState.FromGroups(groups);

		VerifyEquivalent(state.Closed, new[] { "shop" });
		state.IsShown("inner").Should().BeFalse();
		state.Groups.Should().HaveCount(2);
	}
}
