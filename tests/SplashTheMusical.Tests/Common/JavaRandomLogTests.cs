using SplashTheMusical.Common;

namespace SplashTheMusical.Tests.Common;

/// <summary>A <see cref="JavaRandomLog"/> records every seed and draw of the generators that record in it, and changes no draw.</summary>
public sealed class JavaRandomLogTests
{
	[VerifyTest]
	public void EachCallIsRecordedOnceWithItsSourceInOrder()
	{
		var log = new JavaRandomLog();
		var first = new JavaRandom(3);
		var second = new JavaRandom(4);
		first.RecordIn(log, 0);
		second.RecordIn(log, 7);

		first.SetSeed(5);
		second.SetSeedLong(first.NextLong());
		first.NextBits(5);
		second.NextInt();
		first.NextIntBounded(10);
		second.NextBoolean();
		first.NextDouble();
		second.NextFloat();

		var recorded = Enumerable.Range(0, log.Count).Select(i => $"{log.Source(i)} {log.Draw(i)}").ToList();
		recorded.Should().Equal([
			"0 SetSeed", "0 NextLong", "7 SetSeed", "0 NextBits", "7 NextInt", "0 NextIntBounded", "7 NextBoolean",
			"0 NextDouble", "7 NextFloat",
		]);
		log.Clear();
		log.Count.Should().Be(0);
	}

	[VerifyTest]
	public void ARecordingGeneratorDrawsWhatAnotherDrawsAndTheLogGrows()
	{
		var log = new JavaRandomLog();
		var recording = new JavaRandom(11);
		recording.RecordIn(log, 1);
		var plain = new JavaRandom(11);
		for (var i = 0; i < 40; i++)
		{
			recording.NextFloat().Should().Be(plain.NextFloat());
			recording.NextDouble().Should().Be(plain.NextDouble());
		}

		log.Count.Should().Be(80);
		log.Draw(79).Should().Be(JavaRandomDraw.NextDouble);
		log.Source(79).Should().Be(1);
	}
}
