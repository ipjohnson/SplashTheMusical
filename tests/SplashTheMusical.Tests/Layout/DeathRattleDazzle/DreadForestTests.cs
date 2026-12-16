using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadForest.Classify"/>: each kind of the research code's <c>Forest.Classify</c>, in its order of tests,
/// the trees of a rooted forest, and a forest used for a larger graph before.
/// </summary>
public class DreadForestTests
{
	[VerifyTest]
	public void AnOutwardTreeHasItsParentsChildrenAndRoot()
	{
		var forest = new DreadForest();

		var kind = forest.Classify(Edges(4, (0, 1), (0, 2), (2, 3)));

		kind.Should().Be(DreadForestKind.Rooted);
		VerifyEquivalent(forest.Parent[..4], new[] { -1, 0, 0, 2 });
		VerifyEquivalent(forest.ParentEdge[..4], new[] { -1, 0, 1, 2 });
		VerifyEquivalent(forest.ChildStart[..5], new[] { 0, 2, 2, 3, 3 });
		VerifyEquivalent(forest.Children[..3], new[] { 1, 2, 3 });
		forest.RootCount.Should().Be(1);
		forest.Roots[0].Should().Be(0);
		VerifyEquivalent(forest.Inward[..4], new[] { false, false, false, false });
	}

	[VerifyTest]
	public void AnInwardTreeHasTheTargetsAsParents()
	{
		var forest = new DreadForest();

		var kind = forest.Classify(Edges(4, (1, 0), (2, 0), (3, 1)));

		kind.Should().Be(DreadForestKind.Rooted);
		VerifyEquivalent(forest.Parent[..4], new[] { -1, 0, 0, 1 });
		VerifyEquivalent(forest.ParentEdge[..4], new[] { -1, 0, 1, 2 });
		VerifyEquivalent(forest.Inward[..4], new[] { true, true, true, true });
	}

	[VerifyTest]
	public void APathRunsOutwardAndEachComponentHasItsOwnWay()
	{
		var forest = new DreadForest();

		var kind = forest.Classify(Edges(6, (0, 1), (1, 2), (4, 3), (5, 3)));

		kind.Should().Be(DreadForestKind.Rooted);
		VerifyEquivalent(forest.Inward[..6], new[] { false, false, false, true, true, true });
		forest.RootCount.Should().Be(2);
		VerifyEquivalent(forest.Roots[..2], new[] { 0, 3 });
	}

	[VerifyTest]
	public void NodesWithoutEdgesAreRoots()
	{
		var forest = new DreadForest();

		var kind = forest.Classify(Edges(3));

		kind.Should().Be(DreadForestKind.Rooted);
		forest.RootCount.Should().Be(3);
		VerifyEquivalent(forest.Roots[..3], new[] { 0, 1, 2 });
	}

	[VerifyTest]
	public void AGroupComesBeforeEveryOtherTest()
	{
		var input = new DreadInput(2, 1, 1, 0, 0);
		input.EdgeSource[0] = 0;
		input.EdgeTarget[0] = 0;

		new DreadForest().Classify(input).Should().Be(DreadForestKind.HasGroups);
	}

	[VerifyTest]
	public void APairThatSharesARankIsNotATree()
	{
		var input = new DreadInput(2, 1, 0, 1, 0);
		input.EdgeSource[0] = 0;
		input.EdgeTarget[0] = 1;
		input.SameRankFirst[0] = 0;
		input.SameRankSecond[0] = 1;

		new DreadForest().Classify(input).Should().Be(DreadForestKind.SameRank);
	}

	[VerifyTest]
	[Row((int)DreadForestKind.SelfLoop, new[] { 0, 1, 1, 1, 1, 0 })]
	[Row((int)DreadForestKind.ParallelEdges, new[] { 0, 1, 1, 0, 1, 1 })]
	[Row((int)DreadForestKind.ParallelEdges, new[] { 0, 1, 2, 3, 0, 1 })]
	[Row((int)DreadForestKind.Cycle, new[] { 0, 1, 1, 2, 2, 0 })]
	[Row((int)DreadForestKind.SelfLoop, new[] { 0, 1, 1, 2, 2, 0, 3, 3 })]
	[Row((int)DreadForestKind.Mixed, new[] { 0, 1, 2, 1, 1, 3, 1, 4 })]
	[Row((int)DreadForestKind.Rooted, new[] { 0, 1, 2, 1, 1, 3 })]
	public void TheFirstFaultInTheResearchCodesOrderNamesTheKind(int expected, int[] ends)
	{
		var pairs = new (int, int)[ends.Length / 2];
		for (var e = 0; e < pairs.Length; e++)
		{
			pairs[e] = (ends[2 * e], ends[2 * e + 1]);
		}

		new DreadForest().Classify(Edges(5, pairs)).Should().Be((DreadForestKind)expected);
	}

	[VerifyTest]
	public void AForestUsedForALargerGraphClassifiesASmallerOneAsANewOneDoes()
	{
		var used = new DreadForest();
		used.Classify(Edges(8, (0, 1), (0, 2), (2, 3), (3, 4), (5, 6), (7, 6))).Should().Be(DreadForestKind.Rooted);
		var input = Edges(4, (2, 1), (3, 1), (0, 3));

		var fromUsed = used.Classify(input);
		var fromNew = new DreadForest();
		var kind = fromNew.Classify(input);

		fromUsed.Should().Be(kind);
		VerifyEquivalent(used.Parent[..4], fromNew.Parent[..4]);
		VerifyEquivalent(used.ParentEdge[..4], fromNew.ParentEdge[..4]);
		VerifyEquivalent(used.ChildStart[..5], fromNew.ChildStart[..5]);
		VerifyEquivalent(used.Children[..3], fromNew.Children[..3]);
		used.RootCount.Should().Be(fromNew.RootCount);
		VerifyEquivalent(used.Roots[..fromNew.RootCount], fromNew.Roots[..fromNew.RootCount]);
		VerifyEquivalent(used.Inward[..4], fromNew.Inward[..4]);
	}

	/// <summary>A graph of <paramref name="nodes"/> nodes of 40 by 20 and the edges, which validates.</summary>
	internal static DreadInput Edges(int nodes, params (int From, int To)[] edges)
	{
		var input = new DreadInput(nodes, edges.Length, 0, 0, 0);
		for (var v = 0; v < nodes; v++)
		{
			input.NodeWidth[v] = 40;
			input.NodeHeight[v] = 20;
		}

		for (var e = 0; e < edges.Length; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
		}

		input.Validate();
		return input;
	}
}
