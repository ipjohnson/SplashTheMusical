// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GitStyles {

	static List<CssRule> rules(MermaidConfig config) {
		MermaidValue? option(String name) => GitLayoutStep.themeValue(config, name);
		CssDeclaration? themeFn(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		String? theme = config.theme;
		bool neoColors = GitLayoutStep.neoColors(theme);
		bool redux = GitLayoutStep.isRedux(theme);
		MermaidValue? count = null;
		int limit = (((count = option("THEME_COLOR_LIMIT")) != null) && (count!.kind == 2)) ? (MathClamp.clampDoubleDoubleDouble(count!.number, 0.0, 1000.0).toInt()) : 0;
		List<CssRule> rules = <CssRule>[GitStyles.rule(<String?>[".commit-id", ".commit-msg", ".branch-label"], <CssDeclaration?>[fixed_("fill", "lightgrey"), fixed_("color", "lightgrey")], 0, 2)];
		if (neoColors) {
			GitStyles.genColor(rules, config, limit);
		} else {
			for (int i = 0; i < limit; i++) {
				String n = GitStyles.number(i);
				String ci = GitStyles.number(i.remainder(8));
				rules.add(GitStyles.rule(<String?>[".branch-label${n}"], <CssDeclaration?>[themeFn("fill", "gitBranchLabel${ci}")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit${n}"], <CssDeclaration?>[themeFn("stroke", "git${ci}"), themeFn("fill", "git${ci}")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".commit-highlight${n}"], <CssDeclaration?>[themeFn("stroke", "gitInv${ci}"), themeFn("fill", "gitInv${ci}")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".label${n}"], <CssDeclaration?>[themeFn("fill", "git${ci}")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".arrow${n}"], <CssDeclaration?>[themeFn("stroke", "git${ci}")], 0, 1));
			}
		}
		MermaidValue? line = null;
		rules.add(GitStyles.rule(<String?>[".branch"], <CssDeclaration?>[themeFn("stroke-width", "strokeWidth"), (((line = option("commitLineColor")) != null) && (!(line!.kind == 0))) ? CssDeclaration.fromThemeStringMermaidValueString("stroke", line!, "") : themeFn("stroke", "lineColor"), fixed_("stroke-dasharray", neoColors ? "4 2" : "2")], 0, 3));
		rules.add(GitStyles.rule(<String?>[".commit-label"], <CssDeclaration?>[themeFn("font-size", "commitLabelFontSize"), neoColors ? themeFn("fill", "nodeBorder") : themeFn("fill", "commitLabelColor"), neoColors ? themeFn("font-weight", "noteFontWeight") : null], 0, 3));
		rules.add(GitStyles.rule(<String?>[".commit-label-bkg"], <CssDeclaration?>[themeFn("font-size", "commitLabelFontSize"), neoColors ? fixed_("fill", "transparent") : themeFn("fill", "commitLabelBackground"), neoColors ? null : fixed_("opacity", "0.5")], 0, 3));
		rules.add(GitStyles.rule(<String?>[".tag-label"], <CssDeclaration?>[themeFn("font-size", "tagLabelFontSize"), themeFn("fill", "tagLabelColor")], 0, 2));
		rules.add(GitStyles.rule(<String?>[".tag-label-bkg"], <CssDeclaration?>[neoColors ? themeFn("fill", "mainBkg") : themeFn("fill", "tagLabelBackground"), neoColors ? themeFn("stroke", "nodeBorder") : themeFn("stroke", "tagLabelBorder"), neoColors ? GitStyles.shadow(option("dropShadow")) : null], 0, 3));
		rules.add(GitStyles.rule(<String?>[".tag-hole"], <CssDeclaration?>[themeFn("fill", "textColor")], 0, 1));
		rules.add(GitStyles.rule(<String?>[".commit-merge"], <CssDeclaration?>[themeFn("stroke", neoColors ? "mainBkg" : "primaryColor"), themeFn("fill", neoColors ? "mainBkg" : "primaryColor")], 0, 2));
		rules.add(GitStyles.rule(<String?>[".commit-reverse"], <CssDeclaration?>[themeFn("stroke", neoColors ? "mainBkg" : "primaryColor"), themeFn("fill", neoColors ? "mainBkg" : "primaryColor"), neoColors ? themeFn("stroke-width", "strokeWidth") : fixed_("stroke-width", "3")], 0, 3));
		rules.add(GitStyles.rule(<String?>[".commit-highlight-inner"], <CssDeclaration?>[themeFn("stroke", neoColors ? "mainBkg" : "primaryColor"), themeFn("fill", neoColors ? "mainBkg" : "primaryColor")], 0, 2));
		rules.add(GitStyles.rule(<String?>[".arrow"], <CssDeclaration?>[redux ? themeFn("stroke-width", "strokeWidth") : fixed_("stroke-width", "8"), fixed_("stroke-linecap", "round"), fixed_("fill", "none")], 0, 3));
		rules.add(GitStyles.rule(<String?>[".gitTitleText"], <CssDeclaration?>[fixed_("text-anchor", "middle"), fixed_("font-size", "18px"), themeFn("fill", "textColor")], 0, 3));
		if (config.look == "neo") {
			rules.add(GitStyles.rule(<String?>[".branchLabelBkg"], <CssDeclaration?>[redux ? CssDeclaration.withReference("filter", "", "-drop-shadow", "", false) : GitStyles.shadow(option("dropShadow"))], 0, 1));
		}
		return rules;
	}

	static void genColor(List<CssRule> rules, MermaidConfig config, int limit) {
		MermaidValue? option(String name) => GitLayoutStep.themeValue(config, name);
		CssDeclaration? themeFn(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		String? theme = config.theme;
		bool redux = GitLayoutStep.isRedux(theme);
		CssDeclaration? weight = redux ? themeFn("font-weight", "noteFontWeight") : null;
		if ((theme == "neo") || (theme == "neo-dark")) {
			for (int i = 0; i < limit; i++) {
				String n = GitStyles.number(i);
				if (i == 0) {
					rules.add(GitStyles.rule(<String?>[".branch-label0"], <CssDeclaration?>[themeFn("fill", "nodeBorder")], 0, 1));
					rules.add(GitStyles.rule(<String?>[".commit0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
					rules.add(GitStyles.rule(<String?>[".commit-highlight0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder"), themeFn("fill", "nodeBorder")], 0, 2));
					rules.add(GitStyles.rule(<String?>[".arrow0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
					rules.add(GitStyles.rule(<String?>[".commit-bullets"], <CssDeclaration?>[themeFn("fill", "nodeBorder")], 0, 1));
					rules.add(GitStyles.rule(<String?>[".commit-cherry-pick0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
					MermaidValue? gradient = null;
					if (((gradient = option("useGradient")) != null) && PreambleParser.isTruthy(gradient!)) {
						for (int j = 0; j < limit; j++) {
							rules.add(GitStyles.rule(<String?>[".label${GitStyles.number(j)}"], <CssDeclaration?>[themeFn("fill", "mainBkg"), CssDeclaration.withReference("stroke", "", "-gradient", "", false), themeFn("stroke-width", "strokeWidth")], 0, 3));
						}
					}
					continue;
				}
				String ci = GitStyles.number(i.remainder(8));
				rules.add(GitStyles.rule(<String?>[".branch-label${n}"], <CssDeclaration?>[themeFn("fill", "gitBranchLabel${ci}")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit${n}"], <CssDeclaration?>[themeFn("stroke", "git${ci}"), themeFn("fill", "git${ci}")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".commit-highlight${n}"], <CssDeclaration?>[themeFn("stroke", "gitInv${ci}"), themeFn("fill", "gitInv${ci}")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".arrow${n}"], <CssDeclaration?>[themeFn("stroke", "git${ci}")], 0, 1));
			}
			return;
		}
		if (!GitLayoutStep.isColorTheme(theme)) {
			for (int i = 0; i < limit; i++) {
				String n = GitStyles.number(i);
				rules.add(GitStyles.rule(<String?>[".branch-label${n}"], <CssDeclaration?>[themeFn("fill", "nodeBorder"), weight], 0, 2));
				rules.add(GitStyles.rule(<String?>[".commit${n}"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit-highlight${n}"], <CssDeclaration?>[themeFn("stroke", "nodeBorder"), themeFn("fill", "nodeBorder")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".label${n}"], <CssDeclaration?>[themeFn("fill", "mainBkg"), themeFn("stroke", "nodeBorder"), themeFn("stroke-width", "strokeWidth"), weight], 0, 4));
				rules.add(GitStyles.rule(<String?>[".arrow${n}"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit-bullets"], <CssDeclaration?>[themeFn("fill", "nodeBorder")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit-cherry-pick${n}"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
			}
			return;
		}
		MermaidValue? items = null;
		List<MermaidValue> palette = (((items = option("borderColorArray")) != null) && (items!.kind == 4)) ? items!.items : (<MermaidValue>[]);
		bool dark = GitLayoutStep.isDark(theme);
		for (int i = 0; i < limit; i++) {
			String n = GitStyles.number(i);
			if (i == 0) {
				rules.add(GitStyles.rule(<String?>[".branch-label0"], <CssDeclaration?>[themeFn("fill", "nodeBorder"), weight], 0, 2));
				rules.add(GitStyles.rule(<String?>[".commit0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit-highlight0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder"), themeFn("fill", "mainBkg")], 0, 2));
				rules.add(GitStyles.rule(<String?>[".label0"], <CssDeclaration?>[themeFn("fill", "mainBkg"), themeFn("stroke", "nodeBorder"), themeFn("stroke-width", "strokeWidth"), weight], 0, 4));
				rules.add(GitStyles.rule(<String?>[".arrow0"], <CssDeclaration?>[themeFn("stroke", "nodeBorder")], 0, 1));
				rules.add(GitStyles.rule(<String?>[".commit-bullets"], <CssDeclaration?>[themeFn("fill", "nodeBorder")], 0, 1));
				continue;
			}
			MermaidValue? slot = (palette.length > 0) ? palette[i.remainder(palette.length)] : null;
			CssDeclaration? slotFn(String property) => CssDeclaration.fromThemeStringMermaidValueString(property, slot, "");
			rules.add(GitStyles.rule(<String?>[".branch-label${n}"], <CssDeclaration?>[themeFn("fill", "nodeBorder"), weight], 0, 2));
			rules.add(GitStyles.rule(<String?>[".commit${n}"], <CssDeclaration?>[slotFn("stroke"), slotFn("fill")], 0, 2));
			rules.add(GitStyles.rule(<String?>[".commit-highlight${n}"], <CssDeclaration?>[slotFn("stroke"), slotFn("fill")], 0, 2));
			rules.add(GitStyles.rule(<String?>[".label${n}"], <CssDeclaration?>[dark ? themeFn("fill", "mainBkg") : slotFn("fill"), slotFn("stroke"), themeFn("stroke-width", "strokeWidth")], 0, 3));
			rules.add(GitStyles.rule(<String?>[".arrow${n}"], <CssDeclaration?>[slotFn("stroke")], 0, 1));
		}
	}

	static CssDeclaration? shadow(MermaidValue? dropShadow) {
		MermaidValue? text = null;
		return ((((text = dropShadow) != null) && (text!.kind == 3)) && (!text!.string.contains("url("))) ? CssDeclaration.fromThemeStringStringBool("filter", StringTrim.trimEndStringChar(StringTrim.trimEndString(text!.string), 59), false) : null;
	}

	static String number(int value) {
		return value.toString();
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
