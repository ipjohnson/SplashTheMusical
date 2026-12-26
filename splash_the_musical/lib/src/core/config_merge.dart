// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ConfigMerge {
	static const String UnbalancedCss = "{ /* ERROR: Unbalanced CSS */ }";
	static final List<String?> AppearanceKeys = ConfigMerge.buildAppearanceKeys();
	static final SearchValues HexDigits = SearchValues(chars("0123456789abcdefABCDEF"), 0, 22);

	static List<String?> buildAppearanceKeys() {
		return <String?>["theme", "look", "layout"];
	}

	static MermaidValue get defaults {
		return MermaidValue.defaultConfig;
	}

	static MermaidValue get assignedDefaults {
		return MermaidValue.assignedDefaultConfig;
	}

	static MermaidValue assignToEmpty(MermaidValue value) {
		return ConfigMerge.assign(ConfigMerge.empty(), value, 2);
	}

	static MermaidValue applyMermaidValueMermaidValueStringIThemeProvider(MermaidValue? siteOptions, MermaidValue preamble, String diagramType, IThemeProvider? themes) {
		return ConfigMerge.applyConfigSiteMermaidValueString(ConfigSite(siteOptions, themes ?? MermaidThemes.default_, null, false, null), preamble, diagramType);
	}

	static MermaidValue applyConfigSiteMermaidValueString(ConfigSite site, MermaidValue preamble, String diagramType) {
		ConfigMergeInitialized initialized = site.initialized;
		IThemeProvider themes = site.themes;
		MermaidValue directive = ConfigMerge.addDirective(preamble);
		directive = ConfigMerge.sanitize(directive, initialized.secure);
		MermaidValue sumOfDirectives = ConfigMerge.assign(ConfigMerge.empty(), directive, 2);
		MermaidValue config = ConfigMerge.assign(initialized.siteCopy, sumOfDirectives, 2);
		config = ConfigMerge.resolveAppearance(config, ConfigMerge.diagramConfigKey(diagramType), <MermaidValue?>[sumOfDirectives, initialized.delta, ConfigMerge.defaults], themes);
		return ConfigMerge.applyTheme(config, initialized, sumOfDirectives, themes);
	}

	static MermaidValue site(MermaidValue? siteOptions, IThemeProvider? themes) {
		return (ConfigSite(siteOptions, themes ?? MermaidThemes.default_, null, false, null)).initialized.site;
	}

	static MermaidValue? underSite(MermaidValue? configDefaults, MermaidValue? siteOptions) {
		if ((!((configDefaults != null) && (configDefaults!.kind == 5))) || (configDefaults!.entries.length == 0)) {
			return siteOptions;
		}
		MermaidValue options = ConfigMerge.copyFontFamily(ConfigMerge.assign(ConfigMerge.empty(), ConfigMerge.without(configDefaults!, "secure"), 2));
		return ((siteOptions != null) && (siteOptions!.kind == 5)) ? ConfigMerge.assign(options, ConfigMerge.copyFontFamily(siteOptions!), 2) : options;
	}

	static ConfigMergeInitialized initialize(MermaidValue? siteOptions, IThemeProvider themes) {
		MermaidValue options = ((siteOptions != null) && (siteOptions!.kind == 5)) ? ConfigMerge.assign(ConfigMerge.empty(), siteOptions!, 2) : ConfigMerge.empty();
		options = ConfigMerge.copyFontFamily(options);
		MermaidValue fromInitialize = ConfigMerge.assign(ConfigMerge.empty(), options, 2);
		MermaidValue? theme = options.getItem("theme");
		String themeName;
		if (((theme != null) && ConfigMerge.truthy(theme!)) && ConfigMerge.isTheme(theme!, themes)) {
			themeName = theme!.string;
		} else {
			if (((theme != null) && (theme!.kind != 0)) && (!ConfigMerge.isString(theme!, "null"))) {
				options = ConfigMerge.with_(options, "theme", MermaidValue.fromString("default"));
			}
			themeName = "default";
		}
		MermaidValue? themeOverrides = options.getItem("themeVariables");
		options = ConfigMerge.with_(options, "themeVariables", ConfigMerge.empty());
		MermaidValue site = ConfigMerge.assign(ConfigMerge.assignedDefaults, options, 2);
		return ConfigMergeInitialized(site, ConfigMerge.assign(ConfigMerge.empty(), site, 2), ConfigMerge.assign(ConfigMerge.empty(), options, 2), ConfigMerge.assign(ConfigMerge.empty(), fromInitialize, 2).getItem("themeVariables"), ConfigMerge.secure(site), themeName, themeOverrides, themes);
	}

	static MermaidValue applyTheme(MermaidValue config, ConfigMergeInitialized site, MermaidValue sumOfDirectives, IThemeProvider themes) {
		MermaidValue? theme = config.getItem("theme");
		MermaidValue? set = null;
		bool overridden = (((set = sumOfDirectives.getItem("theme")) != null) && ConfigMerge.truthy(set!)) || (!((theme == null) ? (site.theme == null) : ((site.theme != null) && (theme! == site.theme!))));
		if (((!overridden) || (theme == null)) || (!ConfigMerge.isTheme(theme!, themes))) {
			MermaidValue? copied = site.copiedVariables;
			MermaidValue? merged = null;
			if ((merged = sumOfDirectives.getItem("themeVariables")) != null) {
				copied = ConfigMerge.assignKey(copied, merged!, 2);
			}
			return (copied == null) ? ConfigMerge.without(config, "themeVariables") : ConfigMerge.with_(config, "themeVariables", copied!);
		}
		MermaidValue? initialized = site.initializedVariables;
		MermaidValue overrides = ((initialized != null) && ConfigMerge.truthy(initialized!)) ? initialized! : ConfigMerge.empty();
		MermaidValue? directed = null;
		if ((directed = sumOfDirectives.getItem("themeVariables")) != null) {
			overrides = ConfigMerge.assign(overrides, directed!, 2);
		}
		MermaidValue variables;
		try {
			variables = themes.getThemeVariables(theme!.string, overrides);
		} catch (t5899_e) {
			if (t5899_e is MermaidFormatException) {
				MermaidFormatException e = t5899_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
		return ConfigMerge.with_(config, "themeVariables", variables);
	}

	static MermaidValue addDirective(MermaidValue preamble) {
		MermaidValue? directive = null;
		return ConfigMerge.copyFontFamily((((directive = ConfigMerge.sanitizeDirective(preamble)) != null) && (directive!.kind == 5)) ? directive! : ConfigMerge.empty());
	}

	static MermaidValue copyFontFamily(MermaidValue config) {
		MermaidValue? fontFamily = null;
		MermaidValue? set = null;
		if ((((fontFamily = config.getItem("fontFamily")) == null) || (!ConfigMerge.truthy(fontFamily!))) || (((set = (config.getItem("themeVariables") == null) ? null : config.getItem("themeVariables")!.getItem("fontFamily")) != null) && ConfigMerge.truthy(set!))) {
			return config;
		}
		MermaidValue? existing = null;
		Map<String, MermaidValue> variables = (((existing = config.getItem("themeVariables")) != null) && (existing!.kind == 5)) ? (Map<String, MermaidValue>.of(existing!.entries)) : (<String, MermaidValue>{});
		variables["fontFamily"] = fontFamily!;
		return ConfigMerge.with_(config, "themeVariables", MermaidValue.fromEntries(variables));
	}

	static String diagramConfigKey(String diagramType) {
		return ((diagramType == "flowchart-v2") || (diagramType == "flowchart-elk")) ? "flowchart" : ((diagramType == "classDiagram") ? "class" : ((diagramType == "stateDiagram") ? "state" : ((diagramType == "xychart") ? "xyChart" : ((((diagramType == "railroadAbnf") || (diagramType == "railroadEbnf")) || (diagramType == "railroadPeg")) ? "railroad" : diagramType))));
	}

	static MermaidValue assign(MermaidValue dst, MermaidValue src, int depth) {
		if (((dst.kind == 5) && (dst.entries.length == 0)) && ConfigMerge.copiesWhole(src)) {
			return src;
		}
		if (src.kind == 4) {
			if (dst.kind == 4) {
				List<MermaidValue> items = List.of(dst.items);
				List<MermaidValue> t5906_l = src.items;
				int t5907_n = t5906_l.length;
				for (int t5908_i = 0; t5908_i < t5907_n; t5908_i++) {
					MermaidValue item = t5906_l[t5908_i];
					{
						if (ConfigMerge.isObject(item) || (!(ListMembers.findIndex<MermaidValue>(items, (MermaidValue t5909_e) => t5909_e == item) >= 0))) {
							items.add(item);
						}
					}
				}
				return MermaidValue.fromItems(items);
			}
			List<MermaidValue> t5910_l = src.items;
			int t5911_n = t5910_l.length;
			for (int t5912_i = 0; t5912_i < t5911_n; t5912_i++) {
				MermaidValue item = t5910_l[t5912_i];
				{
					if ((dst.kind == 5) && ConfigMerge.isObject(item)) {
						dst = ConfigMerge.assign(dst, item, depth);
					}
				}
			}
			return dst;
		}
		if ((dst.kind == 0) || (depth <= 0)) {
			int t5913_p = 0;
			if ((!ConfigMerge.isObject(dst)) || (!(((t5913_p = src.kind) == 5) || (t5913_p == 0)))) {
				return src;
			}
			if ((src.kind == 0) || (dst.kind == 4)) {
				return dst;
			}
			Map<String, MermaidValue> assigned = Map<String, MermaidValue>.of(dst.entries);
			for (final MapEntry(key: key, value: value) in src.entries.entries) {
				{
					assigned[key] = value;
				}
			}
			return MermaidValue.fromEntries(assigned);
		}
		if ((src.kind != 5) || (dst.kind != 5)) {
			return dst;
		}
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(dst.entries);
		for (final MapEntry(key: key, value: value) in src.entries.entries) {
			{
				List<MermaidValue?> existing = List<MermaidValue?>.filled(1, null);
				dictionaryTryGetValue<String, MermaidValue>(entries, key, existing, null);
				if (ConfigMerge.isObject(value)) {
					existing[0] = existing[0] ?? ((value.kind == 4) ? MermaidValue.fromItems(<MermaidValue>[]) : ConfigMerge.empty());
					if (ConfigMerge.isObject(existing[0]!) || (existing[0]!.kind == 0)) {
						entries[key] = ConfigMerge.assign(existing[0]!, value, depth - 1);
					}
				} else if ((value.kind != 0) && ((existing[0] == null) || (!(ConfigMerge.isObject(existing[0]!) || (existing[0]!.kind == 0))))) {
					entries[key] = value;
				}
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue sanitizeDirective(MermaidValue value) {
		if (value.kind == 4) {
			List<MermaidValue> items = <MermaidValue>[];
			List<MermaidValue> t5916_l = value.items;
			int t5917_n = t5916_l.length;
			for (int t5918_i = 0; t5918_i < t5917_n; t5918_i++) {
				MermaidValue item = t5916_l[t5918_i];
				{
					items.add(ConfigMerge.sanitizeDirective(item));
				}
			}
			return MermaidValue.fromItems(items);
		}
		if (value.kind != 5) {
			return value;
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: item) in value.entries.entries) {
			{
				if ((key == "dread") && (item.kind == 5)) {
					entries[key] = DreadConfig.sanitize(item);
					continue;
				}
				if (LevelConfig.isBlock(key) && (item.kind == 5)) {
					entries[key] = LevelConfig.sanitize(item);
					continue;
				}
				if ((ConfigMerge.isPrototypeKey(key) || (!ConfigKeys.contains(key))) || (item.kind == 0)) {
					continue;
				}
				if (ConfigMerge.isObject(item)) {
					entries[key] = (key == "nodeColors") ? ConfigMerge.sanitizeDictionary(item, ConfigMerge.isColor) : (((key == "filenameIcons") || (key == "extensionIcons")) ? ConfigMerge.sanitizeDictionary(item, ConfigMerge.isIcon) : ConfigMerge.sanitizeDirective(item));
					continue;
				}
				entries[key] = ((item.kind == 3) && ConfigMerge.isCssKey(key)) ? MermaidValue.fromString(ConfigMerge.sanitizeCss(item.string)) : item;
			}
		}
		List<MermaidValue?> variables = List<MermaidValue?>.filled(1, null);
		if ((dictionaryTryGetValue<String, MermaidValue>(entries, "themeVariables", variables, null)) && (variables[0]!.kind == 5)) {
			Map<String, MermaidValue> safe = Map<String, MermaidValue>.of(variables[0]!.entries);
			for (final MapEntry(key: name, value: variable) in variables[0]!.entries.entries) {
				{
					if ((variable.kind == 3) && (!ConfigMerge.isSafeThemeValue(variable.string))) {
						safe[name] = MermaidValue.fromString("");
					}
				}
			}
			entries["themeVariables"] = MermaidValue.fromEntries(safe);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue sanitize(MermaidValue options, List<String> secure) {
		if (options.kind == 4) {
			List<MermaidValue> items = <MermaidValue>[];
			List<MermaidValue> t5921_l = options.items;
			int t5922_n = t5921_l.length;
			for (int t5923_i = 0; t5923_i < t5922_n; t5923_i++) {
				MermaidValue item = t5921_l[t5923_i];
				{
					if (!ConfigMerge.isUnsafeString(item)) {
						items.add(ConfigMerge.sanitize(item, secure));
					}
				}
			}
			return MermaidValue.fromItems(items);
		}
		if (options.kind != 5) {
			return options;
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: item) in options.entries.entries) {
			{
				if ((((key == "secure") || ConfigMerge.isSecure(secure, key)) || key.startsWith("__")) || ConfigMerge.isUnsafeString(item)) {
					continue;
				}
				if (LevelConfig.isBlock(key) && (item.kind == 5)) {
					MermaidValue block = LevelConfig.sanitize(item);
					entries[key] = ConfigMerge.isSecure(secure, "focus") ? ConfigMerge.without(block, "focus") : block;
					continue;
				}
				entries[key] = ConfigMerge.sanitize(item, secure);
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue resolveAppearance(MermaidValue config, String diagramConfigKey, List<MermaidValue?> layers, IThemeProvider themes) {
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(config.entries);
		List<MermaidValue?> found = List<MermaidValue?>.filled(1, null);
		Map<String, MermaidValue>? section = ((dictionaryTryGetValue<String, MermaidValue>(entries, diagramConfigKey, found, null)) && (found[0]!.kind == 5)) ? (Map<String, MermaidValue>.of(found[0]!.entries)) : null;
		List<String?> t5925_a = ConfigMerge.AppearanceKeys;
		int t5926_o = 0;
		int t5927_n = ConfigMerge.AppearanceKeys.length;
		for (int t5928_i = 0; t5928_i < t5927_n; t5928_i++) {
			String key = t5925_a[t5926_o + t5928_i]!;
			{
				List<MermaidValue?> t5929_a = layers;
				int t5930_o = 0;
				int t5931_n = layers.length;
				for (int t5932_i = 0; t5932_i < t5931_n; t5932_i++) {
					MermaidValue layer = t5929_a[t5930_o + t5932_i]!;
					{
						MermaidValue? value = null;
						if ((value = ConfigMerge.readAppearance(layer, diagramConfigKey, key, themes)) == null) {
							continue;
						}
						entries[key] = value!;
						if ((section != null) && section!.containsKey(key)) {
							section![key] = value!;
						}
						break;
					}
				}
			}
		}
		if (section != null) {
			entries[diagramConfigKey] = MermaidValue.fromEntries(section!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue? readAppearance(MermaidValue layer, String diagramConfigKey, String key, IThemeProvider themes) {
		MermaidValue? scoped = null;
		if (((scoped = (layer.getItem(diagramConfigKey) == null) ? null : layer.getItem(diagramConfigKey)!.getItem(key)) != null) && ConfigMerge.isUsableAppearance(key, scoped!, themes)) {
			return scoped!;
		}
		MermaidValue? top = null;
		return (((top = layer.getItem(key)) != null) && ConfigMerge.isUsableAppearance(key, top!, themes)) ? top! : null;
	}

	static bool isUsableAppearance(String key, MermaidValue value, IThemeProvider themes) {
		String t5936_p;
		return (key == "theme") ? (ConfigMerge.isString(value, "null") || ConfigMerge.isTheme(value, themes)) : ((key == "look") ? ((value.kind == 3) && ((((t5936_p = value.string) == "classic") || (t5936_p == "handDrawn")) || (t5936_p == "neo"))) : true);
	}

	static bool isTheme(MermaidValue value, IThemeProvider themes) {
		return (value.kind == 3) && themes.hasTheme(value.string);
	}

	static bool isSecure(List<String> secure, String key) {
		List<String> t5937_l = secure;
		int t5938_n = t5937_l.length;
		for (int t5939_i = 0; t5939_i < t5938_n; t5939_i++) {
			String name = t5937_l[t5939_i];
			{
				if (name == key) {
					return true;
				}
			}
		}
		return false;
	}

	static List<String> secure(MermaidValue site) {
		List<String> keys = <String>[];
		MermaidValue? secure = null;
		if (((secure = site.getItem("secure")) != null) && (secure!.kind == 4)) {
			List<MermaidValue> t5942_l = secure!.items;
			int t5943_n = t5942_l.length;
			for (int t5944_i = 0; t5944_i < t5943_n; t5944_i++) {
				MermaidValue item = t5942_l[t5944_i];
				{
					if (item.kind == 3) {
						keys.add(item.string);
					}
				}
			}
		}
		return keys;
	}

	static MermaidValue sanitizeDictionary(MermaidValue dictionary, bool Function(String) matches) {
		bool keep(String key, MermaidValue value) => ((!ConfigMerge.isPrototypeKey(key)) && (value.kind == 3)) && matches(value.string);
		if (dictionary.kind == 4) {
			List<MermaidValue> items = <MermaidValue>[];
			for (int i = 0; i < dictionary.items.length; i++) {
				if (keep(i.toString(), dictionary.items[i])) {
					items.add(dictionary.items[i]);
				}
			}
			return MermaidValue.fromItems(items);
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: value) in dictionary.entries.entries) {
			{
				if (keep(key, value)) {
					entries[key] = value;
				}
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static String sanitizeCss(String css) {
		int open = 0;
		int close = 0;
		String t5946_l = css;
		int t5947_n = t5946_l.length;
		for (int t5948_i = 0; t5948_i < t5947_n; t5948_i++) {
			int c = t5946_l.codeUnitAt(t5948_i);
			{
				if (open < close) {
					return "{ /* ERROR: Unbalanced CSS */ }";
				}
				if (c == 123) {
					open++;
				} else if (c == 125) {
					close++;
				}
			}
		}
		return (open == close) ? css : "{ /* ERROR: Unbalanced CSS */ }";
	}

	static bool isCssKey(String key) {
		return (key.contains("themeCSS") || key.contains("fontFamily")) || key.contains("altFontFamily");
	}

	static bool isPrototypeKey(String key) {
		return (key.startsWith("__") || key.contains("proto")) || key.contains("constr");
	}

	static bool isUnsafeString(MermaidValue value) {
		return (value.kind == 3) && ((value.string.contains(String.fromCharCode(60)) || value.string.contains(String.fromCharCode(62))) || value.string.contains("url(data:"));
	}

	static bool isSafeThemeValue(String text) {
		String t5949_l = text;
		int t5950_n = t5949_l.length;
		for (int t5951_i = 0; t5951_i < t5950_n; t5951_i++) {
			int c = t5949_l.codeUnitAt(t5951_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || (((((((((c == 32) || (c == 34)) || (c == 35)) || (c == 37)) || (c == 40)) || (c == 41)) || (c == 44)) || (c == 46)) || (c == 59)))) {
					return false;
				}
			}
		}
		return text.length > 0;
	}

	static bool isColor(String text) {
		int t5952_p;
		if ((((t5952_p = text.length) >= 4) && (t5952_p <= 9)) && (text.codeUnitAt(0) == 35)) {
			return !SearchValues.containsAnyExcept(chars(text), 1, text.length - 1, ConfigMerge.HexDigits);
		}
		if (((text.length > 5) && (StringIgnoreCase.startsWithIgnoreCase(text, "rgb(") || StringIgnoreCase.startsWithIgnoreCase(text, "hsl("))) && (text.codeUnitAt(text.length - 1) == 41)) {
			Uint16List t5953_a = chars(text);
			int t5954_o = 4;
			int t5955_n = text.length - 5;
			for (int t5956_i = 0; t5956_i < t5955_n; t5956_i++) {
				int c = t5953_a[t5954_o + t5956_i];
				{
					if (!((CharIsAscii.isAsciiDigit(c) || (((c == 37) || (c == 44)) || (c == 46))) || PreambleParser.isSpace(c))) {
						return false;
					}
				}
			}
			return true;
		}
		String t5957_l = text;
		int t5958_n = t5957_l.length;
		for (int t5959_i = 0; t5959_i < t5958_n; t5959_i++) {
			int c = t5957_l.codeUnitAt(t5959_i);
			{
				if (!CharIsAscii.isAsciiLetter(c)) {
					return false;
				}
			}
		}
		return text.length > 0;
	}

	static bool isIcon(String text) {
		int colon = text.indexOf(String.fromCharCode(58));
		return (colon < 0) ? ConfigMerge.isIconWord(text) : (ConfigMerge.isIconWord(text.substring(0, colon)) && ConfigMerge.isIconWord(text.substring(colon + 1, text.length)));
	}

	static bool isIconWord(String text) {
		String t5960_l = text;
		int t5961_n = t5960_l.length;
		for (int t5962_i = 0; t5962_i < t5961_n; t5962_i++) {
			int c = t5960_l.codeUnitAt(t5962_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return text.length > 0;
	}

	static bool truthy(MermaidValue value) {
		int t5963_s;
		return ((t5963_s = value.kind) == 0) ? false : ((t5963_s == 1) ? value.boolean_ : ((t5963_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t5963_s == 3) ? (value.string.length > 0) : true)));
	}

	static bool isString(MermaidValue value, String text) {
		return (value.kind == 3) && (value.string == text);
	}

	static bool isObject(MermaidValue value) {
		int t5964_p;
		return ((t5964_p = value.kind) == 5) || (t5964_p == 4);
	}

	static bool copiesWhole(MermaidValue value) {
		if (value.kind != 5) {
			return false;
		}
		for (final MapEntry(value: entry) in value.entries.entries) {
			{
				int t5965_p;
				if ((((t5965_p = entry.kind) == 0) || (t5965_p == 4)) || ((entry.kind == 5) && (!ConfigMerge.copiesWhole(entry)))) {
					return false;
				}
			}
		}
		return true;
	}

	static MermaidValue empty() {
		return MermaidValue.fromEntries(<String, MermaidValue>{});
	}

	static MermaidValue with_(MermaidValue mapping, String key, MermaidValue value) {
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(mapping.entries);
		entries[key] = value;
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue without(MermaidValue mapping, String key) {
		if (mapping.getItem(key) == null) {
			return mapping;
		}
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(mapping.entries);
		dictionaryRemove(entries, key);
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue? assignKey(MermaidValue? existing, MermaidValue value, int depth) {
		if (ConfigMerge.isObject(value)) {
			existing = existing ?? ((value.kind == 4) ? MermaidValue.fromItems(<MermaidValue>[]) : ConfigMerge.empty());
			return (ConfigMerge.isObject(existing!) || (existing!.kind == 0)) ? ConfigMerge.assign(existing!, value, depth - 1) : existing!;
		}
		return ((value.kind != 0) && ((existing == null) || (!(ConfigMerge.isObject(existing!) || (existing!.kind == 0))))) ? value : existing;
	}
}
