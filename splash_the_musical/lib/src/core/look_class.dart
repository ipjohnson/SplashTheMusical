// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookClass {
	late String name;
	late List<String> styles;
	List<String> textStyles = <String>[];

	LookClass(String Name, List<String> Styles) {
		this.name = Name;
		this.styles = Styles;
	}

	LookClass._copy(LookClass other) {
		this.name = other.name;
		this.styles = other.styles;
		this.textStyles = other.textStyles;
	}

	LookClass copy() {
		return LookClass._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookClass && this.name == other.name && this.styles == other.styles && this.textStyles == other.textStyles;
	}

	@override
	int get hashCode => Object.hash(this.name, this.styles, this.textStyles);
}
