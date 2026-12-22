// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouterDestInfo {
	double dest = 0.0;
	double deviation = 0.0;
	double base_ = 0.0;
	double delta = 0.0;

	SwimlaneRouterDestInfo.ofDoubleDoubleDoubleDouble(double Dest, double Deviation, double Base, double Delta) {
		this.dest = Dest;
		this.deviation = Deviation;
		this.base_ = Base;
		this.delta = Delta;
	}

	SwimlaneRouterDestInfo();

	SwimlaneRouterDestInfo._copy(SwimlaneRouterDestInfo other) {
		this.dest = other.dest;
		this.deviation = other.deviation;
		this.base_ = other.base_;
		this.delta = other.delta;
	}

	SwimlaneRouterDestInfo copy() {
		return SwimlaneRouterDestInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRouterDestInfo && (this.dest == other.dest || (this.dest.isNaN && other.dest.isNaN)) && (this.deviation == other.deviation || (this.deviation.isNaN && other.deviation.isNaN)) && (this.base_ == other.base_ || (this.base_.isNaN && other.base_.isNaN)) && (this.delta == other.delta || (this.delta.isNaN && other.delta.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.dest, this.deviation, this.base_, this.delta);
}
