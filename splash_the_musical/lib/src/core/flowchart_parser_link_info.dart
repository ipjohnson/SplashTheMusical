// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartParserLinkInfo {
	int type = 0;
	int stroke = 0;
	int? length = null;
	String? id = null;
	String? label = null;
	int labelType = 0;

	FlowchartParserLinkInfo.ofFlowchartEdgeTypeFlowchartStrokeNullableIntStringStringFlowchartLabelType(int Type, int Stroke, int? Length, String? Id, String? Label, int LabelType) {
		this.type = Type;
		this.stroke = Stroke;
		this.length = Length;
		this.id = Id;
		this.label = Label;
		this.labelType = LabelType;
	}

	FlowchartParserLinkInfo();

	FlowchartParserLinkInfo._copy(FlowchartParserLinkInfo other) {
		this.type = other.type;
		this.stroke = other.stroke;
		this.length = other.length;
		this.id = other.id;
		this.label = other.label;
		this.labelType = other.labelType;
	}

	FlowchartParserLinkInfo copy() {
		return FlowchartParserLinkInfo._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartParserLinkInfo && this.type == other.type && this.stroke == other.stroke && this.length == other.length && this.id == other.id && this.label == other.label && this.labelType == other.labelType;
	}

	@override
	int get hashCode => Object.hash(this.type, this.stroke, this.length, this.id, this.label, this.labelType);
}
