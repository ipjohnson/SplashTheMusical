namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadGate"/> on drawings made by hand: <see cref="DreadSketch.Clean"/> passes, and each change that makes
/// one fault gives that fault alone. A check compares all six counts, so a change that makes a second fault fails it.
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
		sketch.Edges[0].Label = new SketchLabel(0, 95);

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
	[Row(true, 0)]
	[Row(false, 1)]
	public void AnEndOnAGroupLiesOnTheBorderOfItsFrame(bool framed, int endsOffBorder)
	{
		var sketch = DreadSketch.Clean();
		sketch.Groups.Add(new SketchGroup(-100, -50, 400, 200, framed));
		sketch.Edges.Add(new SketchEdge { From = 0, FromGroup = true, To = 0, Owner = -1, Points = [-100, 0, -20, 0] });

		Measure(sketch).ToString().Should().Be(Counts(endsOffBorder: endsOffBorder));
	}

	private static DreadGate Measure(DreadSketch sketch)
	{
		var (input, result) = sketch.Build();
		return DreadGate.Measure(input, result);
	}

	private static string Counts(int nodeOverlaps = 0, int tracesThroughNodes = 0, int tracesOnOneLine = 0, int slantedSegments = 0, int endsOffBorder = 0, int labelHits = 0) =>
		$"node overlaps {nodeOverlaps}, traces through nodes {tracesThroughNodes}, traces on one line {tracesOnOneLine}, "
		+ $"slanted segments {slantedSegments}, ends off border {endsOffBorder}, label hits {labelHits}";
}
