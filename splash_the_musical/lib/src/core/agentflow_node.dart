// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowNode {
	late final String id;
	late String label;
	int labelType = 0;
	String? shape = null;
	bool isConnector = false;
	MermaidValue? metadata = null;
	List<String> classes = <String>[];
	List<String> styles = <String>[];
	String? link = null;
	String? linkTarget = null;
	String? tooltip = null;

	AgentflowNode(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		this.id = id;
		this.label = id;
	}
}
