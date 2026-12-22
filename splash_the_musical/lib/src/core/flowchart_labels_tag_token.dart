// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLabelsTagToken {
	int kind = 0;
	int end = 0;
	int nameStart = 0;
	int nameEnd = 0;

	FlowchartLabelsTagToken.ofFlowchartLabelsTagKindIntIntInt(int Kind, int End, int NameStart, int NameEnd) {
		this.kind = Kind;
		this.end = End;
		this.nameStart = NameStart;
		this.nameEnd = NameEnd;
	}

	FlowchartLabelsTagToken();

	FlowchartLabelsTagToken._copy(FlowchartLabelsTagToken other) {
		this.kind = other.kind;
		this.end = other.end;
		this.nameStart = other.nameStart;
		this.nameEnd = other.nameEnd;
	}

	FlowchartLabelsTagToken copy() {
		return FlowchartLabelsTagToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartLabelsTagToken && this.kind == other.kind && this.end == other.end && this.nameStart == other.nameStart && this.nameEnd == other.nameEnd;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.end, this.nameStart, this.nameEnd);

	int name(Uint16List html_a, int html_o, int html_n) {
		return (html_o + this.nameStart) * 67108864 + (this.nameEnd - this.nameStart);
	}
}
