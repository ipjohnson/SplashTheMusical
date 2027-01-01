using System.Buffers;
using System.Globalization;
using SplashTheMusical.Parsing;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Config;

/// <summary>
/// The config mermaid.js draws a diagram with, as <c>packages/mermaid/src/config.ts</c> builds it in <c>render</c>:
/// the default config, then the site config of <c>initialize</c>, then the front matter and directives that
/// <c>addDirective</c> takes as one directive. Values are JavaScript objects there and <see cref="MermaidValue"/> trees
/// here. A missing key is <c>undefined</c> and <see cref="MermaidValue.Null"/> is <c>null</c>.
/// </summary>
internal static class ConfigMerge
{
	/// <summary>The value of <c>sanitizeCss</c> for CSS whose braces do not balance.</summary>
	private const string UnbalancedCss = "{ /* ERROR: Unbalanced CSS */ }";

	private static readonly string[] AppearanceKeys = BuildAppearanceKeys();

	private static string[] BuildAppearanceKeys() => ["theme", "look", "layout"];

	private static readonly SearchValues<char> HexDigits = SearchValues.Create("0123456789abcdefABCDEF");

	private static MermaidValue Defaults => MermaidValue.DefaultConfig;

	/// <summary><c>assignWithDepth({}, defaultConfig)</c>, which <c>initialize</c> starts the site config from.</summary>
	private static MermaidValue AssignedDefaults => MermaidValue.AssignedDefaultConfig;

	/// <summary><c>assignWithDepth({}, value)</c>.</summary>
	internal static MermaidValue AssignToEmpty(MermaidValue value) => Assign(Empty(), value);

	/// <summary>
	/// The config of a diagram of <paramref name="diagramType"/>, the id of mermaid.js's detector, whose front matter and
	/// directives give <paramref name="preamble"/>. <paramref name="siteOptions"/> is what the host hands to
	/// <c>initialize</c>. <paramref name="themes"/> holds the themes a <c>theme</c> can name, mermaid's when it is null.
	/// </summary>
	/// <exception cref="MermaidFormatException">A theme variable that the theme passes to a colour function is not a colour.</exception>
	public static MermaidValue Apply(MermaidValue? siteOptions, MermaidValue preamble, string diagramType, IThemeProvider? themes = null) =>
		Apply(new ConfigSite(siteOptions, themes ?? MermaidThemes.Default), preamble, diagramType);

	/// <inheritdoc cref="Apply(MermaidValue?, MermaidValue, string, IThemeProvider?)"/>
	/// <param name="site">The host's options and themes, with what <c>initialize</c> gives them computed once.</param>
	/// <param name="levels">
	/// The id of a type drawn one level at a time, whose <see cref="LevelConfig"/> block the diagram may set, or
	/// <c>null</c> for another type.
	/// </param>
	public static MermaidValue Apply(ConfigSite site, MermaidValue preamble, string diagramType, string? levels = null)
	{
		var initialized = site.Initialized;
		var themes = site.Themes;
		var directive = AddDirective(preamble, levels);
		directive = Sanitize(directive, initialized.Secure, levels);
		var sumOfDirectives = Assign(Empty(), directive);
		var config = Assign(initialized.SiteCopy, sumOfDirectives);
		config = WithOpenRows(config, sumOfDirectives, levels);
		config = ResolveAppearance(config, DiagramConfigKey(diagramType), [sumOfDirectives, initialized.Delta, Defaults], themes);
		return ApplyTheme(config, initialized, sumOfDirectives, themes);
	}

	/// <summary>The site config <c>initialize</c> sets: the default config with the host's options over it.</summary>
	/// <exception cref="MermaidFormatException">A theme variable that the theme passes to a colour function is not a colour.</exception>
	public static MermaidValue Site(MermaidValue? siteOptions, IThemeProvider? themes = null) =>
		new ConfigSite(siteOptions, themes ?? MermaidThemes.Default).Initialized.Site;

