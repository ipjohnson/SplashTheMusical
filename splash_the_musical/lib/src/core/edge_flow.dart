// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EdgeFlow {
	late String edge;
	late List<double> pattern;
	double offset = 0.0;
	double speed = 0.0;
	late TimeSpan period;

	EdgeFlow(String Edge, List<double> Pattern, double Offset, double Speed, TimeSpan Period) {
		this.edge = Edge;
		this.pattern = Pattern;
		this.offset = Offset;
		this.speed = Speed;
		this.period = Period;
	}

	EdgeFlow._copy(EdgeFlow other) {
		this.edge = other.edge;
		this.pattern = other.pattern;
		this.offset = other.offset;
		this.speed = other.speed;
		this.period = other.period;
	}

	EdgeFlow copy() {
		return EdgeFlow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EdgeFlow && this.edge == other.edge && this.pattern == other.pattern && (this.offset == other.offset || (this.offset.isNaN && other.offset.isNaN)) && (this.speed == other.speed || (this.speed.isNaN && other.speed.isNaN)) && this.period == other.period;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.pattern, this.offset, this.speed, this.period);
}
