using System.Runtime.CompilerServices;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical;

/// <summary>
/// What a render needs that does not depend on the diagram, for one diagram type and one config: the resolved config.
/// <see cref="Mermaid.ResolveStyles(MermaidDocument, RenderOptions?)"/> makes it, an <see cref="IMermaidStyleCache"/>
/// keeps it, and <see cref="RenderOptions.Styles"/> passes it into a render. It is immutable, so one instance serves any
/// number of threads and renders.
/// </summary>
public sealed class MermaidStyles
{
	private static readonly MermaidStyleKey Unkeyed = new("", new ConfigSite(null, MermaidThemes.Default), PreambleConfig.None, hasCallConfig: true);

	internal MermaidStyles(MermaidStyleKey key, MermaidConfig config)
	{
		Key = key;
		Config = config;
	}

	/// <summary>The diagram type and the config the styles were resolved for. A render uses them for a document whose key is equal.</summary>
	public MermaidStyleKey Key { get; }

	/// <summary>The id of mermaid.js's detector for the diagram, such as <c>flowchart-v2</c> or <c>pie</c>.</summary>
	public string DiagramType => Key.DiagramType;

	/// <summary>The config the diagram is drawn with: the defaults, the site config, the front matter and the directives.</summary>
	public MermaidConfig Config { get; }

	/// <summary>Resolves the styles of a key. It is a pure function of the key.</summary>
	/// <exception cref="MermaidParseException">A theme variable is a colour mermaid.js cannot read.</exception>
	internal static MermaidStyles Resolve(MermaidStyleKey key) =>
		new(key, MermaidConfig.FromValue(ConfigMerge.Apply(key.Site, key.DocumentConfig, key.DiagramType)));

	/// <summary>Styles that hold a config a caller resolved itself, with a key no render matches.</summary>
	internal static MermaidStyles ForConfig(MermaidConfig config) => new(Unkeyed, config);
}

/// <summary>
/// The inputs of a <see cref="MermaidStyles"/>: the diagram type, the site config, the themes and the config of the
/// document's own front matter and directives. Two keys are equal when the inputs are equal by value, so two documents
/// whose front matter differs only in its title share one entry.
/// </summary>
public sealed class MermaidStyleKey : IEquatable<MermaidStyleKey>
{
	private readonly int _hash;

	internal MermaidStyleKey(string diagramType, ConfigSite site, MermaidValue documentConfig, bool hasCallConfig)
	{
		DiagramType = diagramType;
		Site = site;
		DocumentConfig = documentConfig;
		HasCallConfig = hasCallConfig;
		_hash = HashCode.Combine(StringComparer.Ordinal.GetHashCode(diagramType), site.Hash, RuntimeHelpers.GetHashCode(site.Themes), ConfigHash.Of(documentConfig));
	}

	/// <summary>The id of mermaid.js's detector for the diagram, such as <c>flowchart-v2</c> or <c>pie</c>.</summary>
	public string DiagramType { get; }

	/// <summary>
	/// The site config, with <see cref="MermaidOptions.LockedKeys"/> applied and the look's
	/// <see cref="Looks.IDiagramLook.ConfigDefaults"/> under it, or <c>null</c> for mermaid's default config.
	/// </summary>
	public MermaidValue? SiteConfig => Site.Options;

	/// <summary>The themes a <c>theme</c> config can name, the look's over the instance's, compared by reference.</summary>
	public IThemeProvider Themes => Site.Themes;

	/// <summary>
	/// The config the document's front matter and directives give, before the site config and the defaults are merged
	/// under it. An empty mapping when the document sets none.
	/// </summary>
	public MermaidValue DocumentConfig { get; }

	/// <summary>
	/// Whether the document sets config of its own or the render's <see cref="RenderOptions.SiteConfig"/> gives one. The
	/// number of such keys has no bound, so <see cref="MermaidStyleCache"/> keeps only a bounded number of them.
	/// </summary>
	public bool HasCallConfig { get; }

	internal ConfigSite Site { get; }

	public bool Equals(MermaidStyleKey? other) =>
		ReferenceEquals(this, other)
		|| (other is not null
			&& _hash == other._hash
			&& string.Equals(DiagramType, other.DiagramType, StringComparison.Ordinal)
			&& Site.SameAs(other.Site)
			&& (ReferenceEquals(DocumentConfig, other.DocumentConfig) || DocumentConfig.Equals(other.DocumentConfig)));

	public override bool Equals(object? obj) => obj is MermaidStyleKey other && Equals(other);

	public override int GetHashCode() => _hash;
}
