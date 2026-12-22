// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouteShape {
	late List<SwimlaneSegment> segments;
	late List<SwimlanePoint> bends;

	SwimlaneRouteShape(List<SwimlaneSegment> Segments, List<SwimlanePoint> Bends) {
		this.segments = Segments;
		this.bends = Bends;
	}

	SwimlaneRouteShape._copy(SwimlaneRouteShape other) {
		this.segments = other.segments;
		this.bends = other.bends;
	}

	SwimlaneRouteShape copy() {
		return SwimlaneRouteShape._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRouteShape && this.segments == other.segments && this.bends == other.bends;
	}

	@override
	int get hashCode => Object.hash(this.segments, this.bends);
}
