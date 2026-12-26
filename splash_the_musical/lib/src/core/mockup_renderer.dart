// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRenderer {
	static const double Chevron = 28.0;
	static const String BareIconPack = "material-symbols";
	late MockupLayout _layout;
	late SvgWriter _svg;
	late MockupRenderContext _context;
	late Set<MockupElement> _unknownIcons;
	late MockupTexts _texts;
	late MockupFrame _frame;
	int _clips = 0;
	int _icons = 0;

	MockupRenderer.ofMockupLayoutSvgWriterMockupRenderContext(MockupLayout layout, SvgWriter svg, MockupRenderContext context) {
		this._unknownIcons = <MockupElement>{};
		this._layout = layout;
		this._svg = svg;
		this._context = context;
		this._texts = layout.texts;
		this._frame = layout.frames[0];
	}

	MockupRenderer();

	MockupRenderer._copy(MockupRenderer other) {
		this._layout = other._layout;
		this._svg = other._svg;
		this._context = other._context;
		this._unknownIcons = other._unknownIcons;
		this._texts = other._texts;
		this._frame = other._frame;
		this._clips = other._clips;
		this._icons = other._icons;
	}

	MockupRenderer copy() {
		return MockupRenderer._copy(this);
	}

	static String? shownText(MockupElement element) {
		String t20598_s;
		return (((t20598_s = element.tag) == "input") && element.isToggle) ? null : (((t20598_s == "select") && (element.children.length > 0)) ? (ListMembers.find<MockupElement>(element.children, (MockupElement option) => option.selected) ?? element.children[0]).text : (((t20598_s == "input") && ((element.type == "password") && (!((element.value ?? "").isEmpty)))) ? StringRepeat.repeat(8226, element.value!.length) : ((((t20598_s == "input") || (t20598_s == "select")) || (t20598_s == "textarea")) ? (((element.value ?? "").isEmpty) ? element.placeholder : element.value!) : ((t20598_s == "img") ? element.alt : null))));
	}

	static void draw(MockupLayout layout, SvgWriter svg, MockupRenderContext context) {
		MockupRenderer renderer = MockupRenderer.ofMockupLayoutSvgWriterMockupRenderContext(layout, svg, context);
		String? title = null;
		if ((title = layout.title) != null) {
			renderer.drawTitle(title!);
		}
		MockupFrame? final_ = null;
		List<MockupFrame> frames = (context.finalOnly && ((final_ = layout.final_) != null)) ? (<MockupFrame>[final_!]) : layout.frames;
		List<MockupFrame> t20601_l = frames;
		int t20602_n = t20601_l.length;
		for (int t20603_i = 0; t20603_i < t20602_n; t20603_i++) {
			MockupFrame frame = t20601_l[t20603_i];
			{
				renderer.drawFrame(frame);
			}
		}
		if (context.marks != null) {
			context.marks!.finish(layout, frames);
		}
		String? pointer = null;
		if ((pointer = (context.marks == null) ? null : context.marks!.pointerId) != null) {
			renderer.drawPointer(pointer!);
		}
	}

	static (double, double) origin(MockupNode node, double originX, double originY) {
		PwtBox box = node.box;
		MockupStyle style = node.style;
		return (((originX + box.x) + box.shiftX) + MockupRenderer.translate(style.translateX, box.boxWidth), ((originY + box.y) + box.shiftY) + MockupRenderer.translate(style.translateY, box.boxHeight));
	}

	void drawTitle(String title) {
		MockupStyle style = this._layout.root.style;
		this._svg.startElementString("text");
		this._svg.writeAttributeStringDouble("x", this._layout.width / 2.0);
		this._svg.writeAttributeStringDouble("y", -10.0);
		this._svg.writeAttributeStringString("text-anchor", "middle");
		this._svg.writeAttributeStringString("font-family", style.fontFamily);
		this._svg.writeAttributeStringDouble("font-size", 18.0);
		this.writeFill("fill", style.color);
		this._svg.writeText(chars(title), 0, title.length);
		this._svg.endElement();
	}

	void drawFrame(MockupFrame frame) {
		this._texts = frame.texts;
		this._frame = frame;
		bool several = (this._layout.frames.length > 1) && (!this._layout.stacked);
		if (several) {
			this._svg.startElementString("g");
			if (frame.x != 0.0) {
				SvgValueHandler t20605_h = SvgValueHandler.ofIntIntSvgWriter(13, 1, this._svg);
				t20605_h.appendLiteral("translate(");
				t20605_h.appendFormattedDouble(frame.x);
				t20605_h.appendLiteral(",0)");
				this._svg.writeAttributeStringSvgValueHandler("transform", t20605_h);
			}
		}
		this.drawBox(frame.root, 0.0, 0.0, null, null);
		MockupState? state = null;
		if (several && ((state = frame.state) != null)) {
			MockupStyle style = frame.root.style;
			List<String?> muted = List<String?>.filled(1, null);
			List<MockupColor?> parsed = List<MockupColor?>.filled(1, null);
			MockupColor color = ((dictionaryTryGetValue<String, String>(style.variables, "--muted", muted, null)) && MockupProperties.tryColor(muted[0]!, parsed)) ? parsed[0]! : style.color;
			this._svg.startElementString("text");
			this._svg.writeAttributeStringDouble("x", this._layout.canvasWidth / 2.0);
			this._svg.writeAttributeStringDouble("y", this._layout.canvasHeight + 19.0);
			this._svg.writeAttributeStringString("text-anchor", "middle");
			this._svg.writeAttributeStringString("font-family", style.fontFamily);
			this._svg.writeAttributeStringDouble("font-size", 12.0);
			this.writeFill("fill", color);
			this._svg.writeText(chars(state!.name), 0, state!.name.length);
			this._svg.endElement();
		}
		if (several) {
			this._svg.endElement();
		}
	}

	static bool isPositioned(MockupNode node) {
		return ((node.parent != null) && (node.run < 0)) && (node.style.position != 0);
	}

	static bool formsContext(MockupNode node) {
		return ((node.parent == null) || (MockupRenderer.isPositioned(node) && (node.style.zIndex != null))) || (node.style.opacity < 1.0);
	}

	static MockupClip? inner(MockupNode node, double x, double y, MockupClip? clips) {
		MockupStyle style = node.style;
		PwtBox box = node.box;
		if ((!style.overflowHidden) || (node.children.length == 0)) {
			return clips;
		}
		MockupCorners corners = MockupCorners.of(style, box.boxWidth, box.boxHeight);
		return MockupClip((MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners(x, y, box.boxWidth, box.boxHeight, corners)).inset(box.borderTop, box.borderRight, box.borderBottom, box.borderLeft), clips);
	}

	static void collect(MockupNode parent, double x, double y, MockupClip? clips, MockupClip? block, List<MockupLayer> into) {
		List<MockupNode> t20607_l = parent.children;
		int t20608_n = t20607_l.length;
		for (int t20609_i = 0; t20609_i < t20608_n; t20609_i++) {
			MockupNode child = t20607_l[t20609_i];
			{
				if (child.box.hidden || (child.run >= 0)) {
					continue;
				}
				(double, double) t20610_t = MockupRenderer.origin(child, x, y);
				double childX = t20610_t.$1;
				double childY = t20610_t.$2;
				if (MockupRenderer.isPositioned(child)) {
					MockupClip? own = (child.style.position == 2) ? block : clips;
					into.add(MockupLayer(child, x, y, own));
					if (!MockupRenderer.formsContext(child)) {
						MockupClip? inner = MockupRenderer.inner(child, childX, childY, own);
						MockupRenderer.collect(child, childX, childY, inner, inner, into);
					}
				} else if (!MockupRenderer.formsContext(child)) {
					MockupRenderer.collect(child, childX, childY, MockupRenderer.inner(child, childX, childY, clips), block, into);
				}
			}
		}
	}

	void drawLayers(List<MockupLayer> layers, bool negative, MockupClip? applied) {
		bool applies(MockupClip? applied, MockupClip clip) {
			for (MockupClip? each = applied; each != null; each = each!.next) {
				if (identical(each!, clip)) {
					return true;
				}
			}
			return false;
		}
		List<MockupLayer> t20611_l = layers;
		int t20612_n = t20611_l.length;
		for (int t20613_i = 0; t20613_i < t20612_n; t20613_i++) {
			MockupLayer layer = t20611_l[t20613_i];
			{
				if ((layer.z < 0) != negative) {
					continue;
				}
				List<MockupClip> clips = <MockupClip>[];
				for (MockupClip? clip = layer.clips; (clip != null) && (!applies(applied, clip!)); clip = clip!.next) {
					clips.add(clip!);
				}
				for (int i = clips.length - 1; i >= 0; i--) {
					this.startClip(clips[i].shape);
				}
				this.drawBox(layer.node, layer.x, layer.y, layer.clips, null);
				for (int i = 0; i < clips.length; i++) {
					this._svg.endElement();
				}
			}
		}
	}

	void startClip(MockupRoundedBox shape) {
		String id = "${this._context.svgId}-clip-${this._clips++}";
		this._svg.startElementString("clipPath");
		this._svg.writeAttributeStringString("id", id);
		this.writeShape(shape);
		this._svg.endElement();
		this._svg.endElement();
		this._svg.startElementString("g");
		SvgValueHandler t20614_h = SvgValueHandler.ofIntIntSvgWriter(6, 1, this._svg);
		t20614_h.appendLiteral("url(#");
		t20614_h.appendFormattedString(id);
		t20614_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler("clip-path", t20614_h);
	}

	void drawBox(MockupNode node, double originX, double originY, MockupClip? clips, MockupClip? block) {
		this._context.checkpoint.check(0, 0);
		PwtBox box = node.box;
		MockupStyle style = node.style;
		if (box.hidden) {
			return;
		}
		(double, double) t20615_t = MockupRenderer.origin(node, originX, originY);
		double x = t20615_t.$1;
		double y = t20615_t.$2;
		if (node.run >= 0) {
			if (!style.visibilityHidden) {
				this.drawText(node, x, y);
			}
			return;
		}
		MockupClip? inner = MockupRenderer.inner(node, x, y, clips);
		if ((node.parent == null) || MockupRenderer.isPositioned(node)) {
			block = inner;
		}
		List<MockupLayer>? layers = null;
		if (MockupRenderer.formsContext(node)) {
			layers = <MockupLayer>[];
			MockupRenderer.collect(node, x, y, inner, block, layers!);
			MockupRenderer.order(layers!);
		}
		bool faded = style.opacity < 1.0;
		if (faded) {
			this._svg.startElementString("g");
			this._svg.writeAttributeStringDouble("opacity", style.opacity);
		}
		IMockupMarks? marks = this._context.marks;
		bool marked = (marks != null) && ((node.element != null) || ((node.parent == null) && this._layout.stacked));
		bool grouped = marked && marks!.begin(node, this._frame);
		bool holdsBoxes = marked && node.children.any((MockupNode child) => child.run < 0);
		String t20617_p;
		MockupElement? t20616_p = null;
		bool taken = ((marks != null) && (((t20616_p = node.element) != null) && ((((t20617_p = t20616_p!.tag) == "input") || (t20617_p == "select")) || (t20617_p == "textarea")))) && marks!.takesText(node, this._frame);
		if (!style.visibilityHidden) {
			PwtBox? head = null;
			String? t20618_p;
			if ((((t20618_p = node.tag) == "table") || (t20618_p == "fieldset")) && ((head = box.head()) != null)) {
				this.drawHeadedSurface(style, box, head!, x, y);
			} else if (taken && node.element!.isToggle) {
				this.drawToggleSurface(style, x, y, box.boxWidth, box.boxHeight, false);
			} else {
				this.drawSurface(style, x, y, box.boxWidth, box.boxHeight, null);
			}
			MockupElement? element = null;
			if (((element = node.element) != null) && (element!.drawsPart == true)) {
				this.drawPart(node, element!, x, y, taken);
			}
			if (node.marker >= 0) {
				this.drawMarker(node, x, y);
			}
			if (node.tag == "summary") {
				this.drawDisclosure(node, x, y);
			}
		}
		if (marked && holdsBoxes) {
			marks!.end(grouped);
			marked = false;
		}
		List<MockupLayer>? t20622_p;
		if (((t20622_p = layers) != null) && (t20622_p!.length > 0)) {
			this.drawLayers(layers!, true, clips);
		}
		bool clipped = inner != clips;
		if (clipped) {
			this.startClip(inner!.shape);
		}
		List<MockupNode> t20624_l = node.children;
		int t20625_n = t20624_l.length;
		for (int t20626_i = 0; t20626_i < t20625_n; t20626_i++) {
			MockupNode child = t20624_l[t20626_i];
			{
				if (!MockupRenderer.isPositioned(child)) {
					this.drawBox(child, x, y, inner, block);
				}
			}
		}
		if (clipped) {
			this._svg.endElement();
		}
		List<MockupLayer>? t20627_p;
		if (((t20627_p = layers) != null) && (t20627_p!.length > 0)) {
			this.drawLayers(layers!, false, clips);
		}
		if (marked) {
			marks!.end(grouped);
		}
		MockupElement? control = null;
		String t20630_p;
		if ((((marks != null) && ((control = node.element) != null)) && (!style.visibilityHidden)) && ((((((t20630_p = control!.tag) == "input") || (t20630_p == "select")) || (t20630_p == "textarea")) || (t20630_p == "button")) || (t20630_p == "a"))) {
			this.drawWalk(node, control!, x, y);
		}
		if (faded) {
			this._svg.endElement();
		}
	}

	static void order(List<MockupLayer> layers) {
		for (int i = 1; i < layers.length; i++) {
			MockupLayer layer = layers[i];
			int at = i;
			while ((at > 0) && (layers[at - 1].z > layer.z)) {
				layers[at] = layers[at - 1];
				at--;
			}
			layers[at] = layer;
		}
	}

	void drawWalk(MockupNode node, MockupElement element, double x, double y) {
		IMockupMarks marks = this._context.marks!;
		List<MockupWalkLayer> t20631_l = marks.walk(node, this._frame);
		int t20632_n = t20631_l.length;
		for (int t20633_i = 0; t20633_i < t20632_n; t20633_i++) {
			MockupWalkLayer layer = t20631_l[t20633_i];
			{
				bool grouped = marks.beginLayer(layer.id);
				int t20634_s = layer.kind;
				if (t20634_s == 0) {
					this.drawShown(node, element, x, y, layer.text);
				} else if (t20634_s == 1) {
					this.drawCaret(node, element, x, y, layer.text);
				} else {
					this.drawRing(node, x, y);
				}
				marks.end(grouped);
			}
		}
	}

	void drawShown(MockupNode node, MockupElement element, double x, double y, String text) {
		PwtBox box = node.box;
		MockupStyle style = node.style;
		if (element.isToggle) {
			if (text.length > 0) {
				this.drawToggleSurface(style, x, y, box.boxWidth, box.boxHeight, true);
				this.drawMark(element.type == "radio", MockupRenderer.variable(style, "--on-accent", style.color), x, y, box.boxWidth, box.boxHeight);
			}
			return;
		}
		bool placeholder = text.length == 0;
		String shown = placeholder ? (element.placeholder ?? "") : ((element.type == "password") ? StringRepeat.repeat(8226, text.length) : text);
		if (shown.length == 0) {
			return;
		}
		MockupColor t20635_c;
		if (placeholder) {
			MockupColor t20636_new = style.color.copy();
			t20636_new.a = style.color.a * 0.5;
			t20635_c = t20636_new;
		} else {
			t20635_c = style.color;
		}
		MockupColor color = t20635_c;
		int run = this._texts.addStringMockupStyle(shown, style);
		shown = this._texts.text(run);
		double left = (x + box.borderLeft) + box.paddingLeft;
		double top = (y + box.borderTop) + box.paddingTop;
		double width = math.max(0.0, box.boxWidth - box.frameWidth);
		double height = math.max(0.0, box.boxHeight - box.frameHeight);
		if (element.tag == "textarea") {
			double lineHeight = this._texts.lineHeightInt(run);
			List<MockupLine> lines = this._texts.lines(run, width);
			for (int i = 0; (i < lines.length) && ((i == 0) || ((((i + 1).toDouble()) * lineHeight) <= (height + 0.01))); i++) {
				this.writeText(run, chars(shown), lines[i].start, lines[i].length, MockupRenderer.anchor(style, left, width), (top + ((i.toDouble()) * lineHeight)) + this._texts.baseline(run), style.textAlign, style.decoration, color);
			}
			return;
		}
		double room = (element.tag == "select") ? math.max(0.0, width - math.max(0.0, 28.0 - box.paddingRight)) : width;
		double lineTop = top + ((height - this._texts.lineHeightInt(run)) / 2.0);
		Uint16List t20637_a = chars(this.fit(run, 0, shown.length, room));
		this.writeText(run, t20637_a, 0, t20637_a.length, MockupRenderer.anchor(style, left, room), lineTop + this._texts.baseline(run), style.textAlign, style.decoration, color);
	}

	void drawCaret(MockupNode node, MockupElement element, double x, double y, String before) {
		PwtBox box = node.box;
		MockupStyle style = node.style;
		double left = (x + box.borderLeft) + box.paddingLeft;
		double top = (y + box.borderTop) + box.paddingTop;
		double width = math.max(0.0, box.boxWidth - box.frameWidth);
		double height = math.max(0.0, box.boxHeight - box.frameHeight);
		String shown = (element.type == "password") ? StringRepeat.repeat(8226, before.length) : before;
		double lineHeight = this._texts.lineHeightMockupStyle(style);
		double caretX;
		double caretTop;
		if (element.tag == "textarea") {
			List<MockupLine> lines = (shown.length > 0) ? this._texts.lines(this._texts.addStringMockupStyle(shown, style), width) : (<MockupLine>[]);
			double last = (lines.length > 0) ? lines[lines.length - 1].width : 0.0;
			int t20638_s;
			caretX = MockupRenderer.anchor(style, left, width) + (((t20638_s = style.textAlign) == 1) ? (last / 2.0) : ((t20638_s == 2) ? 0.0 : last));
			caretTop = top + ((math.max(0, lines.length - 1).toDouble()) * lineHeight);
		} else {
			double textWidth = (shown.length > 0) ? this._texts.widthIntCharSpan(this._texts.addStringMockupStyle(shown, style), chars(shown), 0, shown.length) : 0.0;
			int t20639_s;
			caretX = ((t20639_s = style.textAlign) == 1) ? (left + ((width + textWidth) / 2.0)) : ((t20639_s == 2) ? (left + width) : (left + textWidth));
			caretTop = top + ((height - lineHeight) / 2.0);
		}
		caretX = math.min(caretX, left + width);
		this._svg.startElementString("line");
		this._svg.writeAttributeStringDouble("x1", caretX);
		this._svg.writeAttributeStringDouble("y1", caretTop + (lineHeight * 0.15));
		this._svg.writeAttributeStringDouble("x2", caretX);
		this._svg.writeAttributeStringDouble("y2", caretTop + (lineHeight * 0.85));
		this.writeFill("stroke", style.color);
		this._svg.writeAttributeStringDouble("stroke-width", 1.5);
		this._svg.endElement();
	}

	void drawRing(MockupNode node, double x, double y) {
		PwtBox box = node.box;
		MockupStyle style = node.style;
		(double, double) t20640_t = MockupCorners.of(style, box.boxWidth, box.boxHeight).radius(0);
		double rx = t20640_t.$1;
		double ry = t20640_t.$2;
		this.writeRect(x - 2.0, y - 2.0, box.boxWidth + 4.0, box.boxHeight + 4.0, (rx > 0.0) ? (rx + 2.0) : 0.0, (ry > 0.0) ? (ry + 2.0) : 0.0);
		this._svg.writeAttributeStringString("fill", "none");
		this.writeFill("stroke", MockupRenderer.variable(style, "--accent", style.color));
		this._svg.writeAttributeStringDouble("stroke-width", 2.0);
		this._svg.endElement();
	}

	void drawToggleSurface(MockupStyle style, double x, double y, double width, double height, bool on) {
		MockupColor background = style.background;
		MockupColor borders_1 = style.borderColor[0]!;
		MockupColor borders_2 = style.borderColor[1]!;
		MockupColor borders_3 = style.borderColor[2]!;
		MockupColor borders_4 = style.borderColor[3]!;
		style.background = MockupRenderer.variable(style, on ? "--accent" : "--bg", background);
		MockupColor border = MockupRenderer.variable(style, on ? "--accent" : "--muted", style.borderColor[0]!);
		for (int side = 0; side < 4; side++) {
			style.borderColor[side] = border;
		}
		this.drawSurface(style, x, y, width, height, null);
		style.background = background;
		List<MockupColor?> t20641_p = style.borderColor;
		List<MockupColor?> t20642_p = style.borderColor;
		List<MockupColor?> t20643_p = style.borderColor;
		List<MockupColor?> t20644_p = style.borderColor;
		MockupColor t20645_d = borders_1;
		MockupColor t20646_d = borders_2;
		MockupColor t20647_d = borders_3;
		MockupColor t20648_d = borders_4;
		t20641_p[0] = t20645_d;
		t20642_p[1] = t20646_d;
		t20643_p[2] = t20647_d;
		t20644_p[3] = t20648_d;
	}

	void drawPointer(String id) {
		IMockupMarks marks = this._context.marks!;
		bool grouped = marks.beginLayer(id);
		this._svg.startElementString("path");
		this._svg.writeAttributeStringString("d", "M0 0 L0 17 L4.2 13 L7.2 19.6 L9.9 18.4 L7 11.9 L12.6 11.9 Z");
		this._svg.writeAttributeStringString("fill", "rgb(17,17,17)");
		this._svg.writeAttributeStringString("stroke", "rgb(255,255,255)");
		this._svg.writeAttributeStringDouble("stroke-width", 1.2);
		this._svg.writeAttributeStringString("stroke-linejoin", "round");
		this._svg.endElement();
		marks.end(grouped);
	}

	static MockupColor variable(MockupStyle style, String name, MockupColor fallback) {
		List<String?> value = List<String?>.filled(1, null);
		List<MockupColor?> color = List<MockupColor?>.filled(1, null);
		return ((dictionaryTryGetValue<String, String>(style.variables, name, value, null)) && MockupProperties.tryColor(value[0]!, color)) ? color[0]! : fallback;
	}

	static double translate(MockupLength length, double size) {
		return (length.unit == 2) ? ((length.value * size) / 100.0) : length.value;
	}

	void drawHeadedSurface(MockupStyle style, PwtBox box, PwtBox head, double x, double y) {
		if (head.caption) {
			this.drawSurface(style, x, y + box.topSpace, box.boxWidth, box.boxHeight - box.topSpace, null);
			return;
		}
		double down = math.max(0.0, (head.boxHeight - box.borderTop) / 2.0);
		MockupGap gap = MockupGap.ofDoubleDoubleDouble(x + head.x, (x + head.x) + head.boxWidth, y + math.max(head.boxHeight, box.borderTop));
		this.drawSurface(style, x, y + down, box.boxWidth, box.boxHeight - down, gap);
	}

	void drawSurface(MockupStyle style, double x, double y, double width, double height, MockupGap? gap) {
		MockupRoundedBox outer = MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners(x, y, width, height, MockupCorners.of(style, width, height));
		MockupColor t20649_p = MockupColor();
		if (((style.hasShadow && ((t20649_p = style.resolve(style.shadowColor)).a > 0.0)) && ((width + (2.0 * style.shadowSpread)) > 0.0)) && ((height + (2.0 * style.shadowSpread)) > 0.0)) {
			double spread = style.shadowSpread;
			this.writeShape(MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners((x + style.shadowX) - spread, (y + style.shadowY) - spread, width + (2.0 * spread), height + (2.0 * spread), outer.corners.spread(spread)));
			this.writeFill("fill", t20649_p);
			this._svg.endElement();
		}
		if ((style.background.a > 0.0) || style.background.current) {
			this.writeShape(outer);
			this.writeFill("fill", style.resolve(style.background));
			this._svg.endElement();
		}
		if ((gap == null) || (style.borderUsed(0) <= 0.0)) {
			this.drawBorder(style, outer);
			return;
		}
		double Reach = 8.0;
		double left = x - 8.0;
		double top = y - 8.0;
		double right = (x + width) + 8.0;
		double bottom = (y + height) + 8.0;
		String id = "${this._context.svgId}-clip-${this._clips++}";
		this._svg.startElementString("clipPath");
		this._svg.writeAttributeStringString("id", id);
		this._svg.startElementString("path");
		this._svg.writeAttributeStringT<MockupPolygon>("d", MockupPolygon.ofDoubleArrayInt(Float64List.fromList([left, top, gap!.left, top, gap!.left, gap!.bottom, gap!.right, gap!.bottom, gap!.right, top, right, top, right, bottom, left, bottom]), 16));
		this._svg.endElement();
		this._svg.endElement();
		this._svg.startElementString("g");
		SvgValueHandler t20651_h = SvgValueHandler.ofIntIntSvgWriter(6, 1, this._svg);
		t20651_h.appendLiteral("url(#");
		t20651_h.appendFormattedString(id);
		t20651_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler("clip-path", t20651_h);
		this.drawBorder(style, outer);
		this._svg.endElement();
	}

	void drawBorder(MockupStyle style, MockupRoundedBox outer) {
		double top = style.borderUsed(0);
		bool uniform = top > 0.0;
		for (int side = 1; side < 4; side++) {
			uniform &= (style.borderUsed(side) == top) && MockupRenderer.sameLine(style, side, 0);
		}
		if (uniform) {
			double half = top / 2.0;
			MockupRoundedBox middle = outer.inset(half, half, half, half);
			IMockupSketch? sketch = null;
			if ((sketch = this._context.sketch) != null) {
				this.writeSketch(sketch!.outline(MockupOutline.ofMockupRoundedBoxNullableMockupRoundedBox(middle, null)), style, 0);
				return;
			}
			this.writeShape(middle);
			this._svg.writeAttributeStringString("fill", "none");
			this.writeStroke(style, 0);
			this._svg.endElement();
			return;
		}
		if (outer.corners.square) {
			this.drawSideLines(style, outer);
			return;
		}
		this.drawRoundedSides(style, outer);
	}

	static bool sameLine(MockupStyle style, int side, int other) {
		return (style.borderStyle[side] == style.borderStyle[other]) && (style.resolve(style.borderColor[side]!) == style.resolve(style.borderColor[other]!));
	}

	void drawSideLines(MockupStyle style, MockupRoundedBox outer) {
		double x = outer.x;
		double y = outer.y;
		double width = outer.width;
		double height = outer.height;
		for (int side = 0; side < 4; side++) {
			double used = style.borderUsed(side);
			if (used <= 0.0) {
				continue;
			}
			double half = used / 2.0;
			int t20653_s;
			(double, double, double, double) t20654_t = ((t20653_s = side) == 0) ? (x, y + half, x + width, y + half) : ((t20653_s == 1) ? ((x + width) - half, y, (x + width) - half, y + height) : ((t20653_s == 2) ? (x, (y + height) - half, x + width, (y + height) - half) : (x + half, y, x + half, y + height)));
			double x1 = t20654_t.$1;
			double y1 = t20654_t.$2;
			double x2 = t20654_t.$3;
			double y2 = t20654_t.$4;
			this.writeLine(style, side, x1, y1, x2, y2);
		}
	}

	void drawRoundedSides(MockupStyle style, MockupRoundedBox outer) {
		double top = style.borderUsed(0);
		double right = style.borderUsed(1);
		double bottom = style.borderUsed(2);
		double left = style.borderUsed(3);
		MockupOutline ring = MockupOutline.ofMockupRoundedBoxNullableMockupRoundedBox(outer, outer.inset(top, right, bottom, left));
		int first = -1;
		bool oneLine = true;
		for (int side = 0; side < 4; side++) {
			if (style.borderUsed(side) > 0.0) {
				first = (first < 0) ? side : first;
				oneLine &= MockupRenderer.sameLine(style, side, first);
			}
		}
		if (first < 0) {
			return;
		}
		bool sketched = this._context.sketch != null;
		if ((oneLine && (style.borderStyle[first] == 1)) && (!sketched)) {
			this.writeRing(ring, style.resolve(style.borderColor[first]!));
			this._svg.endElement();
			return;
		}
		for (int side = 0; side < 4; side++) {
			double used = style.borderUsed(side);
			if (used <= 0.0) {
				continue;
			}
			if ((style.borderStyle[side] != 1) || sketched) {
				double x = outer.x;
				double y = outer.y;
				double width = outer.width;
				double height = outer.height;
				double half = used / 2.0;
				int t20655_s;
				(double, double, double, double) t20656_t = ((t20655_s = side) == 0) ? (x + outer.corners.radius(0).$1, y + half, (x + width) - outer.corners.radius(1).$1, y + half) : ((t20655_s == 1) ? ((x + width) - half, y + outer.corners.radius(1).$2, (x + width) - half, (y + height) - outer.corners.radius(2).$2) : ((t20655_s == 2) ? ((x + width) - outer.corners.radius(2).$1, (y + height) - half, x + outer.corners.radius(3).$1, (y + height) - half) : (x + half, (y + height) - outer.corners.radius(3).$2, x + half, y + outer.corners.radius(0).$2)));
				double x1 = t20656_t.$1;
				double y1 = t20656_t.$2;
				double x2 = t20656_t.$3;
				double y2 = t20656_t.$4;
				this.writeLine(style, side, x1, y1, x2, y2);
				continue;
			}
			String id = "${this._context.svgId}-clip-${this._clips++}";
			this._svg.startElementString("clipPath");
			this._svg.writeAttributeStringString("id", id);
			this._svg.startElementString("path");
			this._svg.writeAttributeStringT<MockupPolygon>("d", MockupRenderer.sideArea(side, outer, top, right, bottom, left));
			this._svg.endElement();
			this._svg.endElement();
			this.writeRing(ring, style.resolve(style.borderColor[side]!));
			SvgValueHandler t20657_h = SvgValueHandler.ofIntIntSvgWriter(6, 1, this._svg);
			t20657_h.appendLiteral("url(#");
			t20657_h.appendFormattedString(id);
			t20657_h.appendLiteral(")");
			this._svg.writeAttributeStringSvgValueHandler("clip-path", t20657_h);
			this._svg.endElement();
		}
	}

	static MockupPolygon sideArea(int side, MockupRoundedBox outer, double top, double right, double bottom, double left) {
		double x = outer.x;
		double y = outer.y;
		double width = outer.width;
		double height = outer.height;
		Float64List corners_a = Float64List.fromList([x, y, x + width, y, x + width, y + height, x, y + height]);
		int corners_o = 0;
		int corners_n = 8;
		Float64List inner_a = Float64List.fromList([x + left, y + top, (x + width) - right, y + top, (x + width) - right, (y + height) - bottom, x + left, (y + height) - bottom]);
		int inner_o = 0;
		int inner_n = 8;
		int next = (side + 1).remainder(4);
		double startX = corners_a[corners_o + (2 * side)];
		double startY = corners_a[corners_o + ((2 * side) + 1)];
		double endX = corners_a[corners_o + (2 * next)];
		double endY = corners_a[corners_o + ((2 * next) + 1)];
		double middleX = (startX + endX) / 2.0;
		double middleY = (startY + endY) / 2.0;
		List<(double, double)> points = <(double, double)>[(x, y), (x + width, y), (x + width, y + height), (x, y + height)];
		Int32List t20658_a = Int32List.fromList([side, next]);
		int t20659_o = 0;
		int t20660_n = 2;
		for (int t20661_i = 0; t20661_i < t20660_n; t20661_i++) {
			int corner = t20658_a[t20659_o + t20661_i];
			{
				double cornerX = corners_a[corners_o + (2 * corner)];
				double cornerY = corners_a[corners_o + ((2 * corner) + 1)];
				points = MockupRenderer.cut(points, cornerX, cornerY, inner_a[inner_o + (2 * corner)] - cornerX, inner_a[inner_o + ((2 * corner) + 1)] - cornerY, middleX, middleY);
			}
		}
		points = MockupRenderer.cut(points, x + (width / 2.0), y + (height / 2.0), endX - startX, endY - startY, middleX, middleY);
		Float64List values = Float64List(points.length * 2);
		for (int i = 0; i < points.length; i++) {
			(double, double) t20662_t = points[i];
			values[2 * i] = t20662_t.$1;
			values[(2 * i) + 1] = t20662_t.$2;
		}
		return MockupPolygon.ofDoubleArrayInt(values, values.length);
	}

	static List<(double, double)> cut(List<(double, double)> polygon, double x, double y, double dx, double dy, double keepX, double keepY) {
		double keep = (dx * (keepY - y)) - (dy * (keepX - x));
		double side((double, double) point) => ((dx * (point.$2 - y)) - (dy * (point.$1 - x))) * (keep.sign.toInt().toDouble());
		if (keep.abs() < 1E-09) {
			return polygon;
		}
		List<(double, double)> cut = <(double, double)>[];
		for (int i = 0; i < polygon.length; i++) {
			(double, double) t20663_t = polygon[i];
			double from_1 = t20663_t.$1;
			double from_2 = t20663_t.$2;
			(double, double) t20664_t = polygon[(i + 1).remainder(polygon.length)];
			double to_1 = t20664_t.$1;
			double to_2 = t20664_t.$2;
			double fromSide = side((from_1, from_2));
			double toSide = side((to_1, to_2));
			if (fromSide >= 0.0) {
				cut.add((from_1, from_2));
			}
			if ((fromSide >= 0.0) != (toSide >= 0.0)) {
				double t = fromSide / (fromSide - toSide);
				cut.add((from_1 + (t * (to_1 - from_1)), from_2 + (t * (to_2 - from_2))));
			}
		}
		return cut;
	}

	void writeRing(MockupOutline ring, MockupColor color) {
		this._svg.startElementString("path");
		this._svg.writeAttributeStringT<MockupOutline>("d", ring);
		this._svg.writeAttributeStringString("fill-rule", "evenodd");
		this.writeFill("fill", color);
	}

	void writeLine(MockupStyle style, int side, double x1, double y1, double x2, double y2) {
		IMockupSketch? sketch = null;
		if ((sketch = this._context.sketch) != null) {
			this.writeSketch(sketch!.line(x1, y1, x2, y2), style, side);
			return;
		}
		this._svg.startElementString("line");
		this._svg.writeAttributeStringDouble("x1", x1);
		this._svg.writeAttributeStringDouble("y1", y1);
		this._svg.writeAttributeStringDouble("x2", x2);
		this._svg.writeAttributeStringDouble("y2", y2);
		this.writeStroke(style, side);
		this._svg.endElement();
	}

	void drawText(MockupNode node, double x, double y) {
		MockupTexts texts = this._texts;
		MockupStyle style = node.style;
		int run = node.run;
		if (texts.hasRuns(run)) {
			this.drawRuns(node, x, y);
			return;
		}
		Uint16List text_a = chars(texts.text(run));
		int text_o = 0;
		int text_n = text_a.length;
		double width = node.box.boxWidth;
		bool cuts = MockupLayoutStep.cuts(style);
		List<MockupLine> lines = texts.lines(run, width);
		MockupColor color = style.color;
		for (int i = 0; i < lines.length; i++) {
			MockupLine line = lines[i];
			Uint16List content_a = text_a;
			int content_o = text_o + line.start;
			int content_n = line.length;
			double lineWidth = line.width;
			String? shortened = null;
			if (cuts && (lineWidth > (width + 0.01))) {
				shortened = this.fit(run, line.start, line.length, width);
			}
			int align = (lineWidth > (width + 0.01)) ? 0 : style.textAlign;
			double left = (align == 1) ? (x + (width / 2.0)) : ((align == 2) ? (x + width) : x);
			this.writeText(run, (shortened != null) ? chars(shortened ?? "") : content_a, (shortened != null) ? 0 : content_o, (shortened != null) ? (shortened ?? "").length : content_n, left, (y + line.top) + line.baseline, align, style.decoration, color);
		}
	}

	void drawRuns(MockupNode node, double x, double y) {
		MockupTexts texts = this._texts;
		MockupStyle style = node.style;
		int run = node.run;
		Uint16List text_a = chars(texts.text(run));
		int text_o = 0;
		int text_n = text_a.length;
		double width = node.box.boxWidth;
		bool cuts = MockupLayoutStep.cuts(style);
		double spacing = texts.letterSpacing(run);
		FontSpec font = texts.font(run);
		bool keeps = texts.keepsSpaces(run);
		List<MockupFragment> fragments = <MockupFragment>[];
		List<(MockupNode, int, double, double)> backgrounds = <(MockupNode, int, double, double)>[];
		List<MockupLine> t20666_l = texts.lines(run, width);
		int t20667_n = t20666_l.length;
		for (int t20668_i = 0; t20668_i < t20667_n; t20668_i++) {
			MockupLine line = t20666_l[t20668_i];
			{
				fragments.clear();
				texts.fragments(run, line, fragments);
				if (fragments.length == 0) {
					continue;
				}
				int kept = (cuts && (line.width > (width + 0.01))) ? texts.kept(run, line.start, line.length, width) : (-1);
				int end = (kept >= 0) ? (line.start + kept) : (line.start + line.length);
				double spare = (line.width > (width + 0.01)) ? 0.0 : (width - line.width);
				int t20669_s;
				double left = x + (((t20669_s = style.textAlign) == 1) ? (spare / 2.0) : ((t20669_s == 2) ? spare : 0.0));
				this.drawRunBackgrounds(run, fragments, backgrounds, end, left, (y + line.top) + line.baseline);
				this._svg.startElementString("text");
				this._svg.writeAttributeStringDouble("x", left);
				this._svg.writeAttributeStringDouble("y", (y + line.top) + line.baseline);
				this.writeFont(font, style, null);
				List<MockupFragment> t20670_l = fragments;
				int t20671_n = t20670_l.length;
				for (int t20672_i = 0; t20672_i < t20671_n; t20672_i++) {
					MockupFragment fragment = t20670_l[t20672_i];
					{
						int length = math.min(fragment.length, end - fragment.start);
						if (length <= 0) {
							continue;
						}
						MockupSegment segment = fragment.segment;
						if (!keeps) {
							this.writePart(text_a, text_o + fragment.start, length, left + fragment.x, segment, (font, style), spacing);
							continue;
						}
						int stop = fragment.start + length;
						int at = fragment.start;
						while (true) {
							while ((at < stop) && (text_a[text_o + at] == 32)) {
								at++;
							}
							if (at == stop) {
								break;
							}
							int partEnd = at;
							while ((partEnd < stop) && ((text_a[text_o + partEnd] != 32) || (((partEnd + 1) < stop) && (text_a[text_o + (partEnd + 1)] != 32)))) {
								partEnd++;
							}
							this.writePart(text_a, text_o + at, partEnd - at, left + texts.widthIntIntInt(run, line.start, at), segment, (font, style), spacing);
							at = partEnd;
						}
					}
				}
				if (kept >= 0) {
					this._svg.startElementString("tspan");
					this._svg.writeAttributeStringDouble("x", left + texts.widthIntIntInt(run, line.start, end));
					this._svg.writeText(chars("\u2026"), 0, 1);
					this._svg.endElement();
				}
				this._svg.endElement();
			}
		}
	}

	void writePart(Uint16List part__a, int part__o, int part__n, double x, MockupSegment segment, (FontSpec, MockupStyle) outer, double spacing) {
		this._svg.startElementString("tspan");
		this._svg.writeAttributeStringDouble("x", x);
		this.writeFont(segment.font, segment.style, outer);
		if (spacing == 0.0) {
			this._svg.writeText(part__a, part__o, part__n);
		} else {
			this.writeSpaced(part__a, part__o, part__n, spacing);
		}
		this._svg.endElement();
	}

	void drawRunBackgrounds(int run, List<MockupFragment> fragments, List<(MockupNode, int, double, double)> backgrounds, int end, double left, double baseline) {
		backgrounds.clear();
		List<MockupFragment> t20674_l = fragments;
		int t20675_n = t20674_l.length;
		for (int t20676_i = 0; t20676_i < t20675_n; t20676_i++) {
			MockupFragment fragment = t20674_l[t20676_i];
			{
				int length = math.min(fragment.length, end - fragment.start);
				if (length <= 0) {
					continue;
				}
				double right = fragment.x + ((length == fragment.length) ? fragment.width : this._texts.widthIntIntInt(run, fragment.start, fragment.start + length));
				int depth = 0;
				MockupNode? t20677_p;
				for (MockupNode? owner = fragment.segment.owner; ((t20677_p = owner) != null) && (t20677_p!.isRun == true); owner = owner!.parent) {
					depth++;
				}
				MockupNode? t20679_p;
				for (MockupNode? owner = fragment.segment.owner; ((t20679_p = owner) != null) && (t20679_p!.isRun == true); owner = owner!.parent, depth--) {
					if ((owner!.style.background.a <= 0.0) && (!owner!.style.background.current)) {
						continue;
					}
					bool found = false;
					for (int i = 0; i < backgrounds.length; i++) {
						if (identical(backgrounds[i].$1, owner!)) {
							(MockupNode, int, double, double) t20681_new = backgrounds[i];
							double t20682_new = math.min(backgrounds[i].$3, fragment.x);
							double t20683_new = math.max(backgrounds[i].$4, right);
							(MockupNode, int, double, double) t20684_new = (t20681_new.$1, t20681_new.$2, t20682_new, t20683_new);
							backgrounds[i] = t20684_new;
							found = true;
							break;
						}
					}
					if (!found) {
						int at = backgrounds.length;
						while ((at > 0) && (backgrounds[at - 1].$2 > depth)) {
							at--;
						}
						backgrounds.insert(at, (owner!, depth, fragment.x, right));
					}
				}
			}
		}
		List<(MockupNode, int, double, double)> t20685_l = backgrounds;
		int t20686_n = t20685_l.length;
		for (int t20687_i = 0; t20687_i < t20686_n; t20687_i++) {
			(MockupNode, int, double, double) t20688_e = t20685_l[t20687_i];
			MockupNode owner = t20688_e.$1;
			double from = t20688_e.$3;
			double to = t20688_e.$4;
			{
				(double, double) t20689_t = this._texts.glyphs(MockupTexts.fontOf(owner!.style));
				double ascent = t20689_t.$1;
				double height = t20689_t.$2;
				this.writeRect(left + from, baseline - ascent, to - from, height, 0.0, 0.0);
				this.writeFill("fill", owner!.style.resolve(owner!.style.background));
				this._svg.endElement();
			}
		}
	}

	void writeFont(FontSpec font, MockupStyle style, (FontSpec, MockupStyle)? outer) {
		bool whole = outer == null;
		(FontSpec, MockupStyle) t20690_t = outer ?? (font, style);
		FontSpec outerFont = t20690_t.$1;
		MockupStyle? outerStyle = t20690_t.$2;
		if (whole || (font.family != outerFont.family)) {
			this._svg.writeAttributeStringString("font-family", font.family);
		}
		if (whole || (font.size != outerFont.size)) {
			this._svg.writeAttributeStringDouble("font-size", font.size);
		}
		if (whole ? (font.weight != 400) : (font.weight != outerFont.weight)) {
			this._svg.writeAttributeStringDouble("font-weight", font.weight.toDouble());
		}
		if (whole ? (font.style == 1) : (font.style != outerFont.style)) {
			this._svg.writeAttributeStringString("font-style", (font.style == 1) ? "italic" : "normal");
		}
		if ((whole || (style.decoration != outerStyle!.decoration)) && (style.decoration != 0)) {
			this._svg.writeAttributeStringString("text-decoration", (style.decoration == 1) ? "underline" : "line-through");
		}
		if (whole || (!(style.color == outerStyle!.color))) {
			this.writeFill("fill", style.color);
		}
	}

	void drawMarker(MockupNode node, double x, double y) {
		int run = node.marker;
		PwtBox box = node.box;
		String marker = this._texts.text(run);
		double width = this._texts.widthIntCharSpan(run, chars("${marker} "), 0, "${marker} ".length);
		double top = (y + box.borderTop) + box.paddingTop;
		this.writeText(run, chars(marker), 0, marker.length, ((x + box.borderLeft) + box.paddingLeft) - width, top + this._texts.baseline(run), 0, 0, node.style.color);
	}

	void writeText(int run, Uint16List text_a, int text_o, int text_n, double x, double baseline, int align, int decoration, MockupColor color) {
		FontSpec font = this._texts.font(run);
		double spacing = this._texts.letterSpacing(run);
		x -= (align == 1) ? (spacing / 2.0) : ((align == 2) ? spacing : 0.0);
		this._svg.startElementString("text");
		this._svg.writeAttributeStringDouble("x", x);
		this._svg.writeAttributeStringDouble("y", baseline);
		if (align != 0) {
			this._svg.writeAttributeStringString("text-anchor", (align == 1) ? "middle" : "end");
		}
		this._svg.writeAttributeStringString("font-family", font.family);
		this._svg.writeAttributeStringDouble("font-size", font.size);
		if (font.weight != 400) {
			this._svg.writeAttributeStringDouble("font-weight", font.weight.toDouble());
		}
		if (font.style == 1) {
			this._svg.writeAttributeStringString("font-style", "italic");
		}
		if (decoration != 0) {
			this._svg.writeAttributeStringString("text-decoration", (decoration == 1) ? "underline" : "line-through");
		}
		this.writeFill("fill", color);
		if (spacing == 0.0) {
			this._svg.writeText(text_a, text_o, text_n);
		} else {
			this.writeSpaced(text_a, text_o, text_n, spacing);
		}
		this._svg.endElement();
	}

	void writeSpaced(Uint16List text_a, int text_o, int text_n, double spacing) {
		int at = 0;
		double gap = 0.0;
		while (at < text_n) {
			int length = (CharSurrogate.isHighSurrogate(text_a[text_o + at]) && ((at + 1) < text_n)) ? 2 : 1;
			while (((at + length) < text_n) && (text_a[text_o + (at + length)] == 32)) {
				length++;
			}
			int spaces = 0;
			while ((spaces < length) && (text_a[text_o + (((at + length) - 1) - spaces)] == 32)) {
				spaces++;
			}
			if (at == 0) {
				this._svg.writeText(text_a, text_o, length);
			} else {
				this._svg.startElementString("tspan");
				this._svg.writeAttributeStringDouble("dx", gap);
				this._svg.writeText(text_a, text_o + at, length);
				this._svg.endElement();
			}
			gap = spacing * ((1 + spaces).toDouble());
			at += length;
		}
	}

	void drawPart(MockupNode node, MockupElement element, double x, double y, bool taken) {
		PwtBox box = node.box;
		MockupStyle style = node.style;
		double left = (x + box.borderLeft) + box.paddingLeft;
		double top = (y + box.borderTop) + box.paddingTop;
		double width = math.max(0.0, box.boxWidth - box.frameWidth);
		double height = math.max(0.0, box.boxHeight - box.frameHeight);
		String t20691_s = element.tag;
		if ((t20691_s == "input") && element.isToggle) {
			if (element.checked_ && (!taken)) {
				this.drawMark(element.type == "radio", style.color, x, y, box.boxWidth, box.boxHeight);
			}
		} else if ((t20691_s == "input") || (t20691_s == "select")) {
			double room = width;
			if (element.tag == "select") {
				double right = (x + box.boxWidth) - box.borderRight;
				room = math.max(0.0, width - math.max(0.0, 28.0 - box.paddingRight));
				this.drawChevron(style.color, right - 14.0, y + (box.boxHeight / 2.0));
			}
			if ((node.shown >= 0) && (!taken)) {
				double lineTop = top + ((height - this._texts.lineHeightInt(node.shown)) / 2.0);
				this.drawLine(node, element, left, lineTop, room);
			}
		} else if ((t20691_s == "textarea") && ((node.shown >= 0) && (!taken))) {
			double lineHeight = this._texts.lineHeightInt(node.shown);
			List<MockupLine> lines = this._texts.lines(node.shown, width);
			Uint16List text_a = chars(this._texts.text(node.shown));
			int text_o = 0;
			int text_n = text_a.length;
			MockupColor color = MockupRenderer.textColor(element, style);
			for (int i = 0; (i < lines.length) && ((i == 0) || ((((i + 1).toDouble()) * lineHeight) <= (height + 0.01))); i++) {
				this.writeText(node.shown, text_a, text_o + lines[i].start, lines[i].length, MockupRenderer.anchor(style, left, width), (top + ((i.toDouble()) * lineHeight)) + this._texts.baseline(node.shown), style.textAlign, style.decoration, color);
			}
		} else if (t20691_s == "img") {
			this.drawCross(style, x, y, box);
			if (node.shown >= 0) {
				this.drawAlt(node, left, top, width, height);
			}
		} else if (t20691_s == "icon") {
			this.drawIcon(element, style, left, top, width, height);
		} else if (t20691_s == "progress") {
			this.drawProgress(element, style, x, y, box);
		}
	}

	void drawProgress(MockupElement element, MockupStyle style, double x, double y, PwtBox box) {
		MockupRoundedBox content = (MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners(x, y, box.boxWidth, box.boxHeight, MockupCorners.of(style, box.boxWidth, box.boxHeight))).inset(box.borderTop + box.paddingTop, box.borderRight + box.paddingRight, box.borderBottom + box.paddingBottom, box.borderLeft + box.paddingLeft);
		double filled = content.width * element.filled;
		if ((filled <= 0.0) || (content.height <= 0.0)) {
			return;
		}
		String id = "${this._context.svgId}-clip-${this._clips++}";
		this._svg.startElementString("clipPath");
		this._svg.writeAttributeStringString("id", id);
		this.writeShape(content);
		this._svg.endElement();
		this._svg.endElement();
		this.writeRect(content.x, content.y, filled, content.height, 0.0, 0.0);
		this.writeFill("fill", style.color);
		SvgValueHandler t20692_h = SvgValueHandler.ofIntIntSvgWriter(6, 1, this._svg);
		t20692_h.appendLiteral("url(#");
		t20692_h.appendFormattedString(id);
		t20692_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler("clip-path", t20692_h);
		this._svg.endElement();
	}

	void drawDisclosure(MockupNode node, double x, double y) {
		MockupStyle style = node.style;
		PwtBox box = node.box;
		double size = style.fontSize / 2.0;
		double left = (((x + box.borderLeft) + box.paddingLeft) - (style.fontSize * 0.3)) - size;
		double top = (y + box.contentTop) + ((this._texts.lineHeightMockupStyle(style) - size) / 2.0);
		MockupElement? t20693_p;
		String d = (((t20693_p = (node.parent == null) ? null : node.parent!.element) != null) && (t20693_p!.open == true)) ? "M${DoubleToString.format(left)} ${DoubleToString.format(top)} L${DoubleToString.format(left + size)} ${DoubleToString.format(top)} L${DoubleToString.format(left + (size / 2.0))} ${DoubleToString.format(top + size)} Z" : "M${DoubleToString.format(left)} ${DoubleToString.format(top)} L${DoubleToString.format(left + size)} ${DoubleToString.format(top + (size / 2.0))} L${DoubleToString.format(left)} ${DoubleToString.format(top + size)} Z";
		this._svg.startElementString("path");
		this._svg.writeAttributeStringString("d", d);
		this.writeFill("fill", style.color);
		this._svg.endElement();
	}

	void drawLine(MockupNode node, MockupElement element, double left, double lineTop, double room) {
		int run = node.shown;
		String text = this._texts.text(run);
		String shown = this.fit(run, 0, text.length, room);
		this.writeText(run, chars(shown), 0, shown.length, MockupRenderer.anchor(node.style, left, room), lineTop + this._texts.baseline(run), node.style.textAlign, node.style.decoration, MockupRenderer.textColor(element, node.style));
	}

	void drawAlt(MockupNode node, double left, double top, double width, double height) {
		int run = node.shown;
		MockupStyle style = node.style;
		String shown = this.fit(run, 0, this._texts.text(run).length, width);
		double textWidth = this._texts.widthIntCharSpan(run, chars(shown), 0, shown.length);
		double lineHeight = this._texts.lineHeightInt(run);
		double lineTop = top + ((height - lineHeight) / 2.0);
		MockupColor t20695_p;
		if ((t20695_p = style.resolve(style.background)).a > 0.0) {
			double pad = math.min(4.0, math.max(0.0, (width - textWidth) / 2.0));
			this.writeRect((left + ((width - textWidth) / 2.0)) - pad, lineTop, textWidth + (2.0 * pad), lineHeight, 0.0, 0.0);
			this.writeFill("fill", t20695_p);
			this._svg.endElement();
		}
		this.writeText(run, chars(shown), 0, shown.length, left + (width / 2.0), lineTop + this._texts.baseline(run), 1, style.decoration, style.color);
	}

	void drawCross(MockupStyle style, double x, double y, PwtBox box) {
		double left = x + box.borderLeft;
		double top = y + box.borderTop;
		double right = (x + box.boxWidth) - box.borderRight;
		double bottom = (y + box.boxHeight) - box.borderBottom;
		if ((right <= left) || (bottom <= top)) {
			return;
		}
		List<(double, double)?> t20697_l = <(double, double)?>[(left, right), (right, left)];
		int t20698_n = t20697_l.length;
		for (int t20699_i = 0; t20699_i < t20698_n; t20699_i++) {
			(double, double) t20700_e = t20697_l[t20699_i]!;
			double x1 = t20700_e.$1;
			double x2 = t20700_e.$2;
			{
				IMockupSketch? sketch = null;
				if ((sketch = this._context.sketch) != null) {
					List<String> t20702_l = sketch!.line(x1, top, x2, bottom);
					int t20703_n = t20702_l.length;
					for (int t20704_i = 0; t20704_i < t20703_n; t20704_i++) {
						String d = t20702_l[t20704_i];
						{
							this._svg.startElementString("path");
							this._svg.writeAttributeStringString("d", d);
							this._svg.writeAttributeStringString("fill", "none");
							this.writeFill("stroke", style.color);
							this._svg.writeAttributeStringDouble("stroke-width", 1.0);
							this._svg.endElement();
						}
					}
					continue;
				}
				this._svg.startElementString("line");
				this._svg.writeAttributeStringDouble("x1", x1);
				this._svg.writeAttributeStringDouble("y1", top);
				this._svg.writeAttributeStringDouble("x2", x2);
				this._svg.writeAttributeStringDouble("y2", bottom);
				this.writeFill("stroke", style.color);
				this._svg.writeAttributeStringDouble("stroke-width", 1.0);
				this._svg.endElement();
			}
		}
	}

	void drawMark(bool radio, MockupColor color, double x, double y, double width, double height) {
		if (radio) {
			this._svg.startElementString("circle");
			this._svg.writeAttributeStringDouble("cx", x + (width / 2.0));
			this._svg.writeAttributeStringDouble("cy", y + (height / 2.0));
			this._svg.writeAttributeStringDouble("r", math.min(width, height) / 4.0);
			this.writeFill("fill", color);
			this._svg.endElement();
			return;
		}
		this._svg.startElementString("path");
		SvgValueHandler t20705_h = SvgValueHandler.ofIntIntSvgWriter(8, 6, this._svg);
		t20705_h.appendLiteral("M");
		t20705_h.appendFormattedDouble(x + (width * 0.24));
		t20705_h.appendLiteral(" ");
		t20705_h.appendFormattedDouble(y + (height * 0.52));
		t20705_h.appendLiteral(" L");
		t20705_h.appendFormattedDouble(x + (width * 0.42));
		t20705_h.appendLiteral(" ");
		t20705_h.appendFormattedDouble(y + (height * 0.7));
		t20705_h.appendLiteral(" L");
		t20705_h.appendFormattedDouble(x + (width * 0.76));
		t20705_h.appendLiteral(" ");
		t20705_h.appendFormattedDouble(y + (height * 0.32));
		this._svg.writeAttributeStringSvgValueHandler("d", t20705_h);
		this._svg.writeAttributeStringString("fill", "none");
		this.writeFill("stroke", color);
		this._svg.writeAttributeStringDouble("stroke-width", math.max(1.5, math.min(width, height) / 8.0));
		this._svg.writeAttributeStringString("stroke-linecap", "round");
		this._svg.writeAttributeStringString("stroke-linejoin", "round");
		this._svg.endElement();
	}

	void drawChevron(MockupColor color, double cx, double cy) {
		this._svg.startElementString("path");
		SvgValueHandler t20706_h = SvgValueHandler.ofIntIntSvgWriter(8, 6, this._svg);
		t20706_h.appendLiteral("M");
		t20706_h.appendFormattedDouble(cx - 4.0);
		t20706_h.appendLiteral(" ");
		t20706_h.appendFormattedDouble(cy - 2.0);
		t20706_h.appendLiteral(" L");
		t20706_h.appendFormattedDouble(cx);
		t20706_h.appendLiteral(" ");
		t20706_h.appendFormattedDouble(cy + 2.0);
		t20706_h.appendLiteral(" L");
		t20706_h.appendFormattedDouble(cx + 4.0);
		t20706_h.appendLiteral(" ");
		t20706_h.appendFormattedDouble(cy - 2.0);
		this._svg.writeAttributeStringSvgValueHandler("d", t20706_h);
		this._svg.writeAttributeStringString("fill", "none");
		this.writeFill("stroke", color);
		this._svg.writeAttributeStringDouble("stroke-width", 1.5);
		this._svg.writeAttributeStringString("stroke-linecap", "round");
		this._svg.writeAttributeStringString("stroke-linejoin", "round");
		this._svg.endElement();
	}

	void drawIcon(MockupElement element, MockupStyle style, double left, double top, double width, double height) {
		String name = element.name ?? "";
		MermaidIcon? icon = this._context.icons.getIcon(name) ?? (((name.length == 0) || name.contains(String.fromCharCode(58))) ? null : this._context.icons.getIcon("material-symbols:${name}"));
		if (icon == null) {
			if (this._unknownIcons.add(element)) {
				MermaidDiagnostic t20707_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The icon '${name}' is not one the host gives, so it is drawn as the unknown icon. A name is the pack's prefix and the icon's name, such as mdi:magnify, and a name without a prefix is one of material-symbols, as add is material-symbols:add.", element.line, element.column);
				t20707_new.code = "UnknownIcon";
				t20707_new.file = element.file;
				this._context.report(t20707_new);
			}
			icon = MermaidIcons.unknown;
		}
		if ((width <= 0.0) || (height <= 0.0)) {
			return;
		}
		(double, double, double, double, String?) t20708_t = icon!.drawing();
		double viewLeft = t20708_t.$1;
		double viewTop = t20708_t.$2;
		double viewWidth = t20708_t.$3;
		double viewHeight = t20708_t.$4;
		String? transform = t20708_t.$5;
		MockupColor color = style.color;
		this._svg.startElementString("g");
		this._svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(left, top, ", "));
		SvgValueHandler t20709_h = SvgValueHandler.ofIntIntSvgWriter(7, 3, this._svg);
		t20709_h.appendLiteral("rgb(");
		t20709_h.appendFormattedInt(MockupRenderer.channel(color.r));
		t20709_h.appendLiteral(",");
		t20709_h.appendFormattedInt(MockupRenderer.channel(color.g));
		t20709_h.appendLiteral(",");
		t20709_h.appendFormattedInt(MockupRenderer.channel(color.b));
		t20709_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler("color", t20709_h);
		if (color.a < 1.0) {
			this._svg.writeAttributeStringDouble("opacity", color.a);
		}
		this._svg.startElementString("svg");
		this._svg.writeAttributeStringDouble("width", width);
		this._svg.writeAttributeStringDouble("height", height);
		SvgValueHandler t20710_h = SvgValueHandler.ofIntIntSvgWriter(3, 4, this._svg);
		t20710_h.appendFormattedDouble(viewLeft);
		t20710_h.appendLiteral(" ");
		t20710_h.appendFormattedDouble(viewTop);
		t20710_h.appendLiteral(" ");
		t20710_h.appendFormattedDouble(viewWidth);
		t20710_h.appendLiteral(" ");
		t20710_h.appendFormattedDouble(viewHeight);
		this._svg.writeAttributeStringSvgValueHandler("viewBox", t20710_h);
		if (transform != null) {
			this._svg.startElementString("g");
			this._svg.writeAttributeStringString("transform", transform!);
		}
		String idPrefix = "${this._context.svgId}-icon${this._icons++}-";
		List<IconElement> t20711_l = icon!.content;
		int t20712_n = t20711_l.length;
		for (int t20713_i = 0; t20713_i < t20712_n; t20713_i++) {
			IconElement part_ = t20711_l[t20713_i];
			{
				FlowchartPictures.writeContent(this._svg, part_, idPrefix);
			}
		}
		if (transform != null) {
			this._svg.endElement();
		}
		this._svg.endElement();
		this._svg.endElement();
	}

	String fit(int run, int start, int length, double room) {
		Uint16List t20714_a = chars(this._texts.text(run));
		Uint16List text_a = t20714_a;
		int text_o = start;
		int text_n = length;
		int kept = this._texts.kept(run, start, length, room);
		return (kept < 0) ? (String.fromCharCodes(text_a, text_o, text_o + text_n)) : "${String.fromCharCodes(text_a, text_o, text_o + kept)}\u2026";
	}

	static MockupColor textColor(MockupElement element, MockupStyle style) {
		if (!element.showsValue) {
			MockupColor t20715_new = style.color.copy();
			t20715_new.a = style.color.a * 0.5;
			return t20715_new;
		}
		return style.color;
	}

	static double anchor(MockupStyle style, double left, double width) {
		int t20716_s;
		return ((t20716_s = style.textAlign) == 1) ? (left + (width / 2.0)) : ((t20716_s == 2) ? (left + width) : left);
	}

	void writeShape(MockupRoundedBox box) {
		if (box.corners.uniform) {
			(double, double) t20717_t = box.corners.radius(0);
			double rx = t20717_t.$1;
			double ry = t20717_t.$2;
			this.writeRect(box.x, box.y, box.width, box.height, rx, ry);
			return;
		}
		this._svg.startElementString("path");
		this._svg.writeAttributeStringT<MockupOutline>("d", MockupOutline.ofMockupRoundedBoxNullableMockupRoundedBox(box, null));
	}

	void writeRect(double x, double y, double width, double height, double rx, double ry) {
		this._svg.startElementString("rect");
		this._svg.writeAttributeStringDouble("x", x);
		this._svg.writeAttributeStringDouble("y", y);
		this._svg.writeAttributeStringDouble("width", math.max(0.0, width));
		this._svg.writeAttributeStringDouble("height", math.max(0.0, height));
		if ((rx > 0.0) || (ry > 0.0)) {
			this._svg.writeAttributeStringDouble("rx", rx);
			this._svg.writeAttributeStringDouble("ry", ry);
		}
	}

	void writeSketch(List<String> paths, MockupStyle style, int side) {
		List<String> t20718_l = paths;
		int t20719_n = t20718_l.length;
		for (int t20720_i = 0; t20720_i < t20719_n; t20720_i++) {
			String d = t20718_l[t20720_i];
			{
				this._svg.startElementString("path");
				this._svg.writeAttributeStringString("d", d);
				this._svg.writeAttributeStringString("fill", "none");
				this.writeStroke(style, side);
				this._svg.endElement();
			}
		}
	}

	void writeStroke(MockupStyle style, int side) {
		double width = style.borderUsed(side);
		MockupColor color = style.resolve(style.borderColor[side]!);
		SvgValueHandler t20721_h = SvgValueHandler.ofIntIntSvgWriter(7, 3, this._svg);
		t20721_h.appendLiteral("rgb(");
		t20721_h.appendFormattedInt(MockupRenderer.channel(color.r));
		t20721_h.appendLiteral(",");
		t20721_h.appendFormattedInt(MockupRenderer.channel(color.g));
		t20721_h.appendLiteral(",");
		t20721_h.appendFormattedInt(MockupRenderer.channel(color.b));
		t20721_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler("stroke", t20721_h);
		if (color.a < 1.0) {
			this._svg.writeAttributeStringDouble("stroke-opacity", color.a);
		}
		this._svg.writeAttributeStringDouble("stroke-width", width);
		if (style.borderStyle[side] == 2) {
			SvgValueHandler t20722_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, this._svg);
			t20722_h.appendFormattedDouble(width * 3.0);
			t20722_h.appendLiteral(" ");
			t20722_h.appendFormattedDouble(width * 2.0);
			this._svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t20722_h);
		} else if (style.borderStyle[side] == 3) {
			SvgValueHandler t20723_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, this._svg);
			t20723_h.appendFormattedDouble(width);
			t20723_h.appendLiteral(" ");
			t20723_h.appendFormattedDouble(width);
			this._svg.writeAttributeStringSvgValueHandler("stroke-dasharray", t20723_h);
		}
	}

	void writeFill(String name, MockupColor color) {
		SvgValueHandler t20724_h = SvgValueHandler.ofIntIntSvgWriter(7, 3, this._svg);
		t20724_h.appendLiteral("rgb(");
		t20724_h.appendFormattedInt(MockupRenderer.channel(color.r));
		t20724_h.appendLiteral(",");
		t20724_h.appendFormattedInt(MockupRenderer.channel(color.g));
		t20724_h.appendLiteral(",");
		t20724_h.appendFormattedInt(MockupRenderer.channel(color.b));
		t20724_h.appendLiteral(")");
		this._svg.writeAttributeStringSvgValueHandler(name, t20724_h);
		if (color.a < 1.0) {
			this._svg.writeAttributeStringDouble((name == "stroke") ? "stroke-opacity" : "fill-opacity", color.a);
		}
	}

	static int channel(double value) {
		return MathRound.roundDouble(MathClamp.clampDoubleDoubleDouble(value, 0.0, 255.0)).toInt();
	}
}
