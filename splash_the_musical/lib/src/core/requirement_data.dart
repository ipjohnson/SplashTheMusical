// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementData {

	static (List<FlowNode>, List<FlowEdge>) get(RequirementDb db, String? curve, FontSpec configFont) {
		if (db == null) {
			throw ArgumentError("ArgumentNullException: db");
		}
		List<FlowNode> nodes = <FlowNode>[];
		List<RequirementDbNode> t14355_l = db.requirements;
		int t14356_n = t14355_l.length;
		for (int t14357_i = 0; t14357_i < t14356_n; t14357_i++) {
			RequirementDbNode requirement = t14355_l[t14357_i];
			{
				int? t14358_p;
				int? t14359_p;
				nodes.add(RequirementData.node(requirement, nodes.length, RequirementBoxContent("&lt;&lt;${RequirementData.kindName(requirement.kind)}&gt;&gt;", requirement.name, <String>[RequirementData.line("ID: ", requirement.id), RequirementData.line("Text: ", requirement.text), RequirementData.line("Risk: ", ((t14358_p = requirement.risk) != null) ? RequirementData.riskName(t14358_p!) : ""), RequirementData.line("Verification: ", ((t14359_p = requirement.verifyMethod) != null) ? RequirementData.verifyMethodName(t14359_p!) : "")], configFont)));
			}
		}
		List<RequirementDbNode> t14360_l = db.elements;
		int t14361_n = t14360_l.length;
		for (int t14362_i = 0; t14362_i < t14361_n; t14362_i++) {
			RequirementDbNode element = t14360_l[t14362_i];
			{
				nodes.add(RequirementData.node(element, nodes.length, RequirementBoxContent("&lt;&lt;Element&gt;&gt;", element.name, <String>[RequirementData.line("Type: ", element.type), RequirementData.line("Doc Ref: ", element.docRef)], configFont)));
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int i = 0; i < db.relationships.length; i++) {
			RequirementRelationship relationship = db.relationships[i];
			bool contains = relationship.type == 0;
			String type = RequirementData.relationshipName(relationship.type);
			FlowEdge t14363_new = FlowEdge();
			t14363_new.id = RequirementData.edgeId(relationship, i);
			t14363_new.index = i;
			t14363_new.start = relationship.source;
			t14363_new.end = relationship.target;
			t14363_new.label = "&lt;&lt;${type}&gt;&gt;";
			t14363_new.labelType = 2;
			t14363_new.classes = "relationshipLine";
			t14363_new.styles = <String>["fill:none", contains ? "" : "stroke-dasharray: 10,7"];
			t14363_new.pattern = contains ? "normal" : "dashed";
			t14363_new.arrowTypeStart = contains ? "requirement_contains" : "";
			t14363_new.arrowTypeEnd = contains ? "" : "requirement_arrow";
			t14363_new.curve = curve;
			edges.add(t14363_new);
		}
		return (nodes, edges);
	}

	static String kindName(int kind) {
		return (kind == 0) ? "Requirement" : ((kind == 1) ? "Functional Requirement" : ((kind == 2) ? "Interface Requirement" : ((kind == 3) ? "Performance Requirement" : ((kind == 4) ? "Physical Requirement" : "Design Constraint"))));
	}

	static String riskName(int risk) {
		return (risk == 0) ? "Low" : ((risk == 1) ? "Medium" : ((risk == 2) ? "High" : ((risk == 0) ? "Low" : ((risk == 1) ? "Medium" : ((risk == 2) ? "High" : NumberFormat.toDecimal(risk, 0))))));
	}

	static String verifyMethodName(int method) {
		return (method == 0) ? "Analysis" : ((method == 1) ? "Demonstration" : ((method == 2) ? "Inspection" : ((method == 3) ? "Test" : ((method == 0) ? "Analysis" : ((method == 1) ? "Demonstration" : ((method == 2) ? "Inspection" : ((method == 3) ? "Test" : NumberFormat.toDecimal(method, 0))))))));
	}

	static String edgeId(RequirementRelationship relationship, int index) {
		return "${relationship.source}-${relationship.target}-${index.toString()}";
	}

	static String relationshipName(int type) {
		return (type == 0) ? "contains" : ((type == 1) ? "copies" : ((type == 2) ? "derives" : ((type == 3) ? "satisfies" : ((type == 4) ? "verifies" : ((type == 5) ? "refines" : ((type == 6) ? "traces" : InvariantCase.toLowerInvariantString((type == 0) ? "Contains" : ((type == 1) ? "Copies" : ((type == 2) ? "Derives" : ((type == 3) ? "Satisfies" : ((type == 4) ? "Verifies" : ((type == 5) ? "Refines" : ((type == 6) ? "Traces" : NumberFormat.toDecimal(type, 0))))))))))))));
	}

	static FlowNode node(RequirementDbNode node, int index, RequirementBoxContent content) {
		FlowNode t14364_new = FlowNode();
		t14364_new.id = node.name;
		t14364_new.domId = node.name;
		t14364_new.shape = "requirementBox";
		t14364_new.cssStyles = node.cssStyles;
		t14364_new.classes = StringJoin.joinCharIEnumerable(32, node.classes);
		t14364_new.colorIndex = index;
		t14364_new.requirementBox = content;
		return t14364_new;
	}

	static String line(String caption, String value) {
		return (value.length > 0) ? "${caption}${value}" : "";
	}
}
