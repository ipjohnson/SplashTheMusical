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
		} catch (t5871_e) {
			if (t5871_e is MermaidFormatException) {
				MermaidFormatException e = t5871_e;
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
				List<MermaidValue> t5878_l = src.items;
				int t5879_n = t5878_l.length;
				for (int t5880_i = 0; t5880_i < t5879_n; t5880_i++) {
					MermaidValue item = t5878_l[t5880_i];
					{
						if (ConfigMerge.isObject(item) || (!(ListMembers.findIndex<MermaidValue>(items, (MermaidValue t5881_e) => t5881_e == item) >= 0))) {
							items.add(item);
						}
					}
				}
				return MermaidValue.fromItems(items);
			}
			List<MermaidValue> t5882_l = src.items;
			int t5883_n = t5882_l.length;
			for (int t5884_i = 0; t5884_i < t5883_n; t5884_i++) {
				MermaidValue item = t5882_l[t5884_i];
				{
					if ((dst.kind == 5) && ConfigMerge.isObject(item)) {
						dst = ConfigMerge.assign(dst, item, depth);
					}
				}
			}
			return dst;
		}
		if ((dst.kind == 0) || (depth <= 0)) {
			int t5885_p = 0;
			if ((!ConfigMerge.isObject(dst)) || (!(((t5885_p = src.kind) == 5) || (t5885_p == 0)))) {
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
			List<MermaidValue> t5888_l = value.items;
			int t5889_n = t5888_l.length;
			for (int t5890_i = 0; t5890_i < t5889_n; t5890_i++) {
				MermaidValue item = t5888_l[t5890_i];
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
			List<MermaidValue> t5893_l = options.items;
			int t5894_n = t5893_l.length;
			for (int t5895_i = 0; t5895_i < t5894_n; t5895_i++) {
				MermaidValue item = t5893_l[t5895_i];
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
				entries[key] = ConfigMerge.sanitize(item, secure);
			}
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue resolveAppearance(MermaidValue config, String diagramConfigKey, List<MermaidValue?> layers, IThemeProvider themes) {
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(config.entries);
		List<MermaidValue?> found = List<MermaidValue?>.filled(1, null);
		Map<String, MermaidValue>? section = ((dictionaryTryGetValue<String, MermaidValue>(entries, diagramConfigKey, found, null)) && (found[0]!.kind == 5)) ? (Map<String, MermaidValue>.of(found[0]!.entries)) : null;
		List<String?> t5897_a = ConfigMerge.AppearanceKeys;
		int t5898_o = 0;
		int t5899_n = ConfigMerge.AppearanceKeys.length;
		for (int t5900_i = 0; t5900_i < t5899_n; t5900_i++) {
			String key = t5897_a[t5898_o + t5900_i]!;
			{
				List<MermaidValue?> t5901_a = layers;
				int t5902_o = 0;
				int t5903_n = layers.length;
				for (int t5904_i = 0; t5904_i < t5903_n; t5904_i++) {
					MermaidValue layer = t5901_a[t5902_o + t5904_i]!;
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
		String t5908_p;
		return (key == "theme") ? (ConfigMerge.isString(value, "null") || ConfigMerge.isTheme(value, themes)) : ((key == "look") ? ((value.kind == 3) && ((((t5908_p = value.string) == "classic") || (t5908_p == "handDrawn")) || (t5908_p == "neo"))) : true);
	}

	static bool isTheme(MermaidValue value, IThemeProvider themes) {
		return (value.kind == 3) && themes.hasTheme(value.string);
	}

	static bool isSecure(List<String> secure, String key) {
		List<String> t5909_l = secure;
		int t5910_n = t5909_l.length;
		for (int t5911_i = 0; t5911_i < t5910_n; t5911_i++) {
			String name = t5909_l[t5911_i];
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
			List<MermaidValue> t5914_l = secure!.items;
			int t5915_n = t5914_l.length;
			for (int t5916_i = 0; t5916_i < t5915_n; t5916_i++) {
				MermaidValue item = t5914_l[t5916_i];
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
		String t5918_l = css;
		int t5919_n = t5918_l.length;
		for (int t5920_i = 0; t5920_i < t5919_n; t5920_i++) {
			int c = t5918_l.codeUnitAt(t5920_i);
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
		String t5921_l = text;
		int t5922_n = t5921_l.length;
		for (int t5923_i = 0; t5923_i < t5922_n; t5923_i++) {
			int c = t5921_l.codeUnitAt(t5923_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || (((((((((c == 32) || (c == 34)) || (c == 35)) || (c == 37)) || (c == 40)) || (c == 41)) || (c == 44)) || (c == 46)) || (c == 59)))) {
					return false;
				}
			}
		}
		return text.length > 0;
	}

	static bool isColor(String text) {
		int t5924_p;
		if ((((t5924_p = text.length) >= 4) && (t5924_p <= 9)) && (text.codeUnitAt(0) == 35)) {
			return !SearchValues.containsAnyExcept(chars(text), 1, text.length - 1, ConfigMerge.HexDigits);
		}
		if (((text.length > 5) && (StringIgnoreCase.startsWithIgnoreCase(text, "rgb(") || StringIgnoreCase.startsWithIgnoreCase(text, "hsl("))) && (text.codeUnitAt(text.length - 1) == 41)) {
			Uint16List t5925_a = chars(text);
			int t5926_o = 4;
			int t5927_n = text.length - 5;
			for (int t5928_i = 0; t5928_i < t5927_n; t5928_i++) {
				int c = t5925_a[t5926_o + t5928_i];
				{
					if (!((CharIsAscii.isAsciiDigit(c) || (((c == 37) || (c == 44)) || (c == 46))) || PreambleParser.isSpace(c))) {
						return false;
					}
				}
			}
			return true;
		}
		String t5929_l = text;
		int t5930_n = t5929_l.length;
		for (int t5931_i = 0; t5931_i < t5930_n; t5931_i++) {
			int c = t5929_l.codeUnitAt(t5931_i);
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
		String t5932_l = text;
		int t5933_n = t5932_l.length;
		for (int t5934_i = 0; t5934_i < t5933_n; t5934_i++) {
			int c = t5932_l.codeUnitAt(t5934_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return text.length > 0;
	}

	static bool truthy(MermaidValue value) {
		int t5935_s;
		return ((t5935_s = value.kind) == 0) ? false : ((t5935_s == 1) ? value.boolean_ : ((t5935_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t5935_s == 3) ? (value.string.length > 0) : true)));
	}

	static bool isString(MermaidValue value, String text) {
		return (value.kind == 3) && (value.string == text);
	}

	static bool isObject(MermaidValue value) {
		int t5936_p;
		return ((t5936_p = value.kind) == 5) || (t5936_p == 4);
	}

	static bool copiesWhole(MermaidValue value) {
		if (value.kind != 5) {
			return false;
		}
		for (final MapEntry(value: entry) in value.entries.entries) {
			{
				int t5937_p;
				if ((((t5937_p = entry.kind) == 0) || (t5937_p == 4)) || ((entry.kind == 5) && (!ConfigMerge.copiesWhole(entry)))) {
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
