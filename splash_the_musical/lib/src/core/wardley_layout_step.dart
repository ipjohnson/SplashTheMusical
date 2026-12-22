// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class WardleyLayoutStep {
	static final List<String?> DefaultStages = WardleyLayoutStep.buildDefaultStages();

	static List<String?> buildDefaultStages() {
		return <String?>["Genesis", "Custom Built", "Product", "Commodity"];
	}

	static WardleyLayout run(WardleyDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		WardleyDiagramConfig c = config.wardleyBeta;
		double padding = c.padding ?? 48.0;
		double nodeRadius = c.nodeRadius ?? 6.0;
		double nodeLabelOffset = c.nodeLabelOffset ?? 8.0;
		double axisFontSize = c.axisFontSize ?? 12.0;
		double labelFontSize = c.labelFontSize ?? 10.0;
		WardleyLayoutStepTheme theme = WardleyLayoutStepTheme(config.themeVariables);
		double squareSize = nodeRadius * 1.6;
		WardleyData data = WardleyData.build(document);
		String? title = (!((document.diagramTitle ?? "").isEmpty)) ? document.diagramTitle! : document.title;
		double width = (data.size == null) ? (c.width ?? 900.0) : data.size!.width;
		double height = (data.size == null) ? (c.height ?? 600.0) : data.size!.height;
		WardleyGroup root = WardleyGroup("wardley-map", null);
		root.children.add(WardleyRect("wardley-background", null, null, width, height, theme.backgroundColor));
		double chartWidth = width - (padding * 2.0);
		double projectX(double value) => padding + ((value / 100.0) * chartWidth);
		double chartHeight = height - (padding * 2.0);
		double projectY(double value) => (height - padding) - ((value / 100.0) * chartHeight);
		if (!((title ?? "").isEmpty)) {
			Uint16List t17447_a = chars(FlowchartLabels.sanitizedString(title!));
			WardleyText t17448_new = WardleyText("wardley-title", width / 2.0, padding / 2.0, EntityCodes.decodeCharSpan(t17447_a, 0, t17447_a.length), theme.axisTextColor, axisFontSize * 1.05);
			t17448_new.fontWeight = "bold";
			t17448_new.anchor = "middle";
			t17448_new.baseline = "middle";
			root.children.add(t17448_new);
		}
		WardleyGroup axes = WardleyGroup("wardley-axes", null);
		root.children.add(axes);
		axes.children.add(WardleyLine(null, padding, height - padding, width - padding, height - padding, theme.axisColor, 1.0));
		axes.children.add(WardleyLine(null, padding, padding, padding, height - padding, theme.axisColor, 1.0));
		WardleyText t17449_new = WardleyText("wardley-axis-label wardley-axis-label-x", padding + (chartWidth / 2.0), height - (padding / 4.0), "Evolution", theme.axisTextColor, axisFontSize);
		t17449_new.fontWeight = "bold";
		t17449_new.anchor = "middle";
		axes.children.add(t17449_new);
		WardleyText t17450_new = WardleyText("wardley-axis-label wardley-axis-label-y", padding / 3.0, padding + (chartHeight / 2.0), "Visibility", theme.axisTextColor, axisFontSize);
		t17450_new.fontWeight = "bold";
		t17450_new.anchor = "middle";
		t17450_new.rotation = (-90.0, padding / 3.0, padding + (chartHeight / 2.0));
		axes.children.add(t17450_new);
		WardleyLayoutStep.addStages(root, data, theme, padding, chartWidth, height, axisFontSize);
		if (c.showGrid ?? false) {
			WardleyGroup grid = WardleyGroup("wardley-grid", null);
			root.children.add(grid);
			for (int i = 1; i < 4; i++) {
				double ratio = (i.toDouble()) / 4.0;
				double x = padding + (chartWidth * ratio);
				WardleyLine t17451_new = WardleyLine(null, x, padding, x, height - padding, theme.gridColor, 0.0);
				t17451_new.dashArray = "2 6";
				grid.children.add(t17451_new);
				double y = (height - padding) - (chartHeight * ratio);
				WardleyLine t17452_new = WardleyLine(null, padding, y, width - padding, y, theme.gridColor, 0.0);
				t17452_new.dashArray = "2 6";
				grid.children.add(t17452_new);
			}
		}
		Map<String, WardleyDataNode> nodes = <String, WardleyDataNode>{};
		Map<String, WardleyLayoutStepPosition> positions = <String, WardleyLayoutStepPosition>{};
		List<WardleyDataNode> t17453_l = data.nodes;
		int t17454_n = t17453_l.length;
		for (int t17455_i = 0; t17455_i < t17454_n; t17455_i++) {
			WardleyDataNode node = t17453_l[t17455_i];
			{
				nodes[node.id] = node;
				positions[node.id] = WardleyLayoutStepPosition(projectX(node.x), projectY(node.y));
			}
		}
		if (data.pipelines.length > 0) {
			WardleyLayoutStep.addPipelines(root, data, nodes, positions, theme, nodeRadius, squareSize, context);
		}
		WardleyLayoutStep.addLinks(root, data, nodes, positions, theme, nodeRadius, squareSize, labelFontSize, context);
		WardleyGroup trends = WardleyGroup("wardley-trends", null);
		root.children.add(trends);
		List<WardleyDataTrend> t17456_l = data.trends;
		int t17457_n = t17456_l.length;
		for (int t17458_i = 0; t17458_i < t17457_n; t17458_i++) {
			WardleyDataTrend trend = t17456_l[t17458_i];
			{
				List<WardleyLayoutStepPosition?> origin = List<WardleyLayoutStepPosition?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, WardleyLayoutStepPosition>(positions, trend.nodeId, origin, null))) {
					continue;
				}
				double targetX = projectX(trend.targetX);
				double targetY = projectY(trend.targetY);
				double dx = targetX - origin[0]!.x;
				double dy = targetY - origin[0]!.y;
				double distance = math.sqrt((dx * dx) + (dy * dy));
				double shortenBy = nodeRadius + 2.0;
				double x2 = (distance > shortenBy) ? (targetX - ((dx / distance) * shortenBy)) : targetX;
				double y2 = (distance > shortenBy) ? (targetY - ((dy / distance) * shortenBy)) : targetY;
				WardleyLine t17459_new = WardleyLine("wardley-trend", origin[0]!.x, origin[0]!.y, x2, y2, theme.evolutionStroke, 1.0);
				t17459_new.owner = WardleyAnimation.evolveId(trend.nodeId);
				t17459_new.dashArray = "4 4";
				t17459_new.markerEnd = 1;
				trends.children.add(t17459_new);
			}
		}
		WardleyGroup nodesGroup = WardleyGroup("wardley-nodes", null);
		root.children.add(nodesGroup);
		List<WardleyDataNode> t17460_l = data.nodes;
		int t17461_n = t17460_l.length;
		for (int t17462_i = 0; t17462_i < t17461_n; t17462_i++) {
			WardleyDataNode node = t17460_l[t17462_i];
			{
				context.checkpoint.check(0, 0);
				WardleyGroup group = WardleyLayoutStep.node(node, dictionaryGet<String, WardleyLayoutStepPosition>(positions, node.id), theme, nodeRadius, nodeLabelOffset, labelFontSize, squareSize);
				(ShapeBounds, ShapeBounds) t17463_t = WardleyLayoutStep.boxes(group, context.textMeasurer, WardleyLayoutStep.fontFamily(config));
				ShapeBounds extent = t17463_t.$1;
				ShapeBounds mark = t17463_t.$2;
				group.extent = extent;
				group.mark = mark;
				nodesGroup.children.add(group);
			}
		}
		if (data.annotations.length > 0) {
			WardleyLayoutStep.addAnnotations(root, data, theme, padding, width, height, (double t17464_v) => projectX(t17464_v), (double t17465_v) => projectY(t17465_v), context);
		}
		if (data.notes.length > 0) {
			WardleyGroup notes = WardleyGroup("wardley-notes", null);
			root.children.add(notes);
			List<WardleyDataMark> t17466_l = data.notes;
			int t17467_n = t17466_l.length;
			for (int t17468_i = 0; t17468_i < t17467_n; t17468_i++) {
				WardleyDataMark note = t17466_l[t17468_i];
				{
					WardleyText t17469_new = WardleyText(null, projectX(note.x), projectY(note.y), EntityCodes.decodeCharSpan(chars(note.text), 0, note.text.length), theme.axisTextColor, 11.0);
					t17469_new.anchor = "start";
					t17469_new.fontWeight = "bold";
					notes.children.add(t17469_new);
				}
			}
		}
		WardleyLayoutStep.addForces(root, "wardley-accelerators", data.accelerators, theme, (double t17470_v) => projectX(t17470_v), (double t17471_v) => projectY(t17471_v), false);
		WardleyLayoutStep.addForces(root, "wardley-deaccelerators", data.deaccelerators, theme, (double t17472_v) => projectX(t17472_v), (double t17473_v) => projectY(t17473_v), true);
		return WardleyLayout(width, height, c.useMaxWidth ?? true, root, theme.evolutionStroke, theme.linkStroke);
	}

	static void addStages(WardleyGroup root, WardleyData data, WardleyLayoutStepTheme theme, double padding, double chartWidth, double height, double axisFontSize) {
		List<String> stages = (data.stages.length > 0) ? data.stages : WardleyLayoutStep.DefaultStages.cast<String>();
		WardleyGroup group = WardleyGroup("wardley-stages", null);
		root.children.add(group);
		bool custom = (data.stages.length > 0) && (data.stageBoundaries.length == stages.length);
		double previous = 0.0;
		double stageWidth = 1.0 / (stages.length.toDouble());
		for (int index = 0; index < stages.length; index++) {
			double start;
			double end;
			if (custom) {
				start = previous;
				end = data.stageBoundaries[index];
				previous = end;
			} else {
				start = (index.toDouble()) * stageWidth;
				end = ((index + 1).toDouble()) * stageWidth;
			}
			double startX = padding + (start * chartWidth);
			double endX = padding + (end * chartWidth);
			if (index > 0) {
				WardleyLine t17474_new = WardleyLine(null, startX, padding, startX, height - padding, "#000", 1.0);
				t17474_new.dashArray = "5 5";
				t17474_new.opacity = 0.8;
				group.children.add(t17474_new);
			}
			WardleyText t17475_new = WardleyText("wardley-stage-label", (startX + endX) / 2.0, height - (padding / 1.5), EntityCodes.decodeCharSpan(chars(stages[index]), 0, stages[index].length), theme.axisTextColor, axisFontSize - 2.0);
			t17475_new.anchor = "middle";
			group.children.add(t17475_new);
		}
	}

	static void addPipelines(WardleyGroup root, WardleyData data, Map<String, WardleyDataNode> nodes, Map<String, WardleyLayoutStepPosition> positions, WardleyLayoutStepTheme theme, double nodeRadius, double squareSize, DiagramRenderContext context) {
		WardleyGroup boxes = WardleyGroup("wardley-pipelines", null);
		WardleyGroup links = WardleyGroup("wardley-pipeline-links", null);
		root.children.add(boxes);
		root.children.add(links);
		List<WardleyDataPipeline> t17476_l = data.pipelines;
		int t17477_n = t17476_l.length;
		for (int t17478_i = 0; t17478_i < t17477_n; t17478_i++) {
			WardleyDataPipeline pipeline = t17476_l[t17478_i];
			{
				context.checkpoint.check(0, 0);
				if (pipeline.componentIds.length == 0) {
					continue;
				}
				List<String> placed = <String>[];
				List<String> t17479_l = pipeline.componentIds;
				int t17480_n = t17479_l.length;
				for (int t17481_i = 0; t17481_i < t17480_n; t17481_i++) {
					String id = t17479_l[t17481_i];
					{
						if (positions.containsKey(id) && nodes.containsKey(id)) {
							placed.add(id);
						}
					}
				}
				List<String> sorted = WardleyLayoutStep.sortedBy<String>(placed, (String id) => (dictionaryGet<String, WardleyDataNode>(nodes, id)).x);
				for (int i = 0; i < (sorted.length - 1); i++) {
					WardleyLayoutStepPosition current = dictionaryGet<String, WardleyLayoutStepPosition>(positions, sorted[i]);
					WardleyLayoutStepPosition next = dictionaryGet<String, WardleyLayoutStepPosition>(positions, sorted[i + 1]);
					WardleyLine t17482_new = WardleyLine("wardley-pipeline-evolution-link", current.x, current.y, next.x, next.y, theme.linkStroke, 1.0);
					t17482_new.dashArray = "4 4";
					links.children.add(t17482_new);
				}
				double minX = double.infinity;
				double maxX = double.negativeInfinity;
				double y = 0.0;
				List<String> t17483_l = pipeline.componentIds;
				int t17484_n = t17483_l.length;
				for (int t17485_i = 0; t17485_i < t17484_n; t17485_i++) {
					String id = t17483_l[t17485_i];
					{
						List<WardleyLayoutStepPosition?> position = List<WardleyLayoutStepPosition?>.filled(1, null);
						if (dictionaryTryGetValue<String, WardleyLayoutStepPosition>(positions, id, position, null)) {
							minX = math.min(minX, position[0]!.x);
							maxX = math.max(maxX, position[0]!.x);
							y = position[0]!.y;
						}
					}
				}
				if ((minX == double.infinity) || (maxX == double.negativeInfinity)) {
					continue;
				}
				double Padding = 15.0;
				double boxHeight = nodeRadius * 4.0;
				double boxTop = y - (boxHeight / 2.0);
				List<WardleyLayoutStepPosition?> parent = List<WardleyLayoutStepPosition?>.filled(1, null);
				if (dictionaryTryGetValue<String, WardleyLayoutStepPosition>(positions, pipeline.nodeId, parent, null)) {
					parent[0]!.x = (minX + maxX) / 2.0;
					parent[0]!.y = boxTop - (squareSize / 6.0);
				}
				WardleyRect t17486_new = WardleyRect("wardley-pipeline-box", minX - 15.0, boxTop, (maxX - minX) + 30.0, boxHeight, "none");
				t17486_new.stroke = theme.axisColor;
				t17486_new.strokeWidth = 1.5;
				t17486_new.radius = 4.0;
				boxes.children.add(t17486_new);
			}
		}
	}

	static void addLinks(WardleyGroup root, WardleyData data, Map<String, WardleyDataNode> nodes, Map<String, WardleyLayoutStepPosition> positions, WardleyLayoutStepTheme theme, double nodeRadius, double squareSize, double labelFontSize, DiagramRenderContext context) {
		double radius(String id) => (dictionaryGet<String, WardleyDataNode>(nodes, id)).isPipelineParent ? (squareSize / math.sqrt(2.0)) : nodeRadius;
		WardleyGroup group = WardleyGroup("wardley-links", null);
		root.children.add(group);
		List<WardleyDataLink> valid = WardleyLayoutStep.drawnLinks(data);
		for (int index = 0; index < valid.length; index++) {
			WardleyDataLink link = valid[index];
			context.checkpoint.check(0, 0);
			WardleyLayoutStepPosition source = dictionaryGet<String, WardleyLayoutStepPosition>(positions, link.source);
			WardleyLayoutStepPosition target = dictionaryGet<String, WardleyLayoutStepPosition>(positions, link.target);
			double dx = target.x - source.x;
			double dy = target.y - source.y;
			double distance = math.sqrt((dx * dx) + (dy * dy));
			double sourceRadius = radius(link.source);
			double targetRadius = radius(link.target);
			double backX = source.x - target.x;
			double backY = source.y - target.y;
			double backDistance = math.sqrt((backX * backX) + (backY * backY));
			int? t17487_p;
			bool forward = (((t17487_p = link.flow) != null) && (t17487_p! == 0)) || ((t17487_p != null) && (t17487_p! == 2));
			int? t17488_p;
			bool backward = (((t17488_p = link.flow) != null) && (t17488_p! == 1)) || ((t17488_p != null) && (t17488_p! == 2));
			WardleyLine t17489_new = WardleyLine(link.dashed ? "wardley-link wardley-link--dashed" : "wardley-link", source.x + ((dx / distance) * sourceRadius), source.y + ((dy / distance) * sourceRadius), target.x + ((backX / backDistance) * targetRadius), target.y + ((backY / backDistance) * targetRadius), theme.linkStroke, 1.0);
			t17489_new.owner = WardleyAnimation.linkId(index + 1);
			t17489_new.dashArray = link.dashed ? "6 6" : null;
			t17489_new.markerEnd = forward ? 2 : 0;
			t17489_new.markerStart = backward ? 3 : 0;
			group.children.add(t17489_new);
		}
		double Offset = 8.0;
		for (int index = 0; index < valid.length; index++) {
			WardleyDataLink link = valid[index];
			if ((link.label ?? "").isEmpty) {
				continue;
			}
			WardleyLayoutStepPosition source = dictionaryGet<String, WardleyLayoutStepPosition>(positions, link.source);
			WardleyLayoutStepPosition target = dictionaryGet<String, WardleyLayoutStepPosition>(positions, link.target);
			double midX = (source.x + target.x) / 2.0;
			double midY = (source.y + target.y) / 2.0;
			double dx = target.x - source.x;
			double dy = target.y - source.y;
			double distance = math.sqrt((dx * dx) + (dy * dy));
			double labelX = midX + ((dy / distance) * 8.0);
			double labelY = midY + (((-dx) / distance) * 8.0);
			double angle = (JsMath.atan2(dy, dx) * 180.0) / 3.141592653589793;
			if ((angle > 90.0) || (angle < (-90.0))) {
				angle += 180.0;
			}
			WardleyText t17490_new = WardleyText("wardley-link-label", labelX, labelY, EntityCodes.decodeCharSpan(chars(link.label!), 0, link.label!.length), theme.axisTextColor, labelFontSize);
			t17490_new.owner = WardleyAnimation.linkId(index + 1);
			t17490_new.anchor = "middle";
			t17490_new.baseline = "middle";
			t17490_new.rotation = (angle, labelX, labelY);
			group.children.add(t17490_new);
		}
	}

	static WardleyGroup node(WardleyDataNode node, WardleyLayoutStepPosition position, WardleyLayoutStepTheme theme, double nodeRadius, double nodeLabelOffset, double labelFontSize, double squareSize) {
		WardleyGroup group = WardleyGroup("wardley-node wardley-node--${node.className}", node.id);
		group.owner = node.id;
		double x = position.x;
		double y = position.y;
		bool anchor = node.className == "anchor";
		int? t17491_s = node.sourceStrategy;
		if ((t17491_s != null) && (t17491_s! == 2)) {
			group.children.add(WardleyCircle("wardley-outsource-overlay", x, y, nodeRadius * 2.0, "#666", theme.componentStroke, 1.0));
		} else if ((t17491_s != null) && (t17491_s! == 1)) {
			group.children.add(WardleyCircle("wardley-buy-overlay", x, y, nodeRadius * 2.0, "#ccc", theme.componentStroke, 1.0));
		} else if ((t17491_s != null) && (t17491_s! == 0)) {
			group.children.add(WardleyCircle("wardley-build-overlay", x, y, nodeRadius * 2.0, "#eee", "#000", 1.0));
		} else if ((t17491_s != null) && (t17491_s! == 3)) {
			group.children.add(WardleyCircle("wardley-market-overlay", x, y, nodeRadius * 2.0, "white", theme.componentStroke, 1.0));
		}
		if (((!node.isPipelineParent) && ((node.sourceStrategy ?? 0) != 3)) && (!anchor)) {
			group.children.add(WardleyCircle(null, x, y, nodeRadius, theme.componentFill, theme.componentStroke, 1.0));
		}
		if ((node.sourceStrategy ?? 0) == 3) {
			double triangleRadius = nodeRadius * 1.2;
			double across = triangleRadius * JsMath.cos(0.5235987755982988);
			double down = triangleRadius * JsMath.sin(0.5235987755982988);
			double top_1 = x;
			double top_2 = y - triangleRadius;
			double left_1 = x - across;
			double left_2 = y + down;
			double right_1 = x + across;
			double right_2 = y + down;
			group.children.add(WardleyLine("wardley-market-line", top_1, top_2, left_1, left_2, theme.componentStroke, 1.0));
			group.children.add(WardleyLine("wardley-market-line", left_1, left_2, right_1, right_2, theme.componentStroke, 1.0));
			group.children.add(WardleyLine("wardley-market-line", right_1, right_2, top_1, top_2, theme.componentStroke, 1.0));
			List<(double, double)?> t17492_a = <(double, double)?>[(top_1, top_2), (left_1, left_2), (right_1, right_2)];
			int t17493_o = 0;
			int t17494_n = 3;
			for (int t17495_i = 0; t17495_i < t17494_n; t17495_i++) {
				(double, double) t17496_e = t17492_a[t17493_o + t17495_i]!;
				double dot_1 = t17496_e.$1;
				double dot_2 = t17496_e.$2;
				{
					group.children.add(WardleyCircle("wardley-market-dot", dot_1, dot_2, nodeRadius * 0.7, "white", theme.componentStroke, 2.0));
				}
			}
		}
		if (node.isPipelineParent) {
			WardleyRect t17497_new = WardleyRect(null, x - (squareSize / 2.0), y - (squareSize / 2.0), squareSize, squareSize, theme.componentFill);
			t17497_new.stroke = theme.componentStroke;
			t17497_new.strokeWidth = 1.0;
			group.children.add(t17497_new);
		}
		if (node.inertia ?? false) {
			double offset = node.isPipelineParent ? ((squareSize / 2.0) + 15.0) : (nodeRadius + 15.0);
			if (node.sourceStrategy != null) {
				offset += nodeRadius + 10.0;
			}
			double lineHeight = node.isPipelineParent ? squareSize : (nodeRadius * 2.0);
			group.children.add(WardleyLine("wardley-inertia", x + offset, y - (lineHeight / 2.0), x + offset, y + (lineHeight / 2.0), theme.componentStroke, 6.0));
		}
		double labelX;
		double labelY;
		if (anchor) {
			double? t17498_p;
			labelX = ((t17498_p = node.labelOffsetX) != null) ? (x + t17498_p!) : x;
			double? t17499_p;
			labelY = ((t17499_p = node.labelOffsetY) != null) ? (y + t17499_p!) : (y - 3.0);
		} else {
			double defaultX = nodeLabelOffset + ((((node.sourceStrategy != null) && (node.labelOffsetX == null)) ? 10 : 0).toDouble());
			double defaultY = (-nodeLabelOffset) - ((((node.sourceStrategy != null) && (node.labelOffsetY == null)) ? 10 : 0).toDouble());
			labelX = x + (node.labelOffsetX ?? defaultX);
			labelY = y + (node.labelOffsetY ?? defaultY);
		}
		WardleyText t17500_new = WardleyText("wardley-node-label", labelX, labelY, EntityCodes.decodeCharSpan(chars(node.label), 0, node.label.length), anchor ? "#000" : theme.componentLabelColor, labelFontSize);
		t17500_new.fontWeight = anchor ? "bold" : "normal";
		t17500_new.anchor = anchor ? "middle" : "start";
		t17500_new.baseline = anchor ? "middle" : "auto";
		group.children.add(t17500_new);
		return group;
	}

	static void addAnnotations(WardleyGroup root, WardleyData data, WardleyLayoutStepTheme theme, double mapPadding, double width, double height, double Function(double) projectX, double Function(double) projectY, DiagramRenderContext context) {
		WardleyGroup group = WardleyGroup("wardley-annotations", null);
		root.children.add(group);
		List<WardleyDataAnnotation> t17501_l = data.annotations;
		int t17502_n = t17501_l.length;
		for (int t17503_i = 0; t17503_i < t17502_n; t17503_i++) {
			WardleyDataAnnotation annotation = t17501_l[t17503_i];
			{
				WardleyGroup mark = WardleyGroup("wardley-annotation", null);
				double x = projectX(annotation.x);
				double y = projectY(annotation.y);
				mark.children.add(WardleyCircle(null, x, y, 10.0, "white", theme.axisColor, 1.5));
				WardleyText t17504_new = WardleyText(null, x, y, JsNumber.toString_(annotation.number), theme.axisTextColor, 10.0);
				t17504_new.anchor = "middle";
				t17504_new.baseline = "central";
				t17504_new.fontWeight = "bold";
				mark.children.add(t17504_new);
				group.children.add(mark);
			}
		}
		(double, double)? t17505_p;
		if ((t17505_p = data.annotationsBox) == null) {
			return;
		}
		double Padding = 10.0;
		double LineHeight = 16.0;
		double FontSize = 11.0;
		WardleyGroup box = WardleyGroup("wardley-annotations-box", null);
		group.children.add(box);
		List<WardleyDataAnnotation> written = data.annotations.where((WardleyDataAnnotation annotation) => annotation.text.length > 0).toList();
		List<String> lines = <String>[];
		List<WardleyDataAnnotation> t17506_l = WardleyLayoutStep.sortedBy<WardleyDataAnnotation>(written, (WardleyDataAnnotation annotation) => annotation.number);
		int t17507_n = t17506_l.length;
		for (int t17508_i = 0; t17508_i < t17507_n; t17508_i++) {
			WardleyDataAnnotation annotation = t17506_l[t17508_i];
			{
				lines.add("${JsNumber.toString_(annotation.number)}. ${EntityCodes.decodeCharSpan(chars(annotation.text), 0, annotation.text.length)}");
			}
		}
		if (lines.length == 0) {
			return;
		}
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(WardleyLayoutStep.fontFamily(context.config), 11.0, 400, 0);
		double maxWidth = 0.0;
		double maxHeight = 0.0;
		List<String> t17509_l = lines;
		int t17510_n = t17509_l.length;
		for (int t17511_i = 0; t17511_i < t17510_n; t17511_i++) {
			String line = t17509_l[t17511_i];
			{
				Uint16List t17512_a = chars(WardleyLayoutStep.collapse(line));
				TextMetrics metrics = context.textMeasurer.measure(t17512_a, 0, t17512_a.length, font);
				maxWidth = math.max(maxWidth, metrics.width);
				maxHeight = math.max(maxHeight, JsMath.round(metrics.ascent) + JsMath.round(metrics.descent));
			}
		}
		double boxWidth = (maxWidth + 20.0) + 105.0;
		double boxHeight = (((lines.length.toDouble()) * 16.0) + 20.0) + (maxHeight / 2.0);
		double boxX = math.max(mapPadding, math.min(projectX(t17505_p!.$1), (width - mapPadding) - boxWidth));
		double boxY = math.max(mapPadding, math.min(projectY(t17505_p!.$2), (height - mapPadding) - boxHeight));
		WardleyRect t17513_new = WardleyRect(null, boxX, boxY, boxWidth, boxHeight, "white");
		t17513_new.stroke = theme.axisColor;
		t17513_new.strokeWidth = 1.5;
		t17513_new.radius = 4.0;
		box.children.add(t17513_new);
		for (int i = 0; i < lines.length; i++) {
			WardleyText t17514_new = WardleyText(null, boxX + 10.0, (boxY + 10.0) + (((i + 1).toDouble()) * 16.0), lines[i], theme.axisTextColor, 11.0);
			t17514_new.anchor = "start";
			t17514_new.baseline = "middle";
			box.children.add(t17514_new);
		}
	}

	static void addForces(WardleyGroup root, String cls, List<WardleyDataMark> forces, WardleyLayoutStepTheme theme, double Function(double) projectX, double Function(double) projectY, bool left) {
		if (forces.length == 0) {
			return;
		}
		double ArrowWidth = 60.0;
		double ArrowHeight = 30.0;
		double ArrowHeadWidth = 20.0;
		WardleyGroup group = WardleyGroup(cls, null);
		root.children.add(group);
		List<WardleyDataMark> t17515_l = forces;
		int t17516_n = t17515_l.length;
		for (int t17517_i = 0; t17517_i < t17516_n; t17517_i++) {
			WardleyDataMark force = t17515_l[t17517_i];
			{
				double x = projectX(force.x);
				double y = projectY(force.y);
				List<(double, double)?> points = left ? (<(double, double)?>[(x + 60.0, y - 15.0), (x + 20.0, y - 15.0), (x + 20.0, (y - 15.0) - 8.0), (x, y), (x + 20.0, (y + 15.0) + 8.0), (x + 20.0, y + 15.0), (x + 60.0, y + 15.0)]) : (<(double, double)?>[(x, y - 15.0), ((x + 60.0) - 20.0, y - 15.0), ((x + 60.0) - 20.0, (y - 15.0) - 8.0), (x + 60.0, y), ((x + 60.0) - 20.0, (y + 15.0) + 8.0), ((x + 60.0) - 20.0, y + 15.0), (x, y + 15.0)]);
				group.children.add(WardleyArrowPath(points.cast<(double, double)>(), "white", theme.componentStroke));
				WardleyText t17518_new = WardleyText(null, x + 30.0, (y + 15.0) + 15.0, EntityCodes.decodeCharSpan(chars(force.text), 0, force.text.length), theme.axisTextColor, 10.0);
				t17518_new.anchor = "middle";
				t17518_new.fontWeight = "bold";
				group.children.add(t17518_new);
			}
		}
	}

	static List<WardleyDataLink> drawnLinks(WardleyData data) {
		Set<String> ids = <String>{};
		List<WardleyDataNode> t17519_l = data.nodes;
		int t17520_n = t17519_l.length;
		for (int t17521_i = 0; t17521_i < t17520_n; t17521_i++) {
			WardleyDataNode node = t17519_l[t17521_i];
			{
				ids.add(node.id);
			}
		}
		Map<String, Set<String>> pipelines = <String, Set<String>>{};
		List<WardleyDataPipeline> t17522_l = data.pipelines;
		int t17523_n = t17522_l.length;
		for (int t17524_i = 0; t17524_i < t17523_n; t17524_i++) {
			WardleyDataPipeline pipeline = t17522_l[t17524_i];
			{
				pipelines[pipeline.nodeId] = Set.of(pipeline.componentIds);
			}
		}
		return data.links.where((WardleyDataLink link) {
			List<Set<String>?> members = List<Set<String>?>.filled(1, null);
			return (ids.contains(link.source) && ids.contains(link.target)) && (!((dictionaryTryGetValue<String, Set<String>>(pipelines, link.target, members, null)) && members[0]!.contains(link.source)));
		}).toList();
	}

	static List<T> sortedBy<T>(List<T> items, double Function(T) key) {
		Float64List keys = Float64List(items.length);
		Int32List order = Int32List(items.length);
		for (int i = 0; i < items.length; i++) {
			keys[i] = key(items[i]);
			order[i] = i;
		}
		ArraySort.sortIntSpanComparison(order, 0, order.length, (int a, int b) {
			int byKey = NumberCompare.compareToDoubleDouble(keys[a], keys[b]);
			return (byKey != 0) ? byKey : a.compareTo(b);
		});
		List<T> sorted = <T>[];
		Int32List t17525_a = order;
		int t17526_o = 0;
		int t17527_n = order.length;
		for (int t17528_i = 0; t17528_i < t17527_n; t17528_i++) {
			int i = t17525_a[t17526_o + t17528_i];
			{
				sorted.add(items[i]);
			}
		}
		return sorted;
	}

	static (ShapeBounds, ShapeBounds) boxes(WardleyGroup group, ITextMeasurer measurer, String family) {
		ShapeBounds box(WardleyLine line) => ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(line.x1, line.x2), math.min(line.y1, line.y2), math.max(line.x1, line.x2), math.max(line.y1, line.y2));
		ShapeBounds mark = ShapeBounds.none;
		ShapeBounds label = ShapeBounds.none;
		ShapeBounds rest = ShapeBounds.none;
		List<IWardleyShape> t17529_l = group.children;
		int t17530_n = t17529_l.length;
		for (int t17531_i = 0; t17531_i < t17530_n; t17531_i++) {
			IWardleyShape shape = t17529_l[t17531_i];
			{
				WardleyCircle? circle = null;
				WardleyRect? rect = null;
				WardleyLine? inertia = null;
				WardleyLine? line = null;
				WardleyText? text = null;
				IWardleyShape t17532_s = shape;
				if ((circle = t17532_s is WardleyCircle ? t17532_s as WardleyCircle : null) != null) {
					mark = mark.union(ShapeBounds.ofDoubleDoubleDoubleDouble(circle!.cx - circle!.r, circle!.cy - circle!.r, circle!.cx + circle!.r, circle!.cy + circle!.r));
				} else if ((rect = t17532_s is WardleyRect ? t17532_s as WardleyRect : null) != null) {
					if ((rect!.x != null) && (rect!.y != null)) {
						double x = rect!.x!;
						double y = rect!.y!;
						mark = mark.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + rect!.width, y + rect!.height));
					}
				} else if (((inertia = t17532_s is WardleyLine ? t17532_s as WardleyLine : null) != null) && (inertia!.class_ == "wardley-inertia")) {
					rest = rest.union(box(inertia!));
				} else if ((line = t17532_s is WardleyLine ? t17532_s as WardleyLine : null) != null) {
					mark = mark.union(box(line!));
				} else if ((text = t17532_s is WardleyText ? t17532_s as WardleyText : null) != null) {
					TextMetrics metrics = measurer.measure(chars(text!.text), 0, text!.text.length, FontSpec.ofStringDoubleIntFontStyle(family, text!.fontSize, (text!.fontWeight == "bold") ? 700 : 400, 0));
					double left = (text!.anchor == "middle") ? (text!.x - (metrics.width / 2.0)) : text!.x;
					(double, double) t17534_t = (text!.baseline == "middle") ? (text!.y - ((metrics.ascent + metrics.descent) / 2.0), text!.y + ((metrics.ascent + metrics.descent) / 2.0)) : (text!.y - metrics.ascent, text!.y + metrics.descent);
					double top = t17534_t.$1;
					double bottom = t17534_t.$2;
					label = label.union(ShapeBounds.ofDoubleDoubleDoubleDouble(left, top, left + metrics.width, bottom));
				}
			}
		}
		return (mark.union(label).union(rest), mark.isEmpty ? label : mark);
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = config.themeVariables;
		MermaidValue? value = ((variables != null) && (variables!.kind == 5)) ? variables!.getItem("fontFamily") : null;
		MermaidValue? font = null;
		return StringTrim.trimEndStringChar((((font = value) != null) && (font!.kind == 3)) ? font!.string : (config.fontFamily ?? ""), 59);
	}

	static String collapse(String text) {
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}
}
