using System.Diagnostics;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>The result of <see cref="PairedTiming.Measure"/>.</summary>
/// <param name="Rounds">The measured rounds.</param>
/// <param name="Calls">The calls of each side in one round.</param>
/// <param name="StmNanoseconds">The median over the rounds of STM's time per call.</param>
/// <param name="MermaiderNanoseconds">The median over the rounds of Mermaider's time per call.</param>
/// <param name="Ratio">The median over the rounds of STM's time divided by Mermaider's time in the same round.</param>
public sealed record PairedResult(int Rounds, int Calls, double StmNanoseconds, double MermaiderNanoseconds, double Ratio);

/// <summary>
/// Times two calls in one process, in alternating rounds. A shared runner can run a whole process slower, or slow it for
/// seconds at a time. Both sides of a round run within a few milliseconds of each other, so such a slowdown changes the
/// ratio of one round little and the median of the ratios over many rounds hardly at all.
/// </summary>
public static class PairedTiming
{
	/// <summary>Warms both calls up, then measures <paramref name="rounds"/> rounds of about <paramref name="round"/> each.</summary>
	/// <param name="warmup">How long both calls run, alternating, before the rounds. JIT code needs seconds to reach tier 1.</param>
	/// <param name="round">The length of a round, both sides together. Each side runs as many calls as fill half of it.</param>
	public static PairedResult Measure(Func<object?> stm, Func<object?> mermaider, TimeSpan warmup, int rounds, TimeSpan round)
	{
		var clock = Stopwatch.StartNew();
		while (clock.Elapsed < warmup)
		{
			GC.KeepAlive(stm());
			GC.KeepAlive(mermaider());
		}

		var slower = Math.Max(PerCall(stm), PerCall(mermaider));
		var calls = (int)Math.Clamp(round.TotalNanoseconds / 2 / slower, 1, int.MaxValue);
		var stmTimes = new double[rounds];
		var mermaiderTimes = new double[rounds];
		var ratios = new double[rounds];
		for (var i = 0; i < rounds; i++)
		{
			// The order alternates, so that a slowdown that grows or fades during a round favours neither side.
			if (i % 2 == 0)
			{
				stmTimes[i] = Batch(stm, calls);
				mermaiderTimes[i] = Batch(mermaider, calls);
			}
			else
			{
				mermaiderTimes[i] = Batch(mermaider, calls);
				stmTimes[i] = Batch(stm, calls);
			}

			ratios[i] = stmTimes[i] / mermaiderTimes[i];
		}

		return new PairedResult(rounds, calls, Median(stmTimes), Median(mermaiderTimes), Median(ratios));
	}

	/// <summary>The median of the values, the mean of the middle two when there is an even number.</summary>
	public static double Median(IEnumerable<double> values)
	{
		var sorted = values.Order().ToArray();
		if (sorted.Length == 0)
		{
			throw new ArgumentException("No values.", nameof(values));
		}

		var middle = sorted.Length / 2;
		return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
	}

	private static double PerCall(Func<object?> call)
	{
		var clock = Stopwatch.StartNew();
		var calls = 0;
		while (clock.ElapsedMilliseconds < 20)
		{
			GC.KeepAlive(call());
			calls++;
		}

		return clock.Elapsed.TotalNanoseconds / calls;
	}

	private static double Batch(Func<object?> call, int calls)
	{
		var start = Stopwatch.GetTimestamp();
		for (var i = 0; i < calls; i++)
		{
			GC.KeepAlive(call());
		}

		return Stopwatch.GetElapsedTime(start).TotalNanoseconds / calls;
	}
}
