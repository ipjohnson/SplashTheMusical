// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class QuadrantStrict {

	static QuadrantDocument strip(QuadrantDocument document, StrictStyler styler) {
		QuadrantDocument t13872_new = QuadrantDocument();
		t13872_new.diagramTitle = document.diagramTitle;
		QuadrantDocument copy = document.copyPreambleTo<QuadrantDocument>(t13872_new);
		List<QuadrantStatement> t13873_l = document.statements;
		int t13874_n = t13873_l.length;
		for (int t13875_i = 0; t13875_i < t13874_n; t13875_i++) {
			QuadrantStatement statement = t13873_l[t13875_i];
			{
				QuadrantClassDef? definition = null;
				QuadrantPoint? point = null;
				QuadrantStatement t13876_s = statement;
				if ((definition = t13876_s is QuadrantClassDef ? t13876_s as QuadrantClassDef : null) != null) {
					styler.drop("classDef ${definition!.name}");
				} else if ((point = t13876_s is QuadrantPoint ? t13876_s as QuadrantPoint : null) != null) {
					if (point!.styles.length > 0) {
						styler.drop("style on ${point!.text}");
					}
					String? className = styler.class_(point!.className, point!.text);
					if ((point!.styles.length == 0) && (className == point!.className)) {
						copy.statements.add(point!);
					} else {
						QuadrantPoint styledPoint = QuadrantPoint(point!.text, point!.x, point!.y);
						styledPoint.className = className;
						copy.statements.add(styledPoint);
					}
				} else {
					copy.statements.add(statement);
				}
			}
		}
		return copy;
	}
}
