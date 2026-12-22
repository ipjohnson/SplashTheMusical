// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationTime {
	String? track = null;
	bool end = false;
	late TimeSpan offset;

	AnimationTime.ofStringBoolTimeSpan(String? Track, bool End, TimeSpan Offset) {
		this.track = Track;
		this.end = End;
		this.offset = Offset;
	}

	AnimationTime();

	AnimationTime._copy(AnimationTime other) {
		this.track = other.track;
		this.end = other.end;
		this.offset = other.offset;
	}

	AnimationTime copy() {
		return AnimationTime._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationTime && this.track == other.track && this.end == other.end && this.offset == other.offset;
	}

	@override
	int get hashCode => Object.hash(this.track, this.end, this.offset);
}
