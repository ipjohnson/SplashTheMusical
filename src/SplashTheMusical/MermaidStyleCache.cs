using System.Collections.Concurrent;

namespace SplashTheMusical;

/// <summary>
/// Keeps the <see cref="MermaidStyles"/> of the renders of one or more <see cref="Mermaid"/> instances. A host gives
/// <see cref="Mermaid"/> its own to share one between instances, to evict as it likes, or to keep nothing.
/// </summary>
/// <remarks>
/// An implementation serves many threads at once. It returns, for a key, styles that <c>create</c> made for an equal
/// key. It may call <c>create</c> more than once for one key, because <c>create</c> is a pure function of the key.
/// </remarks>
public interface IMermaidStyleCache
{
	/// <summary>The styles kept for <paramref name="key"/>, or those <paramref name="create"/> makes for it.</summary>
	/// <exception cref="MermaidParseException"><paramref name="create"/> throws, because a theme variable is a colour mermaid.js cannot read.</exception>
	MermaidStyles GetOrAdd(MermaidStyleKey key, Func<MermaidStyleKey, MermaidStyles> create);
}

/// <summary>
/// The default <see cref="IMermaidStyleCache"/>. It keeps the styles of every key without
/// <see cref="MermaidStyleKey.HasCallConfig"/>, which are one per diagram type for each site config and theme provider
/// of the <see cref="Mermaid"/> instances that share it. It keeps up to <see cref="Capacity"/> keys with it, and adding
/// one more evicts the key used longest ago.
/// </summary>
/// <remarks>Each entry is published whole, so a thread reads an entry another thread adds or none.</remarks>
public sealed class MermaidStyleCache : IMermaidStyleCache
{
	/// <summary>The default <see cref="Capacity"/>.</summary>
	public const int DefaultCapacity = 64;

	private readonly ConcurrentDictionary<MermaidStyleKey, MermaidStyles> _kept = new();
	private readonly ConcurrentDictionary<MermaidStyleKey, Entry> _bounded = new();
	private readonly Lock _adding = new();
	private long _clock;

	/// <param name="capacity">The number of keys with <see cref="MermaidStyleKey.HasCallConfig"/> it keeps. 0 keeps none of them.</param>
	public MermaidStyleCache(int capacity = DefaultCapacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);
		Capacity = capacity;
	}

	/// <summary>A cache that keeps nothing, so each render resolves its styles.</summary>
	public static IMermaidStyleCache None => NoStyleCache.Instance;

	/// <summary>The number of keys with <see cref="MermaidStyleKey.HasCallConfig"/> it keeps.</summary>
	public int Capacity { get; }

	/// <summary>The number of keys it holds.</summary>
	public int Count => _kept.Count + _bounded.Count;

	public MermaidStyles GetOrAdd(MermaidStyleKey key, Func<MermaidStyleKey, MermaidStyles> create)
	{
		ArgumentNullException.ThrowIfNull(key);
		ArgumentNullException.ThrowIfNull(create);
		if (!key.HasCallConfig)
		{
			return _kept.TryGetValue(key, out var kept) ? kept : _kept.GetOrAdd(key, create);
		}

		if (_bounded.TryGetValue(key, out var entry))
		{
			entry.Use(Interlocked.Increment(ref _clock));
			return entry.Styles;
		}

		var made = create(key);
		if (Capacity == 0)
		{
			return made;
		}

		lock (_adding)
		{
			if (_bounded.TryGetValue(key, out entry))
			{
				entry.Use(Interlocked.Increment(ref _clock));
				return entry.Styles;
			}

			if (_bounded.Count >= Capacity)
			{
				EvictLeastRecent();
			}

			_bounded[key] = new Entry(made, Interlocked.Increment(ref _clock));
		}

		return made;
	}

	/// <summary>Removes every key.</summary>
	public void Clear()
	{
		lock (_adding)
		{
			_kept.Clear();
			_bounded.Clear();
		}
	}

	private void EvictLeastRecent()
	{
		MermaidStyleKey? oldest = null;
		var oldestUse = long.MaxValue;
		foreach (var pair in _bounded)
		{
			var key = pair.Key;
			var entry = pair.Value;
			if (entry.LastUse < oldestUse)
			{
				oldest = key;
				oldestUse = entry.LastUse;
			}
		}

		if (oldest is not null)
		{
			_bounded.TryRemove(oldest, out _);
		}
	}

	private sealed class Entry(MermaidStyles styles, long use)
	{
		private long _lastUse = use;

		public MermaidStyles Styles { get; } = styles;

		public long LastUse => Volatile.Read(ref _lastUse);

		public void Use(long use) => Volatile.Write(ref _lastUse, use);
	}

	private sealed class NoStyleCache : IMermaidStyleCache
	{
		public static NoStyleCache Instance { get; } = new();

		public MermaidStyles GetOrAdd(MermaidStyleKey key, Func<MermaidStyleKey, MermaidStyles> create)
		{
			ArgumentNullException.ThrowIfNull(key);
			ArgumentNullException.ThrowIfNull(create);
			return create(key);
		}
	}
}
