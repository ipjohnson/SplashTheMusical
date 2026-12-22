// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyDbLink {
	int source = 0;
	int target = 0;
	double value = 0.0;

	SankeyDbLink.ofIntIntDouble(int Source, int Target, double Value) {
		this.source = Source;
		this.target = Target;
		this.value = Value;
	}

	SankeyDbLink();

	SankeyDbLink._copy(SankeyDbLink other) {
		this.source = other.source;
		this.target = other.target;
		this.value = other.value;
	}

	SankeyDbLink copy() {
		return SankeyDbLink._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyDbLink && this.source == other.source && this.target == other.target && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.value);
}
