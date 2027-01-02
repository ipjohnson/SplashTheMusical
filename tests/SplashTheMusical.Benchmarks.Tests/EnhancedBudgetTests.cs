using VerificationGlue.Fluent;
using VerificationGlue.Tests;
using VerificationGlue.Tests.Benchmarks;

namespace SplashTheMusical.Benchmarks.Tests;

public class EnhancedBudgetTests
{
	[BenchmarkTest<EnhancedBenchmarks>]
	[SoftChecks]
	public void EachEnhancedLayoutIsWithinItsBytesAndItsRatio(BenchmarkResult enhanced)
	{
		// The budget job prints the file, whose lines are in the format of the limits.
		var measured = Repository.Resolve(".artifacts/bench/enhanced-budget.txt");
		Directory.CreateDirectory(Path.GetDirectoryName(measured)!);
		File.WriteAllLines(measured, enhanced.Cases.Select(c => EnhancedBudget.Line(new EnhancedLimit(Id(c), c.Allocated, c.Ratio))));

		var limits = EnhancedBudget.Limits();
		foreach (var result in enhanced.Cases)
		{
			var limit = limits[Id(result)];
			result.Allocated.Should().BeLessThanOrEqualTo(limit.Bytes, limit.Case);
			result.Ratio.Should().BeLessThanOrEqualTo(limit.Ratio, limit.Case);
		}
	}

	private static string Id(BenchmarkCaseResult result) => (string)result.Parameters[nameof(EnhancedBenchmarks.Case)]!;
}
