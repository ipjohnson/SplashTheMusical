using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadResult"/>: <see cref="DreadResult.Reset"/> makes an empty drawing of the counts whatever it held
/// before, and <see cref="DreadResult.AddPoint"/> keeps each edge's points in one run.
/// </summary>
public class DreadResultTests
{
	[VerifyTest]
	public void ResetMakesAnEmptyDrawingOfTheCounts()
	{
		var result = new DreadResult();

		result.Reset(2, 3, 1);

		result.NodeCount.Should().Be(2);
		result.EdgeCount.Should().Be(3);
		result.GroupCount.Should().Be(1);
		result.PointCount.Should().Be(0);
		VerifyEquivalent(result.NodeX, new double[] { 0, 0 });
		VerifyEquivalent(result.RouteOwner, new[] { -1, -1, -1 });
		VerifyEquivalent(result.RouteLength, new[] { 0, 0, 0 });
		result.LabelPlaced.Length.Should().Be(3 * DreadInput.LabelSlots);
		result.GroupFramed[0].Should().BeFalse();
	}

	[VerifyTest]
	public void ResetClearsWhatAnEarlierDrawingWrote()
	{
		var result = new DreadResult();
		result.Reset(3, 2, 2);
		Fill(result);

		result.Reset(2, 1, 1);

		result.Width.Should().Be(0);
		result.Height.Should().Be(0);
		result.PointCount.Should().Be(0);
		VerifyEquivalent(result.NodeX[..2], new double[] { 0, 0 });
		VerifyEquivalent(result.NodeY[..2], new double[] { 0, 0 });
		VerifyEquivalent(result.NodeWidth[..2], new double[] { 0, 0 });
		VerifyEquivalent(result.NodeHeight[..2], new double[] { 0, 0 });
		result.GroupFramed[0].Should().BeFalse();
		result.GroupLeft[0].Should().Be(0);
		result.GroupTop[0].Should().Be(0);
		result.GroupWidth[0].Should().Be(0);
		result.GroupHeight[0].Should().Be(0);
		result.RouteStart[0].Should().Be(0);
		result.RouteLength[0].Should().Be(0);
		result.RouteOwner[0].Should().Be(-1);
		VerifyEquivalent(result.LabelPlaced[..3], new[] { false, false, false });
		VerifyEquivalent(result.LabelX[..3], new double[] { 0, 0, 0 });
		VerifyEquivalent(result.LabelY[..3], new double[] { 0, 0, 0 });
	}

	[VerifyTest]
	public void ResetKeepsTheArraysWhenTheyHaveRoom()
	{
		var result = new DreadResult();
		result.Reset(3, 2, 2);
		var nodes = result.NodeX;
		var size = result.Size;

		result.Reset(2, 1, 1);

		ReferenceEquals(result.NodeX, nodes).Should().BeTrue();
		result.Size.Should().Be(size);
	}

	[VerifyTest]
	public void ANegativeCountThrows()
	{
		var thrown = Throws<ArgumentException>(() => new DreadResult().Reset(0, -1, 0));

		thrown.Message.Should().Be("A count of a DeathRattleDazzle drawing is negative.");
	}

	[VerifyTest]
	public void EachEdgesPointsAreOneRunInTheOrderAdded()
	{
		var result = new DreadResult();
		result.Reset(0, 3, 0);

		result.AddPoint(2, 1, 2);
		result.AddPoint(2, 3, 4);
		result.AddPoint(0, 5, 6);
		for (var i = 0; i < 20; i++)
		{
			result.AddPoint(0, i, -i);
		}

		result.PointCount.Should().Be(23);
		result.RouteStart[2].Should().Be(0);
		result.RouteLength[2].Should().Be(2);
		result.RouteStart[0].Should().Be(2);
		result.RouteLength[0].Should().Be(21);
		result.RouteLength[1].Should().Be(0);
		result.PointX(2, 1).Should().Be(3);
		result.PointY(2, 1).Should().Be(4);
		result.PointX(0, 0).Should().Be(5);
		result.PointY(0, 20).Should().Be(-19);
	}

	[VerifyTest]
	public void APointOfAnEdgeWhoseRunHasEndedThrows()
	{
		var result = new DreadResult();
		result.Reset(0, 2, 0);
		result.AddPoint(0, 0, 0);
		result.AddPoint(1, 0, 0);

		var thrown = Throws<InvalidOperationException>(() => result.AddPoint(0, 1, 1));

		thrown.Message.Should().Be("The route of edge 0 was ended by another edge's point.");
	}

	[VerifyTest]
	[Row(-1)]
	[Row(2)]
	public void APointOfAnEdgeOutsideTheDrawingThrows(int edge)
	{
		var result = new DreadResult();
		result.Reset(0, 2, 0);

		var thrown = Throws<ArgumentException>(() => result.AddPoint(edge, 0, 0));

		thrown.Message.Should().Be($"Edge {edge} is not an edge of the drawing.");
	}

	/// <summary>Writes something into every array and the size of the drawing.</summary>
	internal static void Fill(DreadResult result)
	{
		result.Width = 10;
		result.Height = 20;
		for (var v = 0; v < result.NodeCount; v++)
		{
			result.NodeX[v] = 1;
			result.NodeY[v] = 2;
			result.NodeWidth[v] = 3;
			result.NodeHeight[v] = 4;
		}

		for (var g = 0; g < result.GroupCount; g++)
		{
			result.GroupFramed[g] = true;
			result.GroupLeft[g] = 5;
			result.GroupTop[g] = 6;
			result.GroupWidth[g] = 7;
			result.GroupHeight[g] = 8;
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			result.RouteOwner[e] = 0;
			result.AddPoint(e, 1, 1);
			result.AddPoint(e, 1, 2);
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				result.LabelPlaced[e * DreadInput.LabelSlots + slot] = true;
				result.LabelX[e * DreadInput.LabelSlots + slot] = 9;
				result.LabelY[e * DreadInput.LabelSlots + slot] = 9;
			}
		}
	}
}
