using SplashTheMusical.Layout.Pele;

namespace SplashTheMusical.Tests.Layout.Pele;

/// <summary>
/// <see cref="PeleCycles"/> and <see cref="PeleRanks"/> against the reference of Fixtures/Pele/flat.txt: every call
/// mermaid 13's engine made to its flat layout on the corpus's flowcharts.
/// </summary>
public class PeleRanksTests
{
	[VerifyTest]
	public void EveryCallTurnsTheReferencesEdgesAndGivesItsRanks()
	{
		var scratch = new PeleScratch();
		var problems = new List<string>();
		foreach (var call in PeleFlatCalls.Read())
		{
			var level = call.Given;
			var step = PeleRanks.Step(level, scratch);
			PeleCycles.Run(level, scratch);
			PeleRanks.Run(level, scratch, step);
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
		var level = new PeleLevel(3, 3);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		Join(level, 2, 2, 0);

		PeleCycles.Run(level, new PeleScratch());

		VerifyEquivalent(level.EdgeTurned, new[] { false, false, true });
	}

	[VerifyTest]
	public void ALabelGivesEveryEdgeAMiddleRank()
	{
		var scratch = new PeleScratch();
		var level = new PeleLevel(3, 2);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		PeleRanks.Step(level, scratch).Should().Be(1);

		level.EdgeLabelWidth[1] = 40;
		var step = PeleRanks.Step(level, scratch);
		PeleCycles.Run(level, scratch);
		PeleRanks.Run(level, scratch, step);

		step.Should().Be(2);
		VerifyEquivalent(level.NodeRank, new[] { 0, 2, 4 });
	}

	[VerifyTest]
	public void TwoEdgesBetweenTheSameNodesGiveAMiddleRank()
	{
		var level = new PeleLevel(2, 2);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 0);

		PeleRanks.Step(level, new PeleScratch()).Should().Be(2);
	}

	[VerifyTest]
	public void ANodeMovesTowardTheSideWithMoreEdges()
	{
		// 0 -> 1 -> 2 -> 3, and 4 -> 3: the longest path leaves 4 in the first rank, three ranks from its one edge's end.
		var scratch = new PeleScratch();
		var level = new PeleLevel(5, 4);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		Join(level, 2, 2, 3);
		Join(level, 3, 4, 3);

		PeleCycles.Run(level, scratch);
		PeleRanks.Run(level, scratch, 1);

		level.NodeRank[4].Should().Be(2);
	}

	[VerifyTest]
	public void PortsStandBeforeTheFirstRankAndAfterTheLast()
	{
		var scratch = new PeleScratch();
		var level = new PeleLevel(4, 3);
		level.NodeKind[2] = PeleKind.StartPort;
		level.NodeKind[3] = PeleKind.EndPort;
		Join(level, 0, 0, 1);
		Join(level, 1, 2, 0);
		Join(level, 2, 0, 3);

		PeleCycles.Run(level, scratch);
		PeleRanks.Run(level, scratch, 1);

		VerifyEquivalent(level.NodeRank, new[] { 1, 2, 0, 3 });
	}

	private static void Join(PeleLevel level, int edge, int tail, int head)
	{
		level.EdgeTail[edge] = tail;
		level.EdgeHead[edge] = head;
	}
}
