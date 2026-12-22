// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StrictStyling {
	int mode = 0;
	List<String> allowedClasses = <String>[];

	StrictStyling();

	StrictStyling._copy(StrictStyling other) {
		this.mode = other.mode;
		this.allowedClasses = other.allowedClasses;
	}

	StrictStyling copy() {
		return StrictStyling._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is StrictStyling && this.mode == other.mode && this.allowedClasses == other.allowedClasses;
	}

	@override
	int get hashCode => Object.hash(this.mode, this.allowedClasses);
}
