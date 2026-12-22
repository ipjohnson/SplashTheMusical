// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataPipeline {
	late String nodeId;
	late List<String> componentIds;

	WardleyDataPipeline(String NodeId, List<String> ComponentIds) {
		this.nodeId = NodeId;
		this.componentIds = ComponentIds;
	}

	WardleyDataPipeline._copy(WardleyDataPipeline other) {
		this.nodeId = other.nodeId;
		this.componentIds = other.componentIds;
	}

	WardleyDataPipeline copy() {
		return WardleyDataPipeline._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyDataPipeline && this.nodeId == other.nodeId && this.componentIds == other.componentIds;
	}

	@override
	int get hashCode => Object.hash(this.nodeId, this.componentIds);
}
