// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceStyles {
	static final List<String?> ColorThemes = SequenceStyles.buildColorThemes();

	static List<String?> buildColorThemes() {
		return <String?>["redux-color", "redux-dark-color"];
	}

	static List<CssRule> rules(MermaidConfig config) {
		CssDeclaration? fixed_(String property, String value) => CssDeclaration.fromThemeStringStringBool(property, value, false);
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		CssDeclaration? theme(String property, String name) => CssDeclaration.fromThemeStringMermaidValueString(property, option(name), "");
		CssDeclaration? shadow = SequenceStyles.shadow(option("dropShadow"));
		MermaidValue? width = null;
		MermaidValue strokeWidth = (((width = option("strokeWidth")) != null) && (!(width!.kind == 0))) ? width! : MermaidValue.fromNumber(1.0);
		bool neo = config.look == "neo";
		return <CssRule>[SequenceStyles.rule(<String?>[".actor"], <CssDeclaration?>[theme("stroke", "actorBorder"), theme("fill", "actorBkg"), CssDeclaration.fromThemeStringMermaidValueString("stroke-width", strokeWidth, "")], 0, 3), SequenceStyles.rule(<String?>["rect.actor.outer-path[data-look=\"neo\"]"], <CssDeclaration?>[shadow], 0, 1), SequenceStyles.rule(<String?>["rect.note[data-look=\"neo\"]"], <CssDeclaration?>[theme("stroke", "noteBorderColor"), theme("fill", "noteBkgColor"), shadow], 0, 3), SequenceStyles.rule(<String?>["text.actor > tspan"], <CssDeclaration?>[theme("fill", "actorTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".actor-line"], <CssDeclaration?>[theme("stroke", "actorLineColor")], 0, 1), SequenceStyles.rule(<String?>[".innerArc"], <CssDeclaration?>[fixed_("stroke-width", "1.5"), fixed_("stroke-dasharray", "none")], 0, 2), SequenceStyles.rule(<String?>[".messageLine0"], <CssDeclaration?>[fixed_("stroke-width", "1.5"), fixed_("stroke-dasharray", "none"), theme("stroke", "signalColor")], 0, 3), SequenceStyles.rule(<String?>[".messageLine1"], <CssDeclaration?>[fixed_("stroke-width", "1.5"), fixed_("stroke-dasharray", "3, 3"), theme("stroke", "signalColor")], 0, 3), SequenceStyles.rule(<String?>["[id\$=\"-arrowhead\"] path"], <CssDeclaration?>[theme("fill", "signalColor"), theme("stroke", "signalColor")], 0, 2), SequenceStyles.rule(<String?>[".sequenceNumber"], <CssDeclaration?>[theme("fill", "sequenceNumberColor")], 0, 1), SequenceStyles.rule(<String?>["[id\$=\"-sequencenumber\"]"], <CssDeclaration?>[theme("fill", "signalColor")], 0, 1), SequenceStyles.rule(<String?>["[id\$=\"-crosshead\"] path"], <CssDeclaration?>[theme("fill", "signalColor"), theme("stroke", "signalColor")], 0, 2), SequenceStyles.rule(<String?>[".messageText"], <CssDeclaration?>[theme("fill", "signalTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".labelBox"], <CssDeclaration?>[theme("stroke", "labelBoxBorderColor"), theme("fill", "labelBoxBkgColor"), neo ? shadow : fixed_("filter", "none")], 0, 3), SequenceStyles.rule(<String?>[".labelText", ".labelText > tspan"], <CssDeclaration?>[theme("fill", "labelTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".loopText", ".loopText > tspan"], <CssDeclaration?>[theme("fill", "loopTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".sectionTitle", ".sectionTitle > tspan"], <CssDeclaration?>[theme("fill", "loopTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".loopLine"], <CssDeclaration?>[fixed_("stroke-width", "2px"), fixed_("stroke-dasharray", "2, 2"), theme("stroke", "labelBoxBorderColor"), theme("fill", "labelBoxBorderColor")], 0, 4), SequenceStyles.rule(<String?>[".note"], <CssDeclaration?>[theme("stroke", "noteBorderColor"), theme("fill", "noteBkgColor")], 0, 2), SequenceStyles.rule(<String?>[".noteText", ".noteText > tspan"], <CssDeclaration?>[theme("fill", "noteTextColor"), fixed_("stroke", "none")], 0, 2), SequenceStyles.rule(<String?>[".activation0"], <CssDeclaration?>[theme("fill", "activationBkgColor"), theme("stroke", "activationBorderColor")], 0, 2), SequenceStyles.rule(<String?>[".activation1"], <CssDeclaration?>[theme("fill", "activationBkgColor"), theme("stroke", "activationBorderColor")], 0, 2), SequenceStyles.rule(<String?>[".activation2"], <CssDeclaration?>[theme("fill", "activationBkgColor"), theme("stroke", "activationBorderColor")], 0, 2), SequenceStyles.rule(<String?>[".actorPopupMenu"], <CssDeclaration?>[fixed_("position", "absolute")], 0, 1), SequenceStyles.rule(<String?>[".actorPopupMenuPanel"], <CssDeclaration?>[fixed_("position", "absolute"), theme("fill", "actorBkg"), fixed_("filter", "drop-shadow(3px 5px 2px rgb(0 0 0 / 0.4))")], 0, 3), SequenceStyles.rule(<String?>[".actor-man circle", "line"], <CssDeclaration?>[theme("fill", "actorBkg"), fixed_("stroke-width", "2px")], 0, 2), SequenceStyles.rule(<String?>["g rect.rect"], <CssDeclaration?>[shadow, theme("stroke", "nodeBorder")], 0, 2), SequenceStyles.rule(<String?>["line.loopLine:nth-of-type(n+5)"], <CssDeclaration?>[fixed_("stroke-dasharray", "3, 3")], 0, 1)];
	}

	static SequenceStyling styling(MermaidConfig config, SequencePalette palette) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		if (palette == null) {
			throw ArgumentError("ArgumentNullException: palette");
		}
		MermaidValue? options = config.themeVariables;
		String? option(String name) {
			MermaidValue? value = null;
			return ((((options != null) && (options!.kind == 5)) && (((value = options!.getItem(name)) != null) && (!(value!.kind == 0)))) && PreambleParser.isTruthy(value!)) ? PreambleParser.toJsString(value!) : null;
		}
		return SequenceStyling(palette.rules, config.theme ?? "default", option("rectBkgColor") ?? (option("actorBkg") ?? "rgba(128, 128, 128, 0.5)"), option("actorBorder"), option("actorBkg"));
	}

	static CssDeclaration? shadow(MermaidValue? dropShadow) {
		if ((dropShadow == null) || (dropShadow!.kind == 0)) {
			return CssDeclaration.fromThemeStringStringBool("filter", "none", false);
		}
		String text = PreambleParser.toJsString(dropShadow!);
		return text.contains("url(") ? null : CssDeclaration.fromThemeStringStringBool("filter", text, false);
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < parsed.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}

	static bool isColorTheme(MermaidConfig config) {
		return ArrayIndexOf.indexOfStringArrayString(SequenceStyles.ColorThemes, config.theme) >= 0;
	}
}
