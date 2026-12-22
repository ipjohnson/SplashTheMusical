// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassStrict {

	static ClassDocument strip(ClassDocument document, StrictStyler styler) {
		ClassDocument t8259_new = ClassDocument();
		t8259_new.keyword = document.keyword;
		ClassDocument copy = document.copyPreambleTo<ClassDocument>(t8259_new);
		ClassStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<ClassStatement> statements, List<ClassStatement> kept, StrictStyler styler) {
		List<ClassStatement> t8260_l = statements;
		int t8261_n = t8260_l.length;
		for (int t8262_i = 0; t8262_i < t8261_n; t8262_i++) {
			ClassStatement statement = t8260_l[t8262_i];
			{
				ClassStyleDefinition? definition = null;
				ClassStyle? style = null;
				ClassCssClass? cssClass = null;
				ClassDefinition? definition_2 = null;
				ClassNamespace? space = null;
				ClassStatement t8263_s = statement;
				if ((definition = t8263_s is ClassStyleDefinition ? t8263_s as ClassStyleDefinition : null) != null) {
					styler.drop("classDef ${StringJoin.joinCharIEnumerable(44, definition!.names)}");
				} else if ((style = t8263_s is ClassStyle ? t8263_s as ClassStyle : null) != null) {
					styler.drop("style on ${style!.id}");
				} else if ((cssClass = t8263_s is ClassCssClass ? t8263_s as ClassCssClass : null) != null) {
					if (styler.class_(cssClass!.className, cssClass!.ids) != null) {
						kept.add(cssClass!);
					}
				} else if ((((definition_2 = t8263_s is ClassDefinition ? t8263_s as ClassDefinition : null) != null) && (definition_2!.cssClass != null)) && (styler.class_(definition_2!.cssClass!, definition_2!.name) == null)) {
					ClassDefinition t8265_new = ClassDefinition(definition_2!.name);
					t8265_new.label = definition_2!.label;
					t8265_new.annotation = definition_2!.annotation;
					t8265_new.members = definition_2!.members;
					t8265_new.memberPositions = definition_2!.memberPositions;
					kept.add(t8265_new);
				} else if ((space = t8263_s is ClassNamespace ? t8263_s as ClassNamespace : null) != null) {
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
