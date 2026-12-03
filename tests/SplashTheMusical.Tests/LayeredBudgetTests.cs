using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class LayeredBudgetTests
{
	private static (int Exit, string[] Lines) Run(IReadOnlyList<OverBudget> list, bool bytesOnly, params LayoutPairRow[] rows)
	{
		var output = new StringWriter();
		var exit = LayeredBudget.Run(list, ["nodes-3"], ["AOT"], bytesOnly, (job, parameters, _) =>
		{
			Verify(() => job == "AOT");
			Verify(() => parameters.SequenceEqual(new[] { "nodes-3/none", "nodes-3/reused" }));
			return rows;
		}, output);
		return (exit, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
	}

	private static LayoutPairRow Row(double ratio, long engineBytes, long dagreBytes, string scratch = "reused") =>
		new($"AOT nodes-3 {scratch}", 300, ratio * 1000, 1000, ratio, engineBytes, dagreBytes);

	[Test]
	public void ExitsZeroWhenTheEngineIsWithinTheDagrePortsTimeAndBytes()
	{
		var (exit, lines) = Run([], false, Row(1, 100, 100), Row(0.5, 10, 100, "none"));

		Verify(() => exit == 0);
		Verify(() => lines[^1] == "2 rows within the layered engine's budget");
	}

	[Test]
	public void FailsOneByteOverAndATimeRatioOverOne()
	{
		var (exit, lines) = Run([], false, Row(1.001, 101, 100));

		Verify(() => exit == 1);
		Verify(() => lines[1] == "AOT nodes-3 reused: allocation 101 B is over the dagre port's 100 B");
		Verify(() => lines[2].StartsWith("AOT nodes-3 reused: time is over the dagre port's, 1.001 of", StringComparison.Ordinal));
	}

	[Test]
	public void HoldsAListedRowToItsLimit()
	{
		OverBudget[] list = [new("AOT nodes-3 reused", "bytes", 130, "why"), new("AOT nodes-3 reused", "time", 1.2, "why")];

		Verify(() => Run(list, false, Row(1.1, 130, 100)).Exit == 0);
		var (exit, lines) = Run(list, false, Row(1.3, 131, 100));
		Verify(() => exit == 1);
		Verify(() => lines[1] == "AOT nodes-3 reused: allocation 131 B is over its listed 130 B");
		Verify(() => lines[2].StartsWith("AOT nodes-3 reused: time is over its listed ratio 1.200", StringComparison.Ordinal));
	}

	[Test]
	public void FailsAListedRowThatComesUnderTheBudget()
	{
		OverBudget[] list = [new("AOT nodes-3 reused", "bytes", 130, "why"), new("AOT nodes-3 reused", "time", 1.2, "why")];

		var (exit, lines) = Run(list, false, Row(0.9, 100, 100));

		Verify(() => exit == 1);
		Verify(() => lines[1].EndsWith("so remove its bytes row from docs/benchmarks/layered-over-budget.txt", StringComparison.Ordinal));
		Verify(() => lines[2].EndsWith("so remove its time row from docs/benchmarks/layered-over-budget.txt", StringComparison.Ordinal));
	}

	[Test]
	public void FailsAListedRowThatWasNotMeasured()
	{
		var (exit, lines) = Run([new("AOT nodes-7 none", "bytes", 1, "why")], false, Row(1, 100, 100));

		Verify(() => exit == 1);
		Verify(() => lines.Any(l => l.StartsWith("AOT nodes-7 none: listed bytes row was not measured", StringComparison.Ordinal)));
	}

	[Test]
	public void CountsOnlyBytesWhenAsked()
	{
		var (exit, lines) = Run([new("AOT nodes-3 reused", "time", 1.2, "why")], true, Row(5, 100, 100));

		Verify(() => exit == 0, $"{string.Join('\n', lines)}");
		Verify(() => lines[0] == "Measuring 2 rows under AOT, bytes only.");
	}

	[Test]
	public void ReadsTheCommittedListAndRefusesALineWithoutAReason()
	{
		var committed = LayeredBudget.ReadList(File.ReadLines(Repository.Resolve(LayeredBudget.ListPath)));
		var unnamed = committed.Where(r => !r.Why.Contains("ipjohnson/SplashTheMusical#", StringComparison.Ordinal)).Select(r => r.Key).ToList();
		Verify(!unnamed.Any(), $"rows without an issue: {string.Join(", ", unnamed)}");

		var list = LayeredBudget.ReadList(["# comment", "JIT\tgraph-3\tnone\tbytes\t9800\tS6 makes a list per edge."]);
		Verify(() => list.Single() == new OverBudget("JIT graph-3 none", "bytes", 9800, "S6 makes a list per edge."));
		Throws<FormatException>(() => LayeredBudget.ReadList(["JIT\tgraph-3\tnone\tbytes\t9800\t "]));
		Throws<FormatException>(() => LayeredBudget.ReadList(["JIT\tgraph-3\tnone\tspeed\t1.1\twhy"]));
	}

	[Test]
	public void ParsesALineOfThePairedProgramsLayoutMode()
	{
		var row = LayeredBudget.Parse("JIT", "nodes-3/reused\t300\t12\t883.5\t4452.5\t0.19\t3792\t5000");

		Verify(() => row == new LayoutPairRow("JIT nodes-3 reused", 300, 883.5, 4452.5, 0.19, 3792, 5000));
	}
}
