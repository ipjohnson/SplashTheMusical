using System.Runtime.CompilerServices;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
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
	private static MermaidStyleKey Unkeyed => MermaidStyleKey.Unkeyed;

	private ScopedStylesheet? _stylesheet;
	private ScopedMarkup? _markers;
	private ScopedMarkup? _lookDefinitions;
	private object? _layoutValue;
	private DiagramTones? _tones;
	private AttributeStyles.CompiledRules[]? _compiledRules;
	private ThemeStyles? _ownTheme;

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

	/// <summary>
	/// Resolves the styles of a key. It is a pure function of the key: the module that draws the type is part of it, so
	/// the rules and markers the styles make on first use are those of that module.
	/// </summary>
	/// <exception cref="MermaidParseException">A theme variable is a colour mermaid.js cannot read.</exception>
	internal static MermaidStyles Resolve(MermaidStyleKey key)
	{
		var levels = key.Module is { DrawnInLevels: true } ? key.DiagramType : null;
		return new(key, MermaidConfig.FromMerged(ConfigMerge.Apply(key.Site, key.DocumentConfig, key.DiagramType, levels), levels));
	}

	/// <summary>Styles that hold a config a caller resolved itself, with a key no render matches.</summary>
	internal static MermaidStyles ForConfig(MermaidConfig config) => new(Unkeyed, config);

	/// <summary>
	/// The stylesheet's text of the rules every diagram of the type and config shares, made on first use. A render writes
	/// the diagram's own rules after it.
	/// </summary>
	internal ScopedStylesheet Stylesheet
	{
		get
		{
			if (Volatile.Read(ref _stylesheet) is { } stylesheet)
			{
				return stylesheet;
			}

			var theme = Theme();
			var made = new ScopedStylesheet(theme.Before, SvgWriter.ScopeStyle(TypeRules()), theme.After, SvgWriter.ScopeStyle(MermaidStylesheet.Fonts(Config)));
			Interlocked.CompareExchange(ref _stylesheet, made, null);
			return _stylesheet;
		}
	}

	/// <summary>
	/// The marker definitions the type's renderer writes for every diagram of the type and config, which
	/// <paramref name="write"/> writes on first use with <see cref="CssSelector.SvgId"/> for the SVG's id. A renderer
	/// passes the same writer and state for every diagram of these styles.
	/// </summary>
	internal ScopedMarkup Markers<TState>(TState state, Action<SvgWriter, TState> write)
	{
		if (Volatile.Read(ref _markers) is { } markers)
		{
			return markers;
		}

		Interlocked.CompareExchange(ref _markers, SvgWriter.RecordFragment(state, write), null);
		return _markers;
	}

	/// <summary>
	/// The definitions the looks' rules refer to, which the type's renderer writes for every diagram of the type and
	/// config. They are made as <see cref="Markers"/> are.
	/// </summary>
	internal ScopedMarkup LookDefinitions<TState>(TState state, Action<SvgWriter, TState> write)
	{
		if (Volatile.Read(ref _lookDefinitions) is { } definitions)
		{
			return definitions;
		}

		Interlocked.CompareExchange(ref _lookDefinitions, SvgWriter.RecordFragment(state, write), null);
		return _lookDefinitions;
	}

	/// <summary>
	/// A value the type's layout derives from the config alone, which <paramref name="create"/> makes from
	/// <paramref name="state"/> on first use. A layout keeps one kind of value here and passes state that depends only on
	/// the config. <paramref name="read"/> gives the kept value as a <typeparamref name="T"/>, or <c>null</c> when it is
	/// of another class.
	/// </summary>
	internal T LayoutValue<TState, T>(TState state, Func<TState, T> create, Func<object, T?> read)
		where T : class
	{
		if (Volatile.Read(ref _layoutValue) is { } kept && read(kept) is { } value)
		{
			return value;
		}

		Interlocked.CompareExchange(ref _layoutValue, create(state), null);
		return read(_layoutValue!) ?? throw new InvalidOperationException("The styles keep a layout value of another class.");
	}

	/// <summary>The tones of the look and the theme, made on first use. The config and the site's look give them alone.</summary>
	internal DiagramTones Tones
	{
		get
		{
			if (Volatile.Read(ref _tones) is { } tones)
			{
				return tones;
			}

			Interlocked.CompareExchange(ref _tones, DiagramTones.From(Config.ThemeVariables, Key.Site.LookRoles), null);
			return _tones;
		}
	}

	/// <summary>
	/// The rules of <see cref="Stylesheet"/> compiled for the attribute output, in its parts, made on first use. The parts
	/// of the theme are the theme's, which every type of it shares.
	/// </summary>
	internal AttributeStyles.CompiledRules[] CompiledRules
	{
		get
		{
			if (Volatile.Read(ref _compiledRules) is { } rules)
			{
				return rules;
			}

			var theme = Theme();
			AttributeStyles.CompiledRules[] made =
			[
				theme.BeforeRules,
				AttributeStyles.CompiledRules.Compile(TypeRules(), AttributeStyles.TypeOrder),
				theme.AfterRules,
				AttributeStyles.CompiledRules.Compile(MermaidStylesheet.Fonts(Config), AttributeStyles.FontOrder),
			];
			Interlocked.CompareExchange(ref _compiledRules, made, null);
			return _compiledRules;
		}
	}

	// The rules are built again, not kept, so an entry holds only what a render reads. Styles a caller made from a config
	// share no site, so they keep the theme's parts themselves.
	private IReadOnlyList<CssRule> TypeRules()
	{
		var own = Key.Module?.StyleRules(Config) ?? [];
		if (Key.Site.LookRules is null && !Key.Site.LookSheen)
		{
			return own;
		}

		var rules = new List<CssRule>(own);
		if (Key.Site.LookRules is { } look)
		{
			rules.AddRange(look.TypeRules(DiagramType, Config));
		}

		if (Key.Site.LookSheen)
		{
			rules.Add(MermaidStylesheet.LookSheen);
		}

		return rules;
	}

	private ThemeStyles Theme() =>
		ReferenceEquals(Key, Unkeyed) ? _ownTheme ??= new ThemeStyles(Config.ThemeVariables) : Key.Site.ThemeStyles(Config.ThemeVariables);
}

