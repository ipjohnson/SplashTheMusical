using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// A look whose every colour is derived from a <see cref="ColorScheme"/>: a theme of its own, named as the look, and
/// the classes <c>idle</c>, <c>active</c>, <c>done</c> and <c>blocked</c>. Label text on a node, cluster, note or
/// class fill has a contrast of at least 4.5 to 1. Every <see cref="Mermaid"/> knows the looks of <see cref="BuiltIn"/>,
/// and a host gives its own to <see cref="Mermaid"/> as any other look.
/// </summary>
/// <remarks>
/// The look sets only <c>theme</c> in its config defaults, so a site config, front matter or directive that names
/// another theme draws in that theme. A theme variable of the config wins over the scheme's of the same name. The
/// look changes no shape, spacing or font, and STM draws no background, so the host paints
/// <see cref="ColorScheme.Background"/> behind the SVG.
/// </remarks>
public sealed class ColorSchemeLook : IDiagramLook
{
	/// <summary>The start of the name of each look of <see cref="BuiltIn"/>, such as <c>scheme-nord</c>.</summary>
	public const string BuiltInPrefix = "scheme-";

	private readonly ColorSchemeTheme _theme;
	private readonly Animations.RoleColors _roles;

	/// <param name="name">The look's name, which its theme answers to as well.</param>
	/// <param name="colors">The colours every theme variable is derived from.</param>
	/// <exception cref="ArgumentException">
	/// <paramref name="name"/> is empty, or a colour is not one a theme variable of a site config could hold, or not opaque.
	/// </exception>
	public ColorSchemeLook(string name, ColorScheme colors)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		ArgumentNullException.ThrowIfNull(colors);
		var palette = SchemePalette.From(colors);
		Name = name;
		Colors = colors;
		_theme = new ColorSchemeTheme(name, palette);
		ConfigDefaults = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["theme"] = MermaidValue.FromString(name),
		});
		Classes = StatusClasses.For(palette);
		_roles = new(palette.Done.Hex, palette.Blocked.Hex, Animations.AnimationRoles.Warn(palette.Dark), palette.Accent.Hex);
	}

	/// <summary>The colours of <c>done</c>, <c>blocked</c> and <c>active</c> for ok, fail and info.</summary>
	internal Animations.RoleColors Roles => _roles;

	public string Name { get; }

	/// <summary>The colours the look was made from.</summary>
	public ColorScheme Colors { get; }

	/// <summary>The theme of <see cref="Themes"/>, by the look's name.</summary>
	public MermaidValue? ConfigDefaults { get; }

	/// <summary>One theme, named as the look: mermaid's <c>base</c> theme with every colour derived from <see cref="Colors"/>.</summary>
	public IThemeProvider Themes => _theme;

	/// <summary><c>idle</c>, <c>active</c>, <c>done</c> and <c>blocked</c>.</summary>
	public IReadOnlyList<LookClass> Classes { get; }

	/// <summary>
	/// Default: the options of <see cref="StmDefaultLook"/>, whose <see cref="LookOptions.EnhancedTypes"/> are the types
	/// STM enhances, with every other option off. <see cref="LookOptions.Default"/> keeps mermaid.js's layout of every type.
	/// </summary>
	public LookOptions Options { get; init; } = StmDefaultLook.Instance.Options;

	/// <summary>
	/// The 15 palettes of Mermaider, each a look named <see cref="BuiltInPrefix"/> and the palette's name:
	/// <c>scheme-zinc-light</c>, <c>scheme-zinc-dark</c>, <c>scheme-tokyo-night</c>, <c>scheme-tokyo-night-storm</c>,
	/// <c>scheme-tokyo-night-light</c>, <c>scheme-catppuccin-mocha</c>, <c>scheme-catppuccin-latte</c>,
	/// <c>scheme-nord</c>, <c>scheme-nord-light</c>, <c>scheme-dracula</c>, <c>scheme-github-light</c>,
	/// <c>scheme-github-dark</c>, <c>scheme-solarized-light</c>, <c>scheme-solarized-dark</c> and
	/// <c>scheme-one-dark</c>.
	/// </summary>
	public static IReadOnlyList<ColorSchemeLook> BuiltIn => BuiltInReadOnly;

	/// <summary>The number of looks of <see cref="BuiltIn"/>, which a <see cref="Mermaid"/> knows without making them.</summary>
	internal const int BuiltInCount = 15;

	/// <summary>The index in <see cref="BuiltIn"/> of the look named <paramref name="name"/>, or -1.</summary>
	internal static int BuiltInIndex(string name)
	{
		if (!name.StartsWith(BuiltInPrefix, StringComparison.Ordinal))
		{
			return -1;
		}

		var looks = BuiltInLooks;
		for (var i = 0; i < looks.Length; i++)
		{
			if (string.Equals(looks[i].Name, name, StringComparison.Ordinal))
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>
	/// The palettes of <c>Themes.BuiltIn</c> in Mermaider's <c>src/Mermaider/Theming/Themes.cs</c>. Each line is its
	/// <c>Line</c>, which Mermaider computes as its <c>Default</c> colour mixed 74% into <c>Fg</c>.
	/// </summary>
	private static readonly ColorSchemeLook[] BuiltInLooks = BuildBuiltInLooks();

	private static ColorSchemeLook[] BuildBuiltInLooks() =>
	[
		Scheme("zinc-light", "#FFFFFF", "#27272A", "#3b82f6", null, "#546072"),
		Scheme("zinc-dark", "#18181B", "#FAFAFA", "#60a5fa", null, "#AFBAC9"),
		Scheme("tokyo-night", "#1a1b26", "#a9b1d6", "#7aa2f7", "#7982aa", "#858EB5"),
		Scheme("tokyo-night-storm", "#24283b", "#a9b1d6", "#7aa2f7", "#7982aa", "#858EB5"),
		Scheme("tokyo-night-light", "#d5d6db", "#343b58", "#34548a", "#9699a3", "#5D617D"),
		Scheme("catppuccin-mocha", "#1e1e2e", "#cdd6f4", "#cba6f7", "#9399b2", "#A2A9C3"),
		Scheme("catppuccin-latte", "#eff1f5", "#4c4f69", "#8839ef", "#9ca0b0", "#707388"),
		Scheme("nord", "#2e3440", "#d8dee9", "#88c0d0", "#8896af", "#9DA9BE"),
		Scheme("nord-light", "#eceff4", "#2e3440", "#5e81ac", "#7b88a1", "#677288"),
		Scheme("dracula", "#282a36", "#f8f8f2", "#bd93f9", "#8899c7", "#A5B2D2"),
		Scheme("github-light", "#ffffff", "#1f2328", "#0969da", "#59636e", "#4A525C"),
		Scheme("github-dark", "#0d1117", "#e6edf3", "#4493f8", "#9198a1", "#A7AEB6"),
		Scheme("solarized-light", "#fdf6e3", "#657b83", "#268bd2", "#93a1a1", "#7B8E91"),
		Scheme("solarized-dark", "#002b36", "#839496", "#268bd2", "#839496", "#8F9E9E"),
		Scheme("one-dark", "#282c34", "#abb2bf", "#c678dd", "#828997", "#8D94A1"),
	];

	private static readonly System.Collections.ObjectModel.ReadOnlyCollection<ColorSchemeLook> BuiltInReadOnly = Array.AsReadOnly(BuiltInLooks);

	private static ColorSchemeLook Scheme(string name, string background, string foreground, string accent, string? muted, string line) =>
		new(BuiltInPrefix + name, new ColorScheme(background, foreground) { Accent = accent, Muted = muted, Line = line });
}
