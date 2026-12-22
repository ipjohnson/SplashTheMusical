// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyComponent {
	late String name;
	double visibility = 0.0;
	double evolution = 0.0;
	WardleyOffset? label = null;
	int? strategy = null;
	bool inertia = false;

	WardleyComponent(String name, double visibility, double evolution) {
		this.name = name;
		this.visibility = visibility;
		this.evolution = evolution;
	}
}
