// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgWriterMarkerUse {
	String? start = null;
	String? end = null;
	late MarkerEnds ends;
	double strokeWidth = 0.0;
	String? transform = null;
	String? opacity = null;
	late ComputedStyle context;

	SvgWriterMarkerUse.ofStringStringMarkerEndsDoubleStringStringComputedStyle(String? Start, String? End, MarkerEnds Ends, double StrokeWidth, String? Transform, String? Opacity, ComputedStyle Context) {
		this.start = Start;
		this.end = End;
		this.ends = Ends;
		this.strokeWidth = StrokeWidth;
		this.transform = Transform;
		this.opacity = Opacity;
		this.context = Context;
	}

	SvgWriterMarkerUse();

	SvgWriterMarkerUse._copy(SvgWriterMarkerUse other) {
		this.start = other.start;
		this.end = other.end;
		this.ends = other.ends;
		this.strokeWidth = other.strokeWidth;
		this.transform = other.transform;
		this.opacity = other.opacity;
		this.context = other.context;
	}

	SvgWriterMarkerUse copy() {
		return SvgWriterMarkerUse._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgWriterMarkerUse && this.start == other.start && this.end == other.end && this.ends == other.ends && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.transform == other.transform && this.opacity == other.opacity && this.context == other.context;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end, this.ends, this.strokeWidth, this.transform, this.opacity, this.context);
}
