using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadScratch"/>: a new instance holds no graph, a layout's start gives the result sized to the graph and
/// as empty from a used instance as from a new one, and a release keeps the room and holds no graph.
/// </summary>
public class DreadScratchTests
{
	[VerifyTest]
	public void ANewScratchHoldsNoGraph()
	{
		var scratch = new DreadScratch();

		scratch.HoldsNoGraph.Should().BeTrue();
		scratch.Size.Should().Be(0);
	}

	[VerifyTest]
	public void StartGivesTheResultSizedToTheGraph()
	{
		var scratch = new DreadScratch();

		var result = scratch.Start(new DreadInput(4, 3, 2, 0, 0));

		result.NodeCount.Should().Be(4);
		result.EdgeCount.Should().Be(3);
		result.GroupCount.Should().Be(2);
		scratch.HoldsNoGraph.Should().BeFalse();
		scratch.Size.Should().Be(result.Size);
	}

	[VerifyTest]
	public void AUsedScratchStartsAsANewOneDoes()
	{
		var used = new DreadScratch();
		DreadResultTests.Fill(used.Start(new DreadInput(5, 4, 3, 0, 0)));
		var input = new DreadInput(3, 2, 2, 0, 0);

		var fromUsed = used.Start(input);
		var fromNew = new DreadScratch().Start(input);

		Describe(fromUsed).Should().Be(Describe(fromNew));
	}

	[VerifyTest]
	public void ReleaseKeepsTheRoomAndHoldsNoGraph()
	{
		var scratch = new DreadScratch();
		DreadResultTests.Fill(scratch.Start(new DreadInput(3, 2, 1, 0, 0)));
		var size = scratch.Size;

		scratch.Release();

		scratch.HoldsNoGraph.Should().BeTrue();
		scratch.Size.Should().Be(size);
	}

	[VerifyTest]
	public void ReleaseAfterTheLayeredStagesHoldsNoGraphAndKeepsTheRoom()
	{
		var input = new DreadInput(3, 2, 1, 0, 0);
		input.EdgeSource[0] = 0;
		input.EdgeTarget[0] = 1;
		input.EdgeSource[1] = 0;
		input.EdgeTarget[1] = 2;
		input.NodeGroup[2] = 0;
		var scratch = DreadLayersTests.Lay(input, new DreadScratch());
		scratch.HoldsNoGraph.Should().BeFalse();
		var size = scratch.Size;

		scratch.Release();

		scratch.HoldsNoGraph.Should().BeTrue();
		scratch.BandCount.Should().Be(0);
		scratch.RankCount.Should().Be(0);
		scratch.ItemCount.Should().Be(0);
		scratch.SegmentCount.Should().Be(0);
		scratch.Size.Should().Be(size);
	}

	/// <summary>The counts' part of every array of a result, and its counts and size, as text.</summary>
	private static string Describe(DreadResult r)
	{
		var labels = r.EdgeCount * DreadInput.LabelSlots;
		return string.Join(
			'\n',
			$"{r.NodeCount} {r.EdgeCount} {r.GroupCount} {r.PointCount} {r.Width} {r.Height}",
			string.Join(' ', r.NodeX[..r.NodeCount]),
			string.Join(' ', r.NodeY[..r.NodeCount]),
			string.Join(' ', r.NodeWidth[..r.NodeCount]),
			string.Join(' ', r.NodeHeight[..r.NodeCount]),
			string.Join(' ', r.GroupFramed[..r.GroupCount]),
			string.Join(' ', r.GroupLeft[..r.GroupCount]),
			string.Join(' ', r.GroupTop[..r.GroupCount]),
			string.Join(' ', r.GroupWidth[..r.GroupCount]),
			string.Join(' ', r.GroupHeight[..r.GroupCount]),
			string.Join(' ', r.RouteStart[..r.EdgeCount]),
			string.Join(' ', r.RouteLength[..r.EdgeCount]),
			string.Join(' ', r.RouteOwner[..r.EdgeCount]),
			string.Join(' ', r.LabelPlaced[..labels]),
			string.Join(' ', r.LabelX[..labels]),
			string.Join(' ', r.LabelY[..labels]));
	}
}
