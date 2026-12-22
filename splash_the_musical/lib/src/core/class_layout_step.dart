// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassLayoutStep {

	static ClassLayout run(ClassDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		StateDiagramConfig state = config.state;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, ClassData, List<FlowNode>, List<FlowEdge>) t7982_t = ClassLayoutStep.data(document, context);
		FlowchartMeasure? measure = t7982_t.$1;
		ClassData? data = t7982_t.$2;
		List<FlowNode>? nodes = t7982_t.$3;
		List<FlowEdge>? edges = t7982_t.$4;
		FlowchartDagre dagre = FlowchartDagre(measure!, "classDiagram", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = GraphDrawing.draw(measure!, dagre, nodes!, edges!, data!.direction, ClassLayoutStep.spacing(state.nodeSpacing), ClassLayoutStep.spacing(state.rankSpacing), context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(state.titleTopMargin ?? 25.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "classDiagramTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure!.font.family, measure!.font.size, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - (metrics.ascent + 0.5).floorToDouble(), title!.x + (metrics.width / 2.0), y + (metrics.descent + 0.5).floorToDouble()));
		}
		double width = bounds.width + 16.0;
		double height = bounds.height + 16.0;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - 8.0, bounds.minY - 8.0, width, height);
		FlowchartStyle style = FlowchartStyle("classDiagram", measure!.look, ClassLayoutStep.theme(config, "mainBkg"), ClassLayoutStep.theme(config, "nodeBorder"), ClassLayoutStep.theme(config, "clusterBkg"), ClassLayoutStep.theme(config, "clusterBorder"), ClassLayoutStep.theme(config, "lineColor"), ClassLayoutStep.theme(config, "classText") ?? ClassLayoutStep.theme(config, "textColor"), measure!.font.size);
		style.theme = config.theme;
		style.markers = 1;
		style.gradient = FlowchartStyles.lookGradient(config);
		style.edgeLabelBackground = EdgeLabelBackground.of(ClassLayoutStep.theme(config, "mainBkg"), ClassLayoutStep.theme(config, "mainBkg"), measure!.edgeHtmlLabels, 1);
		return ClassLayout(width, (!(state.useMaxWidth ?? true)) ? height : null, viewBox, root, title, style, dagre.inputs, ClassStyles.classes(data!));
	}

	static ElkGraph elkInput(ClassDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, ClassData, List<FlowNode>, List<FlowEdge>) t7983_t = ClassLayoutStep.data(document, context);
		FlowchartMeasure? measure = t7983_t.$1;
		ClassData? data = t7983_t.$2;
		List<FlowNode>? nodes = t7983_t.$3;
		List<FlowEdge>? edges = t7983_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, data!.direction, context.config, null);
	}

	static (FlowchartMeasure, ClassData, List<FlowNode>, List<FlowEdge>) data(ClassDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "classDiagram", context.textMeasurer, null, (config.flowchart.wrappingWidth, null), context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		ClassData data = ClassData.from(document, context);
		(List<FlowNode>, List<FlowEdge>) t7984_t = ClassLayoutStep.get(data, config, measure.look);
		List<FlowNode>? nodes = t7984_t.$1;
		List<FlowEdge>? edges = t7984_t.$2;
		return (measure, data, nodes!, edges!);
	}

	static (List<FlowNode>, List<FlowEdge>) get(ClassData data, MermaidConfig config, String look) {
		bool hierarchical = config.class_.hierarchicalNamespaces ?? true;
		String? parentOf(String? parent) => hierarchical ? parent : ClassLayoutStep.explicitAncestor(data, parent);
		double? padding = config.class_.padding;
		List<FlowNode> nodes = <FlowNode>[];
		List<FlowEdge> edges = <FlowEdge>[];
		for (final ClassDataNamespace space in data.namespaces.values) {
			{
				if ((!hierarchical) && (!space.explicit_)) {
					continue;
				}
				FlowNode t7985_new = FlowNode();
				t7985_new.id = space.id;
				t7985_new.label = hierarchical ? space.label : space.id;
				t7985_new.labelType = 1;
				t7985_new.isGroup = true;
				t7985_new.isSubgraph = true;
				t7985_new.padding = padding ?? 16.0;
				t7985_new.shape = "rect";
				t7985_new.domId = space.id;
				t7985_new.parentId = hierarchical ? space.parent : null;
				nodes.add(t7985_new);
			}
		}
		MermaidValue? gradient = null;
		bool useGradient = ((gradient = ClassLayoutStep.themeValue(config, "useGradient")) != null) && PreambleParser.isTruthy(gradient!);
		int colorIndex = 0;
		int counter = 0;
		for (final ClassDataNode node in data.classes.values) {
			{
				FlowNode t7987_new = FlowNode();
				t7987_new.id = node.id;
				t7987_new.label = node.text;
				t7987_new.shape = "classBox";
				t7987_new.domId = "classId-${node.id}-${counter++}";
				t7987_new.classes = node.cssClasses;
				t7987_new.cssStyles = node.styles;
				t7987_new.parentId = parentOf(node.parent);
				t7987_new.colorIndex = colorIndex++;
				t7987_new.link = node.link;
				t7987_new.classBox = ClassBoxContent((node.annotations.length > 0) ? node.annotations[0] : null, node.text, ClassLayoutStep.lines(node.attributes).cast<ClassBoxLine>(), ClassLayoutStep.lines(node.methods).cast<ClassBoxLine>(), padding ?? 12.0, config.class_.hideEmptyMembersBox ?? false, useGradient);
				nodes.add(t7987_new);
			}
		}
		List<ClassDataNote> t7988_l = data.notes;
		int t7989_n = t7988_l.length;
		for (int t7990_i = 0; t7990_i < t7989_n; t7990_i++) {
			ClassDataNote note = t7988_l[t7990_i];
			{
				FlowNode t7991_new = FlowNode();
				t7991_new.id = note.id;
				t7991_new.label = FlowchartLabels.sanitizedString(note.text);
				t7991_new.labelType = 2;
				t7991_new.shape = "note";
				t7991_new.padding = padding ?? 6.0;
				t7991_new.domId = note.id;
				t7991_new.classes = "undefined";
				t7991_new.cssStyles = <String>["text-align: left", "white-space: nowrap", "fill: ${ClassLayoutStep.themeText(config, "noteBkgColor")}", "stroke: ${ClassLayoutStep.themeText(config, "noteBorderColor")}"];
				t7991_new.parentId = parentOf(note.parent);
				nodes.add(t7991_new);
				List<ClassDataNode?> target = List<ClassDataNode?>.filled(1, null);
				String? className = null;
				if (((className = note.class_) != null) && (dictionaryTryGetValue<String, ClassDataNode>(data.classes, className!, target, null))) {
					FlowEdge t7993_new = FlowEdge();
					t7993_new.id = "edgeNote${note.index.toString()}";
					t7993_new.index = edges.length;
					t7993_new.start = note.id;
					t7993_new.end = target[0]!.id;
					t7993_new.arrowTypeStart = "none";
					t7993_new.arrowTypeEnd = "none";
					t7993_new.curve = config.flowchart.curve;
					t7993_new.classes = "relation";
					t7993_new.styles = <String>["fill: none"];
					t7993_new.pattern = "dotted";
					t7993_new.labelPos = "r";
					edges.add(t7993_new);
				}
			}
		}
		List<ClassDataInterface> t7994_l = data.interfaces;
		int t7995_n = t7994_l.length;
		for (int t7996_i = 0; t7996_i < t7995_n; t7996_i++) {
			ClassDataInterface face = t7994_l[t7996_i];
			{
				FlowNode t7997_new = FlowNode();
				t7997_new.id = face.id;
				t7997_new.label = face.label;
				t7997_new.labelType = 2;
				t7997_new.shape = "rect";
				t7997_new.domId = face.id;
				t7997_new.classes = "undefined";
				t7997_new.cssStyles = <String>["opacity: 0;"];
				nodes.add(t7997_new);
			}
		}
		int count = 0;
		List<ClassDataRelation> t7998_l = data.relations;
		int t7999_n = t7998_l.length;
		for (int t8000_i = 0; t8000_i < t7999_n; t8000_i++) {
			ClassDataRelation relation = t7998_l[t8000_i];
			{
				count++;
				FlowEdge t8001_new = FlowEdge();
				t8001_new.id = ClassLayoutStep.relationId(relation, count);
				t8001_new.index = edges.length;
				t8001_new.start = relation.id1;
				t8001_new.end = relation.id2;
				t8001_new.label = relation.title ?? "";
				t8001_new.labelType = 2;
				t8001_new.arrowTypeStart = ClassLayoutStep.marker(relation.type1);
				t8001_new.arrowTypeEnd = ClassLayoutStep.marker(relation.type2);
				t8001_new.curve = config.flowchart.curve;
				t8001_new.classes = "relation";
				t8001_new.pattern = (relation.line == 1) ? "dashed" : "solid";
				t8001_new.startLabelRight = (relation.title1 == "none") ? "" : relation.title1;
				t8001_new.endLabelLeft = (relation.title2 == "none") ? "" : relation.title2;
				edges.add(t8001_new);
			}
		}
		return (nodes, edges);
	}

	static String relationId(ClassDataRelation relation, int count) {
		return "id_${relation.id1}_${relation.id2}_${count.toString()}";
	}

	static List<ClassBoxLine?> lines(List<ClassMemberText> members) {
		List<ClassBoxLine?> lines = List<ClassBoxLine?>.filled(members.length, null);
		for (int i = 0; i < lines.length; i++) {
			lines[i] = ClassBoxLine.ofStringBoolBool(members[i].text, members[i].classifier == "*", members[i].classifier == "\$");
		}
		return lines;
	}

	static String marker(int end) {
		return (end == 1) ? "aggregation" : ((end == 2) ? "extension" : ((end == 3) ? "composition" : ((end == 4) ? "dependency" : ((end == 5) ? "lollipop" : "none"))));
	}

	static String? explicitAncestor(ClassData data, String? id) {
		for (String? current = id; current != null; ) {
			List<ClassDataNamespace?> space = List<ClassDataNamespace?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, ClassDataNamespace>(data.namespaces, current!, space, null))) {
				return null;
			}
			if (space[0]!.explicit_) {
				return current!;
			}
			current = space[0]!.parent;
		}
		return null;
	}

	static double spacing(double? value) {
		return (((value != null) && (value! != 0.0)) && (!value!.isNaN)) ? value! : 50.0;
	}

	static MermaidValue? themeValue(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? value[0]! : null;
	}

	static String themeText(MermaidConfig config, String name) {
		MermaidValue? value = null;
		return ((value = ClassLayoutStep.themeValue(config, name)) != null) ? PreambleParser.toJsString(value!) : "undefined";
	}

	static String? theme(MermaidConfig config, String name) {
		MermaidValue? value = null;
		return ((((value = ClassLayoutStep.themeValue(config, name)) != null) && (value!.kind == 3)) && SvgValues.isAllowedPaint(chars(value!.string), 0, value!.string.length)) ? value!.string : null;
	}
}
