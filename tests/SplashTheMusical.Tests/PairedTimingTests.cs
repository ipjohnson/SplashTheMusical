using AwesomeAssertions;
using SplashTheMusical.Benchmarks.Paired;

namespace SplashTheMusical.Tests;

public class PairedTimingTests
{
	[Test]
	public void TheMedianOfAnOddCountIsTheMiddleValueAndOfAnEvenCountTheMeanOfTheMiddleTwo()
	{
		PairedTiming.Median([3, 1, 2]).Should().Be(2);
		PairedTiming.Median([4, 1, 3, 2]).Should().Be(2.5);
	}

	[Test]
	public void BytesAreWhatOneCallAllocates()
	{
		PairedTiming.Bytes(() => null).Should().Be(0);
		PairedTiming.Bytes(() => new byte[1000]).Should().Be(1024);
	}

	[Test]
	public void ACallThatTakesTwiceAsLongOnTheClockHasARatioOfTwo()
	{
		var clock = new FakeClock();
		var result = PairedTiming.Measure(() => clock.Advance(200), () => clock.Advance(100), TimeSpan.FromMilliseconds(1), 51, TimeSpan.FromMilliseconds(1), clock.Now);

		result.Rounds.Should().Be(51);
		result.Calls.Should().Be(2500);
		result.StmNanoseconds.Should().BeApproximately(200, 1e-6);
		result.MermaiderNanoseconds.Should().BeApproximately(100, 1e-6);
		result.Ratio.Should().BeApproximately(2, 1e-9);
	}

	[Test]
	public void ASlowdownOfTheWholeMachineLeavesTheRatioAlone()
	{
		// Every 37,000 calls the machine turns three times slower or back, so most rounds run at one speed throughout and
		// the few that straddle a change are outliers the median leaves out.
		var clock = new FakeClock();
		var calls = 0L;
		object Call(double nanoseconds) => clock.Advance(nanoseconds * (++calls / 37_000 % 2 == 0 ? 1 : 3));
		var result = PairedTiming.Measure(() => Call(200), () => Call(100), TimeSpan.FromMilliseconds(1), 101, TimeSpan.FromMilliseconds(1), clock.Now);

		result.Ratio.Should().BeApproximately(2, 1e-9);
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
