using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Rendering;

public class WrappedTextTests
{
	private static readonly FontSpec Font = new("arial", 10);

	[VerifyTest]
	[Row("one two three", "one two|three")]
	[Row("  one\t two\n", "one two")]
	[Row("one<br/>two", "one|two")]
	[Row("extraordinary", "extraor|dinary")]
	[Row("an extraordinary day", "an|extraor|dinary|day")]
	[Row("a 😀😀😀😀😀", "a|😀😀😀|😀😀")]
	public void ALineIsSevenWideAtMost(string text, string lines) =>
		string.Join('|', WrappedText.Lines(text, 70, Font, new CountingMeasurer(), default)).Should().Be(lines);

	[VerifyTest]
	public void ACharacterWiderThanTheWidthStandsAlone() =>
		string.Join('|', WrappedText.Lines("ab c", 5, Font, new CountingMeasurer(), default)).Should().Be("a|b|c");

	[VerifyTest]
	public void AWordThatFitsIsMeasuredOnce()
	{
		var measurer = new CountingMeasurer();

		WrappedText.Lines("one two three", 130, Font, measurer, default).Should().Equal(["one two three"]);

		measurer.Texts.Should().Equal(["one", "one two", "one two three"]);
	}

	[VerifyTest]
	public void AWordThatStartsALineIsMeasuredWithTheLineAndAlone()
	{
		var measurer = new CountingMeasurer();

		WrappedText.Lines("seventy letters", 70, Font, measurer, default).Should().Equal(["seventy", "letters"]);

		measurer.Texts.Should().Equal(["seventy", "seventy letters", "letters"]);
	}

	[VerifyTest]
	public void AWordThatIsBrokenStopsAtTheDeadline()
	{
		var clock = new StepClock();
		var limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromTicks(100), TimeProvider = clock };
		var measurer = new CountingMeasurer();

		Throws<MermaidResourceLimitException>(() => WrappedText.Lines(new string('m', 5000), 70, Font, measurer, Checkpoint.Start(limits, default)));

		measurer.Texts.Count.Should().BeLessThan(110);
	}

	/// <summary>Each char is as wide as the font is high.</summary>
	private sealed class CountingMeasurer : ITextMeasurer
	{
		public List<string> Texts { get; } = [];

		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font)
		{
			Texts.Add(text.ToString());
			return new TextMetrics(text.Length * font.Size, font.Size, 0);
		}
	}

	/// <summary>A clock that moves on by a tick each time it is read.</summary>
	private sealed class StepClock : TimeProvider
	{
		private long _ticks;

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp() => _ticks++;
	}
}
