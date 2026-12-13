using System.Diagnostics;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Tests.Layout;

public class DagreLimitTests
{
	const int Runs = 3;

	/// <summary>The multiple of the deadline a CI runner is held to.</summary>
	const int CiAllowance = 2;

	/// <summary>
	/// The time is measured on the wall clock, as the deadline is, so the test runs alone. The fastest of
	/// <see cref="Runs"/> layouts is held to the deadline, so load from outside the test run does not fail it. CI's
	/// Windows job, whose Debug build took 34.8 s here, leaves out the <c>Deadline</c> category.
	/// </summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void LaysOutFiveThousandNodesInsideTheDefaultDeadline()
	{
		var input = DagreGraphs.Flowchart(5_000);
		using var source = new CancellationTokenSource();
		var token = source.Token;
		var checks = 0;
		var check = new LayoutCheck(() =>
		{
			checks++;
			token.ThrowIfCancellationRequested();
		});

		var fastest = TimeSpan.MaxValue;
		LayoutGraph? g = null;
		for (var run = 0; run < Runs; run++)
		{
			var stopwatch = Stopwatch.StartNew();
			g = DagreGraphs.Layout(input, check);
			stopwatch.Stop();
			if (stopwatch.Elapsed < fastest)
			{
				fastest = stopwatch.Elapsed;
			}
		}

		var deadline = ResourceLimits.Default.RenderDeadline!.Value;
		if (Environment.GetEnvironmentVariable("CI") == "true")
		{
			deadline *= CiAllowance;
		}

		(fastest < deadline).Should().BeTrue();
		var placed = 0;
		foreach (var v in g!.Nodes())
		{
			var node = g.Node(v);
			if (double.IsFinite(node.X) && double.IsFinite(node.Y))
			{
				placed++;
			}
		}

		placed.Should().Be(5_000);
		checks.Should().BeGreaterThan(Runs * 100);
	}
}
