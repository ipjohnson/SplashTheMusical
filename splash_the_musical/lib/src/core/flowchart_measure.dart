// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartMeasure {
	static const double DefaultWrapWidth = 200.0;
	static const double DummySize = 0.10000000149011612;
	static const double PicturedLabelPadding = 2.0;
	static const double ImageSizeFactor = 5.0;
	static const double DefaultImageSide = 48.0;
	double? _configWrappingWidth = null;
	double _wrappingWidth = 0.0;
	double _imageSize = 0.0;
	double _minNodeWidth = 0.0;
	double? _themeRadius = null;
	ShapeColors _colors = ShapeColors();
	bool _flowchartHtmlLabels = false;
	bool _markdownAutoWrap = false;
	final Set<String> _boxedClasses = <String>{};
	late final String svgId;
	int colorSlots = 0;
	late final String diagramType;
	late final String look;
	double padding = 0.0;
	String? lineColor = null;
	late final List<String?> badgeTextColors;
	bool nodeHtmlLabels = false;
	bool edgeHtmlLabels = false;
	late final FlowchartFont font;
	double? edgeLabelFontSize = null;
	double edgeLabelPaddingX = 0.0;
	bool labelGroupBoxed = false;
	bool svgLabelsStartAnchored = false;
	ErBoxSettings? erBox = null;
	HandDrawn? handDrawn = null;

	FlowchartMeasure(MermaidConfig config, String svgId, String diagramType, ITextMeasurer measurer, List<FlowchartClass>? classes, (double?, double?)? nodeLabels, Checkpoint checkpoint) {
		List<FlowchartClass> t10352_l = classes ?? (<FlowchartClass>[]);
		int t10353_n = t10352_l.length;
		for (int t10354_i = 0; t10354_i < t10353_n; t10354_i++) {
			FlowchartClass definition = t10352_l[t10354_i];
			{
				if (definition.styles.any(FlowchartMeasure.boxesInline)) {
					this._boxedClasses.add(definition.id);
				}
			}
		}
		this.svgId = svgId;
		this.diagramType = diagramType;
		this.look = config.look ?? "classic";
		this.nodeHtmlLabels = config.htmlLabels ?? true;
		this.edgeHtmlLabels = config.htmlLabels ?? (config.flowchart.htmlLabels ?? true);
		this._flowchartHtmlLabels = config.flowchart.htmlLabels ?? false;
		this._configWrappingWidth = (nodeLabels != null) ? nodeLabels!.$1 : config.flowchart.wrappingWidth;
		this._wrappingWidth = FlowchartMeasure.truthy(this._configWrappingWidth) ? this._configWrappingWidth! : 200.0;
		this._imageSize = 5.0 * (config.fontSize ?? 16.0);
		this._minNodeWidth = ((nodeLabels != null) ? nodeLabels!.$2 : config.flowchart.minNodeWidth) ?? 0.0;
		this._markdownAutoWrap = config.markdownAutoWrap ?? true;
		this.padding = FlowchartMeasure.truthy(config.flowchart.padding) ? config.flowchart.padding! : 8.0;
		this.lineColor = FlowchartMeasure.themeString(config, "lineColor");
		this.badgeTextColors = <String?>[FlowchartMeasure.themeString(config, "background"), FlowchartMeasure.themeString(config, "primaryTextColor")];
		String family = FlowchartMeasure.themeString(config, "fontFamily") ?? (config.fontFamily ?? "\"trebuchet ms\", verdana, arial, sans-serif");
		double size = FlowchartMeasure.parseFontSize(FlowchartMeasure.themeString(config, "fontSize")) ?? (config.fontSize ?? 16.0);
		FlowchartFont t10355_new = FlowchartFont(measurer, StringTrim.trimEndStringChar(family, 59), size);
		t10355_new.checkpoint = checkpoint;
		this.font = t10355_new;
		this._themeRadius = FlowchartMeasure.parseFontSize(FlowchartMeasure.themeString(config, "radius"));
		this._colors = ShapeColors.ofStringStringStringString(FlowchartMeasure.themeString(config, "lineColor"), FlowchartMeasure.themeString(config, "mainBkg"), FlowchartMeasure.themeString(config, "nodeBorder"), FlowchartMeasure.themeString(config, "stateBorder"));
		this.colorSlots = FlowchartStyles.isColorTheme(config) ? FlowchartStyles.paletteLength(config) : 0;
	}

	double get wrappingWidth {
		return this._wrappingWidth;
	}

	double get minNodeWidth {
		return this._minNodeWidth;
	}

	bool get markdownAutoWrap {
		return this._markdownAutoWrap;
	}

	FlowchartLabelBox text(String text, int type, double wrapWidth, bool html, FlowchartFont? font) {
		return html ? FlowchartLabelText.measure(FlowchartLabelText.lines(text, type, true, this._markdownAutoWrap), font ?? this.font, wrapWidth, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(text, type), font ?? this.font, wrapWidth, 0.0, false);
	}

	void node(FlowNode node, String direction, double? width, double? height, ShapeGeometry Function(ShapeNode)? draw) {
		if (node.shape == "labelRect") {
			ShapeElement dummy = ShapeElement();
			dummy.kind = 0;
			dummy.width = FlowchartMeasure.DummySize;
			dummy.height = FlowchartMeasure.DummySize;
			ShapeGeometry dummyGeometry = ShapeGeometry();
			dummyGeometry.width = FlowchartMeasure.DummySize;
			dummyGeometry.height = FlowchartMeasure.DummySize;
			dummyGeometry.bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, FlowchartMeasure.DummySize, FlowchartMeasure.DummySize);
			dummyGeometry.elements = <ShapeElement>[dummy];
			dummyGeometry.intersect = ShapeIntersect.rect;
			node.geometry = dummyGeometry;
			node.width = FlowchartMeasure.DummySize;
			node.height = FlowchartMeasure.DummySize;
			return;
		}
		if (node.shape == "rectWithTitle") {
			this.rectWithTitle(node);
			return;
		}
		ClassBoxContent? content = null;
		if ((node.shape == "classBox") && ((content = node.classBox) != null)) {
			ClassBox.measure(this, node, content!);
			return;
		}
		ErBoxSettings? erBox = null;
		if ((node.shape == "erBox") && ((erBox = this.erBox) != null)) {
			ErBox.draw(this, erBox!, node);
			return;
		}
		RequirementBoxContent? requirement = null;
		if ((node.shape == "requirementBox") && ((requirement = node.requirementBox) != null)) {
			RequirementBox.draw(this, requirement!, node);
			return;
		}
		UsecaseNodeContent? usecase = null;
		if ((usecase = node.usecase) != null) {
			UsecaseShapes.draw(this, usecase!, node);
			return;
		}
		List<List<LabelRun>> lines = this.nodeHtmlLabels ? FlowchartLabelText.lines(node.label, node.labelType, true, this._markdownAutoWrap) : FlowchartLabels.svgLines(node.label, node.labelType);
		String t10360_p;
		bool pictured = (((((t10360_p = node.shape) == "icon") || (t10360_p == "iconCircle")) || (t10360_p == "iconRounded")) || (t10360_p == "iconSquare")) || (t10360_p == "imageSquare");
		FlowchartMeasureLabelMeasurer measurer = FlowchartMeasureLabelMeasurer(this, lines, node.label.length > 0);
		measurer.extraLines = (((this.nodeHtmlLabels && this.edgeHtmlLabels) && (lines.length > 0)) && (this.labelGroupBoxed || this.boxedSpan(node.classes))) ? 2 : 0;
		measurer.inset = ((this.nodeHtmlLabels && pictured) && (lines.length > 0)) ? 2.0 : 0.0;
		measurer.pictured = pictured;
		measurer.images = this.nodeHtmlLabels ? FlowchartLabels.images(node.label) : (0, 0);
		measurer.hasMinWidth = (!node.isSubgraph) && (!node.isGroup);
		measurer.noWrap = this.nodeHtmlLabels && FlowchartMeasure.noWrap(node);
		measurer.font = node.labelFont;
		FlowchartNode? vertex = node.vertex;
		double imageSide = ((vertex == null) ? null : vertex!.assetHeight) ?? (((vertex == null) ? null : vertex!.assetWidth) ?? 48.0);
		NodeShape? shape = (draw == null) ? (NodeShapes.find(chars(node.shape), 0, node.shape.length) ?? NodeShapes.find(chars("squareRect"), 0, 10)!) : null;
		ShapeNode shapeNode = ShapeNode();
		shapeNode.width = width;
		shapeNode.height = height;
		shapeNode.hasLabel = node.label.length > 0;
		shapeNode.assetWidth = (vertex == null) ? null : vertex!.assetWidth;
		shapeNode.assetHeight = (vertex == null) ? null : vertex!.assetHeight;
		shapeNode.labelPosition = (vertex == null) ? null : vertex!.labelPosition;
		shapeNode.constraint = (vertex == null) ? null : vertex!.constraint;
		shapeNode.imageNaturalWidth = imageSide;
		shapeNode.imageNaturalHeight = imageSide;
		shapeNode.wrappingWidth = this._configWrappingWidth;
		shapeNode.containerType = node.containerType;
		shapeNode.label = measurer;
		String t10361_s;
		shapeNode.look = ((t10361_s = this.look) == "neo") ? 1 : ((t10361_s == "handDrawn") ? 2 : 0);
		shapeNode.padding = node.padding;
		shapeNode.domId = ((node.shape == "defaultMindmapNode") && (node.domId.length > 0)) ? "${this.svgId}-${node.domId}" : null;
		shapeNode.type = node.type;
		shapeNode.centerLabel = node.centerLabel;
		shapeNode.direction = direction;
		shapeNode.themeRadius = this._themeRadius;
		shapeNode.colors = this._colors;
		shapeNode.htmlLabels = this.nodeHtmlLabels;
		shapeNode.flowchartHtmlLabels = this._flowchartHtmlLabels;
		ShapeGeometry geometry = (shape != null) ? shape!.draw(shapeNode) : draw!(shapeNode);
		HandDrawn? handDrawn = null;
		if ((handDrawn = this.handDrawn) != null) {
			handDrawn!.queue(1, () => FlowchartMeasure.place(node, handDrawn!.apply(geometry, node.cssCompiledStyles, node.cssStyles), measurer));
		} else {
			FlowchartMeasure.place(node, geometry, measurer);
		}
	}

	static void place(FlowNode node, ShapeGeometry geometry, FlowchartMeasureLabelMeasurer measurer) {
		node.geometry = geometry;
		node.labelBox = (geometry.label == null) ? null : measurer.box;
		node.width = geometry.width;
		node.height = geometry.height;
	}

	void rectWithTitle(FlowNode node) {
		bool html = this.edgeHtmlLabels;
		FlowchartLabelBox title = this.unwrappedLabel(node.label, html);
		FlowchartLabelBox description = this.unwrappedLabel(StringJoin.joinStringIEnumerable("<br/>", node.description), html);
		double padding = node.padding;
		double halfPadding = padding / 2.0;
		double titleX = (description.width < title.width) ? 0.0 : ((description.width - title.width) / 2.0);
		double descriptionX = (description.width > title.width) ? 0.0 : ((title.width - description.width) / 2.0);
		double descriptionY = (title.height + halfPadding) + 5.0;
		double width = math.max(title.width, description.width);
		double height = descriptionY + description.height;
		double labelX = (-width) / 2.0;
		double labelY = (((-height) / 2.0) - halfPadding) + 3.0;
		double x = ((-width) / 2.0) - halfPadding;
		double y = ((-height) / 2.0) - halfPadding;
		double dividerY = (y + title.height) + halfPadding;
		ShapeElement rect = ShapeElement();
		rect.kind = 0;
		rect.class_ = "outer title-state";
		rect.x = x;
		rect.y = y;
		rect.width = width + padding;
		rect.height = height + padding;
		ShapeElement line = ShapeElement();
		line.kind = 5;
		line.class_ = "divider";
		line.x = x;
		line.y = dividerY;
		line.width = (width / 2.0) + halfPadding;
		line.height = dividerY;
		ShapeBounds bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, (x + width) + padding, (y + height) + padding);
		ShapeElement group = ShapeElement();
		group.kind = 7;
		group.children = <ShapeElement>[rect, line];
		ShapeGeometry geometry = ShapeGeometry();
		geometry.width = bounds.width;
		geometry.height = bounds.height;
		geometry.bounds = bounds;
		geometry.elements = <ShapeElement>[group];
		geometry.intersect = ShapeIntersect.rect;
		node.geometry = geometry;
		node.labels = <(FlowchartLabelBox, double, double)>[(title, labelX + titleX, labelY), (description, labelX + descriptionX, labelY + descriptionY)];
		node.width = bounds.width;
		node.height = bounds.height;
	}

	FlowchartLabelBox unwrappedLabel(String label, bool html) {
		return html ? FlowchartLabelText.measure(FlowchartLabelText.lines(label, 1, true, this._markdownAutoWrap), this.font, double.infinity, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(label, 1), this.font, double.infinity, 0.0, false);
	}

	FlowchartLabelBox stateClusterLabel(FlowNode node) {
		return this.unwrappedLabel(node.label, this.edgeHtmlLabels);
	}

	void edge(FlowEdge edge) {
		FlowchartFont font = this.font;
		double? t10363_p;
		if ((t10363_p = this.edgeLabelFontSize) != null) {
			FlowchartFont t10364_new = FlowchartFont(this.font.measurer, this.font.family, t10363_p!);
			t10364_new.checkpoint = this.font.checkpoint;
			font = t10364_new;
		}
		FlowchartLabelBox box = this.edgeHtmlLabels ? FlowchartLabelText.measure(FlowchartLabelText.lines(edge.label, edge.labelType, true, this._markdownAutoWrap), font, 200.0, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(edge.label, edge.labelType), font, 200.0, 0.0, edge.label.length > 0);
		if (((this.edgeLabelPaddingX != 0.0) && this.edgeHtmlLabels) && box.hasText) {
			box = FlowchartLabelBox(box.lines, box.width + (this.edgeLabelPaddingX * 2.0), box.height, box.lineHeight, box.html);
		}
		edge.labelBox = box;
		edge.width = box.width;
		edge.height = box.height;
	}

	FlowchartLabelBox clusterLabel(FlowNode node) {
		bool markdown = node.labelType == 2;
		double width = markdown ? (FlowchartMeasure.truthy(node.width) ? node.width : 200.0) : double.infinity;
		if (markdown && (!this.edgeHtmlLabels)) {
			return FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(node.label, node.labelType), this.font, width, 0.0, false);
		}
		List<List<LabelRun>> lines = FlowchartLabelText.lines(node.label, node.labelType, this.edgeHtmlLabels, this._markdownAutoWrap);
		return FlowchartLabelText.measure(lines, this.font, width, 0.0, this.edgeHtmlLabels, 0.0);
	}

	bool boxedSpan(String classes) {
		Uint16List t10365_a = chars(classes);
		int t10366_o = 0;
		int t10367_n = classes.length;
		int t10368_c = 32;
		int t10369_s = 0;
		int t10370_e = CharSpan.splitEnd(t10365_a, t10366_o, t10367_n, t10369_s, t10368_c);
		for (; t10369_s <= t10367_n; t10369_s = t10370_e + 1, t10370_e = CharSpan.splitEnd(t10365_a, t10366_o, t10367_n, t10369_s, t10368_c)) {
			{
				if (this._boxedClasses.contains(classes.substring(t10369_s, t10370_e))) {
					return true;
				}
			}
		}
		return false;
	}

	static bool boxesInline(String declaration) {
		int colon = declaration.indexOf(String.fromCharCode(58));
		if (colon < 0) {
			return false;
		}
		Uint16List t10371_a = chars(declaration);
		int t10372_p = CharSpan.trimCharSpan(t10371_a, 0, colon);
		int t10373_o = t10372_p ~/ 67108864;
		int t10374_n = t10372_p % 67108864;
		Uint16List property_a = t10371_a;
		int property_o = t10373_o;
		int property_n = t10374_n;
		Uint16List t10375_a = chars(declaration);
		int t10376_p = CharSpan.trimCharSpan(t10375_a, colon + 1, declaration.length - (colon + 1));
		int t10377_o = t10376_p ~/ 67108864;
		int t10378_n = t10376_p % 67108864;
		Uint16List value_a = t10375_a;
		int value_o = t10377_o;
		int value_n = t10378_n;
		bool boxing = ((((((((CharSpan.isText(property_a, property_o, property_n, "border") || CharSpan.isText(property_a, property_o, property_n, "border-left")) || CharSpan.isText(property_a, property_o, property_n, "border-right")) || CharSpan.isText(property_a, property_o, property_n, "border-width")) || CharSpan.isText(property_a, property_o, property_n, "padding")) || CharSpan.isText(property_a, property_o, property_n, "padding-left")) || CharSpan.isText(property_a, property_o, property_n, "padding-right")) || CharSpan.isText(property_a, property_o, property_n, "margin")) || CharSpan.isText(property_a, property_o, property_n, "margin-left")) || CharSpan.isText(property_a, property_o, property_n, "margin-right");
		return ((boxing && (value_n > 0)) && (value_a[value_o] != 48)) && (!CharSpan.startsWithIgnoreCase(value_a, value_o, value_n, chars("none"), 0, 4));
	}

	static double inlineInset(List<String> styles) {
		double paddingLeft = 0.0;
		double paddingRight = 0.0;
		double marginLeft = 0.0;
		double marginRight = 0.0;
		List<String> t10379_l = styles;
		int t10380_n = t10379_l.length;
		for (int t10381_i = 0; t10381_i < t10380_n; t10381_i++) {
			String style = t10379_l[t10381_i];
			{
				int colon = style.indexOf(String.fromCharCode(58));
				if (colon < 0) {
					continue;
				}
				Uint16List t10382_a = chars(style);
				int t10383_p = CharSpan.trimCharSpan(t10382_a, 0, colon);
				int t10384_o = t10383_p ~/ 67108864;
				int t10385_n = t10383_p % 67108864;
				Uint16List property_a = t10382_a;
				int property_o = t10384_o;
				int property_n = t10385_n;
				Uint16List value_a = chars(style);
				int value_o = colon + 1;
				int value_n = style.length - (colon + 1);
				int bang = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 33);
				int t10386_p = CharSpan.trimCharSpan(value_a, value_o, (bang < 0) ? value_n : bang);
				int t10387_o = t10386_p ~/ 67108864;
				int t10388_n = t10386_p % 67108864;
				int t10389_o = t10387_o;
				int t10390_n = t10388_n;
				value_a = value_a;
				value_o = t10389_o;
				value_n = t10390_n;
				if (CharSpan.isText(property_a, property_o, property_n, "padding")) {
					(double, double) t10391_t = FlowchartMeasure.sides(value_a, value_o, value_n);
					paddingLeft = t10391_t.$1;
					paddingRight = t10391_t.$2;
				} else if (CharSpan.isText(property_a, property_o, property_n, "padding-left")) {
					paddingLeft = FlowchartMeasure.pixels(value_a, value_o, value_n);
				} else if (CharSpan.isText(property_a, property_o, property_n, "padding-right")) {
					paddingRight = FlowchartMeasure.pixels(value_a, value_o, value_n);
				} else if (CharSpan.isText(property_a, property_o, property_n, "margin")) {
					(double, double) t10392_t = FlowchartMeasure.sides(value_a, value_o, value_n);
					marginLeft = t10392_t.$1;
					marginRight = t10392_t.$2;
				} else if (CharSpan.isText(property_a, property_o, property_n, "margin-left")) {
					marginLeft = FlowchartMeasure.pixels(value_a, value_o, value_n);
				} else if (CharSpan.isText(property_a, property_o, property_n, "margin-right")) {
					marginRight = FlowchartMeasure.pixels(value_a, value_o, value_n);
				}
			}
		}
		return ((paddingLeft + paddingRight) + marginLeft) + marginRight;
	}

	static (double, double) sides(Uint16List value_a, int value_o, int value_n) {
		int lengths_n = 4;
		int lengths_o = stack.allocF64(lengths_n);
		Float64List lengths_a = stack.f64;
		final lengths_ma = lengths_a;
		final lengths_mo = lengths_o;
		try {
			int count = 0;
			Uint16List t10393_a = value_a;
			int t10394_o = value_o;
			int t10395_n = value_n;
			Uint16List t10396_a = Uint16List.fromList([32, 9]);
			int t10397_o = 0;
			int t10398_n = 2;
			int t10399_s = 0;
			int t10400_e = CharSpan.splitAnyEnd(t10393_a, t10394_o, t10395_n, t10399_s, t10396_a, t10397_o, t10398_n);
			for (; t10399_s <= t10395_n; t10399_s = t10400_e + 1, t10400_e = CharSpan.splitAnyEnd(t10393_a, t10394_o, t10395_n, t10399_s, t10396_a, t10397_o, t10398_n)) {
				{
					if ((t10400_e - t10399_s) == 0) {
						continue;
					}
					if (count == lengths_n) {
						return (0.0, 0.0);
					}
					lengths_a[lengths_o + (count++)] = FlowchartMeasure.pixels(value_a, value_o + t10399_s, t10400_e - t10399_s);
				}
			}
			int t10401_s;
			return ((t10401_s = count) == 1) ? (lengths_a[lengths_o], lengths_a[lengths_o]) : (((t10401_s == 2) || (t10401_s == 3)) ? (lengths_a[lengths_o + 1], lengths_a[lengths_o + 1]) : ((t10401_s == 4) ? (lengths_a[lengths_o + 3], lengths_a[lengths_o + 1]) : (0.0, 0.0)));
		} finally {
			stack.freeF64(lengths_ma, lengths_mo);
		}
	}

	static double pixels(Uint16List length_a, int length_o, int length_n) {
		int t10403_p = CharSpan.trimCharSpan(length_a, length_o, length_n);
		int t10404_o = t10403_p ~/ 67108864;
		int t10405_n = t10403_p % 67108864;
		int t10406_o = t10404_o;
		int t10407_n = t10405_n;
		length_a = length_a;
		length_o = t10406_o;
		length_n = t10407_n;
		Uint16List t10409_a;
		int t10410_o;
		int t10411_n;
		if (CharSpan.endsWithCharSpanCharSpan(length_a, length_o, length_n, chars("px"), 0, 2)) {
			t10409_a = length_a;
			t10410_o = length_o;
			t10411_n = length_n - 2;
		} else {
			bool t10408_t = CharSpan.isText(length_a, length_o, length_n, "0");
			t10409_a = t10408_t ? length_a : (Uint16List.fromList([]));
			t10410_o = t10408_t ? length_o : 0;
			t10411_n = t10408_t ? length_n : 0;
		}
		Uint16List number_a = t10409_a;
		int number_o = t10410_o;
		int number_n = t10411_n;
		Float64List value = Float64List(1);
		return (doubleTryParseSpan(number_a, number_o, number_n, 167, value)) ? value[0] : 0.0;
	}

	static bool truthy(double? value) {
		return ((value != null) && (value! != 0.0)) && (!value!.isNaN);
	}

	static String? themeString(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		int t10414_s = 0;
		return ((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) ? (((t10414_s = value[0]!.kind) == 3) ? value[0]!.string : ((t10414_s == 2) ? JsNumber.toString_(value[0]!.number) : null)) : null;
	}

	static double? parseFontSize(String? text) {
		if (text == null) {
			return null;
		}
		Uint16List t10415_a = chars(text!);
		int t10416_p = CharSpan.trimCharSpan(t10415_a, 0, text!.length);
		int t10417_o = t10416_p ~/ 67108864;
		int t10418_n = t10416_p % 67108864;
		Uint16List span_a = t10415_a;
		int span_o = t10417_o;
		int span_n = t10418_n;
		int end = 0;
		while ((end < span_n) && (CharIsAscii.isAsciiDigit(span_a[span_o + end]) || (span_a[span_o + end] == 46))) {
			end++;
		}
		Float64List value = Float64List(1);
		return ((end > 0) && (doubleTryParseSpan(span_a, span_o, end, 167, value))) ? value[0] : null;
	}

	static bool noWrap(FlowNode node) {
		bool noWrap = false;
		List<List<String>?> t10419_a = <List<String>?>[node.cssCompiledStyles, node.cssStyles];
		int t10420_o = 0;
		int t10421_n = 2;
		for (int t10422_i = 0; t10422_i < t10421_n; t10422_i++) {
			List<String> styles = t10419_a[t10420_o + t10422_i]!;
			{
				for (int i = 0; i < styles.length; i++) {
					Uint16List style_a = chars(styles[i]);
					int style_o = 0;
					int style_n = style_a.length;
					int colon = SpanIndexOf.indexOfCharSpanChar(style_a, style_o, style_n, 58);
					int t10423_p = CharSpan.trimCharSpan(style_a, style_o, (colon < 0) ? style_n : colon);
					int t10424_o = t10423_p ~/ 67108864;
					int t10425_n = t10423_p % 67108864;
					if (!CharSpan.isText(style_a, t10424_o, t10425_n, "white-space")) {
						continue;
					}
					if (colon < 0) {
						noWrap = false;
						continue;
					}
					Uint16List value_a = style_a;
					int value_o = style_o + (colon + 1);
					int value_n = style_n - (colon + 1);
					int next = SpanIndexOf.indexOfCharSpanChar(value_a, value_o, value_n, 58);
					int t10426_p = CharSpan.trimCharSpan(value_a, value_o, (next < 0) ? value_n : next);
					int t10427_o = t10426_p ~/ 67108864;
					int t10428_n = t10426_p % 67108864;
					int t10429_p = CharSpan.trimEndCharSpanChar(value_a, t10427_o, t10428_n, 59);
					int t10430_o = t10429_p ~/ 67108864;
					int t10431_n = t10429_p % 67108864;
					int t10432_p = CharSpan.trimCharSpan(value_a, t10430_o, t10431_n);
					int t10433_o = t10432_p ~/ 67108864;
					int t10434_n = t10432_p % 67108864;
					noWrap = CharSpan.isText(value_a, t10433_o, t10434_n, "nowrap");
				}
			}
		}
		return noWrap;
	}
}
