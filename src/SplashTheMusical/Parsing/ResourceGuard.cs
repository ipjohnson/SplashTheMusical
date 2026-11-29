using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Enforces <see cref="ResourceLimits"/> during one call. A parser creates it with <see cref="Start(ReadOnlySpan{char}, DiagramParseContext)"/>
/// and calls <see cref="Statement"/> after each statement, so the limits cost a few comparisons per statement.
/// </summary>
internal struct ResourceGuard
{
	private readonly ResourceLimits _limits;
	private readonly Checkpoint _checkpoint;
	private int _statements;

	private ResourceGuard(ResourceLimits limits, Checkpoint checkpoint)
	{
		_limits = limits;
		_checkpoint = checkpoint;
	}

	public readonly ResourceLimits Limits => _limits;

	public readonly Checkpoint Checkpoint => _checkpoint;

	/// <summary>Checks <see cref="ResourceLimits.MaxInputLength"/>, and takes the context's limits and <see cref="DiagramParseContext.Checkpoint"/>.</summary>
	public static ResourceGuard Start(ReadOnlySpan<char> source, DiagramParseContext context) =>
		Start(source, context.Limits, context.Checkpoint);

	/// <summary>Checks <see cref="ResourceLimits.MaxInputLength"/> and starts the deadline, with no token.</summary>
	public static ResourceGuard Start(ReadOnlySpan<char> source, ResourceLimits limits) =>
		Start(source, limits, Checkpoint.Start(limits, CancellationToken.None));

	/// <summary>Checks <see cref="ResourceLimits.MaxInputLength"/>.</summary>
	public static ResourceGuard Start(ReadOnlySpan<char> source, ResourceLimits limits, Checkpoint checkpoint)
	{
		if (source.Length > limits.MaxInputLength)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxInputLength), source.Length, limits.MaxInputLength);
		}

		return new ResourceGuard(limits, checkpoint);
	}

	/// <summary>
	/// Counts one statement and checks <see cref="ResourceLimits.MaxLines"/>, <see cref="ResourceLimits.MaxLineLength"/>
	/// for the lines the cursor has reached, and the <see cref="Checkpoint"/>.
	/// </summary>
	public void Statement(scoped in SourceCursor cursor)
	{
		_statements++;
		if (_statements > _limits.MaxLines)
		{
			throw Exceeded(nameof(ResourceLimits.MaxLines), _statements, _limits.MaxLines, cursor);
		}

		var longestLine = cursor.LongestLine;
		if (longestLine > _limits.MaxLineLength)
		{
			throw Exceeded(nameof(ResourceLimits.MaxLineLength), longestLine, _limits.MaxLineLength, cursor);
		}

		_checkpoint.Check(cursor.Line, cursor.Column);
	}

	public readonly void Elements(int count, scoped in SourceCursor cursor)
	{
		if (count > _limits.MaxElements)
		{
			throw Exceeded(nameof(ResourceLimits.MaxElements), count, _limits.MaxElements, cursor);
		}
	}

	public readonly void Depth(int depth, scoped in SourceCursor cursor)
	{
		if (depth > _limits.MaxRecursionDepth)
		{
			throw Exceeded(nameof(ResourceLimits.MaxRecursionDepth), depth, _limits.MaxRecursionDepth, cursor);
		}
	}

	public static void NodesAfterLayout(long count, ResourceLimits limits)
	{
		if (count > limits.MaxNodesAfterLayout)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxNodesAfterLayout), count, limits.MaxNodesAfterLayout);
		}
	}

	public static void OutputLength(long length, ResourceLimits limits)
	{
		if (length > limits.MaxOutputLength)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxOutputLength), length, limits.MaxOutputLength);
		}
	}

	private static MermaidResourceLimitException Exceeded(string name, long observed, long limit, scoped in SourceCursor cursor) =>
		new(name, observed, limit, cursor.Line, cursor.Column);
}
