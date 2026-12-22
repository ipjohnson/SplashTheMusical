// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PointPick {
	int kind = 0;
	late List<ScopeElement> lit;

	PointPick(int Kind, List<ScopeElement> Lit) {
		this.kind = Kind;
		this.lit = Lit;
	}

	PointPick._copy(PointPick other) {
		this.kind = other.kind;
		this.lit = other.lit;
	}

	PointPick copy() {
		return PointPick._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PointPick && this.kind == other.kind && this.lit == other.lit;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.lit);

	static PointPick get lowest {
		return PointPick(0, <ScopeElement>[]);
	}

	static PointPick get biggest {
		return PointPick(1, <ScopeElement>[]);
	}

	static PointPick? of(List<ScopeElement> lit) {
		return (lit.length > 0) ? (PointPick(2, lit)) : null;
	}
}
