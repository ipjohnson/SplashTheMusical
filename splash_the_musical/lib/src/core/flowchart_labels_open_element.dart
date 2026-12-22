// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartLabelsOpenElement {
	late String name;
	int namespace_ = 0;
	int action = 0;

	FlowchartLabelsOpenElement.ofStringFlowchartLabelsElementNamespaceFlowchartLabelsElementAction(String Name, int Namespace, int Action) {
		this.name = Name;
		this.namespace_ = Namespace;
		this.action = Action;
	}

	FlowchartLabelsOpenElement();

	FlowchartLabelsOpenElement._copy(FlowchartLabelsOpenElement other) {
		this.name = other.name;
		this.namespace_ = other.namespace_;
		this.action = other.action;
	}

	FlowchartLabelsOpenElement copy() {
		return FlowchartLabelsOpenElement._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartLabelsOpenElement && this.name == other.name && this.namespace_ == other.namespace_ && this.action == other.action;
	}

	@override
	int get hashCode => Object.hash(this.name, this.namespace_, this.action);
}
