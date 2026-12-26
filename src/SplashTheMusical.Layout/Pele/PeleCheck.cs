namespace SplashTheMusical.Layout.Pele;

/// <summary>
/// Lets the host stop a layout part way. The engine calls <see cref="Tick"/> once for each rank of each sweep of its
/// order stage, and <see cref="Now"/> between its stages and before each level. The host's callback throws to stop
/// the layout, such as when a token is cancelled or a deadline has passed. A layout gives the same result with any
/// check that does not throw, because the check reads nothing of the layout and the layout reads nothing of the check.
/// </summary>
/// <remarks>
/// It is <c>DreadCheck</c> of DeathRattleDazzle in this folder, because InauguralSwim transpiles the folder as a unit of
/// its own. The design is our own. One instance serves one layout at a time on one thread.
/// </remarks>
internal sealed class PeleCheck
{
	/// <summary>The ticks between two calls of the callback.</summary>
	public const int Interval = 256;

	private readonly Action? _callback;

	private int _ticks;

	/// <param name="callback">Throws to stop the layout, or null for no check.</param>
	public PeleCheck(Action? callback)
	{
		_callback = callback;
	}

	/// <summary>Counts one step, and calls the callback on every <see cref="Interval"/>th.</summary>
	public void Tick()
	{
		if (_callback != null)
		{
			_ticks++;
			if (_ticks >= Interval)
			{
				_ticks = 0;
				_callback.Invoke();
			}
		}
	}

	/// <summary>Calls the callback now.</summary>
	public void Now()
	{
		if (_callback != null)
		{
			_ticks = 0;
			_callback.Invoke();
		}
	}
}
