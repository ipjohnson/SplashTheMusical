using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadLayout"/>: a rooted forest without groups takes the tree path and every other graph the layered path
/// with the slide rules, a graph the research code does not take is drawn by the layered path, a nested group gets a frame
/// of its own, and a used scratch gives a new one's bits.
/// </summary>
public class DreadLayoutTests
{
	[VerifyTest]
	public void ARootedForestWithoutGroupsTakesTheTreePath()
	{
		var input = Forest();

		var scratch = new DreadScratch();

		var drawn = DreadLayeredTests.Whole(input, DreadLayout.Run(input, scratch, new DreadOptions()));
		var tree = DreadLayeredTests.Whole(input, DreadTree.Run(input, new DreadScratch()));

		LineAssert.Equal(drawn.Split('\n'), tree.Split('\n'));
		scratch.RankCount.Should().Be(0);
	}

	[VerifyTest]
	public void AForestInAGroupTakesTheLayeredPath()
	{
		var plain = Forest();
		var input = new DreadInput(plain.NodeCount, plain.EdgeCount, 1, 0, 0);
		Copy(plain, input);
		input.NodeGroup[2] = 0;
		input.NodeGroup[3] = 0;

		AssertLayered(input);
	}

	[VerifyTest]
	public void ACycleTakesTheLayeredPath()
	{
		var input = DreadTreeTests.Graph(DreadDirection.LeftToRight, [(60, 30, 0), (60, 30, 1), (60, 30, 2)], [(0, 1, 0, 0), (1, 2, 30, 14), (2, 0, 0, 0)]);

		AssertLayered(input);
	}

	[VerifyTest]
	public void ASelfLoopTakesTheLayeredPathAndGetsARoute()
	{
		var input = DreadTreeTests.Graph(DreadDirection.TopToBottom, [(60, 30, 0), (60, 30, 1)], [(0, 1, 0, 0), (1, 1, 0, 0)]);

		var result = AssertLayered(input);

		result.RouteLength[0].Should().BeGreaterThan(0);
		result.RouteLength[1].Should().Be(4);
	}

	[VerifyTest]
	public void AnEdgeThatEndsOnAGroupTakesTheLayeredPathAndGetsARoute()
	{
		var input = new DreadInput(3, 2, 1, 0, 0);
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		input.NodeGroup[2] = 0;
		input.EdgeSource[0] = 0;
		input.EdgeTarget[0] = 1;
		input.EdgeSource[1] = 1;
		input.EdgeTargetGroup[1] = 0;

		var result = AssertLayered(input);

		result.RouteLength[0].Should().BeGreaterThan(0);
		result.RouteLength[1].Should().BeGreaterThanOrEqualTo(2);
	}

	[VerifyTest]
	public void ANestedGroupHasAFrameInsideItsParents()
	{
		var input = new DreadInput(3, 2, 2, 0, 0);
		for (var v = 0; v < 3; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		input.GroupParent[1] = 0;
		input.GroupPadding[0] = 8;
		input.NodeGroup[1] = 0;
		input.NodeGroup[2] = 1;
		input.EdgeSource[0] = 0;
		input.EdgeTarget[0] = 1;
		input.EdgeSource[1] = 1;
		input.EdgeTarget[1] = 2;

		var result = AssertLayered(input);

		result.GroupFramed[0].Should().BeTrue();
		result.GroupFramed[1].Should().BeTrue();
		result.GroupLeft[1].Should().BeGreaterThan(result.GroupLeft[0]);
		result.GroupTop[1].Should().BeGreaterThan(result.GroupTop[0]);
		(result.GroupLeft[1] + result.GroupWidth[1]).Should().BeLessThan(result.GroupLeft[0] + result.GroupWidth[0]);
		(result.GroupTop[1] + result.GroupHeight[1]).Should().BeLessThan(result.GroupTop[0] + result.GroupHeight[0]);
	}

	[VerifyTest]
	public void AUsedScratchGivesWhatANewOneGives()
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt");
		var used = new DreadScratch();
		var problems = new List<string>();
		var specs = DreadFixtureTests.Graphs(File.ReadAllText(path));

		// Each graph follows another of the fixture on the used scratch, so a tree follows a layered graph and the reverse.
		for (var i = 0; i < specs.Count; i++)
		{
			var (previous, _) = DreadOrderTests.Parse(specs[(i + specs.Count / 2) % specs.Count]);
			previous.Compaction = 1;
			DreadLayout.Run(previous, used, new DreadOptions());
			var (input, _) = DreadOrderTests.Parse(specs[i]);

			var fromUsed = DreadFixtureTests.Hash(DreadLayout.Run(input, used, new DreadOptions()));
			var fromNew = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));

			if (fromUsed != fromNew)
			{
				problems.Add(specs[i][..specs[i].IndexOf('\n', StringComparison.Ordinal)]);
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AGraphOrOptionsTheEngineRefusesAreRefused()
	{
		var input = Forest();
		input.NodeHeight[0] = -1;

		Throws<ArgumentException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));
		Throws<ArgumentException>(() => DreadLayout.Run(Forest(), new DreadScratch(), new DreadOptions { TryLimit = -2 }));
	}

	/// <summary>Asserts that <see cref="DreadLayout"/> draws <paramref name="input"/> as the layered path does, and gives the drawing.</summary>
	private static DreadResult AssertLayered(DreadInput input)
	{
		var scratch = new DreadScratch();
		var drawn = DreadLayout.Run(input, scratch, new DreadOptions());
		var layered = DreadLayeredTests.Whole(input, DreadLayered.Run(input, new DreadScratch(), new DreadOptions()));

		LineAssert.Equal(DreadLayeredTests.Whole(input, drawn).Split('\n'), layered.Split('\n'));
		scratch.RankCount.Should().BeGreaterThan(0);
		return drawn;
	}

	/// <summary>A root with two children, one of which has a child, and a labelled edge.</summary>
	private static DreadInput Forest() =>
		DreadTreeTests.Graph(
			DreadDirection.TopToBottom,
			[(120, 40, 0), (60, 30, 10), (80, 30, 5), (60, 30, 30)],
			[(0, 1, 0, 0), (0, 2, 40, 20), (2, 3, 0, 0)]);

	private static void Copy(DreadInput from, DreadInput to)
	{
		to.Direction = from.Direction;
		for (var v = 0; v < from.NodeCount; v++)
		{
			to.NodeWidth[v] = from.NodeWidth[v];
			to.NodeHeight[v] = from.NodeHeight[v];
			to.NodeDeclared[v] = from.NodeDeclared[v];
		}

		for (var e = 0; e < from.EdgeCount; e++)
		{
			to.EdgeSource[e] = from.EdgeSource[e];
			to.EdgeTarget[e] = from.EdgeTarget[e];
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				to.LabelShown[label] = from.LabelShown[label];
				to.LabelWidth[label] = from.LabelWidth[label];
				to.LabelHeight[label] = from.LabelHeight[label];
			}
		}
	}
}
