// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4Styles {
	static final List<String?> ElementTypes = C4Styles.buildElementTypes();

	static List<String?> buildElementTypes() {
		return <String?>["person", "external_person", "system", "external_system", "system_db", "external_system_db", "system_queue", "external_system_queue", "container", "external_container", "container_db", "external_container_db", "container_queue", "external_container_queue", "component", "external_component", "component_db", "external_component_db", "component_queue", "external_component_queue"];
	}

	static List<CssRule> rules(MermaidConfig config) {
		if (config == null) {
			throw ArgumentError("ArgumentNullException: config");
		}
		MermaidValue? options = config.themeVariables;
		MermaidValue? option(String name) => ((options != null) && (options!.kind == 5)) ? options!.getItem(name) : null;
		List<CssRule> rules = <CssRule>[C4Styles.rule(<String?>[".person"], <CssDeclaration?>[CssDeclaration.fromThemeStringMermaidValueString("stroke", option("personBorder"), ""), CssDeclaration.fromThemeStringMermaidValueString("fill", option("personBkg"), "")], 0, 2)];
		MermaidValue c4 = config.c4.toValue();
		List<String?> t7837_a = C4Styles.ElementTypes;
		int t7838_o = 0;
		int t7839_n = C4Styles.ElementTypes.length;
		for (int t7840_i = 0; t7840_i < t7839_n; t7840_i++) {
			String type = t7837_a[t7838_o + t7840_i]!;
			{
				List<CssDeclaration?> declarations = <CssDeclaration?>[];
				MermaidValue? family = null;
				if (((family = c4.getItem("${type}FontFamily")) != null) && C4Styles.truthy(family!)) {
					declarations.add(CssDeclaration.fromThemeStringMermaidValueString("font-family", family!, ""));
				}
				MermaidValue? size = null;
				if (((size = c4.getItem("${type}FontSize")) != null) && C4Styles.truthy(size!)) {
					declarations.add(CssDeclaration.fromThemeStringMermaidValueString("font-size", size!, (size!.kind == 2) ? "px" : ""));
				}
				MermaidValue? weight = null;
				if (((weight = c4.getItem("${type}FontWeight")) != null) && C4Styles.truthy(weight!)) {
					declarations.add(CssDeclaration.fromThemeStringMermaidValueString("font-weight", weight!, ""));
				}
				if (declarations.any((CssDeclaration? d) => d != null)) {
					List<CssDeclaration?> t7844_a = List<CssDeclaration?>.of(<CssDeclaration?>[...declarations], growable: false);
					rules.add(C4Styles.rule(<String?>[".c4-shape.c4-${type} .label"], t7844_a, 0, t7844_a.length));
				}
			}
		}
		rules.add(C4Styles.rule(<String?>[".c4-shape .label", ".c4-shape .label text"], <CssDeclaration?>[C4Styles.fixed("color", "inherit"), C4Styles.fixed("fill", "currentColor")], 0, 2));
		rules.add(C4Styles.rule(<String?>[".c4-shape .label .c4-name"], <CssDeclaration?>[C4Styles.fixed("font-weight", "bold")], 0, 1));
		rules.add(C4Styles.rule(<String?>[".c4-shape .label .c4-type"], <CssDeclaration?>[C4Styles.fixed("font-size", "0.75em")], 0, 1));
		rules.add(C4Styles.rule(<String?>[".c4-shape .label .c4-descr"], <CssDeclaration?>[C4Styles.fixed("font-size", "0.82em")], 0, 1));
		rules.add(C4Styles.rule(<String?>[".c4-shape .basic", ".c4-shape rect", ".c4-shape path", ".c4-shape circle", ".c4-shape ellipse", ".c4-shape line"], <CssDeclaration?>[C4Styles.fixed("stroke-width", "2px")], 0, 1));
		return rules;
	}

	static bool truthy(MermaidValue value) {
		int t7845_s;
		return ((t7845_s = value.kind) == 3) ? (value.string.length > 0) : ((t7845_s == 2) ? ((value.number != 0.0) && (!value.number.isNaN)) : ((t7845_s == 1) ? value.boolean_ : ((t7845_s == 0) ? false : true)));
	}

	static CssDeclaration? fixed(String property, String value) {
		return CssDeclaration.fromThemeStringStringBool(property, value, false);
	}

	static CssStyleRule rule(List<String?> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		List<CssSelector?> parsed = List<CssSelector?>.filled(selectors.length, null);
		for (int i = 0; i < selectors.length; i++) {
			parsed[i] = CssSelector.parse(selectors[i]!);
		}
		return CssStyleRule.ofIReadOnlyListCssDeclarationSpan(parsed.cast<CssSelector>(), declarations_a, declarations_o, declarations_n);
	}
}
