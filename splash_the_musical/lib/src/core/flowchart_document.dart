// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDocument extends MermaidDocument {
	late String _diagramType;
	static const String SwimlaneKeyword = "swimlane-beta";
	late String keyword;
	String direction = "TB";
	List<FlowchartNode> nodes = <FlowchartNode>[];
	List<FlowchartEdge> edges = <FlowchartEdge>[];
	List<FlowchartSubgraph> subgraphs = <FlowchartSubgraph>[];
	List<FlowchartDroppedMember> droppedSubgraphMembers = <FlowchartDroppedMember>[];
	List<FlowchartClass> classes = <FlowchartClass>[];
	List<String>? defaultEdgeStyles = null;
	String? defaultInterpolate = null;

	FlowchartDocument() {
		this._diagramType = "flowchart-v2";
		this.keyword = "flowchart";
	}

	static FlowchartDocument ofType(String diagramType) {
		if (diagramType == null) {
			throw ArgumentError("ArgumentNullException: diagramType");
		}
		FlowchartDocument document = FlowchartDocument();
		document._diagramType = diagramType;
		document.keyword = FlowchartDocument.keywordOf(diagramType);
		return document;
	}

	static String keywordOf(String diagramType) {
		return (diagramType == "flowchart-elk") ? "flowchart-elk" : ((diagramType == "swimlane") ? "swimlane-beta" : "flowchart");
	}

	@override
	String get diagramType {
		return this._diagramType;
	}
}