/// <summary>
/// The inputs of a <see cref="MermaidStyles"/>: the diagram type, the site config, the themes and the config of the
/// document's own front matter and directives. Two keys are equal when the inputs are equal by value, so two documents
/// whose front matter differs only in its title share one entry.
/// </summary>
public sealed class MermaidStyleKey
{
	private readonly int _hash;

	internal static MermaidStyleKey Unkeyed { get; } = new();

	/// <summary>The key of styles that hold a config a caller resolved itself, which no render matches.</summary>
	private MermaidStyleKey()
		: this("", null, new ConfigSite(null, MermaidThemes.Default), PreambleConfig.None, hasCallConfig: true)
	{
	}

	/// <param name="module">The module that draws the type, compared by reference, or <c>null</c> for none.</param>
	internal MermaidStyleKey(string diagramType, IDiagramStyleRules? module, ConfigSite site, MermaidValue documentConfig, bool hasCallConfig)
	{
		DiagramType = diagramType;
		Module = module;
		Site = site;
		DocumentConfig = documentConfig;
		HasCallConfig = hasCallConfig;
		_hash = HashCode.Combine(StringComparer.Ordinal.GetHashCode(diagramType), module is null ? 0 : RuntimeHelpers.GetHashCode(module), site.Hash, RuntimeHelpers.GetHashCode(site.Themes), ConfigHash.Of(documentConfig));
	}

	/// <summary>The id of mermaid.js's detector for the diagram, such as <c>flowchart-v2</c> or <c>pie</c>.</summary>
	public string DiagramType { get; }

	/// <summary>
	/// The module that draws the type, whose rules the styles hold. Two instances with the core modules share them, and a
	/// module a host adds gets entries of its own.
	/// </summary>
	internal IDiagramStyleRules? Module { get; }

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
	/// Whether the document sets config of its own, the render's <see cref="RenderOptions.SiteConfig"/> gives one, or the
	/// render's <see cref="RenderOptions.DiagramLook"/> gives a look the <see cref="Mermaid"/> does not know. The number of
	/// such keys has no bound, so <see cref="MermaidStyleCache"/> keeps only a bounded number of them.
	/// </summary>
	public bool HasCallConfig { get; }

	internal ConfigSite Site { get; }

	public override bool Equals(object? obj) =>
		obj is MermaidStyleKey other
		&& (ReferenceEquals(this, other)
			|| (_hash == other._hash
				&& string.Equals(DiagramType, other.DiagramType, StringComparison.Ordinal)
				&& ReferenceEquals(Module, other.Module)
				&& Site.SameAs(other.Site)
				&& (ReferenceEquals(DocumentConfig, other.DocumentConfig) || DocumentConfig.Equals(other.DocumentConfig))));

	public override int GetHashCode() => _hash;
}
