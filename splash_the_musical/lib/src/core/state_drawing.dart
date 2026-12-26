// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateDrawing {
	late AnimationStates states;
	late AnimationRoles _roles;
	late ITextMeasurer measurer;
	late String fontFamily;
	bool all = false;
	AnimationStylesheet? sheet = null;
	static const double FontSize = 12.0;
	static const double ReplicaOffset = 4.0;
	static final (double, double, double, double) margin = (28.0, 14.0, 38.0, 14.0);

	StateDrawing(AnimationStates states, AnimationRoles roles, ITextMeasurer measurer, String fontFamily, bool all, AnimationStylesheet? sheet) {
		this.states = states;
		this._roles = roles;
		this.measurer = measurer;
		this.fontFamily = fontFamily;
		this.all = all;
		this.sheet = sheet;
	}

	AnimationRoles get roles {
		return this._roles;
	}

	List<StateOverlay> inElementOverlays(String ownerId) {
		List<StateOverlay> inside = <StateOverlay>[];
		List<StateOverlay> t5828_l = this.states.of(ownerId);
		int t5829_n = t5828_l.length;
		for (int t5830_i = 0; t5830_i < t5829_n; t5830_i++) {
			StateOverlay overlay = t5828_l[t5830_i];
			{
				if (overlay.inElement) {
					inside.add(overlay);
				}
			}
		}
		return inside;
	}

	bool shows(StateOverlay overlay) {
		return this.all || overlay.shownAtEnd;
	}

	bool drawsString(String ownerId) {
		return this.drawsStringBool(ownerId, false);
	}

	bool drawsBehind(String ownerId) {
		return this.drawsStringBool(ownerId, true);
	}

	bool drawsStringBool(String ownerId, bool behind) {
		List<StateOverlay> t5831_l = this.states.of(ownerId);
		int t5832_n = t5831_l.length;
		for (int t5833_i = 0; t5833_i < t5832_n; t5833_i++) {
			StateOverlay overlay = t5831_l[t5833_i];
			{
				if ((((overlay.onElement && (overlay.kind != 14)) && (!overlay.inElement)) && ((overlay.kind == 11) == behind)) && (this.all || overlay.shownAtEnd)) {
					return true;
				}
			}
		}
		return false;
	}

	void writeBehind(SvgWriter svg, String ownerId, double cx, double cy, double width, double height) {
		RolePaint paint = this._roles.node;
		List<(StateOverlay, int)> replicas = <(StateOverlay, int)>[];
		List<StateOverlay> t5834_l = this.states.of(ownerId);
		int t5835_n = t5834_l.length;
		for (int t5836_i = 0; t5836_i < t5835_n; t5836_i++) {
			StateOverlay overlay = t5834_l[t5836_i];
			{
				if ((overlay.kind == 11) && (this.all || overlay.shownAtEnd)) {
					replicas.add((overlay, replicas.length));
				}
			}
		}
		replicas.sort(((StateOverlay, int) a, (StateOverlay, int) b) => (a.$1.slot != b.$1.slot) ? b.$1.slot.compareTo(a.$1.slot) : a.$2.compareTo(b.$2));
		List<(StateOverlay, int)> t5837_l = replicas;
		int t5838_n = t5837_l.length;
		for (int t5839_i = 0; t5839_i < t5838_n; t5839_i++) {
			(StateOverlay, int) t5840_e = t5837_l[t5839_i];
			StateOverlay overlay = t5840_e.$1;
			{
				this.begin(svg, overlay!);
				svg.startElementSvgName(SvgName.Rect);
				svg.writeAttributeSvgNameDouble(SvgName.X, (cx - (width / 2.0)) + ((overlay!.slot.toDouble()) * 4.0));
				svg.writeAttributeSvgNameDouble(SvgName.Y, (cy - (height / 2.0)) - ((overlay!.slot.toDouble()) * 4.0));
				svg.writeAttributeSvgNameDouble(SvgName.Width, width);
				svg.writeAttributeSvgNameDouble(SvgName.Height, height);
				svg.writeAttributeStringDouble("rx", 3.0);
				svg.writeAttributeStringDouble("ry", 3.0);
				svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
				svg.writeAttributeSvgNameString(SvgName.Stroke, paint.on);
				svg.writeAttributeStringDouble("stroke-width", 1.0);
				svg.endElement();
				this.end(svg, overlay!);
			}
		}
	}

	void writeOn(SvgWriter svg, String ownerId, double cx, double cy, double width, double height) {
		List<StateOverlay> overlays = this.states.of(ownerId);
		double top = cy - (height / 2.0);
		double bottom = cy + (height / 2.0);
		bool ring = StateDrawing.has(overlays, 0);
		bool meter = StateDrawing.has(overlays, 2);
		Int32List t5841_a = Int32List.fromList([10, 0, 2, 3, 4, 5, 12]);
		int t5842_o = 0;
		int t5843_n = t5841_a.length;
		for (int t5844_i = 0; t5844_i < t5843_n; t5844_i++) {
			int kind = t5841_a[t5842_o + t5844_i];
			{
				List<StateOverlay> t5845_l = overlays;
				int t5846_n = t5845_l.length;
				for (int t5847_i = 0; t5847_i < t5846_n; t5847_i++) {
					StateOverlay overlay = t5845_l[t5847_i];
					{
						if ((overlay.kind != kind) || (!(this.all || overlay.shownAtEnd))) {
							continue;
						}
						this.begin(svg, overlay);
						if (kind == 0) {
							this.writeRing(svg, overlay, cx, cy, width, height);
						} else if ((kind == 2) || (kind == 3)) {
							this.writeSlots(svg, overlay, cx, (bottom + 4.0) + (ring ? 4.0 : 0.0), width);
						} else if (kind == 4) {
							this.writePill(svg, overlay, cx, ((top - 4.0) - (ring ? 4.0 : 0.0)) - 9.0);
						} else if (kind == 10) {
							svg.startElementSvgName(SvgName.Rect);
							svg.writeAttributeSvgNameDouble(SvgName.X, (cx - (width / 2.0)) - 2.0);
							svg.writeAttributeSvgNameDouble(SvgName.Y, top - 2.0);
							svg.writeAttributeSvgNameDouble(SvgName.Width, width + 4.0);
							svg.writeAttributeSvgNameDouble(SvgName.Height, height + 4.0);
							svg.writeAttributeStringDouble("rx", 4.0);
							svg.writeAttributeStringDouble("ry", 4.0);
							svg.writeAttributeSvgNameString(SvgName.Fill, "none");
							svg.writeAttributeSvgNameString(SvgName.Stroke, this._roles.border);
							svg.writeAttributeStringDouble("stroke-width", 1.5);
							svg.writeAttributeStringString("stroke-dasharray", "5 3");
							svg.endElement();
						} else if (kind == 12) {
							this.writePill(svg, overlay, ((cx - (width / 2.0)) - 6.0) + (this.pillWidth(overlay.text) / 2.0), bottom);
						} else {
							double below = ((bottom + 4.0) + (ring ? 4.0 : 0.0)) + (meter ? 10.0 : 0.0);
							this.writePill(svg, overlay, cx, below + 9.0);
						}
						this.end(svg, overlay);
					}
				}
			}
		}
	}

	void writeLink(SvgWriter svg, String ownerId, String path, double strokeWidth, String? dashes) {
		if ((path.length == 0) || (strokeWidth <= 0.0)) {
			return;
		}
		List<StateOverlay> overlays = this.states.of(ownerId);
		Int32List t5848_a = Int32List.fromList([10, 1, 9]);
		int t5849_o = 0;
		int t5850_n = t5848_a.length;
		for (int t5851_i = 0; t5851_i < t5850_n; t5851_i++) {
			int kind = t5848_a[t5849_o + t5851_i];
			{
				List<StateOverlay> t5852_l = overlays;
				int t5853_n = t5852_l.length;
				for (int t5854_i = 0; t5854_i < t5853_n; t5854_i++) {
					StateOverlay overlay = t5852_l[t5854_i];
					{
						if ((overlay.kind != kind) || (!(this.all || overlay.shownAtEnd))) {
							continue;
						}
						if (kind == 9) {
							PathSampler? sampler = null;
							PathPoint? t5857_p = null;
							if ((((sampler = PathSampler.read(path)) != null) && (sampler!.totalLength > 0.0)) && ((t5857_p = sampler!.pointAtLength(sampler!.totalLength / 2.0)) != null)) {
								this.begin(svg, overlay);
								this.writeCut(svg, t5857_p!.x, t5857_p!.y);
								this.end(svg, overlay);
							}
							continue;
						}
						bool ghost = kind == 10;
						this.begin(svg, overlay);
						svg.startElementSvgName(SvgName.Path);
						svg.writeAttributeSvgNameString(SvgName.D, path);
						svg.writeAttributeSvgNameString(SvgName.Fill, "none");
						svg.writeAttributeSvgNameString(SvgName.Stroke, ghost ? this._roles.background : this._roles.ofNullableAnimationRole(overlay.role).color);
						svg.writeAttributeStringDouble("stroke-width", ghost ? (strokeWidth + 1.0) : math.max(strokeWidth, 2.0));
						String? pattern = null;
						if ((pattern = ghost ? "4 4" : dashes) != null) {
							svg.writeAttributeStringString("stroke-dasharray", pattern!);
						}
						svg.endElement();
						this.end(svg, overlay);
					}
				}
			}
		}
	}

	void writeRegion(SvgWriter svg, String ownerId, void Function(SvgWriter) write) {
		if (write == null) {
			throw ArgumentError("ArgumentNullException: write");
		}
		List<StateOverlay> t5859_l = this.states.of(ownerId);
		int t5860_n = t5859_l.length;
		for (int t5861_i = 0; t5861_i < t5860_n; t5861_i++) {
			StateOverlay overlay = t5859_l[t5861_i];
			{
				if ((overlay.kind == 14) && (this.all || overlay.shownAtEnd)) {
					this.begin(svg, overlay);
					write(svg);
					this.end(svg, overlay);
				}
			}
		}
	}

	static bool has(List<StateOverlay> overlays, int kind) {
		List<StateOverlay> t5862_l = overlays;
		int t5863_n = t5862_l.length;
		for (int t5864_i = 0; t5864_i < t5863_n; t5864_i++) {
			StateOverlay overlay = t5862_l[t5864_i];
			{
				if (overlay.kind == kind) {
					return true;
				}
			}
		}
		return false;
	}

	void writeCut(SvgWriter svg, double x, double y) {
		RolePaint paint = this._roles.getItem(1);
		svg.startElementSvgName(SvgName.G);
		SvgValueHandler t5865_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t5865_h.appendLiteral("translate(");
		t5865_h.appendFormattedDouble(x);
		t5865_h.appendLiteral(", ");
		t5865_h.appendFormattedDouble(y);
		t5865_h.appendLiteral(")");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t5865_h);
		svg.startElementString("circle");
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-state-glyph");
		svg.writeAttributeStringDouble("r", 7.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, this._roles.background);
		svg.writeAttributeSvgNameString(SvgName.Stroke, paint.color);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		svg.startElementSvgName(SvgName.Path);
		svg.writeAttributeSvgNameString(SvgName.D, "M-3,-3L3,3M3,-3L-3,3");
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, paint.color);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.endElement();
		svg.endElement();
	}

	void begin(SvgWriter svg, StateOverlay overlay) {
		svg.beginLayer(overlay.id);
		String? classes = null;
		if ((classes = (this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0)) != null) {
			svg.startElementSvgName(SvgName.G);
			svg.writeAttributeSvgNameString(SvgName.Class, classes!);
		}
		svg.startElementSvgName(SvgName.G);
		int t5867_s;
		svg.writeAttributeSvgNameString(SvgName.Class, ((t5867_s = overlay.kind) == 0) ? "stm-state stm-state-mark" : ((t5867_s == 1) ? "stm-state stm-state-link" : ((t5867_s == 2) ? "stm-state stm-state-meter" : ((t5867_s == 3) ? "stm-state stm-state-slot" : ((t5867_s == 4) ? "stm-state stm-state-badge" : ((t5867_s == 9) ? "stm-state stm-state-cut" : ((t5867_s == 10) ? "stm-state stm-state-ghost" : ((t5867_s == 11) ? "stm-state stm-state-replica" : ((t5867_s == 12) ? "stm-state stm-state-replicas" : ((t5867_s == 14) ? "stm-state stm-state-region" : "stm-state stm-state-count"))))))))));
	}

	void end(SvgWriter svg, StateOverlay overlay) {
		svg.endElement();
		if (((this.sheet == null) ? null : this.sheet!.classOf(overlay.id, 0)) != null) {
			svg.endElement();
		}
		svg.endLayer();
	}

	void writeRing(SvgWriter svg, StateOverlay overlay, double cx, double cy, double width, double height) {
		RolePaint paint = this._roles.ofNullableAnimationRole(overlay.role);
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, (cx - (width / 2.0)) - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Y, (cy - (height / 2.0)) - 4.0);
		svg.writeAttributeSvgNameDouble(SvgName.Width, width + 8.0);
		svg.writeAttributeSvgNameDouble(SvgName.Height, height + 8.0);
		svg.writeAttributeStringDouble("rx", 6.0);
		svg.writeAttributeStringDouble("ry", 6.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, paint.color);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.endElement();
		svg.startElementSvgName(SvgName.G);
		SvgValueHandler t5868_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t5868_h.appendLiteral("translate(");
		t5868_h.appendFormattedDouble((cx + (width / 2.0)) + 4.0);
		t5868_h.appendLiteral(", ");
		t5868_h.appendFormattedDouble((cy - (height / 2.0)) - 4.0);
		t5868_h.appendLiteral(")");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t5868_h);
		svg.startElementString("circle");
		svg.writeAttributeSvgNameString(SvgName.Class, "stm-state-glyph");
		svg.writeAttributeStringDouble("r", 8.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
		svg.writeAttributeSvgNameString(SvgName.Stroke, this._roles.background);
		svg.writeAttributeStringDouble("stroke-width", 1.5);
		svg.endElement();
		svg.startElementSvgName(SvgName.Path);
		int? t5869_s;
		svg.writeAttributeSvgNameString(SvgName.D, (((t5869_s = overlay.role) != null) && (t5869_s! == 0)) ? "M-3.5,0.2L-1,2.8L3.8,-2.6" : (((t5869_s != null) && (t5869_s! == 1)) ? "M-3,-3L3,3M3,-3L-3,3" : (((t5869_s != null) && (t5869_s! == 2)) ? "M0,-4L0,0.8M0,3.6L0,3.7" : "M0,-3.7L0,-3.6M0,-0.8L0,4")));
		svg.writeAttributeSvgNameString(SvgName.Fill, "none");
		svg.writeAttributeSvgNameString(SvgName.Stroke, paint.on);
		svg.writeAttributeStringDouble("stroke-width", 2.0);
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.writeAttributeStringString("stroke-linejoin", "round");
		svg.endElement();
		svg.endElement();
	}

	void writeSlots(SvgWriter svg, StateOverlay overlay, double cx, double y, double width) {
		int slots = overlay.slots;
		double slotWidth = MathClamp.clampDoubleDoubleDouble(((width - 8.0) - (((slots - 1).toDouble()) * 2.0)) / (slots.toDouble()), 4.0, 12.0);
		double left = cx - ((((slots.toDouble()) * slotWidth) + (((slots - 1).toDouble()) * 2.0)) / 2.0);
		(int, int) t5870_t = (overlay.kind == 3) ? (overlay.slot, overlay.slot) : (1, slots);
		int first = t5870_t.$1;
		int last = t5870_t.$2;
		RolePaint paint = this._roles.ofNullableAnimationRole(overlay.role);
		for (int slot = first; slot <= last; slot++) {
			svg.startElementSvgName(SvgName.Rect);
			svg.writeAttributeSvgNameDouble(SvgName.X, left + (((slot - 1).toDouble()) * (slotWidth + 2.0)));
			svg.writeAttributeSvgNameDouble(SvgName.Y, y);
			svg.writeAttributeSvgNameDouble(SvgName.Width, slotWidth);
			svg.writeAttributeSvgNameDouble(SvgName.Height, 6.0);
			svg.writeAttributeStringDouble("rx", 1.5);
			svg.writeAttributeStringDouble("ry", 1.5);
			svg.writeAttributeSvgNameString(SvgName.Fill, (overlay.kind == 3) ? paint.color : this._roles.background);
			svg.writeAttributeSvgNameString(SvgName.Stroke, (overlay.kind == 3) ? paint.color : this._roles.border);
			svg.writeAttributeStringDouble("stroke-width", 1.0);
			svg.endElement();
		}
	}

	double pillWidth(String text) {
		return this.measurer.measure(chars(text), 0, text.length, FontSpec.ofStringDoubleIntFontStyle(this.fontFamily, 12.0, 400, 0)).width + 14.0;
	}

	void writePill(SvgWriter svg, StateOverlay overlay, double cx, double cy) {
		RolePaint paint = this._roles.ofNullableAnimationRole(overlay.role);
		double width = this.pillWidth(overlay.text);
		svg.startElementSvgName(SvgName.G);
		SvgValueHandler t5871_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t5871_h.appendLiteral("translate(");
		t5871_h.appendFormattedDouble(cx);
		t5871_h.appendLiteral(", ");
		t5871_h.appendFormattedDouble(cy);
		t5871_h.appendLiteral(")");
		svg.writeAttributeSvgNameSvgValueHandler(SvgName.Transform, t5871_h);
		svg.startElementSvgName(SvgName.Rect);
		svg.writeAttributeSvgNameDouble(SvgName.X, (-width) / 2.0);
		svg.writeAttributeSvgNameDouble(SvgName.Y, -9.0);
		svg.writeAttributeSvgNameDouble(SvgName.Width, width);
		svg.writeAttributeSvgNameDouble(SvgName.Height, 18.0);
		svg.writeAttributeStringDouble("rx", 9.0);
		svg.writeAttributeStringDouble("ry", 9.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.color);
		svg.writeAttributeSvgNameString(SvgName.Stroke, (overlay.role == null) ? this._roles.border : paint.color);
		svg.writeAttributeStringDouble("stroke-width", 1.0);
		svg.endElement();
		svg.startElementSvgName(SvgName.TextElement);
		svg.writeAttributeSvgNameString(SvgName.TextAnchor, "middle");
		svg.writeAttributeStringString("dominant-baseline", "central");
		svg.writeAttributeSvgNameDouble(SvgName.FontSize, 12.0);
		svg.writeAttributeSvgNameString(SvgName.Fill, paint.on);
		svg.writeText(chars(overlay.text), 0, overlay.text.length);
		svg.endElement();
		svg.endElement();
	}
}
