// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDagreRecordedInput {
	int height = 0;
	late DagreInput input;

	FlowchartDagreRecordedInput.ofIntDagreInput(int Height, DagreInput Input) {
		this.height = Height;
		this.input = Input;
	}

	FlowchartDagreRecordedInput();

	FlowchartDagreRecordedInput._copy(FlowchartDagreRecordedInput other) {
		this.height = other.height;
		this.input = other.input;
	}

	FlowchartDagreRecordedInput copy() {
		return FlowchartDagreRecordedInput._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartDagreRecordedInput && this.height == other.height && this.input == other.input;
	}

	@override
	int get hashCode => Object.hash(this.height, this.input);
}
