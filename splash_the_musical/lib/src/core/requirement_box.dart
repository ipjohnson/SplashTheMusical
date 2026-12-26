// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementBox {

	static void draw(FlowchartMeasure measure, RequirementBoxContent content, FlowNode node) {
		bool html = measure.nodeHtmlLabels;
		bool boldStyle = RequirementBox.isBold(FlowchartStyles.styleValue(node.cssCompiledStyles, node.cssStyles, "font-weight"));
		List<(FlowchartLabelBox, double, double)> texts = <(FlowchartLabelBox, double, double)>[];
		ShapeBounds bounds = ShapeBounds.none;
		double add(String text, double yOffset, bool bold) {
			if (text.length == 0) {
				return 0.0;
			}
			FlowchartLabelBox box = RequirementBox.text(measure, content.configFont, text, bold || boldStyle, html);
			double height = html ? box.height : (box.height + 6.0);
			double x = (-box.width) / 2.0;
			double y = ((-height) / 2.0) + yOffset;
			texts.add((box, x, y));
			double top = y + (html ? 0.0 : box.y);
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, top, x + box.width, top + box.height));
			return height;
		}
		double typeHeight = add(content.type, 0.0, false);
		double accumulated = typeHeight;
		double nameHeight = add(content.name, accumulated, true);
		accumulated += nameHeight + 20.0;
		for (int i = 0; i < content.body.length; i++) {
			double height = add(content.body[i], accumulated, false);
			if (i < (content.body.length - 1)) {
				accumulated += height;
			}
		}
		double totalWidth = (bounds.isEmpty ? 0.0 : bounds.width) + 20.0;
		double totalHeight = (bounds.isEmpty ? 0.0 : bounds.height) + 20.0;
		double x0 = (-totalWidth) / 2.0;
		double y0 = (-totalHeight) / 2.0;
		List<(FlowchartLabelBox, double, double)> labels = <(FlowchartLabelBox, double, double)>[];
		for (int i = 0; i < texts.length; i++) {
			(FlowchartLabelBox, double, double) t14342_t = texts[i];
			FlowchartLabelBox? box = t14342_t.$1;
			double x = t14342_t.$2;
			double y = t14342_t.$3;
			box!.alignStart = i >= 2;
			labels.add((box!, (i < 2) ? x : (x0 + 10.0), (y - (totalHeight / 2.0)) + 20.0));
		}
		bool divided = accumulated > ((typeHeight + nameHeight) + 20.0);
		double lineY = ((y0 + typeHeight) + nameHeight) + 20.0;
		node.labels = labels;
		HandDrawn? hand = null;
		if ((hand = measure.handDrawn) != null) {
			hand!.queue(2 + content.body.length, () {
				RoughOptions options = hand!.nodeOverrides(node.cssCompiledStyles, node.cssStyles);
				RoughDrawable rect = RoughGenerator.rectangle(x0, y0, totalWidth, totalHeight, options);
				ShapeElement outer = ShapeElement();
				outer.kind = 0;
				outer.class_ = "basic label-container outer-path";
				outer.rough = true;
				outer.x = x0;
				outer.y = y0;
				outer.width = totalWidth;
				outer.height = totalHeight;
				outer.drawable = rect;
				List<ShapeElement> rough = <ShapeElement>[outer];
				if (divided) {
					RoughDrawable line = RoughGenerator.line(x0, lineY, x0 + totalWidth, lineY, options);
					ShapeElement t14344_new = ShapeElement();
					t14344_new.kind = 5;
					t14344_new.class_ = "divider";
					t14344_new.rough = true;
					t14344_new.x = x0;
					t14344_new.y = lineY;
					t14344_new.width = x0 + totalWidth;
					t14344_new.height = lineY;
					t14344_new.drawable = line;
					rough.add(t14344_new);
				}
				RequirementBox.place(node, ShapeDrawings.boundsOf(rough, null, ShapePoint()), rough);
			});
			return;
		}
		RequirementBox.place(node, ShapeBounds.ofDoubleDoubleDoubleDouble(x0, y0, x0 + totalWidth, y0 + totalHeight), RequirementBox.classic(measure, node, x0, y0, totalWidth, totalHeight, divided, lineY));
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

	static List<ShapeElement> classic(FlowchartMeasure measure, FlowNode node, double x0, double y0, double totalWidth, double totalHeight, bool divided, double lineY) {
		RoughPaint paint = RoughOutline.paint(node);
		ShapeElement t14345_new = ShapeElement();
		t14345_new.kind = 0;
		t14345_new.class_ = "basic label-container outer-path";
		t14345_new.rough = true;
		t14345_new.x = x0;
		t14345_new.y = y0;
		t14345_new.width = totalWidth;
		t14345_new.height = totalHeight;
		t14345_new.roughjs = paint;
		List<ShapeElement> elements = <ShapeElement>[t14345_new];
		if (divided) {
			double Thickness = 0.02;
			ShapeElement divider;
			if (measure.look == "neo") {
				ShapeElement t14346_new = ShapeElement();
				t14346_new.kind = 1;
				t14346_new.class_ = "divider";
				t14346_new.points = <ShapePoint>[ShapePoint.ofDoubleDouble(x0, lineY), ShapePoint.ofDoubleDouble(x0 + totalWidth, lineY), ShapePoint.ofDoubleDouble(x0 + totalWidth, lineY + 0.02), ShapePoint.ofDoubleDouble(x0, lineY + 0.02)];
				t14346_new.roughjs = paint;
				divider = t14346_new;
			} else {
				ShapeElement t14347_new = ShapeElement();
				t14347_new.kind = 5;
				t14347_new.class_ = "divider";
				t14347_new.x = x0;
				t14347_new.y = lineY;
				t14347_new.width = x0 + totalWidth;
				t14347_new.height = lineY;
				t14347_new.roughjs = paint;
				divider = t14347_new;
			}
			elements.add(divider);
		}
		return elements;
	}

	static bool isBold(String? weight) {
		if (weight == null) {
			return false;
		}
		weight = StringTrim.trimString(StringReplace.replaceStringStringString(weight!, "!important", ""));
		Int32List number = Int32List(1);
		String t14348_p;
		return (((t14348_p = weight!) == "bold") || (t14348_p == "bolder")) || (IntParse.tryParseStringIntOutInt(weight!, 0, number) && (number[0] >= 600));
	}

	static FlowchartLabelBox text(FlowchartMeasure measure, FontSpec configFont, String text, bool bold, bool html) {
		double width = MermaidText.calculateTextWidth(chars(text), 0, text.length, configFont, measure.font.measurer) + 50.0;
		List<List<LabelRun>> lines = html ? FlowchartLabelText.lines(text, 2, true, measure.markdownAutoWrap) : FlowchartLabels.svgLines(text, 2);
		if (bold) {
			for (int i = 0; i < lines.length; i++) {
				List<LabelRun> bolded = <LabelRun>[];
				List<LabelRun> t14349_l = lines[i];
				int t14350_n = t14349_l.length;
				for (int t14351_i = 0; t14351_i < t14350_n; t14351_i++) {
					LabelRun run = t14349_l[t14351_i];
					{
						LabelRun t14352_new = run.copy();
						t14352_new.bold = true;
						bolded.add(t14352_new);
					}
				}
				lines[i] = bolded;
			}
		}
		FlowchartLabelBox box = html ? FlowchartLabelText.measure(lines, measure.font, width, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(lines, measure.font, width, 0.0, false);
		box.atTextOrigin = !html;
		return box;
	}
}
