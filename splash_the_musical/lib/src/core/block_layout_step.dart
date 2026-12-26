// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockLayoutStep {
	static const String DiagramType = "block";
	static const String GroupClass = "block";

	static BlockLayout run(BlockDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		BlockDb db = BlockDb.from(document);
		double padding = config.block.padding ?? 8.0;
		double nodePadding = config.block.padding ?? 0.0;
		List<FlowchartClass>? classes = null;
		for (final BlockDbClass definition in db.classes.values) {
			{
				classes = classes ?? (<FlowchartClass>[]);
				FlowchartClass flowchartClass = FlowchartClass(definition.id);
				flowchartClass.styles = definition.styles;
				classes!.add(flowchartClass);
			}
		}
		BlockDbClass? group = db.classes["block"];
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "block", context.textMeasurer, classes, (double.infinity, 0.0), context.checkpoint);
		measure.labelGroupBoxed = (group != null) && group!.styles.any(FlowchartMeasure.boxesInline);
		measure.edgeLabelPaddingX = (group == null) ? 0.0 : (FlowchartMeasure.inlineInset(group!.styles) / 2.0);
		List<BlockDbBlock> blocks = BlockLayoutStep.preOrder(db.blocks);
		Map<BlockDbBlock, FlowNode> nodes = <BlockDbBlock, FlowNode>{};
		List<BlockDbBlock> t7242_l = blocks;
		int t7243_n = t7242_l.length;
		for (int t7244_i = 0; t7244_i < t7243_n; t7244_i++) {
			BlockDbBlock block = t7242_l[t7244_i];
			{
				context.checkpoint.check(0, 0);
				if (block.type == "group") {
					continue;
				}
				FlowNode node = BlockLayoutStep.node(block, db, nodePadding);
				nodes[block] = node;
				BlockLayoutStep.draw(measure, node, block, null, false);
				BlockDbBlock? registered = null;
				if ((registered = db.block(block.id)) != null) {
					registered!.size = BlockSize(node.width, node.height);
				}
			}
		}
		Checkpoint checkpoint = context.checkpoint;
		BlockLayoutStep.setBlockSizes(db.root, 0.0, 0.0, padding, checkpoint);
		BlockLayoutStep.layoutBlocks(db.root, padding, checkpoint);
		FlowchartDrawing drawing = FlowchartDrawing();
		Map<BlockDbBlock, FlowNode> drawn = <BlockDbBlock, FlowNode>{};
		List<BlockDbBlock> t7246_l = blocks;
		int t7247_n = t7246_l.length;
		for (int t7248_i = 0; t7248_i < t7247_n; t7248_i++) {
			BlockDbBlock block = t7246_l[t7248_i];
			{
				checkpoint.check(0, 0);
				BlockDbBlock? t7249_p;
				if (!(((t7249_p = db.block(block.id)) != null) && (!(t7249_p!.type == "space")))) {
					continue;
				}
				FlowNode node = (nodes[block]) ?? BlockLayoutStep.node(block, db, nodePadding);
				BlockLayoutStep.draw(measure, node, block, block.size, true);
				node.x = (block.size == null) ? 0.0 : block.size!.x;
				node.y = (block.size == null) ? 0.0 : block.size!.y;
				drawn[block] = node;
				String? t7251_p;
				bool own = ((t7251_p = block.type) == "composite") || (t7251_p == "block_arrow");
				(String, String) t7252_t = FlowchartStyles.nodeStyles(own ? (<String>[]) : node.cssCompiledStyles, node.cssStyles);
				String? nodeStyles = t7252_t.$1;
				String? labelStyles = t7252_t.$2;
				FlowchartNodeDrawing t7253_new = FlowchartNodeDrawing();
				t7253_new.id = node.id;
				t7253_new.domId = node.domId;
				t7253_new.classes = (block.type == "composite") ? "node ${node.classes} ${node.classes}" : "node ${node.classes}";
				t7253_new.x = node.x;
				t7253_new.y = node.y;
				t7253_new.geometry = node.geometry;
				t7253_new.label = node.labelBox;
				t7253_new.nodeStyles = nodeStyles!;
				t7253_new.labelStyles = labelStyles!;
				int? t7254_p = null;
				t7253_new.colorId = ((measure.colorSlots > 0) && ((t7254_p = node.colorIndex) != null)) ? "color-${(t7254_p!.remainder(measure.colorSlots)).toString()}" : null;
				drawing.nodes.add(t7253_new);
			}
		}
		FlowchartDiagramConfig flowchart = config.flowchart;
		FlowchartDagre dagre = FlowchartDagre(measure, "block", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		for (int i = 0; i < db.edges.length; i++) {
			checkpoint.check(0, 0);
			BlockDbBlock edge = db.edges[i];
			BlockDbBlock? startBlock = null;
			BlockDbBlock? endBlock = null;
			if (((((edge.start ?? "").isEmpty) || ((edge.end ?? "").isEmpty)) || (!(((startBlock = db.block(edge.start!)) != null) && (startBlock!.size != null)))) || (!(((endBlock = db.block(edge.end!)) != null) && (endBlock!.size != null)))) {
				continue;
			}
			BlockSize start = startBlock!.size!;
			BlockSize end = endBlock!.size!;
			PathPoint middle = PathPoint.ofDoubleDouble(start.x + ((end.x - start.x) / 2.0), start.y + ((end.y - start.y) / 2.0));
			FlowEdge flowEdge = FlowEdge();
			flowEdge.id = "${context.svgId}-${edge.id ?? ""}";
			flowEdge.index = i;
			flowEdge.start = edge.start!;
			flowEdge.end = edge.end!;
			flowEdge.label = edge.label ?? "";
			flowEdge.labelType = 1;
			flowEdge.arrowTypeStart = edge.arrowTypeStart ?? "";
			flowEdge.arrowTypeEnd = edge.arrowTypeEnd ?? "";
			flowEdge.stroke = (edge.thickness == "thick") ? 1 : 0;
			flowEdge.pattern = edge.pattern;
			flowEdge.curve = flowchart.curve;
			flowEdge.classes = "flowchart-link LS-a1 LE-b1";
			flowEdge.points = <PathPoint>[PathPoint.ofDoubleDouble(start.x, start.y), middle, PathPoint.ofDoubleDouble(end.x, end.y)];
			flowEdge.x = middle.x;
			flowEdge.y = middle.y;
			if (flowEdge.label.length > 0) {
				measure.edge(flowEdge);
			}
			drawing.edges.add(dagre.placedEdge(flowEdge, drawn[startBlock!], drawn[endBlock!]));
		}
		if (context.look.separateEdgeLabels) {
			FlowchartLabelSeparation.apply(drawing, context.checkpoint);
		}
		ShapeBounds bounds = drawing.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		double magicFactor = math.max(1.0, ((0.125 * (bounds.width / bounds.height)) + 0.5).floorToDouble());
		double? height = (magicFactor.isFinite && (!(config.block.useMaxWidth ?? false))) ? ((bounds.height + magicFactor) + 10.0) : null;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - 5.0, bounds.minY - 5.0, bounds.width + 10.0, bounds.height + 10.0);
		MermaidValue? variables = null;
		MermaidValue? useGradient = null;
		FlowchartStyle style = FlowchartStyle("block", measure.look, BlockLayoutStep.theme(config, "mainBkg"), BlockLayoutStep.theme(config, "nodeBorder"), BlockLayoutStep.theme(config, "clusterBkg"), BlockLayoutStep.theme(config, "clusterBorder"), BlockLayoutStep.theme(config, "lineColor"), BlockLayoutStep.theme(config, "nodeTextColor") ?? BlockLayoutStep.theme(config, "textColor"), measure.font.size);
		style.theme = config.theme;
		style.edgeLabelBackground = EdgeLabelBackground.of(BlockLayoutStep.theme(config, "edgeLabelBackground"), BlockLayoutStep.theme(config, "edgeLabelBackground"), measure.edgeHtmlLabels, 2);
		style.gradient = (((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && ((useGradient = variables!.getItem("useGradient")) != null)) && PreambleParser.isTruthy(useGradient!)) ? (BlockLayoutStep.theme(config, "gradientStart"), BlockLayoutStep.theme(config, "gradientStop")) : null;
		BlockLayout t7262_new = BlockLayout(bounds.width + 10.0, height, viewBox, drawing, style, BlockStyles.classes(db));
		t7262_new.edgeIdPrefix = "${context.svgId}-";
		return t7262_new;
	}

	static List<BlockDbBlock> preOrder(List<BlockDbBlock> blocks) {
		List<BlockDbBlock> order = <BlockDbBlock>[];
		void walk(List<BlockDbBlock> list) {
			List<BlockDbBlock> t7263_l = list;
			int t7264_n = t7263_l.length;
			for (int t7265_i = 0; t7265_i < t7264_n; t7265_i++) {
				BlockDbBlock block = t7263_l[t7265_i];
				{
					order.add(block);
					List<BlockDbBlock>? children = null;
					if ((children = block.children) != null) {
						walk(children!);
					}
				}
			}
		}
		walk(blocks);
		return order;
	}

	static FlowNode node(BlockDbBlock block, BlockDb db, double padding) {
		List<String>? names = null;
		String classes = "${(((names = block.classes) != null) && (names!.length > 0)) ? StringJoin.joinCharIEnumerable(32, names!) : "default"} flowchart-label";
		List<String> compiled = <String>[];
		List<String> t7269_l = block.classes ?? (<String>[]);
		int t7270_n = t7269_l.length;
		for (int t7271_i = 0; t7271_i < t7270_n; t7271_i++) {
			String name = t7269_l[t7271_i];
			{
				List<BlockDbClass?> definition = List<BlockDbClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, BlockDbClass>(db.classes, name, definition, null)) {
					listAddRange(compiled, definition[0]!.styles);
				}
			}
		}
		String id = block.id ?? "undefined";
		FlowNode t7272_new = FlowNode();
		t7272_new.id = id;
		t7272_new.domId = id;
		t7272_new.label = block.label ?? "";
		t7272_new.labelType = 1;
		t7272_new.shape = BlockLayoutStep.shapeName(block.type);
		t7272_new.padding = (block.type == "composite") ? 0.0 : padding;
		t7272_new.classes = classes;
		t7272_new.cssStyles = block.styles ?? (<String>[]);
		t7272_new.cssCompiledStyles = compiled;
		t7272_new.colorIndex = block.colorIndex;
		return t7272_new;
	}

	static String shapeName(String? type) {
		return (type == "round") ? "roundedRect" : ((type == "composite") ? "composite" : ((type == "diamond") ? "question" : ((type == "hexagon") ? "hexagon" : ((type == "block_arrow") ? "block_arrow" : (((type == "odd") || (type == "rect_left_inv_arrow")) ? "rect_left_inv_arrow" : ((type == "lean_right") ? "lean_right" : ((type == "lean_left") ? "lean_left" : ((type == "trapezoid") ? "trapezoid" : ((type == "inv_trapezoid") ? "inv_trapezoid" : ((type == "circle") ? "circle" : ((type == "stadium") ? "stadium" : ((type == "subroutine") ? "subroutine" : ((type == "cylinder") ? "cylinder" : ((type == "doublecircle") ? "doublecircle" : "squareRect"))))))))))))));
	}

	static void draw(FlowchartMeasure measure, FlowNode node, BlockDbBlock block, BlockSize? size, bool positioned) {
		double t7273_p;
		double? width = ((((size != null) && ((identical(t7273_p = size!.width, t7273_p)) || true)) && (t7273_p != 0.0)) && (!t7273_p.isNaN)) ? t7273_p : null;
		double t7274_p;
		double? height = ((((size != null) && ((identical(t7274_p = size!.height, t7274_p)) || true)) && (t7274_p != 0.0)) && (!t7274_p.isNaN)) ? t7274_p : null;
		String t7275_s;
		ShapeGeometry Function(ShapeNode)? draw = ((t7275_s = node.shape) == "composite") ? ((ShapeNode shape) => BlockShapes.composite(shape, positioned)) : ((t7275_s == "block_arrow") ? ((ShapeNode shape) => BlockShapes.blockArrow(shape, block.directions ?? (<String>[]), positioned, block.widthInColumns ?? 1)) : null);
		measure.node(node, "TB", width, height, draw);
	}

	static void setBlockSizes(BlockDbBlock block, double siblingWidth, double siblingHeight, double padding, Checkpoint checkpoint) {
		checkpoint.check(0, 0);
		if (!BlockLayoutStep.truthy((block.size == null) ? null : block.size!.width)) {
			block.size = BlockSize(siblingWidth, siblingHeight);
		}
		List<BlockDbBlock>? children = null;
		if (!(((children = block.children) != null) && (children!.length > 0))) {
			return;
		}
		List<BlockDbBlock> t7278_l = children!;
		int t7279_n = t7278_l.length;
		for (int t7280_i = 0; t7280_i < t7279_n; t7280_i++) {
			BlockDbBlock child = t7278_l[t7280_i];
			{
				BlockLayoutStep.setBlockSizes(child, 0.0, 0.0, padding, checkpoint);
			}
		}
		(double, double) t7281_t = BlockLayoutStep.maxChildSize(children!);
		double maxWidth = t7281_t.$1;
		double maxHeight = t7281_t.$2;
		List<BlockDbBlock> t7282_l = children!;
		int t7283_n = t7282_l.length;
		for (int t7284_i = 0; t7284_i < t7283_n; t7284_i++) {
			BlockDbBlock child = t7282_l[t7284_i];
			{
				BlockSize? size = null;
				if ((size = child.size) != null) {
					int span = child.widthInColumns ?? 1;
					size!.width = (maxWidth * (span.toDouble())) + (padding * ((span - 1).toDouble()));
					size!.height = maxHeight;
					size!.x = 0.0;
					size!.y = 0.0;
				}
			}
		}
		List<BlockDbBlock> t7286_l = children!;
		int t7287_n = t7286_l.length;
		for (int t7288_i = 0; t7288_i < t7287_n; t7288_i++) {
			BlockDbBlock child = t7286_l[t7288_i];
			{
				BlockLayoutStep.setBlockSizes(child, maxWidth, maxHeight, padding, checkpoint);
			}
		}
		int columns = block.columns ?? (-1);
		int items = 0;
		List<BlockDbBlock> t7289_l = children!;
		int t7290_n = t7289_l.length;
		for (int t7291_i = 0; t7291_i < t7290_n; t7291_i++) {
			BlockDbBlock child = t7289_l[t7291_i];
			{
				items += child.widthInColumns ?? 1;
			}
		}
		int xSize = children!.length;
		if ((columns > 0) && ((columns) < items)) {
			xSize = columns;
		}
		double ySize = ((items.toDouble()) / (xSize.toDouble())).ceilToDouble();
		double width = ((xSize.toDouble()) * (maxWidth + padding)) + padding;
		double height = (ySize * (maxHeight + padding)) + padding;
		if (width < siblingWidth) {
			width = siblingWidth;
			height = siblingHeight;
			double childWidth = ((siblingWidth - ((xSize.toDouble()) * padding)) - padding) / (xSize.toDouble());
			double childHeight = ((siblingHeight - (ySize * padding)) - padding) / ySize;
			List<BlockDbBlock> t7292_l = children!;
			int t7293_n = t7292_l.length;
			for (int t7294_i = 0; t7294_i < t7293_n; t7294_i++) {
				BlockDbBlock child = t7292_l[t7294_i];
				{
					BlockSize? size = null;
					if ((size = child.size) != null) {
						size!.width = childWidth;
						size!.height = childHeight;
						size!.x = 0.0;
						size!.y = 0.0;
					}
				}
			}
		}
		double own = BlockLayoutStep.orZero((block.size == null) ? null : block.size!.width);
		if (width < own) {
			width = own;
			int count = (columns > 0) ? math.min(children!.length, columns) : children!.length;
			if (count > 0) {
				double childWidth = ((width - ((count.toDouble()) * padding)) - padding) / (count.toDouble());
				List<BlockDbBlock> t7296_l = children!;
				int t7297_n = t7296_l.length;
				for (int t7298_i = 0; t7298_i < t7297_n; t7298_i++) {
					BlockDbBlock child = t7296_l[t7298_i];
					{
						BlockSize? size = null;
						if ((size = child.size) != null) {
							size!.width = childWidth;
						}
					}
				}
			}
		}
		block.size = BlockSize(width, height);
	}

	static (double, double) maxChildSize(List<BlockDbBlock> children) {
		double maxWidth = 0.0;
		double maxHeight = 0.0;
		List<BlockDbBlock> t7300_l = children;
		int t7301_n = t7300_l.length;
		for (int t7302_i = 0; t7302_i < t7301_n; t7302_i++) {
			BlockDbBlock child = t7300_l[t7302_i];
			{
				if (child.type == "space") {
					continue;
				}
				double width = (child.size == null) ? 0.0 : child.size!.width;
				double height = (child.size == null) ? 0.0 : child.size!.height;
				double normalized = width / ((child.widthInColumns ?? 1).toDouble());
				if (normalized > maxWidth) {
					maxWidth = normalized;
				}
				if (height > maxHeight) {
					maxHeight = height;
				}
			}
		}
		return (maxWidth, maxHeight);
	}

	static void layoutBlocks(BlockDbBlock block, double padding, Checkpoint checkpoint) {
		checkpoint.check(0, 0);
		int columns = block.columns ?? (-1);
		List<BlockDbBlock>? children = null;
		if (!(((children = block.children) != null) && (children!.length > 0))) {
			return;
		}
		Map<int, double> rowHeights = <int, double>{};
		int position = 0;
		List<BlockDbBlock> t7305_l = children!;
		int t7306_n = t7305_l.length;
		for (int t7307_i = 0; t7307_i < t7306_n; t7307_i++) {
			BlockDbBlock child = t7305_l[t7307_i];
			{
				BlockSize? size = null;
				if ((size = child.size) == null) {
					continue;
				}
				(int, int) t7309_t = BlockLayoutStep.calculateBlockPosition(columns, position);
				int row = t7309_t.$2;
				if (size!.height > (dictionaryGetValueOrDefault<int, double>(rowHeights, row, 0.0))) {
					rowHeights[row] = size!.height;
				}
				position += BlockLayoutStep.filled(child, columns, position);
			}
		}
		Map<int, double> rowOffsets = <int, double>{};
		double offset = 0.0;
		List<int> rows = List<int>.filled(rowHeights.length, 0);
		int t7310_i = 0;
		DictionaryCopyTo.check(rows.length, t7310_i, rowHeights.length);
		for (final int t7311_k in rowHeights.keys) {
			rows[t7310_i] = t7311_k;
			t7310_i++;
		}
		ArraySort.sortLongSpan(rows, 0, rows.length);
		List<int> t7312_a = rows;
		int t7313_o = 0;
		int t7314_n = rows.length;
		for (int t7315_i = 0; t7315_i < t7314_n; t7315_i++) {
			int row = t7312_a[t7313_o + t7315_i];
			{
				rowOffsets[row] = offset;
				offset += (dictionaryGet<int, double>(rowHeights, row)) + padding;
			}
		}
		position = 0;
		double startX = BlockLayoutStep.startX(block, padding);
		int rowAt = 0;
		List<BlockDbBlock> t7316_l = children!;
		int t7317_n = t7316_l.length;
		for (int t7318_i = 0; t7318_i < t7317_n; t7318_i++) {
			BlockDbBlock child = t7316_l[t7318_i];
			{
				BlockSize? size = null;
				if ((size = child.size) == null) {
					continue;
				}
				(int, int) t7320_t = BlockLayoutStep.calculateBlockPosition(columns, position);
				int row = t7320_t.$2;
				if (row != rowAt) {
					rowAt = row;
					startX = BlockLayoutStep.startX(block, padding);
				}
				BlockSize? parent = null;
				if ((parent = block.size) != null) {
					double halfWidth = size!.width / 2.0;
					size!.x = (startX + padding) + halfWidth;
					startX = size!.x + halfWidth;
					Float64List tallest = Float64List(1);
					double rowHeight = (dictionaryTryGetValue<int, double>(rowHeights, row, tallest, 0.0)) ? tallest[0] : size!.height;
					size!.y = (((parent!.y - (parent!.height / 2.0)) + (dictionaryGetValueOrDefault<int, double>(rowOffsets, row, 0.0))) + (rowHeight / 2.0)) + padding;
				}
				if (child.children != null) {
					BlockLayoutStep.layoutBlocks(child, padding, checkpoint);
				}
				position += BlockLayoutStep.filled(child, columns, position);
			}
		}
	}

	static int filled(BlockDbBlock child, int columns, int position) {
		int filled = child.widthInColumns ?? 1;
		return (columns > 0) ? math.min(filled, (columns) - (position.remainder(columns))) : filled;
	}

	static double startX(BlockDbBlock block, double padding) {
		BlockSize? size = null;
		return (((size = block.size) != null) && BlockLayoutStep.truthy(size!.x)) ? (size!.x + BlockLayoutStep.orZero((-size!.width) / 2.0)) : (-padding);
	}

	static (int, int) calculateBlockPosition(int columns, int position) {
		if (columns == 0) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Columns must be an integer !== 0.", 0, 0));
		}
		if (columns < 0) {
			return (position, 0);
		}
		if (columns == 1) {
			return (0, position);
		}
		return (position.remainder(columns), position ~/ (columns));
	}

	static bool truthy(double? value) {
		return ((value != null) && (value! != 0.0)) && (!value!.isNaN);
	}

	static double orZero(double? value) {
		return BlockLayoutStep.truthy(value) ? value! : 0.0;
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
