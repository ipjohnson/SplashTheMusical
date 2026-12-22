// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLayoutStepElementRules {
	final Map<String, String> _classes = <String, String>{};
	final List<CssRule> rules = <CssRule>[];

	String? forStringBoolBool(String styles, bool important, bool colorAsFill) {
		String key = "${important ? "!" : ""}${colorAsFill ? "c" : ""}\n${styles}";
		List<String?> cls = List<String?>.filled(1, null);
		if (dictionaryTryGetValue<String, String>(this._classes, key, cls, null)) {
			return cls[0]!;
		}
		List<CssDeclaration?> declarations = FlowchartStyles.declarations(styles, important, colorAsFill);
		List<CssDeclaration?> t16348_a = declarations;
		int t16349_o = 0;
		int t16350_n = declarations.length;
		for (int t16351_i = 0; t16351_i < t16350_n; t16351_i++) {
			CssDeclaration? declaration = t16348_a[t16349_o + t16351_i];
			{
				if (declaration != null) {
					return this.add(key, declarations);
				}
			}
		}
		return null;
	}

	String forDoubleStringString(double fontSize, String? fill, String labelStyles) {
		String size = "${JsNumber.toString_(fontSize)}px";
		String key = "${size}\n${fill ?? ""}\n${labelStyles}";
		List<String?> cls = List<String?>.filled(1, null);
		if (dictionaryTryGetValue<String, String>(this._classes, key, cls, null)) {
			return cls[0]!;
		}
		List<CssDeclaration?> own = <CssDeclaration?>[CssDeclaration.fromThemeStringStringBool("font-size", size, false), (fill == null) ? null : CssDeclaration.fromThemeStringStringBool("fill", fill!, false)];
		return this.add(key, (labelStyles.length == 0) ? own : (List<CssDeclaration?>.of(<CssDeclaration?>[...own, ...FlowchartStyles.declarations(labelStyles, true, true)], growable: false)));
	}

	String add(String key, List<CssDeclaration?> declarations) {
		String cls = "stm-style-${this.rules.length.toString()}";
		this.rules.add(CssStyleRule.ofIReadOnlyListCssDeclarationSpan(<CssSelector>[CssSelector.parse(".${cls}")], declarations, 0, declarations.length));
		this._classes[key] = cls;
		return cls;
	}
}
