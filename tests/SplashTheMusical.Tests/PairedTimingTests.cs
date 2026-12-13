using SplashTheMusical.Benchmarks.Paired;

namespace SplashTheMusical.Tests;

public class PairedTimingTests
{
	[VerifyTest]
	public void TheMedianOfAnOddCountIsTheMiddleValueAndOfAnEvenCountTheMeanOfTheMiddleTwo()
	{
		PairedTiming.Median([3, 1, 2]).Should().Be(2);
		PairedTiming.Median([4, 1, 3, 2]).Should().Be(2.5);
	}

	// The runtime has one no-GC region at a time, and Allocations starts them on other test threads.
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	public void BytesAreWhatOneCallAllocates()
	{
		PairedTiming.Bytes(() => null).Should().Be(0);
		PairedTiming.Bytes(() => new byte[1000]).Should().Be(1024);
	}

	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	public void BytesThrowsWhenACollectionEndsEachRegion()
	{
		var calls = 0;
		Throws<InvalidOperationException>(() => PairedTiming.Bytes(() =>
		{
			calls++;
			GC.Collect();
			return null;
		})).Message.Should().Be("A collection ended each of 10 no-GC regions, so no call was counted without one.");

		calls.Should().Be(13);
	}

	[VerifyTest]
	public void ACallThatTakesTwiceAsLongOnTheClockHasARatioOfTwo()
	{
		var clock = new FakeClock();
		var result = PairedTiming.Measure(() => clock.Advance(200), () => clock.Advance(100), TimeSpan.FromMilliseconds(1), 51, TimeSpan.FromMilliseconds(1), clock.Now, () => 0);

		result.Rounds.Should().Be(51);
		result.Calls.Should().Be(2500);
		result.StmNanoseconds.Should().BeApproximately(200, 1e-6);
		result.MermaiderNanoseconds.Should().BeApproximately(100, 1e-6);
		result.Ratio.Should().BeApproximately(2, 1e-9);
	}

	[VerifyTest]
	public void ASlowdownOfTheWholeMachineLeavesTheRatioAlone()
	{
		// Every 37,000 calls the machine turns three times slower or back, so most rounds run at one speed throughout and
		// the few that straddle a change are outliers the median leaves out.
		var clock = new FakeClock();
		var calls = 0L;
		object Call(double nanoseconds) => clock.Advance(nanoseconds * (++calls / 37_000 % 2 == 0 ? 1 : 3));
		var result = PairedTiming.Measure(() => Call(200), () => Call(100), TimeSpan.FromMilliseconds(1), 101, TimeSpan.FromMilliseconds(1), clock.Now, () => 0);

		result.Ratio.Should().BeApproximately(2, 1e-9);
	}

	[VerifyTest]
	public void TheWarmupLastsUntilTheJitHasCompiledNothingForTheQuietTime()
	{
		// The JIT compiles a method every 100 ms of the first 4 s, so the warmup of 1 ms ends a quiet second after that.
		var clock = new FakeClock();
		var result = PairedTiming.Measure(() => clock.Advance(1e5), () => clock.Advance(1e5), TimeSpan.FromMilliseconds(1), 3, TimeSpan.FromMilliseconds(1), clock.Now,
			() => (long)Math.Min(clock.Now(), 4e9) / 100_000_000);

		result.WarmupNanoseconds.Should().BeApproximately(5e9, 1e6);
		result.CompiledDuringRounds.Should().Be(0);
	}

	[VerifyTest]
	public void TheWarmupOnItsOwnLastsAsLongAsTheWarmupOfAMeasurement()
	{
		var clock = new FakeClock();
		var warmup = PairedTiming.WarmUp(() => clock.Advance(1e5), () => clock.Advance(1e5), TimeSpan.FromMilliseconds(1), clock.Now,
			() => (long)Math.Min(clock.Now(), 4e9) / 100_000_000);

		warmup.Should().BeApproximately(5e9, 1e6);
	}

	[VerifyTest]
	public void AJitThatNeverGoesQuietEndsTheWarmupAtItsLongest()
	{
		var clock = new FakeClock();
		var result = PairedTiming.Measure(() => clock.Advance(1e5), () => clock.Advance(1e5), TimeSpan.FromMilliseconds(1), 3, TimeSpan.FromMilliseconds(1), clock.Now,
			() => (long)clock.Now() / 1_000_000);

		result.WarmupNanoseconds.Should().BeApproximately(PairedTiming.MaxWarmup.TotalNanoseconds, 1e6);
		result.CompiledDuringRounds.Should().BeGreaterThan(0);
	}

	private sealed class FakeClock
	{
		private double _nanoseconds;

		public double Now() => _nanoseconds;

		public object Advance(double nanoseconds)
		{
			_nanoseconds += nanoseconds;
			return this;
		}
	}
}
