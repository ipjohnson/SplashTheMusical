// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MermaidStylesheet {
	static const String SheenSuffix = "-stm-sheen";
	static const String SheenClass = "stm-sheen";
	static final Set<String> KeyframeNames = <String>{"edge-animation-frame", "dash"};

	static CssRule get lookSheen {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(".node .stm-sheen *"), <CssDeclaration?>[CssDeclaration.withReference("fill", "", "-stm-sheen", "", true), CssDeclaration.fromThemeStringStringBool("stroke", "none", true)], 0, 2);
	}

	static List<CssRule> build(MermaidConfig config, List<CssRule> diagramRules, List<StyleClass> classes) {
		if (classes == null) {
			throw ArgumentError("ArgumentNullException: classes");
		}
		List<CssRule> rules = MermaidStylesheet.shared(config, diagramRules);
		MermaidStylesheet.addClassRules(rules, config, classes);
		return rules;
	}

	static List<CssRule> shared(MermaidConfig config, List<CssRule> diagramRules) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		if (diagramRules == null) {
			throw ArgumentError("ArgumentNullException: diagramRules");
		}
		List<CssRule> rules = MermaidStylesheet.before(config.themeVariables);
		listAddRange(rules, diagramRules);
		listAddRange(rules, MermaidStylesheet.after(config.themeVariables));
		listAddRange(rules, MermaidStylesheet.fonts(config));
		return rules;
	}

	static List<CssRule> before(MermaidValue? options) {
		MermaidValue? option(String name) => (options == null) ? null : options!.getItem(name);
		MermaidValue? width = null;
		MermaidValue strokeWidth = (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(1.0);
		List<CssRule> rules = <CssRule>[CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.root, <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("font-family", option("fontFamily"), ""), CssDeclaration.fromThemeStringMermaidValueString("font-size", option("fontSize"), ""), CssDeclaration.fromThemeStringMermaidValueString("fill", option("textColor"), "")], 0, 3), CssKeyframesRule("edge-animation-frame", <(String, List<CssDeclaration?>)>[("from", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", "0", false)])]), CssKeyframesRule("dash", <(String, List<CssDeclaration?>)>[("to", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", "0", false)])]), MermaidStylesheet.edgeAnimation(".edge-animation-slow", "dash 50s linear infinite"), MermaidStylesheet.edgeAnimation(".edge-animation-fast", "dash 20s linear infinite"), MermaidStylesheet.rule(".error-icon", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", option("errorBkgColor"), "")], 0, 1), MermaidStylesheet.rule(".error-text", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", option("errorTextColor"), ""), CssDeclaration.fromThemeStringMermaidValueString("stroke", option("errorTextColor"), "")], 0, 2), MermaidStylesheet.rule(".edge-thickness-normal", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke-width", strokeWidth, "px")], 0, 1), MermaidStylesheet.rule(".edge-thickness-thick", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-width", "3.5px", false)], 0, 1), MermaidStylesheet.rule(".edge-pattern-solid", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dasharray", "0", false)], 0, 1), MermaidStylesheet.rule(".edge-thickness-invisible", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-width", "0", false), CssDeclaration.fromThemeStringStringBool("fill", "none", false)], 0, 2), MermaidStylesheet.rule(".edge-pattern-dashed", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dasharray", "3", false)], 0, 1), MermaidStylesheet.rule(".edge-pattern-dotted", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dasharray", "2", false)], 0, 1), MermaidStylesheet.rule(".marker", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("fill", option("lineColor"), ""), CssDeclaration.fromThemeStringMermaidValueString("stroke", option("lineColor"), "")], 0, 2), MermaidStylesheet.rule(".marker.cross", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", option("lineColor"), "")], 0, 1), MermaidStylesheet.rule("svg", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("font-family", option("fontFamily"), ""), CssDeclaration.fromThemeStringMermaidValueString("font-size", option("fontSize"), "")], 0, 2), MermaidStylesheet.rule("p", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("margin", "0", false)], 0, 1)];
		return rules;
	}

	static List<CssRule> after(MermaidValue? options) {
		MermaidValue? option(String name) => (options == null) ? null : options!.getItem(name);
		MermaidValue? width = null;
		MermaidValue strokeWidth = (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(1.0);
		List<CssRule> rules = <CssRule>[];
		MermaidValue? nodeBorder = option("nodeBorder");
		MermaidValue? gradient = null;
		bool useGradient = ((gradient = option("useGradient")) != null) && PreambleParser.isTruthy(gradient!);
		CssDeclaration? border(String property) => useGradient ? CssDeclaration.withReference(property, "", "-gradient", "", false) : CssDeclaration.fromThemeStringMermaidValueString(property, nodeBorder, "");
		CssDeclaration? shadow = MermaidStylesheet.shadow(option("dropShadow"));
		String Neo = "[data-look=\"neo\"]";
		rules.add(MermaidStylesheet.rule(".node .neo-node", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", nodeBorder, "")], 0, 1));
		rules.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(<CssSelector>[CssSelector.parse("[data-look=\"neo\"].node rect"), CssSelector.parse("[data-look=\"neo\"].cluster rect"), CssSelector.parse("[data-look=\"neo\"].node polygon")], <CssDeclaration?>[border("stroke"), shadow], 0, 2));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].swimlane.cluster rect", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("filter", "none", false)], 0, 1));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].node path", <CssDeclaration?>[border("stroke"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", strokeWidth, "px")], 0, 2));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].node .outer-path", <CssDeclaration?>[shadow], 0, 1));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].node .neo-line path", <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", nodeBorder, ""), CssDeclaration.fromThemeStringStringBool("filter", "none", false)], 0, 2));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].node circle", <CssDeclaration?>[border("stroke"), shadow], 0, 2));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].node circle .state-start", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("fill", "#000000", false)], 0, 1));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].icon-shape .icon", <CssDeclaration?>[border("fill"), shadow], 0, 2));
		rules.add(MermaidStylesheet.rule("[data-look=\"neo\"].icon-shape .icon-neo path", <CssDeclaration?>[border("stroke"), shadow], 0, 2));
		return rules;
	}

	static List<CssRule> fonts(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		List<CssRule> rules = <CssRule>[];
		MermaidStylesheet.addFontRules(rules, config);
		return rules;
	}

	static List<CssRule> own(MermaidConfig config, List<StyleClass> classes, List<CssRule> elementRules) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		if (classes == null) {
			throw ArgumentError("ArgumentNullException: classes");
		}
		if (elementRules == null) {
			throw ArgumentError("ArgumentNullException: elementRules");
		}
		if (classes.length == 0) {
			return elementRules;
		}
		List<CssRule> rules = <CssRule>[];
		MermaidStylesheet.addClassRules(rules, config, classes);
		listAddRange(rules, elementRules);
		return rules;
	}

	static CssStyleRule rule(String selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		return CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector.parse(selector), declarations_a, declarations_o, declarations_n);
	}

	static CssStyleRule edgeAnimation(String selector, String animation) {
		return MermaidStylesheet.rule(selector, <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("stroke-dasharray", "9,5", true), CssDeclaration.fromThemeStringStringBool("stroke-dashoffset", "900", false), CssDeclaration.fromThemeStringStringBool("animation", animation, false), CssDeclaration.fromThemeStringStringBool("stroke-linecap", "round", false)], 0, 4);
	}

	static CssDeclaration? shadow(MermaidValue? dropShadow) {
		if ((dropShadow == null) || (!PreambleParser.isTruthy(dropShadow!))) {
			return CssDeclaration.fromThemeStringStringBool("filter", "none", false);
		}
		if (dropShadow!.kind != 3) {
			return null;
		}
		String text = dropShadow!.string;
		int at = text.indexOf("url(#drop-shadow)");
		return (at < 0) ? CssDeclaration.fromThemeStringStringBool("filter", text, false) : CssDeclaration.withReference("filter", text.substring(0, at), "-drop-shadow", text.substring(at + "url(#drop-shadow)".length, text.length), false);
	}

	static void addFontRules(List<CssRule> rules, MermaidConfig config) {
		if (config.fontFamily != null) {
			rules.add(MermaidStylesheet.rule(":root", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("--mermaid-font-family", config.fontFamily!, false)], 0, 1));
		}
		if (config.altFontFamily != null) {
			rules.add(MermaidStylesheet.rule(":root", <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("--mermaid-alt-font-family", config.altFontFamily!, false)], 0, 1));
		}
	}

	static void addClassRules(List<CssRule> rules, MermaidConfig config, List<StyleClass> classes) {
		if (classes.length == 0) {
			return;
		}
		List<String?> elements = (config.htmlLabels ?? (config.flowchart.htmlLabels ?? true)) ? (<String?>["> *", "span"]) : (<String?>["rect", "polygon", "ellipse", "circle", "path"]);
		List<StyleClass> t21058_l = classes;
		int t21059_n = t21058_l.length;
		for (int t21060_i = 0; t21060_i < t21059_n; t21060_i++) {
			StyleClass styleClass = t21058_l[t21060_i];
			{
				if (styleClass.styles.length > 0) {
					List<CssDeclaration?> declarations = MermaidStylesheet.important(styleClass.styles, false);
					List<String?> t21061_a = elements;
					int t21062_o = 0;
					int t21063_n = elements.length;
					for (int t21064_i = 0; t21064_i < t21063_n; t21064_i++) {
						String element = t21061_a[t21062_o + t21064_i]!;
						{
							List<CssSelector?> selector = List<CssSelector?>.filled(1, null);
							if (CssSelector.tryClass(styleClass.id, element, selector)) {
								rules.add(CssStyleRule.ofCssSelectorCssDeclarationSpan(selector[0]!, declarations, 0, declarations.length));
							}
						}
					}
				}
				List<CssSelector?> tspan = List<CssSelector?>.filled(1, null);
				if ((styleClass.textStyles.length > 0) && CssSelector.tryClass(styleClass.id, "tspan", tspan)) {
					List<CssDeclaration?> t21065_a = MermaidStylesheet.important(styleClass.textStyles, true);
					rules.add(CssStyleRule.ofCssSelectorCssDeclarationSpan(tspan[0]!, t21065_a, 0, t21065_a.length));
				}
			}
		}
	}

	static List<CssDeclaration?> important(List<String> styles, bool toFill) {
		List<CssDeclaration?> declarations = List<CssDeclaration?>.filled(styles.length, null);
		for (int i = 0; i < styles.length; i++) {
			String style = styles[i];
			int color = toFill ? style.indexOf("color") : (-1);
			Uint16List t21066_a = chars((color < 0) ? style : "${style.substring(0, 0 + color)}fill${style.substring(color + 5)}");
			declarations[i] = CssDeclaration.fromSource(t21066_a, 0, t21066_a.length, true);
		}
		return declarations;
	}
}
