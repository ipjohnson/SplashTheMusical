using CsCheck;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadCycles"/> turns the edge declared last of each cycle, leaves a graph with no cycle as it is, and
/// leaves no cycle behind.
/// </summary>
public class DreadCyclesTests
{
	/// <summary>A cycle of 0, 1 and 2, with an edge out of it to 3: 0 to 1, 1 to 2, 2 to 0 and 2 to 3.</summary>
	private static readonly (int From, int To)[] Triangle = [(0, 1), (1, 2), (2, 0), (2, 3)];

	[VerifyTest]
	public void TheEdgeDeclaredLastOfACycleIsTurned()
	{
		var scratch = DreadLayersTests.Lay(Graph(4, Triangle), new DreadScratch());

		VerifyEquivalent(Turned(scratch, Triangle.Length), new[] { 2 });
		scratch.EdgeTail[2].Should().Be(0);
		scratch.EdgeHead[2].Should().Be(2);
	}

	[VerifyTest]
	public void TheDeclaredOrderOfTheEdgesAndNotTheirIndexPicksTheEdge()
	{
		var input = Graph(4, Triangle);
		int[] declared = [1, 2, 0, 3];
		declared.CopyTo(input.EdgeDeclared, 0);

		var scratch = DreadLayersTests.Lay(input, new DreadScratch());

		VerifyEquivalent(Turned(scratch, Triangle.Length), new[] { 1 });
	}

	[VerifyTest]
	public void AnEdgeTheAuthorDidNotDeclareComesAfterEveryDeclaredOne()
	{
		var input = Graph(4, Triangle);
		input.EdgeDeclared[0] = -1;

		var scratch = DreadLayersTests.Lay(input, new DreadScratch());

		VerifyEquivalent(Turned(scratch, Triangle.Length), new[] { 0 });
	}

	[VerifyTest]
	public void AnEdgeBetweenTwoCyclesIsNotTurned()
	{
		// Two cycles, 0 1 2 and 3 4, joined by 2 to 3 and declared before them both, and an edge back from 4 to 0 that
		// joins them into one.
		(int From, int To)[] edges = [(2, 3), (0, 1), (1, 2), (2, 0), (3, 4), (4, 3)];
		var scratch = DreadLayersTests.Lay(Graph(5, edges), new DreadScratch());

		VerifyEquivalent(Turned(scratch, edges.Length), new[] { 3, 5 });

		(int From, int To)[] joined = [.. edges, (4, 0)];
		var both = DreadLayersTests.Lay(Graph(5, joined), new DreadScratch());

		VerifyEquivalent(Turned(both, joined.Length), new[] { 3, 5, 6 });
	}

	[VerifyTest]
	public void NodesThatShareARankAreOneNodeOfACycle()
	{
		// 1 and 2 share a rank, so 0 to 1 and 2 to 0 make a cycle, which is turned at 2 to 0.
		(int From, int To)[] edges = [(0, 1), (2, 0), (2, 3)];
		var input = new DreadInput(4, edges.Length, 0, 1, 0);
		Fill(input, edges);
		input.SameRankFirst[0] = 1;
		input.SameRankSecond[0] = 2;
		input.Validate();

		var scratch = DreadLayersTests.Lay(input, new DreadScratch());

		VerifyEquivalent(Turned(scratch, edges.Length), new[] { 1 });
	}

	[VerifyTest]
	public void NoEdgeOfAGraphWithNoCycleIsTurnedInAnyDeclaredOrder()
	{
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 90], Gen.Int).Sample((nodes, count, seed) =>
		{
			var random = new Random(seed);
			var edges = new (int From, int To)[count];
			for (var e = 0; e < count; e++)
			{
				var a = random.Next(nodes);
				var b = random.Next(nodes);
				edges[e] = (Math.Min(a, b), Math.Max(a, b));
			}

			var input = Graph(nodes, edges);
			Shuffle(input, random);
			var scratch = DreadLayersTests.Lay(input, new DreadScratch());

			Turned(scratch, count).Should().BeEmpty();
		});
	}

	[VerifyTest]
	public void TheTurnedEdgesLeaveNoCycle()
	{
		Gen.Select(Gen.Int[1, 30], Gen.Int[0, 90], Gen.Int).Sample((nodes, count, seed) =>
		{
			var random = new Random(seed);
			var edges = new (int From, int To)[count];
			for (var e = 0; e < count; e++)
			{
				edges[e] = (random.Next(nodes), random.Next(nodes));
			}

			var input = Graph(nodes, edges);
			Shuffle(input, random);
			var scratch = DreadLayersTests.Lay(input, new DreadScratch());

			Acyclic(nodes, count, scratch).Should().BeTrue();
		});
	}

	private static DreadInput Graph(int nodes, (int From, int To)[] edges)
	{
		var input = new DreadInput(nodes, edges.Length, 0, 0, 0);
		Fill(input, edges);
		input.Validate();
		return input;
	}

	private static void Fill(DreadInput input, (int From, int To)[] edges)
	{
		Array.Fill(input.NodeWidth, 40);
		Array.Fill(input.NodeHeight, 30);
		for (var e = 0; e < edges.Length; e++)
		{
			input.EdgeSource[e] = edges[e].From;
			input.EdgeTarget[e] = edges[e].To;
		}
	}

	/// <summary>Gives the nodes and the edges of <paramref name="input"/> a random declared order, some of them none.</summary>
	private static void Shuffle(DreadInput input, Random random)
	{
		for (var v = 0; v < input.NodeCount; v++)
		{
			input.NodeDeclared[v] = random.Next(8) == 0 ? -1 : random.Next(input.NodeCount);
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			input.EdgeDeclared[e] = random.Next(8) == 0 ? -1 : random.Next(input.EdgeCount);
		}
	}

	private static List<int> Turned(DreadScratch scratch, int edges)
	{
		var turned = new List<int>();
		for (var e = 0; e < edges; e++)
		{
			if (scratch.EdgeTurned[e])
			{
				turned.Add(e);
			}
		}

		return turned;
	}

	/// <summary>Whether the edges from <see cref="DreadScratch.EdgeTail"/> to <see cref="DreadScratch.EdgeHead"/> that are not skipped make no cycle.</summary>
	private static bool Acyclic(int nodes, int edges, DreadScratch scratch)
	{
		var inDegree = new int[nodes];
		for (var e = 0; e < edges; e++)
		{
			if (!scratch.EdgeSkipped[e])
			{
				inDegree[scratch.EdgeHead[e]]++;
			}
		}

		var queue = new Queue<int>();
		for (var v = 0; v < nodes; v++)
		{
			if (inDegree[v] == 0)
			{
				queue.Enqueue(v);
			}
		}

		var done = 0;
		while (queue.Count > 0)
		{
			var v = queue.Dequeue();
			done++;
			for (var e = 0; e < edges; e++)
			{
				if (!scratch.EdgeSkipped[e] && scratch.EdgeTail[e] == v && --inDegree[scratch.EdgeHead[e]] == 0)
				{
					queue.Enqueue(scratch.EdgeHead[e]);
				}
			}
		}

		return done == nodes;
	}
}
