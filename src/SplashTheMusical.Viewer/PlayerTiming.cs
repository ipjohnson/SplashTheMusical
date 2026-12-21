namespace SplashTheMusical.Viewer;

/// <summary>
/// The state of an animation's playback: the time of the cycle to show, whether it plays and the current step, as
/// docs/animation.md's "Playing, pausing and stepping" sets out and the site's <c>controller.js</c> does. It has no
/// clock. Each call that depends on time takes <c>now</c>, the viewer's clock in seconds, which never goes back, and
/// first moves the playback on to it.
/// </summary>
/// <remarks>
/// It starts paused at the final state, and plays from 0 at once when the timeline's <see cref="PlayerTimeline.Autoplay"/>
/// or the constructor's <c>autoplay</c> says. At the end of the cycle a loop holds the final state for
/// <see cref="PlayerTimeline.Hold"/> and plays on from <see cref="PlayerTimeline.Intro"/>, and a timeline without loop
/// stops. With reduced motion, playing jumps from step end to step end, holding each step for its duration, and a loop
/// holds the last step for the hold and goes on at the end of the first step after the intro.
/// </remarks>
public sealed class PlayerTiming
{
	/// <summary>
	/// The seconds within which two times are the same, as <c>controller.js</c> has it, because the stylesheet output's
	/// keyframes are at a millionth under their time.
	/// </summary>
	public const double Epsilon = 1e-4;

	private PlayerTimeline _timeline;
	private PlayerPhase _phase;
	private double _now;
	private double _time;
	// Running plays from the cycle's time _from at the clock's _since. Showing shows the step _shown. Showing and Holding
	// end at the clock's _until.
	private double _from;
	private double _since;
	private double _until;
	private int _shown;

	/// <param name="now">The viewer's clock when the diagram is shown.</param>
	/// <param name="reducedMotion">Whether to step without motion.</param>
	/// <param name="autoplay">Whether to play at once, or <c>null</c> for the timeline's <see cref="PlayerTimeline.Autoplay"/>.</param>
	public PlayerTiming(PlayerTimeline timeline, double now, bool reducedMotion, bool? autoplay)
	{
		_timeline = timeline;
		_now = now;
		_time = timeline.Duration;
		ReducedMotion = reducedMotion;
		if (autoplay ?? timeline.Autoplay)
		{
			Play(now);
		}
	}

	public PlayerTimeline Timeline => _timeline;

	/// <summary>Whether it plays, which it does also while a loop holds its final state.</summary>
	public bool IsPlaying => _phase != PlayerPhase.Paused;

	/// <summary>Whether it steps without motion.</summary>
	public bool ReducedMotion { get; private set; }

	/// <summary>The time of the cycle to show, in seconds, as of the last call.</summary>
	public double Time => _time;

	/// <summary>The index of the current step, from 0, as of the last call.</summary>
	public int CurrentStep => _timeline.StepAt(_time);

	/// <summary>Whether a step ends before <see cref="Time"/>, so <see cref="PreviousStep"/> moves.</summary>
	public bool CanGoPrevious => PreviousEnd(_time) >= 0;

	/// <summary>Whether a step ends after <see cref="Time"/>, so <see cref="NextStep"/> moves.</summary>
	public bool CanGoNext => NextEnd(_time) >= 0;

	/// <summary>Moves the playback on to <paramref name="now"/> and gives the time of the cycle to show at that frame.</summary>
	public double Tick(double now)
	{
		Advance(now);
		return _time;
	}

	/// <summary>Plays from the current time, or from 0 when the cycle is at its end.</summary>
	public void Play(double now)
	{
		Advance(now);
		if (IsPlaying)
		{
			return;
		}

		var time = _time >= _timeline.Duration - Epsilon ? 0 : _time;
		if (ReducedMotion)
		{
			Show(ReducedStart(time), _now);
		}
		else
		{
			Run(time, _now);
		}
	}

	/// <summary>Stops where the cycle is.</summary>
	public void Pause(double now)
	{
		Advance(now);
		_phase = PlayerPhase.Paused;
	}

	/// <summary>Plays when paused and pauses when playing.</summary>
	public void Toggle(double now)
	{
		Advance(now);
		if (IsPlaying)
		{
			Pause(now);
		}
		else
		{
			Play(now);
		}
	}

	/// <summary>Shows the time of the cycle, held to the cycle, paused. A time that is not a number, or is infinite, is 0.</summary>
	public void Seek(double time)
	{
		var t = double.IsNaN(time) || double.IsInfinity(time) ? 0 : time;
		_phase = PlayerPhase.Paused;
		_time = Math.Min(Math.Max(t, 0), _timeline.Duration);
	}

	/// <summary>Seeks to the end of the step and pauses. An index that is not a step's changes nothing.</summary>
	public void GoToStep(int index)
	{
		if (index >= 0 && index < _timeline.Steps.Count)
		{
			Seek(_timeline.Steps[index].End);
		}
	}

