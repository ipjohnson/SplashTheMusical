using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class LayeredBudgetTests
{
	private static (int Exit, string[] Lines) Run(IReadOnlyList<OverBudget> list, bool bytesOnly, params LayoutPairRow[] rows)
	{
		var output = new StringWriter();
		var exit = LayeredBudget.Run(list, ["nodes-3"], ["AOT"], bytesOnly, (job, parameters, _) =>
		{
			job.Should().Be("AOT");
			parameters.Should().Equal(new[] { "nodes-3/none", "nodes-3/reused" });
			return rows;
		}, output);
		return (exit, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
	}

	private static LayoutPairRow Row(double ratio, long engineBytes, long dagreBytes, string scratch = "reused") =>
		new($"AOT nodes-3 {scratch}", 300, ratio * 1000, 1000, ratio, engineBytes, dagreBytes);

	[VerifyTest]
	public void ExitsZeroWhenTheEngineIsWithinTheDagrePortsTimeAndBytes()
	{
		var (exit, lines) = Run([], false, Row(1, 100, 100), Row(0.5, 10, 100, "none"));

		exit.Should().Be(0);
		lines[^1].Should().Be("2 rows within the layered engine's budget");
	}

	[VerifyTest]
	public void FailsOneByteOverAndATimeRatioOverOne()
	{
		var (exit, lines) = Run([], false, Row(1.001, 101, 100));

		exit.Should().Be(1);
		lines[1].Should().Be("AOT nodes-3 reused: allocation 101 B is over the dagre port's 100 B");
		lines[2].Should().StartWith("AOT nodes-3 reused: time is over the dagre port's, 1.001 of");
	}

	[VerifyTest]
	public void HoldsAListedRowToItsLimit()
	{
		OverBudget[] list = [new("AOT nodes-3 reused", "bytes", 130, "why"), new("AOT nodes-3 reused", "time", 1.2, "why")];

		Run(list, false, Row(1.1, 130, 100)).Exit.Should().Be(0);
		var (exit, lines) = Run(list, false, Row(1.3, 131, 100));
		exit.Should().Be(1);
		lines[1].Should().Be("AOT nodes-3 reused: allocation 131 B is over its listed 130 B");
		lines[2].Should().StartWith("AOT nodes-3 reused: time is over its listed ratio 1.200");
	}

	[VerifyTest]
	public void FailsAListedRowThatComesUnderTheBudget()
	{
		OverBudget[] list = [new("AOT nodes-3 reused", "bytes", 130, "why"), new("AOT nodes-3 reused", "time", 1.2, "why")];

		var (exit, lines) = Run(list, false, Row(0.9, 100, 100));

		exit.Should().Be(1);
		lines[1].Should().EndWith("so remove its bytes row from docs/benchmarks/layered-over-budget.txt");
		lines[2].Should().EndWith("so remove its time row from docs/benchmarks/layered-over-budget.txt");
	}

	[VerifyTest]
	public void FailsAListedRowThatWasNotMeasured()
	{
		var (exit, lines) = Run([new("AOT nodes-7 none", "bytes", 1, "why")], false, Row(1, 100, 100));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT nodes-7 none: listed bytes row was not measured", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void CountsOnlyBytesWhenAsked()
	{
		var (exit, lines) = Run([new("AOT nodes-3 reused", "time", 1.2, "why")], true, Row(5, 100, 100));

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines[0].Should().Be("Measuring 2 rows under AOT, bytes only.");
	}

	[VerifyTest]
	public void ReadsTheCommittedListAndRefusesALineWithoutAReason()
	{
		var committed = LayeredBudget.ReadList(File.ReadLines(Repository.Resolve(LayeredBudget.ListPath)));
		var unnamed = committed.Where(r => !r.Why.Contains("ipjohnson/SplashTheMusical#", StringComparison.Ordinal)).Select(r => r.Key).ToList();
		unnamed.Should().BeEmpty($"rows without an issue: {string.Join(", ", unnamed)}");

		var list = LayeredBudget.ReadList(["# comment", "JIT\tgraph-3\tnone\tbytes\t9800\tS6 makes a list per edge."]);
		list.Single().Should().Be(new OverBudget("JIT graph-3 none", "bytes", 9800, "S6 makes a list per edge."));
		Throws<FormatException>(() => LayeredBudget.ReadList(["JIT\tgraph-3\tnone\tbytes\t9800\t "]));
		Throws<FormatException>(() => LayeredBudget.ReadList(["JIT\tgraph-3\tnone\tspeed\t1.1\twhy"]));
	}

	[VerifyTest]
	public void ParsesALineOfThePairedProgramsLayoutMode()
	{
		var row = LayeredBudget.Parse("JIT", "nodes-3/reused\t300\t12\t883.5\t4452.5\t0.19\t3792\t5000");

		row.Should().Be(new LayoutPairRow("JIT nodes-3 reused", 300, 883.5, 4452.5, 0.19, 3792, 5000));
	}
}
