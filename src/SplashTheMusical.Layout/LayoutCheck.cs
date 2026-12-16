namespace SplashTheMusical.Layout;

/// <summary>
/// Lets the host stop a layout part way. The layout calls <see cref="Tick"/> once per iteration of each loop whose
/// length grows with the graph, and <see cref="Now"/> between its phases. The host's callback throws to stop it, such as
/// when a token is cancelled or a deadline has passed. A layout gives the same result with any check that does not
/// throw. One instance serves one layout on one thread.
/// </summary>
internal sealed class LayoutCheck
{
	/// <summary>The ticks between two calls of the callback, so that a hot loop pays an increment and a compare.</summary>
	public const int Interval = 1024;

	private readonly Action? _check;
	private readonly Action<int>? _nodesAfterNormalize;
	private int _ticks;

	/// <param name="check">Throws to stop the layout, or <c>null</c> for no check.</param>
	/// <param name="nodesAfterNormalize">
	/// Gets the node count of each dagre graph once <c>normalize.run</c> has added its dummy nodes and
	/// <c>addBorderSegments</c> its border nodes, and throws to stop the layout. <c>null</c> for no limit.
	/// </param>
	public LayoutCheck(Action? check, Action<int>? nodesAfterNormalize = null)
	{
		_check = check;
		_nodesAfterNormalize = nodesAfterNormalize;
	}

	/// <summary>Checks nothing.</summary>
	public static LayoutCheck None { get; } = new(null);

	/// <summary>Counts one iteration, and calls the callback on every <see cref="Interval"/>th.</summary>
	public void Tick()
	{
		if (_check is not null && ++_ticks >= Interval)
		{
			_ticks = 0;
			_check();
		}
	}

	/// <summary>Calls the callback now.</summary>
	public void Now()
	{
		if (_check is not null)
		{
			_ticks = 0;
			_check();
		}
	}

	public void NodesAfterNormalize(int count)
	{
		if (_nodesAfterNormalize is not null)
		{
			_nodesAfterNormalize(count);
		}
	}
}
