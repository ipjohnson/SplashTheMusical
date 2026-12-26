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
		Int32List t5717_a = Int32List.fromList([3, 1, 2]);
		int t5718_o = 0;
		int t5719_n = t5717_a.length;
		for (int t5720_i = 0; t5720_i < t5719_n; t5720_i++) {
			int kind = t5717_a[t5718_o + t5720_i];
			{
				List<MessageOverlay> t5721_l = this.messages.of(ownerId);
				int t5722_n = t5721_l.length;
				for (int t5723_i = 0; t5723_i < t5722_n; t5723_i++) {
					MessageOverlay overlay = t5721_l[t5723_i];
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
		List<MessageOverlay> t5724_l = this.messages.overlays;
		int t5725_n = t5724_l.length;
		for (int t5726_i = 0; t5726_i < t5725_n; t5726_i++) {
			MessageOverlay overlay = t5724_l[t5726_i];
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
		int? t5727_p = null;
		svg.writeAttributeSvgNameString(SvgName.Stroke, ((overlay.kind != 2) && ((t5727_p = overlay.token.role) != null)) ? this.roles.getItem(t5727_p!).color : this.paint(overlay.stroke));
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
		List<MessageOverlay> t5728_l = this.messages.of(ownerId);
		int t5729_n = t5728_l.length;
		for (int t5730_i = 0; t5730_i < t5729_n; t5730_i++) {
			MessageOverlay overlay = t5728_l[t5730_i];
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
		List<MessageOverlay> t5731_l = overlays;
		int t5732_n = t5731_l.length;
		for (int t5733_i = 0; t5733_i < t5732_n; t5733_i++) {
			MessageOverlay overlay = t5731_l[t5733_i];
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
		List<MessageOverlay> t5734_l = this.messages.of(ownerId);
		int t5735_n = t5734_l.length;
		for (int t5736_i = 0; t5736_i < t5735_n; t5736_i++) {
			MessageOverlay overlay = t5734_l[t5736_i];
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
		List<MessageOverlay> t5737_l = this.messages.of(ownerId);
		int t5738_n = t5737_l.length;
		for (int t5739_i = 0; t5739_i < t5738_n; t5739_i++) {
			MessageOverlay overlay = t5737_l[t5739_i];
			{
				if (overlay.kind != 7) {
					continue;
				}
				this.begin(svg, overlay);
				(double, double) t5740_t = overlay.start;
				double x = t5740_t.$1;
				double y = t5740_t.$2;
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
		List<MessageOverlay> t5741_l = this.messages.of(ownerId);
		int t5742_n = t5741_l.length;
		for (int t5743_i = 0; t5743_i < t5742_n; t5743_i++) {
			MessageOverlay overlay = t5741_l[t5743_i];
			{
				if (overlay.kind != 0) {
					continue;
				}
				this.begin(svg, overlay);
				(double, double) t5744_t = overlay.start;
				double x = t5744_t.$1;
				double y = t5744_t.$2;
				if (overlay.token.text.length == 0) {
					svg.startElementString("circle");
					svg.writeAttributeSvgNameString(SvgName.Class, "stm-message-dot");
					svg.writeAttributeStringDouble("cx", x);
					svg.writeAttributeStringDouble("cy", y);
					svg.writeAttributeStringDouble("r", overlay.radius);
					String? fill = null;
					int? t5745_p;
					svg.writeAttributeSvgNameString(SvgName.Fill, ((t5745_p = overlay.token.role) != null) ? this.roles.getItem(t5745_p!).color : ((((fill = overlay.fill) != null) && SvgValues.isAllowedPaint(chars(fill!), 0, fill!.length)) ? fill! : this.paint(overlay.stroke)));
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
		SvgValueHandler t5747_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t5747_h.appendLiteral("translate(");
		t5747_h.appendFormattedDouble(cx);
		t5747_h.appendLiteral(", ");
		t5747_h.appendFormattedDouble(cy);
		t5747_h.appendLiteral(")");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t5747_h);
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
		int t5749_s;
		svg.writeAttributeSvgNameString(SvgName.Class, ((t5749_s = overlay.kind) == 0) ? "stm-message stm-message-token" : ((t5749_s == 1) ? "stm-message stm-message-trail" : ((t5749_s == 2) ? "stm-message stm-message-stream" : ((t5749_s == 4) ? "stm-message stm-message-name" : ((t5749_s == 5) ? "stm-message stm-message-playhead" : ((t5749_s == 6) ? "stm-message stm-message-grow" : ((t5749_s == 7) ? "stm-message stm-message-value" : "stm-message stm-message-draw")))))));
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
