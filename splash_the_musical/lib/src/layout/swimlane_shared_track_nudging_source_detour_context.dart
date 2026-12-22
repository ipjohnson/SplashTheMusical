// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneSharedTrackNudgingSourceDetourContext {
	late SwimlanePoint sourceCenter;
	late SwimlanePoint targetCenter;
	late SwimlaneRect sourceRect;
	late List<SwimlanePoint> tail;

	SwimlaneSharedTrackNudgingSourceDetourContext(SwimlanePoint SourceCenter, SwimlanePoint TargetCenter, SwimlaneRect SourceRect, List<SwimlanePoint> Tail) {
		this.sourceCenter = SourceCenter;
		this.targetCenter = TargetCenter;
		this.sourceRect = SourceRect;
		this.tail = Tail;
	}

	SwimlaneSharedTrackNudgingSourceDetourContext._copy(SwimlaneSharedTrackNudgingSourceDetourContext other) {
		this.sourceCenter = other.sourceCenter;
		this.targetCenter = other.targetCenter;
		this.sourceRect = other.sourceRect;
		this.tail = other.tail;
	}

	SwimlaneSharedTrackNudgingSourceDetourContext copy() {
		return SwimlaneSharedTrackNudgingSourceDetourContext._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneSharedTrackNudgingSourceDetourContext && this.sourceCenter == other.sourceCenter && this.targetCenter == other.targetCenter && this.sourceRect == other.sourceRect && this.tail == other.tail;
	}

	@override
	int get hashCode => Object.hash(this.sourceCenter, this.targetCenter, this.sourceRect, this.tail);
}
