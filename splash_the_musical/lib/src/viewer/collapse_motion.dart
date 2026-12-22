// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CollapseMotion {
	late String id;
	int kind = 0;
	late ViewerRect from;
	late ViewerRect to;
	double begin = 0.0;
	double end = 0.0;

	CollapseMotion(String Id, int Kind, ViewerRect From, ViewerRect To, double Begin, double End) {
		this.id = Id;
		this.kind = Kind;
		this.from = From;
		this.to = To;
		this.begin = Begin;
		this.end = End;
	}

	CollapseMotion._copy(CollapseMotion other) {
		this.id = other.id;
		this.kind = other.kind;
		this.from = other.from;
		this.to = other.to;
		this.begin = other.begin;
		this.end = other.end;
	}

	CollapseMotion copy() {
		return CollapseMotion._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CollapseMotion && this.id == other.id && this.kind == other.kind && this.from == other.from && this.to == other.to && (this.begin == other.begin || (this.begin.isNaN && other.begin.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.kind, this.from, this.to, this.begin, this.end);
}
