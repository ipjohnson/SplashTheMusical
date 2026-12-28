using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadCycles"/> and <see cref="DreadRanks"/> against the reference of Fixtures/DeathRattleDazzle/flat.txt: every call
/// mermaid 13's engine made to its flat layout on the corpus's flowcharts.
/// </summary>
public class DreadRanksTests
{
	[VerifyTest]
	public void EveryCallTurnsTheReferencesEdgesAndGivesItsRanks()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		foreach (var call in DreadFlatCalls.Read())
		{
			var level = call.Given;
			var step = DreadRanks.Step(level, scratch);
			DreadCycles.Run(level, scratch);
			DreadRanks.Run(level, scratch, step);
			for (var e = 0; e < level.EdgeCount; e++)
			{
				if (level.EdgeTurned[e] != call.Turned[e])
				{
					problems.Add($"{call.Name}: edge {e} turned {level.EdgeTurned[e]}, the reference {call.Turned[e]}");
					break;
				}
			}

			for (var i = 0; i < level.NodeCount; i++)
			{
				if (level.NodeRank[i] != call.Rank[i])
				{
					problems.Add($"{call.Name}: node {i} has rank {level.NodeRank[i]}, the reference {call.Rank[i]}");
					break;
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void AnEdgeBackToItsPathIsTurned()
	{
		var level = new DreadLevel(3, 3);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		Join(level, 2, 2, 0);

		DreadCycles.Run(level, new DreadScratch());

		VerifyEquivalent(level.EdgeTurned, new[] { false, false, true });
	}

	[VerifyTest]
	public void ALabelGivesEveryEdgeAMiddleRank()
	{
		var scratch = new DreadScratch();
		var level = new DreadLevel(3, 2);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		DreadRanks.Step(level, scratch).Should().Be(1);

		level.EdgeLabelWidth[1] = 40;
		var step = DreadRanks.Step(level, scratch);
		DreadCycles.Run(level, scratch);
		DreadRanks.Run(level, scratch, step);

		step.Should().Be(2);
		VerifyEquivalent(level.NodeRank, new[] { 0, 2, 4 });
	}

	[VerifyTest]
	public void TwoEdgesBetweenTheSameNodesGiveAMiddleRank()
	{
		var level = new DreadLevel(2, 2);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 0);

		DreadRanks.Step(level, new DreadScratch()).Should().Be(2);
	}

	[VerifyTest]
	public void ANodeMovesTowardTheSideWithMoreEdges()
	{
		// 0 -> 1 -> 2 -> 3, and 4 -> 3: the longest path leaves 4 in the first rank, three ranks from its one edge's end.
		var scratch = new DreadScratch();
		var level = new DreadLevel(5, 4);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		Join(level, 2, 2, 3);
		Join(level, 3, 4, 3);

		DreadCycles.Run(level, scratch);
		DreadRanks.Run(level, scratch, 1);

		level.NodeRank[4].Should().Be(2);
	}

	[VerifyTest]
	public void PortsStandBeforeTheFirstRankAndAfterTheLast()
	{
		var scratch = new DreadScratch();
		var level = new DreadLevel(4, 3);
		level.NodeKind[2] = DreadKind.StartPort;
		level.NodeKind[3] = DreadKind.EndPort;
		Join(level, 0, 0, 1);
		Join(level, 1, 2, 0);
		Join(level, 2, 0, 3);

		DreadCycles.Run(level, scratch);
		DreadRanks.Run(level, scratch, 1);

		VerifyEquivalent(level.NodeRank, new[] { 1, 2, 0, 3 });
	}

	private static void Join(DreadLevel level, int edge, int tail, int head)
	{
		level.EdgeTail[edge] = tail;
		level.EdgeHead[edge] = head;
	}
}
