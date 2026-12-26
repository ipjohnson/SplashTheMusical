// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErStrict {

	static ErDocument strip(ErDocument document, StrictStyler styler) {
		ErDocument copy = document.copyPreambleTo<ErDocument>(ErDocument());
		ErStrict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<ErStatement> statements, List<ErStatement> kept, StrictStyler styler) {
		List<ErStatement> t8924_l = statements;
		int t8925_n = t8924_l.length;
		for (int t8926_i = 0; t8926_i < t8925_n; t8926_i++) {
			ErStatement statement = t8924_l[t8926_i];
			{
				ErClassDefinition? definition = null;
				ErStyle? style = null;
				ErClassAssignment? assignment = null;
				ErEntity? entity = null;
				ErRelationship? relationship = null;
				ErSubgraph? subgraph = null;
				ErStatement t8927_s = statement;
				if ((definition = t8927_s is ErClassDefinition ? t8927_s as ErClassDefinition : null) != null) {
					styler.drop("classDef ${StringJoin.joinCharIEnumerable(44, definition!.names)}");
				} else if ((style = t8927_s is ErStyle ? t8927_s as ErStyle : null) != null) {
					styler.drop("style on ${StringJoin.joinCharIEnumerable(44, style!.ids)}");
				} else if ((assignment = t8927_s is ErClassAssignment ? t8927_s as ErClassAssignment : null) != null) {
					List<String> classes = styler.classes(assignment!.classes, StringJoin.joinCharIEnumerable(44, assignment!.ids))!;
					if (classes.length > 0) {
						kept.add((identical(classes, assignment!.classes)) ? assignment! : (ErClassAssignment(assignment!.ids, classes)));
					}
				} else if ((entity = t8927_s is ErEntity ? t8927_s as ErEntity : null) != null) {
					List<String>? entityClasses = styler.classes(entity!.classes, entity!.name);
					if (identical(entityClasses, entity!.classes)) {
						kept.add(entity!);
					} else {
						ErEntity styledEntity = ErEntity(entity!.name);
						styledEntity.alias = entity!.alias;
						styledEntity.classes = entityClasses;
						styledEntity.attributes = entity!.attributes;
						kept.add(styledEntity);
					}
				} else if ((relationship = t8927_s is ErRelationship ? t8927_s as ErRelationship : null) != null) {
					List<String>? classesA = styler.classes(relationship!.classesA, relationship!.entityA);
					List<String>? classesB = styler.classes(relationship!.classesB, relationship!.entityB);
					if ((identical(classesA, relationship!.classesA)) && (identical(classesB, relationship!.classesB))) {
						kept.add(relationship!);
					} else {
						ErRelationship styledRelationship = ErRelationship(relationship!.entityA, relationship!.entityB, relationship!.role);
						styledRelationship.cardinalityA = relationship!.cardinalityA;
						styledRelationship.cardinalityB = relationship!.cardinalityB;
						styledRelationship.identifying = relationship!.identifying;
						styledRelationship.classesA = classesA;
						styledRelationship.classesB = classesB;
						kept.add(styledRelationship);
					}
				} else if ((subgraph = t8927_s is ErSubgraph ? t8927_s as ErSubgraph : null) != null) {
					ErSubgraph inner = ErSubgraph(subgraph!.id);
					inner.title = subgraph!.title;
					ErStrict.statements(subgraph!.statements, inner.statements, styler);
					kept.add(inner);
				} else {
					kept.add(statement);
				}
			}
		}
	}
}
