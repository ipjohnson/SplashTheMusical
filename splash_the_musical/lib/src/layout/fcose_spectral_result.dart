// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseSpectralResult {
	late List<String> ids;
	late Float64List x;
	late Float64List y;

	FcoseSpectralResult(List<String> Ids, Float64List X, Float64List Y) {
		this.ids = Ids;
		this.x = X;
		this.y = Y;
	}

	FcoseSpectralResult._copy(FcoseSpectralResult other) {
		this.ids = other.ids;
		this.x = other.x;
		this.y = other.y;
	}

	FcoseSpectralResult copy() {
		return FcoseSpectralResult._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseSpectralResult && this.ids == other.ids && this.x == other.x && this.y == other.y;
	}

	@override
	int get hashCode => Object.hash(this.ids, this.x, this.y);
}
