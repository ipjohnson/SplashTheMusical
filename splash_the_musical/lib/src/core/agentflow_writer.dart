// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowWriter {

	static void write(AgentflowDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		(((((output..write("agentflow-beta " ?? "")))..write(document.direction ?? "")))..writeCharCode(10));
		String? title = null;
		if ((title = document.accessibilityTitle) != null) {
			(((((((output..write("  " ?? "")))..write("accTitle: " ?? "")))..write(title! ?? "")))..writeCharCode(10));
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			if (description!.contains(String.fromCharCode(10))) {
				(((((((output..write("  " ?? "")))..write("accDescr {\n" ?? "")))..write(description! ?? "")))..write("\n}\n" ?? ""));
			} else {
				(((((((output..write("  " ?? "")))..write("accDescr: " ?? "")))..write(description! ?? "")))..writeCharCode(10));
			}
		}
		List<AgentflowClass> t6543_l = document.classes;
		int t6544_n = t6543_l.length;
		for (int t6545_i = 0; t6545_i < t6544_n; t6545_i++) {
			AgentflowClass cls = t6543_l[t6545_i];
			{
				(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((((output..write("  " ?? "")))..write("classDef " ?? "")))..write(cls.id ?? "")))..writeCharCode(32)), 44, cls.styles)..writeCharCode(10));
			}
		}
		List<AgentflowNode> t6546_l = document.nodes;
		int t6547_n = t6546_l.length;
		for (int t6548_i = 0; t6548_i < t6547_n; t6548_i++) {
			AgentflowNode node = t6546_l[t6548_i];
			{
				AgentflowWriter.writeNode(node, output);
			}
		}
		Int32List parents = AgentflowWriter.flowParents(document.flows);
		Int32List index = Int32List(1);
		index[0] = 0;
		for (int i = 0; i < document.flows.length; i++) {
			if (parents[i] < 0) {
				AgentflowWriter.writeFlow(document.flows, parents, i, index, 1, output);
			}
		}
		List<AgentflowEdge> t6549_l = document.edges;
		int t6550_n = t6549_l.length;
		for (int t6551_i = 0; t6551_i < t6550_n; t6551_i++) {
			AgentflowEdge edge = t6549_l[t6551_i];
			{
				AgentflowWriter.writeEdge(edge, output);
			}
		}
		List<AgentflowEdge> t6552_l = document.edges;
		int t6553_n = t6552_l.length;
		for (int t6554_i = 0; t6554_i < t6553_n; t6554_i++) {
			AgentflowEdge edge = t6552_l[t6554_i];
			{
				MermaidValue? metadata = null;
				if ((((metadata = edge.metadata) != null) && (metadata!.kind == 5)) && (metadata!.entries.length > 0)) {
					(((output..write("  " ?? "")))..write(edge.id ?? ""));
					AgentflowWriter.appendMetadata(output, metadata!);
					(output..writeCharCode(10));
				}
			}
		}
		if (document.globalNodes.length > 0) {
			(((output..write("  " ?? "")))..write("global\n" ?? ""));
			List<String> t6557_l = document.globalNodes;
			int t6558_n = t6557_l.length;
			for (int t6559_i = 0; t6559_i < t6558_n; t6559_i++) {
				String id = t6557_l[t6559_i];
				{
					(((((((output..write("  " ?? "")))..write("  " ?? "")))..write(id ?? "")))..writeCharCode(10));
				}
			}
			(((output..write("  " ?? "")))..write("end\n" ?? ""));
		}
		AgentflowWriter.writeStyling(document, output);
	}

	static void writeNode(AgentflowNode node, StringBuffer output) {
		if (node.isConnector) {
			(((((output..write("  " ?? "")))..write("connector " ?? "")))..write(node.id ?? ""));
			if (node.label != node.id) {
				(((((output..write("[\"" ?? "")))..write(node.label ?? "")))..write("\"]" ?? ""));
			}
			MermaidValue? connectorData = null;
			if ((((connectorData = node.metadata) != null) && (connectorData!.kind == 5)) && (connectorData!.entries.length > 0)) {
				AgentflowWriter.appendMetadata(output, connectorData!);
			}
			(output..writeCharCode(10));
			return;
		}
		MermaidValue? data = null;
		MermaidValue? metadata = ((((data = node.metadata) != null) && (data!.kind == 5)) && (data!.entries.length > 0)) ? data! : null;
		if (metadata == null) {
			(((output..write("  " ?? "")))..write(node.id ?? ""));
			if (((node.shape != null) || (node.label != node.id)) || (node.labelType != 0)) {
				AgentflowWriter.appendBrackets(output, node.shape ?? "square", node.label, node.labelType);
			}
			(output..writeCharCode(10));
			return;
		}
		(String?, String?, int) t6564_t = AgentflowWriter.fromMetadata(metadata!);
		String? shape = t6564_t.$1;
		String? label = t6564_t.$2;
		int labelType = t6564_t.$3;
		if (((shape == node.shape) && ((label ?? node.id) == node.label)) && (((label == null) ? 0 : labelType) == node.labelType)) {
			(((output..write("  " ?? "")))..write(node.id ?? ""));
			AgentflowWriter.appendMetadata(output, metadata!);
			(output..writeCharCode(10));
			return;
		}
		String? bracketShape = (shape == null) ? node.shape : "square";
		if (((bracketShape != null) && ((shape == null) || (shape! == node.shape))) && ((label == null) || ((label! == node.label) && (labelType == node.labelType)))) {
			(((output..write("  " ?? "")))..write(node.id ?? ""));
			AgentflowWriter.appendBrackets(output, bracketShape!, (label == null) ? node.label : node.id, (label == null) ? node.labelType : 1);
			AgentflowWriter.appendMetadata(output, metadata!);
			(output..writeCharCode(10));
			return;
		}
		(((output..write("  " ?? "")))..write(node.id ?? ""));
		AgentflowWriter.appendMetadata(output, metadata!);
		((((output..writeCharCode(10))..write("  " ?? "")))..write(node.id ?? ""));
		AgentflowWriter.appendBrackets(output, node.shape ?? "square", node.label, node.labelType);
		(output..writeCharCode(10));
	}

	static (String?, String?, int) fromMetadata(MermaidValue metadata) {
		MermaidValue? shapeText = null;
		String? shape = ((((shapeText = metadata.getItem("shape")) != null) && (shapeText!.kind == 3)) && (shapeText!.string.length > 0)) ? AgentflowShapes.resolve(shapeText!.string) : null;
		String? label = null;
		int labelType = 2;
		MermaidValue? labelValue = null;
		if (((labelValue = metadata.getItem("label")) != null) && PreambleParser.isTruthy(labelValue!)) {
			label = PreambleParser.toJsString(labelValue!);
			MermaidValue? type = null;
			String t6570_s;
			labelType = (((type = metadata.getItem("labelType")) != null) && (type!.kind == 3)) ? (((t6570_s = type!.string) == "string") ? 1 : ((t6570_s == "text") ? 0 : 2)) : 2;
		}
		return (shape, label, labelType);
	}

	static Int32List flowParents(List<AgentflowFlow> flows) {
		Int32List parents = Int32List(flows.length);
		for (int child = flows.length - 1; child >= 0; child--) {
			parents[child] = -1;
			int owner = -1;
			for (int p = child + 1; (p < flows.length) && (owner < 0); p++) {
				if (flows[p].nodes.contains(flows[child].id)) {
					owner = p;
				}
			}
			if (owner < 0) {
				continue;
			}
			bool inside = true;
			for (int k = child + 1; (k < owner) && inside; k++) {
				int ancestor = parents[k];
				while ((ancestor >= 0) && (ancestor != owner)) {
					ancestor = parents[ancestor];
				}
				inside = ancestor == owner;
			}
			if (inside) {
				parents[child] = owner;
			}
		}
		return parents;
	}

	static void writeFlow(List<AgentflowFlow> flows, Int32List parents, int at, Int32List index, int depth, StringBuffer output) {
		AgentflowFlow flow = flows[at];
		String indent = "";
		for (int i = 0; i < depth; i++) {
			indent = "${indent}  ";
		}
		(((output..write(indent ?? "")))..write("flow" ?? ""));
		if (((flow.id != "subGraph${index[0]}") || (flow.title.length > 0)) || (flow.labelType != 2)) {
			((output..writeCharCode(32))..write(flow.id ?? ""));
			if ((flow.title.length > 0) || (flow.labelType != 0)) {
				AgentflowWriter.appendBrackets(output, "square", flow.title, flow.labelType);
			}
		}
		MermaidValue? metadata = null;
		if ((((metadata = flow.metadata) != null) && (metadata!.kind == 5)) && (metadata!.entries.length > 0)) {
			AgentflowWriter.appendMetadata(output, metadata!);
		}
		(output..writeCharCode(10));
		String? direction = null;
		if ((direction = flow.direction) != null) {
			(((((((((output..write(indent ?? "")))..write("  " ?? "")))..write("direction " ?? "")))..write(direction! ?? "")))..writeCharCode(10));
		}
		List<String> t6574_l = flow.nodes;
		int t6575_n = t6574_l.length;
		for (int t6576_i = 0; t6576_i < t6575_n; t6576_i++) {
			String member = t6574_l[t6576_i];
			{
				int child = -1;
				for (int i = 0; (i < at) && (child < 0); i++) {
					if ((parents[i] == at) && (flows[i].id == member)) {
						child = i;
					}
				}
				if (child >= 0) {
					AgentflowWriter.writeFlow(flows, parents, child, index, depth + 1, output);
				} else {
					(((((((output..write(indent ?? "")))..write("  " ?? "")))..write(member ?? "")))..writeCharCode(10));
				}
			}
		}
		(((output..write(indent ?? "")))..write("end\n" ?? ""));
		index[0]++;
	}

	static void writeEdge(AgentflowEdge edge, StringBuffer output) {
		(((((output..write("  " ?? "")))..write(edge.start ?? "")))..writeCharCode(32));
		if (edge.isUserDefinedId) {
			(((output..write(edge.id ?? "")))..writeCharCode(64));
		}
		int length = edge.length.clamp(1, 10);
		int t6577_s = edge.kind;
		if (t6577_s == 2) {
			(StringBuilderAppend.append((output..writeCharCode(45)), 46, length)..writeCharCode(45));
		} else if (t6577_s == 1) {
			(StringBuilderAppend.append(output, 45, length + 1)..writeCharCode(120));
		} else {
			(StringBuilderAppend.append(output, 45, length + 1)..writeCharCode(62));
		}
		if ((edge.label.length > 0) || (edge.labelType != 0)) {
			(output..writeCharCode(124));
			AgentflowWriter.appendLabel(output, edge.label, edge.labelType);
			(output..writeCharCode(124));
		}
		((((output..writeCharCode(32))..write(edge.end ?? "")))..writeCharCode(10));
	}

	static void writeStyling(AgentflowDocument document, StringBuffer output) {
		List<AgentflowNode> t6578_l = document.nodes;
		int t6579_n = t6578_l.length;
		for (int t6580_i = 0; t6580_i < t6579_n; t6580_i++) {
			AgentflowNode node = t6578_l[t6580_i];
			{
				if (node.styles.length > 0) {
					(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((((output..write("  " ?? "")))..write("style " ?? "")))..write(node.id ?? "")))..writeCharCode(32)), 44, node.styles)..writeCharCode(10));
				}
				bool clicked = (node.link != null) || (node.tooltip != null);
				bool skipped = false;
				List<String> t6581_l = node.classes;
				int t6582_n = t6581_l.length;
				for (int t6583_i = 0; t6583_i < t6582_n; t6583_i++) {
					String cls = t6581_l[t6583_i];
					{
						if ((clicked && (!skipped)) && (cls == "clickable")) {
							skipped = true;
							continue;
						}
						((((((((((output..write("  " ?? "")))..write("class " ?? "")))..write(node.id ?? "")))..writeCharCode(32))..write(cls ?? "")))..writeCharCode(10));
					}
				}
				String? link = null;
				if ((link = node.link) != null) {
					(((((((((((output..write("  " ?? "")))..write("click " ?? "")))..write(node.id ?? "")))..write(" href \"" ?? "")))..write(link! ?? "")))..writeCharCode(34));
					String? tooltip = null;
					if ((tooltip = node.tooltip) != null) {
						(((((output..write(" \"" ?? "")))..write(tooltip! ?? "")))..writeCharCode(34));
					}
					String? target = null;
					if ((target = node.linkTarget) != null) {
						((output..writeCharCode(32))..write(target! ?? ""));
					}
					(output..writeCharCode(10));
				} else {
					String? tooltip = null;
					if ((tooltip = node.tooltip) != null) {
						(((((((((((output..write("  " ?? "")))..write("click " ?? "")))..write(node.id ?? "")))..write(" stmTooltip \"" ?? "")))..write(tooltip! ?? "")))..write("\"\n" ?? ""));
					}
				}
			}
		}
		List<AgentflowFlow> t6588_l = document.flows;
		int t6589_n = t6588_l.length;
		for (int t6590_i = 0; t6590_i < t6589_n; t6590_i++) {
			AgentflowFlow flow = t6588_l[t6590_i];
			{
				List<String> t6591_l = flow.classes;
				int t6592_n = t6591_l.length;
				for (int t6593_i = 0; t6593_i < t6592_n; t6593_i++) {
					String cls = t6591_l[t6593_i];
					{
						((((((((((output..write("  " ?? "")))..write("class " ?? "")))..write(flow.id ?? "")))..writeCharCode(32))..write(cls ?? "")))..writeCharCode(10));
					}
				}
			}
		}
		for (int i = 0; i < document.edges.length; i++) {
			AgentflowEdge edge = document.edges[i];
			List<String> t6594_l = edge.classes;
			int t6595_n = t6594_l.length;
			for (int t6596_i = 0; t6596_i < t6595_n; t6596_i++) {
				String cls = t6594_l[t6596_i];
				{
					((((((((((output..write("  " ?? "")))..write("class " ?? "")))..write(edge.id ?? "")))..writeCharCode(32))..write(cls ?? "")))..writeCharCode(10));
				}
			}
			MermaidValue? curve = null;
			String? dataCurve = (((curve = (edge.metadata == null) ? null : edge.metadata!.getItem("curve")) != null) && (!(curve!.kind == 0))) ? PreambleParser.toJsString(curve!) : null;
			String? interpolate = null;
			if (((interpolate = edge.interpolate) != null) && (interpolate! != dataCurve)) {
				(((((((((((output..write("  " ?? "")))..write("linkStyle " ?? "")))..write(i.toString() ?? "")))..write(" interpolate " ?? "")))..write(interpolate! ?? "")))..writeCharCode(10));
			}
			List<String>? styles = null;
			if (((styles = edge.styles) != null) && (styles!.length > 0)) {
				(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((((output..write("  " ?? "")))..write("linkStyle " ?? "")))..write(i.toString() ?? "")))..writeCharCode(32)), 44, styles!)..writeCharCode(10));
			}
		}
		String? defaultInterpolate = null;
		if ((defaultInterpolate = document.defaultInterpolate) != null) {
			(((((((output..write("  " ?? "")))..write("linkStyle default interpolate " ?? "")))..write(defaultInterpolate! ?? "")))..writeCharCode(10));
		}
		List<String>? defaultStyles = null;
		if (((defaultStyles = document.defaultEdgeStyles) != null) && (defaultStyles!.length > 0)) {
			(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((output..write("  " ?? "")))..write("linkStyle default " ?? "")), 44, defaultStyles!)..writeCharCode(10));
		}
	}

	static void appendMetadata(StringBuffer output, MermaidValue metadata) {
		if (AgentflowWriter.anyEntryHoldsMapping(metadata)) {
			(output..write("@{\n" ?? ""));
			AgentflowWriter.appendBlockMapping(output, metadata, 4, true);
			(((output..write("  " ?? "")))..writeCharCode(125));
			return;
		}
		(output..write("@{ " ?? ""));
		bool first = true;
		for (final MapEntry(key: key, value: value) in metadata.entries.entries) {
			{
				(output..write((first ? "" : ", ") ?? ""));
				first = false;
				FlowchartWriter.appendYamlValue(output, MermaidValue.fromString(key));
				(output..write(": " ?? ""));
				FlowchartWriter.appendYamlValue(output, value);
			}
		}
		(output..write(" }" ?? ""));
	}

	static bool holdsMapping(MermaidValue value) {
		int t6606_s;
		return ((t6606_s = value.kind) == 5) ? true : ((t6606_s == 4) ? AgentflowWriter.anyHoldsMapping(value.items) : false);
	}

	static bool anyEntryHoldsMapping(MermaidValue mapping) {
		for (final MapEntry(value: value) in mapping.entries.entries) {
			{
				if (AgentflowWriter.holdsMapping(value)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool anyHoldsMapping(List<MermaidValue> values) {
		List<MermaidValue> t6608_l = values;
		int t6609_n = t6608_l.length;
		for (int t6610_i = 0; t6610_i < t6609_n; t6610_i++) {
			MermaidValue value = t6608_l[t6610_i];
			{
				if (AgentflowWriter.holdsMapping(value)) {
					return true;
				}
			}
		}
		return false;
	}

	static void appendBlockMapping(StringBuffer output, MermaidValue mapping, int indent, bool firstIndented) {
		bool first = true;
		for (final MapEntry(key: key, value: value) in mapping.entries.entries) {
			{
				if ((!first) || firstIndented) {
					StringBuilderAppend.append(output, 32, indent);
				}
				first = false;
				FlowchartWriter.appendYamlValue(output, MermaidValue.fromString(key));
				(output..writeCharCode(58));
				AgentflowWriter.appendBlockValue(output, value, indent);
			}
		}
	}

	static void appendBlockValue(StringBuffer output, MermaidValue value, int indent) {
		if (((value != null) && (value.kind == 5)) && (value.entries.length > 0)) {
			(output..writeCharCode(10));
			AgentflowWriter.appendBlockMapping(output, value, indent + 2, true);
		} else if ((((value != null) && (value.kind == 4)) && (value.items.length > 0)) && AgentflowWriter.holdsMapping(value)) {
			(output..writeCharCode(10));
			List<MermaidValue> t6614_l = value.items;
			int t6615_n = t6614_l.length;
			for (int t6616_i = 0; t6616_i < t6615_n; t6616_i++) {
				MermaidValue item = t6614_l[t6616_i];
				{
					(StringBuilderAppend.append(output, 32, indent + 2)..writeCharCode(45));
					if (((item != null) && (item.kind == 5)) && (item.entries.length > 0)) {
						(output..writeCharCode(32));
						AgentflowWriter.appendBlockMapping(output, item, indent + 4, false);
					} else {
						AgentflowWriter.appendBlockValue(output, item, indent + 2);
					}
				}
			}
		} else {
			(output..writeCharCode(32));
			FlowchartWriter.appendYamlValue(output, value);
			(output..writeCharCode(10));
		}
	}

	static void appendBrackets(StringBuffer output, String shape, String label, int type) {
		(String, String) t6618_t = (shape == "round") ? ("(", ")") : ((shape == "circle") ? ("((", "))") : ((shape == "doublecircle") ? ("(((", ")))") : ((shape == "ellipse") ? ("(-", "-)") : ((shape == "stadium") ? ("([", "])") : ((shape == "subroutine") ? ("[[", "]]") : ((shape == "cylinder") ? ("[(", ")]") : ((shape == "diamond") ? ("{", "}") : ((shape == "hexagon") ? ("{{", "}}") : ((shape == "odd") ? (">", "]") : ((shape == "trapezoid") ? ("[/", "\\]") : ((shape == "inv_trapezoid") ? ("[\\", "/]") : ((shape == "lean_right") ? ("[/", "/]") : ((shape == "lean_left") ? ("[\\", "\\]") : ("[", "]"))))))))))))));
		String? open = t6618_t.$1;
		String? close = t6618_t.$2;
		(output..write(open! ?? ""));
		AgentflowWriter.appendLabel(output, label, type);
		(output..write(close! ?? ""));
	}

	static void appendLabel(StringBuffer output, String label, int type) {
		if ((type == 0) && AgentflowWriter.isPlainText(label)) {
			(output..write(label ?? ""));
		} else if (type == 2) {
			(((((output..write("\"`" ?? "")))..write(((label.length == 0) ? " " : label) ?? "")))..write("`\"" ?? ""));
		} else {
			((((output..writeCharCode(34))..write(((label.length == 0) ? " " : label) ?? "")))..writeCharCode(34));
		}
	}

	static bool isPlainText(String label) {
		int t6619_p = 0;
		return ((((((label.length > 0) && (((!((t6619_p = label.codeUnitAt(0)) == 47)) && (!(t6619_p == 92))) && (!(t6619_p == 45)))) && (!PreambleParser.isSpace(label.codeUnitAt(0)))) && (!PreambleParser.isSpace(label.codeUnitAt(label.length - 1)))) && (CharSpan.indexOfAnyCharSpanCharSpan(chars(label), 0, label.length, chars("[](){}|\"@"), 0, 9) < 0)) && (!label.contains("%%"))) && (label.codeUnitAt(label.length - 1) != 37);
	}
}
