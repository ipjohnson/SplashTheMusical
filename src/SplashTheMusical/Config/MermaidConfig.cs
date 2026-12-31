using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Config;

public sealed partial class MermaidConfig
{
	/// <summary>
	/// The <c>dread</c> block, the settings of STM's own layouts, which config.schema.yaml does not have. A config
	/// without the block has one that sets nothing.
	/// </summary>
	public DreadConfig Dread { get; private set; } = DreadConfig.Default;

	/// <summary>
	/// The block of a type drawn one level at a time, which the type's id names, such as <c>openapi</c> or <c>data</c>. It
	/// sets the level drawn and the size of its frame. A config without the block, and one of another type, has one that
	/// sets nothing.
	/// </summary>
	internal LevelConfig Level { get; private set; } = LevelConfig.Default;

	/// <summary>The key of <see cref="HandDrawnDetail"/> in the config.</summary>
	internal const string HandDrawnDetailKey = "handDrawn";

	/// <summary>
	/// <c>handDrawn</c>, how much a diagram in the <c>handDrawn</c> look draws: <c>light</c>, STM's own drawing in about
	/// the classic look's characters and time, or <c>heavy</c>, mermaid.js's drawing. It is STM's own key, which
	/// config.schema.yaml does not have and mermaid.js drops. Unset or any other value, it is <c>null</c>, and the
	/// look's <see cref="LookOptions.HandDrawnDetail"/> decides, which is <c>light</c> unless a host's look says otherwise.
	/// </summary>
	public HandDrawnDetail? HandDrawnDetail { get; private set; }

	/// <summary>The detail a value of <c>handDrawn</c> names, or <c>null</c> for any other value.</summary>
	internal static HandDrawnDetail? ReadHandDrawnDetail(MermaidValue? value) =>
		value is { Kind: MermaidValueKind.String } ? value.String switch
		{
			"light" => Looks.HandDrawnDetail.Light,
			"heavy" => Looks.HandDrawnDetail.Heavy,
			_ => null,
		}
		: null;

	/// <summary>
	/// The config of a merged value: what config.schema.yaml has, by <see cref="FromValue"/>, the <c>dread</c> block,
	/// the block <paramref name="levels"/> and <c>handDrawn</c>.
	/// </summary>
	/// <param name="levels">The key of <see cref="Level"/>'s block, the id of a type drawn one level at a time, or <c>null</c> for another type.</param>
	internal static MermaidConfig FromMerged(MermaidValue? value, string? levels)
	{
		var config = FromValue(value);
		config.HandDrawnDetail = ReadHandDrawnDetail(value?[HandDrawnDetailKey]);
		config.Dread = DreadConfig.FromValue(value?[DreadConfig.Key]);
		config.Level = levels is null ? LevelConfig.Default : LevelConfig.FromValue(value?[levels]);
		return config;
	}

	/// <summary>
	/// The config mermaid.js draws <paramref name="document"/> with. The default config comes first, then
	/// <paramref name="siteConfig"/>, then the front matter, then the directives. A key of the site config's
	/// <c>secure</c> list, and <c>secure</c> itself, keep their site value, so a diagram cannot change them.
	/// </summary>
	/// <param name="siteConfig">The options the host gives, as mermaid.js's <c>initialize</c> takes them, or <c>null</c>.</param>
	/// <param name="document">The diagram, whose front matter and directives are read.</param>
	/// <param name="diagramType">The id of mermaid.js's detector for the diagram, such as <c>flowchart-v2</c> or <c>pie</c>.</param>
	/// <remarks>
	/// A value whose type does not fit its property reads as <c>null</c>. Keys that config.schema.yaml does not have, such
	/// as <c>treemap</c>, are dropped, apart from <c>dread</c>, which <see cref="Dread"/> holds, and the block of a type drawn
	/// one level at a time, such as <c>openapi</c> or <c>data</c>. <see cref="ThemeVariables"/> holds the variables the theme computes, as mermaid.js
	/// computes them.
	/// </remarks>
	/// <exception cref="MermaidFormatException">A theme variable that the theme passes to a colour function is not a colour.</exception>
	public static MermaidConfig Resolve(MermaidValue? siteConfig, MermaidDocument document, string diagramType) =>
		Resolve(siteConfig, document, diagramType, MermaidThemes.Default);

	/// <inheritdoc cref="Resolve(MermaidValue?, MermaidDocument, string)"/>
	/// <param name="themes">The themes a <c>theme</c> can name.</param>
	public static MermaidConfig Resolve(MermaidValue? siteConfig, MermaidDocument document, string diagramType, IThemeProvider themes)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(diagramType);
		ArgumentNullException.ThrowIfNull(themes);
		return Merged(new ConfigSite(siteConfig, themes), document, diagramType);
	}

	/// <inheritdoc cref="Resolve(MermaidValue?, MermaidDocument, string)"/>
	/// <param name="themes">The themes a <c>theme</c> can name, under the look's.</param>
	/// <param name="look">
	/// The look, whose <see cref="IDiagramLook.ConfigDefaults"/> lie between the default config and
	/// <paramref name="siteConfig"/>, and whose <see cref="IDiagramLook.Themes"/> a <c>theme</c> can name.
	/// </param>
	public static MermaidConfig Resolve(MermaidValue? siteConfig, MermaidDocument document, string diagramType, IThemeProvider themes, IDiagramLook look)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(diagramType);
		ArgumentNullException.ThrowIfNull(themes);
		ArgumentNullException.ThrowIfNull(look);
		var resolved = new ResolvedLook(look, themes, siteConfig);
		return Merged(resolved.Site, document, diagramType);
	}

	private static MermaidConfig Merged(ConfigSite site, MermaidDocument document, string diagramType)
	{
		var levels = document.DrawnInLevels ? document.DiagramType : null;
		return FromMerged(ConfigMerge.Apply(site, PreambleConfig.Resolve(document, diagramType), diagramType, levels), levels);
	}
}
