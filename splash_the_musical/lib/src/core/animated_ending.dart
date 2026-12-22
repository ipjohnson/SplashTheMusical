// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimatedEnding {
	late String name;
	int? role = null;
	late TimeSpan begin;
	AnimatedSvg? svg = null;

	AnimatedEnding(String Name, int? Role, TimeSpan Begin, AnimatedSvg? Svg) {
		this.name = Name;
		this.role = Role;
		this.begin = Begin;
		this.svg = Svg;
	}

	AnimatedEnding._copy(AnimatedEnding other) {
		this.name = other.name;
		this.role = other.role;
		this.begin = other.begin;
		this.svg = other.svg;
	}

	AnimatedEnding copy() {
		return AnimatedEnding._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimatedEnding && this.name == other.name && this.role == other.role && this.begin == other.begin && this.svg == other.svg;
	}

	@override
	int get hashCode => Object.hash(this.name, this.role, this.begin, this.svg);
}
