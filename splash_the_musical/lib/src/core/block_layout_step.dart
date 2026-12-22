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
		List<BlockDbBlock> t7190_l = blocks;
		int t7191_n = t7190_l.length;
		for (int t7192_i = 0; t7192_i < t7191_n; t7192_i++) {
			BlockDbBlock block = t7190_l[t7192_i];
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
		List<BlockDbBlock> t7194_l = blocks;
		int t7195_n = t7194_l.length;
		for (int t7196_i = 0; t7196_i < t7195_n; t7196_i++) {
			BlockDbBlock block = t7194_l[t7196_i];
			{
				checkpoint.check(0, 0);
				BlockDbBlock? t7197_p;
				if (!(((t7197_p = db.block(block.id)) != null) && (!(t7197_p!.type == "space")))) {
					continue;
				}
				FlowNode node = (nodes[block]) ?? BlockLayoutStep.node(block, db, nodePadding);
				BlockLayoutStep.draw(measure, node, block, block.size, true);
				node.x = (block.size == null) ? 0.0 : block.size!.x;
				node.y = (block.size == null) ? 0.0 : block.size!.y;
				drawn[block] = node;
				String? t7199_p;
				bool own = ((t7199_p = block.type) == "composite") || (t7199_p == "block_arrow");
				(String, String) t7200_t = FlowchartStyles.nodeStyles(own ? (<String>[]) : node.cssCompiledStyles, node.cssStyles);
				String? nodeStyles = t7200_t.$1;
				String? labelStyles = t7200_t.$2;
				FlowchartNodeDrawing t7201_new = FlowchartNodeDrawing();
				t7201_new.id = node.id;
				t7201_new.domId = node.domId;
				t7201_new.classes = (block.type == "composite") ? "node ${node.classes} ${node.classes}" : "node ${node.classes}";
				t7201_new.x = node.x;
				t7201_new.y = node.y;
				t7201_new.geometry = node.geometry;
				t7201_new.label = node.labelBox;
				t7201_new.nodeStyles = nodeStyles!;
				t7201_new.labelStyles = labelStyles!;
				int? t7202_p = null;
				t7201_new.colorId = ((measure.colorSlots > 0) && ((t7202_p = node.colorIndex) != null)) ? "color-${(t7202_p!.remainder(measure.colorSlots)).toString()}" : null;
				drawing.nodes.add(t7201_new);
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
		BlockLayout t7210_new = BlockLayout(bounds.width + 10.0, height, viewBox, drawing, style, BlockStyles.classes(db));
		t7210_new.edgeIdPrefix = "${context.svgId}-";
		return t7210_new;
	}

	static List<BlockDbBlock> preOrder(List<BlockDbBlock> blocks) {
		List<BlockDbBlock> order = <BlockDbBlock>[];
		void walk(List<BlockDbBlock> list) {
			List<BlockDbBlock> t7211_l = list;
			int t7212_n = t7211_l.length;
			for (int t7213_i = 0; t7213_i < t7212_n; t7213_i++) {
				BlockDbBlock block = t7211_l[t7213_i];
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
		List<String> t7217_l = block.classes ?? (<String>[]);
		int t7218_n = t7217_l.length;
		for (int t7219_i = 0; t7219_i < t7218_n; t7219_i++) {
			String name = t7217_l[t7219_i];
			{
				List<BlockDbClass?> definition = List<BlockDbClass?>.filled(1, null);
				if (dictionaryTryGetValue<String, BlockDbClass>(db.classes, name, definition, null)) {
					listAddRange(compiled, definition[0]!.styles);
				}
			}
		}
		String id = block.id ?? "undefined";
		FlowNode t7220_new = FlowNode();
		t7220_new.id = id;
		t7220_new.domId = id;
		t7220_new.label = block.label ?? "";
		t7220_new.labelType = 1;
		t7220_new.shape = BlockLayoutStep.shapeName(block.type);
		t7220_new.padding = (block.type == "composite") ? 0.0 : padding;
		t7220_new.classes = classes;
		t7220_new.cssStyles = block.styles ?? (<String>[]);
		t7220_new.cssCompiledStyles = compiled;
		t7220_new.colorIndex = block.colorIndex;
		return t7220_new;
	}

	static String shapeName(String? type) {
		return (type == "round") ? "roundedRect" : ((type == "composite") ? "composite" : ((type == "diamond") ? "question" : ((type == "hexagon") ? "hexagon" : ((type == "block_arrow") ? "block_arrow" : (((type == "odd") || (type == "rect_left_inv_arrow")) ? "rect_left_inv_arrow" : ((type == "lean_right") ? "lean_right" : ((type == "lean_left") ? "lean_left" : ((type == "trapezoid") ? "trapezoid" : ((type == "inv_trapezoid") ? "inv_trapezoid" : ((type == "circle") ? "circle" : ((type == "stadium") ? "stadium" : ((type == "subroutine") ? "subroutine" : ((type == "cylinder") ? "cylinder" : ((type == "doublecircle") ? "doublecircle" : "squareRect"))))))))))))));
	}

	static void draw(FlowchartMeasure measure, FlowNode node, BlockDbBlock block, BlockSize? size, bool positioned) {
		double t7221_p;
		double? width = ((((size != null) && ((identical(t7221_p = size!.width, t7221_p)) || true)) && (t7221_p != 0.0)) && (!t7221_p.isNaN)) ? t7221_p : null;
		double t7222_p;
		double? height = ((((size != null) && ((identical(t7222_p = size!.height, t7222_p)) || true)) && (t7222_p != 0.0)) && (!t7222_p.isNaN)) ? t7222_p : null;
		String t7223_s;
		ShapeGeometry Function(ShapeNode)? draw = ((t7223_s = node.shape) == "composite") ? ((ShapeNode shape) => BlockShapes.composite(shape, positioned)) : ((t7223_s == "block_arrow") ? ((ShapeNode shape) => BlockShapes.blockArrow(shape, block.directions ?? (<String>[]), positioned, block.widthInColumns ?? 1)) : null);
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
		List<BlockDbBlock> t7226_l = children!;
		int t7227_n = t7226_l.length;
		for (int t7228_i = 0; t7228_i < t7227_n; t7228_i++) {
			BlockDbBlock child = t7226_l[t7228_i];
			{
				BlockLayoutStep.setBlockSizes(child, 0.0, 0.0, padding, checkpoint);
			}
		}
		(double, double) t7229_t = BlockLayoutStep.maxChildSize(children!);
		double maxWidth = t7229_t.$1;
		double maxHeight = t7229_t.$2;
		List<BlockDbBlock> t7230_l = children!;
		int t7231_n = t7230_l.length;
		for (int t7232_i = 0; t7232_i < t7231_n; t7232_i++) {
			BlockDbBlock child = t7230_l[t7232_i];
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
		List<BlockDbBlock> t7234_l = children!;
		int t7235_n = t7234_l.length;
		for (int t7236_i = 0; t7236_i < t7235_n; t7236_i++) {
			BlockDbBlock child = t7234_l[t7236_i];
			{
				BlockLayoutStep.setBlockSizes(child, maxWidth, maxHeight, padding, checkpoint);
			}
		}
		int columns = block.columns ?? (-1);
		int items = 0;
		List<BlockDbBlock> t7237_l = children!;
		int t7238_n = t7237_l.length;
		for (int t7239_i = 0; t7239_i < t7238_n; t7239_i++) {
			BlockDbBlock child = t7237_l[t7239_i];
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
			List<BlockDbBlock> t7240_l = children!;
			int t7241_n = t7240_l.length;
			for (int t7242_i = 0; t7242_i < t7241_n; t7242_i++) {
				BlockDbBlock child = t7240_l[t7242_i];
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
				List<BlockDbBlock> t7244_l = children!;
				int t7245_n = t7244_l.length;
				for (int t7246_i = 0; t7246_i < t7245_n; t7246_i++) {
					BlockDbBlock child = t7244_l[t7246_i];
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
		List<BlockDbBlock> t7248_l = children;
		int t7249_n = t7248_l.length;
		for (int t7250_i = 0; t7250_i < t7249_n; t7250_i++) {
			BlockDbBlock child = t7248_l[t7250_i];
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
		List<BlockDbBlock> t7253_l = children!;
		int t7254_n = t7253_l.length;
		for (int t7255_i = 0; t7255_i < t7254_n; t7255_i++) {
			BlockDbBlock child = t7253_l[t7255_i];
			{
				BlockSize? size = null;
				if ((size = child.size) == null) {
					continue;
				}
				(int, int) t7257_t = BlockLayoutStep.calculateBlockPosition(columns, position);
				int row = t7257_t.$2;
				if (size!.height > (dictionaryGetValueOrDefault<int, double>(rowHeights, row, 0.0))) {
					rowHeights[row] = size!.height;
				}
				position += BlockLayoutStep.filled(child, columns, position);
			}
		}
		Map<int, double> rowOffsets = <int, double>{};
		double offset = 0.0;
		List<int> rows = List<int>.filled(rowHeights.length, 0);
		int t7258_i = 0;
		DictionaryCopyTo.check(rows.length, t7258_i, rowHeights.length);
		for (final int t7259_k in rowHeights.keys) {
			rows[t7258_i] = t7259_k;
			t7258_i++;
		}
		ArraySort.sortLongSpan(rows, 0, rows.length);
		List<int> t7260_a = rows;
		int t7261_o = 0;
		int t7262_n = rows.length;
		for (int t7263_i = 0; t7263_i < t7262_n; t7263_i++) {
			int row = t7260_a[t7261_o + t7263_i];
			{
				rowOffsets[row] = offset;
				offset += (dictionaryGet<int, double>(rowHeights, row)) + padding;
			}
		}
		position = 0;
		double startX = BlockLayoutStep.startX(block, padding);
		int rowAt = 0;
		List<BlockDbBlock> t7264_l = children!;
		int t7265_n = t7264_l.length;
		for (int t7266_i = 0; t7266_i < t7265_n; t7266_i++) {
			BlockDbBlock child = t7264_l[t7266_i];
			{
				BlockSize? size = null;
				if ((size = child.size) == null) {
					continue;
				}
				(int, int) t7268_t = BlockLayoutStep.calculateBlockPosition(columns, position);
				int row = t7268_t.$2;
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
