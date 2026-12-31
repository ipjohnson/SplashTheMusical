using System.Runtime.CompilerServices;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Config;

/// <summary>
/// A site config and the themes a <c>theme</c> can name, with what <c>initialize</c> gives them computed on first use
/// and kept. One instance serves any number of threads.
/// </summary>
internal sealed class ConfigSite
{
	private ConfigMerge.Initialized? _initialized;
	private ConditionalWeakTable<MermaidValue, ThemeStyles>? _themeStyles;

	public ConfigSite(MermaidValue? options, IThemeProvider themes, ILookRules? lookRules = null, bool lookSheen = false, RoleColors? lookRoles = null)
	{
		Options = options;
		Themes = themes;
		LookRules = lookRules;
		LookSheen = lookSheen;
		LookRoles = lookRoles;
		Hash = ConfigHash.Of(options);
	}

	/// <summary>The options the host hands to <c>initialize</c>, or <c>null</c>.</summary>
	public MermaidValue? Options { get; }

	public IThemeProvider Themes { get; }

	/// <summary>The rules the look adds to every diagram type's own, or <c>null</c> for none.</summary>
	public ILookRules? LookRules { get; }

	/// <summary>Whether the look has a <see cref="LookOptions.Sheen"/>, whose rule <see cref="MermaidStylesheet.LookSheen"/> follows the look's rules.</summary>
	public bool LookSheen { get; }

	/// <summary>The look's base colours of the roles, which a mockup's custom properties take, or <c>null</c> for the defaults.</summary>
	public RoleColors? LookRoles { get; }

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

	/// <summary>
	/// The shared rules before and after a type's own for <paramref name="themeVariables"/>, kept once per instance of
	/// the theme variables, which every diagram type of one theme shares.
	/// </summary>
	public ThemeStyles ThemeStyles(MermaidValue? themeVariables)
	{
		if (themeVariables is null)
		{
			return new ThemeStyles(null);
		}

		var table = Volatile.Read(ref _themeStyles);
		if (table is null)
		{
			Interlocked.CompareExchange(ref _themeStyles, new ConditionalWeakTable<MermaidValue, ThemeStyles>(), null);
			table = _themeStyles!;
		}

		return table.GetValue(themeVariables, static variables => new ThemeStyles(variables));
	}

	/// <summary>
	/// Whether the two give every diagram the same config and rules: the same themes and look rules, the same
	/// <see cref="LookSheen"/>, and equal options.
	/// </summary>
	public bool SameAs(ConfigSite other) =>
		ReferenceEquals(this, other)
		|| (Hash == other.Hash && ReferenceEquals(Themes, other.Themes) && ReferenceEquals(LookRules, other.LookRules) && LookSheen == other.LookSheen
			&& RoleColors.Same(LookRoles, other.LookRoles) && Equals(Options, other.Options));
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
				foreach (var (key, item) in value.Entries)
				{
					hash.Add(key, StringComparer.Ordinal);
					Add(ref hash, item);
				}

				break;
		}
	}
}
