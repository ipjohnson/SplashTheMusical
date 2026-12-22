// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class HitTarget {
	late String id;
	late ViewerRect bounds;

	HitTarget(String Id, ViewerRect Bounds) {
		this.id = Id;
		this.bounds = Bounds;
	}

	HitTarget._copy(HitTarget other) {
		this.id = other.id;
		this.bounds = other.bounds;
	}

	HitTarget copy() {
		return HitTarget._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is HitTarget && this.id == other.id && this.bounds == other.bounds;
	}

	@override
	int get hashCode => Object.hash(this.id, this.bounds);
}
