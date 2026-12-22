// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionPlace {
	late ShapeBounds box;
	late ShapeBounds anchor;
	ShapeBounds? foot = null;

	AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(ShapeBounds Box, ShapeBounds Anchor, ShapeBounds? Foot) {
		this.box = Box;
		this.anchor = Anchor;
		this.foot = Foot;
	}

	AttentionPlace();

	AttentionPlace._copy(AttentionPlace other) {
		this.box = other.box;
		this.anchor = other.anchor;
		this.foot = other.foot;
	}

	AttentionPlace copy() {
		return AttentionPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionPlace && this.box == other.box && this.anchor == other.anchor && this.foot == other.foot;
	}

	@override
	int get hashCode => Object.hash(this.box, this.anchor, this.foot);
}
