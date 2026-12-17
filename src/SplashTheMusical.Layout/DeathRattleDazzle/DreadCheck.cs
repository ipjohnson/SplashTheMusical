namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Lets the host stop a layout part way. The engine calls <see cref="Tick"/> once per iteration of the loops of its
/// stages whose length grows with the graph, and <see cref="Now"/> between its stages. The forest test, a few passes
/// over the nodes and edges, runs between two calls of <see cref="Now"/>. The host's callback throws to stop the layout,
/// such as when a token is cancelled or a deadline has passed. A layout gives the same result with any check that does
/// not throw, because the check reads nothing of the layout and the layout reads nothing of the check.
/// </summary>
/// <remarks>
/// It is the layout project's <c>LayoutCheck</c> in this folder, because InauguralSwim transpiles the folder as a unit
/// of its own and the unit names no type outside it. The design is our own. No paper is behind it. One instance serves
/// one layout at a time on one thread.
/// </remarks>
internal sealed class DreadCheck
{
	/// <summary>The ticks between two calls of the callback, so that a hot loop pays an increment and a compare.</summary>
	public const int Interval = 1024;

	private readonly Action? _callback;

	private int _ticks;

	/// <param name="callback">Throws to stop the layout, or null for no check.</param>
	public DreadCheck(Action? callback)
	{
		_callback = callback;
	}

	/// <summary>Counts one iteration, and calls the callback on every <see cref="Interval"/>th.</summary>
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
