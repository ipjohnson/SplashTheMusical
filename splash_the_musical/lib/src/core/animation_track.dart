// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationTrack {
	String? id = null;
	String target = "";
	List<AnimationElement> elements = <AnimationElement>[];
	List<AnimationElement> reversed = <AnimationElement>[];
	int property = 0;
	List<AnimationKeyframe> keyframes = <AnimationKeyframe>[];
	AnimationTravel? travel = null;
	TimeSpan begin = TimeSpan();
	TimeSpan end = TimeSpan();

	AnimationTrack() {
	}

	AnimationTrack._copy(AnimationTrack other) {
		this.id = other.id;
		this.target = other.target;
		this.elements = other.elements;
		this.reversed = other.reversed;
		this.property = other.property;
		this.keyframes = other.keyframes;
		this.travel = other.travel;
		this.begin = other.begin;
		this.end = other.end;
	}

	AnimationTrack copy() {
		return AnimationTrack._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationTrack && this.id == other.id && this.target == other.target && this.elements == other.elements && this.reversed == other.reversed && this.property == other.property && this.keyframes == other.keyframes && this.travel == other.travel && this.begin == other.begin && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.id, this.target, this.elements, this.reversed, this.property, this.keyframes, this.travel, this.begin, this.end);
}
