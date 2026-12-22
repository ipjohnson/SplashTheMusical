// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementBoxContent {
	late String type;
	late String name;
	late List<String> body;
	late FontSpec configFont;

	RequirementBoxContent(String Type, String Name, List<String> Body, FontSpec ConfigFont) {
		this.type = Type;
		this.name = Name;
		this.body = Body;
		this.configFont = ConfigFont;
	}

	RequirementBoxContent._copy(RequirementBoxContent other) {
		this.type = other.type;
		this.name = other.name;
		this.body = other.body;
		this.configFont = other.configFont;
	}

	RequirementBoxContent copy() {
		return RequirementBoxContent._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RequirementBoxContent && this.type == other.type && this.name == other.name && this.body == other.body && this.configFont == other.configFont;
	}

	@override
	int get hashCode => Object.hash(this.type, this.name, this.body, this.configFont);
}
