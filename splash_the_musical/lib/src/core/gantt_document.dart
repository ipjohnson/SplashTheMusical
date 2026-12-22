// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDocument extends MermaidDocument {
	String? diagramTitle = null;
	String? dateFormat = null;
	String? axisFormat = null;
	String? tickInterval = null;
	String? todayMarker = null;
	bool inclusiveEndDates = false;
	int? weekday = null;
	int? weekendStart = null;
	List<String> excludes = <String>[];
	List<String> includes = <String>[];
	List<GanttStatement> statements = <GanttStatement>[];

	@override
	String get diagramType {
		return "gantt";
	}
}
