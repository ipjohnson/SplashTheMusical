namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadGate"/> on drawings made by hand: <see cref="DreadSketch.Clean"/> passes, and each change that makes
/// one fault gives that fault alone, and so does each change to <see cref="DreadSketch.Framed"/> that breaks one frame
/// rule. A check compares all thirteen counts, so a change that makes a second fault fails it.
/// </summary>
public class DreadGateTests
{
	[VerifyTest]
	public void TheCleanDrawingPasses()
	{
		var gate = Measure(DreadSketch.Clean());

		gate.ToString().Should().Be(Counts());
		gate.Passes.Should().BeTrue();
	}

	[VerifyTest]
	public void TwoNodesThatOverlapAreANodeOverlap()
	{
		var sketch = DreadSketch.Clean();
		sketch.Nodes.Add(new SketchNode(230, 0));

		var gate = Measure(sketch);

		gate.ToString().Should().Be(Counts(nodeOverlaps: 1));
		gate.Passes.Should().BeFalse();
	}

	[VerifyTest]
	public void NodesThatOnlyTouchDoNotOverlap()
	{
		var sketch = DreadSketch.Clean();
		sketch.Nodes.Add(new SketchNode(240, 0));

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	public void ATraceThroughAnotherNodeIsATraceThroughANode()
	{
		var sketch = DreadSketch.Clean();
		sketch.Nodes.Add(new SketchNode(0, 50));

		Measure(sketch).ToString().Should().Be(Counts(tracesThroughNodes: 1));
	}

	[VerifyTest]
	public void TwoTracesOfTwoOwnersOnOneLineAreTracesOnOneLine()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[1].Points = [200, 10, 200, 50, 0, 50, 0, 90];

		Measure(sketch).ToString().Should().Be(Counts(tracesOnOneLine: 1));
	}

	[VerifyTest]
	public void TwoTracesOfOneOwnerMayShareALine()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[1].Points = [200, 10, 200, 50, 0, 50, 0, 90];
		sketch.Edges[1].Owner = 0;

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	public void ASegmentThatIsNeitherHorizontalNorVerticalIsSlanted()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Points = [0, 10, 10, 90];

