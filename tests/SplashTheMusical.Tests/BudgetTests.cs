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
		new("AOT", "pie-small", "render", 40, 10, 10),
	];

	private const string RenderKey = "AOT flowchart-small render";

	/// <summary>STM's rows within the budget: parse, render and the attribute output.</summary>
	private static ResultRow[] Within(double renderNanoseconds = 4000, long renderBytes = 7000, double attributesNanoseconds = 8000, long attributesBytes = 6000) =>
	[
		new("AOT", "flowchart-small", "parse", 33, 900, 2000),
		new("AOT", "flowchart-small", "render", 33, renderNanoseconds, renderBytes),
		new("AOT", "flowchart-small", "render-attributes", 33, attributesNanoseconds, attributesBytes),
	];

	[Test]
	public void ExitsZeroWhenEveryRowIsWithinItsBudget()
	{
		var (exit, lines) = Run(Within());

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines[^1].Should().StartWith("3 rows within the budget");
	}

	[Test]
	public void TheFilesFailARenderOrParseRowOneByteOverAndLeaveTimeToThePairedMeasurement()
	{
		var (exit, lines) = Run([new("AOT", "flowchart-small", "parse", 33, 5000, 2001), .. Within(renderNanoseconds: 50000, renderBytes: 8001)[1..]]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: time judged by the paired measurement alone, 50000.0 ns to Mermaider's 5000.0 ns in the files");
		lines.Should().Contain("AOT flowchart-small render: allocation 8001 B is over Mermaider's 8000 B");
		lines.Should().Contain("AOT flowchart-small parse: allocation 2001 B is over Mermaider's 2000 B");
		lines[^1].Should().StartWith("2 rows over");
	}

	[Test]
	public void ExitsNonZeroWhenTheRunLacksARowOfAMeasuredType()
	{
		var (exit, lines) = Run([]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small parse: missing from the run");
		lines.Should().Contain("AOT flowchart-small render: missing from the run");
		lines.Should().Contain("AOT flowchart-small render-attributes: missing from the run, or its render row is");
	}

	[Test]
	public void TheFilesHoldTheAttributeOutputToRendersBytesAndLeaveItsTimeToThePairedMeasurement()
	{
		var (exit, lines) = Run(Within(renderNanoseconds: 4000, attributesNanoseconds: 4000 * Budget.AttributeTimeFactor * 2, attributesBytes: 7001));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render-attributes: time judged by the paired measurement alone", StringComparison.Ordinal)).Should().BeTrue();
		lines.Should().Contain("AOT flowchart-small render-attributes: allocation 7001 B is over render's 7000 B");
		Run(Within(renderNanoseconds: 4000, attributesNanoseconds: 4000 * Budget.AttributeTimeFactor * 2, attributesBytes: 7000)).Exit.Should().Be(0);
	}

	[Test]
	public void TheFilesLeaveAListedTimeRowToThePairedMeasurement()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		var (exit, lines) = Run(Within(renderNanoseconds: 9000), list);

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Any(l => l.StartsWith("AOT flowchart-small render: time judged by the paired measurement alone", StringComparison.Ordinal)).Should().BeTrue();
	}

	[Test]
	public void PairedTimingJudgesARowThatTheFilesHaveOverMermaidersTime()
	{
		IReadOnlyList<ResultRow>? asked = null;
		var (exit, lines) = Run(Within(renderNanoseconds: 9000), [], rows =>
		{
			asked = rows;
			return Paired(render: 0.95);
		});

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked!.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-small parse", RenderKey, "AOT flowchart-small render-attributes" });
		lines[0].Should().Be("Timing 3 rows in alternating rounds.");
		lines.Should().Contain("AOT flowchart-small render: within Mermaider's time, 0.950 of it, the median of 300 rounds (950.0 ns to 1000.0 ns)");
	}

	[Test]
	public void PairedTimingFailsARenderRowOverMermaidersTimeAndPassesOneExactlyAtIt()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired(render: 1.01));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: time is over Mermaider's, 1.010 of it, the median of 300 rounds (1010.0 ns to 1000.0 ns)");
		Run(Within(), [], _ => Paired(render: 1.0)).Exit.Should().Be(0);
	}

	[Test]
	public void PairedBytesFailOneByteOverWhateverTheTimingGives()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired(render: 0.5, renderBytes: 8001));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: allocation 8001 B is over Mermaider's 8000 B");
	}

	[Test]
	public void PairedTimingHoldsTheAttributeOutputToRender()
	{
		Run(Within(), [], _ => Paired(attributes: Budget.AttributeTimeFactor)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), [], _ => Paired(attributes: 9.26, attributesBytes: 7001));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render-attributes: 9.260 of render's time, over the factor 9.25", StringComparison.Ordinal)).Should().BeTrue();
		lines.Should().Contain("AOT flowchart-small render-attributes: allocation 7001 B is over render's 7000 B");
	}

	[Test]
	public void HoldsAListedTimeRowToItsRatioAndTheNoise()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		Run(Within(), list, _ => Paired(render: 1.5 * (1 + Budget.Noise))).Exit.Should().Be(0);
		Run(Within(), list, _ => Paired(render: 0.92)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), list, _ => Paired(render: 1.66));
		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render: time is over its listed ratio 1.500 and the noise of 10%, 1.660 of it", StringComparison.Ordinal)).Should().BeTrue();
	}

	[Test]
	public void FailsAListedTimeRowThatComesUnderTheBudget()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		var (exit, lines) = Run(Within(), list, _ => Paired(render: 0.9));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render: within Mermaider's time by more than the noise", StringComparison.Ordinal)
			&& l.EndsWith("so remove its time row from docs/benchmarks/over-budget.txt and say so on #158", StringComparison.Ordinal)).Should().BeTrue();
	}

	[Test]
	public void HoldsAListedBytesRowToItsLimitAndFailsItWithinMermaiders()
	{
		ListedRow[] list = [new(RenderKey, "bytes", 9000, "#158", "why")];

		Run(Within(), list, _ => Paired(renderBytes: 9000)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), list, _ => Paired(renderBytes: 9001));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: allocation 9001 B is over its listed 9000 B");

		(exit, lines) = Run(Within(), list, _ => Paired(renderBytes: 8000));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: allocation 8000 B is within Mermaider's 8000 B, so remove its bytes row from docs/benchmarks/over-budget.txt and say so on #158");

		(exit, lines) = Run(Within(renderBytes: 8000), list);
		exit.Should().Be(1, "the files hold a listed bytes row too");
	}

	[Test]
	public void FailsAListedRowTheBudgetDoesNotHold()
	{
		var (exit, lines) = Run(Within(), [new("AOT pie-small render", "time", 1.5, "#158", "why")]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT pie-small render: listed in docs/benchmarks/over-budget.txt, but the budget holds no such row. Remove its line.");
	}

	[Test]
	public void FailsARowThePairedTimingLeavesOut()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired()[1..]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small parse: the paired measurement gave no row");
	}

	[Test]
	public void WithoutARunFileMeasuresEveryHeldRowOfTheBaseline()
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], Baseline);
			IReadOnlyList<ResultRow>? asked = null;
			var output = new StringWriter();
			var exit = Budget.Run(baseline, null, Flowchart, ["flowchart-small"], [], output, rows =>
			{
				asked = rows;
				return Paired();
			});

			exit.Should().Be(0, $"{output}");
			asked!.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-small parse", RenderKey, "AOT flowchart-small render-attributes" });
			Throws<ArgumentException>(() => Budget.Run(baseline, null, Flowchart, [], [], output));

			// A run of the JIT job alone holds none of the baseline's AOT rows, and leaves their listed rows alone.
			asked = null;
			exit = Budget.Run(baseline, null, Flowchart, ["flowchart-small"], [new(RenderKey, "time", 1.5, "#158", "why")], output, rows =>
			{
				asked = rows;
				return [];
			}, ["JIT"]);
			exit.Should().Be(0, $"{output}");
			asked!.Should().BeEmpty();
		}
		finally
		{
			File.Delete(baseline);
		}
	}

	[Test]
	public void ReadsTheLinesOfThePairedProgram()
	{
		PairedRuns.Parse("JIT", "state-medium/render\t300\t1291\t1848.1\t1936.9\t0.95\t53664\t106915")
			.Should().Be(new PairedRow("JIT state-medium render", 300, 1848.1, 1936.9, 0.95, 53664, 106915));
		Throws<FormatException>(() => PairedRuns.Parse("JIT", "state-medium/parse\t300\t1291\t1848.1\t1936.9\t0.95"));
	}

	[Test]
	public void ReadsTheListAndRefusesALineWithoutAnIssueOrAReason()
	{
		var list = Budget.ReadList(["# comment", "", "JIT\tstate-large\trender\ttime\t1.08\t#158\tLayout is 70% of it."]);
		list.Single().Should().Be(new ListedRow("JIT state-large render", "time", 1.08, "#158", "Layout is 70% of it."));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t#158\t "]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t158\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t#\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\tspeed\t1.08\t#158\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\tmore\t#158\twhy"]));
		_ = Budget.ReadList();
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
		var cases = BenchmarkSet.Load().Where(c => StmBenchmarks.Measured.Contains(c.Type)).Select(c => c.Id).ToList();
		var exit = Budget.Run(
			Repository.Resolve("docs/benchmarks/mermaider-baseline.md"),
			Repository.Resolve("docs/benchmarks/stm.md"),
			StmBenchmarks.Measured,
			cases,
			Budget.ReadList(),
			output);

		exit.Should().Be(0, output.ToString());
	}

	/// <summary>The paired program's rows of the three held rows, with Mermaider at 1,000 ns and the baseline's bytes.</summary>
	private static PairedRow[] Paired(double parse = 0.5, double render = 0.5, long renderBytes = 7000, double attributes = 2, long attributesBytes = 6000) =>
	[
		new("AOT flowchart-small parse", 300, parse * 1000, 1000, parse, 2000, 2000),
		new(RenderKey, 300, render * 1000, 1000, render, renderBytes, 8000),
		new("AOT flowchart-small render-attributes", 300, attributes * 1000, 1000, attributes, attributesBytes, 7000),
	];

	private static (int Exit, string[] Lines) Run(ResultRow[] stm, IReadOnlyList<ListedRow>? list = null, Pair? pair = null)
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		var run = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "the run");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], Baseline);
			ResultFile.Write(run, "Run", "", [], stm);
			var output = new StringWriter();
			var exit = Budget.Run(baseline, run, Flowchart, ["flowchart-small"], list ?? [], output, pair);
			return (exit, output.ToString().Replace(run, "the run", StringComparison.Ordinal).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
		}
		finally
		{
			File.Delete(baseline);
			Directory.Delete(Path.GetDirectoryName(run)!, true);
		}
	}
}
