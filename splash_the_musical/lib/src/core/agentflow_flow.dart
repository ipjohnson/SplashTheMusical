// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowFlow {
	late final String id;
	String title = "";
	int labelType = 0;
	List<String> nodes = <String>[];
	String? direction = null;
	MermaidValue? metadata = null;
	List<String> classes = <String>[];

	AgentflowFlow(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this.id = id;
	}
}