		Measure(sketch).ToString().Should().Be(Counts(slantedSegments: 1));
	}

	[VerifyTest]
	public void ARouteThatStopsShortOfItsTargetEndsOffBorder()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Points = [0, 10, 0, 80];

		Measure(sketch).ToString().Should().Be(Counts(endsOffBorder: 1));
	}

	[VerifyTest]
	public void ARouteThatStartsInsideItsSourceEndsOffBorder()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Points = [0, 0, 0, 90];

		Measure(sketch).ToString().Should().Be(Counts(endsOffBorder: 1));
	}

	[VerifyTest]
	public void ALabelOnANodeIsALabelHit()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Label = new SketchLabel(0, 110);

		Measure(sketch).ToString().Should().Be(Counts(labelHits: 1));
	}

	[VerifyTest]
	public void ALabelOnAnotherEdgesTraceIsALabelHit()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Label = new SketchLabel(200, 50);

		Measure(sketch).ToString().Should().Be(Counts(labelHits: 1));
	}

	[VerifyTest]
	public void TwoLabelsThatOverlapAreALabelHit()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[1].Label = new SketchLabel(-40, 55);

		Measure(sketch).ToString().Should().Be(Counts(labelHits: 1));
	}

	[VerifyTest]
	public void ALabelOnItsOwnTraceIsNoHit()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Label = new SketchLabel(0, 50);

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	public void ALabelTheEngineDidNotPlaceIsNotJudged()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Label = new SketchLabel(0, 95, Placed: false);

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	public void AnInvisibleEdgeIsNotJudged()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Points = [0, 10, 10, 80];
		sketch.Edges[0].Label = new SketchLabel(0, 95);
		sketch.Edges[0].Invisible = true;

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	[Row(true, 0, 0)]
	[Row(false, 1, 3)]
	public void AnEndOnAGroupLiesOnTheBorderOfItsFrame(bool framed, int endsOffBorder, int nodesOutsideFrames)
	{
		var sketch = DreadSketch.Clean();
		sketch.Groups.Add(new SketchGroup(-100, -50, 400, 200, framed));
		for (var v = 0; v < sketch.Nodes.Count; v++)
		{
			sketch.Nodes[v] = sketch.Nodes[v] with { Group = 0 };
		}

		sketch.Edges.Add(new SketchEdge { From = 0, FromGroup = true, To = 0, Owner = -1, Points = [-100, 0, -20, 0] });

		Measure(sketch).ToString().Should().Be(Counts(endsOffBorder: endsOffBorder, nodesOutsideFrames: nodesOutsideFrames));
	}

	[VerifyTest]
	public void TheFramedDrawingPasses()
	{
		var gate = Measure(DreadSketch.Framed());

		gate.ToString().Should().Be(Counts());
		gate.Passes.Should().BeTrue();
	}

	[VerifyTest]
	public void ANodeOutsideTheFrameOfItsGroupIsANodeOutsideFrames()
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[1] = sketch.Groups[1] with { Height = 45 };

		var gate = Measure(sketch);

		gate.ToString().Should().Be(Counts(nodesOutsideFrames: 1));
		gate.Passes.Should().BeFalse();
	}

	[VerifyTest]
	public void ANodeOfAGroupWithoutAFrameIsANodeOutsideFrames()
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[1] = sketch.Groups[1] with { Framed = false };

		Measure(sketch).ToString().Should().Be(Counts(nodesOutsideFrames: 1));
	}

	[VerifyTest]
	public void ANodeInTheFrameOfAGroupThatDoesNotHoldItIsAForeignNode()
	{
		var sketch = DreadSketch.Framed();
		sketch.Nodes.Add(new SketchNode(-20, 45));

		Measure(sketch).ToString().Should().Be(Counts(foreignNodesInFrames: 1));
	}

	[VerifyTest]
	public void TwoFramesOfGroupsSideBySideThatOverlapAreAFrameOverlap()
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[2] = sketch.Groups[2] with { Left = 30, Top = 0 };

		Measure(sketch).ToString().Should().Be(Counts(frameOverlaps: 1));
	}

	[VerifyTest]
	public void AFrameInsideTheFrameOfItsParentDoesNotOverlapIt() =>
		Measure(DreadSketch.Framed()).FrameOverlaps.Should().Be(0);

	[VerifyTest]
	[Row(-40, -70, 80, 185)]
	[Row(-35, -70, 75, 190)]
	public void ANodeCloserToItsFrameThanThePaddingCrowdsTheFrame(double left, double top, double width, double height)
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[0] = sketch.Groups[0] with { Left = left, Top = top, Width = width, Height = height };

		Measure(sketch).ToString().Should().Be(Counts(crowdedFrames: 1));
	}

	[VerifyTest]
	public void ANodeWithoutRoomForTheTitleAboveItCrowdsTheFrame()
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[1] = sketch.Groups[1] with { Top = -35, Height = 55 };

		Measure(sketch).ToString().Should().Be(Counts(crowdedFrames: 1));
	}

	/// <summary>The rows are I poking out of the top of O, and I inside O but in the room of O's title.</summary>
	[VerifyTest]
	[Row(-70, -35)]
	[Row(-60, -70)]
	public void AFrameNotInsideItsParentsWithThePaddingAndTitleCrowdsTheParent(double childTop, double parentTop)
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[1] = sketch.Groups[1] with { Top = childTop, Height = 20 - childTop };
		sketch.Groups[0] = sketch.Groups[0] with { Top = parentTop, Height = 120 - parentTop };

		Measure(sketch).ToString().Should().Be(Counts(crowdedFrames: 1));
	}

	[VerifyTest]
	public void ATraceThroughTheFrameOfAGroupThatHoldsNeitherEndIsATraceThroughFrames()
	{
		var sketch = DreadSketch.Framed();
		sketch.Edges[1].Points = [200, -10, 200, -25, -35, -25, -35, 100, -20, 100];

		var gate = Measure(sketch);

		gate.ToString().Should().Be(Counts(tracesThroughFrames: 1));
		gate.EdgesThroughFrames.Should().Be(1);
	}

	[VerifyTest]
	public void TwoSegmentsOfOneEdgeThroughAFrameAreOneEdgeThroughFrames()
	{
		var sketch = DreadSketch.Framed();
		sketch.Edges[1].Points = [200, -10, 200, -25, -35, -25, -35, 15, 35, 15, 35, 100, 20, 100];

		var gate = Measure(sketch);

		gate.ToString().Should().Be(Counts(tracesThroughFrames: 2));
		gate.EdgesThroughFrames.Should().Be(1);
	}

	[VerifyTest]
	[Row(60, 20, true, 1)]
	[Row(50, 20, false, 1)]
	[Row(50, 20, true, 0)]
	public void AGroupWithNoMemberHasAFrameOfItsTitlesSize(double width, double height, bool framed, int offSize)
	{
		var sketch = DreadSketch.Framed();
		sketch.Groups[2] = sketch.Groups[2] with { Width = width, Height = height, Framed = framed };

		Measure(sketch).ToString().Should().Be(Counts(emptyFramesOffSize: offSize));
	}

	private static DreadGate Measure(DreadSketch sketch)
	{
		var (input, result) = sketch.Build();
		return DreadGate.Measure(input, result);
	}

	[VerifyTest]
	public void ALabelOnTheArrowheadIsALabelOnAMarker()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].TargetMarker = 10;
		sketch.Edges[0].Label = new SketchLabel(0, 72);

		var gate = Measure(sketch);

		gate.ToString().Should().Be(Counts(labelsOnMarkers: 1));
		gate.Passes.Should().BeFalse();
	}

	[VerifyTest]
	public void ALabelOnTheMarkerAtTheSourceIsALabelOnAMarker()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].SourceMarker = 10;
		sketch.Edges[0].Label = new SketchLabel(0, 28);

		Measure(sketch).ToString().Should().Be(Counts(labelsOnMarkers: 1));
	}

	[VerifyTest]
	public void ALabelTheMarkerGapClearOfTheArrowheadPasses()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].TargetMarker = 10;
		sketch.Edges[0].Label = new SketchLabel(0, 80 - DreadGate.MarkerGap - 7);

		Measure(sketch).ToString().Should().Be(Counts());
	}

	[VerifyTest]
	public void ALabelOverTheEndOfATraceWithNoMarkerIsALabelOnAMarker()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[0].Label = new SketchLabel(0, 82);

		Measure(sketch).ToString().Should().Be(Counts(labelsOnMarkers: 1));
	}

	[VerifyTest]
	public void AMarkerStretchFollowsTheTraceAroundATurn()
	{
		var sketch = DreadSketch.Clean();
		sketch.Edges[1].TargetMarker = 200;
		sketch.Edges[1].Label = new SketchLabel(200, 72);

		Measure(sketch).ToString().Should().Be(Counts(labelsOnMarkers: 1));
	}

	private static string Counts(
		int nodeOverlaps = 0,
		int tracesThroughNodes = 0,
		int tracesOnOneLine = 0,
		int slantedSegments = 0,
		int endsOffBorder = 0,
		int labelHits = 0,
		int labelsOnMarkers = 0,
		int nodesOutsideFrames = 0,
		int foreignNodesInFrames = 0,
		int frameOverlaps = 0,
		int crowdedFrames = 0,
		int tracesThroughFrames = 0,
		int emptyFramesOffSize = 0) =>
		$"node overlaps {nodeOverlaps}, traces through nodes {tracesThroughNodes}, traces on one line {tracesOnOneLine}, "
		+ $"slanted segments {slantedSegments}, ends off border {endsOffBorder}, label hits {labelHits}, labels on markers {labelsOnMarkers}, "
		+ $"nodes outside frames {nodesOutsideFrames}, foreign nodes in frames {foreignNodesInFrames}, frame overlaps {frameOverlaps}, "
		+ $"crowded frames {crowdedFrames}, traces through frames {tracesThroughFrames}, empty frames off size {emptyFramesOffSize}";
}
