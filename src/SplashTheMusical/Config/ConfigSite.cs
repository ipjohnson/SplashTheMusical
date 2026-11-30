using SplashTheMusical.Themes;

namespace SplashTheMusical.Config;

/// <summary>
/// A site config and the themes a <c>theme</c> can name, with what <c>initialize</c> gives them computed on first use
/// and kept. One instance serves any number of threads.
/// </summary>
internal sealed class ConfigSite
{
	private ConfigMerge.Initialized? _initialized;

	public ConfigSite(MermaidValue? options, IThemeProvider themes)
	{
		Options = options;
		Themes = themes;
		Hash = ConfigHash.Of(options);
	}

	/// <summary>The options the host hands to <c>initialize</c>, or <c>null</c>.</summary>
	public MermaidValue? Options { get; }

	public IThemeProvider Themes { get; }

	/// <summary>The hash of <see cref="Options"/> by value.</summary>
	public int Hash { get; }

	public ConfigMerge.Initialized Initialized
	{
		get
		{
			if (Volatile.Read(ref _initialized) is { } initialized)
			{
				return initialized;
			}

			var made = ConfigMerge.Initialize(Options, Themes);
			return Interlocked.CompareExchange(ref _initialized, made, null) ?? made;
		}
	}

	/// <summary>Whether the two give every diagram the same config: the same themes and equal options.</summary>
	public bool SameAs(ConfigSite other) =>
		ReferenceEquals(this, other)
		|| (Hash == other.Hash && ReferenceEquals(Themes, other.Themes) && Equals(Options, other.Options));
}

/// <summary>A hash of a <see cref="MermaidValue"/> by its whole contents, which equal values share.</summary>
internal static class ConfigHash
{
	public static int Of(MermaidValue? value)
	{
		if (value is null)
		{
			return 0;
		}

		var hash = new HashCode();
		Add(ref hash, value);
		return hash.ToHashCode();
	}

	private static void Add(ref HashCode hash, MermaidValue value)
	{
		hash.Add(value.Kind);
		switch (value.Kind)
		{
			case MermaidValueKind.Boolean:
				hash.Add(value.Boolean);
				break;
			case MermaidValueKind.Number:
				hash.Add(value.Number);
				break;
			case MermaidValueKind.String:
				hash.Add(value.String, StringComparer.Ordinal);
				break;
			case MermaidValueKind.Sequence:
				hash.Add(value.Items.Count);
				foreach (var item in value.Items)
				{
					Add(ref hash, item);
				}

				break;
			case MermaidValueKind.Mapping:
				hash.Add(value.Entries.Count);
				if (value.Entries.Count == 0)
				{
					break;
				}

				foreach (var (key, item) in value.Entries)
				{
					hash.Add(key, StringComparer.Ordinal);
					Add(ref hash, item);
				}

				break;
		}
	}
}
