// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssStyleRule extends CssRule {
	late final List<CssSelector> selectors;
	late final List<CssDeclaration> declarations;

	CssStyleRule.ofIReadOnlyListCssDeclarationSpan(List<CssSelector> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		this.initOfIReadOnlyListCssDeclarationSpan(selectors, declarations_a, declarations_o, declarations_n);
	}

	CssStyleRule.ofCssSelectorCssDeclarationSpan(CssSelector selector, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		this.initOfIReadOnlyListCssDeclarationSpan(<CssSelector>[selector], declarations_a, declarations_o, declarations_n);
	}

	void initOfIReadOnlyListCssDeclarationSpan(List<CssSelector> selectors, List<CssDeclaration?> declarations_a, int declarations_o, int declarations_n) {
		if (selectors == null) {
			throw ArgumentError("ArgumentNullException: selectors");
		}
		int t20935_b = selectors.length;
		if (t20935_b == 0) {
			throw ArgumentError("ArgumentOutOfRangeException: selectors.Count");
		}
		this.selectors = selectors;
		List<CssDeclaration> kept = <CssDeclaration>[];
		List<CssDeclaration?> t20936_a = declarations_a;
		int t20937_o = declarations_o;
		int t20938_n = declarations_n;
		for (int t20939_i = 0; t20939_i < t20938_n; t20939_i++) {
			CssDeclaration? declaration = t20936_a[t20937_o + t20939_i];
			{
				if (declaration != null) {
					kept.add(declaration!);
				}
			}
		}
		this.declarations = kept;
	}
}
