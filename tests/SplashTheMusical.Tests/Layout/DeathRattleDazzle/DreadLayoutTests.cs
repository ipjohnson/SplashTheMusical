using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadLayout"/> against the reference of Fixtures/DeathRattleDazzle/flat.txt: where mermaid 13's flat layout put every
/// node, label and route point, for every call it made on the corpus's flowcharts, with right-angle routes and with curves.
/// </summary>
public class DreadLayoutTests
{
	[VerifyTest]
	public void EveryCallGivesTheReferencesDrawing()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		var points = 0;
		foreach (var call in DreadFlatCalls.Read())
		{
			var level = call.Given;
			DreadLayout.Run(level, call.Options, scratch);
			points += level.EdgePointStart[level.EdgeCount];
			var problem = Difference(level, call);
			if (problem is not null)
			{
				problems.Add($"{call.Name}: {problem}");
			}
		}

		points.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{problems.Count} calls differ:\n{string.Join('\n', problems.Take(25))}");
	}

	[VerifyTest]
	public void AMovedPointIsADifference()
	{
		var scratch = new DreadScratch();
		foreach (var call in DreadFlatCalls.Read())
		{
			var level = call.Given;
			if (level.EdgeCount == 0 || call.Options.OrderOnly)
			{
				continue;
			}

			DreadLayout.Run(level, call.Options, scratch);
			Difference(level, call).Should().BeNull();
			level.Points[level.EdgePointStart[0]] += 0.5;
			NotNull(Difference(level, call));
			return;
		}

		Fail("The reference holds no call with an edge.");
	}

	[VerifyTest]
	public void ALevelKeepsThePlainLayoutWhenCentringLeavesFewerStraightEdges()
	{
		// The root's first child has four children and its third has two, so the middle of the root's children is not
		// over its second child, and centring would bend the one straight edge.
		(int Tail, int Head)[] edges = [(0, 1), (0, 2), (0, 3), (1, 4), (1, 5), (1, 6), (1, 7), (3, 8), (3, 9)];
		var plain = Tree(10, edges);
		var centred = Tree(10, edges);
		var scratch = new DreadScratch();

		DreadLayout.Run(plain, new DreadOptions(), scratch);
		DreadLayout.Run(centred, new DreadOptions { Centre = true }, scratch);

		DreadLayout.Straight(plain).Should().Be(1);
		plain.NodeX[0].Should().Be(plain.NodeX[2]);
		VerifyEquivalent(centred.NodeX, plain.NodeX);
		VerifyEquivalent(centred.Points[..centred.EdgePointStart[9]], plain.Points[..plain.EdgePointStart[9]]);
	}

	[VerifyTest]
	public void ALevelKeepsTheCentredLayoutWhenItHasAsManyStraightEdgesInNoMoreRoom()
	{
		// The root's last child is three times as wide as the others, so the root stands between its two middle
		// children, which is not the middle of all four. No edge of the root is straight either way.
		(int Tail, int Head)[] edges = [(0, 1), (0, 2), (0, 3), (0, 4)];
		var plain = Tree(5, edges);
		var centred = Tree(5, edges);
		plain.NodeWidth[4] = 300;
		centred.NodeWidth[4] = 300;
		var scratch = new DreadScratch();

		DreadLayout.Run(plain, new DreadOptions(), scratch);
		DreadLayout.Run(centred, new DreadOptions { Centre = true }, scratch);

		DreadLayout.Straight(centred).Should().Be(DreadLayout.Straight(plain));
		(centred.Width * centred.Height).Should().BeLessThanOrEqualTo(plain.Width * plain.Height);
		plain.NodeX[0].Should().NotBe((plain.NodeX[1] + plain.NodeX[4]) / 2);
		centred.NodeX[0].Should().Be((centred.NodeX[1] + centred.NodeX[4]) / 2);
	}

	// A level of nodes 100 by 40 with the given edges.
	private static DreadLevel Tree(int nodes, (int Tail, int Head)[] edges)
	{
		var level = new DreadLevel(nodes, edges.Length);
		for (var i = 0; i < nodes; i++)
		{
			level.NodeWidth[i] = 100;
			level.NodeHeight[i] = 40;
		}

		for (var e = 0; e < edges.Length; e++)
		{
			level.EdgeTail[e] = edges[e].Tail;
			level.EdgeHead[e] = edges[e].Head;
		}

		return level;
	}

	private static string? Difference(DreadLevel level, DreadFlatCall call)
	{
		if (level.Width != call.Width || level.Height != call.Height)
		{
			return $"size {level.Width:R} by {level.Height:R}, the reference {call.Width:R} by {call.Height:R}";
		}

		for (var i = 0; i < level.NodeCount; i++)
		{
			if (level.NodeX[i] != call.NodeX[i] || level.NodeY[i] != call.NodeY[i])
			{
				return $"node {i} at {level.NodeX[i]:R}, {level.NodeY[i]:R}, the reference {call.NodeX[i]:R}, {call.NodeY[i]:R}";
			}
		}

		for (var e = 0; e < level.EdgeCount; e++)
		{
			var start = level.EdgePointStart[e];
			var count = level.EdgePointStart[e + 1] - start;
			if (count != call.Points[e].Length)
			{
				return $"edge {e} has {count / 2} points, the reference {call.Points[e].Length / 2}";
			}

			for (var k = 0; k < count; k++)
			{
				if (level.Points[start + k] != call.Points[e][k])
				{
					return $"edge {e} point {k / 2} is {level.Points[start + k]:R}, the reference {call.Points[e][k]:R}";
				}
			}

			if (level.EdgeLabelX[e] != call.LabelX[e] || level.EdgeLabelY[e] != call.LabelY[e])
			{
				return $"edge {e} label at {level.EdgeLabelX[e]:R}, {level.EdgeLabelY[e]:R}, the reference {call.LabelX[e]:R}, {call.LabelY[e]:R}";
			}
		}

		return null;
	}
}
