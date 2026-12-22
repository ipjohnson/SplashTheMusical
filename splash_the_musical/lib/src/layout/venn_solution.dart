// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennSolution {
	late JsObject<VennCircleState> circles;
	late JsObject<VennTextCentre> textCentres;

	VennSolution(JsObject<VennCircleState> Circles, JsObject<VennTextCentre> TextCentres) {
		this.circles = Circles;
		this.textCentres = TextCentres;
	}

	VennSolution._copy(VennSolution other) {
		this.circles = other.circles;
		this.textCentres = other.textCentres;
	}

	VennSolution copy() {
		return VennSolution._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennSolution && this.circles == other.circles && this.textCentres == other.textCentres;
	}

	@override
	int get hashCode => Object.hash(this.circles, this.textCentres);
}
