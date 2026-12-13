using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout;

/// <summary>The port of mermaid's <c>lineJump.ts</c>, which the ELK output draws crossings with.</summary>
public class LineJumpsTests
{
	private static LineJumps.Edge Horizontal(string? curve = "linear", string? end = null) =>
		new("h", [new(0, 50), new(100, 50)], curve, null, end);

	private static LineJumps.Edge Vertical(double x = 50) => new("v", [new(x, 0), new(x, 100)], "linear", null, null);

	[VerifyTest]
	public void TheHorizontalSegmentJumpsTheVerticalOne()
	{
		var crossings = LineJumps.FindEdgeIntersections([Vertical(), Horizontal()]);
		crossings.Should().HaveCount(1);
		crossings[0].JumpEdgeId.Should().Be("h");
		crossings[0].OtherEdgeId.Should().Be("v");
		crossings[0].T.Should().Be(0.5);
	}

	[VerifyTest]
	public void AnArcHopsTheCrossingInTheSegmentsDirection()
	{
		var paths = LineJumps.Apply([Horizontal(), Vertical()], 6, gap: false);
		paths.Count.Should().Be(1);
		paths["h"].Should().Be("M0,50 L44,50 A6,6 0 0 1 56,50 L100,50");
	}

	[VerifyTest]
	public void AGapBreaksTheLine() =>
		LineJumps.Apply([Horizontal(), Vertical()], 6, gap: true)["h"].Should().Be("M0,50 L44,50 M56,50 L100,50");

	[VerifyTest]
	public void TheEndMarkerPullsTheEndBack() =>
		LineJumps.Apply([Horizontal(end: "arrow_point"), Vertical()], 6, gap: false)["h"].Should().Be("M0,50 L44,50 A6,6 0 0 1 56,50 L96,50");

	[VerifyTest]
	public void AHopTooCloseToTheEndIsDropped()
	{
		// 4 from the end leaves room for a hop of 2, under 0.6 of the radius.
		var paths = LineJumps.Apply([Horizontal(), Vertical(96)], 6, gap: false);
		paths["h"].Should().Be("M0,50 L100,50");
	}

	[VerifyTest]
	public void ACrossingInsideARoundedCornerIsNotAHop()
	{
		LineJumps.Edge bend = new("b", [new(0, 80), new(40, 80), new(40, 120)], "rounded", null, null);
		LineJumps.Edge line = new("c", [new(38, 60), new(38, 140)], "linear", null, null);
		LineJumps.FindEdgeIntersections([bend, line]).Should().BeEmpty();
	}

	[VerifyTest]
	public void ARoundedEdgeKeepsItsCornersAroundAHop()
	{
		LineJumps.Edge bend = new("b", [new(0, 50), new(100, 50), new(100, 150)], "rounded", null, null);
		var paths = LineJumps.Apply([Vertical(), bend], 6, gap: false);
		paths["b"].Should().Be("M0,50 L44,50 A6,6 0 0 1 56,50 L92.929,50 Q100,50 100,57.071 L100,150");
	}

	[VerifyTest]
	public void AnEndpointMeetingIsNoCrossingAndASmoothCurveIsLeftAlone()
	{
		LineJumps.Edge touching = new("t", [new(50, 50), new(50, 100)], "linear", null, null);
		LineJumps.FindEdgeIntersections([Horizontal(), touching]).Should().BeEmpty();
		LineJumps.Apply([Horizontal("basis"), Vertical()], 6, gap: false).Should().BeEmpty();
		LineJumps.CurveSupportsLineHops(null).Should().BeTrue();
		LineJumps.CurveSupportsLineHops("stepAfter").Should().BeTrue();
		LineJumps.CurveSupportsLineHops("monotoneX").Should().BeFalse();
	}
}
