using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class CollapseTransitionTests
{
	private static CollapsePart Node(string id, double x, double y, double width = 80, double height = 40) => new(id, false, new ViewerRect(x, y, width, height), null);

	private static CollapsePart Frame(string id, double x, double y, double width, double height) =>
		new(id, true, new ViewerRect(x, y, width, height), new ViewerPoint(x + width / 2, y + 14));

	private static CollapseMotion Of(CollapsePlan plan, string id) => Single(plan.Motions, m => m.Id == id);

	[VerifyTest]
	public void TheOpenedGroupsTitleIsHeldWhereItsNodesLabelWas()
	{
		var plan = CollapseTransition.Plan([Node("shop", 100, 40, 100, 40)], [Frame("shop", 100, 20, 300, 180), Node("orders", 120, 60)], "shop");

		plan.HeldFrom.Should().Be(new ViewerPoint(150, 60));
		plan.HeldTo.Should().Be(new ViewerPoint(250, 34));
		plan.Opened.Should().Be(new ViewerRect(100, 20, 300, 180));
		// The camera that holds the title draws the new title at the pixel of the old label.
		var camera = new Camera(2, 10, 20);
		var held = camera.Holding(plan.HeldFrom, plan.HeldTo);
		held.ToScreen(250, 34).Should().Be(camera.ToScreen(150, 60));
	}

	[VerifyTest]
	public void AnOpenedGroupGrowsFromItsNodeAndWhatItHoldsAppearsLate()
	{
		var plan = CollapseTransition.Plan(
			[Node("shop", 100, 40, 100, 40), Node("gateway", 0, 40)],
			[Frame("shop", 100, 20, 300, 180), Node("orders", 120, 60), Node("gateway", 0, 90)],
			"shop");

		var grow = Of(plan, "shop");
		grow.Kind.Should().Be(CollapseMotionKind.Grow);
		// The old box is moved by the distance the title moved, (100, -26), so it is in the new drawing's units.
		grow.From.Should().Be(new ViewerRect(200, 14, 100, 40));
		grow.To.Should().Be(new ViewerRect(100, 20, 300, 180));
		var member = Of(plan, "orders");
		member.Kind.Should().Be(CollapseMotionKind.Appear);
		member.Begin.Should().Be(CollapseTransition.LateBegin);
		member.End.Should().Be(CollapseTransition.Duration);
		var neighbour = Of(plan, "gateway");
		neighbour.Kind.Should().Be(CollapseMotionKind.Move);
		neighbour.From.Should().Be(new ViewerRect(100, 14, 80, 40));
	}

	[VerifyTest]
	public void AClosedGroupShrinksToItsNodeAndWhatItHeldLeavesEarly()
	{
		var plan = CollapseTransition.Plan(
			[Frame("shop", 100, 20, 300, 180), Node("orders", 120, 60)],
			[Node("shop", 100, 40, 100, 40)],
			"shop");

		plan.Opened.Should().BeNull();
		var motions = plan.Motions;
		motions.Should().HaveCount(3);
		var shrink = Single(motions, m => m.Kind == CollapseMotionKind.Shrink);
		shrink.Id.Should().Be("shop");
		shrink.To.Should().Be(new ViewerRect(100, 40, 100, 40));
		var node = Single(motions, m => m.Kind == CollapseMotionKind.Appear);
		node.Begin.Should().Be(CollapseTransition.NodeBegin);
		var left = Single(motions, m => m.Kind == CollapseMotionKind.Leave);
		left.Id.Should().Be("orders");
		left.End.Should().Be(CollapseTransition.EarlyEnd);
	}

	[VerifyTest]
	public void APartThatKeepsItsPlaceBesideTheAnchorHasNoMotion()
	{
		// Everything moved 50 right with the anchor, so nothing moves on screen once the camera holds the anchor.
		var plan = CollapseTransition.Plan(
			[Node("shop", 100, 40), Node("gateway", 0, 40)],
			[Node("shop", 150, 40), Node("gateway", 50, 40.2)],
			"shop");

		plan.Motions.Should().BeEmpty();
	}

	[VerifyTest]
	public void EveryMotionEndsWithinTheBudget()
	{
		var plan = CollapseTransition.Plan(
			[Node("shop", 100, 40), Node("gateway", 0, 40), Node("gone", 0, 200)],
			[Frame("shop", 100, 20, 300, 180), Node("orders", 120, 60), Node("gateway", 0, 90)],
			"shop");

		CollapseTransition.Duration.Should().BeLessThanOrEqualTo(0.3);
		foreach (var motion in plan.Motions)
		{
			motion.Begin.Should().BeGreaterThanOrEqualTo(0);
			motion.Begin.Should().BeLessThan(motion.End);
			motion.End.Should().BeLessThanOrEqualTo(CollapseTransition.Duration);
		}
	}

	[VerifyTest]
	public void WithoutAnAnchorNothingIsHeld()
	{
		var plan = CollapseTransition.Plan([Node("a", 0, 0), Node("gone", 0, 50)], [Node("a", 30, 0), Frame("new", 0, 80, 200, 100)], null);

		plan.HeldFrom.Should().Be(plan.HeldTo);
		Of(plan, "a").From.Should().Be(new ViewerRect(0, 0, 80, 40));
		Of(plan, "new").Begin.Should().Be(0);
		Of(plan, "gone").End.Should().Be(CollapseTransition.Duration);
	}
}
