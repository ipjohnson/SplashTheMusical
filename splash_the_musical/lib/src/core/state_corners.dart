// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateCorners {
	double state = 0.0;
	double cluster = 0.0;

	StateCorners.ofDoubleDouble(double State, double Cluster) {
		this.state = State;
		this.cluster = Cluster;
	}

	StateCorners();

	StateCorners._copy(StateCorners other) {
		this.state = other.state;
		this.cluster = other.cluster;
	}

	StateCorners copy() {
		return StateCorners._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is StateCorners && (this.state == other.state || (this.state.isNaN && other.state.isNaN)) && (this.cluster == other.cluster || (this.cluster.isNaN && other.cluster.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.state, this.cluster);
}
