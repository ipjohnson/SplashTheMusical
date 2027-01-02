using System.Globalization;
using VerificationGlue.Fluent;
using VerificationGlue.Tests;
using VerificationGlue.Tests.Benchmarks;

namespace SplashTheMusical.Benchmarks.Tests;

public class EnhancedBudgetTests
{
	[BenchmarkTest<EnhancedBenchmarks>]
	[SoftChecks]
	public void EachEnhancedLayoutIsWithinItsBytesAndItsRatio(BenchmarkResult enhanced, BenchmarkResult classic)
	{
		var baseline = classic.Cases.ToDictionary(Id);
		var results = enhanced.Cases.Select(c => (Measured: new EnhancedLimit(Id(c), c.Allocated, Fastest(c) / Fastest(baseline[Id(c)])), Case: c)).ToList();

		// The budget job prints the file, whose lines are in the format of the limits.
		var file = Repository.Resolve(".artifacts/bench/enhanced-budget.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(file)!);
		File.WriteAllLines(file, results.Select(r => EnhancedBudget.Line(r.Measured)));

		var limits = EnhancedBudget.Limits();
		foreach (var (measured, result) in results)
		{
			var limit = limits[measured.Case];
			result.Allocated.Should().BeLessThanOrEqualTo(limit.Bytes, measured.Case);
			measured.Ratio.Should().BeLessThanOrEqualTo(limit.Ratio, string.Create(CultureInfo.InvariantCulture, $"{measured.Case} took {Fastest(result) / 1000:0.0} µs and {Fastest(baseline[measured.Case]) / 1000:0.0} µs in the look mermaid"));
		}
	}

	private static string Id(BenchmarkCaseResult result) => (string)result.Parameters[nameof(EnhancedBenchmarks.Case)]!;

	/// <summary>
	/// The time of the fastest iteration. Other work on the machine only adds time, and on a shared runner it moved the
	/// ratio of the means by half.
	/// </summary>
	private static double Fastest(BenchmarkCaseResult result) => result.Report.ResultStatistics!.Min;
}