	/// <summary>
	/// The options <c>initialize</c> takes when a look's <paramref name="configDefaults"/> lie under the host's
	/// <paramref name="siteOptions"/>: each with its <c>fontFamily</c> copied into its theme variables, merged as
	/// <c>assignWithDepth</c> merges, without the look's <c>secure</c>. Without defaults it is the site options themselves.
	/// </summary>
	public static MermaidValue? UnderSite(MermaidValue? configDefaults, MermaidValue? siteOptions)
	{
		if (configDefaults is not { Kind: MermaidValueKind.Mapping } || configDefaults.Entries.Count == 0)
		{
			return siteOptions;
		}

		var options = CopyFontFamily(Assign(Empty(), Without(configDefaults, "secure")));
		return siteOptions is { Kind: MermaidValueKind.Mapping } ? Assign(options, CopyFontFamily(siteOptions)) : options;
	}

	/// <summary>
	/// <c>initialize</c> and <c>setSiteConfig</c>. A theme name no theme answers to becomes <c>default</c>, except
	/// <c>"null"</c>, and the theme variables are those the theme computes from the options' theme variables, with the
	/// <c>default</c> theme for a name no theme answers to.
	/// </summary>
	internal static Initialized Initialize(MermaidValue? siteOptions, IThemeProvider themes)
	{
		var options = siteOptions is { Kind: MermaidValueKind.Mapping } ? Assign(Empty(), siteOptions) : Empty();
		options = CopyFontFamily(options);
		var fromInitialize = Assign(Empty(), options);
		var theme = options["theme"];
		string themeName;
		if (theme is not null && Truthy(theme) && IsTheme(theme, themes))
		{
			themeName = theme.String;
		}
		else
		{
			if (theme is not null && theme.Kind != MermaidValueKind.Null && !IsString(theme, "null"))
			{
				options = With(options, "theme", MermaidValue.FromString("default"));
			}

			themeName = "default";
		}

		// The computed variables take the key's place later, so the keys keep the order initialize gives them.
		var themeOverrides = options["themeVariables"];
		options = With(options, "themeVariables", Empty());
		var site = Assign(AssignedDefaults, options);
		return new Initialized(site, Assign(Empty(), site), Assign(Empty(), options), Assign(Empty(), fromInitialize)["themeVariables"], Secure(site), themeName, themeOverrides, themes);
	}

	/// <summary>
	/// What <c>initialize</c> gives a site config, without the theme variables, which the site's theme computes only
	/// when a diagram uses them. <c>SiteCopy</c> is <c>assignWithDepth({}, siteConfig)</c>, which each render starts
	/// from. <c>Delta</c> is the options without the defaults, which <c>resolveAppearance</c> reads.
	/// <c>InitializedVariables</c> is the theme variables of the options before the theme computes them.
	/// </summary>
	internal sealed class Initialized(
		MermaidValue siteWithoutVariables,
		MermaidValue siteCopy,
		MermaidValue delta,
		MermaidValue? initializedVariables,
		List<string> secure,
		string themeName,
		MermaidValue? themeOverrides,
		IThemeProvider themes)
	{
		private Variables? _variables;

		public MermaidValue SiteCopy { get; } = siteCopy;

		public MermaidValue Delta { get; } = delta;

		public MermaidValue? InitializedVariables { get; } = initializedVariables;

		public IReadOnlyList<string> Secure { get; } = secure;

		public MermaidValue? Theme { get; } = siteWithoutVariables["theme"];

		/// <summary>The site config with its theme's variables.</summary>
		/// <exception cref="MermaidFormatException">A theme variable that the theme passes to a colour function is not a colour.</exception>
		public MermaidValue Site => SiteVariables().Site is { } variables
			? With(siteWithoutVariables, "themeVariables", variables)
			: Without(siteWithoutVariables, "themeVariables");

		/// <summary>The theme variables of <see cref="SiteCopy"/>, which the site's theme computes on first use.</summary>
		/// <exception cref="MermaidFormatException">A theme variable that the theme passes to a colour function is not a colour.</exception>
		public MermaidValue? CopiedVariables => SiteVariables().Copied;

		private Variables SiteVariables()
		{
			if (Volatile.Read(ref _variables) is { } variables)
			{
				return variables;
			}

			var computed = themes.GetThemeVariables(themeName, themeOverrides);
			var site = computed is null ? null : AssignKey(null, computed, 2);
			var made = new Variables(site, site is null ? null : AssignKey(null, site, 2));
			return Interlocked.CompareExchange(ref _variables, made, null) ?? made;
		}

		private sealed class Variables(MermaidValue? site, MermaidValue? copied)
		{
			public MermaidValue? Site { get; } = site;

			public MermaidValue? Copied { get; } = copied;
		}
	}

