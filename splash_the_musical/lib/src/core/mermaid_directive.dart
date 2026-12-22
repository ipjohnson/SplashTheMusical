// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidDirective {
	late String type;
	MermaidValue? arguments_ = null;
	String? invalidArguments = null;

	MermaidDirective(String Type, MermaidValue? Arguments) {
		this.type = Type;
		this.arguments_ = Arguments;
	}

	MermaidDirective._copy(MermaidDirective other) {
		this.type = other.type;
		this.arguments_ = other.arguments_;
		this.invalidArguments = other.invalidArguments;
	}

	MermaidDirective copy() {
		return MermaidDirective._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MermaidDirective && this.type == other.type && this.arguments_ == other.arguments_ && this.invalidArguments == other.invalidArguments;
	}

	@override
	int get hashCode => Object.hash(this.type, this.arguments_, this.invalidArguments);
}
