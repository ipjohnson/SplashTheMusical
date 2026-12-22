// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MessageDrawing {
	late AnimationMessages messages;
	late AnimationRoles roles;
	late ITextMeasurer measurer;
	late String fontFamily;
	AnimationStylesheet? sheet = null;

	MessageDrawing(AnimationMessages messages, AnimationRoles roles, ITextMeasurer measurer, String fontFamily, AnimationStylesheet? sheet) {
		this.messages = messages;
		this.roles = roles;
		this.measurer = measurer;
		this.fontFamily = fontFamily;
		this.sheet = sheet;
	}

	bool drawsTokens(String ownerId) {
		return MessageDrawing.has(this.messages.of(ownerId), 0);
	}

	void writeLink(SvgWriter svg, String ownerId) {
		Int32List t5689_a = Int32List.fromList([3, 1, 2]);
		int t5690_o = 0;
		int t5691_n = t5689_a.length;
		for (int t5692_i = 0; t5692_i < t5691_n; t5692_i++) {
			int kind = t5689_a[t5690_o + t5692_i];
			{
				List<MessageOverlay> t5693_l = this.messages.of(ownerId);
				int t5694_n = t5693_l.length;
				for (int t5695_i = 0; t5695_i < t5694_n; t5695_i++) {
					MessageOverlay overlay = t5693_l[t5695_i];
					{
						if (overlay.kind == kind) {
							this.writePath(svg, overlay);
						}
					}
				}
			}
		}
	}

	bool get drawsPlayheads {
		return MessageDrawing.has(this.messages.overlays, 5);
	}

	void writePlayheads(SvgWriter svg) {
		List<MessageOverlay> t5696_l = this.messages.overlays;
		int t5697_n = t5696_l.length;
		for (int t5698_i = 0; t5698_i < t5697_n; t5698_i++) {
			MessageOverlay overlay = t5696_l[t5698_i];
			{
				if (overlay.kind == 5) {
					this.writePath(svg, overlay);
				}
			}
		}
	}

	void writePath(SvgWriter svg, MessageOverlay overlay) {
		this.begin(svg, overlay);
		svg.startElementSvgName(SvgName.Path);
		svg.writeAttributeSvgNameString(SvgName.D, overlay.path);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		int? t5699_p = null;
		svg.writeAttributeSvgNameString(SvgName.Stroke, ((overlay.kind != 2) && ((t5699_p = overlay.token.role) != null)) ? this.roles.getItem(t5699_p!).color : this.paint(overlay.stroke));
		svg.writeAttributeStringDouble("stroke-width", overlay.width);
		if (overlay.opacity < 1.0) {
			svg.writeAttributeStringDouble("stroke-opacity", overlay.opacity);
		}
		svg.endElement();
		this.end(svg, overlay);
	}

	void writeName(SvgWriter svg, String ownerId, void Function(SvgWriter) write) {
		if (write == null) {
			throw ArgumentError("ArgumentNullException: write");
		}
		List<MessageOverlay> t5700_l = this.messages.of(ownerId);
		int t5701_n = t5700_l.length;
		for (int t5702_i = 0; t5702_i < t5701_n; t5702_i++) {
			MessageOverlay overlay = t5700_l[t5702_i];
			{
				if (overlay.kind == 4) {
					this.begin(svg, overlay);
					write(svg);
					this.end(svg, overlay);
				}
			}
		}
	}

	bool drawsGrown(String ownerId) {
		return MessageDrawing.has(this.messages.of(ownerId), 6);
	}

	static bool has(List<MessageOverlay> overlays, int kind) {
		List<MessageOverlay> t5703_l = overlays;
		int t5704_n = t5703_l.length;
		for (int t5705_i = 0; t5705_i < t5704_n; t5705_i++) {
			MessageOverlay overlay = t5703_l[t5705_i];
			{
				if (overlay.kind == kind) {
					return true;
				}
			}
		}
		return false;
	}

	void writeGrown(SvgWriter svg, String ownerId, void Function(SvgWriter, (double, double, double, double)) write) {
		if (write == null) {
			throw ArgumentError("ArgumentNullException: write");
		}
		List<MessageOverlay> t5706_l = this.messages.of(ownerId);
		int t5707_n = t5706_l.length;
		for (int t5708_i = 0; t5708_i < t5707_n; t5708_i++) {
			MessageOverlay overlay = t5706_l[t5708_i];
			{
				if (overlay.kind == 6) {
					this.begin(svg, overlay);
					write(svg, overlay.box);
					this.end(svg, overlay);
				}
			}
		}
	}

	void writeValues(SvgWriter svg, String ownerId) {
		List<MessageOverlay> t5709_l = this.messages.of(ownerId);
		int t5710_n = t5709_l.length;
		for (int t5711_i = 0; t5711_i < t5710_n; t5711_i++) {
			MessageOverlay overlay = t5709_l[t5711_i];
			{
				if (overlay.kind != 7) {
					continue;
				}
				this.begin(svg, overlay);
				(double, double) t5712_t = overlay.start;
				double x = t5712_t.$1;
				double y = t5712_t.$2;
				if (overlay.beside) {
					double width = this.measurer.measure(chars(overlay.token.text), 0, overlay.token.text.length, FontSpec.ofStringDoubleIntFontStyle(this.fontFamily, 12.0, 400, 0)).width + 14.0;
					this.writePill(svg, overlay.token, (x + 4.0) + (width / 2.0), y);
				} else {
					this.writePill(svg, overlay.token, x, (y - 4.0) - 9.0);
				}
				this.end(svg, overlay);
			}
		}
	}

	void writeTokens(SvgWriter svg, String ownerId) {
		List<MessageOverlay> t5713_l = this.messages.of(ownerId);
		int t5714_n = t5713_l.length;
		for (int t5715_i = 0; t5715_i < t5714_n; t5715_i++) {
			MessageOverlay overlay = t5713_l[t5715_i];
			{
				if (overlay.kind != 0) {
					continue;
				}
				this.begin(svg, overlay);
				(double, double) t5716_t = overlay.start;
				double x = t5716_t.$1;
				double y = t5716_t.$2;
				if (overlay.token.text.length == 0) {
					svg.startElementString("circle");
					svg.writeAttributeSvgNameString(SvgName.Class, "stm-message-dot");
					svg.writeAttributeStringDouble("cx", x);
					svg.writeAttributeStringDouble("cy", y);
					svg.writeAttributeStringDouble("r", overlay.radius);
					String? fill = null;
					int? t5717_p;
					svg.writeAttributeSvgNameString(SvgName.Fill, ((t5717_p = overlay.token.role) != null) ? this.roles.getItem(t5717_p!).color : ((((fill = overlay.fill) != null) && SvgValues.isAllowedPaint(chars(fill!), 0, fill!.length)) ? fill! : this.paint(overlay.stroke)));
					svg.writeAttributeSvgNameString(SvgName.Stroke, "none");
					svg.endElement();
				} else {
					this.writePill(svg, overlay.token, x, y);
				}
				this.end(svg, overlay);
			}
		}
	}

	String paint(String? stroke) {
		return ((stroke != null) && SvgValues.isAllowedPaint(chars(stroke!), 0, stroke!.length)) ? stroke! : this.roles.border;
	}

	void writePill(SvgWriter svg, AnimationToken token, double cx, double cy) {
		RolePaint paint = this.roles.ofNullableAnimationRole(token.role);
		double width = this.measurer.measure(chars(token.text), 0, token.text.length, FontSpec.ofStringDoubleIntFontStyle(this.fontFamily, 12.0, 400, 0)).width + 14.0;
		svg.startElementSvgName(SvgName.G);
		SvgValueHandler t5719_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t5719_h.appendLiteral("translate(");
		t5719_h.appendFormattedDouble(cx);
		t5719_h.appendLiteral(", ");
		t5719_h.appendFormattedDouble(cy);
		t5719_h.appendLiteral(")");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t5719_h);
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, (-width) / 2.0);
		svg.writeAttributeSvgNameDouble(SvgName.Y, -9.0);
		svg.writeAttributeSvgNameDouble(SvgName.Width, width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, 18.0);
		svg.writeAttributeStringDouble("rx", 9.0);
		svg.writeAttributeStringDouble("ry", 9.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
		svg.writeAttributeSvgNameString(SvgName.Stroke, (token.role == null) ? this.roles.border : paint.color);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		svg.endElement();
		svg.startElementSvgName(SvgName.TextElement);
		svg.writeAttributeSvgNameString(SvgName.TextAnchor, "middle");
		svg.writeAttributeStringString("dominant-baseline", "central");
		svg.writeAttributeSvgNameDouble(SvgName.FontSize, 12.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.on);
		svg.writeText(chars(token.text), 0, token.text.length);
		svg.endElement();
		svg.endElement();
	}

	void begin(SvgWriter svg, MessageOverlay overlay) {
		svg.beginLayer(overlay.id);
		String? classes = null;
		if ((classes = (this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0)) != null) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, classes!);
		}
		svg.startElementSvgName(SvgName.G);
		int t5721_s;
		svg.writeAttributeSvgNameString(SvgName.Class, ((t5721_s = overlay.kind) == 0) ? "stm-message stm-message-token" : ((t5721_s == 1) ? "stm-message stm-message-trail" : ((t5721_s == 2) ? "stm-message stm-message-stream" : ((t5721_s == 4) ? "stm-message stm-message-name" : ((t5721_s == 5) ? "stm-message stm-message-playhead" : ((t5721_s == 6) ? "stm-message stm-message-grow" : ((t5721_s == 7) ? "stm-message stm-message-value" : "stm-message stm-message-draw")))))));
		svg.writeAttributeStringString("aria-hidden", "true");
	}

	void end(SvgWriter svg, MessageOverlay overlay) {
		svg.endElement();
		if (((this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0)) != null) {
			svg.endElement();
		}
		svg.endLayer();
	}
}
