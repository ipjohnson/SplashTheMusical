// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadPath {
	int after = 0;
	late RailroadPathData data;

	RailroadPath.ofIntRailroadPathData(int After, RailroadPathData Data) {
		this.after = After;
		this.data = Data;
	}

	RailroadPath();

	RailroadPath._copy(RailroadPath other) {
		this.after = other.after;
		this.data = other.data;
	}

	RailroadPath copy() {
		return RailroadPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RailroadPath && this.after == other.after && this.data == other.data;
	}

	@override
	int get hashCode => Object.hash(this.after, this.data);
}
