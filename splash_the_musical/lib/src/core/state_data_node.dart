// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateDataNode {
	late final String id;
	String? shape = null;
	List<String> label = <String>[""];
	bool isGroup = false;
	String? type = null;
	String? direction = null;
	String? parentId = null;
	String? noteOf = null;
	String domId = "";
	String cssClasses = "";
	List<String> cssStyles = <String>[];
	List<String> cssCompiledStyles = <String>[];
	int? colorIndex = null;
	double? padding = null;
	String? position = null;

	StateDataNode(String id) {
		this.id = id;
	}
}
