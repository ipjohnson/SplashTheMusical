using System.Diagnostics;
using System.Runtime;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>The result of <see cref="PairedTiming.Measure"/>.</summary>
/// <param name="Rounds">The measured rounds.</param>
/// <param name="Calls">The calls of each side in one round.</param>
/// <param name="StmNanoseconds">The median over the rounds of STM's time per call.</param>
/// <param name="MermaiderNanoseconds">The median over the rounds of Mermaider's time per call.</param>
/// <param name="Ratio">The median over the rounds of STM's time divided by Mermaider's time in the same round.</param>
public sealed record PairedResult(int Rounds, int Calls, double StmNanoseconds, double MermaiderNanoseconds, double Ratio)
{
	/// <summary>How long the warmup ran.</summary>
	public double WarmupNanoseconds { get; init; }

	/// <summary>The methods the JIT compiled during the measured rounds, which a settled warmup keeps at or near 0.</summary>
	public long CompiledDuringRounds { get; init; }
}

/// <summary>
/// Times two calls in one process, in alternating rounds. A shared runner can run a whole process slower, or slow it for
/// seconds at a time. Both sides of a round run within a few milliseconds of each other, so such a slowdown changes the
/// ratio of one round little and the median of the ratios over many rounds hardly at all.
/// </summary>
public static class PairedTiming
{
	/// <summary>How long the JIT compiles nothing before the warmup may end.</summary>
	public static readonly TimeSpan JitQuiet = TimeSpan.FromSeconds(1);

	/// <summary>The longest warmup, when the JIT never stays quiet for <see cref="JitQuiet"/>.</summary>
	public static readonly TimeSpan MaxWarmup = TimeSpan.FromSeconds(20);

	// Room for the counted call's allocations, which reach a few megabytes on the large handDrawn cases.
	private const long RegionBytes = 64L << 20;

	private const int RegionTries = 10;

	/// <summary>Warms both calls up, then measures <paramref name="rounds"/> rounds of about <paramref name="round"/> each.</summary>
	/// <param name="warmup">
	/// The shortest time both calls run, alternating, before the rounds. The warmup goes on until the JIT has compiled
	/// nothing for <see cref="JitQuiet"/>, at most <see cref="MaxWarmup"/>, because a busy runner can leave a side's code at
	/// tier 0 well past a fixed warmup, and that side then times several times slower for the whole row.
	/// </param>
	/// <param name="round">The length of a round, both sides together. Each side runs as many calls as fill half of it.</param>
	/// <param name="nanoseconds">The clock, in nanoseconds from any start. <see cref="Stopwatch"/>'s when null.</param>
	/// <param name="compiledMethods">The methods the JIT has compiled so far. <see cref="JitInfo.GetCompiledMethodCount"/> when null.</param>
	public static PairedResult Measure(Func<object?> stm, Func<object?> mermaider, TimeSpan warmup, int rounds, TimeSpan round, Func<double>? nanoseconds = null, Func<long>? compiledMethods = null)
	{
		var now = nanoseconds ?? StopwatchNanoseconds;
		var compiled = compiledMethods ?? (() => JitInfo.GetCompiledMethodCount());
		var warmupNanoseconds = WarmUp(stm, mermaider, warmup, now, compiled);

		var slower = Math.Max(PerCall(stm, now), PerCall(mermaider, now));
		var calls = (int)Math.Clamp(round.TotalNanoseconds / 2 / slower, 1, int.MaxValue);
		var stmTimes = new double[rounds];
		var mermaiderTimes = new double[rounds];
		var ratios = new double[rounds];
		var compiledBefore = compiled();
		for (var i = 0; i < rounds; i++)
		{
			// The order alternates, so that a slowdown that grows or fades during a round favours neither side.
			if (i % 2 == 0)
			{
				stmTimes[i] = Batch(stm, calls, now);
				mermaiderTimes[i] = Batch(mermaider, calls, now);
			}
			else
			{
				mermaiderTimes[i] = Batch(mermaider, calls, now);
				stmTimes[i] = Batch(stm, calls, now);
			}

			ratios[i] = stmTimes[i] / mermaiderTimes[i];
		}

		var compiledDuringRounds = compiled() - compiledBefore;
		return new PairedResult(rounds, calls, Median(stmTimes), Median(mermaiderTimes), Median(ratios))
		{
			WarmupNanoseconds = warmupNanoseconds,
			CompiledDuringRounds = compiledDuringRounds,
		};
	}

