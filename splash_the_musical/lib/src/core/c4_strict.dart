// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class C4Strict {

	static C4Document strip(C4Document document, StrictStyler styler) {
		C4Document t7826_new = C4Document();
		t7826_new.kind = document.kind;
		t7826_new.diagramTitle = document.diagramTitle;
		C4Document copy = document.copyPreambleTo<C4Document>(t7826_new);
		C4Strict.statements(document.statements, copy.statements, styler);
		return copy;
	}

	static void statements(List<C4Statement> statements, List<C4Statement> kept, StrictStyler styler) {
		List<C4Statement> t7827_l = statements;
		int t7828_n = t7827_l.length;
		for (int t7829_i = 0; t7829_i < t7828_n; t7829_i++) {
			C4Statement statement = t7827_l[t7829_i];
			{
				C4Update? update = null;
				C4Update? update_2 = null;
				C4Boundary? boundary = null;
				C4Statement t7830_s = statement;
				if (((update = t7830_s is C4Update ? t7830_s as C4Update : null) != null) && (update!.kind == 0)) {
					styler.drop("UpdateElementStyle${C4Strict.target(update!, 1)}");
				} else if (((update_2 = t7830_s is C4Update ? t7830_s as C4Update : null) != null) && (update_2!.kind == 1)) {
					styler.drop("UpdateRelStyle${C4Strict.target(update_2!, 2)}");
				} else if ((boundary = t7830_s is C4Boundary ? t7830_s as C4Boundary : null) != null) {
					C4Boundary inner = C4Boundary(boundary!.kind, boundary!.arguments_);
					C4Strict.statements(boundary!.statements, inner.statements, styler);
					kept.add(inner);
				} else {
					kept.add(statement);
				}
			}
		}
	}

	static String target(C4Update update, int count) {
		List<String> names = <String>[];
		List<C4Argument> t7833_l = update.arguments_;
		int t7834_n = t7833_l.length;
		for (int t7835_i = 0; t7835_i < t7834_n; t7835_i++) {
			C4Argument argument = t7833_l[t7835_i];
			{
				if (argument.name != null) {
					break;
				}
				names.add(argument.value);
			}
		}
		if (names.length == 0) {
			return "";
		}
		if (names.length > count) {
			ListMembers.removeRange<String>(names, count, names.length - count);
		}
		return " on ${StringJoin.joinCharIEnumerable(44, names)}";
	}
}
