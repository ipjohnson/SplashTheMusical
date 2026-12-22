// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDayjsFormatToken {
	int kind = 0;
	int length = 0;

	GanttDayjsFormatToken.ofGanttDayjsTokenKindInt(int Kind, int Length) {
		this.kind = Kind;
		this.length = Length;
	}

	GanttDayjsFormatToken();

	GanttDayjsFormatToken._copy(GanttDayjsFormatToken other) {
		this.kind = other.kind;
		this.length = other.length;
	}

	GanttDayjsFormatToken copy() {
		return GanttDayjsFormatToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttDayjsFormatToken && this.kind == other.kind && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.length);
}
