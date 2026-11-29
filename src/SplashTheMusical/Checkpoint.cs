using System.Diagnostics.CodeAnalysis;

namespace SplashTheMusical;

/// <summary>
/// Stops one call when its <see cref="CancellationToken"/> is cancelled or its <see cref="ResourceLimits.RenderDeadline"/>
/// has passed. <see cref="Start"/> starts the deadline, and the work calls <see cref="Check"/> between its steps. The
/// default value checks nothing.
/// </summary>
internal readonly struct Checkpoint
{
	private readonly TimeProvider? _clock;
	private readonly TimeSpan _deadline;
	private readonly long _startTimestamp;

	private Checkpoint(TimeProvider? clock, TimeSpan deadline, long startTimestamp, CancellationToken cancellationToken)
	{
		_clock = clock;
		_deadline = deadline;
		_startTimestamp = startTimestamp;
		CancellationToken = cancellationToken;
	}

	public CancellationToken CancellationToken { get; }

	/// <summary>Whether <see cref="Check"/> can throw: the token can be cancelled or the deadline is on.</summary>
	public bool IsActive => CancellationToken.CanBeCanceled || _clock is not null;

	public static Checkpoint Start(ResourceLimits limits, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(limits);
		return limits.RenderDeadline is { } deadline
			? new Checkpoint(limits.TimeProvider, deadline, limits.TimeProvider.GetTimestamp(), cancellationToken)
			: new Checkpoint(null, default, 0, cancellationToken);
	}

	/// <summary>
	/// Throws <see cref="OperationCanceledException"/> when the token is cancelled, then
	/// <see cref="MermaidResourceLimitException"/> when the deadline has passed. <paramref name="line"/> and
	/// <paramref name="column"/> are the 1-based position the exception reports, or 0 when the work has none.
	/// </summary>
	public void Check(int line = 0, int column = 0)
	{
		if (CancellationToken.IsCancellationRequested)
		{
			ThrowCancelled(CancellationToken);
		}

		if (_clock is not null)
		{
			var elapsed = _clock.GetElapsedTime(_startTimestamp);
			if (elapsed > _deadline)
			{
				ThrowPastDeadline(elapsed, _deadline, line, column);
			}
		}
	}

	[DoesNotReturn]
	private static void ThrowCancelled(CancellationToken cancellationToken) =>
		throw new OperationCanceledException(cancellationToken);

	[DoesNotReturn]
	private static void ThrowPastDeadline(TimeSpan elapsed, TimeSpan deadline, int line, int column) =>
		throw new MermaidResourceLimitException(
			nameof(ResourceLimits.RenderDeadline),
			(long)elapsed.TotalMilliseconds,
			(long)deadline.TotalMilliseconds,
			line,
			column);
}
