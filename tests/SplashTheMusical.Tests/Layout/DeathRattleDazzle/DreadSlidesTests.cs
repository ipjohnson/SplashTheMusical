using CsCheck;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadSlides"/>: a slide keeps a trace's ends and makes it shorter or takes a bend out of it, a joined
/// edge's trace stays as it is, the limits stop the rules, and a route that slides is written in place. That the rules
/// give the research code's drawings is held by <see cref="DreadFixtureTests"/>.
/// </summary>
public class DreadSlidesTests
{
	[VerifyTest]
	public void ASlideKeepsATracesEndsAndShortensItOrTakesABendOut()
	{
		var problems = new List<string>();
		var moves = 0;
		foreach (var (name, input) in Graphs(0))
		{
			var off = Clone(DreadLayered.Run(input, new DreadScratch(), new DreadOptions { Slides = false }));
			var scratch = new DreadScratch();
			var on = DreadLayered.Run(input, scratch, new DreadOptions());
			moves += scratch.SlideMoves;
			Compare(name, input, off, on, problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		moves.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void RandomGraphsKeepTheirEndsAndShortenWithTheSlideRules() =>
		Gen.Select(Gen.Int[2, 30], Gen.Int[0, 3], Gen.Int[0, 2], Gen.Int).Sample((nodes, direction, compaction, seed) =>
		{
			var input = DreadLayeredTests.RandomGraph(nodes, direction, compaction / 2.0, seed);
			var off = Clone(DreadLayered.Run(input, new DreadScratch(), new DreadOptions { Slides = false }));
			var on = DreadLayered.Run(input, new DreadScratch(), new DreadOptions());
			var problems = new List<string>();

			Compare($"seed {seed}", input, off, on, problems);
			var gate = DreadGate.Measure(input, on);

			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			gate.TracesThroughNodes.Should().Be(0, $"{gate}");
			gate.SlantedSegments.Should().Be(0, $"{gate}");
		});

	[VerifyTest]
	public void ATraceOfAJoinedEdgeStaysAsItIs()
	{
		var problems = new List<string>();
		var joined = 0;
		foreach (var (name, input) in Graphs(1))
		{
			var off = Clone(DreadLayered.Run(input, new DreadScratch(), new DreadOptions { Slides = false }));
			var scratch = new DreadScratch();
			var on = DreadLayered.Run(input, scratch, new DreadOptions());
			for (var e = 0; e < input.EdgeCount; e++)
			{
				if (!scratch.EdgeJoined[e])
				{
					continue;
				}

				joined++;
				if (!Same(off, on, e))
				{
					problems.Add($"{name}: the trace of joined edge {e} moved");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		joined.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ATryLimitOfZeroDrawsWhatTheRulesOffDraw()
	{
		var input = Moved();
		var scratch = new DreadScratch();

		var limited = DreadLayeredTests.Whole(input, DreadLayered.Run(input, scratch, new DreadOptions { TryLimit = 0 }));
		var off = DreadLayeredTests.Whole(input, DreadLayered.Run(input, new DreadScratch(), new DreadOptions { Slides = false }));

		scratch.SlideTries.Should().Be(0);
		scratch.SlideMoves.Should().Be(0);
		LineAssert.Equal(limited.Split('\n'), off.Split('\n'));
	}

	[VerifyTest]
	public void AWorkLimitStopsTheRulesEarly()
	{
		var input = Moved();
		var full = new DreadScratch();
		var limited = new DreadScratch();

		DreadLayered.Run(input, full, new DreadOptions());
		DreadLayered.Run(input, limited, new DreadOptions { WorkLimit = 1 });

		limited.SlideWork.Should().BeGreaterThan(0);
		limited.SlideTries.Should().BeLessThan(full.SlideTries);
	}

	[VerifyTest]
	public void ACrowdedGraphTakesTheCrowdedWorkAndTheWorkLimitWhenThatIsZero()
	{
		var input = Moved();
		var crowded = new DreadScratch();
		var fallback = new DreadScratch();
		var full = new DreadScratch();

		var a = DreadLayeredTests.Whole(input, DreadLayered.Run(input, crowded, new DreadOptions { CrowdedItems = 0, CrowdedSlideWork = 1 }));
		var b = DreadLayeredTests.Whole(input, DreadLayered.Run(input, fallback, new DreadOptions { CrowdedItems = 0, CrowdedSlideWork = 0, WorkLimit = 1 }));
		DreadLayered.Run(input, full, new DreadOptions { CrowdedItems = 0, CrowdedSlideWork = 0 });

		LineAssert.Equal(a.Split('\n'), b.Split('\n'));
		crowded.SlideTries.Should().Be(fallback.SlideTries);
		crowded.SlideTries.Should().BeLessThan(full.SlideTries);
	}

	[VerifyTest]
	public void ANegativeLimitOfTheSlideRulesIsRefused()
	{
		var input = Moved();

		Throws<ArgumentException>(() => DreadLayered.Run(input, new DreadScratch(), new DreadOptions { TryLimit = -1 }));
		Throws<ArgumentException>(() => DreadLayered.Run(input, new DreadScratch(), new DreadOptions { WorkLimit = -1 }));
	}

	[VerifyTest]
	public void ARouteIsReplacedInPlaceAndOnlyByOneThatFits()
	{
		var result = new DreadResult();
		result.Reset(2, 2, 0);
		result.AddPoint(0, 0, 0);
		result.AddPoint(0, 0, 10);
		result.AddPoint(0, 10, 10);
		result.AddPoint(1, 5, 5);
		result.AddPoint(1, 5, 50);

		result.ReplaceRoute(0, [1, 2, 3, 4], 2);

		result.RouteLength[0].Should().Be(2);
		result.PointX(0, 1).Should().Be(3);
		result.PointY(0, 1).Should().Be(4);
		result.PointY(1, 1).Should().Be(50);
		Throws<ArgumentException>(() => result.ReplaceRoute(1, [1, 2, 3, 4, 5, 6], 3));
		Throws<ArgumentException>(() => result.ReplaceRoute(2, [1, 2], 1));
	}

	/// <summary>The graphs of the fixture that the layered path draws, at <paramref name="compaction"/>.</summary>
	private static IEnumerable<(string Name, DreadInput Input)> Graphs(double compaction)
	{
		var scratch = new DreadScratch();
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt");
		foreach (var spec in DreadFixtureTests.Graphs(File.ReadAllText(path)))
		{
			var (input, _) = DreadOrderTests.Parse(spec);
			if (scratch.Forest.Classify(input) != DreadForestKind.Rooted)
			{
				input.Compaction = compaction;
				yield return (spec[6..spec.IndexOf(" |", StringComparison.Ordinal)], input);
			}
		}
	}

	/// <summary>The graph of the fixture whose slide rules try the most traces, among those that keep a slide.</summary>
	private static DreadInput Moved()
	{
		DreadInput? most = null;
		var tries = 0L;
		foreach (var (_, input) in Graphs(0))
		{
			var scratch = new DreadScratch();
			DreadLayered.Run(input, scratch, new DreadOptions());
			if (scratch.SlideMoves > 0 && scratch.SlideWork > 0 && scratch.SlideTries > tries)
			{
				most = input;
				tries = scratch.SlideTries;
			}
		}

		return most ?? throw new InvalidOperationException("No graph of the fixture keeps a slide.");
	}

	/// <summary>
	/// Adds a problem for each route of <paramref name="on"/> that left its ends, gained a point, or kept its points and
	/// grew, against the same route of <paramref name="off"/>, and for each node that moved.
	/// </summary>
	private static void Compare(string name, DreadInput input, DreadResult off, DreadResult on, List<string> problems)
	{
		for (var v = 0; v < input.NodeCount; v++)
		{
			if (off.NodeX[v] != on.NodeX[v] || off.NodeY[v] != on.NodeY[v])
			{
				problems.Add($"{name}: node {v} moved");
			}
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			var before = off.RouteLength[e];
			var after = on.RouteLength[e];
			if (before == 0)
			{
				if (after != 0)
				{
					problems.Add($"{name}: edge {e} gained a route");
				}

				continue;
			}

			if (off.PointX(e, 0) != on.PointX(e, 0) || off.PointY(e, 0) != on.PointY(e, 0)
				|| off.PointX(e, before - 1) != on.PointX(e, after - 1) || off.PointY(e, before - 1) != on.PointY(e, after - 1))
			{
				problems.Add($"{name}: the trace of edge {e} left its ends");
			}

			if (after > before || (after == before && Length(on, e) > Length(off, e)))
			{
				problems.Add($"{name}: the trace of edge {e} went from {before} points of length {Length(off, e)} to {after} of {Length(on, e)}");
			}
		}
	}

	private static double Length(DreadResult result, int e)
	{
		var sum = 0.0;
		for (var i = 0; i + 1 < result.RouteLength[e]; i++)
		{
			sum += Math.Abs(result.PointX(e, i) - result.PointX(e, i + 1)) + Math.Abs(result.PointY(e, i) - result.PointY(e, i + 1));
		}

		return sum;
	}

	private static bool Same(DreadResult a, DreadResult b, int e)
	{
		if (a.RouteLength[e] != b.RouteLength[e])
		{
			return false;
		}

		for (var i = 0; i < a.RouteLength[e]; i++)
		{
			if (a.PointX(e, i) != b.PointX(e, i) || a.PointY(e, i) != b.PointY(e, i))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>A copy of the nodes and routes of <paramref name="result"/>, which outlives the scratch's next layout.</summary>
	private static DreadResult Clone(DreadResult result)
	{
		var copy = new DreadResult();
		copy.Reset(result.NodeCount, result.EdgeCount, result.GroupCount);
		for (var v = 0; v < result.NodeCount; v++)
		{
			copy.NodeX[v] = result.NodeX[v];
			copy.NodeY[v] = result.NodeY[v];
		}

		for (var e = 0; e < result.EdgeCount; e++)
		{
			for (var i = 0; i < result.RouteLength[e]; i++)
			{
				copy.AddPoint(e, result.PointX(e, i), result.PointY(e, i));
			}
		}

		return copy;
	}
}