	/// <summary>
	/// Runs both calls, alternating, for at least <paramref name="warmup"/> and on until the JIT has compiled nothing for
	/// <see cref="JitQuiet"/>, at most <see cref="MaxWarmup"/>, and returns how long that took in nanoseconds. A JIT
	/// process counts a call's bytes after it, because tier-1 code can allocate less than tier-0 code.
	/// </summary>
	/// <param name="nanoseconds">The clock, in nanoseconds from any start. <see cref="Stopwatch"/>'s when null.</param>
	/// <param name="compiledMethods">The methods the JIT has compiled so far. <see cref="JitInfo.GetCompiledMethodCount"/> when null.</param>
	public static double WarmUp(Func<object?> stm, Func<object?> mermaider, TimeSpan warmup, Func<double>? nanoseconds = null, Func<long>? compiledMethods = null)
	{
		var now = nanoseconds ?? StopwatchNanoseconds;
		var compiled = compiledMethods ?? (() => JitInfo.GetCompiledMethodCount());
		var start = now();
		var count = compiled();
		var lastCompile = start;
		while (true)
		{
			GC.KeepAlive(stm());
			GC.KeepAlive(mermaider());
			var time = now();
			var next = compiled();
			if (next != count)
			{
				count = next;
				lastCompile = time;
			}

			if (time - start >= MaxWarmup.TotalNanoseconds
				|| (time - start >= warmup.TotalNanoseconds && time - lastCompile >= JitQuiet.TotalNanoseconds))
			{
				break;
			}
		}

		return now() - start;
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

	/// <summary>
	/// The bytes the last of a few calls allocates, once the static constructors have run and reused buffers have grown.
	/// A call allocates the same bytes each time it gets the same input, so one call is exact.
	/// </summary>
	/// <remarks>
	/// While a background collection runs, <see cref="GC.GetAllocatedBytesForCurrentThread"/> can count bytes the thread
	/// did not allocate, from 8 B to several kilobytes, and the timed rounds leave such collections running. A blocking
	/// collection first waits for them to end. It also trims <c>ArrayPool&lt;T&gt;.Shared</c> on the finalizer thread, so
	/// the calls after it rent its arrays again. The counted call runs in a no-GC region, which no collection may start in,
	/// and is counted again when a collection ends the region.
	/// </remarks>
	/// <exception cref="InvalidOperationException">A collection ended each region.</exception>
	public static long Bytes(Func<object?> call)
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		for (var i = 0; i < 3; i++)
		{
			GC.KeepAlive(call());
		}

		for (var i = 0; i < RegionTries; i++)
		{
			if (!GC.TryStartNoGCRegion(RegionBytes, disallowFullBlockingGC: true) && !GC.TryStartNoGCRegion(RegionBytes))
			{
				continue;
			}

			long bytes;
			try
			{
				var before = GC.GetAllocatedBytesForCurrentThread();
				GC.KeepAlive(call());
				bytes = GC.GetAllocatedBytesForCurrentThread() - before;
			}
			catch
			{
				EndRegion();
				throw;
			}

			if (EndRegion())
			{
				return bytes;
			}
		}

		throw new InvalidOperationException($"A collection ended each of {RegionTries} no-GC regions, so no call was counted without one.");
	}

	// False when a collection ended the region before the call did.
	private static bool EndRegion()
	{
		try
		{
			GC.EndNoGCRegion();
			return true;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	private static double StopwatchNanoseconds() => Stopwatch.GetTimestamp() * (1e9 / Stopwatch.Frequency);

	private static double PerCall(Func<object?> call, Func<double> now)
	{
		var start = now();
		var calls = 0;
		double elapsed;
		do
		{
			GC.KeepAlive(call());
			calls++;
			elapsed = now() - start;
		}
		while (elapsed < 20e6);

		return elapsed / calls;
	}

	private static double Batch(Func<object?> call, int calls, Func<double> now)
	{
		var start = now();
		for (var i = 0; i < calls; i++)
		{
			GC.KeepAlive(call());
		}

		return (now() - start) / calls;
	}
}
