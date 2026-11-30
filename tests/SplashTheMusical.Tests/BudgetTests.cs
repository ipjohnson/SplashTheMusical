using AwesomeAssertions;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class BudgetTests
{
	private static readonly HashSet<string> Flowchart = new(StringComparer.Ordinal) { "flowchart" };

	private static readonly ResultRow[] Baseline =
	[
		new("AOT", "flowchart-small", "parse", 33, 1000, 2000),
		new("AOT", "flowchart-small", "render", 33, 5000, 8000),
		new("AOT", "pie-small", "parse", 40, 10, 10),
	];

	[Test]
	public void ExitsZeroWhenEveryParseRowIsWithinMermaidersNumbers()
	{
		var output = new StringWriter();
		var exit = Run([new("AOT", "flowchart-small", "parse", 33, 1000, 2000), new("AOT", "flowchart-small", "render", 33, 9000, 9000)], output);

		exit.Should().Be(0);
		output.ToString().Should().StartWith("1 rows within the budget");
	}

	[Test]
	public void ExitsNonZeroWhenAParseRowIsSlowerOrAllocatesMore()
	{
		var output = new StringWriter();
		var exit = Run([new("AOT", "flowchart-small", "parse", 33, 1000.5, 2001)], output);

		exit.Should().Be(1);
		output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries).Take(2).Should().Equal(
			"AOT flowchart-small parse: time 1000.5 ns is over Mermaider's 1000.0 ns",
			"AOT flowchart-small parse: allocation 2001 B is over Mermaider's 2000 B");
	}

	[Test]
	public void ExitsNonZeroWhenTheRunLacksAParseRowOfAMeasuredType()
	{
		var output = new StringWriter();
		Run([], output).Should().Be(1);
		output.ToString().Should().Contain("AOT flowchart-small parse: missing from");
	}

	[Test]
	public void PairedTimingJudgesARowThatTheFilesHaveOverMermaidersTime()
	{
		var output = new StringWriter();
		IReadOnlyList<ResultRow>? asked = null;
		var exit = Run([new("AOT", "flowchart-small", "parse", 33, 1500, 2000)], output, rows =>
		{
			asked = rows;
			return [new("AOT flowchart-small parse", 300, 950, 1000, 0.95)];
		});

		exit.Should().Be(0, output.ToString());
		asked!.Select(r => r.Key).Should().Equal("AOT flowchart-small parse");
		var lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
		lines.Take(2).Should().Equal(
			"Timing 1 rows against Mermaider's in alternating rounds.",
			"AOT flowchart-small parse: within Mermaider's time, 0.950 of it, the median of 300 rounds (950.0 ns to 1000.0 ns)");
		lines.Skip(2).Single().Should().StartWith("1 rows within the budget of ");
	}

	[Test]
	public void PairedTimingFailsARowThatTheFilesHaveWithinMermaidersTime()
	{
		var output = new StringWriter();
		var exit = Run([new("AOT", "flowchart-small", "parse", 33, 500, 2000)], output,
			_ => [new("AOT flowchart-small parse", 300, 1010, 1000, 1.01)]);

		exit.Should().Be(1);
		output.ToString().Should().Contain(
			"AOT flowchart-small parse: time is over Mermaider's, 1.010 of it, the median of 300 rounds (1010.0 ns to 1000.0 ns)");
	}

	[Test]
	public void PairedTimingPassesARowExactlyAtMermaidersTime()
	{
		var output = new StringWriter();
		Run([new("AOT", "flowchart-small", "parse", 33, 1000, 2000)], output,
			_ => [new("AOT flowchart-small parse", 300, 1000, 1000, 1.0)]).Should().Be(0, output.ToString());
	}

	[Test]
	public void FailsAnAllocationOverMermaidersWhateverThePairedTimingGives()
	{
		var output = new StringWriter();
		var exit = Run([new("AOT", "flowchart-small", "parse", 33, 900, 2001)], output,
			_ => [new("AOT flowchart-small parse", 300, 500, 1000, 0.5)]);

		exit.Should().Be(1);
		output.ToString().Should().StartWith("AOT flowchart-small parse: allocation 2001 B is over Mermaider's 2000 B");
	}

	[Test]
	public void FailsARowThePairedTimingLeavesOut()
	{
		var output = new StringWriter();
		Run([new("AOT", "flowchart-small", "parse", 33, 900, 2000)], output, _ => []).Should().Be(1);
		output.ToString().Should().Contain("AOT flowchart-small parse: the paired measurement gave no row");
	}

	[Test]
	public void ReadsTheLinesOfThePairedProgram()
	{
		PairedRuns.Parse("JIT", "state-medium/parse\t300\t1291\t1848.1\t1936.9\t0.95")
			.Should().Be(new PairedRow("JIT state-medium parse", 300, 1848.1, 1936.9, 0.95));
	}

	[Test]
	public void TheParameterListLimitsARunToTheParametersItNames()
	{
		BenchmarkSet.Measures(null, "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("", "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("state-medium/parse,flowchart-small/parse", "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("state-medium/parse,flowchart-small/parse", "flowchart-small/render").Should().BeFalse();
		BenchmarkSet.Measures("flowchart-small/parse", "flowchart-small").Should().BeFalse();
	}

	[Test]
	public void TheCommittedNumbersAreWithinTheMermaiderBaseline()
	{
		var output = new StringWriter();
		var exit = Budget.Run(
			Repository.Resolve("docs/benchmarks/mermaider-baseline.md"),
			Repository.Resolve("docs/benchmarks/stm.md"),
			StmBenchmarks.Measured,
			output);

		exit.Should().Be(0, output.ToString());
	}

	private static int Run(ResultRow[] stm, StringWriter output, Pair? pair = null)
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		var run = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], Baseline);
			ResultFile.Write(run, "Run", "", [], stm);
			return Budget.Run(baseline, run, Flowchart, output, pair);
		}
		finally
		{
			File.Delete(baseline);
			File.Delete(run);
		}
	}
}
