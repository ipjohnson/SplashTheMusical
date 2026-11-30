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
	public void ACallThatDoesTwiceTheWorkTakesAboutTwiceTheTime()
	{
		var result = PairedTiming.Measure(() => Work(2000), () => Work(1000), TimeSpan.FromMilliseconds(50), 51, TimeSpan.FromMilliseconds(2));

		result.Rounds.Should().Be(51);
		result.Calls.Should().BePositive();
		result.Ratio.Should().BeInRange(1.6, 2.5);
		(result.StmNanoseconds / result.MermaiderNanoseconds).Should().BeInRange(1.6, 2.5);
	}

	private static object Work(int steps)
	{
		var x = 1.0;
		for (var i = 0; i < steps; i++)
		{
			x = Math.Sqrt(x + i);
		}

		return x;
	}
}
