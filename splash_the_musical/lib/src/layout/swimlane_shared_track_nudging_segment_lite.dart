// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneSharedTrackNudgingSegmentLite {
	late SwimlaneSegment segment;
	late SwimlaneEdge edge;
	bool interior = false;

	SwimlaneSharedTrackNudgingSegmentLite(SwimlaneSegment Segment, SwimlaneEdge Edge, bool Interior) {
		this.segment = Segment;
		this.edge = Edge;
		this.interior = Interior;
	}

	SwimlaneSharedTrackNudgingSegmentLite._copy(SwimlaneSharedTrackNudgingSegmentLite other) {
		this.segment = other.segment;
		this.edge = other.edge;
		this.interior = other.interior;
	}

	SwimlaneSharedTrackNudgingSegmentLite copy() {
		return SwimlaneSharedTrackNudgingSegmentLite._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneSharedTrackNudgingSegmentLite && this.segment == other.segment && this.edge == other.edge && this.interior == other.interior;
	}

	@override
	int get hashCode => Object.hash(this.segment, this.edge, this.interior);

	int get index {
		return this.segment.index;
	}

	SwimlanePoint get a {
		return this.segment.a;
	}

	SwimlanePoint get b {
		return this.segment.b;
	}

	bool get horizontal {
		return this.segment.horizontal;
	}

	bool get vertical {
		return this.segment.vertical;
	}
}
