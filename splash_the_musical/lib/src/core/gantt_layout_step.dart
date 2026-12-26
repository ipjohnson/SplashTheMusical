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
		} catch (t11614_e) {
			if (t11614_e is GanttScriptException) {
				GanttScriptException e = t11614_e;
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
		List<T> t11615_l = items;
		int t11616_n = t11615_l.length;
		for (int t11617_i = 0; t11617_i < t11616_n; t11617_i++) {
			T item = t11615_l[t11617_i];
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
		List<(int, int)> t11618_l = indexes;
		int t11619_n = t11618_l.length;
		for (int t11620_i = 0; t11620_i < t11619_n; t11620_i++) {
			(int, int) t11621_e = t11618_l[t11620_i];
			int at = t11621_e.$2;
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