	/// <summary>Seeks to the first step end after the current time and pauses, or gives <c>false</c> and changes nothing when no step ends after it.</summary>
	public bool NextStep(double now)
	{
		Advance(now);
		var index = NextEnd(_time);
		if (index < 0)
		{
			return false;
		}

		Seek(_timeline.Steps[index].End);
		return true;
	}

	/// <summary>Seeks to the last step end before the current time and pauses, or gives <c>false</c> and changes nothing when no step ends before it.</summary>
	public bool PreviousStep(double now)
	{
		Advance(now);
		var index = PreviousEnd(_time);
		if (index < 0)
		{
			return false;
		}

		Seek(_timeline.Steps[index].End);
		return true;
	}

	/// <summary>Steps with or without motion from now on. A change pauses a diagram that plays.</summary>
	public void SetReducedMotion(bool value, double now)
	{
		if (value == ReducedMotion)
		{
			return;
		}

		Pause(now);
		ReducedMotion = value;
	}

	/// <summary>
	/// Plays another ending of the same animation, the timeline of its manifest. Paused at the end of the cycle, it shows
	/// the end of the new one. Otherwise a time among the steps every ending shares stays, and a later one goes to their
	/// end, the ending's <see cref="PlayerEnding.Begin"/>. A diagram that plays goes on playing.
	/// </summary>
	public void ChooseEnding(PlayerTimeline ending, double now)
	{
		Advance(now);
		var playing = IsPlaying;
		var atEnd = !playing && _time >= _timeline.Duration - Epsilon;
		var shared = ending.Ending >= 0 ? ending.Endings[ending.Ending].Begin : 0;
		_timeline = ending;
		_phase = PlayerPhase.Paused;
		_time = atEnd ? ending.Duration : Math.Min(Math.Min(_time, shared), ending.Duration);
		if (playing)
		{
			if (ReducedMotion)
			{
				Show(ReducedStart(_time), _now);
			}
			else
			{
				Run(_time, _now);
			}
		}
	}

	private void Advance(double now)
	{
		if (now > _now)
		{
			_now = now;
		}

		var restarted = double.NaN;
		while (true)
		{
			switch (_phase)
			{
				case PlayerPhase.Running:
					{
						var time = _from + (_now - _since);
						if (time < _timeline.Duration)
						{
							_time = time;
							return;
						}

						Finish(_since + (_timeline.Duration - _from));
						break;
					}
				case PlayerPhase.Showing:
					if (_now < _until)
					{
						return;
					}

					if (_shown + 1 < _timeline.Steps.Count)
					{
						Show(_shown + 1, _until);
					}
					else
					{
						Finish(_until);
					}

					break;
				case PlayerPhase.Holding:
					// A loop whose repeat lasts no time would restart at the same instant for ever, so it holds instead.
					if (_now < _until || _until == restarted)
					{
						return;
					}

					restarted = _until;
					if (ReducedMotion)
					{
						Show(LoopStart(), _until);
					}
					else
					{
						Run(_timeline.Intro, _until);
					}

					break;
				default:
					return;
			}
		}
	}

	private void Run(double time, double at)
	{
		_phase = PlayerPhase.Running;
		_from = time;
		_since = at;
		_time = time;
	}

	private void Show(int index, double at)
	{
		var step = _timeline.Steps[index];
		_phase = PlayerPhase.Showing;
		_shown = index;
		_time = step.End;
		_until = at + (step.End - step.Begin);
	}

	private void Finish(double at)
	{
		_time = _timeline.Duration;
		if (_timeline.Loop)
		{
			_phase = PlayerPhase.Holding;
			_until = at + _timeline.Hold;
		}
		else
		{
			_phase = PlayerPhase.Paused;
		}
	}

	// The step reduced motion plays from: the first, from 0, and otherwise the first that ends after the time.
	private int ReducedStart(double time)
	{
		if (time <= Epsilon)
		{
			return 0;
		}

		var index = NextEnd(time);
		return index < 0 ? 0 : index;
	}

	// The first step after the intro, which a loop with reduced motion goes on at.
	private int LoopStart()
	{
		var steps = _timeline.Steps;
		for (var i = 0; i < steps.Count; i++)
		{
			if (steps[i].Begin >= _timeline.Intro - Epsilon)
			{
				return i;
			}
		}

		return 0;
	}

	private int NextEnd(double time)
	{
		var steps = _timeline.Steps;
		for (var i = 0; i < steps.Count; i++)
		{
			if (steps[i].End > time + Epsilon)
			{
				return i;
			}
		}

		return -1;
	}

	private int PreviousEnd(double time)
	{
		var steps = _timeline.Steps;
		for (var i = steps.Count - 1; i >= 0; i--)
		{
			if (steps[i].End < time - Epsilon)
			{
				return i;
			}
		}

		return -1;
	}

	private enum PlayerPhase
	{
		Paused,
		Running,
		Showing,
		Holding,
	}
}
