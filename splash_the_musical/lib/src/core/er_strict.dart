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
		List<ErStatement> t9058_l = statements;
		int t9059_n = t9058_l.length;
		for (int t9060_i = 0; t9060_i < t9059_n; t9060_i++) {
			ErStatement statement = t9058_l[t9060_i];
			{
				ErClassDefinition? definition = null;
				ErStyle? style = null;
				ErClassAssignment? assignment = null;
				ErEntity? entity = null;
				ErRelationship? relationship = null;
				ErSubgraph? subgraph = null;
				ErStatement t9061_s = statement;
				if ((definition = t9061_s is ErClassDefinition ? t9061_s as ErClassDefinition : null) != null) {
					styler.drop("classDef ${StringJoin.joinCharIEnumerable(44, definition!.names)}");
				} else if ((style = t9061_s is ErStyle ? t9061_s as ErStyle : null) != null) {
					styler.drop("style on ${StringJoin.joinCharIEnumerable(44, style!.ids)}");
				} else if ((assignment = t9061_s is ErClassAssignment ? t9061_s as ErClassAssignment : null) != null) {
					List<String> classes = styler.classes(assignment!.classes, StringJoin.joinCharIEnumerable(44, assignment!.ids))!;
					if (classes.length > 0) {
						kept.add((identical(classes, assignment!.classes)) ? assignment! : (ErClassAssignment(assignment!.ids, classes)));
					}
				} else if ((entity = t9061_s is ErEntity ? t9061_s as ErEntity : null) != null) {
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
				} else if ((relationship = t9061_s is ErRelationship ? t9061_s as ErRelationship : null) != null) {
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
				} else if ((subgraph = t9061_s is ErSubgraph ? t9061_s as ErSubgraph : null) != null) {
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
