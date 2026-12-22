// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class GanttLayoutStep {
	static const double PageWidth = 784.0;
	static const int MaxTickCount = 10000;

	static GanttLayout run(GanttDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		double now = GanttLayoutStep.localTime(context.now);
		GanttDb db = GanttDb.resolveOrRefuse(document, now);
		GanttLayoutStepStep step = GanttLayoutStepStep(document, db, config, context, now);
		try {
			return step.run();
		} catch (t11721_e) {
			if (t11721_e is GanttScriptException) {
				GanttScriptException e = t11721_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static double localTime(DateTimeOffset now) {
		return (now.toUnixTimeMilliseconds().toDouble()) + now.offset.totalMilliseconds;
	}

	static List<T> jsKeyOrder<T>(List<T> items, String Function(T) key) {
		List<T> indexed = <T>[];
		List<(int, int)> indexes = <(int, int)>[];
		List<T> others = <T>[];
		List<T> t11722_l = items;
		int t11723_n = t11722_l.length;
		for (int t11724_i = 0; t11724_i < t11723_n; t11724_i++) {
			T item = t11722_l[t11724_i];
			{
				String name = key(item);
				if (GanttLayoutStep.isArrayIndex(name)) {
					indexes.add((IntParse.parseUIntStringInt(name, 7), indexed.length));
					indexed.add(item);
				} else {
					others.add(item);
				}
			}
		}
		indexes.sort(((int, int) a, (int, int) b) {
			int c = a.$1.compareTo(b.$1);
			return (c != 0) ? c : (a.$2 - b.$2);
		});
		List<T> ordered = <T>[];
		List<(int, int)> t11725_l = indexes;
		int t11726_n = t11725_l.length;
		for (int t11727_i = 0; t11727_i < t11726_n; t11727_i++) {
			(int, int) t11728_e = t11725_l[t11727_i];
			int at = t11728_e.$2;
			{
				ordered.add(indexed[at]);
			}
		}
		listAddRange(ordered, others);
		return ordered;
	}

	static bool isArrayIndex(String key) {
		List<int> value = List<int>.filled(1, 0);
		return ((((key.length > 0) && (CharSpan.indexOfAnyExceptInRange(chars(key), 0, key.length, 48, 57) < 0)) && ((key == "0") || (key.codeUnitAt(0) != 48))) && IntParse.tryParseUIntStringIntOutUInt(key, 0, value)) && (value[0] != 4294967295);
	}
}
