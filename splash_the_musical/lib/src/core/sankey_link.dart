// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyLink {
	late String source;
	late String target;
	double value = 0.0;

	SankeyLink.ofStringStringDouble(String Source, String Target, double Value) {
		this.source = Source;
		this.target = Target;
		this.value = Value;
	}

	SankeyLink();

	SankeyLink._copy(SankeyLink other) {
		this.source = other.source;
		this.target = other.target;
		this.value = other.value;
	}

	SankeyLink copy() {
		return SankeyLink._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SankeyLink && this.source == other.source && this.target == other.target && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.source, this.target, this.value);
}
