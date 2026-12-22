// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ClassBox {

	static void measure(FlowchartMeasure measure, FlowNode node, ClassBoxContent content) {
		bool html = measure.nodeHtmlLabels;
		double padding = content.padding;
		double gap = padding;
		int textPadding = html ? 0 : 3;
		int members = content.members.length;
		int methods = content.methods.length;
		bool empty = (members == 0) && (methods == 0);
		ClassBoxTextGroup annotation = ClassBoxTextGroup();
		String? annotationText = null;
		if ((annotationText = content.annotation) != null) {
			annotation.add(ClassBox.text(measure, "\u00ab${annotationText!}\u00bb", false, false, false), 0.0);
		}
		ClassBoxTextGroup label = ClassBoxTextGroup();
		label.add(ClassBox.text(measure, content.label, true, false, false), 0.0);
		ClassBoxTextGroup memberGroup = ClassBoxTextGroup();
		double yOffset = 0.0;
		List<ClassBoxLine> t7877_l = content.members;
		int t7878_n = t7877_l.length;
		for (int t7879_i = 0; t7879_i < t7878_n; t7879_i++) {
			ClassBoxLine member = t7877_l[t7879_i];
			{
				yOffset += memberGroup.add(ClassBox.text(measure, member.text, false, member.italic, member.underline), yOffset) + (textPadding.toDouble());
			}
		}
		double membersHeight = (memberGroup.bounds.isEmpty || (memberGroup.bounds.height <= 0.0)) ? (gap / 2.0) : memberGroup.bounds.height;
		ClassBoxTextGroup methodGroup = ClassBoxTextGroup();
		double methodsOffset = 0.0;
		List<ClassBoxLine> t7880_l = content.methods;
		int t7881_n = t7880_l.length;
		for (int t7882_i = 0; t7882_i < t7881_n; t7882_i++) {
			ClassBoxLine method = t7880_l[t7882_i];
			{
				methodsOffset += methodGroup.add(ClassBox.text(measure, method.text, false, method.italic, method.underline), methodsOffset) + (textPadding.toDouble());
			}
		}
		double annotationHeight = annotation.height;
		double labelHeight = label.height;
		List<(ClassBoxTextGroup, double, double)?> helperOffsets = <(ClassBoxTextGroup, double, double)?>[(annotation, (-annotation.width) / 2.0, 0.0), (label, (-label.width) / 2.0, annotationHeight), (memberGroup, 0.0, (annotationHeight + labelHeight) + (gap * 2.0)), (methodGroup, 0.0, (annotationHeight + labelHeight) + ((membersHeight != 0.0) ? (membersHeight + (gap * 4.0)) : (gap * 2.0)))];
		ShapeBounds bbox = ShapeBounds.none;
		List<(ClassBoxTextGroup, double, double)?> t7883_l = helperOffsets;
		int t7884_n = t7883_l.length;
		for (int t7885_i = 0; t7885_i < t7884_n; t7885_i++) {
			(ClassBoxTextGroup, double, double) t7886_e = t7883_l[t7885_i]!;
			ClassBoxTextGroup group = t7886_e.$1;
			double x = t7886_e.$2;
			double y = t7886_e.$3;
			{
				if (!group!.bounds.isEmpty) {
					bbox = bbox.union(group!.bounds.offset(ShapePoint.ofDoubleDouble(x, y)));
				}
			}
		}
		double bboxWidth = bbox.isEmpty ? 0.0 : bbox.width;
		double bboxHeight = bbox.isEmpty ? 0.0 : bbox.height;
		bool renderExtraBox = empty && (!content.hideEmptyMembersBox);
		double w = bboxWidth;
		double h = bboxHeight;
		if (empty) {
			h += gap;
		} else if ((members > 0) && (methods == 0)) {
			h += gap * 2.0;
		}
		double left = (-w) / 2.0;
		double top = (-h) / 2.0;
		double extraHeight = renderExtraBox ? (padding * 2.0) : (empty ? (-padding) : 0.0);
		double shift = renderExtraBox ? padding : (empty ? ((-padding) / 2.0) : 0.0);
		double rectX = left - padding;
		double rectY = (top - padding) - shift;
		double rectWidth = w + (2.0 * padding);
		double rectHeight = (h + (2.0 * padding)) + extraHeight;
		double less = renderExtraBox ? (padding / 2.0) : 0.0;
		double annotationGroupHeight = annotation.height - less;
		double labelGroupHeight = label.height - less;
		double membersGroupHeight = memberGroup.height - less;
		List<FlowLabelGroup?> labelGroups = List<FlowLabelGroup?>.filled(helperOffsets.length, null);
		for (int i = 0; i < helperOffsets.length; i++) {
			(ClassBoxTextGroup, double, double) t7887_t = helperOffsets[i]!;
			ClassBoxTextGroup? group = t7887_t.$1;
			double translateY = t7887_t.$3;
			double readY = (identical(group!, annotation)) ? 0.0 : translateY;
			double newY = ((readY + top) + padding) - shift;
			if (identical(group!, methodGroup)) {
				newY = ((((annotationGroupHeight + labelGroupHeight) + math.max(membersGroupHeight, gap / 2.0)) + top) + (gap * 4.0)) + padding;
			}
			if (empty && content.hideEmptyMembersBox) {
				newY = (content.annotation != null) ? (readY - gap) : readY;
			}
			if (!html) {
				newY -= 4.0;
			}
			double newX = ((identical(group!, annotation)) || (identical(group!, label))) ? ((-group!.width) / 2.0) : left;
			labelGroups[i] = FlowLabelGroup.ofStringDoubleDoubleIReadOnlyList(ClassBox.groupClass(i), newX, newY, group!.texts);
		}
		bool neoLine = (measure.look == "neo") && (!content.useGradient);
		String dividerClass = neoLine ? "divider neo-line" : "divider";
		bool dividers = (!empty) || renderExtraBox;
		double firstLineY = ((annotationGroupHeight + labelGroupHeight) + top) + padding;
		double secondLineY = ((((annotationGroupHeight + labelGroupHeight) + membersGroupHeight) + top) + (gap * 2.0)) + padding;
		node.labelGroups = labelGroups.cast<FlowLabelGroup>();
		HandDrawn? hand = null;
		if ((hand = measure.handDrawn) != null) {
			int texts = (((content.annotation == null) ? 1 : 2) + members) + methods;
			hand!.queue(texts, () {
				RoughOptions options = hand!.nodeOverrides(node.cssCompiledStyles, node.cssStyles);
				RoughDrawable rect = RoughGenerator.rectangle(rectX, rectY, rectWidth, rectHeight, options);
				ShapeBounds drawn = PathBounds.measureRoughDrawable(rect);
				ShapeElement outer = ShapeElement();
				outer.kind = 0;
				outer.class_ = "basic label-container outer-path";
				outer.rough = true;
				outer.x = rectX;
				outer.y = rectY;
				outer.width = rectWidth;
				outer.height = rectHeight;
				outer.drawable = rect;
				List<ShapeElement> rough = <ShapeElement>[outer];
				if (dividers) {
					rough.add(ClassBox.roughDivider(dividerClass, drawn, firstLineY, options));
					rough.add(ClassBox.roughDivider(dividerClass, drawn, secondLineY, options));
				}
				ClassBox.place(node, ShapeDrawings.boundsOf(rough, null, ShapePoint()), rough);
			});
			return;
		}
		RoughPaint paint = RoughOutline.paint(node);
		ShapeElement outerRect = ShapeElement();
		outerRect.kind = 0;
		outerRect.class_ = "basic label-container outer-path";
		outerRect.x = rectX;
		outerRect.y = rectY;
		outerRect.width = rectWidth;
		outerRect.height = rectHeight;
		outerRect.roughjs = paint;
		List<ShapeElement> elements = <ShapeElement>[outerRect];
		if (dividers) {
			elements.add(ClassBox.divider(dividerClass, rectX, rectWidth, firstLineY, paint));
			elements.add(ClassBox.divider(dividerClass, rectX, rectWidth, secondLineY, paint));
		}
		ClassBox.place(node, ShapeBounds.ofDoubleDoubleDoubleDouble(rectX, rectY, rectX + rectWidth, rectY + rectHeight), elements);
	}

	static String groupClass(int index) {
		return (index == 0) ? "annotation-group text" : ((index == 1) ? "label-group text" : ((index == 2) ? "members-group text" : "methods-group text"));
	}

	static void place(FlowNode node, ShapeBounds bounds, List<ShapeElement> elements) {
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = bounds.width;
		geometry.height = bounds.height;
		geometry.bounds = bounds;
		geometry.elements = elements;
		geometry.intersect = ShapeIntersect.rect;
		node.geometry = geometry;
		node.width = bounds.width;
		node.height = bounds.height;
	}

	static ShapeElement roughDivider(String cls, ShapeBounds rect, double y, RoughOptions options) {
		double right = rect.minX + rect.width;
		RoughDrawable line = RoughGenerator.line(rect.minX, y, right, y + 0.001, options);
		ShapeElement t7889_new = ShapeElement();
		t7889_new.kind = 5;
		t7889_new.class_ = cls;
		t7889_new.rough = true;
		t7889_new.x = rect.minX;
		t7889_new.y = y;
		t7889_new.width = right;
		t7889_new.height = y + 0.001;
		t7889_new.drawable = line;
		return t7889_new;
	}

	static ShapeElement divider(String cls, double x, double width, double y, RoughPaint paint) {
		ShapeElement t7890_new = ShapeElement();
		t7890_new.kind = 5;
		t7890_new.class_ = cls;
		t7890_new.x = x;
		t7890_new.y = y;
		t7890_new.width = x + width;
		t7890_new.height = y + 0.02;
		t7890_new.roughjs = paint;
		return t7890_new;
	}

	static FlowchartLabelBox text(FlowchartMeasure measure, String text, bool bold, bool italic, bool underline) {
		bool html = measure.nodeHtmlLabels;
		if ((!html) && text.startsWith(String.fromCharCode(92))) {
			text = text.substring(1, text.length);
		} else {
			int t7891_p = 0;
			if (((html && (text.length > 1)) && (text.codeUnitAt(0) == 92)) && (((((t7891_p = text.codeUnitAt(1)) == 43) || (t7891_p == 45)) || (t7891_p == 35)) || (t7891_p == 126))) {
				text = text.substring(1, text.length);
			}
		}
		text = FlowchartLabels.sanitizedString(text);
		List<List<LabelRun>> lines = html ? FlowchartLabelText.lines(text, 2, true, measure.markdownAutoWrap) : FlowchartLabels.svgLines(text, 2);
		if (bold || italic) {
			for (int i = 0; i < lines.length; i++) {
				List<LabelRun> runs = <LabelRun>[];
				List<LabelRun> t7892_l = lines[i];
				int t7893_n = t7892_l.length;
				for (int t7894_i = 0; t7894_i < t7893_n; t7894_i++) {
					LabelRun run = t7892_l[t7894_i];
					{
						LabelRun t7895_new = run.copy();
						t7895_new.bold = run.bold || bold;
						t7895_new.italic = run.italic || italic;
						runs.add(t7895_new);
					}
				}
				lines[i] = runs;
			}
		}
		FlowchartLabelBox box = html ? FlowchartLabelText.measure(lines, measure.font, double.infinity, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(lines, measure.font, double.infinity, 0.0, false);
		box.underline = underline;
		box.atTextOrigin = !html;
		return box;
	}
}
