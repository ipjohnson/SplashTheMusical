// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataTrend {
	late String nodeId;
	double targetX = 0.0;
	double targetY = 0.0;

	WardleyDataTrend(String NodeId, double TargetX, double TargetY) {
		this.nodeId = NodeId;
		this.targetX = TargetX;
		this.targetY = TargetY;
	}

	WardleyDataTrend._copy(WardleyDataTrend other) {
		this.nodeId = other.nodeId;
		this.targetX = other.targetX;
		this.targetY = other.targetY;
	}

	WardleyDataTrend copy() {
		return WardleyDataTrend._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyDataTrend && this.nodeId == other.nodeId && (this.targetX == other.targetX || (this.targetX.isNaN && other.targetX.isNaN)) && (this.targetY == other.targetY || (this.targetY.isNaN && other.targetY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.nodeId, this.targetX, this.targetY);
}
