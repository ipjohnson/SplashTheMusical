// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDbTask {
	late final String section;
	late final String name;
	String? id = null;
	String? previousTaskId = null;
	int startKind = 0;
	String? startData = null;
	String? endData = null;
	double? startTime = null;
	double? endTime = null;
	double? renderEndTime = null;
	bool manualEndTime = false;
	bool processed = false;
	bool active = false;
	bool done = false;
	bool crit = false;
	bool milestone = false;
	bool vert = false;
	int order = 0;
	final List<String> classes = <String>[];

	GanttDbTask(String section, String name) {
		this.section = section;
		this.name = name;
	}

	void setTag(String tag) {
		if (tag == "active") {
			this.active = true;
		} else if (tag == "done") {
			this.done = true;
		} else if (tag == "crit") {
			this.crit = true;
		} else if (tag == "milestone") {
			this.milestone = true;
		} else {
			this.vert = true;
		}
	}
}
