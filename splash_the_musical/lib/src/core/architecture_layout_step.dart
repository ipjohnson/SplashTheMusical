// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ArchitectureLayoutStep {

	static ArchitectureLayout runArchitectureDocumentDiagramRenderContext(ArchitectureDocument document, DiagramRenderContext context) {
		(double, double) at(Map<String, (double, double)> from, String node) {
			List<(double, double)?> p = List<(double, double)?>.filled(1, null);
			return (dictionaryTryGetValue<String, (double, double)>(from, node, p, (0.0, 0.0))) ? (ArchitectureLayoutStep.finite(p[0]!.$1), ArchitectureLayoutStep.finite(p[0]!.$2)) : (0.0, 0.0);
		}
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		String? duplicate = null;
		if ((duplicate = ArchitectureModule.duplicateElementId(document)) != null) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Can not create second element with ID `${duplicate!}`", 0, 0));
		}
		MermaidConfig config = context.config;
		ArchitectureDiagramConfig architecture = config.architecture;
		double padding = architecture.padding ?? 40.0;
		double iconSize = architecture.iconSize ?? 80.0;
		String family = StringTrim.trimEndStringChar(ArchitectureLayoutStep.themeString(config, "fontFamily") ?? (config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif"), 59);
		double fontSize = ArchitectureLayoutStep.parseFontSize(ArchitectureLayoutStep.themeString(config, "fontSize")) ?? (config.fontSize ?? 16.0);
		FlowchartFont font = FlowchartFont(context.textMeasurer, family, fontSize);
		font.checkpoint = context.checkpoint;
		(Map<String, (double, double)>, Map<String, (double, double)>) t6725_t = ArchitectureLayoutStep.layOut(document, context, padding, iconSize);
		Map<String, (double, double)>? first = t6725_t.$1;
		Map<String, (double, double)>? positions = t6725_t.$2;
		Set<String> junctionIds = <String>{};
		List<ArchitectureJunction> t6726_l = document.junctions;
		int t6727_n = t6726_l.length;
		for (int t6728_i = 0; t6728_i < t6727_n; t6728_i++) {
			ArchitectureJunction junction = t6726_l[t6728_i];
			{
				junctionIds.add(junction.id);
			}
		}
		List<ArchitectureEdgeDrawing> edges = <ArchitectureEdgeDrawing>[];
		List<ArchitectureEdge> t6729_l = document.edges;
		int t6730_n = t6729_l.length;
		for (int t6731_i = 0; t6731_i < t6730_n; t6731_i++) {
			ArchitectureEdge edge = t6729_l[t6731_i];
			{
				context.checkpoint.check(0, 0);
				(double, double) t6732_t = ArchitectureLayoutStep.segmentWeights(edge, at(first!, edge.lhsId), at(first!, edge.rhsId), iconSize);
				double weight = t6732_t.$1;
				double distance = t6732_t.$2;
				edges.add(ArchitectureLayoutStep.edge(edge, at(positions!, edge.lhsId), at(positions!, edge.rhsId), weight, distance, padding, iconSize, junctionIds, font));
			}
		}
		List<ArchitectureServiceDrawing> services = <ArchitectureServiceDrawing>[];
		List<ArchitectureService> t6733_l = document.services;
		int t6734_n = t6733_l.length;
		for (int t6735_i = 0; t6735_i < t6734_n; t6735_i++) {
			ArchitectureService service = t6733_l[t6735_i];
			{
				context.checkpoint.check(0, 0);
				services.add(ArchitectureLayoutStep.service(service, at(positions!, service.id), iconSize, font, context));
			}
		}
		List<ArchitectureJunctionDrawing> junctions = <ArchitectureJunctionDrawing>[];
		List<ArchitectureJunction> t6736_l = document.junctions;
		int t6737_n = t6736_l.length;
		for (int t6738_i = 0; t6738_i < t6737_n; t6738_i++) {
			ArchitectureJunction junction = t6736_l[t6738_i];
			{
				(double, double) t6739_t = at(positions!, junction.id);
				double center_1 = t6739_t.$1;
				double center_2 = t6739_t.$2;
				junctions.add(ArchitectureJunctionDrawing(junction.id, center_1, center_2, iconSize));
			}
		}
		List<ArchitectureGroupDrawing> groups = ArchitectureLayoutStep.groups(document, (String id) => at(positions!, id), padding, iconSize, architecture.fontSize ?? 16.0, font, context);
		ArchitectureBox bounds = ArchitectureLayoutStep.bounds(edges, services, junctions, groups);
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.x - padding, bounds.y - padding, bounds.width + (2.0 * padding), bounds.height + (2.0 * padding));
		bool? t6740_p;
		return ArchitectureLayout(viewBox.width, (((t6740_p = architecture.useMaxWidth) != null) && (t6740_p! == false)) ? viewBox.height : null, viewBox, edges, services, junctions, groups, fontSize);
	}

	static (Map<String, (double, double)>, Map<String, (double, double)>) layOut(ArchitectureDocument document, DiagramRenderContext context, double padding, double iconSize) {
		Set<String> parents = <String>{};
		List<ArchitectureGroup> t6741_l = document.groups;
		int t6742_n = t6741_l.length;
		for (int t6743_i = 0; t6743_i < t6742_n; t6743_i++) {
			ArchitectureGroup group = t6741_l[t6743_i];
			{
				String? parent = null;
				if ((parent = group.parent) != null) {
					parents.add(parent!);
				}
			}
		}
		List<ArchitectureService> t6745_l = document.services;
		int t6746_n = t6745_l.length;
		for (int t6747_i = 0; t6747_i < t6746_n; t6747_i++) {
			ArchitectureService service = t6745_l[t6747_i];
			{
				String? parent = null;
				if ((parent = service.parent) != null) {
					parents.add(parent!);
				}
			}
		}
		List<ArchitectureJunction> t6749_l = document.junctions;
		int t6750_n = t6749_l.length;
		for (int t6751_i = 0; t6751_i < t6750_n; t6751_i++) {
			ArchitectureJunction junction = t6749_l[t6751_i];
			{
				String? parent = null;
				if ((parent = junction.parent) != null) {
					parents.add(parent!);
				}
			}
		}
		List<FcoseNode> nodes = <FcoseNode>[];
		Map<String, String?> parentOf = <String, String?>{};
		double cssPadding = padding.truncateToDouble();
		double emptyGroupSize = 30.0 + (2.0 * padding);
		List<ArchitectureGroup> t6753_l = document.groups;
		int t6754_n = t6753_l.length;
		for (int t6755_i = 0; t6755_i < t6754_n; t6755_i++) {
			ArchitectureGroup group = t6753_l[t6755_i];
			{
				nodes.add(FcoseNode(group.id, group.parent, emptyGroupSize, 0.0, 0.0, emptyGroupSize, cssPadding.isFinite ? cssPadding : 0.0));
				parentOf[group.id] = group.parent;
			}
		}
		List<ArchitectureService> t6756_l = document.services;
		int t6757_n = t6756_l.length;
		for (int t6758_i = 0; t6758_i < t6757_n; t6758_i++) {
			ArchitectureService service = t6756_l[t6758_i];
			{
				nodes.add(FcoseNode(service.id, service.parent, iconSize, 0.0, 0.0, null, 0.0));
				parentOf[service.id] = service.parent;
			}
		}
		List<ArchitectureJunction> t6759_l = document.junctions;
		int t6760_n = t6759_l.length;
		for (int t6761_i = 0; t6761_i < t6760_n; t6761_i++) {
			ArchitectureJunction junction = t6759_l[t6761_i];
			{
				nodes.add(FcoseNode(junction.id, junction.parent, iconSize, 0.0, 0.0, null, 0.0));
				parentOf[junction.id] = junction.parent;
			}
		}
		Map<String, (double, double)> first = <String, (double, double)>{};
		if (nodes.length == 0) {
			return (first, first);
		}
		ArchitectureDiagramConfig architecture = context.config.architecture;
		double multiplier = architecture.idealEdgeLengthMultiplier ?? 1.5;
		double elasticity = architecture.edgeElasticity ?? 0.45;
		List<FcoseEdge> edges = <FcoseEdge>[];
		List<ArchitectureEdge> t6762_l = document.edges;
		int t6763_n = t6762_l.length;
		for (int t6764_i = 0; t6764_i < t6763_n; t6764_i++) {
			ArchitectureEdge e = t6762_l[t6764_i];
			{
				(double, double) t6765_t = FcoseLayout.mermaidEdge(parentOf[e.lhsId], parentOf[e.rhsId], iconSize, multiplier, elasticity);
				double ideal = t6765_t.$1;
				double edgeElasticity = t6765_t.$2;
				edges.add(FcoseEdge.ofStringStringDoubleDouble(e.lhsId, e.rhsId, ideal, edgeElasticity));
			}
		}
		FcoseConstraints constraints = ArchitectureConstraints.of(document, multiplier * iconSize);
		FcoseLayoutOptions options = FcoseLayoutOptions();
		options.randomize = architecture.randomize ?? false;
		options.nodeSeparation = architecture.nodeSeparation ?? 75.0;
		options.numIter = architecture.numIter ?? 2500.0;
		double seed = architecture.seed ?? 1.0;
		LayoutCheck check = context.layoutCheck();
		check.nodesAfterNormalize(nodes.length);
		List<FcoseCenter?> firstRun = ArchitectureLayoutStep.runFcoseGraphFcoseConstraintsFcoseLayoutOptionsDoubleLayoutCheck(FcoseGraph(nodes, edges), constraints, options, seed, check);
		Map<String, (double, double)> second = <String, (double, double)>{};
		for (int i = 0; i < nodes.length; i++) {
			if (!parents.contains(nodes[i].id)) {
				FcoseCenter center = firstRun[i]!;
				first[nodes[i].id] = (center.x, center.y);
			}
		}
		List<FcoseNode> secondStart = <FcoseNode>[];
		for (int i = 0; i < nodes.length; i++) {
			FcoseNode t6766_new = nodes[i].copy();
			t6766_new.x = firstRun[i]!.x;
			t6766_new.y = firstRun[i]!.y;
			secondStart.add(t6766_new);
		}
		List<FcoseCenter?> secondRun = ArchitectureLayoutStep.runFcoseGraphFcoseConstraintsFcoseLayoutOptionsDoubleLayoutCheck(FcoseGraph(secondStart, edges), constraints, options, seed, check);
		for (int i = 0; i < nodes.length; i++) {
			if (!parents.contains(nodes[i].id)) {
				FcoseCenter center = secondRun[i]!;
				second[nodes[i].id] = (center.x, center.y);
			}
		}
		return (first, second);
	}

	static List<FcoseCenter?> runFcoseGraphFcoseConstraintsFcoseLayoutOptionsDoubleLayoutCheck(FcoseGraph graph, FcoseConstraints constraints, FcoseLayoutOptions options, double seed, LayoutCheck check) {
		double Function() random = FcoseSpectral.mermaidRandom(seed) ?? FcoseSpectral.mermaidRandom(1.0)!;
		try {
			return FcoseLayout.run(graph, constraints, options, random, 0.0, 0.0, check);
		} catch (t6767_e) {
			if (t6767_e is FcoseException) {
				FcoseException e = t6767_e;
				String message = e.message.contains("Invalid array length") ? "Architecture layout failed: a declared `align row|column` directive likely contradicts the edge directions, or two declared alignments overlap on a shared node. Check that the order of members in each `align` chain is consistent with the edges between them, and that no node appears in two `align` directives along the same axis." : e.message;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, 0, 0));
			} else {
				rethrow;
			}
		}
	}

	static (double, double) segmentWeights(ArchitectureEdge edge, (double, double) source, (double, double) target, double size) {
		double weight = 0.0;
		double distance = 0.5;
		if ((source.$1 == target.$1) || (source.$2 == target.$2)) {
			return (weight, distance);
		}
		(double, double) t6768_t = ArchitectureLayoutStep.endpoint(source, edge.lhsDir, size);
		double sX = t6768_t.$1;
		double sY = t6768_t.$2;
		(double, double) t6769_t = ArchitectureLayoutStep.endpoint(target, edge.rhsDir, size);
		double tX = t6769_t.$1;
		double tY = t6769_t.$2;
		(double, double) t6770_t = ArchitectureConstraints.isX(edge.lhsDir) ? (tX, sY) : (sX, tY);
		double pointX = t6770_t.$1;
		double pointY = t6770_t.$2;
		double d = ((pointY - sY) + (((sX - pointX) * (sY - tY)) / (sX - tX))) / math.sqrt(1.0 + JsMath.pow((sY - tY) / (sX - tX), 2.0));
		double w = math.sqrt((JsMath.pow(pointY - sY, 2.0) + JsMath.pow(pointX - sX, 2.0)) - JsMath.pow(d, 2.0));
		double distAB = math.sqrt(JsMath.pow(tX - sX, 2.0) + JsMath.pow(tY - sY, 2.0));
		w /= distAB;
		double delta1 = ArchitectureLayoutStep.sign(((tX - sX) * (pointY - sY)) - ((tY - sY) * (pointX - sX)));
		double delta2 = ArchitectureLayoutStep.sign(((tX - sX) * (pointX - sX)) + ((tY - sY) * (pointY - sY)));
		d = d.abs() * delta1;
		w *= delta2;
		return (w.isFinite ? w : weight, d.isFinite ? d : distance);
	}

	static double sign(double value) {
		return (value >= 0.0) ? 1.0 : ((value < 0.0) ? (-1.0) : value);
	}

	static (double, double) endpoint((double, double) center, int direction, double size) {
		return (direction == 0) ? (center.$1, center.$2 + (0.5 * size)) : ((direction == 1) ? (center.$1 + size, center.$2 + (0.5 * size)) : ((direction == 2) ? (center.$1 + (0.5 * size), center.$2) : (center.$1 + (0.5 * size), center.$2 + size)));
	}

	static ArchitectureEdgeDrawing edge(ArchitectureEdge edge, (double, double) source, (double, double) target, double weight, double distance, double padding, double iconSize, Set<String> junctions, FlowchartFont font) {
		int sourceDir = edge.lhsDir;
		int targetDir = edge.rhsDir;
		(double, double) t6772_t = ArchitectureLayoutStep.endpoint(source, sourceDir, iconSize);
		double startX = t6772_t.$1;
		double startY = t6772_t.$2;
		(double, double) t6773_t = ArchitectureLayoutStep.endpoint(target, targetDir, iconSize);
		double endX = t6773_t.$1;
		double endY = t6773_t.$2;
		double midX;
		double midY;
		if (ArchitectureConstraints.isX(sourceDir) != ArchitectureConstraints.isX(targetDir)) {
			double dx = endX - startX;
			double dy = endY - startY;
			double length = math.sqrt((dx * dx) + (dy * dy));
			midX = ((startX * (1.0 - weight)) + (endX * weight)) + (((-dy) / length) * distance);
			midY = ((startY * (1.0 - weight)) + (endY * weight)) + ((dx / length) * distance);
			if ((!midX.isFinite) || (!midY.isFinite)) {
				double t6774_d = (startX + endX) / 2.0;
				double t6775_d = (startY + endY) / 2.0;
				midX = t6774_d;
				midY = t6775_d;
			}
		} else {
			midX = (((startX + endX) + startX) + endX) / 4.0;
			midY = (((startY + endY) + startY) + endY) / 4.0;
		}
		double halfIconSize = iconSize / 2.0;
		double groupEdgeShift = padding + 4.0;
		if (edge.lhsGroup) {
			if (ArchitectureConstraints.isX(sourceDir)) {
				startX += (sourceDir == 0) ? (-groupEdgeShift) : groupEdgeShift;
			} else {
				startY += (sourceDir == 2) ? (-groupEdgeShift) : (groupEdgeShift + 18.0);
			}
		}
		if (edge.rhsGroup) {
			if (ArchitectureConstraints.isX(targetDir)) {
				endX += (targetDir == 0) ? (-groupEdgeShift) : groupEdgeShift;
			} else {
				endY += (targetDir == 2) ? (-groupEdgeShift) : (groupEdgeShift + 18.0);
			}
		}
		if ((!edge.lhsGroup) && junctions.contains(edge.lhsId)) {
			if (ArchitectureConstraints.isX(sourceDir)) {
				startX += (sourceDir == 0) ? halfIconSize : (-halfIconSize);
			} else {
				startY += (sourceDir == 2) ? halfIconSize : (-halfIconSize);
			}
		}
		if ((!edge.rhsGroup) && junctions.contains(edge.rhsId)) {
			if (ArchitectureConstraints.isX(targetDir)) {
				endX += (targetDir == 0) ? halfIconSize : (-halfIconSize);
			} else {
				endY += (targetDir == 2) ? halfIconSize : (-halfIconSize);
			}
		}
		double arrowSize = iconSize / 6.0;
		ArchitectureArrow? sourceArrow = edge.lhsInto ? ArchitectureLayoutStep.arrow(sourceDir, startX, startY, arrowSize) : null;
		ArchitectureArrow? targetArrow = edge.rhsInto ? ArchitectureLayoutStep.arrow(targetDir, endX, endY, arrowSize) : null;
		ArchitectureLabel? label = null;
		if (!((edge.title ?? "").isEmpty)) {
			label = ArchitectureLayoutStep.edgeLabel(edge.title!, sourceDir, targetDir, (startX, startY), (midX, midY), (endX, endY), font);
		}
		return ArchitectureEdgeDrawing(edge.lhsId, edge.rhsId, ArchitecturePoint.ofDoubleDouble(startX, startY), ArchitecturePoint.ofDoubleDouble(midX, midY), ArchitecturePoint.ofDoubleDouble(endX, endY), sourceArrow, targetArrow, label);
	}

	static ArchitectureArrow arrow(int direction, double x, double y, double size) {
		double shift(double orig) => ((direction == 0) || (direction == 2)) ? ((orig - size) + 2.0) : (orig - 2.0);
		double half = size / 2.0;
		double xShift = ArchitectureConstraints.isX(direction) ? shift(x) : (x - half);
		double yShift = ArchitectureConstraints.isX(direction) ? (y - half) : shift(y);
		String s = ArchitectureLayoutStep.n(size);
		String h = ArchitectureLayoutStep.n(size / 2.0);
		String points = (direction == 0) ? "${s},${h} 0,${s} 0,0" : ((direction == 1) ? "0,${h} ${s},0 ${s},${s}" : ((direction == 2) ? "0,0 ${s},0 ${h},${s}" : "${h},0 ${s},${s} 0,${s}"));
		return ArchitectureArrow.ofStringDoubleDoubleDouble(points, xShift, yShift, size);
	}

	static ArchitectureLabel edgeLabel(String title, int sourceDir, int targetDir, (double, double) start, (double, double) mid, (double, double) end, FlowchartFont font) {
		bool bent = ArchitectureConstraints.isX(sourceDir) != ArchitectureConstraints.isX(targetDir);
		bool horizontal = (!bent) && ArchitectureConstraints.isX(sourceDir);
		double width = bent ? ((start.$1 - end.$1).abs() / 2.0) : (horizontal ? (start.$1 - end.$1).abs() : ((start.$2 - end.$2).abs() / 1.5));
		FlowchartLabelBox text = ArchitectureLayoutStep.measure(title, font, width);
		double middleShift = ArchitectureLayoutStep.middleShift(font);
		ArchitectureBox local = ArchitectureBox.ofDoubleDoubleDoubleDouble(text.x, text.y + middleShift, text.width, text.height);
		if (horizontal) {
			return ArchitectureLabel(text, "translate(${ArchitectureLayoutStep.n(mid.$1)}, ${ArchitectureLayoutStep.n(mid.$2)})", "middle", "middle", ArchitectureLayoutStep.translate(local, mid.$1, mid.$2));
		}
		if (!bent) {
			return ArchitectureLabel(text, "translate(${ArchitectureLayoutStep.n(mid.$1)}, ${ArchitectureLayoutStep.n(mid.$2)}) rotate(-90)", "middle", "middle", ArchitectureLayoutStep.translate(ArchitectureLayoutStep.rotate(local, -90.0, 0.0, 0.0), mid.$1, mid.$2));
		}
		String pair = "${String.fromCharCode(ArchitectureConstraints.letter(sourceDir))}${String.fromCharCode(ArchitectureConstraints.letter(targetDir))}";
		(int, int) t6776_t = ((pair == "LT") || (pair == "TL")) ? (1, 1) : (((pair == "BL") || (pair == "LB")) ? (1, -1) : (((pair == "BR") || (pair == "RB")) ? (-1, -1) : (-1, 1)));
		int x = t6776_t.$1;
		int y = t6776_t.$2;
		int angle = (((-1) * x) * y) * 45;
		ArchitectureBox alphabetic = ArchitectureBox.ofDoubleDoubleDoubleDouble(text.x, text.y, text.width, text.height);
		ArchitectureBox turned = ArchitectureLayoutStep.rotate(alphabetic, angle.toDouble(), 0.0, 0.0);
		double originalHeight = local.height;
		double dx = mid.$1 + (((x.toDouble()) * turned.width) / 2.0);
		double dy = (mid.$2 - (originalHeight / 2.0)) + (((y.toDouble()) * turned.height) / 2.0);
		ArchitectureBox box = ArchitectureLayoutStep.translate(ArchitectureLayoutStep.rotate(alphabetic, angle.toDouble(), 0.0, originalHeight / 2.0), dx, dy);
		String transform = "translate(${ArchitectureLayoutStep.n(mid.$1)}, ${ArchitectureLayoutStep.n(mid.$2 - (originalHeight / 2.0))}) translate(${ArchitectureLayoutStep.n(((x.toDouble()) * turned.width) / 2.0)}, ${ArchitectureLayoutStep.n(((y.toDouble()) * turned.height) / 2.0)}) rotate(${ArchitectureLayoutStep.n(angle.toDouble())}, 0, ${ArchitectureLayoutStep.n(originalHeight / 2.0)})";
		return ArchitectureLabel(text, transform, "auto", "middle", box);
	}

	static ArchitectureServiceDrawing service(ArchitectureService service, (double, double) at, double iconSize, FlowchartFont font, DiagramRenderContext context) {
		ArchitectureBox box = ArchitectureBox.ofDoubleDoubleDoubleDouble(at.$1, at.$2, iconSize, iconSize);
		ArchitectureLabel? title = null;
		if (!((service.title ?? "").isEmpty)) {
			FlowchartLabelBox text = ArchitectureLayoutStep.measure(service.title!, font, iconSize * 1.5);
			ArchitectureBox local = ArchitectureBox.ofDoubleDoubleDoubleDouble(text.x, text.y + ArchitectureLayoutStep.middleShift(font), text.width, text.height);
			ArchitectureBox labelBox = ArchitectureLayoutStep.translate(local, at.$1 + (iconSize / 2.0), at.$2 + iconSize);
			title = ArchitectureLabel(text, "translate(${ArchitectureLayoutStep.n(iconSize / 2.0)}, ${ArchitectureLayoutStep.n(iconSize)})", "middle", "middle", labelBox);
			if (text.hasText) {
				box = box.union(labelBox);
			}
		}
		MermaidIcon? icon = null;
		ArchitectureIconText? iconText = null;
		if (!((service.icon ?? "").isEmpty)) {
			icon = ArchitectureLayoutStep.icon(service.icon!, "service", service.id, context);
		} else if (!((service.iconText ?? "").isEmpty)) {
			icon = ArchitectureLayoutStep.icon("blank", "service", service.id, context);
			iconText = ArchitectureLayoutStep.iconText(service.iconText!, iconSize, font);
		}
		return ArchitectureServiceDrawing(service.id, at.$1, at.$2, iconSize, icon, iconText, title, box);
	}

	static ArchitectureIconText iconText(String text, double iconSize, FlowchartFont font) {
		String html = StringReplace.replaceStringCharChar(StringReplace.replaceStringCharChar(text, 10, 32), 13, 32);
		FlowchartLabelBox measured = FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(html, 0), font, iconSize - 2.0, 0.0, false);
		int clamp = math.max(0, ((iconSize - 2.0) / font.size).floorToDouble().toInt());
		int kept = math.min(clamp, measured.lines.length);
		List<String> lines = <String>[];
		for (int i = 0; i < kept; i++) {
			List<LabelRun> runs = measured.lines[i];
			List<String?> texts = List<String?>.filled(runs.length, null);
			for (int j = 0; j < texts.length; j++) {
				texts[j] = runs[j].text;
			}
			lines.add(StringJoin.joinStringStringArray("", texts));
		}
		TextMetrics metrics = font.metrics("");
		double lineHeight = metrics.ascent + metrics.descent;
		double top = (iconSize - ((lines.length.toDouble()) * lineHeight)) / 2.0;
		return ArchitectureIconText(lines, 1.0 + (measured.width / 2.0), top + metrics.ascent, lineHeight, font.size);
	}

	static MermaidIcon icon(String name, String kind, String id, DiagramRenderContext context) {
		(String, String) t6777_t = IconRegistry.split(name) ?? ("mermaid-architecture", name);
		String? prefix = t6777_t.$1;
		String? icon = t6777_t.$2;
		MermaidIcon? found = context.icons.getIcon("${prefix!}:${icon!}") ?? ((prefix! == "mermaid-architecture") ? MermaidIcons.architecture.getIcon(icon!) : null);
		if (found != null) {
			return found!;
		}
		context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The icon '${name}' of ${kind} '${id}' is in no registered icon pack, so it is drawn as mermaid's unknown icon.", 0, 0));
		return MermaidIcons.unknown;
	}

	static List<ArchitectureGroupDrawing> groups(ArchitectureDocument document, (double, double) Function(String) at, double padding, double iconSize, double cytoscapeFontSize, FlowchartFont font, DiagramRenderContext context) {
		Map<String, List<String>> children = <String, List<String>>{};
		void addChild(String? parent, String child) {
			if (parent == null) {
				return;
			}
			List<List<String>?> list = List<List<String>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<String>>(children, parent!, list, null))) {
				list[0] = <String>[];
				children[parent!] = list[0]!;
			}
			list[0]!.add(child);
		}
		List<ArchitectureGroup> t6778_l = document.groups;
		int t6779_n = t6778_l.length;
		for (int t6780_i = 0; t6780_i < t6779_n; t6780_i++) {
			ArchitectureGroup group = t6778_l[t6780_i];
			{
				addChild(group.parent, group.id);
			}
		}
		List<ArchitectureService> t6781_l = document.services;
		int t6782_n = t6781_l.length;
		for (int t6783_i = 0; t6783_i < t6782_n; t6783_i++) {
			ArchitectureService service = t6781_l[t6783_i];
			{
				addChild(service.parent, service.id);
			}
		}
		List<ArchitectureJunction> t6784_l = document.junctions;
		int t6785_n = t6784_l.length;
		for (int t6786_i = 0; t6786_i < t6785_n; t6786_i++) {
			ArchitectureJunction junction = t6784_l[t6786_i];
			{
				addChild(junction.parent, junction.id);
			}
		}
		Map<String, ArchitectureService> services = <String, ArchitectureService>{};
		List<ArchitectureService> t6787_l = document.services;
		int t6788_n = t6787_l.length;
		for (int t6789_i = 0; t6789_i < t6788_n; t6789_i++) {
			ArchitectureService service = t6787_l[t6789_i];
			{
				dictionaryAdd(services, service.id, service);
			}
		}
		Set<String> groupIds = <String>{};
		List<ArchitectureGroup> t6790_l = document.groups;
		int t6791_n = t6790_l.length;
		for (int t6792_i = 0; t6792_i < t6791_n; t6792_i++) {
			ArchitectureGroup group = t6790_l[t6792_i];
			{
				groupIds.add(group.id);
			}
		}
		double halfIconSize = iconSize / 2.0;
		Map<String, ArchitectureBox> boxes = <String, ArchitectureBox>{};
		ArchitectureBox boxFn(String id) {
			List<ArchitectureBox?> known = List<ArchitectureBox?>.filled(1, null);
			if (dictionaryTryGetValue<String, ArchitectureBox>(boxes, id, known, ArchitectureBox())) {
				return known[0]!;
			}
			context.checkpoint.check(0, 0);
			ArchitectureBox box = ArchitectureBox();
			(double, double) t6793_t = at(id);
			double x = t6793_t.$1;
			double y = t6793_t.$2;
			if (groupIds.contains(id)) {
				List<List<String>?> list = List<List<String>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<String>>(children, id, list, null)) {
					ArchitectureBox inner = boxFn(list[0]![0]);
					for (int i = 1; i < list[0]!.length; i++) {
						inner = inner.union(boxFn(list[0]![i]));
					}
					box = ArchitectureLayoutStep.expand(inner, (padding + 0.5) + 1.0);
				} else {
					double size = 30.0 + (2.0 * padding);
					box = ArchitectureLayoutStep.expand(ArchitectureBox.ofDoubleDoubleDoubleDouble(x - (size / 2.0), y - (size / 2.0), size, size), 1.0);
				}
			} else {
				box = ArchitectureBox.ofDoubleDoubleDoubleDouble(x - halfIconSize, y - halfIconSize, iconSize, iconSize);
				List<ArchitectureService?> service = List<ArchitectureService?>.filled(1, null);
				if ((dictionaryTryGetValue<String, ArchitectureService>(services, id, service, null)) && (!((service[0]!.title ?? "").isEmpty))) {
					List<String?> lines = service[0]!.title!.split(String.fromCharCode(10));
					double width = 0.0;
					List<String?> t6794_a = lines;
					int t6795_o = 0;
					int t6796_n = lines.length;
					for (int t6797_i = 0; t6797_i < t6796_n; t6797_i++) {
						String line = t6794_a[t6795_o + t6797_i]!;
						{
							width = math.max(width, context.textMeasurer.measure(chars(line), 0, line.length, FontSpec.ofStringDoubleIntFontStyle("Helvetica", cytoscapeFontSize, 400, 0)).width.ceilToDouble());
						}
					}
					double height = cytoscapeFontSize * (lines.length.toDouble());
					double labelY = y + halfIconSize;
					box = box.union(ArchitectureBox.fromEdges((x - (width / 2.0)) - 2.0, labelY - 2.0, (x + (width / 2.0)) + 2.0, ((labelY + height) + 2.0) - 1.0));
				}
				box = ArchitectureLayoutStep.expand(box, 1.0);
			}
			boxes[id] = box;
			return box;
		}
		double groupIconSize = padding * 0.75;
		double fontSize = cytoscapeFontSize;
		List<ArchitectureGroupDrawing> drawings = <ArchitectureGroupDrawing>[];
		List<ArchitectureGroup> t6798_l = document.groups;
		int t6799_n = t6798_l.length;
		for (int t6800_i = 0; t6800_i < t6799_n; t6800_i++) {
			ArchitectureGroup group = t6798_l[t6800_i];
			{
				ArchitectureBox box = boxFn(group.id);
				double shiftedX1 = box.x;
				double shiftedY1 = box.y;
				MermaidIcon? icon = null;
				double iconX = (shiftedX1 + halfIconSize) + 1.0;
				double iconY = (shiftedY1 + halfIconSize) + 1.0;
				if (!((group.icon ?? "").isEmpty)) {
					icon = ArchitectureLayoutStep.icon(group.icon!, "group", group.id, context);
					shiftedX1 += groupIconSize;
					shiftedY1 += ((fontSize / 2.0) - 1.0) - 2.0;
				}
				ArchitectureLabel? title = null;
				if (!((group.title ?? "").isEmpty)) {
					FlowchartLabelBox text = ArchitectureLayoutStep.measure(group.title!, font, box.width);
					double x = (shiftedX1 + halfIconSize) + 4.0;
					double y = (shiftedY1 + halfIconSize) + 2.0;
					ArchitectureBox local = ArchitectureBox.ofDoubleDoubleDoubleDouble(0.0, text.y, text.width, text.height);
					title = ArchitectureLabel(text, "translate(${ArchitectureLayoutStep.n(x)}, ${ArchitectureLayoutStep.n(y)})", "start", "start", ArchitectureLayoutStep.translate(local, x, y));
				}
				ArchitectureBox t6801_new = box.copy();
				t6801_new.x = box.x + halfIconSize;
				t6801_new.y = box.y + halfIconSize;
				drawings.add(ArchitectureGroupDrawing(group.id, t6801_new, icon, iconX, iconY, groupIconSize, title));
			}
		}
		return drawings;
	}

	static ArchitectureBox bounds(List<ArchitectureEdgeDrawing> edges, List<ArchitectureServiceDrawing> services, List<ArchitectureJunctionDrawing> junctions, List<ArchitectureGroupDrawing> groups) {
		ArchitectureBox? bounds = null;
		void add(ArchitectureBox box) {
			ArchitectureBox? t6802_p;
			bounds = ((t6802_p = bounds) != null) ? t6802_p!.union(box) : box;
		}
		List<ArchitectureEdgeDrawing> t6803_l = edges;
		int t6804_n = t6803_l.length;
		for (int t6805_i = 0; t6805_i < t6804_n; t6805_i++) {
			ArchitectureEdgeDrawing edge = t6803_l[t6805_i];
			{
				add(edge.box);
				List<ArchitectureArrow?> t6806_a = <ArchitectureArrow?>[edge.sourceArrow, edge.targetArrow];
				int t6807_o = 0;
				int t6808_n = 2;
				for (int t6809_i = 0; t6809_i < t6808_n; t6809_i++) {
					ArchitectureArrow? arrow = t6806_a[t6807_o + t6809_i];
					{
						if (arrow != null) {
							add(ArchitectureBox.ofDoubleDoubleDoubleDouble(arrow!.x, arrow!.y, arrow!.size, arrow!.size));
						}
					}
				}
				ArchitectureLabel? label = null;
				if (((label = edge.label) != null) && label!.text.hasText) {
					add(label!.box);
				}
			}
		}
		List<ArchitectureServiceDrawing> t6811_l = services;
		int t6812_n = t6811_l.length;
		for (int t6813_i = 0; t6813_i < t6812_n; t6813_i++) {
			ArchitectureServiceDrawing service = t6811_l[t6813_i];
			{
				add(service.box);
			}
		}
		List<ArchitectureJunctionDrawing> t6814_l = junctions;
		int t6815_n = t6814_l.length;
		for (int t6816_i = 0; t6816_i < t6815_n; t6816_i++) {
			ArchitectureJunctionDrawing junction = t6814_l[t6816_i];
			{
				add(junction.box);
			}
		}
		List<ArchitectureGroupDrawing> t6817_l = groups;
		int t6818_n = t6817_l.length;
		for (int t6819_i = 0; t6819_i < t6818_n; t6819_i++) {
			ArchitectureGroupDrawing group = t6817_l[t6819_i];
			{
				add(group.box);
				if (group.icon != null) {
					add(ArchitectureBox.ofDoubleDoubleDoubleDouble(group.iconX, group.iconY, group.iconSize, group.iconSize));
				}
				ArchitectureLabel? title = null;
				if (((title = group.title) != null) && title!.text.hasText) {
					add(title!.box);
				}
			}
		}
		return bounds ?? (ArchitectureBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0));
	}

	static FlowchartLabelBox measure(String text, FlowchartFont font, double width) {
		return FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(text, 2), font, width, 0.0, false);
	}

	static double middleShift(FlowchartFont font) {
		TextMetrics metrics = font.metrics("x");
		return (metrics.xHeight > 0.0) ? (metrics.xHeight / 2.0) : (font.size / 4.0);
	}

	static ArchitectureBox expand(ArchitectureBox box, double by) {
		return ArchitectureBox.ofDoubleDoubleDoubleDouble(box.x - by, box.y - by, box.width + (2.0 * by), box.height + (2.0 * by));
	}

	static ArchitectureBox translate(ArchitectureBox box, double x, double y) {
		ArchitectureBox t6821_new = box.copy();
		t6821_new.x = box.x + x;
		t6821_new.y = box.y + y;
		return t6821_new;
	}

	static ArchitectureBox rotate(ArchitectureBox box, double degrees, double cx, double cy) {
		double radians = (degrees * 3.141592653589793) / 180.0;
		double cos = JsMath.cos(radians);
		double sin = JsMath.sin(radians);
		double x1 = double.infinity;
		double y1 = double.infinity;
		double x2 = double.negativeInfinity;
		double y2 = double.negativeInfinity;
		List<(double, double)?> t6822_a = <(double, double)?>[(box.x, box.y), (box.right, box.y), (box.x, box.bottom), (box.right, box.bottom)];
		int t6823_o = 0;
		int t6824_n = 4;
		for (int t6825_i = 0; t6825_i < t6824_n; t6825_i++) {
			(double, double) t6826_e = t6822_a[t6823_o + t6825_i]!;
			double corner_1 = t6826_e.$1;
			double corner_2 = t6826_e.$2;
			{
				double px = corner_1;
				double py = corner_2;
				double x = (cx + ((px - cx) * cos)) - ((py - cy) * sin);
				double y = (cy + ((px - cx) * sin)) + ((py - cy) * cos);
				double t6827_d = math.min(x1, x);
				double t6828_d = math.min(y1, y);
				double t6829_d = math.max(x2, x);
				double t6830_d = math.max(y2, y);
				x1 = t6827_d;
				y1 = t6828_d;
				x2 = t6829_d;
				y2 = t6830_d;
			}
		}
		return ArchitectureBox.fromEdges(x1, y1, x2, y2);
	}

	static double finite(double value) {
		return value.isNaN ? 0.0 : value;
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}

	static String? themeString(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		int t6833_s = 0;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? (((t6833_s = value[0]!.kind) == 3) ? value[0]!.string : ((t6833_s == 2) ? JsNumber.toString_(value[0]!.number) : null)) : null;
	}

	static double? parseFontSize(String? text) {
		if (text == null) {
			return null;
		}
		Uint16List t6834_a = chars(text!);
		int t6835_p = CharSpan.trimCharSpan(t6834_a, 0, text!.length);
		int t6836_o = t6835_p ~/ 67108864;
		int t6837_n = t6835_p % 67108864;
		Uint16List span_a = t6834_a;
		int span_o = t6836_o;
		int span_n = t6837_n;
		int end = 0;
		while ((end < span_n) && (CharIsAscii.isAsciiDigit(span_a[span_o + end]) || (span_a[span_o + end] == 46))) {
			end++;
		}
		Float64List value = Float64List(1);
		return ((end > 0) && (doubleTryParseSpan(span_a, span_o, end, 167, value))) ? value[0] : null;
	}
}
