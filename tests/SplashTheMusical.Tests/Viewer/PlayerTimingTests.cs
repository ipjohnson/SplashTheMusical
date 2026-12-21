using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>
/// <see cref="PlayerTiming"/> against the cases of <c>tools/site/animation.test.mjs</c>, which hold the site's
/// <c>controller.js</c>: each test here is one of those, with the clock passed in where the JavaScript mocks its timers.
/// The timelines are those of the fixture <c>request-flow.manifest.json</c>.
/// </summary>
public class PlayerTimingTests
{
	// The clock starts away from 0, as the JavaScript's mocked Date does, so the timing reads it only by differences.
	private const double Start = 100;

	private static readonly double[] Ends = [0.8, 1.6, 2.4, 3.2, 4, 4.8, 6];

	/// <summary>The fixture's timeline, which plays on load, loops and has an intro.</summary>
	private static PlayerTimeline Flow => ViewerFixtures.Timeline("request-flow");

	/// <summary>The fixture's timeline with autoplay off, without loop and with no intro.</summary>
	private static PlayerTimeline Still => With(Flow, autoplay: false, loop: false, hold: Flow.Hold, intro: 0);

	private static PlayerTimeline With(PlayerTimeline timeline, bool autoplay, bool loop, double hold, double intro) =>
		new(timeline.Duration, autoplay, loop, hold, intro, timeline.Steps, timeline.Endings, timeline.Ending);

	private static void Near(double actual, double expected) => actual.Should().BeApproximately(expected, 1e-9);

	[VerifyTest]
	public void AStepEndBelongsToItsStep()
	{
		Flow.StepAt(0).Should().Be(0);
		Flow.StepAt(0.8).Should().Be(0);
		Flow.StepAt(0.81).Should().Be(1);
		Flow.StepAt(6).Should().Be(6);
		Flow.StepAt(99).Should().Be(6);
	}

	[VerifyTest]
	public void ItStartsPausedAtTheFinalState()
	{
		var player = new PlayerTiming(Still, Start, false, null);

		player.IsPlaying.Should().BeFalse();
		player.CurrentStep.Should().Be(6);
		player.Time.Should().Be(6);
		player.Tick(Start + 60).Should().Be(6);
	}

	[VerifyTest]
	public void SeekLandsOnStepEnds()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		for (var i = 0; i < Ends.Length; i++)
		{
			player.Seek(Ends[i]);
			player.CurrentStep.Should().Be(i);
			player.Time.Should().Be(Ends[i]);
		}

		player.GoToStep(3);
		player.Time.Should().Be(3.2);
		player.GoToStep(7);
		player.Time.Should().Be(3.2);
		player.Seek(-4);
		player.Time.Should().Be(0);
		player.Seek(99);
		player.Time.Should().Be(6);
		player.Seek(double.NaN);
		player.Time.Should().Be(0);
		player.Seek(double.PositiveInfinity);
		player.Time.Should().Be(0);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void NextAndPreviousWalkTheStepEndsAndStopAtTheEnds()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.CanGoNext.Should().BeFalse();
		player.NextStep(Start).Should().BeFalse();
		player.Time.Should().Be(6);

		var visited = new List<double>();
		while (player.PreviousStep(Start))
		{
			visited.Add(player.Time);
		}

		VerifyEquivalent(visited, new List<double> { 4.8, 4, 3.2, 2.4, 1.6, 0.8 });
		player.CurrentStep.Should().Be(0);
		player.CanGoPrevious.Should().BeFalse();
		player.PreviousStep(Start).Should().BeFalse();
		player.NextStep(Start).Should().BeTrue();
		player.CurrentStep.Should().Be(1);
		player.Time.Should().Be(1.6);

