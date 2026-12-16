namespace SplashTheMusical.Layout.Dread;

/// <summary>
/// The buffers the dread engine uses again from one layout to the next, among them the <see cref="DreadResult"/> it
/// fills. A caller that lays out many graphs passes one instance to each layout, and the result of a layout stays valid
/// until the next layout starts with the same instance or <see cref="Release"/> is called.
/// </summary>
/// <remarks>
/// <para>
/// One instance serves one layout at a time on one thread, so the engine keeps no state of its own. A layout gives the
/// same result with a new instance as with one used before, because each layout starts by clearing what it reads.
/// </para>
/// <para>
/// It offers what the layout project's engine scratch interface asks of a scratch, a size, whether it holds a graph and
/// a release, without naming that interface, because InauguralSwim transpiles this folder as a unit of its own. Code
/// outside the folder adapts it. The design is our own.
/// </para>
/// </remarks>
internal sealed class DreadScratch
{
	private readonly DreadResult _result = new();

	/// <summary>The forest test's buffers and its last finding.</summary>
	public DreadForest Forest { get; } = new();

	/// <summary>The tree path's buffers.</summary>
	public DreadTree Tree { get; } = new();

	/// <summary>What the buffers hold room for, counted in doubles, ints and bools.</summary>
	public long Size => _result.Size + Forest.Size + Tree.Size;

	/// <summary>Whether the buffers hold nothing of a graph, as a new instance and <see cref="Release"/> leave them.</summary>
	public bool HoldsNoGraph =>
		_result.NodeCount == 0 && _result.EdgeCount == 0 && _result.GroupCount == 0 && _result.PointCount == 0;

	/// <summary>Starts a layout of <paramref name="input"/>: gives the result, empty and sized to the graph.</summary>
	public DreadResult Start(DreadInput input)
	{
		_result.Reset(input.NodeCount, input.EdgeCount, input.GroupCount);
		return _result;
	}

	/// <summary>Empties the buffers and keeps their room.</summary>
	public void Release() => _result.Reset(0, 0, 0);
}
