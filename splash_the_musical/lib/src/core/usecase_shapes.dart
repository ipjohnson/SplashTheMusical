// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseShapes {
	static final List<(String, String)?> NoFill = UsecaseShapes.buildNoFill();

	static List<(String, String)?> buildNoFill() {
		return <(String, String)?>[("fill", "none")];
	}

	static void draw(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node) {
		int t17005_s = content.kind;
		if (t17005_s == 0) {
			UsecaseShapes.actor(measure, content, node);
		} else if (t17005_s == 1) {
			UsecaseShapes.ellipse(measure, node);
		} else if (t17005_s == 2) {
			UsecaseShapes.business(measure, content, node);
		} else if (t17005_s == 3) {
			UsecaseShapes.jsonTable(measure, content, node);
		} else {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "No such shape: usecaseSystemBoundary. Please check your syntax.", 0, 0));
		}
	}

	static void actor(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node) {
		FlowchartFont font = node.labelFont ?? measure.font;
		FlowchartLabelBox label = UsecaseShapes.text(measure, node.label, node.labelType, font, measure.wrappingWidth, 0.0);
		String? text = null;
		FlowchartLabelBox? stereotype = ((text = content.stereotype) != null) ? UsecaseShapes.text(measure, "\u00ab${text!}\u00bb", 1, font, measure.wrappingWidth, 0.0) : null;
		double padding = node.padding;
		double stereotypeHeight = (stereotype == null) ? 0.0 : stereotype!.height;
		double contentHeight = (80.0 + label.height) + ((stereotype == null) ? 0.0 : (stereotypeHeight + 2.0));
		double totalWidth = math.max(math.max(56.0, label.width), (stereotype == null) ? 0.0 : stereotype!.width) + (padding * 2.0);
		double totalHeight = contentHeight + (padding * 2.0);
		double contentTop = (-contentHeight) / 2.0;
		double glyphY = contentTop + 36.0;
		List<(FlowchartLabelBox, double, double)> labels = <(FlowchartLabelBox, double, double)>[];
		double nextLabelCenter = (contentTop + 72.0) + 8.0;
		if (stereotype != null) {
			nextLabelCenter += stereotypeHeight / 2.0;
			labels.add((stereotype!, (-stereotype!.width) / 2.0, nextLabelCenter - (stereotypeHeight / 2.0)));
			nextLabelCenter += (stereotypeHeight / 2.0) + 2.0;
		}
		labels.add((label, (-label.width) / 2.0, nextLabelCenter));
		List<ShapeElement> glyph = <ShapeElement>[];
		ShapeBounds? picture = null;
		String variantClass;
		String t17007_s = content.actorType;
		if (t17007_s == "hollow") {
			variantClass = "usecase-actor-hollow";
			ShapeElement t17008_new = ShapeElement();
			t17008_new.kind = 3;
			t17008_new.class_ = "usecase-actor-hollow-head";
			t17008_new.x = 0.0;
			t17008_new.y = -23.0;
			t17008_new.rx = 9.0;
			t17008_new.unpainted = true;
			t17008_new.attributes = UsecaseShapes.NoFill.cast<(String, String)>();
			glyph.add(t17008_new);
			glyph.add(UsecaseShapes.path("M -22 -10 H 22 V 0 H 6 L 22 17 L 13 28 L 0 13 L -13 28 L -22 17 L -6 0 H -22 Z", "usecase-actor-hollow-body", UsecaseShapes.NoFill));
		} else if (t17007_s == "awesome") {
			variantClass = "usecase-actor-awesome";
			glyph.add(UsecaseShapes.path("M 0 -34 C 7.18 -34 13 -28.18 13 -21 C 13 -13.82 7.18 -8 0 -8 C -7.18 -8 -13 -13.82 -13 -21 C -13 -28.18 -7.18 -34 0 -34 Z M -24 25 C -24 7 -14 -3 0 -3 C 14 -3 24 7 24 25 C 24 28 21 30 18 30 H -18 C -21 30 -24 28 -24 25 Z", "usecase-actor-awesome-silhouette", null));
		} else if (t17007_s == "icon") {
			variantClass = "usecase-actor-icon";
			ShapeElement t17009_new = ShapeElement();
			t17009_new.kind = 0;
			t17009_new.class_ = "usecase-actor-icon-frame";
			t17009_new.x = -26.0;
			t17009_new.y = -28.0;
			t17009_new.width = 52.0;
			t17009_new.height = 52.0;
			t17009_new.rx = 4.0;
			t17009_new.ry = 4.0;
			t17009_new.unpainted = true;
			glyph.add(t17009_new);
			double top = (glyphY + (-2.0)) - 21.0;
			picture = ShapeBounds.ofDoubleDoubleDoubleDouble(-21.0, top, 21.0, top + 42.0);
		} else {
			variantClass = "usecase-actor-shape usecase-actor-normal";
			glyph.add(UsecaseShapes.path("M 0 -12 C 6.627 -12 12 -17.373 12 -24 C 12 -30.627 6.627 -36 0 -36 C -6.627 -36 -12 -30.627 -12 -24 C -12 -17.373 -6.627 -12 0 -12 Z M 0 -12 V 8 M -17 -5 H 17 M 0 8 L -15 28 M 0 8 L 15 28", "usecase-actor-stick", null));
		}
		if (content.business) {
			glyph.add(UsecaseShapes.path(UsecaseShapes.businessMarker(content.actorType), "usecase-business-marker usecase-actor-business-marker", UsecaseShapes.NoFill));
		}
		ShapeElement outline = ShapeElement();
		outline.kind = 0;
		outline.class_ = "usecase-actor-outline";
		outline.x = (-totalWidth) / 2.0;
		outline.y = (-totalHeight) / 2.0;
		outline.width = totalWidth;
		outline.height = totalHeight;
		outline.attributes = <(String, String)>[("opacity", "0")];
		ShapeElement group = ShapeElement();
		group.kind = 7;
		group.class_ = "usecase-actor-glyph ${variantClass}";
		group.translate = ShapePoint.ofDoubleDouble(0.0, glyphY);
		group.children = glyph;
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = totalWidth;
		geometry.height = totalHeight;
		geometry.bounds = ShapeBounds.ofDoubleDoubleDoubleDouble((-totalWidth) / 2.0, (-totalHeight) / 2.0, totalWidth / 2.0, totalHeight / 2.0);
		geometry.elements = <ShapeElement>[outline, group];
		geometry.intersect = ShapeIntersect.rect;
		geometry.picture = picture;
		node.geometry = geometry;
		node.labels = labels;
		node.width = totalWidth;
		node.height = totalHeight;
	}

	static String businessMarker(String actorType) {
		if (actorType == "icon") {
			return "M 12 -8 L 26 -26";
		}
		(double, double) t17010_t = (actorType == "hollow") ? (-23.0, 9.0) : ((actorType == "awesome") ? (-21.0, 13.0) : (-24.0, 12.0));
		double centerY = t17010_t.$1;
		double radius = t17010_t.$2;
		double Angle = 1.0471975511965976;
		double Ratio = 0.6;
		double centerOffset = radius * 0.6;
		double halfChord = radius * math.sqrt(0.64);
		double directionX = JsMath.cos(1.0471975511965976);
		double directionY = -JsMath.sin(1.0471975511965976);
		double centerX = centerOffset * (-directionY);
		double markerCenterY = centerY + (centerOffset * directionX);
		double deltaX = halfChord * directionX;
		double deltaY = halfChord * directionY;
		return "M ${UsecaseShapes.js(centerX - deltaX)} ${UsecaseShapes.js(markerCenterY - deltaY)} L ${UsecaseShapes.js(centerX + deltaX)} ${UsecaseShapes.js(markerCenterY + deltaY)}";
	}

	static void ellipse(FlowchartMeasure measure, FlowNode node) {
		FlowchartLabelBox label = UsecaseShapes.nodeLabel(measure, node);
		double padding = node.padding / 2.0;
		double rx = (label.width / 2.0) + (padding * 2.0);
		double ry = (label.height / 2.0) + (padding * 2.0);
		ShapeElement ellipse = ShapeElement();
		ellipse.kind = 4;
		ellipse.class_ = "basic label-container";
		ellipse.x = 0.0;
		ellipse.y = 0.0;
		ellipse.rx = rx;
		ellipse.ry = ry;
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = rx * 2.0;
		geometry.height = ry * 2.0;
		geometry.bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(-rx, -ry, rx, ry);
		geometry.elements = <ShapeElement>[ellipse];
		geometry.label = label.toShapeLabel();
		geometry.labelTranslate = ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0);
		geometry.intersect = ShapeIntersect.ellipse(rx, ry);
		node.geometry = geometry;
		node.labelBox = label;
		node.width = rx * 2.0;
		node.height = ry * 2.0;
	}

	static void business(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node) {
		FlowchartFont font = node.labelFont ?? measure.font;
		FlowchartLabelBox label = UsecaseShapes.nodeLabel(measure, node);
		String? text = null;
		FlowchartLabelBox? stereotype = ((text = content.stereotype) != null) ? UsecaseShapes.text(measure, "\u00ab${text!}\u00bb", 1, font, measure.wrappingWidth, 0.0) : null;
		int labelGap = (stereotype == null) ? 0 : 2;
		double labelHeight = (label.height + ((stereotype == null) ? 0.0 : stereotype!.height)) + (labelGap.toDouble());
		double labelWidth = math.max(label.width, (stereotype == null) ? 0.0 : stereotype!.width);
		double padding = node.padding / 2.0;
		double rx = (labelWidth / 2.0) + (padding * 2.0);
		double ry = (labelHeight / 2.0) + (padding * 2.0);
		double markerInset = math.min(math.max(padding / 5.0, 1.0), padding / 2.0);
		double markerStartX = (labelWidth / 2.0) + markerInset;
		double markerEndX = rx - markerInset;
		double startX = markerStartX / rx;
		double endX = markerEndX / rx;
		double markerStartY = ry * math.sqrt(math.max(0.0, 1.0 - (startX * startX)));
		double markerEndY = (-ry) * math.sqrt(math.max(0.0, 1.0 - (endX * endX)));
		List<(FlowchartLabelBox, double, double)> labels = <(FlowchartLabelBox, double, double)>[];
		if (stereotype != null) {
			labels.add((stereotype!, (-stereotype!.width) / 2.0, (-labelHeight) / 2.0));
		}
		labels.add((label, (-label.width) / 2.0, (labelHeight / 2.0) - label.height));
		ShapeElement ellipse = ShapeElement();
		ellipse.kind = 4;
		ellipse.class_ = "basic label-container usecase-business-ellipse";
		ellipse.x = 0.0;
		ellipse.y = 0.0;
		ellipse.rx = rx;
		ellipse.ry = ry;
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = rx * 2.0;
		geometry.height = ry * 2.0;
		geometry.bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(-rx, -ry, rx, ry);
		geometry.elements = <ShapeElement>[ellipse, UsecaseShapes.path("M ${UsecaseShapes.js(markerStartX)} ${UsecaseShapes.js(markerStartY)} L ${UsecaseShapes.js(markerEndX)} ${UsecaseShapes.js(markerEndY)}", "usecase-business-marker", UsecaseShapes.NoFill)];
		geometry.intersect = ShapeIntersect.ellipse(rx, ry);
		node.geometry = geometry;
		node.labels = labels;
		node.width = rx * 2.0;
		node.height = ry * 2.0;
	}

	static void jsonTable(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node) {
		FlowchartLabelBox title = UsecaseShapes.nodeLabel(measure, node);
		List<(FlowchartLabelBox, FlowchartLabelBox)> rows = <(FlowchartLabelBox, FlowchartLabelBox)>[];
		double wrap = content.cellWrapWidth;
		List<UsecaseJsonRow> t17012_l = content.rows ?? (<UsecaseJsonRow>[]);
		int t17013_n = t17012_l.length;
		for (int t17014_i = 0; t17014_i < t17013_n; t17014_i++) {
			UsecaseJsonRow row = t17012_l[t17014_i];
			{
				rows.add((UsecaseShapes.text(measure, row.key, 1, measure.font, wrap, 0.0), UsecaseShapes.text(measure, row.value, 1, measure.font, wrap, 0.0)));
			}
		}
		double widestKey = 0.0;
		double widestValue = 0.0;
		List<(FlowchartLabelBox, FlowchartLabelBox)> t17015_l = rows;
		int t17016_n = t17015_l.length;
		for (int t17017_i = 0; t17017_i < t17016_n; t17017_i++) {
			(FlowchartLabelBox, FlowchartLabelBox) t17018_e = t17015_l[t17017_i];
			FlowchartLabelBox row_1 = t17018_e.$1;
			FlowchartLabelBox row_2 = t17018_e.$2;
			{
				if (row_1.width > widestKey) {
					widestKey = row_1.width;
				}
				if (row_2.width > widestValue) {
					widestValue = row_2.width;
				}
			}
		}
		double keyWidth = widestKey + 16.0;
		double measuredValueWidth = widestValue + 16.0;
		double titleWidth = title.width + 16.0;
		double innerWidth = math.max(titleWidth, keyWidth + measuredValueWidth);
		double valueWidth = measuredValueWidth + math.max(0.0, (innerWidth - keyWidth) - measuredValueWidth);
		double titleHeight = title.height + 8.0;
		List<double> rowHeights = <double>[];
		double rowsHeight = 0.0;
		List<(FlowchartLabelBox, FlowchartLabelBox)> t17019_l = rows;
		int t17020_n = t17019_l.length;
		for (int t17021_i = 0; t17021_i < t17020_n; t17021_i++) {
			(FlowchartLabelBox, FlowchartLabelBox) t17022_e = t17019_l[t17021_i];
			FlowchartLabelBox row_1 = t17022_e.$1;
			FlowchartLabelBox row_2 = t17022_e.$2;
			{
				double rowHeight = math.max(row_1.height, row_2.height) + 8.0;
				rowHeights.add(rowHeight);
				rowsHeight += rowHeight;
			}
		}
		double innerHeight = titleHeight + rowsHeight;
		double borderWidth = UsecaseShapes.borderWidth(node);
		double totalWidth = innerWidth + (borderWidth * 2.0);
		double totalHeight = innerHeight + (borderWidth * 2.0);
		double left = (-innerWidth) / 2.0;
		double top = (-innerHeight) / 2.0;
		List<ShapeElement> grid = <ShapeElement>[UsecaseShapes.cell("usecase-json-cell usecase-json-title-cell", left, top, innerWidth, titleHeight)];
		List<(FlowchartLabelBox, double, double)> labels = <(FlowchartLabelBox, double, double)>[(title, (-title.width) / 2.0, (top + (titleHeight / 2.0)) - (title.height / 2.0))];
		double rowTop = top + titleHeight;
		for (int i = 0; i < rows.length; i++) {
			(FlowchartLabelBox, FlowchartLabelBox) t17023_t = rows[i];
			FlowchartLabelBox? key = t17023_t.$1;
			FlowchartLabelBox? value = t17023_t.$2;
			double rowHeight = rowHeights[i];
			ShapeElement t17024_new = ShapeElement();
			t17024_new.kind = 7;
			t17024_new.class_ = "usecase-json-row";
			t17024_new.translate = ShapePoint.ofDoubleDouble(0.0, rowTop);
			t17024_new.children = <ShapeElement>[UsecaseShapes.cell("usecase-json-cell usecase-json-key-cell", left, 0.0, keyWidth, rowHeight), UsecaseShapes.cell("usecase-json-cell usecase-json-value-cell", left + keyWidth, 0.0, valueWidth, rowHeight)];
			grid.add(t17024_new);
			labels.add((key!, (left + (keyWidth / 2.0)) - (key!.width / 2.0), (rowTop + (rowHeight / 2.0)) - (key!.height / 2.0)));
			labels.add((value!, ((left + keyWidth) + (valueWidth / 2.0)) - (value!.width / 2.0), (rowTop + (rowHeight / 2.0)) - (value!.height / 2.0)));
			rowTop += rowHeight;
		}
		ShapeElement border = UsecaseShapes.cell("label-container usecase-json-border", (-totalWidth) / 2.0, (-totalHeight) / 2.0, totalWidth, totalHeight);
		ShapeElement table = ShapeElement();
		table.kind = 7;
		table.class_ = "usecase-json-table-grid";
		table.children = grid;
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = totalWidth;
		geometry.height = totalHeight;
		geometry.bounds = ShapeBounds.ofDoubleDoubleDoubleDouble((-totalWidth) / 2.0, (-totalHeight) / 2.0, totalWidth / 2.0, totalHeight / 2.0);
		geometry.elements = <ShapeElement>[border, table];
		geometry.intersect = ShapeIntersect.rect;
		node.geometry = geometry;
		node.labels = labels;
		node.width = totalWidth;
		node.height = totalHeight;
	}

	static double borderWidth(FlowNode node) {
		String? style = FlowchartStyles.styleValue(node.cssCompiledStyles, node.cssStyles, "stroke-width");
		String? value = (style == null) ? null : StringTrim.trimString(style!);
		if (value == null) {
			return 1.0;
		}
		int end = 0;
		int t17025_p;
		while ((end < value!.length) && (CharIsAscii.isAsciiDigit(value!.codeUnitAt(end)) || ((((((t17025_p = value!.codeUnitAt(end)) == 46) || (t17025_p == 45)) || (t17025_p == 43)) || (t17025_p == 101)) || (t17025_p == 69)))) {
			end++;
		}
		Float64List width = Float64List(1);
		return (((doubleTryParse(value!.substring(0, 0 + end), 167, width)) && width[0].isFinite) && (width[0] >= 0.0)) ? width[0] : 1.0;
	}

	static ShapeElement cell(String cls, double x, double y, double width, double height) {
		ShapeElement t17026_new = ShapeElement();
		t17026_new.kind = 0;
		t17026_new.class_ = cls;
		t17026_new.x = x;
		t17026_new.y = y;
		t17026_new.width = width;
		t17026_new.height = height;
		return t17026_new;
	}

	static ShapeElement path(String data, String cls, List<(String, String)?>? attributes) {
		ShapeElement t17027_new = ShapeElement();
		t17027_new.kind = 2;
		t17027_new.class_ = cls;
		t17027_new.pathData = data;
		t17027_new.unpainted = true;
		t17027_new.attributes = attributes?.cast<(String, String)>();
		return t17027_new;
	}

	static FlowchartLabelBox nodeLabel(FlowchartMeasure measure, FlowNode node) {
		return UsecaseShapes.text(measure, node.label, node.labelType, node.labelFont ?? measure.font, measure.wrappingWidth, (node.label.length > 0) ? measure.minNodeWidth : 0.0);
	}

	static FlowchartLabelBox text(FlowchartMeasure measure, String text, int type, FlowchartFont font, double wrapWidth, double minWidth) {
		FlowchartLabelBox box = measure.nodeHtmlLabels ? FlowchartLabelText.measure(FlowchartLabelText.lines(text, type, true, measure.markdownAutoWrap), font, wrapWidth, minWidth, true, 0.0) : FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(text, type), font, wrapWidth, minWidth, false);
		box.fontSize = font.size;
		return box;
	}

	static String js(double value) {
		return JsNumber.toString_(value);
	}
}
