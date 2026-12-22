// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowParserLinkInfo {
	int kind = 0;
	int length = 0;
	String? id = null;
	String? label = null;
	int labelType = 0;

	AgentflowParserLinkInfo.ofAgentflowEdgeKindIntStringStringAgentflowLabelType(int Kind, int Length, String? Id, String? Label, int LabelType) {
		this.kind = Kind;
		this.length = Length;
		this.id = Id;
		this.label = Label;
		this.labelType = LabelType;
	}

	AgentflowParserLinkInfo();

	AgentflowParserLinkInfo._copy(AgentflowParserLinkInfo other) {
		this.kind = other.kind;
		this.length = other.length;
		this.id = other.id;
		this.label = other.label;
		this.labelType = other.labelType;
	}

	AgentflowParserLinkInfo copy() {
		return AgentflowParserLinkInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AgentflowParserLinkInfo && this.kind == other.kind && this.length == other.length && this.id == other.id && this.label == other.label && this.labelType == other.labelType;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.length, this.id, this.label, this.labelType);
}
