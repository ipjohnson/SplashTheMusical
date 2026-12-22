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
		List<layout$.TreemapNode> t16292_l = Treemap.descendants(root);
		int t16293_n = t16292_l.length;
		for (int t16294_i = 0; t16294_i < t16293_n; t16294_i++) {
			layout$.TreemapNode node = t16292_l[t16294_i];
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
			(String, String, String) t16296_t = TreemapLayoutStep.styles2String(((cls = source.className) != null) ? (classStyles[cls!]) : null);
			String styles_1 = t16296_t.$1;
			String styles_2 = t16296_t.$2;
			String styles_3 = t16296_t.$3;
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
			(String, String, String) t16301_t = TreemapLayoutStep.styles2String(((cls = (source[0] == null) ? null : source[0]!.className) != null) ? (classStyles[cls!]) : null);
			String styles_1 = t16301_t.$1;
			String styles_2 = t16301_t.$2;
			String styles_3 = t16301_t.$3;
			String? rectClass = (styles_1.length > 0) ? rules.forStringBoolBool(styles_1, true, false) : null;
			bounds.addRect(box.x, box.y, box.width, box.height);
			String text = TreemapLayoutStep.collapse(name);
			(double, bool) t16302_t = TreemapLayoutStep.fitLabel(measurer, text, family, box, TreemapLayoutStep.fontSizeOf(styles_2) ?? sizes.label, sizes);
			double labelSize = t16302_t.$1;
			bool shown = t16302_t.$2;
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
					Uint16List t16303_a = chars(TreemapLayoutStep.collapse(valueText));
					bool fits = !(((measurer.measure(t16303_a, 0, t16303_a.length, valueFont).width > (box.width - (2.0 * sizes.padding))) || ((valueTop + valueSize) > (box.height - 4.0))) || (valueSize < sizes.minValue));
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
		(double, double, double, double) t16304_t = bounds.isEmpty ? (0.0, 0.0, 0.0, 0.0) : (bounds.minX, bounds.minY + (titleHeight.toDouble()), bounds.maxX, bounds.maxY + (titleHeight.toDouble()));
		double minX = t16304_t.$1;
		double minY = t16304_t.$2;
		double maxX = t16304_t.$3;
		double maxY = t16304_t.$4;
		double viewWidth = (maxX - minX) + (padding * 2.0);
		double viewHeight = (maxY - minY) + (padding * 2.0);
		TreemapLayout t16305_new = TreemapLayout(viewWidth, treemap.useMaxWidth ? null : viewHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(minX - padding, minY - padding, viewWidth, viewHeight));
		t16305_new.title = (titleHeight > 0) ? title : null;
		t16305_new.titleX = titleX ?? 0.0;
		t16305_new.titleHeight = titleHeight.toDouble();
		t16305_new.sections = sections;
		t16305_new.leaves = leaves;
		t16305_new.titleBox = titleBox;
		t16305_new.styleClasses = TreemapLayoutStep.classes(document);
		t16305_new.rules = rules.rules;
		return t16305_new;
	}

	static void build(List<TreemapNode> nodes, layout$.TreemapNode parent, Map<layout$.TreemapNode, TreemapNode> names, DiagramRenderContext context) {
		List<TreemapNode> t16306_l = nodes;
		int t16307_n = t16306_l.length;
		for (int t16308_i = 0; t16308_i < t16307_n; t16308_i++) {
			TreemapNode node = t16306_l[t16308_i];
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
				List<String> t16309_l = styles;
				int t16310_n = t16309_l.length;
				for (int t16311_i = 0; t16311_i < t16310_n; t16311_i++) {
					String style = t16309_l[t16311_i];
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
		List<TreemapClassDef> t16313_l = document.classDefs;
		int t16314_n = t16313_l.length;
		for (int t16315_i = 0; t16315_i < t16314_n; t16315_i++) {
			TreemapClassDef classDef = t16313_l[t16315_i];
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
		List<String> t16317_l = styles!;
		int t16318_n = t16317_l.length;
		for (int t16319_i = 0; t16319_i < t16318_n; t16319_i++) {
			String style = t16317_l[t16319_i];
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
		Uint16List t16321_a = chars(labelStyles);
		int t16322_o = 0;
		int t16323_n = labelStyles.length;
		int t16324_c = 59;
		int t16325_s = 0;
		int t16326_e = CharSpan.splitEnd(t16321_a, t16322_o, t16323_n, t16325_s, t16324_c);
		for (; t16325_s <= t16323_n; t16325_s = t16326_e + 1, t16326_e = CharSpan.splitEnd(t16321_a, t16322_o, t16323_n, t16325_s, t16324_c)) {
			{
				Uint16List style_a = chars(labelStyles);
				int style_o = t16325_s;
				int style_n = t16326_e - t16325_s;
				int colon = SpanIndexOf.indexOfCharSpanChar(style_a, style_o, style_n, 58);
				bool t16330_b = colon < 0;
				if (!t16330_b) {
					int t16327_p = CharSpan.trimCharSpan(style_a, style_o, colon);
					int t16328_o = t16327_p ~/ 67108864;
					int t16329_n = t16327_p % 67108864;
					t16330_b = !CharSpan.sequenceEqual(style_a, t16328_o, t16329_n, chars("font-size"), 0, 9);
				}
				if (t16330_b) {
					continue;
				}
				int t16331_p = CharSpan.trimCharSpan(style_a, style_o + (colon + 1), style_n - (colon + 1));
				int t16332_o = t16331_p ~/ 67108864;
				int t16333_n = t16331_p % 67108864;
				Uint16List value_a = style_a;
				int value_o = t16332_o;
				int value_n = t16333_n;
				if (CharSpan.endsWithCharSpanCharSpan(value_a, value_o, value_n, chars("!important"), 0, 10)) {
					int t16334_p = CharSpan.trimEndCharSpan(value_a, value_o, value_n - "!important".length);
					int t16335_o = t16334_p ~/ 67108864;
					int t16336_n = t16334_p % 67108864;
					int t16337_o = t16335_o;
					int t16338_n = t16336_n;
					value_a = value_a;
					value_o = t16337_o;
					value_n = t16338_n;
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
		List<String?> t16339_a = labelStyles.split(String.fromCharCode(59));
		int t16340_o = 0;
		int t16341_n = t16339_a.length;
		for (int t16342_i = 0; t16342_i < t16341_n; t16342_i++) {
			String style = t16339_a[t16340_o + t16342_i]!;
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
		TextMetrics t16344_new = TextMetrics.ofDoubleDoubleDouble(metrics.width, (metrics.ascent + 0.5).floorToDouble(), (metrics.descent + 0.5).floorToDouble());
		t16344_new.xHeight = metrics.xHeight;
		return t16344_new;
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
