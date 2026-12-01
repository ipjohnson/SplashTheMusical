using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout;

/// <summary>The port of mermaid's <c>lineJump.ts</c>, which the ELK output draws crossings with.</summary>
public class LineJumpsTests
{
	private static LineJumps.Edge Horizontal(string? curve = "linear", string? end = null) =>
		new("h", [new(0, 50), new(100, 50)], curve, null, end);

	private static LineJumps.Edge Vertical(double x = 50) => new("v", [new(x, 0), new(x, 100)], "linear", null, null);

	[Test]
	public void TheHorizontalSegmentJumpsTheVerticalOne()
	{
		var crossings = LineJumps.FindEdgeIntersections([Vertical(), Horizontal()]);
		Verify(() => crossings.Count == 1);
		Verify(() => crossings[0].JumpEdgeId == "h" && crossings[0].OtherEdgeId == "v" && crossings[0].T == 0.5);
	}

	[Test]
	public void AnArcHopsTheCrossingInTheSegmentsDirection()
	{
		var paths = LineJumps.Apply([Horizontal(), Vertical()], 6, gap: false);
		Verify(() => paths.Count == 1);
		Verify(() => paths["h"] == "M0,50 L44,50 A6,6 0 0 1 56,50 L100,50");
	}

	[Test]
	public void AGapBreaksTheLine() =>
		Verify(() => LineJumps.Apply([Horizontal(), Vertical()], 6, gap: true)["h"] == "M0,50 L44,50 M56,50 L100,50");

	[Test]
	public void TheEndMarkerPullsTheEndBack() =>
		Verify(() => LineJumps.Apply([Horizontal(end: "arrow_point"), Vertical()], 6, gap: false)["h"] == "M0,50 L44,50 A6,6 0 0 1 56,50 L96,50");

	[Test]
	public void AHopTooCloseToTheEndIsDropped()
	{
		// 4 from the end leaves room for a hop of 2, under 0.6 of the radius.
		var paths = LineJumps.Apply([Horizontal(), Vertical(96)], 6, gap: false);
		Verify(() => paths["h"] == "M0,50 L100,50");
	}

	[Test]
	public void ACrossingInsideARoundedCornerIsNotAHop()
	{
		LineJumps.Edge bend = new("b", [new(0, 80), new(40, 80), new(40, 120)], "rounded", null, null);
		LineJumps.Edge line = new("c", [new(38, 60), new(38, 140)], "linear", null, null);
		Verify(!LineJumps.FindEdgeIntersections([bend, line]).Any());
	}

	[Test]
	public void ARoundedEdgeKeepsItsCornersAroundAHop()
	{
		LineJumps.Edge bend = new("b", [new(0, 50), new(100, 50), new(100, 150)], "rounded", null, null);
		var paths = LineJumps.Apply([Vertical(), bend], 6, gap: false);
		Verify(() => paths["b"] == "M0,50 L44,50 A6,6 0 0 1 56,50 L92.929,50 Q100,50 100,57.071 L100,150");
	}

	[Test]
	public void AnEndpointMeetingIsNoCrossingAndASmoothCurveIsLeftAlone()
	{
		LineJumps.Edge touching = new("t", [new(50, 50), new(50, 100)], "linear", null, null);
		Verify(!LineJumps.FindEdgeIntersections([Horizontal(), touching]).Any());
		Verify(!LineJumps.Apply([Horizontal("basis"), Vertical()], 6, gap: false).Any());
		Verify(LineJumps.CurveSupportsLineHops(null) && LineJumps.CurveSupportsLineHops("stepAfter") && !LineJumps.CurveSupportsLineHops("monotoneX"));
	}
}