	/// <summary>
	/// The end of <c>updateCurrentConfig</c>: when the directives set a theme or the resolved theme is not the site's,
	/// the resolved theme computes the variables from those of <c>initialize</c> with the directives' over them.
	/// Otherwise the variables stay the site's with the directives' merged in, and nothing is derived from them.
	/// </summary>
	private static MermaidValue ApplyTheme(
		MermaidValue config,
		Initialized site,
		MermaidValue sumOfDirectives,
		IThemeProvider themes)
	{
		var theme = config["theme"];
		var overridden = (sumOfDirectives["theme"] is { } set && Truthy(set)) || !Equals(theme, site.Theme);
		if (!overridden || theme is null || !IsTheme(theme, themes))
		{
			// The site's variables as assignWithDepth copies them into the config, with the directives' merged over them.
			var copied = site.CopiedVariables;
			if (sumOfDirectives["themeVariables"] is { } merged)
			{
				copied = AssignKey(copied, merged, 2);
			}

			return copied is null ? Without(config, "themeVariables") : With(config, "themeVariables", copied);
		}

		var initialized = site.InitializedVariables;
		var overrides = initialized is not null && Truthy(initialized) ? initialized : Empty();
		if (sumOfDirectives["themeVariables"] is { } directed)
		{
			overrides = Assign(overrides, directed);
		}

		MermaidValue variables;
		try
		{
			variables = themes.GetThemeVariables(theme.String, overrides);
		}
		catch (MermaidFormatException e)
		{
			// khroma throws on a colour it cannot read, such as "411d4e" without its #, and mermaid.js then draws nothing.
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}

		return With(config, "themeVariables", variables);
	}

	/// <summary><c>addDirective</c>: <c>sanitizeDirective</c>, then the font family copied into the theme variables.</summary>
	private static MermaidValue AddDirective(MermaidValue preamble, string? levels) =>
		CopyFontFamily(SanitizeDirective(preamble, levels) is { Kind: MermaidValueKind.Mapping } directive ? directive : Empty());

	/// <summary>A truthy <c>fontFamily</c> becomes <c>themeVariables.fontFamily</c> unless that is truthy already.</summary>
	private static MermaidValue CopyFontFamily(MermaidValue config)
	{
		if (config["fontFamily"] is not { } fontFamily || !Truthy(fontFamily) || (config["themeVariables"]?["fontFamily"] is { } set && Truthy(set)))
		{
			return config;
		}

		var variables = config["themeVariables"] is { Kind: MermaidValueKind.Mapping } existing
			? new OrderedDictionary<string, MermaidValue>(existing.Entries, StringComparer.Ordinal)
			: new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		variables["fontFamily"] = fontFamily;
		return With(config, "themeVariables", MermaidValue.FromEntries(variables));
	}

	/// <summary>
	/// <c>getDiagramConfigKey</c> in <c>packages/mermaid/src/diagram-api/diagramConfigKeys.ts</c>: the config key of a
	/// diagram type whose id is not its key. STM's own type <c>sql</c> draws an ER diagram, so its key is that type's.
	/// </summary>
	public static string DiagramConfigKey(string diagramType) => diagramType switch
	{
		"flowchart-v2" or "flowchart-elk" => "flowchart",
		"classDiagram" => "class",
		"stateDiagram" => "state",
		"xychart" => "xyChart",
		Diagrams.AddedTypes.Sql => "er",
		"railroadAbnf" or "railroadEbnf" or "railroadPeg" => "railroad",
		_ => diagramType,
	};

