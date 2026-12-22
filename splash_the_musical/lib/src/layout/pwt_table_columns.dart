// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PwtTableColumns {
	late final Float64List min;
	late final Float64List max;
	late final Float64List percent;
	late final List<bool> constrained;

	PwtTableColumns(int count) {
		this.min = Float64List(count);
		this.max = Float64List(count);
		this.percent = Float64List(count);
		this.constrained = List<bool>.filled(count, false);
	}
}
