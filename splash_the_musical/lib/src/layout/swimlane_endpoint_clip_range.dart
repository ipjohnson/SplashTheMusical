// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneEndpointClipRange {
	double lo = 0.0;
	double hi = 0.0;

	SwimlaneEndpointClipRange.ofDoubleDouble(double Lo, double Hi) {
		this.lo = Lo;
		this.hi = Hi;
	}

	SwimlaneEndpointClipRange();

	SwimlaneEndpointClipRange._copy(SwimlaneEndpointClipRange other) {
		this.lo = other.lo;
		this.hi = other.hi;
	}

	SwimlaneEndpointClipRange copy() {
		return SwimlaneEndpointClipRange._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneEndpointClipRange && (this.lo == other.lo || (this.lo.isNaN && other.lo.isNaN)) && (this.hi == other.hi || (this.hi.isNaN && other.hi.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.lo, this.hi);
}
