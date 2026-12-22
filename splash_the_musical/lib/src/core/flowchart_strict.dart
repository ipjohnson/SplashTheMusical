// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartStrict {

	static FlowchartDocument strip(FlowchartDocument document, StrictStyler styler) {
		FlowchartDocument t11288_new = FlowchartDocument.ofString(document.diagramType);
		t11288_new.keyword = document.keyword;
		t11288_new.direction = document.direction;
		FlowchartDocument copy = document.copyPreambleTo<FlowchartDocument>(t11288_new);
		List<FlowchartClass> t11289_l = document.classes;
		int t11290_n = t11289_l.length;
		for (int t11291_i = 0; t11291_i < t11290_n; t11291_i++) {
			FlowchartClass definition = t11289_l[t11291_i];
			{
				styler.drop("classDef ${definition.id}");
			}
		}
		if ((document.defaultEdgeStyles != null) || (document.defaultInterpolate != null)) {
			styler.drop("linkStyle default");
		}
		List<FlowchartNode> t11292_l = document.nodes;
		int t11293_n = t11292_l.length;
		for (int t11294_i = 0; t11294_i < t11293_n; t11294_i++) {
			FlowchartNode node = t11292_l[t11294_i];
			{
				copy.nodes.add(FlowchartStrict.node(node, styler));
			}
		}
		for (int i = 0; i < document.edges.length; i++) {
			copy.edges.add(FlowchartStrict.edge(document.edges[i], i, styler));
		}
		List<FlowchartSubgraph> t11295_l = document.subgraphs;
		int t11296_n = t11295_l.length;
		for (int t11297_i = 0; t11297_i < t11296_n; t11297_i++) {
			FlowchartSubgraph subgraph = t11295_l[t11297_i];
			{
				List<String> classes = styler.classes(subgraph.classes, subgraph.id)!;
				FlowchartSubgraph styled = subgraph;
				if (!(identical(classes, subgraph.classes))) {
					FlowchartSubgraph t11298_new = FlowchartSubgraph(subgraph.id, subgraph.title);
					t11298_new.labelType = subgraph.labelType;
					t11298_new.nodes = subgraph.nodes;
					t11298_new.direction = subgraph.direction;
					t11298_new.classes = classes;
					t11298_new.metadata = subgraph.metadata;
					styled = t11298_new;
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
			List<String> t11299_l = node.classes;
			int t11300_n = t11299_l.length;
			for (int t11301_i = 0; t11301_i < t11300_n; t11301_i++) {
				String className = t11299_l[t11301_i];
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
		FlowchartNode t11302_new = FlowchartNode(node.id);
		t11302_new.label = node.label;
		t11302_new.labelType = node.labelType;
		t11302_new.shape = node.shape;
		t11302_new.classes = classes;
		t11302_new.property = node.property;
		t11302_new.link = node.link;
		t11302_new.linkTarget = node.linkTarget;
		t11302_new.callback = node.callback;
		t11302_new.callbackArguments = node.callbackArguments;
		t11302_new.tooltip = node.tooltip;
		t11302_new.icon = node.icon;
		t11302_new.form = node.form;
		t11302_new.labelPosition = node.labelPosition;
		t11302_new.image = node.image;
		t11302_new.constraint = node.constraint;
		t11302_new.assetWidth = node.assetWidth;
		t11302_new.assetHeight = node.assetHeight;
		return t11302_new;
	}

	static FlowchartEdge edge(FlowchartEdge edge, int index, StrictStyler styler) {
		if ((edge.styles != null) || (edge.curveSource == 2)) {
			styler.drop("linkStyle ${index.toString()}");
		}
		int t11303_p;
		bool linkStyleCurve = ((t11303_p = edge.curveSource) == 2) || (t11303_p == 3);
		List<String> classes = styler.classes(edge.classes, edge.id)!;
		if (((edge.styles == null) && (!linkStyleCurve)) && (identical(classes, edge.classes))) {
			return edge;
		}
		FlowchartEdge t11304_new = FlowchartEdge(edge.start, edge.end, edge.id);
		t11304_new.isUserDefinedId = edge.isUserDefinedId;
		t11304_new.type = edge.type;
		t11304_new.stroke = edge.stroke;
		t11304_new.length = edge.length;
		t11304_new.label = edge.label;
		t11304_new.labelType = edge.labelType;
		t11304_new.interpolate = linkStyleCurve ? edge.dataCurve : edge.interpolate;
		t11304_new.curveSource = linkStyleCurve ? ((edge.dataCurve == null) ? 0 : 1) : edge.curveSource;
		t11304_new.dataCurve = edge.dataCurve;
		t11304_new.classes = classes;
		t11304_new.animate = edge.animate;
		t11304_new.animation = edge.animation;
		t11304_new.step = edge.step;
		return t11304_new;
	}
}