	/// <summary>
	/// <c>assignWithDepth</c> in <c>packages/mermaid/src/assignWithDepth.ts</c>, with its default depth of 2. It
	/// returns what the JavaScript returns, which is <paramref name="dst"/> changed in place in most cases.
	/// </summary>
	public static MermaidValue Assign(MermaidValue dst, MermaidValue src, int depth = 2)
	{
		// A copy of src into an empty mapping equals src when it drops nothing, and values do not change, so src serves
		// as the copy and the cached configs share its mappings.
		if (dst.Kind == MermaidValueKind.Mapping && dst.Entries.Count == 0 && CopiesWhole(src))
		{
			return src;
		}

		if (src.Kind == MermaidValueKind.Sequence)
		{
			if (dst.Kind == MermaidValueKind.Sequence)
			{
				// Array.prototype.includes compares objects by reference, so only equal scalars are left out.
				var items = new List<MermaidValue>(dst.Items);
				foreach (var item in src.Items)
				{
					if (IsObject(item) || !items.Contains(item))
					{
						items.Add(item);
					}
				}

				return MermaidValue.FromItems(items);
			}

			// Each item is assigned into dst for its change in place. A call that would return its source is dropped.
			foreach (var item in src.Items)
			{
				if (dst.Kind == MermaidValueKind.Mapping && IsObject(item))
				{
					dst = Assign(dst, item, depth);
				}
			}

			return dst;
		}

		if (dst.Kind == MermaidValueKind.Null || depth <= 0)
		{
			if (!IsObject(dst) || src.Kind is not (MermaidValueKind.Mapping or MermaidValueKind.Null))
			{
				return src;
			}

			// Object.assign. A null source and an array target are left as they are.
			if (src.Kind == MermaidValueKind.Null || dst.Kind == MermaidValueKind.Sequence)
			{
				return dst;
			}

			var assigned = new OrderedDictionary<string, MermaidValue>(dst.Entries, StringComparer.Ordinal);
			foreach (var (key, value) in src.Entries)
			{
				assigned[key] = value;
			}

			return MermaidValue.FromEntries(assigned);
		}

		if (src.Kind != MermaidValueKind.Mapping || dst.Kind != MermaidValueKind.Mapping)
		{
			return dst;
		}

		var entries = new OrderedDictionary<string, MermaidValue>(dst.Entries, StringComparer.Ordinal);
		foreach (var (key, value) in src.Entries)
		{
			entries.TryGetValue(key, out var existing);
			if (IsObject(value))
			{
				existing ??= value.Kind == MermaidValueKind.Sequence ? MermaidValue.FromItems([]) : Empty();
				if (IsObject(existing) || existing.Kind == MermaidValueKind.Null)
				{
					entries[key] = Assign(existing, value, depth - 1);
				}
			}
			else if (value.Kind != MermaidValueKind.Null && (existing is null || !(IsObject(existing) || existing.Kind == MermaidValueKind.Null)))
			{
				entries[key] = value;
			}
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// <c>sanitizeDirective</c> in <c>packages/mermaid/src/utils/sanitizeDirective.ts</c>. It drops keys that are not
	/// config key names, look like prototype keys or hold null, checks the values of the dictionary keys, balances the
	/// braces of CSS keys and empties a theme variable with characters outside its safe set. It keeps the numbers of
	/// STM's own <c>dread</c> block, what <see cref="LevelConfig.Sanitize"/> keeps of the block <paramref name="levels"/> of a type
	/// drawn one level at a time and the two names of its <c>handDrawn</c>, which mermaid.js drops.
	/// </summary>
	public static MermaidValue SanitizeDirective(MermaidValue value, string? levels)
	{
		if (value.Kind == MermaidValueKind.Sequence)
		{
			var items = new List<MermaidValue>(value.Items.Count);
			foreach (var item in value.Items)
			{
				items.Add(SanitizeDirective(item, levels));
			}

			return MermaidValue.FromItems(items);
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return value;
		}

		var entries = new OrderedDictionary<string, MermaidValue>(value.Entries.Count, StringComparer.Ordinal);
		foreach (var (key, item) in value.Entries)
		{
			// The dread block is STM's own, which mermaid.js's key names do not have. Its numbers are kept and nothing else.
			if (key == DreadConfig.Key && item.Kind == MermaidValueKind.Mapping)
			{
				entries[key] = DreadConfig.Sanitize(item);
				continue;
			}

			if (key == levels && item.Kind == MermaidValueKind.Mapping)
			{
				entries[key] = LevelConfig.Sanitize(item);
				continue;
			}

			// handDrawn is STM's own too, and only its two names are kept.
			if (key == MermaidConfig.HandDrawnDetailKey && MermaidConfig.ReadHandDrawnDetail(item) is not null)
			{
				entries[key] = item;
				continue;
			}

			if (IsPrototypeKey(key) || !ConfigKeys.Contains(key) || item.Kind == MermaidValueKind.Null)
			{
				continue;
			}

			if (IsObject(item))
			{
				entries[key] = key switch
				{
					"nodeColors" => SanitizeDictionary(item, IsColor),
					"filenameIcons" or "extensionIcons" => SanitizeDictionary(item, IsIcon),
					_ => SanitizeDirective(item, levels),
				};
				continue;
			}

			entries[key] = item.Kind == MermaidValueKind.String && IsCssKey(key) ? MermaidValue.FromString(SanitizeCss(item.String)) : item;
		}

		if (entries.TryGetValue("themeVariables", out var variables) && variables.Kind == MermaidValueKind.Mapping)
		{
			var safe = new OrderedDictionary<string, MermaidValue>(variables.Entries, StringComparer.Ordinal);
			foreach (var (name, variable) in variables.Entries)
			{
				if (variable.Kind == MermaidValueKind.String && !IsSafeThemeValue(variable.String))
				{
					safe[name] = MermaidValue.FromString("");
				}
			}

			entries["themeVariables"] = MermaidValue.FromEntries(safe);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// <c>sanitize</c> in config.ts: at every depth it drops the locked keys, which are <c>secure</c> and the site
	/// config's <c>secure</c> list, keys that start with <c>__</c>, and strings with <c>&lt;</c>, <c>&gt;</c> or
	/// <c>url(data:</c>. The focus and the open rows of the block <paramref name="levels"/> of a type of STM's own drawn
	/// one level at a time keep their <c>&gt;</c>.
	/// </summary>
	public static MermaidValue Sanitize(MermaidValue options, IReadOnlyList<string> secure, string? levels)
	{
		if (options.Kind == MermaidValueKind.Sequence)
		{
			var items = new List<MermaidValue>(options.Items.Count);
			foreach (var item in options.Items)
			{
				if (!IsUnsafeString(item))
				{
					items.Add(Sanitize(item, secure, levels));
				}
			}

			return MermaidValue.FromItems(items);
		}

		if (options.Kind != MermaidValueKind.Mapping)
		{
			return options;
		}

		var entries = new OrderedDictionary<string, MermaidValue>(options.Entries.Count, StringComparer.Ordinal);
		foreach (var (key, item) in options.Entries)
		{
			if (key == "secure" || IsSecure(secure, key) || key.StartsWith("__", StringComparison.Ordinal) || IsUnsafeString(item))
			{
				continue;
			}

			// A focus and an open row name their way down with '>', and nothing that LevelConfig.Sanitize keeps is drawn.
			if (key == levels && item.Kind == MermaidValueKind.Mapping)
			{
				var block = LevelConfig.Sanitize(item);
				foreach (var name in secure)
				{
					block = Without(block, name);
				}

				entries[key] = block;
				continue;
			}

			entries[key] = Sanitize(item, secure, levels);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// <c>resolveAppearance</c>: for <c>theme</c>, <c>look</c> and <c>layout</c>, the first usable value of the layers,
	/// each read at the diagram's section and then at the top, goes to the top and to a section key that is set.
	/// </summary>
	private static MermaidValue ResolveAppearance(MermaidValue config, string diagramConfigKey, MermaidValue[] layers, IThemeProvider themes)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(config.Entries, StringComparer.Ordinal);
		var section = entries.TryGetValue(diagramConfigKey, out var found) && found.Kind == MermaidValueKind.Mapping
			? new OrderedDictionary<string, MermaidValue>(found.Entries, StringComparer.Ordinal)
			: null;
		foreach (var key in AppearanceKeys)
		{
			foreach (var layer in layers)
			{
				if (ReadAppearance(layer, diagramConfigKey, key, themes) is not { } value)
				{
					continue;
				}

				entries[key] = value;
				if (section is not null && section.ContainsKey(key))
				{
					section[key] = value;
				}

				break;
			}
		}

		if (section is not null)
		{
			entries[diagramConfigKey] = MermaidValue.FromEntries(section);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static MermaidValue? ReadAppearance(MermaidValue layer, string diagramConfigKey, string key, IThemeProvider themes)
	{
		if (layer[diagramConfigKey]?[key] is { } scoped && IsUsableAppearance(key, scoped, themes))
		{
			return scoped;
		}

		return layer[key] is { } top && IsUsableAppearance(key, top, themes) ? top : null;
	}

	/// <summary>A theme a theme answers to, or <c>"null"</c>, a look of the schema's enum, or any layout.</summary>
	private static bool IsUsableAppearance(string key, MermaidValue value, IThemeProvider themes) => key switch
	{
		"theme" => IsString(value, "null") || IsTheme(value, themes),
		"look" => value.Kind == MermaidValueKind.String && value.String is "classic" or "handDrawn" or "neo",
		_ => true,
	};

	private static bool IsTheme(MermaidValue value, IThemeProvider themes) =>
		value.Kind == MermaidValueKind.String && themes.HasTheme(value.String);

	private static bool IsSecure(IReadOnlyList<string> secure, string key)
	{
		foreach (var name in secure)
		{
			if (string.Equals(name, key, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	private static List<string> Secure(MermaidValue site)
	{
		var keys = new List<string>();
		if (site["secure"] is { Kind: MermaidValueKind.Sequence } secure)
		{
			foreach (var item in secure.Items)
			{
				if (item.Kind == MermaidValueKind.String)
				{
					keys.Add(item.String);
				}
			}
		}

		return keys;
	}

	/// <summary><c>sanitizeDictionaryConfig</c>: drops each entry whose key looks like a prototype key or whose value is not a matching string.</summary>
	private static MermaidValue SanitizeDictionary(MermaidValue dictionary, Func<string, bool> matches)
	{
		bool Keep(string key, MermaidValue value) =>
			!IsPrototypeKey(key) && value.Kind == MermaidValueKind.String && matches(value.String);

		if (dictionary.Kind == MermaidValueKind.Sequence)
		{
			var items = new List<MermaidValue>();
			for (var i = 0; i < dictionary.Items.Count; i++)
			{
				if (Keep(i.ToString(CultureInfo.InvariantCulture), dictionary.Items[i]))
				{
					items.Add(dictionary.Items[i]);
				}
			}

			return MermaidValue.FromItems(items);
		}

		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, value) in dictionary.Entries)
		{
			if (Keep(key, value))
			{
				entries[key] = value;
			}
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary><c>sanitizeCss</c>: the text, or an error comment when a <c>}</c> comes before its <c>{</c> or the counts differ.</summary>
	private static string SanitizeCss(string css)
	{
		var open = 0;
		var close = 0;
		foreach (var c in css)
		{
			if (open < close)
			{
				return UnbalancedCss;
			}

			if (c == '{')
			{
				open++;
			}
			else if (c == '}')
			{
				close++;
			}
		}

		return open == close ? css : UnbalancedCss;
	}

	private static bool IsCssKey(string key) =>
		key.Contains("themeCSS", StringComparison.Ordinal) || key.Contains("fontFamily", StringComparison.Ordinal) || key.Contains("altFontFamily", StringComparison.Ordinal);

	private static bool IsPrototypeKey(string key) =>
		key.StartsWith("__", StringComparison.Ordinal) || key.Contains("proto", StringComparison.Ordinal) || key.Contains("constr", StringComparison.Ordinal);

	private static bool IsUnsafeString(MermaidValue value) =>
		value.Kind == MermaidValueKind.String
		&& (value.String.Contains('<', StringComparison.Ordinal) || value.String.Contains('>', StringComparison.Ordinal) || value.String.Contains("url(data:", StringComparison.Ordinal));

	/// <summary><c>/^[\d "#%(),.;A-Za-z]+$/</c>.</summary>
	private static bool IsSafeThemeValue(string text)
	{
		foreach (var c in text)
		{
			if (!(char.IsAsciiLetterOrDigit(c) || c is ' ' or '"' or '#' or '%' or '(' or ')' or ',' or '.' or ';'))
			{
				return false;
			}
		}

		return text.Length > 0;
	}

	/// <summary><c>/^#[\da-f]{3,8}$|^rgb\([\d\s%,.]+\)$|^hsl\([\d\s%,.]+\)$|^[a-z]+$/i</c>.</summary>
	private static bool IsColor(string text)
	{
		if (text.Length is >= 4 and <= 9 && text[0] == '#')
		{
			return !text.AsSpan(1).ContainsAnyExcept(HexDigits);
		}

		if (text.Length > 5 && (text.StartsWith("rgb(", StringComparison.OrdinalIgnoreCase) || text.StartsWith("hsl(", StringComparison.OrdinalIgnoreCase)) && text[^1] == ')')
		{
			foreach (var c in text.AsSpan(4, text.Length - 5))
			{
				if (!(char.IsAsciiDigit(c) || c is '%' or ',' or '.' || PreambleParser.IsSpace(c)))
				{
					return false;
				}
			}

			return true;
		}

		foreach (var c in text)
		{
			if (!char.IsAsciiLetter(c))
			{
				return false;
			}
		}

		return text.Length > 0;
	}

	/// <summary><c>/^[\w-]+(?::[\w-]+)?$/</c>: a word, or two words with a colon between.</summary>
	private static bool IsIcon(string text)
	{
		var colon = text.IndexOf(':', StringComparison.Ordinal);
		return colon < 0 ? IsIconWord(text) : IsIconWord(text[..colon]) && IsIconWord(text[(colon + 1)..]);
	}

	private static bool IsIconWord(string text)
	{
		foreach (var c in text)
		{
			if (!(char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
			{
				return false;
			}
		}

		return text.Length > 0;
	}

	/// <summary>JavaScript's truthiness.</summary>
	private static bool Truthy(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.Null => false,
		MermaidValueKind.Boolean => value.Boolean,
		MermaidValueKind.Number => value.Number != 0 && !double.IsNaN(value.Number),
		MermaidValueKind.String => value.String.Length > 0,
		_ => true,
	};

	private static bool IsString(MermaidValue value, string text) => value.Kind == MermaidValueKind.String && value.String == text;

	private static bool IsObject(MermaidValue value) => value.Kind is MermaidValueKind.Mapping or MermaidValueKind.Sequence;

	// A mapping whose values, at every depth, are mappings of the same kind or scalars that are not null. Assigning it into
	// an empty mapping copies every key in order and changes no value.
	private static bool CopiesWhole(MermaidValue value)
	{
		if (value.Kind != MermaidValueKind.Mapping)
		{
			return false;
		}

		foreach (var (_, entry) in value.Entries)
		{
			if (entry.Kind is MermaidValueKind.Null or MermaidValueKind.Sequence || (entry.Kind == MermaidValueKind.Mapping && !CopiesWhole(entry)))
			{
				return false;
			}
		}

		return true;
	}

	private static MermaidValue Empty() => MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal));

	private static MermaidValue With(MermaidValue mapping, string key, MermaidValue value)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(mapping.Entries, StringComparer.Ordinal);
		entries[key] = value;
		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// <paramref name="config"/> with the list of open rows that the diagram's block <paramref name="levels"/> gives in
	/// place of the site config's. <see cref="Assign"/> adds the items of one list to the other, and the order and the
	/// number of open rows have a meaning.
	/// </summary>
	private static MermaidValue WithOpenRows(MermaidValue config, MermaidValue diagram, string? levels) =>
		levels is not null && diagram[levels]?[LevelConfig.OpenKey] is { } open && config[levels] is { Kind: MermaidValueKind.Mapping } block
			? With(config, levels, With(block, LevelConfig.OpenKey, open))
			: config;

	private static MermaidValue Without(MermaidValue mapping, string key)
	{
		if (mapping[key] is null)
		{
			return mapping;
		}

		var entries = new OrderedDictionary<string, MermaidValue>(mapping.Entries, StringComparer.Ordinal);
		entries.Remove(key);
		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// What <see cref="Assign"/> of a mapping at <paramref name="depth"/> leaves at one key that holds
	/// <paramref name="existing"/>, or is missing when that is <c>null</c>, when the source's key holds
	/// <paramref name="value"/>. <c>null</c> is a missing key.
	/// </summary>
	private static MermaidValue? AssignKey(MermaidValue? existing, MermaidValue value, int depth)
	{
		if (IsObject(value))
		{
			existing ??= value.Kind == MermaidValueKind.Sequence ? MermaidValue.FromItems([]) : Empty();
			return IsObject(existing) || existing.Kind == MermaidValueKind.Null ? Assign(existing, value, depth - 1) : existing;
		}

		return value.Kind != MermaidValueKind.Null && (existing is null || !(IsObject(existing) || existing.Kind == MermaidValueKind.Null))
			? value
			: existing;
	}
}
