// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartEdge {
	late final String start;
	late final String end;
	late final String id;
	bool isUserDefinedId = false;
	int type = 1;
	int stroke = 0;
	int? length = 1;
	String label = "";
	int labelType = 0;
	String? interpolate = null;
	int curveSource = 0;
	String? dataCurve = null;
	List<String>? styles = null;
	List<String> classes = <String>[];
	bool? animate = null;
	String? animation = null;
	int? step = null;

	FlowchartEdge(String start, String end, String id) {
		if (start == null) {
			throw ArgumentError("ArgumentNullException: start");
		}
		if (end == null) {
			throw ArgumentError("ArgumentNullException: end");
		}
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this.start = start;
		this.end = end;
		this.id = id;
	}
}
