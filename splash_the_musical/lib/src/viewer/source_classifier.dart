// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class SourceClassifier {

	static List<SourceSpan> classify(String source) {
		SourceScan scan = SourceScan(source);
		int at = scan.frontMatter();
		while (at < source.length) {
			int c = source.codeUnitAt(at);
			if ((c == 10) || SourceScan.isSpace(c)) {
				at++;
			} else if (scan.isPercent(at)) {
				at = scan.percent(at);
			} else {
				break;
			}
		}
		int typeEnd = at;
		while ((typeEnd < source.length) && (SourceScan.isWordChar(source.codeUnitAt(typeEnd)) || (source.codeUnitAt(typeEnd) == 45))) {
			typeEnd++;
		}
		scan.add(4, at, typeEnd);
		SourceTable table = SourceTables.for_(source, at, typeEnd - at);
		int t21992_s = table.body;
		if (t21992_s == 1) {
			scan.flowchart(typeEnd, table);
		} else if (t21992_s == 2) {
			scan.mockup(typeEnd);
		} else {
			scan.lines(typeEnd, source.length, table);
		}
		return scan.spans;
	}

	static String kindName(int kind) {
		return (kind == 0) ? "front-matter-key" : ((kind == 1) ? "front-matter-value" : ((kind == 2) ? "directive" : ((kind == 3) ? "comment" : ((kind == 4) ? "diagram-type" : ((kind == 5) ? "keyword" : ((kind == 6) ? "id" : ((kind == 7) ? "class-name" : ((kind == 8) ? "property" : ((kind == 9) ? "text" : ((kind == 10) ? "string" : ((kind == 11) ? "number" : ((kind == 12) ? "operator" : "punctuation"))))))))))));
	}
}
