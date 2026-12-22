// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartToken {
	int kind = 0;
	int start = 0;
	int length = 0;

	FlowchartToken.ofFlowchartTokenKindIntInt(int Kind, int Start, int Length) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
	}

	FlowchartToken();

	FlowchartToken._copy(FlowchartToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
	}

	FlowchartToken copy() {
		return FlowchartToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartToken && this.kind == other.kind && this.start == other.start && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length);

	int get end {
		return this.start + this.length;
	}
}
