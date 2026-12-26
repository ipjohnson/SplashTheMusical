// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassStrict {

	static ClassDocument strip(ClassDocument document, StrictStyler styler) {
		ClassDocument t8311_new = ClassDocument();
		t8311_new.keyword = document.keyword;
		ClassDocument copy = document.copyPreambleTo<ClassDocument>(t8311_new);
		ClassStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<ClassStatement> statements, List<ClassStatement> kept, StrictStyler styler) {
		List<ClassStatement> t8312_l = statements;
		int t8313_n = t8312_l.length;
		for (int t8314_i = 0; t8314_i < t8313_n; t8314_i++) {
			ClassStatement statement = t8312_l[t8314_i];
			{
				ClassStyleDefinition? definition = null;
				ClassStyle? style = null;
				ClassCssClass? cssClass = null;
				ClassDefinition? definition_2 = null;
				ClassNamespace? space = null;
				ClassStatement t8315_s = statement;
				if ((definition = t8315_s is ClassStyleDefinition ? t8315_s as ClassStyleDefinition : null) != null) {
					styler.drop("classDef ${StringJoin.joinCharIEnumerable(44, definition!.names)}");
				} else if ((style = t8315_s is ClassStyle ? t8315_s as ClassStyle : null) != null) {
					styler.drop("style on ${style!.id}");
				} else if ((cssClass = t8315_s is ClassCssClass ? t8315_s as ClassCssClass : null) != null) {
					if (styler.class_(cssClass!.className, cssClass!.ids) != null) {
						kept.add(cssClass!);
					}
				} else if ((((definition_2 = t8315_s is ClassDefinition ? t8315_s as ClassDefinition : null) != null) && (definition_2!.cssClass != null)) && (styler.class_(definition_2!.cssClass!, definition_2!.name) == null)) {
					ClassDefinition t8317_new = ClassDefinition(definition_2!.name);
					t8317_new.label = definition_2!.label;
					t8317_new.annotation = definition_2!.annotation;
					t8317_new.members = definition_2!.members;
					t8317_new.memberPositions = definition_2!.memberPositions;
					kept.add(t8317_new);
				} else if ((space = t8315_s is ClassNamespace ? t8315_s as ClassNamespace : null) != null) {
					ClassNamespace inner = ClassNamespace(space!.name);
					inner.label = space!.label;
					ClassStrict.statements(space!.statements, inner.statements, styler);
					kept.add(inner);
				} else {
					kept.add(statement);
				}
			}
		}
	}
}
