using InauguralSwim;
using SplashTheMusical.Rendering;

namespace SplashTheMusical;

/// <summary>
/// The one place <see cref="Mermaid"/> keeps buffers between calls: the output buffer of the overloads that return a
/// string, the SVG writer's stacks, the builder of edge paths and the graph layout's buffers. Each render takes one set
/// of them and gives it back when it ends, so a render that follows another allocates little more than what it returns.
/// </summary>
/// <remarks>
/// <para>
/// An instance is safe on any number of threads. It keeps at most <see cref="MaxRetained"/> sets, so many renders at
/// once take new ones and the pool keeps no more than that afterwards. A set that holds more than
/// <see cref="MaxRetainedBytes"/> when it comes back goes back to the size of a new one first, so one large diagram does
/// not make the pool hold a large buffer.
/// </para>
/// <para>
/// A render that throws does not give its set back, since it may have stopped half way. What a render returns, the SVG
/// string or the document, is a copy, so nothing a host keeps points into a buffer of the pool. The buffers hold
/// nothing of a diagram once they are back.
/// </para>
/// </remarks>
public sealed class MermaidBufferPool
{
	/// <summary>The default of <see cref="MaxRetainedBytes"/>: 1 MiB.</summary>
	public const long DefaultMaxRetainedBytes = 1 << 20;

	private readonly RenderScratch?[] _retained;

	/// <param name="maxRetained">
	/// How many sets of buffers the pool keeps, 0 for none. Default: <see cref="Environment.ProcessorCount"/>, enough for
	/// one render on each core.
	/// </param>
	/// <param name="maxRetainedBytes">The most a set may hold when it comes back before it is cut back to a new one's size.</param>
	public MermaidBufferPool(int? maxRetained = null, long maxRetainedBytes = DefaultMaxRetainedBytes)
	{
		var retained = maxRetained ?? ProcessorCount();
		ArgumentOutOfRangeException.ThrowIfNegative(retained, nameof(maxRetained));
		ArgumentOutOfRangeException.ThrowIfNegative(maxRetainedBytes);
		_retained = new RenderScratch?[retained];
		MaxRetainedBytes = maxRetainedBytes;
	}

	// A JavaScript or Dart host renders one diagram at a time on its thread, so it keeps one set.
	[Bind("ts", "1")]
	[Bind("dart", "1")]
	[Bind("java", "Runtime.getRuntime().availableProcessors()")]
	private static int ProcessorCount() => Environment.ProcessorCount;

	/// <summary>A pool that keeps nothing: every render makes its buffers and leaves them to the garbage collector.</summary>
	public static MermaidBufferPool None { get; } = new(0, 0);

	/// <summary>How many sets of buffers the pool keeps at most.</summary>
	public int MaxRetained => _retained.Length;

	/// <summary>The most a set of buffers may hold when it comes back before it is cut back to a new one's size.</summary>
	public long MaxRetainedBytes { get; }

	/// <summary>How many sets the pool holds now.</summary>
	internal int Count
	{
		get
		{
			var count = 0;
			for (var i = 0; i < _retained.Length; i++)
			{
				if (Volatile.Read(ref _retained[i]) is not null)
				{
					count++;
				}
			}

			return count;
		}
	}

	/// <summary>A set of buffers for one call: one the pool kept, or a new one.</summary>
	internal RenderScratch Rent()
	{
		for (var i = 0; i < _retained.Length; i++)
		{
			if (Interlocked.Exchange(ref _retained[i], null) is { } scratch)
			{
				return scratch;
			}
		}

		return new RenderScratch();
	}

	/// <summary>
	/// Takes back the set of a call that ended without an exception. It lets go of what the call wrote, is cut back when
	/// it holds more than <see cref="MaxRetainedBytes"/>, and is dropped when the pool is full.
	/// </summary>
	internal void Return(RenderScratch scratch)
	{
		if (_retained.Length == 0)
		{
			return;
		}

		scratch.Release();
		if (scratch.RetainedBytes > MaxRetainedBytes)
		{
			scratch.Trim();
		}

		for (var i = 0; i < _retained.Length; i++)
		{
			if (Interlocked.CompareExchange(ref _retained[i], scratch, null) is null)
			{
				return;
			}
		}
	}
}
