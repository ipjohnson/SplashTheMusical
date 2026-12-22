// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseStyles {

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? theme(String property, MermaidValue? value) => CssDeclaration.fromThemeStringMermaidValueString(property, value, "");
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		MermaidValue? first(List<String?> names) {
			List<String?> t17029_a = names;
			int t17030_o = 0;
			int t17031_n = names.length;
			for (int t17032_i = 0; t17032_i < t17031_n; t17032_i++) {
				String name = t17029_a[t17030_o + t17032_i]!;
				{
					MermaidValue? value = null;
					if (((value = option(name)) != null) && (!(value!.kind == 0))) {
						return value!;
					}
				}
			}
			return null;
		}
		MermaidValue? actorBkg = first(<String?>["usecaseActorBkg", "actorBkg", "mainBkg"]);
		MermaidValue? actorBorder = first(<String?>["usecaseActorBorder", "actorBorder", "primaryColor"]);
		MermaidValue? bkg = first(<String?>["usecaseBkg", "mainBkg"]);
		MermaidValue? border = first(<String?>["usecaseBorder", "nodeBorder", "primaryColor"]);
		MermaidValue? boundaryBkg = first(<String?>["usecaseBoundaryBkg", "clusterBkg"]);
		MermaidValue? boundaryBorder = first(<String?>["usecaseBoundaryBorder", "clusterBorder"]);
		MermaidValue? includeLine = first(<String?>["usecaseIncludeLine", "lineColor"]);
		MermaidValue? extendLine = first(<String?>["usecaseExtendLine", "lineColor"]);
		MermaidValue? actorText = first(<String?>["actorTextColor", "primaryTextColor"]);
		MermaidValue? primaryText = option("primaryTextColor");
		MermaidValue? titleText = first(<String?>["titleColor", "primaryTextColor"]);
		UsecaseDiagramConfig usecase = config.usecase;
		String look = UsecaseStyles.look(config.look);
		bool handDrawn = look == "handDrawn";
		List<CssRule> rules = <CssRule>[];
		UsecaseStyles.addColorSlots(rules, config, look, option("borderColorArray"), option("bkgColorArray"), usecase.colorScheme == "rotate");
		rules.add(UsecaseStyles.rule(<String?>[".usecase-actor"], <CssDeclaration?>[theme("color", actorText)], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-actor-shape", ".usecase-actor-hollow", ".usecase-actor-awesome", ".usecase-actor-icon"], <CssDeclaration?>[theme("fill", actorBkg), theme("stroke", actorBorder), fixed_("stroke-width", "2px")], 0, 3));
		if (!handDrawn) {
			rules.add(UsecaseStyles.rule(<String?>[".node.usecase-actor .usecase-actor-glyph path", ".node.usecase-actor .usecase-actor-glyph circle"], <CssDeclaration?>[theme("stroke", actorBorder)], 0, 1));
		}
		rules.add(UsecaseStyles.rule(<String?>[".usecase-actor .nodeLabel", ".actor-label"], <CssDeclaration?>[theme("color", actorText), theme("fill", actorText), fixed_("font-family", usecase.actorFontFamily ?? ""), fixed_("font-size", UsecaseStyles.px(usecase.actorFontSize ?? 14.0)), fixed_("font-weight", usecase.actorFontWeight ?? "normal")], 0, 5));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-element ellipse", ".usecase-element rect", ".usecase-business ellipse", ".usecase-business rect"], <CssDeclaration?>[theme("fill", bkg), theme("stroke", border), fixed_("stroke-width", "2px")], 0, 3));
		if (!handDrawn) {
			String scope = "[data-look=\"${look}\"].node.usecase-element";
			rules.add(UsecaseStyles.rule(<String?>["${scope} ellipse", "${scope} rect"], <CssDeclaration?>[theme("fill", bkg), theme("stroke", border)], 0, 2));
			rules.add(UsecaseStyles.rule(<String?>["${scope} .usecase-business-marker"], <CssDeclaration?>[theme("stroke", border)], 0, 1));
		}
		rules.add(UsecaseStyles.rule(<String?>[".usecase-element .nodeLabel", ".usecase-label"], <CssDeclaration?>[theme("color", primaryText), theme("fill", primaryText), fixed_("font-family", usecase.usecaseFontFamily ?? ""), fixed_("font-size", UsecaseStyles.px(usecase.usecaseFontSize ?? 12.0)), fixed_("font-weight", usecase.usecaseFontWeight ?? "normal")], 0, 5));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-stereotype", ".usecase-business-marker"], <CssDeclaration?>[theme("color", primaryText), theme("fill", primaryText), theme("stroke", border)], 0, 3));
		rules.add(UsecaseStyles.rule(<String?>[".system-boundary rect.boundary-body", ".system-boundary rect.boundary-tab", ".system-boundary-package-tab"], <CssDeclaration?>[theme("fill", boundaryBkg), theme("stroke", boundaryBorder), fixed_("stroke-width", "1px")], 0, 3));
		rules.add(UsecaseStyles.rule(<String?>[".system-boundary-title text"], <CssDeclaration?>[theme("fill", titleText)], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".system-boundary-title span"], <CssDeclaration?>[theme("color", titleText)], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-note"], <CssDeclaration?>[theme("fill", option("noteBkgColor")), theme("stroke", option("noteBorderColor")), theme("color", option("noteTextColor"))], 0, 3));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-note .nodeLabel"], <CssDeclaration?>[theme("color", option("noteTextColor")), theme("fill", option("noteTextColor"))], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-note .label-container"], <CssDeclaration?>[theme("fill", option("noteBkgColor"))], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-json-table", ".usecase-json-table rect", ".usecase-json-cell"], <CssDeclaration?>[theme("fill", option("mainBkg")), theme("stroke", first(<String?>["nodeBorder", "primaryColor"]))], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".usecase-json-title", ".usecase-json-key", ".usecase-json-value"], <CssDeclaration?>[theme("color", primaryText), theme("fill", primaryText)], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".relationship"], <CssDeclaration?>[fixed_("fill", "none"), theme("stroke", option("lineColor"))], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".relationship-include", ".relationship-extend", ".relationship-note"], <CssDeclaration?>[fixed_("stroke-dasharray", "3")], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".relationship-include"], <CssDeclaration?>[theme("stroke", includeLine)], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".relationship-extend"], <CssDeclaration?>[theme("stroke", extendLine)], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".relationship.edge-animation-fast", ".relationship.edge-animation-slow"], <CssDeclaration?>[fixed_("stroke-linecap", "round")], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".edgeLabel", ".edgeLabel p"], <CssDeclaration?>[theme("background-color", option("edgeLabelBackground"))], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".labelBkg"], <CssDeclaration?>[theme("background-color", option("edgeLabelBackground")), fixed_("padding", "0 2px")], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".edgeLabel .label rect"], <CssDeclaration?>[theme("fill", option("edgeLabelBackground"))], 0, 1));
		rules.add(UsecaseStyles.rule(<String?>[".relationship-label", ".edgeLabel"], <CssDeclaration?>[theme("color", primaryText), theme("fill", primaryText), theme("font-family", option("fontFamily")), fixed_("font-size", "10px"), fixed_("font-weight", "normal")], 0, 5));
		rules.add(UsecaseStyles.rule(<String?>[".marker", ".marker.point", ".marker.circle", ".marker.cross"], <CssDeclaration?>[theme("fill", option("lineColor")), theme("stroke", option("lineColor"))], 0, 2));
		rules.add(UsecaseStyles.rule(<String?>[".marker.extension"], <CssDeclaration?>[theme("fill", option("mainBkg")), theme("stroke", option("lineColor"))], 0, 2));
		return rules;
	}

	static String look(String? look) {
		String? name = null;
		return ((((name = look) != null) && (name!.length > 0)) && UsecaseStyles.isLookName(name!)) ? name! : "classic";
	}

	static void addColorSlots(List<CssRule> rules, MermaidConfig config, String look, MermaidValue? borders, MermaidValue? backgrounds, bool rotate) {
		if (((!FlowchartStyles.isColorTheme(config)) || (!((borders != null) && (borders!.kind == 4)))) || (borders!.items.length == 0)) {
			return;
		}
		MermaidValue? list = null;
		List<MermaidValue>? fills = ((((list = backgrounds) != null) && (list!.kind == 4)) && (list!.items.length > 0)) ? list!.items : null;
		for (int i = 0; i < borders!.items.length; i++) {
			CssDeclaration? border = CssDeclaration.fromThemeStringStringBool("stroke", PreambleParser.toJsString(borders!.items[i]), false);
			CssDeclaration? fill = (fills == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", PreambleParser.toJsString(fills![i.remainder(fills!.length)]), false);
			String slot = "[data-look=\"${look}\"][data-color-id=\"color-${i}\"]";
			rules.add(UsecaseStyles.rule(<String?>["${slot}.system-boundary rect.boundary-body", "${slot}.system-boundary rect.boundary-tab", "${slot}.system-boundary .boundary-body path", "${slot}.system-boundary .boundary-tab path"], <CssDeclaration?>[border, fill], 0, 2));
			if (!rotate) {
				continue;
			}
			rules.add(UsecaseStyles.rule(<String?>["${slot}.usecase-element ellipse", "${slot}.usecase-element rect"], <CssDeclaration?>[border, fill], 0, 2));
			rules.add(UsecaseStyles.rule(<String?>["${slot}.usecase-element .usecase-business-marker"], <CssDeclaration?>[border], 0, 1));
			rules.add(UsecaseStyles.rule(<String?>["${slot}.usecase-actor .usecase-actor-shape", "${slot}.usecase-actor .usecase-actor-hollow", "${slot}.usecase-actor .usecase-actor-awesome", "${slot}.usecase-actor .usecase-actor-icon"], <CssDeclaration?>[border, fill], 0, 2));
			if (look != "handDrawn") {
				rules.add(UsecaseStyles.rule(<String?>["${slot}.usecase-actor .usecase-actor-glyph path", "${slot}.usecase-actor .usecase-actor-glyph circle"], <CssDeclaration?>[border], 0, 1));
			}
		}
	}

	static String px(double size) {
		return "${JsNumber.toString_(size)}px";
	}

	static bool isLookName(String name) {
		String t17038_l = name;
		int t17039_n = t17038_l.length;
		for (int t17040_i = 0; t17040_i < t17039_n; t17040_i++) {
			int c = t17038_l.codeUnitAt(t17040_i);
			{
				if ((!CharIsAscii.isAsciiLetterOrDigit(c)) && (!((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
