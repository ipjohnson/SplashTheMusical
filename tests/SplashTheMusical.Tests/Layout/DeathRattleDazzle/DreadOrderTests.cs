using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadItems"/> and <see cref="DreadOrder"/> against the reference of Fixtures/DeathRattleDazzle/flat.txt: the order of
/// every rank after mermaid 13's crossing reduction, for each call that records it.
/// </summary>
public class DreadOrderTests
{
	[VerifyTest]
	public void EveryCallGivesTheReferencesOrder()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		var compared = 0;
		foreach (var call in DreadFlatCalls.Read())
		{
			if (call.Order is null)
			{
				continue;
			}

			compared++;
			var g = Order(call.Given, Options(call), scratch);
			if (g.N != call.Order.Length)
			{
				problems.Add($"{call.Name}: {g.N} items, the reference {call.Order.Length}");
				continue;
			}

			for (var i = 0; i < g.N; i++)
			{
				if (g.Order[i] != call.Order[i])
				{
					problems.Add($"{call.Name}: place {i} holds item {g.Order[i]}, the reference {call.Order[i]}");
					break;
				}
			}
		}

		compared.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{problems.Count} calls differ:\n{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void ABendIsOrderedForTheNodesAsTheirKeysStandThem()
	{
		// 0, 1 and 2 above 3 and 4, and 5 below those. 0 is joined to 3 and 2 to 4, and 1 to 5 past their rank. The
		// keys stand 4 before 3, against the order the edges ask for. Left between the two, where that order has it,
		// the bend of the long edge would cross both short edges, and beside them it crosses one.
		var level = new DreadLevel(6, 3);
		for (var i = 0; i < 6; i++)
		{
			level.NodeWidth[i] = 10;
			level.NodeHeight[i] = 10;
		}

		Join(level, 0, 0, 3);
		Join(level, 1, 2, 4);
		Join(level, 2, 1, 5);
		level.EdgeMinLen[2] = 2;
		var keys = new double[] { 0, 1, 2, 1, 0, 0 };
		Array.Copy(keys, level.NodeKey, 6);

		DreadLayout.Run(level, new DreadOptions { KeepOrder = true, OrderOnly = true }, new DreadScratch());

		// The points of an edge laid out for its order alone are a rank and a place for each end and bend.
		var bend = level.Points[level.EdgePointStart[2] + 3];
		level.NodeX[4].Should().BeLessThan(level.NodeX[3]);
		(bend > level.NodeX[4] && bend < level.NodeX[3]).Should().BeFalse($"the bend at {bend} between {level.NodeX[4]} and {level.NodeX[3]}");
	}

	[VerifyTest]
	public void TheFirstOrderFollowsAWalkFromTheTop()
	{
		// 0 and 1 above 2 and 3, joined 0 to 3 and 1 to 2. The walk from 0 reaches 3 first, so 3 stands under 0.
		var level = new DreadLevel(4, 2);
		Join(level, 0, 0, 3);
		Join(level, 1, 1, 2);

		var g = Order(level, new DreadOptions(), new DreadScratch());

		g.Declared.Should().Be(0);
		VerifyEquivalent(g.Order[..4], new[] { 0, 1, 3, 2 });
	}

	[VerifyTest]
	public void AnEdgeOverThreeRanksGetsABendInEachRankItPasses()
	{
		var level = new DreadLevel(4, 4);
		Join(level, 0, 0, 1);
		Join(level, 1, 1, 2);
		Join(level, 2, 2, 3);
		Join(level, 3, 0, 3);

		var g = Order(level, new DreadOptions(), new DreadScratch());

		g.N.Should().Be(6);
		g.Segments.Should().Be(6);
		g.Kind[4].Should().Be(DreadKind.Bend);
		g.Rank[4].Should().Be(1);
		g.Rank[5].Should().Be(2);
	}

	[VerifyTest]
	public void CrossedCountsThePairsOutOfOrderEitherWay()
	{
		var few = new[] { 3, 1, 2, 0 };
		var many = new int[40];
		for (var i = 0; i < many.Length; i++)
		{
			many[i] = many.Length - 1 - i;
		}

		DreadOrder.Crossed(few, few.Length, 4, new int[16]).Should().Be(5);
		DreadOrder.Crossed(many, many.Length, 40, new int[128]).Should().Be(40 * 39 / 2);
	}

	internal static DreadOptions Options(DreadFlatCall call) => call.Options;

	internal static DreadGraph Order(DreadLevel level, DreadOptions options, DreadScratch scratch)
	{
		var step = DreadRanks.Step(level, scratch);
		DreadCycles.Run(level, scratch);
		DreadRanks.Run(level, scratch, step);
		DreadItems.Build(level, options, scratch, step);
		var g = scratch.Graph;
		if (g.Segments > 0 && g.MaxRank > 0)
		{
			scratch.Order.Run(level, g);
			DreadItems.SetPositions(g);
		}

		DreadItems.SortNeighbours(scratch, g);
		return g;
	}

	private static void Join(DreadLevel level, int edge, int tail, int head)
	{
		level.EdgeTail[edge] = tail;
		level.EdgeHead[edge] = head;
	}
}
