using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadEnds"/> and <see cref="DreadLines"/> against the reference of Fixtures/DeathRattleDazzle/flat.txt: the place of
/// every item and the offset of every segment's ends once mermaid 13 has settled the ends, snapped the edges that are
/// nearly straight and brought the ports into line.
/// </summary>
public class DreadEndsTests
{
	[VerifyTest]
	public void EveryCallGivesTheReferencesSettledPlacesAndOffsets()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		var compared = 0;
		foreach (var call in DreadFlatCalls.Read())
		{
			if (call.Settled is null || call.FromOffset is null || call.ToOffset is null)
			{
				continue;
			}

			compared++;
			var options = DreadOrderTests.Options(call);
			var g = DreadOrderTests.Order(call.Given, options, scratch);
			var xs = Settle(call.Given, g, options, scratch);
			var problem = First(xs, call.Settled, g.N, "item") ?? First(g.FromOffset, call.FromOffset, g.Segments, "upper end of segment") ?? First(g.ToOffset, call.ToOffset, g.Segments, "lower end of segment");
			if (problem is not null)
			{
				problems.Add($"{call.Name}: {problem}");
			}
		}

		compared.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{problems.Count} calls differ:\n{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void AChildUnderItsParentsSideIsMetByAStraightEdge()
	{
		// A wide parent with three children. The first and the last lie under its side but off its middle.
		var level = new DreadLevel(4, 3);
		level.NodeWidth[0] = 400;
		level.NodeSpan[0] = 376;
		for (var i = 0; i < 4; i++)
		{
			level.NodeHeight[i] = 40;
			if (i > 0)
			{
				level.NodeWidth[i] = 80;
				level.NodeSpan[i] = 56;
				level.EdgeTail[i - 1] = 0;
				level.EdgeHead[i - 1] = i;
			}
		}

		var scratch = new DreadScratch();
		var options = new DreadOptions();
		var g = DreadOrderTests.Order(level, options, scratch);
		var xs = Settle(level, g, options, scratch);

		for (var e = 0; e < 3; e++)
		{
			(xs[g.From[e]] + g.FromOffset[e]).Should().Be(xs[g.To[e]] + g.ToOffset[e]);
		}
	}

	internal static double[] Settle(DreadLevel level, DreadGraph g, DreadOptions options, DreadScratch scratch)
	{
		if (g.HasEnds)
		{
			scratch.Ends.Spread(level, g, options.Metrics);
		}

		var xs = scratch.Places.Run(g, options);
		scratch.Lines.PullToHeld(g, options, xs);
		scratch.Lines.EmptyRanks(g);
		if (g.HasEnds)
		{
			scratch.Ends.CountFree(g);
			scratch.Lines.AlignLabels(level, g, scratch.Ends, options, xs);
			scratch.Ends.Settle(level, g, scratch.Lines, options.Metrics, xs);
			scratch.Lines.Snap(g, options, xs);
			DreadEnds.WriteBack(level, g);
		}

		scratch.Lines.AlignPorts(g, xs);
		return xs;
	}

	private static string? First(double[] actual, double[] expected, int count, string what)
	{
		if (expected.Length != count)
		{
			return $"{count} {what}s, the reference {expected.Length}";
		}

		for (var i = 0; i < count; i++)
		{
			if (actual[i] != expected[i])
			{
				return $"{what} {i} is at {actual[i]:R}, the reference {expected[i]:R}";
			}
		}

		return null;
	}
}
