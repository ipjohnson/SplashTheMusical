// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartStrict {

	static FlowchartDocument strip(FlowchartDocument document, StrictStyler styler) {
		FlowchartDocument stripped = FlowchartDocument.ofType(document.diagramType);
		stripped.keyword = document.keyword;
		stripped.direction = document.direction;
		FlowchartDocument copy = document.copyPreambleTo<FlowchartDocument>(stripped);
		List<FlowchartClass> t11161_l = document.classes;
		int t11162_n = t11161_l.length;
		for (int t11163_i = 0; t11163_i < t11162_n; t11163_i++) {
			FlowchartClass definition = t11161_l[t11163_i];
			{
				styler.drop("classDef ${definition.id}");
			}
		}
		if ((document.defaultEdgeStyles != null) || (document.defaultInterpolate != null)) {
			styler.drop("linkStyle default");
		}
		List<FlowchartNode> t11164_l = document.nodes;
		int t11165_n = t11164_l.length;
		for (int t11166_i = 0; t11166_i < t11165_n; t11166_i++) {
			FlowchartNode node = t11164_l[t11166_i];
			{
				copy.nodes.add(FlowchartStrict.node(node, styler));
			}
		}
		for (int i = 0; i < document.edges.length; i++) {
			copy.edges.add(FlowchartStrict.edge(document.edges[i], i, styler));
		}
		List<FlowchartSubgraph> t11167_l = document.subgraphs;
		int t11168_n = t11167_l.length;
		for (int t11169_i = 0; t11169_i < t11168_n; t11169_i++) {
			FlowchartSubgraph subgraph = t11167_l[t11169_i];
			{
				List<String> classes = styler.classes(subgraph.classes, subgraph.id)!;
				FlowchartSubgraph styled = subgraph;
				if (!(identical(classes, subgraph.classes))) {
					FlowchartSubgraph t11170_new = FlowchartSubgraph(subgraph.id, subgraph.title);
					t11170_new.labelType = subgraph.labelType;
					t11170_new.nodes = subgraph.nodes;
					t11170_new.direction = subgraph.direction;
					t11170_new.classes = classes;
					t11170_new.metadata = subgraph.metadata;
					styled = t11170_new;
				}
				copy.subgraphs.add(styled);
			}
		}
		return copy;
	}

	static FlowchartNode node(FlowchartNode node, StrictStyler styler) {
		if (node.styles.length > 0) {
			styler.drop("style on ${node.id}");
		}
		bool clicks = (node.link != null) || (node.callback != null);
		List<String> classes = node.classes;
		if (!classes.every((String c) => styler.allows(c) || (clicks && (c == "clickable")))) {
			classes = <String>[];
			List<String> t11171_l = node.classes;
			int t11172_n = t11171_l.length;
			for (int t11173_i = 0; t11173_i < t11172_n; t11173_i++) {
				String className = t11171_l[t11173_i];
				{
					if (styler.allows(className) || (clicks && (className == "clickable"))) {
						classes.add(className);
					} else {
						styler.drop("class ${className} on ${node.id}");
					}
				}
			}
		}
		if ((node.styles.length == 0) && (identical(classes, node.classes))) {
			return node;
		}
		FlowchartNode t11174_new = FlowchartNode(node.id);
		t11174_new.label = node.label;
		t11174_new.labelType = node.labelType;
		t11174_new.shape = node.shape;
		t11174_new.classes = classes;
		t11174_new.property = node.property;
		t11174_new.link = node.link;
		t11174_new.linkTarget = node.linkTarget;
		t11174_new.callback = node.callback;
		t11174_new.callbackArguments = node.callbackArguments;
		t11174_new.tooltip = node.tooltip;
		t11174_new.icon = node.icon;
		t11174_new.form = node.form;
		t11174_new.labelPosition = node.labelPosition;
		t11174_new.image = node.image;
		t11174_new.constraint = node.constraint;
		t11174_new.assetWidth = node.assetWidth;
		t11174_new.assetHeight = node.assetHeight;
		return t11174_new;
	}

	static FlowchartEdge edge(FlowchartEdge edge, int index, StrictStyler styler) {
		if ((edge.styles != null) || (edge.curveSource == 2)) {
			styler.drop("linkStyle ${index.toString()}");
		}
		int t11175_p;
		bool linkStyleCurve = ((t11175_p = edge.curveSource) == 2) || (t11175_p == 3);
		List<String> classes = styler.classes(edge.classes, edge.id)!;
		if (((edge.styles == null) && (!linkStyleCurve)) && (identical(classes, edge.classes))) {
			return edge;
		}
		FlowchartEdge t11176_new = FlowchartEdge(edge.start, edge.end, edge.id);
		t11176_new.isUserDefinedId = edge.isUserDefinedId;
		t11176_new.type = edge.type;
		t11176_new.stroke = edge.stroke;
		t11176_new.length = edge.length;
		t11176_new.label = edge.label;
		t11176_new.labelType = edge.labelType;
		t11176_new.interpolate = linkStyleCurve ? edge.dataCurve : edge.interpolate;
		t11176_new.curveSource = linkStyleCurve ? ((edge.dataCurve == null) ? 0 : 1) : edge.curveSource;
		t11176_new.dataCurve = edge.dataCurve;
		t11176_new.classes = classes;
		t11176_new.animate = edge.animate;
		t11176_new.animation = edge.animation;
		t11176_new.step = edge.step;
		return t11176_new;
	}
}
