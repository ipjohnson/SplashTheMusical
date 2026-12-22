// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class C4Statement {
	late final List<C4Argument> arguments_;

	C4Statement(List<C4Argument> arguments_) {
		if (arguments_ == null) {
			throw ArgumentError("ArgumentNullException: arguments");
		}
		this.arguments_ = arguments_;
	}
}
