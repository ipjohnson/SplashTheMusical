// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlAnimation {
	static const String ParticipantFill = "#ffffff";
	static const String ParticipantStroke = "#666";
	static const String MessageStroke = "#000";
	static const String OccurrenceFill = "#dedede";

	static AnimationScope scope(ZenUmlDocument document) {
		List<ScopeElement> elements = <ScopeElement>[];
		List<ZenUmlDataParticipant> t18026_l = ZenUmlData.from(document).participants;
		int t18027_n = t18026_l.length;
		for (int t18028_i = 0; t18028_i < t18027_n; t18028_i++) {
			ZenUmlDataParticipant participant = t18026_l[t18028_i];
			{
				String label = (participant.name == "_STARTER_") ? "" : participant.displayName;
				elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(participant.name, 3), participant.name, label, null, null, <String>[]));
			}
		}
		List<ZenUmlSent> sent = ZenUmlLayoutStep.sent(document, Checkpoint());
		Map<String, String> labels = <String, String>{};
		List<ScopeElement> t18029_l = elements;
		int t18030_n = t18029_l.length;
		for (int t18031_i = 0; t18031_i < t18030_n; t18031_i++) {
			ScopeElement element = t18029_l[t18031_i];
			{
				dictionaryAdd(labels, element.element.id, element.label);
			}
		}
		List<ScopeElement> activations = <ScopeElement>[];
		for (int i = 0; i < sent.length; i++) {
			ZenUmlSent message = sent[i];
			String id = ZenUmlAnimation.messageId(i);
			elements.add(ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 4), null, message.label, message.from, message.to, <String>[]));
			if (message.occurs) {
				String activation = ZenUmlAnimation.activationId(activations.length);
				ScopeElement t18032_new = ScopeElement(AnimationElement.ofStringAnimationElementKind(activation, 7), null, dictionaryGetValueOrDefault<String, String>(labels, message.to, message.to), null, null, <String>[]);
				t18032_new.with_ = id;
				activations.add(t18032_new);
			}
		}
		listAddRange(elements, activations);
		return AnimationScope.messages("ZenUML diagram", elements);
	}

	static String messageId(int index) {
		return "msg:${(index + 1).toString()}";
	}

	static String activationId(int index) {
		return "activation:${(index + 1).toString()}";
	}

	static AnimationTarget target(ZenUmlLayout layout, AnimationElement element) {
		int t18033_s;
		ZenUmlAnimationMessageLine? t18034_p = null;
		return ((t18033_s = element.kind) == 4) ? (AnimationTarget.ofStringStringStringDouble(null, "#000", ((t18034_p = ZenUmlAnimation.line(layout, element.id)) != null) ? t18034_p!.path : null, 2.0)) : ((t18033_s == 7) ? (AnimationTarget.ofStringStringStringDouble("#dedede", "#666", null, 1.0)) : (AnimationTarget.ofStringStringStringDouble("#ffffff", "#666", null, 1.0)));
	}

	static AttentionPlace? place(ZenUmlLayout layout, AnimationElement element) {
		double dx = layout.contentX;
		double dy = layout.contentY;
		int t18035_s = element.kind;
		if (t18035_s == 3) {
			ZenUmlParticipantGeometry? participant = ListMembers.find<ZenUmlParticipantGeometry>(layout.participants, (ZenUmlParticipantGeometry p) => p.name == element.id);
			if (participant == null) {
				return null;
			}
			ShapeBounds top = ShapeBounds.ofDoubleDoubleDoubleDouble((participant!.x - (participant!.width / 2.0)) + dx, participant!.y + dy, (participant!.x + (participant!.width / 2.0)) + dx, (participant!.y + participant!.height) + dy);
			ZenUmlLifelineGeometry? lifeline = null;
			ShapeBounds column = ((lifeline = ListMembers.find<ZenUmlLifelineGeometry>(layout.lifelines, (ZenUmlLifelineGeometry l) => l.participant == element.id)) != null) ? top.add(lifeline!.x + dx, lifeline!.bottomY + dy) : top;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(column, top, null);
		} else if (t18035_s == 7) {
			ZenUmlAnimationIds ids = ZenUmlAnimationIds(layout);
			ZenUmlOccurrenceGeometry? occurrence = ListMembers.find<ZenUmlOccurrenceGeometry>(layout.occurrences, (ZenUmlOccurrenceGeometry o) {
				int t18037_p;
				return ((t18037_p = ids.activation(o.number)) >= 0) && (ZenUmlAnimation.activationId(t18037_p) == element.id);
			});
			if (occurrence == null) {
				return null;
			}
			ShapeBounds bar = ShapeBounds.ofDoubleDoubleDoubleDouble(occurrence!.x + dx, occurrence!.y + dy, (occurrence!.x + occurrence!.width) + dx, (occurrence!.y + occurrence!.height) + dy);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(bar, bar, null);
		} else {
			ZenUmlAnimationMessageLine? t18038_p;
			if ((t18038_p = ZenUmlAnimation.line(layout, element.id)) == null) {
				return null;
			}
			double x1 = t18038_p!.x1;
			double y1 = t18038_p!.y1;
			double x2 = t18038_p!.x2;
			double y2 = t18038_p!.y2;
			ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(x1, x2) + dx, (math.min(y1, y2) - 16.0) + dy, math.max(x1, x2) + dx, math.max(y1, y2) + dy);
			double mx = ((x1 + x2) / 2.0) + dx;
			double my = ((y1 + y2) / 2.0) + dy;
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, ShapeBounds.ofDoubleDoubleDoubleDouble(mx, my, mx, my), null);
		}
	}

	static ZenUmlAnimationMessageLine? line(ZenUmlLayout layout, String id) {
		ZenUmlAnimationMessageLine straight(double x1, double x2, double y) => ZenUmlAnimationMessageLine.ofStringDoubleDoubleDoubleDouble("M${ZenUmlAnimation.n(x1)},${ZenUmlAnimation.n(y)}L${ZenUmlAnimation.n(x2)},${ZenUmlAnimation.n(y)}", x1, y, x2, y);
		Int32List n = Int32List(1);
		int index = (id.startsWith("msg:") && IntParse.tryParseCharSpanIntOutInt(chars(id), 4, id.length - 4, 0, n)) ? (n[0] - 1) : (-1);
		if ((index < 0) || (index >= layout.sent.length)) {
			return null;
		}
		String number = layout.sent[index].number;
		ZenUmlMessageGeometry? message = null;
		if ((message = ListMembers.find<ZenUmlMessageGeometry>(layout.messages, (ZenUmlMessageGeometry m) => m.number == number)) != null) {
			ZenUmlRendererMessageEnds d = ZenUmlRenderer.messageDrawing(message!);
			return straight(d.x1, d.x2, d.lineY);
		}
		ZenUmlSelfCallGeometry? self = null;
		if ((self = ListMembers.find<ZenUmlSelfCallGeometry>(layout.selfCalls, (ZenUmlSelfCallGeometry s) => s.number == number)) != null) {
			double x = self!.x + 1.0;
			double y = self!.y + ((self!.open ? 20 : 14).toDouble());
			int end = self!.open ? 1 : 14;
			String path = "M${ZenUmlAnimation.n(x)},${ZenUmlAnimation.n(y + 2.0)}L${ZenUmlAnimation.n(x + 26.0)},${ZenUmlAnimation.n(y + 2.0)}Q${ZenUmlAnimation.n(x + 28.0)},${ZenUmlAnimation.n(y + 2.0)} ${ZenUmlAnimation.n(x + 28.0)},${ZenUmlAnimation.n(y + 4.0)}L${ZenUmlAnimation.n(x + 28.0)},${ZenUmlAnimation.n(y + 13.0)}Q${ZenUmlAnimation.n(x + 28.0)},${ZenUmlAnimation.n(y + 15.0)} ${ZenUmlAnimation.n(x + 26.0)},${ZenUmlAnimation.n(y + 15.0)}L${ZenUmlAnimation.n(x + (end.toDouble()))},${ZenUmlAnimation.n(y + 15.0)}";
			return ZenUmlAnimationMessageLine.ofStringDoubleDoubleDoubleDouble(path, x, y + 2.0, x + 28.0, y + 15.0);
		}
		ZenUmlCreationGeometry? creation = null;
		if ((creation = ListMembers.find<ZenUmlCreationGeometry>(layout.creations, (ZenUmlCreationGeometry c) => c.message.number == number)) != null) {
			ZenUmlRendererCreationEnds d = ZenUmlRenderer.creationDrawing(creation!);
			return straight(d.fromX, d.toX, creation!.message.y);
		}
		ZenUmlReturnGeometry? returned = null;
		if ((returned = ListMembers.find<ZenUmlReturnGeometry>(layout.returns, (ZenUmlReturnGeometry r) => r.number == number)) != null) {
			if (returned!.isSelf) {
				return straight(returned!.fromX + 4.0, returned!.fromX + 16.0, returned!.y);
			}
			return straight(returned!.fromX, returned!.toX, ZenUmlRenderer.returnDrawing(returned!).lineY);
		}
		return null;
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
