// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassDataNode {
	late final String id;
	String type = "";
	String label = "";
	String text = "";
	String cssClasses = "default";
	final List<ClassMemberText> methods = <ClassMemberText>[];
	final List<ClassMemberText> attributes = <ClassMemberText>[];
	final List<String> annotations = <String>[];
	final List<String> styles = <String>[];
	String? parent = null;
	String? link = null;
	String? linkTarget = null;
	bool haveCallback = false;
	String? tooltip = null;

	ClassDataNode(String id) {
		this.id = id;
	}
}
