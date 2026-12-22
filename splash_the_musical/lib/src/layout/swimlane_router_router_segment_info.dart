// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouterRouterSegmentInfo {
	int edgeIndex = 0;
	int segmentIndex = 0;
	int trackIndex = 0;
	double from = 0.0;
	double to = 0.0;

	SwimlaneRouterRouterSegmentInfo.ofIntIntIntDoubleDouble(int EdgeIndex, int SegmentIndex, int TrackIndex, double From, double To) {
		this.edgeIndex = EdgeIndex;
		this.segmentIndex = SegmentIndex;
		this.trackIndex = TrackIndex;
		this.from = From;
		this.to = To;
	}

	SwimlaneRouterRouterSegmentInfo();

	SwimlaneRouterRouterSegmentInfo._copy(SwimlaneRouterRouterSegmentInfo other) {
		this.edgeIndex = other.edgeIndex;
		this.segmentIndex = other.segmentIndex;
		this.trackIndex = other.trackIndex;
		this.from = other.from;
		this.to = other.to;
	}

	SwimlaneRouterRouterSegmentInfo copy() {
		return SwimlaneRouterRouterSegmentInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRouterRouterSegmentInfo && this.edgeIndex == other.edgeIndex && this.segmentIndex == other.segmentIndex && this.trackIndex == other.trackIndex && (this.from == other.from || (this.from.isNaN && other.from.isNaN)) && (this.to == other.to || (this.to.isNaN && other.to.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.edgeIndex, this.segmentIndex, this.trackIndex, this.from, this.to);
}
