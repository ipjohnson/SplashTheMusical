// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlRenderer {
	static const double FragmentHeaderHeight = 25.0;
	static const double BracketWidth = 3.89;
	static const double TextPadX = 4.0;
	static const String ArrowPath = "M1 1.25 L6.15 4.5 L1 7.75";

	static void render(ZenUmlLayout layout, SvgWriter svg, Checkpoint checkpoint, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		ZenUmlAnimationIds? ids = ((((animation != null) || (states != null)) || (messages != null)) || svg.recordsLayers) ? (ZenUmlAnimationIds(layout)) : null;
		SvgViewBox box = layout.viewBox!;
		double width = box.width;
		double height = box.height;
		ZenUmlRenderer.rect(svg, "frame-border-outer", 0.0, 0.0, width, height, 4.0, "#666");
		ZenUmlRenderer.rect(svg, "frame-border-inner", 1.0, 1.0, width - 2.0, height - 2.0, 3.0, "#fff");
		double headerLineY = layout.contentY - 0.5;
		ZenUmlRenderer.line(svg, "frame-header-line", 1.0, headerLineY, width - 1.0, headerLineY, null);
		String? title = null;
		if ((title = layout.title) != null) {
			ZenUmlRenderer.text(svg, "frame-title", title!, 5.0, 16.75, null, "central", null, null);
		}
		svg.startElementString("g");
		SvgValueHandler t18655_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
		t18655_h.appendLiteral("translate(");
		t18655_h.appendFormattedDouble(layout.contentX);
		t18655_h.appendLiteral(", ");
		t18655_h.appendFormattedDouble(layout.contentY);
		t18655_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t18655_h);
		List<ZenUmlGroupGeometry> t18656_l = layout.groups;
		int t18657_n = t18656_l.length;
		for (int t18658_i = 0; t18658_i < t18657_n; t18658_i++) {
			ZenUmlGroupGeometry group = t18656_l[t18658_i];
			{
				checkpoint.check(0, 0);
				ZenUmlRenderer.group(svg, group);
			}
		}
		List<ZenUmlLifelineGeometry> t18659_l = layout.lifelines;
		int t18660_n = t18659_l.length;
		for (int t18661_i = 0; t18661_i < t18660_n; t18661_i++) {
			ZenUmlLifelineGeometry lifeline = t18659_l[t18661_i];
			{
				checkpoint.check(0, 0);
				svg.beginLayer(lifeline.participant);
				bool faded = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(lifeline.participant, 1));
				ZenUmlRenderer.lifeline(svg, lifeline);
				AnimationStylesheet.endGroup(svg, faded);
				svg.endLayer();
			}
		}
		Set<String> created = <String>{};
		List<ZenUmlCreationGeometry> t18662_l = layout.creations;
		int t18663_n = t18662_l.length;
		for (int t18664_i = 0; t18664_i < t18663_n; t18664_i++) {
			ZenUmlCreationGeometry creation = t18662_l[t18664_i];
			{
				created.add(creation.participant.name);
			}
		}
		List<ZenUmlParticipantGeometry> t18665_l = layout.participants;
		int t18666_n = t18665_l.length;
		for (int t18667_i = 0; t18667_i < t18666_n; t18667_i++) {
			ZenUmlParticipantGeometry p = t18665_l[t18667_i];
			{
				checkpoint.check(0, 0);
				if (!created.contains(p.name)) {
					ZenUmlRenderer.animatedParticipant(svg, p, animation);
				}
			}
		}
		List<ZenUmlOccurrenceGeometry> t18668_l = layout.occurrences;
		int t18669_n = t18668_l.length;
		for (int t18670_i = 0; t18670_i < t18669_n; t18670_i++) {
			ZenUmlOccurrenceGeometry o = t18668_l[t18670_i];
			{
				checkpoint.check(0, 0);
				int index = (ids == null) ? (-1) : ids!.activation(o.number);
				bool animated = false;
				if (index >= 0) {
					svg.beginNumberedLayer("activation:", index + 1);
					animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(ZenUmlAnimation.activationId(index), 0));
				}
				svg.startElementString("rect");
				svg.writeAttributeStringDouble("x", o.x + 1.0);
				svg.writeAttributeStringDouble("y", o.y + 1.0);
				svg.writeAttributeStringDouble("width", o.width - 2.0);
				svg.writeAttributeStringDouble("height", o.height - 2.0);
				svg.writeAttributeStringString("rx", "1");
				svg.writeAttributeStringString("class", "occurrence");
				svg.writeAttributeStringString("data-participant", o.participant);
				svg.endElement();
				if (index >= 0) {
					AnimationStylesheet.endGroup(svg, animated);
					svg.endLayer();
				}
			}
		}
		List<ZenUmlParticipantGeometry> t18671_l = layout.participants;
		int t18672_n = t18671_l.length;
		for (int t18673_i = 0; t18673_i < t18672_n; t18673_i++) {
			ZenUmlParticipantGeometry p = t18671_l[t18673_i];
			{
				checkpoint.check(0, 0);
				if (created.contains(p.name)) {
					ZenUmlRenderer.animatedParticipant(svg, p, animation);
				}
			}
		}
		List<ZenUmlMessageGeometry> t18674_l = layout.messages;
		int t18675_n = t18674_l.length;
		for (int t18676_i = 0; t18676_i < t18675_n; t18676_i++) {
			ZenUmlMessageGeometry m = t18674_l[t18676_i];
			{
				checkpoint.check(0, 0);
				int index = (ids == null) ? (-1) : ids!.message(m.number);
				bool animated = ZenUmlRenderer.beginMessage(svg, index, animation);
				ZenUmlRenderer.message(svg, m);
				ZenUmlRenderer.endMessage(svg, layout, index, animated, animation, states, messages, null);
			}
		}
		List<ZenUmlSelfCallGeometry> t18677_l = layout.selfCalls;
		int t18678_n = t18677_l.length;
		for (int t18679_i = 0; t18679_i < t18678_n; t18679_i++) {
			ZenUmlSelfCallGeometry s = t18677_l[t18679_i];
			{
				checkpoint.check(0, 0);
				int index = (ids == null) ? (-1) : ids!.message(s.number);
				bool animated = ZenUmlRenderer.beginMessage(svg, index, animation);
				ZenUmlRenderer.selfCall(svg, s);
				ZenUmlRenderer.endMessage(svg, layout, index, animated, animation, states, messages, null);
			}
		}
		List<ZenUmlCreationGeometry> t18680_l = layout.creations;
		int t18681_n = t18680_l.length;
		for (int t18682_i = 0; t18682_i < t18681_n; t18682_i++) {
			ZenUmlCreationGeometry c = t18680_l[t18682_i];
			{
				checkpoint.check(0, 0);
				int index = (ids == null) ? (-1) : ids!.message(c.message.number);
				bool animated = ZenUmlRenderer.beginMessage(svg, index, animation);
				ZenUmlRenderer.creation(svg, c);
				ZenUmlRenderer.endMessage(svg, layout, index, animated, animation, states, messages, "6, 4");
			}
		}
		List<ZenUmlReturnGeometry> t18683_l = layout.returns;
		int t18684_n = t18683_l.length;
		for (int t18685_i = 0; t18685_i < t18684_n; t18685_i++) {
			ZenUmlReturnGeometry r = t18683_l[t18685_i];
			{
				checkpoint.check(0, 0);
				int index = (ids == null) ? (-1) : ids!.message(r.number);
				bool animated = ZenUmlRenderer.beginMessage(svg, index, animation);
				ZenUmlRenderer.return_(svg, r);
				ZenUmlRenderer.endMessage(svg, layout, index, animated, animation, states, messages, r.isSelf ? null : "6, 4");
			}
		}
		List<ZenUmlFragmentGeometry> t18686_l = layout.fragments;
		int t18687_n = t18686_l.length;
		for (int t18688_i = 0; t18688_i < t18687_n; t18688_i++) {
			ZenUmlFragmentGeometry f = t18686_l[t18688_i];
			{
				checkpoint.check(0, 0);
				ZenUmlRenderer.fragment(svg, f);
			}
		}
		List<ZenUmlDividerGeometry> t18689_l = layout.dividers;
		int t18690_n = t18689_l.length;
		for (int t18691_i = 0; t18691_i < t18690_n; t18691_i++) {
			ZenUmlDividerGeometry d = t18689_l[t18691_i];
			{
				checkpoint.check(0, 0);
				ZenUmlRenderer.divider(svg, d);
			}
		}
		List<ZenUmlCommentGeometry> t18692_l = layout.comments;
		int t18693_n = t18692_l.length;
		for (int t18694_i = 0; t18694_i < t18693_n; t18694_i++) {
			ZenUmlCommentGeometry c = t18692_l[t18694_i];
			{
				checkpoint.check(0, 0);
				ZenUmlRenderer.comment(svg, c);
			}
		}
		if ((states != null) && layout.participants.any((ZenUmlParticipantGeometry p) => states!.drawsString(p.name))) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			List<ZenUmlParticipantGeometry> t18695_l = layout.participants;
			int t18696_n = t18695_l.length;
			for (int t18697_i = 0; t18697_i < t18696_n; t18697_i++) {
				ZenUmlParticipantGeometry p = t18695_l[t18697_i];
				{
					states!.writeOn(svg, p.name, p.x, p.y + (p.height / 2.0), p.width, p.height);
				}
			}
			svg.endElement();
		}
		if ((messages != null) && ZenUmlRenderer.drawsAny(messages!, layout.sent.length)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-tokens");
			for (int i = 0; i < layout.sent.length; i++) {
				messages!.writeTokens(svg, ZenUmlAnimation.messageId(i));
			}
			svg.endElement();
		}
		svg.endElement();
	}

	static void animatedParticipant(SvgWriter svg, ZenUmlParticipantGeometry p, AnimationStylesheet? animation) {
		svg.beginLayer(p.name);
		bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(p.name, 0));
		ZenUmlRenderer.participant(svg, p);
		AnimationStylesheet.endGroup(svg, animated);
		svg.endLayer();
	}

	static bool beginMessage(SvgWriter svg, int index, AnimationStylesheet? animation) {
		if (index < 0) {
			return false;
		}
		svg.beginNumberedLayer("msg:", index + 1);
		return AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(ZenUmlAnimation.messageId(index), 0));
	}

	static void endMessage(SvgWriter svg, ZenUmlLayout layout, int index, bool animated, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, String? dashes) {
		if (index < 0) {
			return;
		}
		String? id = (((animation == null) && (states == null)) && (messages == null)) ? null : ZenUmlAnimation.messageId(index);
		if (id != null) {
			if (animation != null) {
				animation!.writeTravels(svg, id!);
			}
		}
		AnimationStylesheet.endGroup(svg, animated);
		svg.endLayer();
		if (id == null) {
			return;
		}
		String? path = null;
		if ((states != null) && ((path = ZenUmlAnimation.target(layout, AnimationElement.ofStringAnimationElementKind(id!, 4)).path) != null)) {
			states!.writeLink(svg, id!, path!, 2.0, dashes);
		}
		if (messages != null) {
			messages!.writeLink(svg, id!);
		}
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}

	static void rect(SvgWriter svg, String? cls, double x, double y, double width, double height, double? rx, String? fill) {
		svg.startElementString("rect");
		if (cls != null) {
			svg.writeAttributeStringString("class", cls!);
		}
		svg.writeAttributeStringDouble("x", x);
		svg.writeAttributeStringDouble("y", y);
		svg.writeAttributeStringDouble("width", width);
		svg.writeAttributeStringDouble("height", height);
		if (rx != null) {
			svg.writeAttributeStringDouble("rx", rx!);
		}
		if (fill != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
		svg.endElement();
	}

	static void line(SvgWriter svg, String cls, double x1, double y1, double x2, double y2, String? dasharray) {
		svg.startElementString("line");
		svg.writeAttributeStringDouble("x1", x1);
		svg.writeAttributeStringDouble("y1", y1);
		svg.writeAttributeStringDouble("x2", x2);
		svg.writeAttributeStringDouble("y2", y2);
		svg.writeAttributeStringString("class", cls);
		if (dasharray != null) {
			svg.writeAttributeStringString("stroke-dasharray", dasharray!);
		}
		svg.endElement();
	}

	static void text(SvgWriter svg, String cls, String text, double x, double y, String? anchor, String? baseline, String? fill, double? opacity) {
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", x);
		svg.writeAttributeStringDouble("y", y);
		if (anchor != null) {
			svg.writeAttributeStringString("text-anchor", anchor!);
		}
		if (baseline != null) {
			svg.writeAttributeStringString("dominant-baseline", baseline!);
		}
		svg.writeAttributeStringString("class", cls);
		if (fill != null) {
			svg.writeAttributeStringString("fill", fill!);
		}
		if (opacity != null) {
			svg.writeAttributeStringDouble("opacity", opacity!);
		}
		svg.writeText(chars(text), 0, text.length);
		svg.endElement();
	}

	static void number(SvgWriter svg, String? number, double x, double y, String? baseline) {
		if (number != null) {
			ZenUmlRenderer.text(svg, "seq-number", number!, x, y, "end", baseline, null, null);
		}
	}

	static void group(SvgWriter svg, ZenUmlGroupGeometry g) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "participant-group");
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", g.x - 0.5);
		svg.writeAttributeStringDouble("y", g.y - 2.0);
		svg.writeAttributeStringDouble("width", g.width + 1.0);
		svg.writeAttributeStringDouble("height", g.height + 1.5);
		svg.writeAttributeStringString("class", "group-outline");
		svg.writeAttributeStringString("stroke-width", "1");
		svg.writeAttributeStringString("stroke-dasharray", "4 3");
		svg.endElement();
		if (g.name.length > 0) {
			ZenUmlRenderer.rect(svg, "group-title-bg", g.x + 0.5, g.y - 1.5, g.width - 1.0, 19.5, null, null);
			ZenUmlRenderer.text(svg, "group-title-text", g.name, g.x + (g.width / 2.0), g.y + 10.0, "middle", "middle", null, null);
		}
		svg.endElement();
	}

	static void lifeline(SvgWriter svg, ZenUmlLifelineGeometry l) {
		svg.startElementString("line");
		svg.writeAttributeStringDouble("x1", l.x + 0.5);
		svg.writeAttributeStringDouble("y1", l.topY);
		svg.writeAttributeStringDouble("x2", l.x + 0.5);
		svg.writeAttributeStringDouble("y2", l.bottomY);
		svg.writeAttributeStringString("class", "lifeline");
		svg.writeAttributeStringString("stroke-dasharray", "5,5");
		svg.writeAttributeStringString("stroke-dashoffset", "5");
		svg.endElement();
	}

	static ZenUmlRendererLabelPlace participantLabel(ZenUmlParticipantGeometry p) {
		double textY = (p.y + (p.height / 2.0)) - 0.25;
		double labelY = (p.stereotype != null) ? (textY + 8.0) : textY;
		double textX = p.x;
		double anchor = 0.5;
		bool hasIcon = ZenUmlIcons.has(p.type);
		if (hasIcon) {
			double textWidth = p.labelWidth ?? 0.0;
			double emojiExtra = (p.emoji != null) ? 20.0 : 0.0;
			double groupX = p.x - (((44.0 + textWidth) + emojiExtra) / 2.0);
			textX = (p.emoji != null) ? (((((groupX + 4.0) + 24.0) + 4.0) + 20.0) + 4.0) : (((groupX + 24.0) + 4.0) + 8.0);
			anchor = 0.0;
		} else if (p.emoji != null) {
			double groupWidth = 28.0 + (p.labelWidth ?? 0.0);
			double groupX = p.x - (math.max(groupWidth, p.stereotypeWidth ?? 0.0) / 2.0);
			textX = (groupX + 20.0) + 4.0;
			anchor = 0.0;
		}
		double? t18699_p = null;
		double stereotypeX = (hasIcon && ((t18699_p = p.labelWidth) != null)) ? (textX + (t18699_p! / 2.0)) : p.x;
		return ZenUmlRendererLabelPlace.ofDoubleDoubleDoubleDoubleDouble(textX, labelY, anchor, stereotypeX, textY - 8.0);
	}

	static void participant(SvgWriter svg, ZenUmlParticipantGeometry p) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", p.isStarter ? "participant participant-starter" : "participant");
		svg.writeAttributeStringString("data-participant", p.name);
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("x", (p.x - (p.width / 2.0)) + 1.0);
		svg.writeAttributeStringDouble("y", p.y + 1.0);
		svg.writeAttributeStringDouble("width", p.width - 2.0);
		svg.writeAttributeStringDouble("height", p.height - 2.0);
		svg.writeAttributeStringString("rx", "3");
		String? colorClass = null;
		svg.writeAttributeStringString("class", ((colorClass = p.colorClass) != null) ? "participant-box ${colorClass!}" : "participant-box");
		svg.endElement();
		if (p.isStarter) {
			ZenUmlRenderer.icon(svg, ZenUmlIcons.get("actor")!, p.x - 14.0, p.y + 8.0);
			svg.endElement();
			return;
		}
		ZenUmlRendererLabelPlace place = ZenUmlRenderer.participantLabel(p);
		ZenUmlIcon? icon = null;
		if (ZenUmlIcons.has(p.type) && ((icon = ZenUmlIcons.get(p.type)) != null)) {
			double textWidth = p.labelWidth ?? 0.0;
			double emojiExtra = (p.emoji != null) ? 20.0 : 0.0;
			double groupX = p.x - (((44.0 + textWidth) + emojiExtra) / 2.0);
			double tweak = StringIgnoreCase.equalsIgnoreCase(p.type, "boundary") ? 2.75 : 0.0;
			ZenUmlRenderer.icon(svg, icon!, groupX + 4.0, (p.y + ((p.height - 24.0) / 2.0)) + tweak);
		}
		String? stereotype = null;
		if ((stereotype = p.stereotype) != null) {
			ZenUmlRenderer.text(svg, "stereotype-label", "\u00ab${stereotype!}\u00bb", place.stereotypeX, place.stereotypeY, "middle", "central", "#222", null);
		}
		ZenUmlRenderer.text(svg, "participant-label", p.label, place.x, place.y, (place.anchor == 0.0) ? "start" : "middle", "central", null, null);
		svg.endElement();
	}

	static void icon(SvgWriter svg, ZenUmlIcon icon, double x, double y) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "participant-icon");
		SvgValueHandler t18703_h = SvgValueHandler.ofIntIntSvgWriter(21, 3, svg);
		t18703_h.appendLiteral("translate(");
		t18703_h.appendFormattedDouble(x);
		t18703_h.appendLiteral(", ");
		t18703_h.appendFormattedDouble(y);
		t18703_h.appendLiteral(") scale(");
		t18703_h.appendFormattedDouble(24.0 / math.max(icon.width, icon.height));
		t18703_h.appendLiteral(")");
		svg.writeAttributeStringSvgValueHandler("transform", t18703_h);
		svg.writeAttributeStringString("fill", "none");
		List<ZenUmlIconPath?> t18704_a = icon.paths;
		int t18705_o = 0;
		int t18706_n = icon.paths.length;
		for (int t18707_i = 0; t18707_i < t18706_n; t18707_i++) {
			ZenUmlIconPath path = t18704_a[t18705_o + t18707_i]!;
			{
				svg.startElementString("path");
				svg.writeAttributeStringString("d", path.d);
				svg.writeAttributeStringString("stroke", "currentColor");
				double? t18708_p;
				if ((t18708_p = path.strokeWidth) != null) {
					svg.writeAttributeStringDouble("stroke-width", t18708_p!);
				}
				svg.endElement();
			}
		}
		svg.endElement();
	}

	static ZenUmlRendererMessageEnds messageDrawing(ZenUmlMessageGeometry m) {
		bool isLtr = m.fromX < m.toX;
		double x1 = isLtr ? (m.fromX + 1.0) : m.fromX;
		double x2 = isLtr ? m.toX : (m.toX + 1.0);
		int direction = (m.toX - m.fromX).sign.toInt();
		return ZenUmlRendererMessageEnds.ofDoubleDoubleDoubleDoubleDouble(x1, x2, m.y - 0.5, (((m.fromX + m.toX) / 2.0) - ((direction.toDouble()) * 3.5)) + 0.5, m.y - 3.5);
	}

	static void message(SvgWriter svg, ZenUmlMessageGeometry m) {
		ZenUmlRendererMessageEnds d = ZenUmlRenderer.messageDrawing(m);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "message");
		ZenUmlRenderer.line(svg, "message-line", d.x1, d.lineY, d.x2, d.lineY, null);
		ZenUmlRenderer.arrowHead(svg, d.x2, d.lineY, m.isReverse, !m.open);
		ZenUmlRenderer.text(svg, "message-label", m.label, d.labelX, d.labelY, "middle", null, null, null);
		ZenUmlRenderer.number(svg, m.number, math.min(d.x1, d.x2) - 4.0, d.labelY, null);
		svg.endElement();
	}

	static void arrowHead(SvgWriter svg, double tipX, double tipY, bool pointsLeft, bool filled) {
		double svgX = pointsLeft ? tipX : (tipX - 7.0);
		double svgY = (tipY - 5.0) + 0.5;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", filled ? "arrow-head" : "arrow-head arrow-open");
		if (pointsLeft) {
			SvgValueHandler t18709_h = SvgValueHandler.ofIntIntSvgWriter(26, 2, svg);
			t18709_h.appendLiteral("translate(");
			t18709_h.appendFormattedDouble(svgX + 7.0);
			t18709_h.appendLiteral(", ");
			t18709_h.appendFormattedDouble(svgY);
			t18709_h.appendLiteral(") scale(-1, 1)");
			svg.writeAttributeStringSvgValueHandler("transform", t18709_h);
		} else {
			SvgValueHandler t18710_h = SvgValueHandler.ofIntIntSvgWriter(13, 2, svg);
			t18710_h.appendLiteral("translate(");
			t18710_h.appendFormattedDouble(svgX);
			t18710_h.appendLiteral(", ");
			t18710_h.appendFormattedDouble(svgY);
			t18710_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t18710_h);
		}
		svg.startElementString("path");
		svg.writeAttributeStringString("d", filled ? "M1 1.25 L6.15 4.5 L1 7.75 Z" : "M1 1.25 L6.15 4.5 L1 7.75");
		svg.writeAttributeStringString("stroke", "#000");
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.writeAttributeStringString("stroke-width", "2");
		svg.writeAttributeStringString("fill", filled ? "#000" : "none");
		svg.endElement();
		svg.endElement();
	}

	static void selfCall(SvgWriter svg, ZenUmlSelfCallGeometry s) {
		double x1 = s.x;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "message self-call");
		svg.startElementString("svg");
		svg.writeAttributeStringDouble("x", x1 + 1.0);
		svg.writeAttributeStringDouble("y", s.y + ((s.open ? 20 : 14).toDouble()));
		svg.writeAttributeStringString("width", "30");
		svg.writeAttributeStringString("height", "24");
		svg.startElementString("path");
		svg.writeAttributeStringString("d", "M0,2 L26,2 Q28,2 28,4 L28,13 Q28,15 26,15 ${s.open ? "L1,15" : "L14,15"}");
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringString("stroke", "#000");
		svg.writeAttributeStringString("stroke-width", "2");
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("transform", s.open ? "translate(0, 10)" : "translate(7, 10)");
		svg.startElementString("svg");
		svg.writeAttributeStringString("height", "10");
		svg.writeAttributeStringString("width", "7");
		svg.writeAttributeStringString("viewBox", "0 0 7 9");
		svg.startElementString("g");
		svg.writeAttributeStringString("transform", "scale(-1, 1) translate(-7, 0)");
		svg.startElementString("path");
		svg.writeAttributeStringString("d", s.open ? "M1 1.25 L6.15 4.5 L1 7.75" : "M1 1.25 L6.15 4.5 L1 7.75 Z");
		svg.writeAttributeStringString("stroke", "#000");
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.writeAttributeStringString("fill", s.open ? "none" : "#000");
		svg.writeAttributeStringString("stroke-width", "2");
		svg.endElement();
		svg.endElement();
		svg.endElement();
		svg.endElement();
		svg.endElement();
		ZenUmlRenderer.text(svg, "message-label", StringTrim.trimString(s.label), x1 + 6.0, s.y + ((s.open ? 15 : 12).toDouble()), "start", null, null, null);
		ZenUmlRenderer.number(svg, s.number, x1 - 3.0, s.y + 12.0, null);
		svg.endElement();
	}

	static ZenUmlRendererCreationEnds creationDrawing(ZenUmlCreationGeometry c) {
		ZenUmlMessageGeometry m = c.message;
		ZenUmlParticipantGeometry p = c.participant;
		bool isRtl = m.toX < m.fromX;
		double toX = isRtl ? (p.x + (p.width / 2.0)) : (p.x - (p.width / 2.0));
		double fromX = isRtl ? m.fromX : (m.fromX + 1.0);
		return ZenUmlRendererCreationEnds.ofDoubleDoubleBoolDoubleDouble(fromX, toX, isRtl, (fromX + ((toX - fromX) / 2.0)) + (isRtl ? 3.5 : (-3.0)), m.y - 3.0);
	}

	static List<(String, double)> creationLabel(String label) {
		String t18711_p;
		if (((((label.length > 2) && (label.codeUnitAt(0) == 171)) && (label.codeUnitAt(label.length - 1) == 187)) && ((identical(t18711_p = label.substring(1, label.length - 1), t18711_p)) || true)) && (t18711_p != "create")) {
			return <(String, double)>[("\u00ab", 0.0), (t18711_p, 4.0), ("\u00bb", 4.0)];
		}
		return <(String, double)>[(label, 0.0)];
	}

	static void creation(SvgWriter svg, ZenUmlCreationGeometry c) {
		ZenUmlRendererCreationEnds d = ZenUmlRenderer.creationDrawing(c);
		double y = c.message.y;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "creation");
		ZenUmlRenderer.line(svg, "message-line", d.fromX, y, d.toX, y, "6,4");
		double arrowX = d.toX + (((d.isRtl ? 1 : (-1)).toDouble()) * 5.15);
		ZenUmlRenderer.polyline(svg, "arrow-head arrow-open", arrowX, y - 3.25, d.toX, y, y + 3.25);
		svg.startElementString("text");
		svg.writeAttributeStringDouble("x", d.labelX);
		svg.writeAttributeStringDouble("y", d.labelY);
		svg.writeAttributeStringString("text-anchor", "middle");
		svg.writeAttributeStringString("class", "message-label");
		List<(String, double)> t18712_l = ZenUmlRenderer.creationLabel(c.message.label);
		int t18713_n = t18712_l.length;
		for (int t18714_i = 0; t18714_i < t18713_n; t18714_i++) {
			(String, double) t18715_e = t18712_l[t18714_i];
			String text = t18715_e.$1;
			double dx = t18715_e.$2;
			{
				svg.startElementString("tspan");
				if (dx != 0.0) {
					svg.writeAttributeStringDouble("dx", dx);
				}
				svg.writeText(chars(text!), 0, text!.length);
				svg.endElement();
			}
		}
		svg.endElement();
		ZenUmlRenderer.number(svg, c.message.number, math.min(d.fromX, d.toX) - 4.0, d.labelY, null);
		svg.endElement();
	}

	static void polyline(SvgWriter svg, String cls, double x1, double y1, double tipX, double tipY, double y2) {
		svg.startElementString("polyline");
		SvgValueHandler t18716_h = SvgValueHandler.ofIntIntSvgWriter(5, 6, svg);
		t18716_h.appendFormattedDouble(x1);
		t18716_h.appendLiteral(",");
		t18716_h.appendFormattedDouble(y1);
		t18716_h.appendLiteral(" ");
		t18716_h.appendFormattedDouble(tipX);
		t18716_h.appendLiteral(",");
		t18716_h.appendFormattedDouble(tipY);
		t18716_h.appendLiteral(" ");
		t18716_h.appendFormattedDouble(x1);
		t18716_h.appendLiteral(",");
		t18716_h.appendFormattedDouble(y2);
		svg.writeAttributeStringSvgValueHandler("points", t18716_h);
		svg.writeAttributeStringString("fill", "none");
		svg.writeAttributeStringString("stroke-linecap", "round");
		svg.writeAttributeStringString("class", cls);
		svg.endElement();
	}

	static ZenUmlRendererReturnEnds returnDrawing(ZenUmlReturnGeometry r) {
		double lineY = r.y.floorToDouble();
		double labelX = (math.min(r.fromX, r.toX) + ((r.toX - r.fromX).abs() / 2.0)) + (r.isReverse ? 3.5 : (-3.5));
		return ZenUmlRendererReturnEnds.ofDoubleDoubleDoubleDouble(lineY, labelX, lineY - 3.0, r.toX - (((r.isReverse ? (-1) : 1).toDouble()) * 5.15));
	}

	static void return_(SvgWriter svg, ZenUmlReturnGeometry r) {
		svg.startElementString("g");
		if (r.isSelf) {
			svg.writeAttributeStringString("class", "return return-self");
			double iconX = r.fromX + 4.0;
			svg.startElementString("g");
			SvgValueHandler t18717_h = SvgValueHandler.ofIntIntSvgWriter(20, 3, svg);
			t18717_h.appendLiteral("translate(");
			t18717_h.appendFormattedDouble(iconX);
			t18717_h.appendLiteral(",");
			t18717_h.appendFormattedDouble(r.y - 12.0);
			t18717_h.appendLiteral(") scale(");
			t18717_h.appendFormattedDouble(0.0234375);
			t18717_h.appendLiteral(")");
			svg.writeAttributeStringSvgValueHandler("transform", t18717_h);
			List<String?> t18718_a = ZenUmlIcons.SelfReturn;
			int t18719_o = 0;
			int t18720_n = ZenUmlIcons.SelfReturn.length;
			for (int t18721_i = 0; t18721_i < t18720_n; t18721_i++) {
				String d = t18718_a[t18719_o + t18721_i]!;
				{
					svg.startElementString("path");
					svg.writeAttributeStringString("d", d);
					svg.writeAttributeStringString("class", "return-icon");
					svg.endElement();
				}
			}
			svg.endElement();
			ZenUmlRenderer.text(svg, "return-label", r.label, iconX + 16.0, r.y - 1.0, "start", null, null, null);
			svg.endElement();
			return;
		}
		svg.writeAttributeStringString("class", "return");
		ZenUmlRendererReturnEnds e = ZenUmlRenderer.returnDrawing(r);
		ZenUmlRenderer.line(svg, "return-line", r.fromX, e.lineY, r.toX, e.lineY, null);
		ZenUmlRenderer.polyline(svg, "return-arrow", e.arrowX, e.lineY - 3.25, r.toX, e.lineY, e.lineY + 3.25);
		ZenUmlRenderer.text(svg, "return-label", r.label, e.labelX, e.labelY, "middle", null, null, null);
		ZenUmlRenderer.number(svg, r.number, math.min(r.fromX, r.toX) - 4.0, e.labelY, null);
		svg.endElement();
	}

	static String kindLabel(String kind) {
		return (kind == "alt") ? "Alt" : ((kind == "loop") ? "Loop" : ((kind == "opt") ? "Opt" : ((kind == "par") ? "Par" : ((kind == "critical") ? "Critical" : ((kind == "section") ? "Section" : ((kind == "tcf") ? "Try" : ((kind == "ref") ? "Ref" : ((kind.length > 0) ? "${String.fromCharCode(InvariantCase.toUpperInvariantChar(kind.codeUnitAt(0)))}${kind.substring(1, kind.length)}" : kind))))))));
	}

	static void fragment(SvgWriter svg, ZenUmlFragmentGeometry f) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "fragment fragment-${f.kind}");
		ZenUmlRenderer.rect(svg, "fragment-border", f.x + 0.5, f.y + 0.5, f.width - 1.0, f.height - 1.0, 4.0, null);
		double headerX = f.x + 1.0;
		ZenUmlRenderer.rect(svg, "fragment-header", headerX, f.headerY, f.width - 2.0, 25.0, null, null);
		ZenUmlIcons.writeFragmentIcon(svg, f.kind, headerX + 4.0, f.headerY);
		ZenUmlRenderer.text(svg, "fragment-label", ZenUmlRenderer.kindLabel(f.kind), headerX + 26.0, (f.headerY + 12.5) - 0.5, null, "central", null, null);
		ZenUmlRenderer.number(svg, f.number, f.x - 3.0, (f.headerY + 12.5) - 4.5, "central");
		if (f.label.length > 0) {
			ZenUmlRenderer.bracketed(svg, headerX, (f.headerY + 25.0) + 15.0, f.label, f.labelWidth, "fragment-condition");
		}
		for (int i = 1; i < f.sections.length; i++) {
			ZenUmlSectionGeometry section = f.sections[i];
			double lineY = section.y;
			ZenUmlRenderer.line(svg, "fragment-separator", (f.x + 1.0) + section.contentInsetLeft, lineY + 0.5, (f.x + f.width) - 1.0, lineY + 0.5, null);
			if (section.label.length == 0) {
				continue;
			}
			double labelY = lineY + 16.0;
			String? inner = null;
			if (((inner = section.innerLabel) != null) && (section.label != "[else]")) {
				ZenUmlRenderer.bracketed(svg, f.x + 1.0, labelY, inner!, section.innerLabelWidth, "fragment-section-label");
				continue;
			}
			String? keyword = null;
			if ((keyword = section.keyword) != null) {
				double keywordWidth = section.keywordWidth ?? ((keyword!.length * 7).toDouble());
				String detail = section.detail ?? "";
				double keywordX = f.x + 5.0;
				svg.startElementString("g");
				svg.writeAttributeStringString("opacity", "0.65");
				ZenUmlRenderer.rect(svg, null, keywordX - 4.0, lineY + 1.0, (keywordWidth + (section.detailWidth ?? ((detail.length * 7).toDouble()))) + 16.0, 20.0, null, "#fff");
				ZenUmlRenderer.text(svg, "fragment-section-label", keyword!, keywordX, labelY, null, null, "#222", null);
				ZenUmlRenderer.text(svg, "fragment-section-label", detail, (keywordX + keywordWidth) + 8.0, labelY, null, null, "#222", null);
				svg.endElement();
				continue;
			}
			if (section.label == "[else]") {
				ZenUmlRenderer.text(svg, "fragment-section-label", section.label, f.x + 5.0, labelY, null, null, null, null);
				continue;
			}
			svg.startElementString("g");
			svg.writeAttributeStringString("opacity", "0.65");
			ZenUmlRenderer.rect(svg, null, (f.x + 5.0) - 4.0, lineY + 1.0, (section.labelWidth ?? ((section.label.length * 7).toDouble())) + 8.0, 20.0, null, "#fff");
			ZenUmlRenderer.text(svg, "fragment-section-label", section.label, f.x + 5.0, labelY, null, null, null, null);
			svg.endElement();
		}
		svg.endElement();
	}

	static void bracketed(SvgWriter svg, double x, double y, String inner, double? innerWidth, String cls) {
		double innerX = (x + 3.89) + 4.0;
		svg.startElementString("g");
		ZenUmlRenderer.text(svg, cls, "[", x, y, null, null, null, null);
		ZenUmlRenderer.text(svg, cls, inner, innerX, y, null, null, null, 0.65);
		ZenUmlRenderer.text(svg, cls, "]", (innerX + (innerWidth ?? ((inner.length * 7).toDouble()))) + 4.0, y, null, null, null, null);
		svg.endElement();
	}

	static void divider(SvgWriter svg, ZenUmlDividerGeometry d) {
		double PadX = 8.0;
		double BoxHeight = 28.0;
		double centerX = d.width / 2.0;
		double totalWidth = (d.labelWidth + 16.0) + 2.0;
		double innerWidth = totalWidth - 1.0;
		double boxX = centerX - (innerWidth / 2.0);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "divider");
		ZenUmlRenderer.line(svg, "divider-line", 0.0, d.y, boxX - 0.5, d.y, null);
		ZenUmlRenderer.line(svg, "divider-line", (boxX + innerWidth) + 0.5, d.y, d.width, d.y, null);
		ZenUmlRenderer.rect(svg, "divider-bg", boxX, d.y - 13.5, innerWidth, 27.0, 2.0, null);
		ZenUmlRenderer.text(svg, "divider-label", d.label, centerX, d.y, "middle", "central", null, null);
		svg.endElement();
	}

	static void comment(SvgWriter svg, ZenUmlCommentGeometry c) {
		svg.startElementString("text");
		svg.writeAttributeStringString("class", "comment-text");
		for (int i = 0; i < c.lines.length; i++) {
			svg.startElementString("tspan");
			svg.writeAttributeStringDouble("x", c.x);
			if (i == 0) {
				svg.writeAttributeStringDouble("y", c.y);
			} else {
				svg.writeAttributeStringString("dy", "20");
			}
			Uint16List t18724_a = chars((c.lines[i].length > 0) ? c.lines[i] : " ");
			svg.writeText(t18724_a, 0, t18724_a.length);
			svg.endElement();
		}
		svg.endElement();
	}

	static bool drawsAny(MessageDrawing messages, int sent) {
		for (int i = 0; i < sent; i++) {
			if (messages.drawsTokens(ZenUmlAnimation.messageId(i))) {
				return true;
			}
		}
		return false;
	}
}
