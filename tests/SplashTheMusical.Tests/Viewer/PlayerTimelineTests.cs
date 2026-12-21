using SplashTheMusical.Tests.Animations;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class PlayerTimelineTests
{
	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void TheTimelineOfARenderIsThatOfItsManifest(string name)
	{
		var animated = ViewerFixtures.Animate(File.ReadAllText(ViewerFixtures.Path(name + ".mmd")));
		var expected = ViewerFixtures.Timeline(name);

		var timeline = PlayerTimeline.FromAnimation(animated, true);

		timeline.Duration.Should().Be(expected.Duration);
		timeline.Autoplay.Should().Be(expected.Autoplay);
		timeline.Loop.Should().Be(expected.Loop);
		timeline.Hold.Should().Be(expected.Hold);
		timeline.Intro.Should().Be(expected.Intro);
		VerifyEquivalent(new List<PlayerStep>(timeline.Steps), new List<PlayerStep>(expected.Steps));
		timeline.Endings.Should().BeEmpty();
		timeline.Ending.Should().Be(-1);
	}

	[VerifyTest]
	public void TheAutoplayOfATimelineIsTheRendersOption()
	{
		var animated = ViewerFixtures.Animate(File.ReadAllText(ViewerFixtures.Path("request-flow.mmd")));

		PlayerTimeline.FromAnimation(animated, false).Autoplay.Should().BeFalse();
	}

	[VerifyTest]
	public void EachEndingHasATimelineThatNamesItsPlace()
	{
		var source = AnimationModelTests.Source(AnimationEndingTests.Block, AnimationEndingTests.Body);
		var animated = ViewerFixtures.Animate(source);

		var first = PlayerTimeline.FromAnimation(animated, true);
		var second = PlayerTimeline.FromAnimation(NotNull(animated.Endings[1].Svg), true);

		VerifyEquivalent(new List<PlayerEnding>(first.Endings), new List<PlayerEnding> { new("Happy path", 1), new("API 1 times out", 1) });
		first.Ending.Should().Be(0);
		second.Ending.Should().Be(1);
		second.Steps[0].Should().Be(first.Steps[0]);
		second.Steps.Count.Should().Be(3);
	}

	[VerifyTest]
	public void AHoldAndAnIntroOutsideTheCycleAreNone()
	{
		PlayerStep[] steps = [new(0, 1), new(1, 2)];

		var timeline = new PlayerTimeline(2, false, true, -1, 9, steps, [], 4);

		timeline.Hold.Should().Be(0);
		timeline.Intro.Should().Be(0);
		timeline.Ending.Should().Be(-1);
		new PlayerTimeline(2, false, true, double.NaN, 2, steps, [], -1).Hold.Should().Be(0);
		new PlayerTimeline(2, false, true, double.PositiveInfinity, -1, steps, [], -1).Intro.Should().Be(0);
		new PlayerTimeline(2, false, true, 0.5, 1, steps, [], -1).Intro.Should().Be(1);
	}

	[VerifyTest]
	public void ATimelineWithoutADurationOrAStepOrInTimeOrderIsRefused()
	{
		PlayerStep[] steps = [new(0, 1), new(1, 2)];

		Throws<ArgumentException>(() => new PlayerTimeline(0, false, false, 0, 0, steps, [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(double.NaN, false, false, 0, 0, steps, [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(double.PositiveInfinity, false, false, 0, 0, steps, [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(2, false, false, 0, 0, [], [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(2, false, false, 0, 0, [new PlayerStep(1, 0.5)], [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(2, false, false, 0, 0, [new PlayerStep(0, 1), new PlayerStep(0.5, 2)], [], -1));
		Throws<ArgumentException>(() => new PlayerTimeline(2, false, false, 0, 0, [new PlayerStep(0, 3)], [], -1));
	}

	[VerifyTest]
	public void TheTimelineKeepsItsOwnCopyOfTheSteps()
	{
		var steps = new List<PlayerStep> { new(0, 1) };
		var timeline = new PlayerTimeline(1, false, false, 0, 0, steps, [], -1);

		steps[0] = new PlayerStep(0, 0.5);

		timeline.Steps[0].End.Should().Be(1);
	}
}
