using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using SplashTheMusical.Config;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// The looks the renders of one <see cref="Mermaid"/> were given in <see cref="RenderOptions.DiagramLook"/>, each
/// resolved once against the instance's themes and site config. It keeps up to <see cref="Capacity"/> looks, and adding
/// one more evicts the look used longest ago.
/// </summary>
/// <remarks>
/// A resolved look is a pure function of the look, the themes and the site config, which are immutable, and each entry is
/// published whole, so a thread reads an entry another thread adds or none.
/// </remarks>
internal sealed class ResolvedLookCache
{
	public const int DefaultCapacity = 64;

	private readonly ConcurrentDictionary<IDiagramLook, Entry> _entries = new(LookKey.Comparer);
	private readonly Lock _adding = new();
	private readonly IThemeProvider _themes;
	private readonly MermaidValue? _siteConfig;
	private long _clock;

	public ResolvedLookCache(IThemeProvider themes, MermaidValue? siteConfig, int capacity = DefaultCapacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
		_themes = themes;
		_siteConfig = siteConfig;
		Capacity = capacity;
	}

	public int Capacity { get; }

	public int Count => _entries.Count;

	/// <summary>The look resolved for <paramref name="look"/> or a look equal to it, resolving it when none is kept.</summary>
	/// <exception cref="ArgumentException">The look has no name.</exception>
	public ResolvedLook GetOrAdd(IDiagramLook look)
	{
		if (_entries.TryGetValue(look, out var entry))
		{
			entry.Use(Interlocked.Increment(ref _clock));
			return entry.Look;
		}

		var made = new ResolvedLook(look, _themes, _siteConfig, perCall: true);
		lock (_adding)
		{
			if (_entries.TryGetValue(look, out entry))
			{
				entry.Use(Interlocked.Increment(ref _clock));
				return entry.Look;
			}

			if (_entries.Count >= Capacity)
			{
				EvictLeastRecent();
			}

			_entries[look] = new Entry(made, Interlocked.Increment(ref _clock));
		}

		return made;
	}

	private void EvictLeastRecent()
	{
		IDiagramLook? oldest = null;
		var oldestUse = long.MaxValue;
		foreach (var pair in _entries)
		{
			var look = pair.Key;
			var entry = pair.Value;
			if (entry.LastUse < oldestUse)
			{
				oldest = look;
				oldestUse = entry.LastUse;
			}
		}

		if (oldest is not null)
		{
			_entries.TryRemove(oldest, out _);
		}
	}

	private sealed class Entry(ResolvedLook look, long use)
	{
		private long _lastUse = use;

		public ResolvedLook Look { get; } = look;

		public long LastUse => Volatile.Read(ref _lastUse);

		public void Use(long use) => Volatile.Write(ref _lastUse, use);
	}
}

/// <summary>
/// When two looks draw alike for <see cref="ResolvedLookCache"/>: an <see cref="StmLook"/> by its
/// <see cref="StmLook.Design"/>, a <see cref="ColorSchemeLook"/> by its name, colours and options, which are all it is
/// made from, and any other look by reference.
/// </summary>
internal static class LookKey
{
	public static IEqualityComparer<IDiagramLook> Comparer => LookComparer.Instance;

	public static bool Same(IDiagramLook? x, IDiagramLook? y)
	{
		if (ReferenceEquals(x, y))
		{
			return true;
		}

		if (x is StmLook a && y is StmLook b)
		{
			return a.DesignHash == b.DesignHash && a.Design.Equals(b.Design);
		}

		if (x is ColorSchemeLook c && y is ColorSchemeLook d)
		{
			return string.Equals(c.Name, d.Name, StringComparison.Ordinal) && c.Colors.Equals(d.Colors) && SameOptions(c.Options, d.Options);
		}

		return false;
	}

	public static int Hash(IDiagramLook look) => look switch
	{
		StmLook stm => stm.DesignHash,
		ColorSchemeLook scheme => HashCode.Combine(StringComparer.Ordinal.GetHashCode(scheme.Name), scheme.Colors),
		_ => RuntimeHelpers.GetHashCode(look),
	};

	/// <summary>Whether the options are equal, with their <see cref="LookOptions.EnhancedTypes"/> compared by what they hold.</summary>
	private static bool SameOptions(LookOptions a, LookOptions b)
	{
		if (ReferenceEquals(a, b))
		{
			return true;
		}

		if (a.EnhancedTypes.Count != b.EnhancedTypes.Count)
		{
			return false;
		}

		for (var i = 0; i < a.EnhancedTypes.Count; i++)
		{
			if (!string.Equals(a.EnhancedTypes[i], b.EnhancedTypes[i], StringComparison.Ordinal))
			{
				return false;
			}
		}

		return a.Equals(b with { EnhancedTypes = a.EnhancedTypes });
	}

	private sealed class LookComparer : IEqualityComparer<IDiagramLook>
	{
		public static LookComparer Instance { get; } = new();

		public bool Equals(IDiagramLook? x, IDiagramLook? y) => Same(x, y);

		public int GetHashCode(IDiagramLook look) => Hash(look);
	}
}
