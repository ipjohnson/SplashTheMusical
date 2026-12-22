// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseSvdResult {
	late List<Float64List?> u;
	late List<Float64List?> v;
	late Float64List s;

	FcoseSvdResult(List<Float64List?> U, List<Float64List?> V, Float64List S) {
		this.u = U;
		this.v = V;
		this.s = S;
	}

	FcoseSvdResult._copy(FcoseSvdResult other) {
		this.u = other.u;
		this.v = other.v;
		this.s = other.s;
	}

	FcoseSvdResult copy() {
		return FcoseSvdResult._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseSvdResult && this.u == other.u && this.v == other.v && this.s == other.s;
	}

	@override
	int get hashCode => Object.hash(this.u, this.v, this.s);
}
