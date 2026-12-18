namespace SplashTheMusical;

/// <summary>
/// Limits on the work one call does for one diagram. Every limit is on by default, with values well above any realistic
/// diagram. A call that exceeds one throws <see cref="MermaidResourceLimitException"/>, except the limits of an animation
/// block, which drop the block with a problem. The other defaults are Mermaider's.
/// </summary>
public sealed record ResourceLimits
{
	/// <summary>The most characters of source accepted. Default: 512 K.</summary>
	public int MaxInputLength { get; init; } = 512 * 1024;

	/// <summary>
	/// The most statements in a diagram. With one statement per line, this is the number of non-blank, non-comment lines.
	/// Default: 10,000.
	/// </summary>
	public int MaxLines { get; init; } = 10_000;

	/// <summary>The most characters on one line, without its line break. Default: 8,000.</summary>
	public int MaxLineLength { get; init; } = 8_000;

	/// <summary>The most parsed elements, such as nodes and edges, in a diagram. Default: 5,000.</summary>
	public int MaxElements { get; init; } = 5_000;

	/// <summary>
	/// The most nodes of the dagre layouts of one render, with the dummy nodes of long edges and the border nodes of
	/// clusters the layout adds, summed over the graph and its extracted subgraphs. It is checked before each graph's
	/// ordering phase. Default: 20,000.
	/// </summary>
	public int MaxNodesAfterLayout { get; init; } = 20_000;

	/// <summary>The deepest nesting a parser or a tree renderer follows. Default: 64.</summary>
	public int MaxRecursionDepth { get; init; } = 64;

	/// <summary>The most characters of SVG output. Default: 8 M.</summary>
	public int MaxOutputLength { get; init; } = 8 * 1024 * 1024;

	/// <summary>
	/// The most tracks of an animation block. A block past it is still, with an
	/// <see cref="Animations.AnimationProblemCode.LimitExceeded"/> problem. Default: 1,000.
	/// </summary>
	public int MaxAnimationTracks { get; init; } = 1_000;

	/// <summary>The most keyframes and marks of an animation block, counted together. Default: 10,000.</summary>
	public int MaxAnimationKeyframes { get; init; } = 10_000;

	/// <summary>The longest cycle of an animation. Default: 1 hour.</summary>
	public TimeSpan MaxAnimationDuration { get; init; } = TimeSpan.FromHours(1);

	/// <summary>
	/// The time budget for parsing, layout and rendering. It is cooperative and checked wherever the call's
	/// <see cref="CancellationToken"/> is: once per parsed statement, front matter entry and directive, before each node
	/// and edge a layout measures, every 1,024 iterations of the dagre port's loops over the graph, before each word a
	/// label wraps at, and before each element a renderer draws. <c>RenderSvg</c> of a source gives the parse and the
	/// render one budget. A call past it throws <see cref="MermaidResourceLimitException"/>. <c>null</c> turns it off.
	/// Default: 5 seconds.
	/// </summary>
	public TimeSpan? RenderDeadline { get; init; } = TimeSpan.FromSeconds(5);

	/// <summary>The clock <see cref="RenderDeadline"/> is measured with.</summary>
	public TimeProvider TimeProvider { get; init; } = TimeProvider.System;

	public static ResourceLimits Default { get; } = new();

	/// <summary>No limits. Use it only for trusted input.</summary>
	public static ResourceLimits Unlimited { get; } = BuildUnlimited();

	private static ResourceLimits BuildUnlimited()
	{
		return new ResourceLimits
		{
			MaxInputLength = int.MaxValue,
			MaxLines = int.MaxValue,
			MaxLineLength = int.MaxValue,
			MaxElements = int.MaxValue,
			MaxNodesAfterLayout = int.MaxValue,
			MaxRecursionDepth = int.MaxValue,
			MaxOutputLength = int.MaxValue,
			MaxAnimationTracks = int.MaxValue,
			MaxAnimationKeyframes = int.MaxValue,
			MaxAnimationDuration = TimeSpan.MaxValue,
			RenderDeadline = null,
		};
	}
}
