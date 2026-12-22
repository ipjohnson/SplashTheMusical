// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4LayoutStep {
	static const double ScreenWidth = 800.0;
	static const String DefaultFamily = "\"Open Sans\", sans-serif";
	static const String DefaultLineColor = "#444444";
	static const double SpriteSize = 48.0;
	late final C4Db _db;
	late final MermaidConfig _config;
	Checkpoint _checkpoint = Checkpoint();
	late final MermaidValue _c4;
	late final ITextMeasurer _measurer;
	double _marginX = 0.0;
	double _marginY = 0.0;
	double _shapeMargin = 0.0;
	double _shapePadding = 0.0;
	double _elementWidth = 0.0;
	double _nextLinePaddingX = 0.0;
	bool _c4Wrap = false;
	bool _textWrap = false;
	int _look = 0;
	FontSpec _boundaryFont = FontSpec();
	FontSpec _messageFont = FontSpec();
	final Map<(C4DbItem, String), C4LayoutStepMeasured> _measured = <(C4DbItem, String), C4LayoutStepMeasured>{};
	final Map<C4DbItem, String> _types = <C4DbItem, String>{};
	final Map<C4DbItem, C4ShapeDrawing> _shapes = <C4DbItem, C4ShapeDrawing>{};
	final Map<C4DbItem, C4BoundaryDrawing> _boundaries = <C4DbItem, C4BoundaryDrawing>{};
	final List<C4Drawing> _drawings = <C4Drawing>[];
	final Set<C4DbItem> _drawing = <C4DbItem>{};
	double _globalMaxX = 0.0;
	double _globalMaxY = 0.0;

	C4LayoutStep(C4Db db, DiagramRenderContext context) {
		this._db = db;
		this._config = context.config;
		this._checkpoint = context.checkpoint;
		C4DiagramConfig c4 = this._config.c4;
		this._c4 = c4.toValue();
		this._measurer = context.textMeasurer;
		this._marginX = c4.diagramMarginX ?? 50.0;
		this._marginY = c4.diagramMarginY ?? 10.0;
		this._shapeMargin = c4.c4ShapeMargin ?? 50.0;
		this._shapePadding = c4.c4ShapePadding ?? 20.0;
		this._elementWidth = c4.width ?? 216.0;
		this._nextLinePaddingX = c4.nextLinePaddingX ?? 0.0;
		this._c4Wrap = c4.wrap ?? true;
		this._textWrap = (this._config.wrap ?? false) && this._c4Wrap;
		String t7600_s;
		this._look = ((t7600_s = this._config.look ?? "classic") == "neo") ? 1 : ((t7600_s == "handDrawn") ? 2 : 0);
		this._boundaryFont = this.configFont("boundary", "\"Open Sans\", sans-serif", 14.0);
		this._messageFont = this.configFont("message", "\"Open Sans\", sans-serif", 12.0);
	}

	static bool isQueueShape(String type) {
		return (((((type == "system_queue") || (type == "external_system_queue")) || (type == "container_queue")) || (type == "external_container_queue")) || (type == "component_queue")) || (type == "external_component_queue");
	}

	static bool isDbShape(String type) {
		return (((((type == "system_db") || (type == "external_system_db")) || (type == "container_db")) || (type == "external_container_db")) || (type == "component_db")) || (type == "external_component_db");
	}

	static C4Layout run(C4Document document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		C4Db db = C4Db.from(document);
		return (C4LayoutStep(db, context)).layout(context.config);
	}

	C4Layout layout(MermaidConfig config) {
		C4LayoutStepBounds screen = C4LayoutStepBounds();
		screen.setData(this._marginX, this._marginX, this._marginY, this._marginY);
		screen.widthLimit = 800.0;
		this._globalMaxX = this._marginX;
		this._globalMaxY = this._marginY;
		this.drawInsideBoundary(screen, this.boundaries(C4Value.string("")));
		List<C4RelDrawing> rels = this.drawRels();
		double boxStartX = screen.startX;
		double boxStartY = screen.startY;
		double boxHeight = this._globalMaxY - boxStartY;
		double height = boxHeight + (2.0 * this._marginY);
		double boxWidth = this._globalMaxX - boxStartX;
		double width = boxWidth + (2.0 * this._marginX);
		C4TextLine? title = null;
		if (this._db.title.length > 0) {
			FontSpec font = FontSpec.ofStringDoubleIntFontStyle(StringTrim.trimEndStringChar(config.fontFamily ?? "", 59), config.fontSize ?? 16.0, 400, 0);
			title = C4TextLine(this._db.title, (boxWidth / 2.0) - (4.0 * this._marginX), boxStartY + this._marginY, 0.0, font, "", false);
		}
		int extra = (title == null) ? 0 : 60;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(boxStartX - this._marginX, -(this._marginY + (extra.toDouble())), width, height + (extra.toDouble()));
		return C4Layout(width, (!(config.c4.useMaxWidth ?? true)) ? height : null, viewBox, this._drawings, rels, title);
	}

	List<C4DbItem> shapes(C4Value? parent) {
		return C4LayoutStep.inBoundary(this._db.shapes, parent);
	}

	List<C4DbItem> boundaries(C4Value? parent) {
		return C4LayoutStep.inBoundary(this._db.boundaries, parent);
	}

	static List<C4DbItem> inBoundary(List<C4DbItem> items, C4Value? parent) {
		List<C4DbItem> found = <C4DbItem>[];
		List<C4DbItem> t7601_l = items;
		int t7602_n = t7601_l.length;
		for (int t7603_i = 0; t7603_i < t7602_n; t7603_i++) {
			C4DbItem item = t7601_l[t7603_i];
			{
				if (C4Value.same(item.getItem("parentBoundary"), parent)) {
					found.add(item);
				}
			}
		}
		return found;
	}

	void drawInsideBoundary(C4LayoutStepBounds parentBounds, List<C4DbItem> currentBoundaries) {
		C4LayoutStepBounds currentBounds = C4LayoutStepBounds();
		currentBounds.widthLimit = parentBounds.widthLimit / math.min(this._db.boundaryInRow, currentBoundaries.length.toDouble());
		for (int i = 0; i < currentBoundaries.length; i++) {
			this._checkpoint.check(0, 0);
			C4DbItem boundary = currentBoundaries[i];
			double y = 0.0;
			if (C4LayoutStep.truthy(boundary.getItem("sprite"))) {
				y = 48.0;
			}
			FontSpec labelFont = this._boundaryFont.copy();
			labelFont.size = this._boundaryFont.size + 2.0;
			labelFont.weight = 700;
			C4LayoutStepMeasured label = this.measure(boundary, "label", C4LayoutStep.text(boundary, "label") ?? "", this._textWrap, labelFont, currentBounds.widthLimit);
			label.y = y + 8.0;
			y = label.y + label.height;
			String? type = null;
			if (((type = C4LayoutStep.text(boundary, "type")) != null) && (type!.length > 0)) {
				this._types[boundary] = "[${type!}]";
				C4LayoutStepMeasured measured = this.measure(boundary, "type", dictionaryGet<C4DbItem, String>(this._types, boundary), this._textWrap, this._boundaryFont, currentBounds.widthLimit);
				measured.y = y + 5.0;
				y = measured.y + measured.height;
			}
			String? descr = null;
			if (((descr = C4LayoutStep.text(boundary, "descr")) != null) && (descr!.length > 0)) {
				FontSpec t7608_new = this._boundaryFont.copy();
				t7608_new.size = this._boundaryFont.size - 2.0;
				C4LayoutStepMeasured measured = this.measure(boundary, "descr", descr!, this._textWrap, t7608_new, currentBounds.widthLimit);
				measured.y = y + 20.0;
				y = measured.y + measured.height;
			}
			if ((i == 0) || (((i.toDouble()).remainder(this._db.boundaryInRow)) == 0.0)) {
				double x = parentBounds.startX + this._marginX;
				double top = (parentBounds.stopY + this._marginY) + y;
				currentBounds.setData(x, x, top, top);
			} else {
				double x = (currentBounds.stopX != currentBounds.startX) ? (currentBounds.stopX + this._marginX) : currentBounds.startX;
				double top = currentBounds.startY;
				currentBounds.setData(x, x, top, top);
			}
			C4Value? alias = boundary.getItem("alias");
			List<C4DbItem> shapes = this.shapes(alias);
			if (shapes.length > 0) {
				this.drawShapes(currentBounds, shapes);
			}
			List<C4DbItem> nested = this.boundaries(alias);
			if (nested.length > 0) {
				if (!this._drawing.add(boundary)) {
					throw C4LayoutStep.error("C4 boundary \"${boundary.stringOf("alias") ?? ""}\" is inside itself");
				}
				this.drawInsideBoundary(currentBounds, nested);
				this._drawing.remove(boundary);
			}
			if (boundary.stringOf("alias") != "global") {
				this.drawBoundary(boundary, currentBounds);
			}
			parentBounds.stopY = math.max(currentBounds.stopY + this._shapeMargin, parentBounds.stopY);
			parentBounds.stopX = math.max(currentBounds.stopX + this._shapeMargin, parentBounds.stopX);
			this._globalMaxX = math.max(this._globalMaxX, parentBounds.stopX);
			this._globalMaxY = math.max(this._globalMaxY, parentBounds.stopY);
		}
	}

	void drawShapes(C4LayoutStepBounds bounds, List<C4DbItem> shapes) {
		List<(C4DbItem, C4LayoutStepBuilt)> built = <(C4DbItem, C4LayoutStepBuilt)>[];
		List<C4DbItem> t7609_l = shapes;
		int t7610_n = t7609_l.length;
		for (int t7611_i = 0; t7611_i < t7610_n; t7611_i++) {
			C4DbItem shape = t7609_l[t7611_i];
			{
				this._checkpoint.check(0, 0);
				built.add((shape, this.build(shape)));
			}
		}
		List<(double, double)> places = <(double, double)>[];
		List<(C4DbItem, C4LayoutStepBuilt)> t7612_l = built;
		int t7613_n = t7612_l.length;
		for (int t7614_i = 0; t7614_i < t7613_n; t7614_i++) {
			(C4DbItem, C4LayoutStepBuilt) t7615_e = t7612_l[t7614_i];
			C4LayoutStepBuilt node = t7615_e.$2;
			{
				places.add(bounds.insert(node!.width, node!.height, this._shapeMargin, this._db.shapeInRow, this._nextLinePaddingX));
			}
		}
		for (int i = 0; i < built.length; i++) {
			this._checkpoint.check(0, 0);
			(C4DbItem, C4LayoutStepBuilt) t7616_t = built[i];
			C4DbItem? item = t7616_t.$1;
			C4LayoutStepBuilt? node = t7616_t.$2;
			C4ShapeDrawing drawing = C4ShapeDrawing();
			drawing.alias = item!.stringOf("alias") ?? "";
			drawing.classes = node!.classes;
			drawing.x = places[i].$1;
			drawing.y = places[i].$2;
			drawing.width = node!.width;
			drawing.height = node!.height;
			drawing.geometry = node!.geometry;
			drawing.sections = node!.label.sections;
			drawing.fill = node!.fill;
			drawing.stroke = node!.stroke;
			drawing.fontColor = node!.fontColor;
			this._shapes[item!] = drawing;
			this._drawings.add(drawing);
		}
		bounds.bumpLastMargin(this._shapeMargin);
	}

	C4LayoutStepBuilt build(C4DbItem shape) {
		String type = C4LayoutStep.text(shape, "typeC4Shape") ?? "";
		bool external = type.startsWith("external_");
		String classes = "node c4-shape c4-${type}${external ? " c4-external" : ""}";
		String shapeName = C4LayoutStep.resolveShape(shape, type);
		bool known = ArrayIndexOf.indexOfStringArrayString(C4Styles.ElementTypes, type) >= 0;
		C4Value? t7617_p;
		String? fill = ((t7617_p = shape.getItem("bgColor")) != null) ? t7617_p!.text : (known ? this.configString("${type}_bg_color") : null);
		C4Value? t7618_p;
		String? stroke = ((t7618_p = shape.getItem("borderColor")) != null) ? t7618_p!.text : (known ? this.configString("${type}_border_color") : null);
		String fontColor = (shape.getItem("fontColor") == null) ? "#FFFFFF" : shape.getItem("fontColor")!.text;
		FontSpec elementFont = known ? this.configFont(type, StringTrim.trimEndStringChar(this._config.fontFamily ?? "", 59), this._config.fontSize ?? 16.0) : this.rootFont();
		List<C4SectionText> sections = <C4SectionText>[];
		void add(String cls, String? text, FontSpec sectionFont) {
			if (!((text ?? "").isEmpty)) {
				sections.add(C4SectionText(cls, text!, sectionFont));
			}
		}
		C4Value? t7619_p;
		String? nameText = (((t7619_p = shape.getItem("label")) != null) && (t7619_p!.argument != null)) ? null : C4LayoutStep.text(shape, "label");
		FontSpec nameFont = elementFont.copy();
		nameFont.weight = 700;
		add("c4-name", nameText, nameFont);
		String typeText = C4LayoutStep.stereotype(type, C4LayoutStep.text(shape, "techn"));
		FontSpec typeFont = elementFont.copy();
		typeFont.size = elementFont.size * 0.75;
		add("c4-type", typeText, typeFont);
		String? descrText = C4LayoutStep.text(shape, "descr");
		FontSpec descrFont = elementFont.copy();
		descrFont.size = elementFont.size * 0.82;
		add("c4-descr", descrText, descrFont);
		C4ShapeLabel label = C4ShapeLabel(this._measurer, sections, this._shapePadding, this._c4Wrap, this._config.flowchart.wrappingWidth ?? 200.0, this._checkpoint);
		ShapeNode node = ShapeNode();
		node.label = label;
		node.look = this._look;
		node.padding = this._shapePadding;
		node.width = this._elementWidth;
		node.htmlLabels = false;
		ShapeGeometry geometry = NodeShapes.find(chars(shapeName), 0, shapeName.length)!.draw(node);
		if (shapeName == "rounded") {
			List<ShapeElement?> elements = List<ShapeElement?>.filled(geometry.elements.length, null);
			for (int i = 0; i < elements.length; i++) {
				ShapeElement e = geometry.elements[i];
				ShapeElement rounded = e;
				if (e.kind == 0) {
					ShapeElement t7621_new = e.copy();
					t7621_new.rx = 12.0;
					t7621_new.ry = 12.0;
					rounded = t7621_new;
				}
				elements[i] = rounded;
			}
			ShapeGeometry t7622_new = ShapeGeometry();
			t7622_new.width = geometry.width;
			t7622_new.height = geometry.height;
			t7622_new.bounds = geometry.bounds;
			t7622_new.elements = elements.cast<ShapeElement>();
			t7622_new.label = geometry.label;
			t7622_new.labelTranslate = geometry.labelTranslate;
			t7622_new.intersect = geometry.intersect;
			t7622_new.picture = geometry.picture;
			geometry = t7622_new;
		}
		ShapeBounds outline = ShapeBounds.none;
		List<ShapeElement> t7623_l = geometry.elements;
		int t7624_n = t7623_l.length;
		for (int t7625_i = 0; t7625_i < t7624_n; t7625_i++) {
			ShapeElement element = t7623_l[t7625_i];
			{
				outline = outline.union(element.bounds().offset(element.translate));
			}
		}
		double width = outline.isEmpty ? this._elementWidth : outline.width;
		double height = outline.isEmpty ? (this._config.c4.height ?? 60.0) : outline.height;
		return C4LayoutStepBuilt(classes, geometry, label, width, height, C4LayoutStep.paint(fill), C4LayoutStep.paint(stroke), fontColor);
	}

	static String resolveShape(C4DbItem shape, String type) {
		String? explicitShape = null;
		if ((explicitShape = C4LayoutStep.keyword(shape.stringOf("shape")) ?? C4LayoutStep.keyword(shape.stringOf("sprite"))) != null) {
			return explicitShape!;
		}
		String? tags = null;
		if (((tags = shape.stringOf("tags")) != null) && (tags!.length > 0)) {
			List<String?> t7629_a = tags!.split(String.fromCharCode(44));
			int t7630_o = 0;
			int t7631_n = t7629_a.length;
			for (int t7632_i = 0; t7632_i < t7631_n; t7632_i++) {
				String tag = t7629_a[t7630_o + t7632_i]!;
				{
					String? tagged = null;
					if ((tagged = C4LayoutStep.keyword(StringTrim.trimString(tag))) != null) {
						return tagged!;
					}
				}
			}
		}
		return ((type == "person") || (type == "external_person")) ? "person" : (C4LayoutStep.isDbShape(type) ? "cylinder" : (C4LayoutStep.isQueueShape(type) ? "h-cyl" : "rounded"));
	}

	static String? keyword(String? value) {
		String? lower = (value == null) ? null : InvariantCase.toLowerInvariantString(value!);
		return (lower == "person") ? "person" : (((lower == "box") || (lower == "rounded")) ? "rounded" : ((((lower == "cylinder") || (lower == "database")) || (lower == "db")) ? "cylinder" : (((lower == "queue") || (lower == "pipe")) ? "h-cyl" : ((lower == "component") ? "fr-rect" : null))));
	}

	static String stereotype(String type, String? techn) {
		String name = type.startsWith("external_") ? type.substring("external_".length, type.length) : type;
		if (name.endsWith("_db")) {
			name = name.substring(0, name.length - 3);
		} else if (name.endsWith("_queue")) {
			name = name.substring(0, name.length - 6);
		}
		String t7634_s;
		String stereotype = ((t7634_s = name) == "person") ? "Person" : ((t7634_s == "system") ? "Software System" : ((t7634_s == "container") ? "Container" : ((t7634_s == "component") ? "Component" : StringReplace.replaceStringCharChar(name, 95, 32))));
		return ((techn ?? "").isEmpty) ? "[${stereotype}]" : "[${stereotype}: ${techn!}]";
	}

	void drawBoundary(C4DbItem boundary, C4LayoutStepBounds bounds) {
		double x = bounds.startX;
		double y = bounds.startY;
		double width = bounds.stopX - x;
		double height = bounds.stopY - y;
		FontSpec labelFont = this._boundaryFont.copy();
		labelFont.size = this._boundaryFont.size + 2.0;
		labelFont.weight = 700;
		String labelText = C4LayoutStep.text(boundary, "label") ?? "";
		C4LayoutStepMeasured label = this.measure(boundary, "label", labelText, this._textWrap, labelFont, MermaidText.calculateTextWidth(chars(labelText), 0, labelText.length, labelFont, this._measurer));
		List<C4TextLine> texts = <C4TextLine>[];
		C4LayoutStep.addLines(texts, label.text, x, y + label.y, width, labelFont, "#444444", false);
		List<C4LayoutStepMeasured?> type = List<C4LayoutStepMeasured?>.filled(1, null);
		if ((dictionaryTryGetValue<C4DbItem, String>(this._types, boundary, List<String?>.filled(1, null), null)) && (dictionaryTryGetValue<(C4DbItem, String), C4LayoutStepMeasured>(this._measured, (boundary, "type"), type, null))) {
			C4LayoutStep.addLines(texts, type[0]!.text, x, y + type[0]!.y, width, this._boundaryFont, "#444444", false);
		}
		List<C4LayoutStepMeasured?> descr = List<C4LayoutStepMeasured?>.filled(1, null);
		String? t7635_p;
		if ((((t7635_p = C4LayoutStep.text(boundary, "descr")) != null) && (t7635_p!.length > 0)) && (dictionaryTryGetValue<(C4DbItem, String), C4LayoutStepMeasured>(this._measured, (boundary, "descr"), descr, null))) {
			FontSpec t7637_new = this._boundaryFont.copy();
			t7637_new.size = this._boundaryFont.size - 2.0;
			C4LayoutStep.addLines(texts, descr[0]!.text, x, y + descr[0]!.y, width, t7637_new, "#444444", false);
		}
		C4BoundaryDrawing drawing = C4BoundaryDrawing();
		drawing.alias = boundary.stringOf("alias") ?? "";
		drawing.x = x;
		drawing.y = y;
		drawing.width = width;
		drawing.height = height;
		drawing.fill = C4LayoutStep.paint(C4LayoutStep.truthyString(boundary, "bgColor")) ?? "none";
		drawing.stroke = C4LayoutStep.paint(C4LayoutStep.truthyString(boundary, "borderColor")) ?? "#444444";
		drawing.dashed = !C4LayoutStep.truthy(boundary.getItem("nodeType"));
		drawing.texts = texts;
		this._boundaries[boundary] = drawing;
		this._drawings.add(drawing);
	}

	List<C4RelDrawing> drawRels() {
		List<C4RelDrawing> drawings = <C4RelDrawing>[];
		int i = 0;
		List<C4DbItem> t7638_l = this._db.rels;
		int t7639_n = t7638_l.length;
		for (int t7640_i = 0; t7640_i < t7639_n; t7640_i++) {
			C4DbItem rel = t7638_l[t7640_i];
			{
				this._checkpoint.check(0, 0);
				i++;
				String labelText = C4LayoutStep.text(rel, "label") ?? "";
				if (this._db.kind == 3) {
					labelText = "${i.toString()}: ${labelText}";
				}
				C4LayoutStepMeasured label = this.measure(rel, "label", labelText, this._textWrap, this._messageFont, MermaidText.calculateTextWidth(chars(labelText), 0, labelText.length, this._messageFont, this._measurer));
				C4LayoutStepMeasured? techn = null;
				String? technText = null;
				if (((technText = C4LayoutStep.text(rel, "techn")) != null) && (technText!.length > 0)) {
					techn = this.measure(rel, "techn", technText!, this._textWrap, this._messageFont, MermaidText.calculateTextWidth(chars(technText!), 0, technText!.length, this._messageFont, this._measurer));
				}
				C4DbItem? from = this._db.shape(rel.getItem("from") ?? (C4Value()));
				C4DbItem? to = this._db.shape(rel.getItem("to") ?? (C4Value()));
				if ((from == null) || (to == null)) {
					throw C4LayoutStep.error("C4 rel \"${rel.stringOf("from") ?? ""}\" -> \"${rel.stringOf("to") ?? ""}\" references an unknown shape or boundary");
				}
				ShapePoint fromCenter = this.center(from!);
				ShapePoint toCenter = this.center(to!);
				ShapePoint start = this.intersect(from!, toCenter);
				ShapePoint end = this.intersect(to!, fromCenter);
				String textColor = C4LayoutStep.truthyString(rel, "textColor") ?? "#444444";
				double offsetX = C4LayoutStep.offset(rel.getItem("offsetX"));
				double offsetY = C4LayoutStep.offset(rel.getItem("offsetY"));
				double x = (math.min(start.x, end.x) + ((end.x - start.x).abs() / 2.0)) + offsetX;
				double y = (math.min(start.y, end.y) + ((end.y - start.y).abs() / 2.0)) + offsetY;
				List<C4TextLine> texts = <C4TextLine>[];
				C4LayoutStep.addLines(texts, label.text, x, y, label.width, this._messageFont, textColor, false);
				if (techn != null) {
					C4LayoutStep.addLines(texts, "[${techn!.text}]", x, (y + this._messageFont.size) + 5.0, math.max(label.width, techn!.width), this._messageFont, textColor, true);
				}
				String? type = rel.stringOf("type");
				C4RelDrawing t7643_new = C4RelDrawing();
				t7643_new.from = rel.stringOf("from") ?? "";
				t7643_new.to = rel.stringOf("to") ?? "";
				t7643_new.start = start;
				t7643_new.end = end;
				t7643_new.isLine = i == 1;
				t7643_new.stroke = C4LayoutStep.paint(C4LayoutStep.truthyString(rel, "lineColor")) ?? "#444444";
				t7643_new.arrowEnd = type != "rel_b";
				t7643_new.arrowStart = (type == "birel") || (type == "rel_b");
				t7643_new.texts = texts;
				drawings.add(t7643_new);
			}
		}
		return drawings;
	}

	ShapePoint center(C4DbItem item) {
		List<C4ShapeDrawing?> shape = List<C4ShapeDrawing?>.filled(1, null);
		List<C4BoundaryDrawing?> boundary = List<C4BoundaryDrawing?>.filled(1, null);
		return (dictionaryTryGetValue<C4DbItem, C4ShapeDrawing>(this._shapes, item, shape, null)) ? (ShapePoint.ofDoubleDouble(shape[0]!.centerX, shape[0]!.centerY)) : ((dictionaryTryGetValue<C4DbItem, C4BoundaryDrawing>(this._boundaries, item, boundary, null)) ? (ShapePoint.ofDoubleDouble(boundary[0]!.x + (boundary[0]!.width / 2.0), boundary[0]!.y + (boundary[0]!.height / 2.0))) : (throw C4LayoutStep.noIntersect(item)));
	}

	ShapePoint intersect(C4DbItem item, ShapePoint point) {
		List<C4ShapeDrawing?> shape = List<C4ShapeDrawing?>.filled(1, null);
		if (dictionaryTryGetValue<C4DbItem, C4ShapeDrawing>(this._shapes, item, shape, null)) {
			return shape[0]!.geometry.intersect.find(ShapePoint.ofDoubleDouble(shape[0]!.centerX, shape[0]!.centerY), shape[0]!.width, shape[0]!.height, point);
		}
		List<C4BoundaryDrawing?> boundary = List<C4BoundaryDrawing?>.filled(1, null);
		if (dictionaryTryGetValue<C4DbItem, C4BoundaryDrawing>(this._boundaries, item, boundary, null)) {
			ShapePoint center = ShapePoint.ofDoubleDouble(boundary[0]!.x + (boundary[0]!.width / 2.0), boundary[0]!.y + (boundary[0]!.height / 2.0));
			return ShapeIntersect.rect.find(center, boundary[0]!.width, boundary[0]!.height, point);
		}
		throw C4LayoutStep.noIntersect(item);
	}

	static MermaidParseException noIntersect(C4DbItem item) {
		return C4LayoutStep.error("C4 element \"${item.stringOf("alias") ?? ""}\" has no intersect function. Please report this to https://github.com/mermaid-js/mermaid/issues");
	}

	static MermaidParseException error(String message) {
		return MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, message, 0, 0));
	}

	static void addLines(List<C4TextLine> texts, String content, double x, double y, double width, FontSpec font, String fill, bool italic) {
		List<String> lines = <String>[];
		MermaidTextLineEnumerator t7644_e = MermaidText.splitBreaks(chars(content), 0, content.length).getEnumerator();
		while (t7644_e.moveNext()) {
			Uint16List line_a = t7644_e.current_a;
			int line_o = t7644_e.current_o;
			int line_n = t7644_e.current_n;
			{
				lines.add(String.fromCharCodes(line_a, line_o, line_o + line_n));
			}
		}
		for (int i = 0; i < lines.length; i++) {
			double dy = ((i.toDouble()) * font.size) - ((font.size * ((lines.length - 1).toDouble())) / 2.0);
			texts.add(C4TextLine(lines[i], x + (width / 2.0), y, dy, font, fill, italic));
		}
	}

	C4LayoutStepMeasured measure(C4DbItem item, String field, String text, bool wrap, FontSpec font, double limit) {
		List<C4LayoutStepMeasured?> old = List<C4LayoutStepMeasured?>.filled(1, null);
		bool known = dictionaryTryGetValue<(C4DbItem, String), C4LayoutStepMeasured>(this._measured, (item, field), old, null);
		if ((known && (old[0]!.width != 0.0)) && (!old[0]!.width.isNaN)) {
			return old[0]!;
		}
		C4LayoutStepMeasured measured;
		if (wrap) {
			String wrapped = MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(text, limit, font, this._measurer, this._checkpoint, "<br/>");
			measured = C4LayoutStepMeasured(wrapped, limit, this.textHeight(wrapped, font));
		} else {
			double width = 0.0;
			double height = 0.0;
			MermaidTextLineEnumerator t7645_e = MermaidText.splitBreaks(chars(text), 0, text.length).getEnumerator();
			while (t7645_e.moveNext()) {
				Uint16List line_a = t7645_e.current_a;
				int line_o = t7645_e.current_o;
				int line_n = t7645_e.current_n;
				{
					width = math.max(MermaidText.calculateTextWidth(line_a, line_o, line_n, font, this._measurer), width);
					height += this.textHeight(String.fromCharCodes(line_a, line_o, line_o + line_n), font);
				}
			}
			measured = C4LayoutStepMeasured(text, width, height);
		}
		measured.y = known ? old[0]!.y : 0.0;
		this._measured[(item, field)] = measured;
		return measured;
	}

	double textHeight(String text, FontSpec font) {
		(double, double, double) dimensions(FontSpec spec) {
			double width = 0.0;
			double height = 0.0;
			double lineHeight = 0.0;
			MermaidTextLineEnumerator t7646_e = MermaidText.splitBreaks(chars(text), 0, text.length).getEnumerator();
			while (t7646_e.moveNext()) {
				Uint16List line_a = t7646_e.current_a;
				int line_o = t7646_e.current_o;
				int line_n = t7646_e.current_n;
				{
					TextMetrics metrics = this._measurer.measure(line_a, line_o, line_n, spec);
					width = MathRound.roundIn(math.max(width, metrics.width), 0, 1);
					double box = (metrics.ascent + 0.5).floorToDouble() + (metrics.descent + 0.5).floorToDouble();
					height += box;
					lineHeight = math.max(lineHeight, box);
				}
			}
			return (width, height, lineHeight);
		}
		if (text.length == 0) {
			return 0.0;
		}
		FontSpec t7647_new = font.copy();
		t7647_new.family = "sans-serif";
		(double, double, double) t7648_t = dimensions(t7647_new);
		double sansSerif_1 = t7648_t.$1;
		double sansSerif_2 = t7648_t.$2;
		double sansSerif_3 = t7648_t.$3;
		(double, double, double) t7649_t = dimensions(font);
		double family_1 = t7649_t.$1;
		double family_2 = t7649_t.$2;
		double family_3 = t7649_t.$3;
		return (((sansSerif_2 > family_2) && (sansSerif_1 > family_1)) && (sansSerif_3 > family_3)) ? sansSerif_2 : family_2;
	}

	static String? text(C4DbItem item, String field) {
		return item.textOf(field);
	}

	static String? truthyString(C4DbItem item, String field) {
		return C4LayoutStep.truthy(item.getItem(field)) ? item.getItem(field)!.text : null;
	}

	static bool truthy(C4Value? value) {
		return (value != null) && ((value!.wrapped || (value!.argument != null)) || (value!.isNumber ? ((value!.num_ != 0.0) && (!value!.num_.isNaN)) : (!((value!.str ?? "").isEmpty))));
	}

	static double offset(C4Value? value) {
		if (!C4LayoutStep.truthy(value)) {
			return 0.0;
		}
		double number = C4Db.jsParseInt(value!.text);
		return number.isNaN ? 0.0 : number;
	}

	static String? paint(String? value) {
		return ((value != null) && SvgValues.isAllowedPaint(chars(value!), 0, value!.length)) ? value! : null;
	}

	String? configString(String key) {
		MermaidValue? value = null;
		return (((value = this._c4.getItem(key)) != null) && (value!.kind == 3)) ? value!.string : null;
	}

	FontSpec rootFont() {
		return FontSpec.ofStringDoubleIntFontStyle(StringTrim.trimEndStringChar(this._config.fontFamily ?? "", 59), this._config.fontSize ?? 16.0, 400, 0);
	}

	FontSpec configFont(String prefix, String family, double size) {
		MermaidValue? familyValue = this._c4.getItem("${prefix}FontFamily");
		MermaidValue? sizeValue = this._c4.getItem("${prefix}FontSize");
		MermaidValue? weightValue = this._c4.getItem("${prefix}FontWeight");
		MermaidValue? f = null;
		return FontSpec.ofStringDoubleIntFontStyle(((((f = familyValue) != null) && (f!.kind == 3)) && (f!.string.length > 0)) ? f!.string : family, C4LayoutStep.fontSize(sizeValue) ?? size, C4LayoutStep.fontWeight(weightValue), 0);
	}

	static double? fontSize(MermaidValue? value) {
		if ((value != null) && (value!.kind == 2)) {
			return value!.number;
		}
		if ((value != null) && (value!.kind == 3)) {
			Uint16List t7655_a = chars(value!.string);
			int t7656_p = CharSpan.trimCharSpan(t7655_a, 0, value!.string.length);
			int t7657_o = t7656_p ~/ 67108864;
			int t7658_n = t7656_p % 67108864;
			Uint16List text_a = t7655_a;
			int text_o = t7657_o;
			int text_n = t7658_n;
			if (CharSpan.endsWithCharSpanCharSpan(text_a, text_o, text_n, chars("px"), 0, 2)) {
				int t7659_o = text_o;
				int t7660_n = text_n - 2;
				text_a = text_a;
				text_o = t7659_o;
				text_n = t7660_n;
			}
			Float64List number = Float64List(1);
			if ((doubleTryParseSpan(text_a, text_o, text_n, 167, number)) && (number[0] > 0.0)) {
				return number[0];
			}
		}
		return null;
	}

	static int fontWeight(MermaidValue? value) {
		if ((value != null) && (value!.kind == 2)) {
			return value!.number.toInt();
		}
		if ((value != null) && (value!.kind == 3)) {
			String text = StringTrim.trimString(value!.string);
			if ((text == "bold") || (text == "bolder")) {
				return 700;
			}
			Int32List number = Int32List(1);
			if (IntParse.tryParseStringIntOutInt(text, 0, number)) {
				return number[0];
			}
		}
		return 400;
	}
}
