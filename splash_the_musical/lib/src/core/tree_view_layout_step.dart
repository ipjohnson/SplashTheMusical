// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreeViewLayoutStep {
	static const double IconSize = 14.0;
	static const double IconGap = 4.0;
	static const double DescriptionGap = 16.0;

	static TreeViewLayout run(TreeViewDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		TreeViewDiagramConfig tree = config.treeView;
		double rowIndent = tree.rowIndent ?? 10.0;
		double paddingX = tree.paddingX ?? 5.0;
		double paddingY = tree.paddingY ?? 5.0;
		double lineThickness = tree.lineThickness ?? 1.0;
		String family = TreeViewStyles.fontFamily(config);
		double fontSize = TreeViewStyles.fontSize(config);
		ITextMeasurer measurer = context.textMeasurer;
		List<TreeViewPart> parts = <TreeViewPart>[];
		List<TreeViewLayoutStepRow> rows = <TreeViewLayoutStepRow>[];
		Map<TreeViewNode, String> ids = TreeViewAnimation.ids(document);
		double totalHeight = 0.0;
		double totalWidth = 0.0;
		TreeViewLayoutStepRow draw(TreeViewNode? node, int depth) {
			context.checkpoint.check(0, 0);
			String name = (node == null) ? "/" : TreeViewLayoutStep.shown(node!.name);
			int nodeType = (node == null) ? 1 : node!.nodeType;
			String classes = "treeView-node-label";
			if (nodeType == 1) {
				classes = "${classes} treeView-node-dir";
			}
			if (!((((node == null) ? null : node!.cssClass) ?? "").isEmpty)) {
				classes = "${classes}${" ${node!.cssClass!}"}";
			}
			double indent = (depth.toDouble()) * (rowIndent + paddingX);
			double y = totalHeight;
			String dbName = (node == null) ? "/" : XyChartEntities.encode(node!.name);
			String? iconName = TreeViewIcons.for_((node == null) ? null : node!.icon, dbName, nodeType, tree);
			MermaidIcon? icon = (iconName == null) ? null : TreeViewLayoutStep.icon(iconName!, name, context);
			double iconOffset = (icon == null) ? 0.0 : 18.0;
			TreeViewBox label = TreeViewLayoutStep.box(measurer, TreeViewLayoutStep.pre(dbName), FontSpec.ofStringDoubleIntFontStyle(family, fontSize, (nodeType == 1) ? 700 : 400, 0), 0.0, 0.0);
			double height = label.height + (paddingY * 2.0);
			double labelX = (indent + paddingX) + iconOffset;
			double width = (label.width + (paddingX * 2.0)) + iconOffset;
			String? cssClass = null;
			TreeViewLayoutStepRow row = TreeViewLayoutStepRow(node, name, classes, TreeViewBox.ofDoubleDoubleDoubleDouble(indent, y, width, height), labelX, y + (height / 2.0), labelX + label.width);
			row.icon = icon;
			row.iconX = indent + paddingX;
			row.iconY = y + paddingY;
			row.highlighted = ((cssClass = (node == null) ? null : node!.cssClass) != null) && (ArrayIndexOf.indexOfStringArrayString(StringSplit.splitStringCharArrayBoolBool(cssClass!, null, true, false), "highlight") >= 0);
			String owner = (node == null) ? "/" : (dictionaryGet<TreeViewNode, String>(ids, node!));
			row.owner = owner;
			rows.add(row);
			parts.add(row);
			TreeViewLine t16039_new = TreeViewLine(indent - rowIndent, y + (height / 2.0), indent, y + (height / 2.0));
			t16039_new.owner = owner;
			parts.add(t16039_new);
			totalWidth = math.max(totalWidth, indent + width);
			totalHeight += height;
			return row;
		}
		Stack<(TreeViewLayoutStepRow, List<TreeViewNode>, int)> stack_ = Stack<(TreeViewLayoutStepRow, List<TreeViewNode>, int)>();
		stack_.push((draw(null, 0), document.nodes, 0));
		List<(TreeViewLayoutStepRow, List<TreeViewNode>, int)?> frame = List<(TreeViewLayoutStepRow, List<TreeViewNode>, int)?>.filled(1, null);
		while (stack_.tryPop(frame, null)) {
			if (frame[0]!.$3 < frame[0]!.$2.length) {
				TreeViewNode child = frame[0]!.$2[frame[0]!.$3];
				TreeViewLayoutStepRow drawn = draw(child, stack_.count + 1);
				if (frame[0]!.$3 == (frame[0]!.$2.length - 1)) {
					TreeViewBox box = frame[0]!.$1.box;
					TreeViewLine t16040_new = TreeViewLine(box.x + paddingX, box.y + box.height, box.x + paddingX, (drawn.box.y + (drawn.box.height / 2.0)) + (lineThickness / 2.0));
					t16040_new.owner = drawn.owner;
					parts.add(t16040_new);
				}
				stack_.push((frame[0]!.$1, frame[0]!.$2, frame[0]!.$3 + 1));
				stack_.push((drawn, child.children, 0));
			}
		}
		double labelRight = rows[0].labelRight;
		for (int i = 1; i < rows.length; i++) {
			if ((rows[i].labelRight > labelRight) || labelRight.isNaN) {
				labelRight = rows[i].labelRight;
			}
		}
		double descriptionX = labelRight + 16.0;
		FontSpec descriptionFont = FontSpec.ofStringDoubleIntFontStyle(family, fontSize, 400, 1);
		List<TreeViewLayoutStepRow> t16041_l = rows;
		int t16042_n = t16041_l.length;
		for (int t16043_i = 0; t16043_i < t16042_n; t16043_i++) {
			TreeViewLayoutStepRow row = t16041_l[t16043_i];
			{
				String? description = null;
				if (((description = (row.node == null) ? null : row.node!.description) != null) && (description!.length > 0)) {
					context.checkpoint.check(0, 0);
					String sanitized = FlowchartLabels.sanitizedString(description!);
					row.description = TreeViewLayoutStep.shown(sanitized);
					TreeViewBox box = TreeViewLayoutStep.box(measurer, TreeViewLayoutStep.pre(XyChartEntities.encode(sanitized)), descriptionFont, 0.0, 0.0);
					totalWidth = math.max(totalWidth, (descriptionX + box.width) + paddingX);
				}
			}
		}
		List<TreeViewLayoutStepRow> t16046_l = rows;
		int t16047_n = t16046_l.length;
		for (int t16048_i = 0; t16048_i < t16047_n; t16048_i++) {
			TreeViewLayoutStepRow row = t16046_l[t16048_i];
			{
				if (row.highlighted) {
					double rectWidth = (totalWidth - row.box.x) + 8.0;
					row.highlight = TreeViewBox.ofDoubleDoubleDoubleDouble(row.box.x, row.box.y + 1.0, rectWidth, row.box.height - 2.0);
					totalWidth = math.max(totalWidth, (row.box.x + rectWidth) + 2.0);
				}
			}
		}
		for (int i = 0; i < parts.length; i++) {
			TreeViewLayoutStepRow? row = null;
			TreeViewPart t16049_p;
			if ((row = ((t16049_p = parts[i]) is TreeViewLayoutStepRow) ? (t16049_p as TreeViewLayoutStepRow?) : null) != null) {
				parts[i] = row!.finish(measurer, family, fontSize, descriptionX);
			}
		}
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(-(lineThickness / 2.0), 0.0, totalWidth, totalHeight);
		TreeViewLayout t16050_new = TreeViewLayout(totalWidth, (!(tree.useMaxWidth ?? true)) ? totalHeight : null, viewBox);
		t16050_new.parts = parts;
		t16050_new.lineThickness = lineThickness;
		return t16050_new;
	}

	static TreeViewBox box(ITextMeasurer measurer, String text, FontSpec font, double x, double y) {
		if (text.length == 0) {
			return TreeViewBox.ofDoubleDoubleDoubleDouble(x, y, 0.0, 0.0);
		}
		TextMetrics metrics = measurer.measure(chars(text), 0, text.length, font);
		double shift = ((metrics.xHeight > 0.0) ? metrics.xHeight : (font.size / 2.0)) / 2.0;
		double baseline = y + shift;
		double left = x;
		double right = x + ((metrics.width * 64.0).ceilToDouble() / 64.0);
		double top = ((baseline - (metrics.ascent + 0.5).floorToDouble()) * 64.0).floorToDouble() / 64.0;
		double bottom = ((baseline + (metrics.descent + 0.5).floorToDouble()) * 64.0).ceilToDouble() / 64.0;
		FontTableTextMeasurer? inkMeasurer = null;
		TextInk? t16051_p = null;
		if (((inkMeasurer = measurer is FontTableTextMeasurer ? measurer as FontTableTextMeasurer : null) != null) && ((t16051_p = inkMeasurer!.ink(chars(text), 0, text.length, font)) != null)) {
			double line = (baseline * 64.0).floorToDouble() / 64.0;
			left = math.min(left, x + t16051_p!.left);
			right = math.max(right, x + t16051_p!.right);
			top = math.min(top, line + t16051_p!.top);
			bottom = math.max(bottom, line + t16051_p!.bottom);
		}
		return TreeViewBox.ofDoubleDoubleDoubleDouble(left, top, right - left, bottom - top);
	}

	static String shown(String text) {
		return (text.length == 0) ? text : EntityCodes.decodeCharSpan(chars(text), 0, text.length);
	}

	static String pre(String text) {
		return (CharSpan.indexOfAnyCharSpanCharCharChar(chars(text), 0, text.length, 9, 10, 13) < 0) ? text : StringReplace.replaceStringCharChar(StringReplace.replaceStringCharChar(StringReplace.replaceStringCharChar(text, 9, 32), 10, 32), 13, 32);
	}

	static MermaidIcon icon(String name, String node, DiagramRenderContext context) {
		(String, String) t16052_t = IconRegistry.split(name) ?? ("mermaid-treeview", name);
		String? prefix = t16052_t.$1;
		String? icon = t16052_t.$2;
		MermaidIcon? found = context.icons.getIcon("${prefix!}:${icon!}") ?? ((prefix! == "mermaid-treeview") ? TreeViewIcons.pack.getIcon(icon!) : null);
		if (found != null) {
			return found!;
		}
		context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The icon '${name}' of the tree view row '${node}' is in no registered icon pack, so it is drawn as mermaid's unknown icon.", 0, 0));
		return MermaidIcons.unknown;
	}
}
