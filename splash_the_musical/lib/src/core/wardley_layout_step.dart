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
			Uint16List t17614_a = chars(FlowchartLabels.sanitizedString(title!));
			WardleyText t17615_new = WardleyText("wardley-title", width / 2.0, padding / 2.0, EntityCodes.decodeCharSpan(t17614_a, 0, t17614_a.length), theme.axisTextColor, axisFontSize * 1.05);
			t17615_new.fontWeight = "bold";
			t17615_new.anchor = "middle";
			t17615_new.baseline = "middle";
			root.children.add(t17615_new);
		}
		WardleyGroup axes = WardleyGroup("wardley-axes", null);
		root.children.add(axes);
		axes.children.add(WardleyLine(null, padding, height - padding, width - padding, height - padding, theme.axisColor, 1.0));
		axes.children.add(WardleyLine(null, padding, padding, padding, height - padding, theme.axisColor, 1.0));
		WardleyText t17616_new = WardleyText("wardley-axis-label wardley-axis-label-x", padding + (chartWidth / 2.0), height - (padding / 4.0), "Evolution", theme.axisTextColor, axisFontSize);
		t17616_new.fontWeight = "bold";
		t17616_new.anchor = "middle";
		axes.children.add(t17616_new);
		WardleyText t17617_new = WardleyText("wardley-axis-label wardley-axis-label-y", padding / 3.0, padding + (chartHeight / 2.0), "Visibility", theme.axisTextColor, axisFontSize);
		t17617_new.fontWeight = "bold";
		t17617_new.anchor = "middle";
		t17617_new.rotation = (-90.0, padding / 3.0, padding + (chartHeight / 2.0));
		axes.children.add(t17617_new);
		WardleyLayoutStep.addStages(root, data, theme, padding, chartWidth, height, axisFontSize);
		if (c.showGrid ?? false) {
			WardleyGroup grid = WardleyGroup("wardley-grid", null);
			root.children.add(grid);
			for (int i = 1; i < 4; i++) {
				double ratio = (i.toDouble()) / 4.0;
				double x = padding + (chartWidth * ratio);
				WardleyLine t17618_new = WardleyLine(null, x, padding, x, height - padding, theme.gridColor, 0.0);
				t17618_new.dashArray = "2 6";
				grid.children.add(t17618_new);
				double y = (height - padding) - (chartHeight * ratio);
				WardleyLine t17619_new = WardleyLine(null, padding, y, width - padding, y, theme.gridColor, 0.0);
				t17619_new.dashArray = "2 6";
				grid.children.add(t17619_new);
			}
		}
		Map<String, WardleyDataNode> nodes = <String, WardleyDataNode>{};
		Map<String, WardleyLayoutStepPosition> positions = <String, WardleyLayoutStepPosition>{};
		List<WardleyDataNode> t17620_l = data.nodes;
		int t17621_n = t17620_l.length;
		for (int t17622_i = 0; t17622_i < t17621_n; t17622_i++) {
			WardleyDataNode node = t17620_l[t17622_i];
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
		List<WardleyDataTrend> t17623_l = data.trends;
		int t17624_n = t17623_l.length;
		for (int t17625_i = 0; t17625_i < t17624_n; t17625_i++) {
			WardleyDataTrend trend = t17623_l[t17625_i];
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
				WardleyLine t17626_new = WardleyLine("wardley-trend", origin[0]!.x, origin[0]!.y, x2, y2, theme.evolutionStroke, 1.0);
				t17626_new.owner = WardleyAnimation.evolveId(trend.nodeId);
				t17626_new.dashArray = "4 4";
				t17626_new.markerEnd = 1;
				trends.children.add(t17626_new);
			}
		}
		WardleyGroup nodesGroup = WardleyGroup("wardley-nodes", null);
		root.children.add(nodesGroup);
		List<WardleyDataNode> t17627_l = data.nodes;
		int t17628_n = t17627_l.length;
		for (int t17629_i = 0; t17629_i < t17628_n; t17629_i++) {
			WardleyDataNode node = t17627_l[t17629_i];
			{
				context.checkpoint.check(0, 0);
				WardleyGroup group = WardleyLayoutStep.node(node, dictionaryGet<String, WardleyLayoutStepPosition>(positions, node.id), theme, nodeRadius, nodeLabelOffset, labelFontSize, squareSize);
				(ShapeBounds, ShapeBounds) t17630_t = WardleyLayoutStep.boxes(group, context.textMeasurer, WardleyLayoutStep.fontFamily(config));
				ShapeBounds extent = t17630_t.$1;
				ShapeBounds mark = t17630_t.$2;
				group.extent = extent;
				group.mark = mark;
				nodesGroup.children.add(group);
			}
		}
		if (data.annotations.length > 0) {
			WardleyLayoutStep.addAnnotations(root, data, theme, padding, width, height, (double t17631_v) => projectX(t17631_v), (double t17632_v) => projectY(t17632_v), context);
		}
		if (data.notes.length > 0) {
			WardleyGroup notes = WardleyGroup("wardley-notes", null);
			root.children.add(notes);
			List<WardleyDataMark> t17633_l = data.notes;
			int t17634_n = t17633_l.length;
			for (int t17635_i = 0; t17635_i < t17634_n; t17635_i++) {
				WardleyDataMark note = t17633_l[t17635_i];
				{
					WardleyText t17636_new = WardleyText(null, projectX(note.x), projectY(note.y), EntityCodes.decodeCharSpan(chars(note.text), 0, note.text.length), theme.axisTextColor, 11.0);
					t17636_new.anchor = "start";
					t17636_new.fontWeight = "bold";
					notes.children.add(t17636_new);
				}
			}
		}
		WardleyLayoutStep.addForces(root, "wardley-accelerators", data.accelerators, theme, (double t17637_v) => projectX(t17637_v), (double t17638_v) => projectY(t17638_v), false);
		WardleyLayoutStep.addForces(root, "wardley-deaccelerators", data.deaccelerators, theme, (double t17639_v) => projectX(t17639_v), (double t17640_v) => projectY(t17640_v), true);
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
				WardleyLine t17641_new = WardleyLine(null, startX, padding, startX, height - padding, "#000", 1.0);
				t17641_new.dashArray = "5 5";
				t17641_new.opacity = 0.8;
				group.children.add(t17641_new);
			}
			WardleyText t17642_new = WardleyText("wardley-stage-label", (startX + endX) / 2.0, height - (padding / 1.5), EntityCodes.decodeCharSpan(chars(stages[index]), 0, stages[index].length), theme.axisTextColor, axisFontSize - 2.0);
			t17642_new.anchor = "middle";
			group.children.add(t17642_new);
		}
	}

	static void addPipelines(WardleyGroup root, WardleyData data, Map<String, WardleyDataNode> nodes, Map<String, WardleyLayoutStepPosition> positions, WardleyLayoutStepTheme theme, double nodeRadius, double squareSize, DiagramRenderContext context) {
		WardleyGroup boxes = WardleyGroup("wardley-pipelines", null);
		WardleyGroup links = WardleyGroup("wardley-pipeline-links", null);
		root.children.add(boxes);
		root.children.add(links);
		List<WardleyDataPipeline> t17643_l = data.pipelines;
		int t17644_n = t17643_l.length;
		for (int t17645_i = 0; t17645_i < t17644_n; t17645_i++) {
			WardleyDataPipeline pipeline = t17643_l[t17645_i];
			{
				context.checkpoint.check(0, 0);
				if (pipeline.componentIds.length == 0) {
					continue;
				}
				List<String> placed = <String>[];
				List<String> t17646_l = pipeline.componentIds;
				int t17647_n = t17646_l.length;
				for (int t17648_i = 0; t17648_i < t17647_n; t17648_i++) {
					String id = t17646_l[t17648_i];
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
					WardleyLine t17649_new = WardleyLine("wardley-pipeline-evolution-link", current.x, current.y, next.x, next.y, theme.linkStroke, 1.0);
					t17649_new.dashArray = "4 4";
					links.children.add(t17649_new);
				}
				double minX = double.infinity;
				double maxX = double.negativeInfinity;
				double y = 0.0;
				List<String> t17650_l = pipeline.componentIds;
				int t17651_n = t17650_l.length;
				for (int t17652_i = 0; t17652_i < t17651_n; t17652_i++) {
					String id = t17650_l[t17652_i];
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
				WardleyRect t17653_new = WardleyRect("wardley-pipeline-box", minX - 15.0, boxTop, (maxX - minX) + 30.0, boxHeight, "none");
				t17653_new.stroke = theme.axisColor;
				t17653_new.strokeWidth = 1.5;
				t17653_new.radius = 4.0;
				boxes.children.add(t17653_new);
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
			int? t17654_p;
			bool forward = (((t17654_p = link.flow) != null) && (t17654_p! == 0)) || ((t17654_p != null) && (t17654_p! == 2));
			int? t17655_p;
			bool backward = (((t17655_p = link.flow) != null) && (t17655_p! == 1)) || ((t17655_p != null) && (t17655_p! == 2));
			WardleyLine t17656_new = WardleyLine(link.dashed ? "wardley-link wardley-link--dashed" : "wardley-link", source.x + ((dx / distance) * sourceRadius), source.y + ((dy / distance) * sourceRadius), target.x + ((backX / backDistance) * targetRadius), target.y + ((backY / backDistance) * targetRadius), theme.linkStroke, 1.0);
			t17656_new.owner = WardleyAnimation.linkId(index + 1);
			t17656_new.dashArray = link.dashed ? "6 6" : null;
			t17656_new.markerEnd = forward ? 2 : 0;
			t17656_new.markerStart = backward ? 3 : 0;
			group.children.add(t17656_new);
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
			WardleyText t17657_new = WardleyText("wardley-link-label", labelX, labelY, EntityCodes.decodeCharSpan(chars(link.label!), 0, link.label!.length), theme.axisTextColor, labelFontSize);
			t17657_new.owner = WardleyAnimation.linkId(index + 1);
			t17657_new.anchor = "middle";
			t17657_new.baseline = "middle";
			t17657_new.rotation = (angle, labelX, labelY);
			group.children.add(t17657_new);
		}
	}

	static WardleyGroup node(WardleyDataNode node, WardleyLayoutStepPosition position, WardleyLayoutStepTheme theme, double nodeRadius, double nodeLabelOffset, double labelFontSize, double squareSize) {
		WardleyGroup group = WardleyGroup("wardley-node wardley-node--${node.className}", node.id);
		group.owner = node.id;
		double x = position.x;
		double y = position.y;
		bool anchor = node.className == "anchor";
		int? t17658_s = node.sourceStrategy;
		if ((t17658_s != null) && (t17658_s! == 2)) {
			group.children.add(WardleyCircle("wardley-outsource-overlay", x, y, nodeRadius * 2.0, "#666", theme.componentStroke, 1.0));
		} else if ((t17658_s != null) && (t17658_s! == 1)) {
			group.children.add(WardleyCircle("wardley-buy-overlay", x, y, nodeRadius * 2.0, "#ccc", theme.componentStroke, 1.0));
		} else if ((t17658_s != null) && (t17658_s! == 0)) {
			group.children.add(WardleyCircle("wardley-build-overlay", x, y, nodeRadius * 2.0, "#eee", "#000", 1.0));
		} else if ((t17658_s != null) && (t17658_s! == 3)) {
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
			List<(double, double)?> t17659_a = <(double, double)?>[(top_1, top_2), (left_1, left_2), (right_1, right_2)];
			int t17660_o = 0;
			int t17661_n = 3;
			for (int t17662_i = 0; t17662_i < t17661_n; t17662_i++) {
				(double, double) t17663_e = t17659_a[t17660_o + t17662_i]!;
				double dot_1 = t17663_e.$1;
				double dot_2 = t17663_e.$2;
				{
					group.children.add(WardleyCircle("wardley-market-dot", dot_1, dot_2, nodeRadius * 0.7, "white", theme.componentStroke, 2.0));
				}
			}
		}
		if (node.isPipelineParent) {
			WardleyRect t17664_new = WardleyRect(null, x - (squareSize / 2.0), y - (squareSize / 2.0), squareSize, squareSize, theme.componentFill);
			t17664_new.stroke = theme.componentStroke;
			t17664_new.strokeWidth = 1.0;
			group.children.add(t17664_new);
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
			double? t17665_p;
			labelX = ((t17665_p = node.labelOffsetX) != null) ? (x + t17665_p!) : x;
			double? t17666_p;
			labelY = ((t17666_p = node.labelOffsetY) != null) ? (y + t17666_p!) : (y - 3.0);
		} else {
			double defaultX = nodeLabelOffset + ((((node.sourceStrategy != null) && (node.labelOffsetX == null)) ? 10 : 0).toDouble());
			double defaultY = (-nodeLabelOffset) - ((((node.sourceStrategy != null) && (node.labelOffsetY == null)) ? 10 : 0).toDouble());
			labelX = x + (node.labelOffsetX ?? defaultX);
			labelY = y + (node.labelOffsetY ?? defaultY);
		}
		WardleyText t17667_new = WardleyText("wardley-node-label", labelX, labelY, EntityCodes.decodeCharSpan(chars(node.label), 0, node.label.length), anchor ? "#000" : theme.componentLabelColor, labelFontSize);
		t17667_new.fontWeight = anchor ? "bold" : "normal";
		t17667_new.anchor = anchor ? "middle" : "start";
		t17667_new.baseline = anchor ? "middle" : "auto";
		group.children.add(t17667_new);
		return group;
	}

	static void addAnnotations(WardleyGroup root, WardleyData data, WardleyLayoutStepTheme theme, double mapPadding, double width, double height, double Function(double) projectX, double Function(double) projectY, DiagramRenderContext context) {
		WardleyGroup group = WardleyGroup("wardley-annotations", null);
		root.children.add(group);
		List<WardleyDataAnnotation> t17668_l = data.annotations;
		int t17669_n = t17668_l.length;
		for (int t17670_i = 0; t17670_i < t17669_n; t17670_i++) {
			WardleyDataAnnotation annotation = t17668_l[t17670_i];
			{
				WardleyGroup mark = WardleyGroup("wardley-annotation", null);
				double x = projectX(annotation.x);
				double y = projectY(annotation.y);
				mark.children.add(WardleyCircle(null, x, y, 10.0, "white", theme.axisColor, 1.5));
				WardleyText t17671_new = WardleyText(null, x, y, JsNumber.toString_(annotation.number), theme.axisTextColor, 10.0);
				t17671_new.anchor = "middle";
				t17671_new.baseline = "central";
				t17671_new.fontWeight = "bold";
				mark.children.add(t17671_new);
				group.children.add(mark);
			}
		}
		(double, double)? t17672_p;
		if ((t17672_p = data.annotationsBox) == null) {
			return;
		}
		double Padding = 10.0;
		double LineHeight = 16.0;
		double FontSize = 11.0;
		WardleyGroup box = WardleyGroup("wardley-annotations-box", null);
		group.children.add(box);
		List<WardleyDataAnnotation> written = data.annotations.where((WardleyDataAnnotation annotation) => annotation.text.length > 0).toList();
		List<String> lines = <String>[];
		List<WardleyDataAnnotation> t17673_l = WardleyLayoutStep.sortedBy<WardleyDataAnnotation>(written, (WardleyDataAnnotation annotation) => annotation.number);
		int t17674_n = t17673_l.length;
		for (int t17675_i = 0; t17675_i < t17674_n; t17675_i++) {
			WardleyDataAnnotation annotation = t17673_l[t17675_i];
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
		List<String> t17676_l = lines;
		int t17677_n = t17676_l.length;
		for (int t17678_i = 0; t17678_i < t17677_n; t17678_i++) {
			String line = t17676_l[t17678_i];
			{
				Uint16List t17679_a = chars(WardleyLayoutStep.collapse(line));
				TextMetrics metrics = context.textMeasurer.measure(t17679_a, 0, t17679_a.length, font);
				maxWidth = math.max(maxWidth, metrics.width);
				maxHeight = math.max(maxHeight, JsMath.round(metrics.ascent) + JsMath.round(metrics.descent));
			}
		}
		double boxWidth = (maxWidth + 20.0) + 105.0;
		double boxHeight = (((lines.length.toDouble()) * 16.0) + 20.0) + (maxHeight / 2.0);
		double boxX = math.max(mapPadding, math.min(projectX(t17672_p!.$1), (width - mapPadding) - boxWidth));
		double boxY = math.max(mapPadding, math.min(projectY(t17672_p!.$2), (height - mapPadding) - boxHeight));
		WardleyRect t17680_new = WardleyRect(null, boxX, boxY, boxWidth, boxHeight, "white");
		t17680_new.stroke = theme.axisColor;
		t17680_new.strokeWidth = 1.5;
		t17680_new.radius = 4.0;
		box.children.add(t17680_new);
		for (int i = 0; i < lines.length; i++) {
			WardleyText t17681_new = WardleyText(null, boxX + 10.0, (boxY + 10.0) + (((i + 1).toDouble()) * 16.0), lines[i], theme.axisTextColor, 11.0);
			t17681_new.anchor = "start";
			t17681_new.baseline = "middle";
			box.children.add(t17681_new);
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
		List<WardleyDataMark> t17682_l = forces;
		int t17683_n = t17682_l.length;
		for (int t17684_i = 0; t17684_i < t17683_n; t17684_i++) {
			WardleyDataMark force = t17682_l[t17684_i];
			{
				double x = projectX(force.x);
				double y = projectY(force.y);
				List<(double, double)?> points = left ? (<(double, double)?>[(x + 60.0, y - 15.0), (x + 20.0, y - 15.0), (x + 20.0, (y - 15.0) - 8.0), (x, y), (x + 20.0, (y + 15.0) + 8.0), (x + 20.0, y + 15.0), (x + 60.0, y + 15.0)]) : (<(double, double)?>[(x, y - 15.0), ((x + 60.0) - 20.0, y - 15.0), ((x + 60.0) - 20.0, (y - 15.0) - 8.0), (x + 60.0, y), ((x + 60.0) - 20.0, (y + 15.0) + 8.0), ((x + 60.0) - 20.0, y + 15.0), (x, y + 15.0)]);
				group.children.add(WardleyArrowPath(points.cast<(double, double)>(), "white", theme.componentStroke));
				WardleyText t17685_new = WardleyText(null, x + 30.0, (y + 15.0) + 15.0, EntityCodes.decodeCharSpan(chars(force.text), 0, force.text.length), theme.axisTextColor, 10.0);
				t17685_new.anchor = "middle";
				t17685_new.fontWeight = "bold";
				group.children.add(t17685_new);
			}
		}
	}

	static List<WardleyDataLink> drawnLinks(WardleyData data) {
		Set<String> ids = <String>{};
		List<WardleyDataNode> t17686_l = data.nodes;
		int t17687_n = t17686_l.length;
		for (int t17688_i = 0; t17688_i < t17687_n; t17688_i++) {
			WardleyDataNode node = t17686_l[t17688_i];
			{
				ids.add(node.id);
			}
		}
		Map<String, Set<String>> pipelines = <String, Set<String>>{};
		List<WardleyDataPipeline> t17689_l = data.pipelines;
		int t17690_n = t17689_l.length;
		for (int t17691_i = 0; t17691_i < t17690_n; t17691_i++) {
			WardleyDataPipeline pipeline = t17689_l[t17691_i];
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
		Int32List t17692_a = order;
		int t17693_o = 0;
		int t17694_n = order.length;
		for (int t17695_i = 0; t17695_i < t17694_n; t17695_i++) {
			int i = t17692_a[t17693_o + t17695_i];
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
		List<IWardleyShape> t17696_l = group.children;
		int t17697_n = t17696_l.length;
		for (int t17698_i = 0; t17698_i < t17697_n; t17698_i++) {
			IWardleyShape shape = t17696_l[t17698_i];
			{
				WardleyCircle? circle = null;
				WardleyRect? rect = null;
				WardleyLine? inertia = null;
				WardleyLine? line = null;
				WardleyText? text = null;
				IWardleyShape t17699_s = shape;
				if ((circle = t17699_s is WardleyCircle ? t17699_s as WardleyCircle : null) != null) {
					mark = mark.union(ShapeBounds.ofDoubleDoubleDoubleDouble(circle!.cx - circle!.r, circle!.cy - circle!.r, circle!.cx + circle!.r, circle!.cy + circle!.r));
				} else if ((rect = t17699_s is WardleyRect ? t17699_s as WardleyRect : null) != null) {
					if ((rect!.x != null) && (rect!.y != null)) {
						double x = rect!.x!;
						double y = rect!.y!;
						mark = mark.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + rect!.width, y + rect!.height));
					}
				} else if (((inertia = t17699_s is WardleyLine ? t17699_s as WardleyLine : null) != null) && (inertia!.class_ == "wardley-inertia")) {
					rest = rest.union(box(inertia!));
				} else if ((line = t17699_s is WardleyLine ? t17699_s as WardleyLine : null) != null) {
					mark = mark.union(box(line!));
				} else if ((text = t17699_s is WardleyText ? t17699_s as WardleyText : null) != null) {
					TextMetrics metrics = measurer.measure(chars(text!.text), 0, text!.text.length, FontSpec.ofStringDoubleIntFontStyle(family, text!.fontSize, (text!.fontWeight == "bold") ? 700 : 400, 0));
					double left = (text!.anchor == "middle") ? (text!.x - (metrics.width / 2.0)) : text!.x;
					(double, double) t17701_t = (text!.baseline == "middle") ? (text!.y - ((metrics.ascent + metrics.descent) / 2.0), text!.y + ((metrics.ascent + metrics.descent) / 2.0)) : (text!.y - metrics.ascent, text!.y + metrics.descent);
					double top = t17701_t.$1;
					double bottom = t17701_t.$2;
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
