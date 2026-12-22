// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimatedShape {
	late String before;
	late String shapeSvg;
	late String markers;
	late String after;
	late String name;
	late String outline;
	late AnimationMatrix toRoot;

	AnimatedShape(String Before, String ShapeSvg, String Markers, String After, String Name, String Outline, AnimationMatrix ToRoot) {
		this.before = Before;
		this.shapeSvg = ShapeSvg;
		this.markers = Markers;
		this.after = After;
		this.name = Name;
		this.outline = Outline;
		this.toRoot = ToRoot;
	}

	AnimatedShape._copy(AnimatedShape other) {
		this.before = other.before;
		this.shapeSvg = other.shapeSvg;
		this.markers = other.markers;
		this.after = other.after;
		this.name = other.name;
		this.outline = other.outline;
		this.toRoot = other.toRoot;
	}

	AnimatedShape copy() {
		return AnimatedShape._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimatedShape && this.before == other.before && this.shapeSvg == other.shapeSvg && this.markers == other.markers && this.after == other.after && this.name == other.name && this.outline == other.outline && this.toRoot == other.toRoot;
	}

	@override
	int get hashCode => Object.hash(this.before, this.shapeSvg, this.markers, this.after, this.name, this.outline, this.toRoot);
}
