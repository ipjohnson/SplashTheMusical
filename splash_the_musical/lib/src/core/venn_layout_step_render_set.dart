// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennLayoutStepRenderSet {
	late List<String> sets;
	double size = 0.0;
	String? label = null;

	VennLayoutStepRenderSet(List<String> Sets, double Size, String? Label) {
		this.sets = Sets;
		this.size = Size;
		this.label = Label;
	}

	VennLayoutStepRenderSet._copy(VennLayoutStepRenderSet other) {
		this.sets = other.sets;
		this.size = other.size;
		this.label = other.label;
	}

	VennLayoutStepRenderSet copy() {
		return VennLayoutStepRenderSet._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennLayoutStepRenderSet && this.sets == other.sets && (this.size == other.size || (this.size.isNaN && other.size.isNaN)) && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.sets, this.size, this.label);
}
