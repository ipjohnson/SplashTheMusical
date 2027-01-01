namespace SplashTheMusical.Levels;

/// <summary>
/// A tree drawn one level at a time: its top level and the named definitions its rows refer to, such as an OpenAPI
/// document's schemas or a YAML document's anchors. A definition is built on its first use and kept, so references that
/// form a cycle open the same levels again and the tree never grows without bound.
/// </summary>
internal sealed class LevelTree
{
	private readonly Dictionary<string, LazyLevel> _definitions = new(StringComparer.Ordinal);

	/// <param name="root">The top level.</param>
	/// <param name="rootName">The name a row refers to the top level by, or <c>null</c> when none does.</param>
	public LevelTree(Level root, string? rootName = null)
	{
		Root = root;
		RootName = rootName;
	}

	public Level Root { get; }

	/// <summary>The name a row's <see cref="LevelRow.Reference"/> refers to <see cref="Root"/> by, before any definition of that name.</summary>
	public string? RootName { get; }

	/// <summary>Adds the definition of <paramref name="name"/>. A tree is defined in full before a trail reads it.</summary>
	/// <exception cref="ArgumentException">The tree already defines <paramref name="name"/>.</exception>
	public void Define(string name, Func<Level> build)
	{
		if (!_definitions.TryAdd(name, new LazyLevel(build)))
		{
			throw new ArgumentException($"The tree already defines '{name}'.", nameof(name));
		}
	}

	public bool Defines(string name) => name == RootName || _definitions.ContainsKey(name);

	/// <summary>The level of the definition of <paramref name="name"/>, built once, or <c>null</c> when it has none.</summary>
	public Level? Definition(string name) => name == RootName ? Root : _definitions.TryGetValue(name, out var definition) ? definition.Level() : null;

	/// <summary>
	/// The level a drill on <paramref name="row"/> shows: its child level or the definition it refers to. <c>null</c> for
	/// a leaf, and for a reference to a name the tree does not define.
	/// </summary>
	public Level? Open(LevelRow row) => row.Kind switch
	{
		LevelRowKind.Child => row.ChildLevel(),
		LevelRowKind.Reference => Definition(row.Reference!),
		_ => null,
	};

	/// <summary>Whether a drill on <paramref name="row"/> shows a level, without building it.</summary>
	public bool Opens(LevelRow row) => row.Kind switch
	{
		LevelRowKind.Child => true,
		LevelRowKind.Reference => Defines(row.Reference!),
		_ => false,
	};

	private sealed class LazyLevel
	{
		private readonly Func<Level> _build;
		private Level? _level;

		public LazyLevel(Func<Level> build)
		{
			_build = build;
		}

		public Level Level()
		{
			var level = _level;
			if (level is not null)
			{
				return level;
			}
			var made = _build();
			return Interlocked.CompareExchange(ref _level, made, null) ?? made;
		}
	}
}
