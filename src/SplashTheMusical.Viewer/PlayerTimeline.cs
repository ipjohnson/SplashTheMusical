using SplashTheMusical.Animations;

namespace SplashTheMusical.Viewer;

/// <summary>One step of a <see cref="PlayerTimeline"/>, its begin and its end in seconds from the start of the cycle.</summary>
public sealed record PlayerStep(double Begin, double End);

/// <summary>One ending of an animation with endings: its name and the end of the steps every ending shares, in seconds.</summary>
public sealed record PlayerEnding(string Name, double Begin);

/// <summary>
/// What a <see cref="PlayerTiming"/> plays: the members of the manifest of <see cref="AnimatedSvg"/>, or of the
/// stylesheet output's <c>metadata</c> element, that time the playback. A host that reads the JSON gives them to the
/// constructor, and one with the render gives it to <see cref="FromAnimation"/>.
/// </summary>
public sealed class PlayerTimeline
{
	/// <summary>
	/// Reads the members as the site's controller reads the <c>metadata</c> element: a <paramref name="hold"/> that is not
	/// a positive number is 0, and an <paramref name="intro"/> outside the cycle is 0.
	/// </summary>
	/// <param name="ending">The index in <paramref name="endings"/> of the ending the steps play, or -1 without endings.</param>
	/// <exception cref="ArgumentException">
	/// The duration is not a positive number, there is no step, or a step ends before it begins, begins before the step
	/// before it ends, or ends after the cycle.
	/// </exception>
	public PlayerTimeline(double duration, bool autoplay, bool loop, double hold, double intro, IReadOnlyList<PlayerStep> steps, IReadOnlyList<PlayerEnding> endings, int ending)
	{
		if (!(duration > 0) || double.IsInfinity(duration))
		{
			throw new ArgumentException($"The duration must be a positive number of seconds, and it is {duration}.", nameof(duration));
		}

		if (steps.Count == 0)
		{
			throw new ArgumentException("A timeline has at least one step.", nameof(steps));
		}

		var copy = new PlayerStep[steps.Count];
		for (var i = 0; i < copy.Length; i++)
		{
			var step = steps[i];
			if (!(step.End >= step.Begin) || step.End > duration + PlayerTiming.Epsilon || (i > 0 && step.Begin < copy[i - 1].End - PlayerTiming.Epsilon))
			{
				throw new ArgumentException($"Step {i} runs from {step.Begin} to {step.End}, which is not in time order within a cycle of {duration}.", nameof(steps));
			}

			copy[i] = step;
		}

		var endingCopy = new PlayerEnding[endings.Count];
		for (var i = 0; i < endingCopy.Length; i++)
		{
			endingCopy[i] = endings[i];
		}

		Duration = duration;
		Autoplay = autoplay;
		Loop = loop;
		Hold = hold > 0 && !double.IsInfinity(hold) ? hold : 0;
		Intro = intro > 0 && intro < duration ? intro : 0;
		Steps = copy;
		Endings = endingCopy;
		Ending = ending >= 0 && ending < endingCopy.Length ? ending : -1;
	}

	/// <summary>The cycle's length in seconds.</summary>
	public double Duration { get; }

	/// <summary>Whether the diagram plays from 0 when it is shown, or starts paused at its final state.</summary>
	public bool Autoplay { get; }

	/// <summary>Whether the cycle repeats from <see cref="Intro"/> after its final state has stayed for <see cref="Hold"/>.</summary>
	public bool Loop { get; }

	/// <summary>The seconds the final state stays before a loop repeats.</summary>
	public double Hold { get; }

	/// <summary>The end of the steps that play once, before the ones a loop repeats, or 0.</summary>
	public double Intro { get; }

	/// <summary>The steps in time order, at least one.</summary>
	public IReadOnlyList<PlayerStep> Steps { get; }

	/// <summary>Every ending in source order, or none for an animation without endings.</summary>
	public IReadOnlyList<PlayerEnding> Endings { get; }

	/// <summary>The index in <see cref="Endings"/> of the ending this timeline plays, or -1.</summary>
	public int Ending { get; }

	/// <summary>
	/// The timeline of a render's animation. <paramref name="autoplay"/> is the render's
	/// <see cref="AnimationOptions.Autoplay"/>, which the manifest's <c>autoplay</c> holds. The timeline of another
	/// ending is that of its <see cref="AnimatedEnding.Svg"/>.
	/// </summary>
	/// <exception cref="ArgumentException">The animation has no step.</exception>
	public static PlayerTimeline FromAnimation(AnimatedSvg animated, bool autoplay)
	{
		var model = animated.Animation;
		var steps = new PlayerStep[model.Steps.Count];
		for (var i = 0; i < steps.Length; i++)
		{
			steps[i] = new PlayerStep(model.Steps[i].Begin.TotalSeconds, model.Steps[i].End.TotalSeconds);
		}

		var endings = new PlayerEnding[animated.Endings.Count];
		var ending = -1;
		for (var i = 0; i < endings.Length; i++)
		{
			var each = animated.Endings[i];
			endings[i] = new PlayerEnding(each.Name, each.Begin.TotalSeconds);
			if (ReferenceEquals(each.Svg, animated))
			{
				ending = i;
			}
		}

		return new PlayerTimeline(model.Duration.TotalSeconds, autoplay, model.Loop, model.Hold.TotalSeconds, model.Intro.TotalSeconds, steps, endings, ending);
	}

	/// <summary>
	/// The index of the step a time of the cycle is in: the first step whose end is at least the time. A step's end
	/// belongs to it, so a seek to a step's end shows that step. A time after the last step's end is in the last step.
	/// </summary>
	public int StepAt(double time)
	{
		for (var i = 0; i < Steps.Count; i++)
		{
			if (time <= Steps[i].End + PlayerTiming.Epsilon)
			{
				return i;
			}
		}

		return Steps.Count - 1;
	}
}
