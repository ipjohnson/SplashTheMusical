// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class TreemapLayoutStep {
	static const double SectionInnerPadding = 10.0;
	static const double SectionHeaderHeight = 25.0;
	static const double ValueScaleFactor = 0.6;
	static const String Ellipsis = "...";
	static final List<String?> ColorNames = TreemapLayoutStep.buildColorNames();
	static final List<String?> PeerNames = TreemapLayoutStep.buildPeerNames();
	static final List<String?> LabelNames = TreemapLayoutStep.buildLabelNames();

	static List<String?> buildColorNames() {
		return <String?>["cScale0", "cScale1", "cScale2", "cScale3", "cScale4", "cScale5", "cScale6", "cScale7", "cScale8", "cScale9", "cScale10", "cScale11"];
	}

	static List<String?> buildPeerNames() {
		return <String?>["cScalePeer0", "cScalePeer1", "cScalePeer2", "cScalePeer3", "cScalePeer4", "cScalePeer5", "cScalePeer6", "cScalePeer7", "cScalePeer8", "cScalePeer9", "cScalePeer10", "cScalePeer11"];
	}

	static List<String?> buildLabelNames() {
		return <String?>["cScaleLabel0", "cScaleLabel1", "cScaleLabel2", "cScaleLabel3", "cScaleLabel4", "cScaleLabel5", "cScaleLabel6", "cScaleLabel7", "cScaleLabel8", "cScaleLabel9", "cScaleLabel10", "cScaleLabel11"];
	}

	static TreemapLayout run(TreemapDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		TreemapConfig treemap = TreemapConfig.of(context.styles);
		MermaidValue? variables = config.themeVariables;
		MermaidValue? variable(String name) => ((variables != null) && (variables!.kind == 5)) ? variables!.getItem(name) : null;
		MermaidValue? font = null;
		String family = StringTrim.trimEndStringChar((((font = variable("fontFamily")) != null) && (font!.kind == 3)) ? font!.string : (config.fontFamily ?? ""), 59);
		ITextMeasurer measurer = context.textMeasurer;
		TreemapValueFormat format = TreemapValueFormat.for_(treemap.valueFormat, context.limits.maxOutputLength);
		String? title = document.diagramTitle;
		int titleHeight = ((title ?? "").isEmpty) ? 0 : 30;
		double width = treemap.width;
		double height = treemap.height;
		Map<layout$.TreemapNode, TreemapNode> names = <layout$.TreemapNode, TreemapNode>{};
		String nameFn(layout$.TreemapNode node) {
			List<TreemapNode?> source = List<TreemapNode?>.filled(1, null);
			return (dictionaryTryGetValue<layout$.TreemapNode, TreemapNode>(names, node, source, null)) ? source[0]!.name : "";
		}
		layout$.TreemapNode root = layout$.TreemapNode(0.0);
		TreemapLayoutStep.build(document.nodes, root, names, context);
		Treemap.sum(root);
		Treemap.sortByValue(root);
		Treemap.layout(root, width, height, TreemapPadding.ofDoubleDoubleDoubleDoubleDouble(treemap.padding, 35.0, 10.0, 10.0, 10.0), true, null);
		TreemapLayoutStepOrdinal colors = TreemapLayoutStepOrdinal("transparent", TreemapLayoutStep.paints(variables, TreemapLayoutStep.ColorNames));
		TreemapLayoutStepOrdinal peers = TreemapLayoutStepOrdinal("transparent", TreemapLayoutStep.paints(variables, TreemapLayoutStep.PeerNames));
		TreemapLayoutStepOrdinal labels = TreemapLayoutStepOrdinal(null, TreemapLayoutStep.paints(variables, TreemapLayoutStep.LabelNames));
		TreemapLayoutStepElementRules rules = TreemapLayoutStepElementRules();
		Map<String, List<String>> classStyles = TreemapLayoutStep.classStyles(document);
		TreemapLayoutStepBounds bounds = TreemapLayoutStepBounds();
		List<layout$.TreemapNode> branches = <layout$.TreemapNode>[];
		List<layout$.TreemapNode> t16461_l = Treemap.descendants(root);
		int t16462_n = t16461_l.length;
		for (int t16463_i = 0; t16463_i < t16462_n; t16463_i++) {
			layout$.TreemapNode node = t16461_l[t16463_i];
			{
				if (node.hasChildren) {
					branches.add(node);
				}
			}
		}
		List<String?> fills = List<String?>.filled(branches.length, null);
		List<String?> strokes = List<String?>.filled(branches.length, null);
		List<String?> labelFills = List<String?>.filled(branches.length, null);
		for (int i = 0; i < branches.length; i++) {
			fills[i] = colors.getItem(nameFn(branches[i]));
		}
		for (int i = 0; i < branches.length; i++) {
			strokes[i] = peers.getItem(nameFn(branches[i]));
		}
		for (int i = 0; i < branches.length; i++) {
			if (branches[i].depth > 0) {
				labelFills[i] = labels.getItem(nameFn(branches[i]));
			}
		}
		List<TreemapSectionDrawing> sections = <TreemapSectionDrawing>[];
		for (int i = 0; i < branches.length; i++) {
			context.checkpoint.check(0, 0);
			layout$.TreemapNode branch = branches[i];
			TreemapBox box = TreemapBox.ofDoubleDoubleDoubleDouble(branch.x0, branch.y0, branch.x1 - branch.x0, branch.y1 - branch.y0);
			if (branch.depth == 0) {
				sections.add(TreemapSectionDrawing(null, i, box, fills[i], strokes[i], null, null, null));
				continue;
			}
			TreemapNode source = dictionaryGet<layout$.TreemapNode, TreemapNode>(names, branch);
			String? cls = null;
			(String, String, String) t16465_t = TreemapLayoutStep.styles2String(((cls = source.className) != null) ? (classStyles[cls!]) : null);
			String styles_1 = t16465_t.$1;
			String styles_2 = t16465_t.$2;
			String styles_3 = t16465_t.$3;
			String? rectClass = (styles_1.length > 0) ? rules.forStringBoolBool("${styles_1};${styles_3}", true, false) : null;
			String? labelClass = (styles_2.length > 0) ? rules.forStringBoolBool(styles_2, true, true) : null;
			bounds.addRect(box.x, box.y, box.width, 25.0);
			bounds.addRect(box.x, box.y, box.width, box.height);
			double labelSize = TreemapLayoutStep.fontSizeOf(styles_2) ?? 12.0;
			FontSpec labelFont = FontSpec.ofStringDoubleIntFontStyle(family, labelSize, 700, 0);
			bool shownValue = treemap.showValues && TreemapLayoutStep.truthy(branch.value);
			double space = shownValue ? ((((box.width - 10.0) - 30.0) - 10.0) - 6.0) : ((box.width - 6.0) - 6.0);
			String labelText = TreemapLayoutStep.cut(measurer, TreemapLayoutStep.collapse(source.name), labelFont, math.max(15.0, space));
			TreemapText label = TreemapText(labelText, 12.5, labelSize, labelFills[i], labelClass);
			bounds.addText(measurer, labelText, labelFont, box.x + 6.0, box.y + label.y, 0, 0);
			TreemapText? value = null;
			if (treemap.showValues) {
				double valueSize = TreemapLayoutStep.fontSizeOf(styles_2) ?? 10.0;
				String valueText = TreemapLayoutStep.truthy(branch.value) ? format.format(branch.value) : "";
				value = TreemapText(valueText, 12.5, valueSize, labelFills[i], labelClass);
				bounds.addText(measurer, valueText, FontSpec.ofStringDoubleIntFontStyle(family, valueSize, 400, 1), (box.x + box.width) - 10.0, box.y + value!.y, 2, 0);
			}
			sections.add(TreemapSectionDrawing(source, i, box, fills[i], strokes[i], rectClass, label, value));
		}
		List<layout$.TreemapNode> leafNodes = Treemap.leaves(root);
		List<String?> leafFills = List<String?>.filled(leafNodes.length, null);
		for (int i = 0; i < leafNodes.length; i++) {
			layout$.TreemapNode? parent = null;
			leafFills[i] = colors.getItem(((parent = leafNodes[i].parent) != null) ? nameFn(parent!) : nameFn(leafNodes[i]));
		}
		List<String?> leafLabelFills = List<String?>.filled(leafNodes.length, null);
		for (int i = 0; i < leafNodes.length; i++) {
			leafLabelFills[i] = labels.getItem(nameFn(leafNodes[i]));
		}
		bool complex = leafNodes.length > 20;
		TreemapLayoutStepLeafSizes sizes = complex ? TreemapLayoutStepLeafSizes.Complex : TreemapLayoutStepLeafSizes.Simple;
		List<TreemapLeafDrawing> leaves = <TreemapLeafDrawing>[];
		for (int i = 0; i < leafNodes.length; i++) {
			context.checkpoint.check(0, 0);
			layout$.TreemapNode leaf = leafNodes[i];
			List<TreemapNode?> source = List<TreemapNode?>.filled(1, null);
			dictionaryTryGetValue<layout$.TreemapNode, TreemapNode>(names, leaf, source, null);
			String name = (source[0] == null) ? "" : source[0]!.name;
			TreemapBox box = TreemapBox.ofDoubleDoubleDoubleDouble(leaf.x0, leaf.y0, leaf.x1 - leaf.x0, leaf.y1 - leaf.y0);
			String? selector = null;
			String groupClass = "treemapNode treemapLeafGroup leaf${i.toString()}${(((selector = (source[0] == null) ? null : source[0]!.className) != null) && (selector!.length > 0)) ? " ${selector!}" : ""}x";
			String? cls = null;
			(String, String, String) t16470_t = TreemapLayoutStep.styles2String(((cls = (source[0] == null) ? null : source[0]!.className) != null) ? (classStyles[cls!]) : null);
			String styles_1 = t16470_t.$1;
			String styles_2 = t16470_t.$2;
			String styles_3 = t16470_t.$3;
			String? rectClass = (styles_1.length > 0) ? rules.forStringBoolBool(styles_1, true, false) : null;
			bounds.addRect(box.x, box.y, box.width, box.height);
			String text = TreemapLayoutStep.collapse(name);
			(double, bool) t16471_t = TreemapLayoutStep.fitLabel(measurer, text, family, box, TreemapLayoutStep.fontSizeOf(styles_2) ?? sizes.label, sizes);
			double labelSize = t16471_t.$1;
			bool shown = t16471_t.$2;
			TreemapText? label = null;
			TreemapText? value = null;
			String labelStyles = TreemapLayoutStep.withoutFontSize(styles_2);
			if (shown) {
				double labelY = box.height / 2.0;
				label = TreemapText(name, labelY, labelSize, leafLabelFills[i], rules.forDoubleStringString(labelSize, leafLabelFills[i], labelStyles));
				bounds.addText(measurer, text, FontSpec.ofStringDoubleIntFontStyle(family, labelSize, 400, 0), box.x + (box.width / 2.0), box.y + labelY, 1, 0);
				if (treemap.showValues) {
					double valueSize = TreemapLayoutStep.valueSize(labelSize, sizes);
					String valueText = TreemapLayoutStep.truthy(leaf.value) ? format.format(leaf.value) : "";
					double valueTop = ((box.height / 2.0) + (labelSize / 2.0)) + sizes.spacing;
					FontSpec valueFont = FontSpec.ofStringDoubleIntFontStyle(family, valueSize, 400, 0);
					Uint16List t16472_a = chars(TreemapLayoutStep.collapse(valueText));
					bool fits = !(((measurer.measure(t16472_a, 0, t16472_a.length, valueFont).width > (box.width - (2.0 * sizes.padding))) || ((valueTop + valueSize) > (box.height - 4.0))) || (valueSize < sizes.minValue));
					if (fits) {
						value = TreemapText(valueText, valueTop, valueSize, leafLabelFills[i], rules.forDoubleStringString(valueSize, leafLabelFills[i], labelStyles));
						bounds.addText(measurer, TreemapLayoutStep.collapse(valueText), valueFont, box.x + (box.width / 2.0), box.y + valueTop, 1, 1);
					}
				}
			}
			leaves.add(TreemapLeafDrawing(source[0], i, groupClass, box, leafFills[i], rectClass, label, value));
		}
		double? titleX = null;
		TreemapBox? titleBox = null;
		if (titleHeight > 0) {
			titleX = width / 2.0;
			FontSpec titleFont = FontSpec.ofStringDoubleIntFontStyle(family, TreemapStyles.titleFontSize(config), 400, 0);
			String titleText = TreemapLayoutStep.collapse(title!);
			TextMetrics titleMetrics = TreemapLayoutStep.measure(measurer, titleText, titleFont);
			if (titleMetrics.width > 0.0) {
				double shift = TreemapLayoutStep.textShift(measurer, titleFont, 0);
				double top = (((titleHeight.toDouble()) / 2.0) + shift) - titleMetrics.ascent;
				titleBox = TreemapBox.ofDoubleDoubleDoubleDouble(titleX! - (titleMetrics.width / 2.0), top, titleMetrics.width, titleMetrics.height);
				bounds.add(titleBox!.x, top - (titleHeight.toDouble()), titleBox!.x + titleMetrics.width, (top - (titleHeight.toDouble())) + titleMetrics.height);
			}
		}
		double padding = treemap.diagramPadding;
		(double, double, double, double) t16473_t = bounds.isEmpty ? (0.0, 0.0, 0.0, 0.0) : (bounds.minX, bounds.minY + (titleHeight.toDouble()), bounds.maxX, bounds.maxY + (titleHeight.toDouble()));
		double minX = t16473_t.$1;
		double minY = t16473_t.$2;
		double maxX = t16473_t.$3;
		double maxY = t16473_t.$4;
		double viewWidth = (maxX - minX) + (padding * 2.0);
		double viewHeight = (maxY - minY) + (padding * 2.0);
		TreemapLayout t16474_new = TreemapLayout(viewWidth, treemap.useMaxWidth ? null : viewHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(minX - padding, minY - padding, viewWidth, viewHeight));
		t16474_new.title = (titleHeight > 0) ? title : null;
		t16474_new.titleX = titleX ?? 0.0;
		t16474_new.titleHeight = titleHeight.toDouble();
		t16474_new.sections = sections;
		t16474_new.leaves = leaves;
		t16474_new.titleBox = titleBox;
		t16474_new.styleClasses = TreemapLayoutStep.classes(document);
		t16474_new.rules = rules.rules;
		return t16474_new;
	}

	static void build(List<TreemapNode> nodes, layout$.TreemapNode parent, Map<layout$.TreemapNode, TreemapNode> names, DiagramRenderContext context) {
		List<TreemapNode> t16475_l = nodes;
		int t16476_n = t16475_l.length;
		for (int t16477_i = 0; t16477_i < t16476_n; t16477_i++) {
			TreemapNode node = t16475_l[t16477_i];
			{
				context.checkpoint.check(0, 0);
				layout$.TreemapNode child = layout$.TreemapNode(node.value ?? 0.0);
				names[child] = node;
				parent.add(child);
				TreemapLayoutStep.build(node.children, child, names, context);
			}
		}
	}

	static List<StyleClass> classes(TreemapDocument document) {
		List<StyleClass> classes = <StyleClass>[];
		for (final MapEntry(key: name, value: styles) in TreemapLayoutStep.classStyles(document).entries) {
			{
				List<String> labelStyles = <String>[];
				List<String> t16478_l = styles;
				int t16479_n = t16478_l.length;
				for (int t16480_i = 0; t16480_i < t16479_n; t16480_i++) {
					String style = t16478_l[t16480_i];
					{
						if (TreemapLayoutStep.isLabelStyle(style)) {
							labelStyles.add(style);
						}
					}
				}
				classes.add(StyleClass(name, styles, labelStyles));
			}
		}
		return classes;
	}

	static Map<String, List<String>> classStyles(TreemapDocument document) {
		Map<String, List<String>> classes = <String, List<String>>{};
		List<TreemapClassDef> t16482_l = document.classDefs;
		int t16483_n = t16482_l.length;
		for (int t16484_i = 0; t16484_i < t16483_n; t16484_i++) {
			TreemapClassDef classDef = t16482_l[t16484_i];
			{
				List<List<String>?> styles = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(classes, classDef.name, styles, null))) {
					classes[classDef.name] = styles[0] = <String>[];
				}
				listAddRange(styles[0]!, StringReplace.replaceStringStringString(StringReplace.replaceStringCharChar(StringReplace.replaceStringStringString(classDef.styles, "\\,", "\u00a7\u00a7\u00a7"), 44, 59), "\u00a7\u00a7\u00a7", ",").split(String.fromCharCode(59)).cast<String>());
			}
		}
		return classes;
	}

	static (String, String, String) styles2String(List<String>? styles) {
		if ((styles == null) || ((styles != null) && (styles!.length == 0))) {
			return ("", "", "");
		}
		Map<String, String?> map = <String, String?>{};
		List<String> t16486_l = styles!;
		int t16487_n = t16486_l.length;
		for (int t16488_i = 0; t16488_i < t16487_n; t16488_i++) {
			String style = t16486_l[t16488_i];
			{
				List<String?> parts = style.split(String.fromCharCode(58));
				map[StringTrim.trimString(parts[0]!)] = (parts.length > 1) ? StringTrim.trimString(parts[1]!) : null;
			}
		}
		List<String> node = <String>[];
		List<String> label = <String>[];
		List<String> border = <String>[];
		for (final MapEntry(key: key, value: value) in map.entries) {
			{
				String text = "${key}:${value ?? ""} !important";
				if (TreemapLayoutStep.isLabelStyle(key)) {
					label.add(text);
				} else {
					node.add(text);
					if (key.contains("stroke")) {
						border.add(text);
					}
				}
			}
		}
		return (StringJoin.joinCharIEnumerable(59, node), StringJoin.joinCharIEnumerable(59, label), StringJoin.joinCharIEnumerable(59, border));
	}

	static double? fontSizeOf(String labelStyles) {
		double? size = null;
		Uint16List t16490_a = chars(labelStyles);
		int t16491_o = 0;
		int t16492_n = labelStyles.length;
		int t16493_c = 59;
		int t16494_s = 0;
		int t16495_e = CharSpan.splitEnd(t16490_a, t16491_o, t16492_n, t16494_s, t16493_c);
		for (; t16494_s <= t16492_n; t16494_s = t16495_e + 1, t16495_e = CharSpan.splitEnd(t16490_a, t16491_o, t16492_n, t16494_s, t16493_c)) {
			{
				Uint16List style_a = chars(labelStyles);
				int style_o = t16494_s;
				int style_n = t16495_e - t16494_s;
				int colon = SpanIndexOf.indexOfCharSpanChar(style_a, style_o, style_n, 58);
				bool t16499_b = colon < 0;
				if (!t16499_b) {
					int t16496_p = CharSpan.trimCharSpan(style_a, style_o, colon);
					int t16497_o = t16496_p ~/ 67108864;
					int t16498_n = t16496_p % 67108864;
					t16499_b = !CharSpan.sequenceEqual(style_a, t16497_o, t16498_n, chars("font-size"), 0, 9);
				}
				if (t16499_b) {
					continue;
				}
				int t16500_p = CharSpan.trimCharSpan(style_a, style_o + (colon + 1), style_n - (colon + 1));
				int t16501_o = t16500_p ~/ 67108864;
				int t16502_n = t16500_p % 67108864;
				Uint16List value_a = style_a;
				int value_o = t16501_o;
				int value_n = t16502_n;
				if (CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("!important"), 0, 10)) {
					int t16503_p = CharSpan.trimEndCharSpan(value_a, value_o, value_n - "!important".length);
					int t16504_o = t16503_p ~/ 67108864;
					int t16505_n = t16503_p % 67108864;
					int t16506_o = t16504_o;
					int t16507_n = t16505_n;
					value_a = value_a;
					value_o = t16506_o;
					value_n = t16507_n;
				}
				Float64List pixels = Float64List(1);
				if ((CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("px"), 0, 2) && (doubleTryParseSpan(value_a, value_o, value_n - 2, 32, pixels))) && (pixels[0] > 0.0)) {
					size = pixels[0].floorToDouble();
				}
			}
		}
		return size;
	}

	static String withoutFontSize(String labelStyles) {
		if (labelStyles.length == 0) {
			return labelStyles;
		}
		List<String> kept = <String>[];
		List<String?> t16508_a = labelStyles.split(String.fromCharCode(59));
		int t16509_o = 0;
		int t16510_n = t16508_a.length;
		for (int t16511_i = 0; t16511_i < t16510_n; t16511_i++) {
			String style = t16508_a[t16509_o + t16511_i]!;
			{
				if (StringTrim.trimString(style.split(String.fromCharCode(58))[0]!) != "font-size") {
					kept.add(style);
				}
			}
		}
		return StringJoin.joinCharIEnumerable(59, kept);
	}

	static bool isLabelStyle(String key) {
		return (((((((((((((((((key == "color") || (key == "font-size")) || (key == "font-family")) || (key == "font-weight")) || (key == "font-style")) || (key == "text-decoration")) || (key == "text-align")) || (key == "text-transform")) || (key == "line-height")) || (key == "letter-spacing")) || (key == "word-spacing")) || (key == "text-shadow")) || (key == "text-overflow")) || (key == "white-space")) || (key == "word-wrap")) || (key == "word-break")) || (key == "overflow-wrap")) || (key == "hyphens");
	}

	static String cut(ITextMeasurer measurer, String name, FontSpec font, double available) {
		if (TreemapLayoutStep.measure(measurer, name, font).width <= available) {
			return name;
		}
		Uint16List buffer = Uint16List(ArrayPool.rentLength(name.length + "...".length));
		try {
			bool fits(int length) {
				buffer.setRange(0, length, chars(name), 0);
				buffer.setRange(length, length + 3, chars("..."), 0);
				return measurer.measure(buffer, 0, length + "...".length, font).width <= available;
			}
			int low = 0;
			int high = name.length - 1;
			while (low < high) {
				int middle = ((low + high) + 1) ~/ 2;
				if (fits(middle)) {
					low = middle;
				} else {
					high = middle - 1;
				}
			}
			if (low > 0) {
				return "${name.substring(0, low)}...";
			}
			return (measurer.measure(chars("..."), 0, 3, font).width > available) ? "" : "...";
		} finally {
		}
	}

	static (double, bool) fitLabel(ITextMeasurer measurer, String text, String family, TreemapBox box, double start, TreemapLayoutStepLeafSizes sizes) {
		double width(double s) => measurer.measure(chars(text), 0, text.length, FontSpec.ofStringDoubleIntFontStyle(family, s, 400, 0)).width;
		double availableWidth = box.width - (2.0 * sizes.padding);
		double availableHeight = box.height - (2.0 * sizes.padding);
		if ((availableWidth < sizes.threshold) || (availableHeight < sizes.threshold)) {
			return (start, false);
		}
		double size = start;
		while ((width(size) > availableWidth) && (size > sizes.minLabel)) {
			size--;
		}
		double combined = (size + sizes.spacing) + TreemapLayoutStep.valueSize(size, sizes);
		while ((combined > availableHeight) && (size > sizes.minLabel)) {
			size--;
			combined = (size + sizes.spacing) + TreemapLayoutStep.valueSize(size, sizes);
		}
		bool shown = (sizes == TreemapLayoutStepLeafSizes.Complex) ? (!((size < sizes.minLabel) || (availableHeight < sizes.minLabel))) : (!(((width(size) > availableWidth) || (size < sizes.minLabel)) || (availableHeight < size)));
		return (size, shown);
	}

	static double valueSize(double labelSize, TreemapLayoutStepLeafSizes sizes) {
		return math.max(sizes.minValue, math.min(sizes.value, JsMath.round(labelSize * 0.6)));
	}

	static bool truthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static String collapse(String text) {
		Uint16List span_a = chars(text);
		int span_o = 0;
		int span_n = span_a.length;
		if (CharSpan.indexOfAnyCharSpanCharSpan(span_a, span_o, span_n, chars(" \t\n\r"), 0, 4) < 0) {
			return text;
		}
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}

	static TextMetrics measure(ITextMeasurer measurer, String text, FontSpec font) {
		TextMetrics metrics = measurer.measure(chars(text), 0, text.length, font);
		TextMetrics t16513_new = TextMetrics.ofDoubleDoubleDouble(metrics.width, (metrics.ascent + 0.5).floorToDouble(), (metrics.descent + 0.5).floorToDouble());
		t16513_new.xHeight = metrics.xHeight;
		return t16513_new;
	}

	static double textShift(ITextMeasurer measurer, FontSpec font, int baseline) {
		TextMetrics metrics = TreemapLayoutStep.measure(measurer, "x", font);
		return (baseline == 1) ? (0.8 * metrics.ascent) : (((metrics.xHeight > 0.0) ? metrics.xHeight : (font.size / 2.0)) / 2.0);
	}

	static List<String?> paints(MermaidValue? variables, List<String?> names) {
		List<String?> paints = List<String?>.filled(names.length, null);
		for (int i = 0; i < names.length; i++) {
			MermaidValue? color = null;
			paints[i] = ((((variables != null) && (variables!.kind == 5)) && (((color = variables!.getItem(names[i]!)) != null) && (color!.kind == 3))) && SvgValues.isAllowedPaint(chars(color!.string), 0, color!.string.length)) ? color!.string : null;
		}
		return paints;
	}
}
