// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementDbNode {
	late final String name;
	bool isRequirement = false;
	int kind = 0;
	String id = "";
	String text = "";
	int? risk = null;
	int? verifyMethod = null;
	String type = "";
	String docRef = "";
	final List<String> cssStyles = <String>[];
	final List<String> classes = <String>["default"];

	RequirementDbNode(String name, bool isRequirement) {
		this.name = name;
		this.isRequirement = isRequirement;
	}
}