		player.Seek(1);
		player.NextStep(Start).Should().BeTrue();
		player.Time.Should().Be(1.6, "next from inside a step goes to that step end");
		player.Seek(1);
		player.PreviousStep(Start).Should().BeTrue();
		player.Time.Should().Be(0.8);
	}

	[VerifyTest]
	public void PlayRunsFromTheStartMovesTheStepOnAndStopsAtTheEndWithoutLoop()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.Play(Start);
		player.IsPlaying.Should().BeTrue();
		player.Time.Should().Be(0);

		var steps = new List<int>();
		for (var ms = 10; ms <= 6000; ms += 10)
		{
			player.Tick(Start + ms / 1000.0);
			if (steps.Count == 0 || steps[^1] != player.CurrentStep)
			{
				steps.Add(player.CurrentStep);
			}

			if (ms == 2500)
			{
				player.CurrentStep.Should().Be(3);
				Near(player.Time, 2.5);
			}
		}

		player.IsPlaying.Should().BeFalse();
		player.CurrentStep.Should().Be(6);
		VerifyEquivalent(steps, new List<int> { 0, 1, 2, 3, 4, 5, 6 });
		player.Tick(Start + 16).Should().Be(6);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void PauseStopsWhereTheCycleIsAndPlayGoesOnFromThere()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.Play(Start);
		player.Pause(Start + 1);

		player.IsPlaying.Should().BeFalse();
		player.CurrentStep.Should().Be(1);
		Near(player.Tick(Start + 6), 1);
		player.Play(Start + 6);
		Near(player.Time, 1);
		player.Tick(Start + 11);
		player.IsPlaying.Should().BeFalse();
		player.CurrentStep.Should().Be(6);
	}

	[VerifyTest]
	public void PlayFromAStepEndMovesOnToTheNextStepAtOnce()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.GoToStep(5);
		player.CurrentStep.Should().Be(5);
		player.Play(Start);
		player.Tick(Start + 0.1);
		player.CurrentStep.Should().Be(6);
		player.IsPlaying.Should().BeTrue();
		player.Tick(Start + 1.2);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void NextAndPreviousPauseAPlayingDiagramOnAStepEnd()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.Play(Start);

		player.NextStep(Start + 1).Should().BeTrue();
		player.IsPlaying.Should().BeFalse();
		player.Time.Should().Be(1.6);
		player.Tick(Start + 11).Should().Be(1.6);
	}

	[VerifyTest]
	public void ALoopRepeatsOnlyAfterPlayAfterItsHold()
	{
		var player = new PlayerTiming(With(Still, autoplay: false, loop: true, hold: 0.8, intro: 0), Start, false, null);
		player.Tick(Start + 60).Should().Be(6);
		player.IsPlaying.Should().BeFalse();

		player.Play(Start + 60);
		player.Tick(Start + 66).Should().Be(6);
		player.IsPlaying.Should().BeTrue("it holds the final state while it loops");
		player.CurrentStep.Should().Be(6);
		player.Tick(Start + 66.799).Should().Be(6);
		player.Tick(Start + 66.8).Should().Be(0);
		player.CurrentStep.Should().Be(0);
		Near(player.Tick(Start + 66.8 + 6.8 * 2 + 1), 1);

		player.Pause(Start + 80.4);
		player.Tick(Start + 140).Should().Be(player.Time);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void PausingDuringTheHoldStopsTheLoopAtTheFinalState()
	{
		var player = new PlayerTiming(With(Still, autoplay: false, loop: true, hold: 2, intro: 0), Start, false, null);
		player.Play(Start);
		player.Pause(Start + 7);

		player.Tick(Start + 67).Should().Be(6);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void AutoplayPlaysFromTheStartAndALoopRepeatsFromTheIntroAfterItsHold()
	{
		var player = new PlayerTiming(Flow, Start, false, null);
		player.IsPlaying.Should().BeTrue();
		player.CurrentStep.Should().Be(0);
		player.Time.Should().Be(0);

		player.Tick(Start + 6).Should().Be(6);
		player.IsPlaying.Should().BeTrue("it holds the final state while it loops");
		player.Tick(Start + 6.799).Should().Be(6);
		player.Tick(Start + 6.8).Should().Be(0.8, "the repeat starts at the end of the intro, without a fade");
		player.CurrentStep.Should().Be(0);
		player.Tick(Start + 6.9);
		player.CurrentStep.Should().Be(1, "the intro step does not play again");
		player.Tick(Start + 12).Should().Be(6);
		player.Tick(Start + 12.8).Should().Be(0.8);
	}

	[VerifyTest]
	public void PausePreviousAndNextWorkOnADiagramThatPlaysOnLoad()
	{
		var player = new PlayerTiming(Flow, Start, false, null);
		player.Pause(Start + 1);
		player.IsPlaying.Should().BeFalse();
		player.CurrentStep.Should().Be(1);
		Near(player.Time, 1);

		player.PreviousStep(Start + 1).Should().BeTrue();
		player.Time.Should().Be(0.8);
		player.NextStep(Start + 1).Should().BeTrue();
		player.Time.Should().Be(1.6);
		player.Play(Start + 1);
		player.NextStep(Start + 1).Should().BeTrue();
		player.IsPlaying.Should().BeFalse();
		player.Time.Should().Be(2.4);
		player.Tick(Start + 11).Should().Be(2.4);
	}

	[VerifyTest]
	public void TheAutoplayArgumentOverridesTheTimeline()
	{
		var paused = new PlayerTiming(Flow, Start, false, false);
		paused.IsPlaying.Should().BeFalse();
		paused.Time.Should().Be(6);

		var playing = new PlayerTiming(Still, Start, false, true);
		playing.IsPlaying.Should().BeTrue();
		playing.CurrentStep.Should().Be(0);
	}

	[VerifyTest]
	public void WithReducedMotionAutoplayStepsFromStepEndToStepEndAndLoopsFromTheIntro()
	{
		var player = new PlayerTiming(Flow, Start, true, null);
		player.IsPlaying.Should().BeTrue();
		player.Time.Should().Be(0.8);

		var seen = new List<double>();
		for (var i = 1; i <= 6; i++)
		{
			seen.Add(player.Tick(Start + i * 0.8));
		}

		VerifyEquivalent(seen, new List<double> { 1.6, 2.4, 3.2, 4, 4.8, 6 });
		player.Tick(Start + 4.8 + 1.2 + 0.799).Should().Be(6, "the last step stays for its duration and the hold");
		player.IsPlaying.Should().BeTrue();
		player.Tick(Start + 4.8 + 1.2 + 0.8).Should().Be(1.6, "the loop starts again after the intro");
		player.CurrentStep.Should().Be(1);
	}

	[VerifyTest]
	public void WithReducedMotionPlayJumpsFromStepEndToStepEnd()
	{
		var player = new PlayerTiming(Still, Start, true, null);
		player.Play(Start);
		player.IsPlaying.Should().BeTrue();

		var seen = new List<double> { player.Time };
		var at = Start;
		foreach (var step in Still.Steps)
		{
			if (step.End == 6)
			{
				break;
			}

			at += step.End - step.Begin;
			seen.Add(player.Tick(at));
		}

		VerifyEquivalent(seen, new List<double>(Ends));
		player.Tick(at + 1.2).Should().Be(6);
		player.IsPlaying.Should().BeFalse();
	}

	[VerifyTest]
	public void WithReducedMotionPlayGoesOnFromTheStepItIsPausedOn()
	{
		var player = new PlayerTiming(With(Still, autoplay: false, loop: true, hold: 1, intro: 0), Start, true, null);
		player.GoToStep(2);
		player.Play(Start);
		player.CurrentStep.Should().Be(3);
		player.Pause(Start);
		player.Time.Should().Be(3.2);
		player.PreviousStep(Start);
		player.Time.Should().Be(2.4);

		player.Play(Start);
		player.Tick(Start + 0.8 * 3 + 1.2);
		player.CurrentStep.Should().Be(6);
		player.IsPlaying.Should().BeTrue();
		player.Tick(Start + 0.8 * 3 + 1.2 + 1).Should().Be(0.8);
		player.CurrentStep.Should().Be(0, "a loop starts again after its hold");
	}

	[VerifyTest]
	public void AChangeOfReducedMotionPauses()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.Play(Start);

		player.SetReducedMotion(true, Start + 1);

		player.ReducedMotion.Should().BeTrue();
		player.IsPlaying.Should().BeFalse();
		Near(player.Time, 1);
		player.SetReducedMotion(true, Start + 2);
		player.ReducedMotion.Should().BeTrue();
	}

	[VerifyTest]
	public void ToggleSwitchesBetweenPlayAndPause()
	{
		var player = new PlayerTiming(Still, Start, false, null);
		player.Toggle(Start);
		player.IsPlaying.Should().BeTrue();
		player.Toggle(Start + 0.5);
		player.IsPlaying.Should().BeFalse();
		Near(player.Time, 0.5);
	}

	[VerifyTest]
	public void ALongFrameCrossesTheEndTheHoldAndTheRepeat()
	{
		var player = new PlayerTiming(Flow, Start, false, null);

		Near(player.Tick(Start + 6 + 0.8 + 1), 1.8);
		player.IsPlaying.Should().BeTrue();
	}

	[VerifyTest]
	public void TheClockDoesNotGoBack()
	{
		var player = new PlayerTiming(Flow, Start, false, null);
		player.Tick(Start + 2);

		Near(player.Tick(Start + 1), 2);
	}

	[VerifyTest]
	public void ALoopWhoseRepeatLastsNoTimeHoldsItsFinalState()
	{
		var timeline = new PlayerTimeline(6, true, true, 0, 5.99995, [new PlayerStep(0, 6), new PlayerStep(6, 6)], [], -1);
		var player = new PlayerTiming(timeline, Start, true, null);

		player.Tick(Start + 60).Should().Be(6);
		player.IsPlaying.Should().BeTrue();
	}

	[VerifyTest]
	public void ChoosingAnEndingKeepsTheSharedStepsAndPlaysOn()
	{
		var shared = new PlayerStep[] { new(0, 1), new(1, 2) };
		var endings = new PlayerEnding[] { new("ok", 2), new("fail", 2) };
		var ok = new PlayerTimeline(3, true, false, 0, 0, [shared[0], shared[1], new PlayerStep(2, 3)], endings, 0);
		var fail = new PlayerTimeline(5, true, false, 0, 0, [shared[0], shared[1], new PlayerStep(2, 3), new PlayerStep(3, 5)], endings, 1);

		var player = new PlayerTiming(ok, Start, false, null);
		player.ChooseEnding(fail, Start + 1.5);
		player.Timeline.Should().BeSameAs(fail);
		Near(player.Time, 1.5);
		player.IsPlaying.Should().BeTrue();
		Near(player.Tick(Start + 4), 4);

		player.ChooseEnding(ok, Start + 4);
		player.Time.Should().Be(2, "a time past the shared steps goes to their end");

		player.Seek(3);
		player.ChooseEnding(fail, Start + 4);
		player.Time.Should().Be(5, "paused at the end, it shows the end of the new ending");
		player.IsPlaying.Should().BeFalse();
	}
}
